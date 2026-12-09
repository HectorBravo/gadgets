/*++

    GadgetPerf — per-logical-processor APERF/MPERF clock counters for the
    CpuMeter gadget (the CoreTemp method: true effective clock, including
    parked cores near 0 MHz and sub-base frequencies).

    The driver exposes ONE control device (\\.\GadgetPerf). A single
    IOCTL_GADGET_PERF_CLOCKS call returns, for every active logical
    processor: the current IA32_APERF (0xE8 — actual core cycles) and
    IA32_MPERF (0xE7 — reference cycles) counters, plus the current TSC.
    The gadget samples twice per second and computes

        effective_MHz = (ΔAPERF / ΔMPERF) × TSC_MHz

    with the TSC rate calibrated once in user mode (RDTSC + stopwatch),
    so the driver stays dumb and the formula stays tunable.

    ── INCIDENT 2026-12-10 (BSOD 0x50 PAGE_FAULT_IN_NONPAGED_AREA) ──────────
    Root cause: DriverEntry passed a hand-rolled security descriptor whose
    header field order was wrong (Owner/Group/Sacl/Dacl/Control instead of
    Revision/Sbz1/Control/Owner/Group/Dacl/Sacl). The kernel therefore read
    Sacl = 0x8000 — past the end of the 68-byte buffer — and dereferenced
    that garbage pointer inside IoCreateDeviceSecure (nt!IoCreateDeviceSecure
    +0x44) at boot, crashing before anything else ran.

    Fixes in this revision:
      1. The descriptor is composed ONLY from documented structures
         (GadgetPerfSd.h) — no raw offsets — and is PRE-VALIDATED with
         RtlValidSecurityDescriptor. If validation ever fails, or if
         IoCreateDeviceSecure fails, the driver falls back to IoCreateDevice
         with the default security (gadget degrades to fallback clocks,
         it can never crash the system).
      2. The APERF/MPERF RDMSR is CPUID-gated (leaf 6 ECX bit 0 — ARAT).
         On CPUs without the counters the IOCTL returns STATUS_NOT_SUPPORTED
         instead of executing RDMSR (which would #GP on unsupported parts).
      3. Per-CPU pinning uses KeGetProcessorNumberFromIndex +
         KeSetSystemGroupAffinityThread (group-correct, works on >64-CPU
         systems) and always reverts the affinity.
      4. Install runs as start=demand: the driver NEVER loads during boot;
         activation is one explicit manual "sc start". A reboot is always
         a clean recovery.

--*/

#include <ntddk.h>
#include "GadgetPerfSd.h"

#define GADGET_PERF_DEVICE_NAME  L"\\Device\\GadgetPerf"
#define GADGET_PERF_LINK_NAME    L"\\GLOBAL??\\GadgetPerf"

#define IOCTL_GADGET_PERF_CLOCKS CTL_CODE(FILE_DEVICE_UNKNOWN, 0x820, METHOD_BUFFERED, FILE_ANY_ACCESS)

#define GADGET_PERF_MAX_CPUS     512
#define GADGET_MSR_APERF         0xE8    /* IA32_APERF — actual core cycles    */
#define GADGET_MSR_MPERF         0xE7    /* IA32_MPERF — reference (TSC) cycles */

typedef struct _GADGET_PERF_CPU {
    ULONGLONG Aperf;
    ULONGLONG Mperf;
} GADGET_PERF_CPU, *PGADGET_PERF_CPU;

typedef struct _GADGET_PERF_DATA {
    ULONG            CpuCount;
    ULONG            Reserved;
    ULONGLONG        Tsc;                          /* __rdtsc() at sample time */
    GADGET_PERF_CPU  Cpus[GADGET_PERF_MAX_CPUS];   /* index = logical processor */
} GADGET_PERF_DATA, *PGADGET_PERF_DATA;

DRIVER_UNLOAD GadgetPerfUnload;

/* True when this CPU implements APERF/MPERF (CPUID.(EAX=6):ECX bit 0 — ARAT).
   RDMSR of 0xE7/0xE8 on a part without it would #GP → must never run blind. */
static BOOLEAN g_gpAratAvailable = FALSE;

/* Read APERF+MPERF of ONE logical processor by pinning to it (group-correct). */
static NTSTATUS ReadCpuCounters(ULONG index, PULONGLONG aperf, PULONGLONG mperf)
{
    PROCESSOR_NUMBER pn;
    KGROUP_AFFINITY  newAffinity, oldAffinity;
    NTSTATUS status = KeGetProcessorNumberFromIndex(index, &pn);
    if (!NT_SUCCESS(status)) return status;

    RtlZeroMemory(&newAffinity, sizeof(newAffinity));
    newAffinity.Group = pn.Group;
    newAffinity.Mask  = (KAFFINITY)(1ui64 << (pn.Number & 63));

    KeSetSystemGroupAffinityThread(&newAffinity, &oldAffinity);
    *aperf = (ULONGLONG)__readmsr(GADGET_MSR_APERF);
    *mperf = (ULONGLONG)__readmsr(GADGET_MSR_MPERF);
    KeRevertToUserGroupAffinityThread(&oldAffinity);

    return STATUS_SUCCESS;
}

static void GadgetPerfUnload(_In_ DRIVER_OBJECT* DriverObject)
{
    PDEVICE_OBJECT dev = DriverObject->DeviceObject;
    if (dev != NULL)
    {
        UNICODE_STRING link = RTL_CONSTANT_STRING(GADGET_PERF_LINK_NAME);
        IoDeleteSymbolicLink(&link);
        IoDeleteDevice(dev);
    }
    DbgPrint("GadgetPerf: unloaded\n");
}

static NTSTATUS DispatchCreate(PDEVICE_OBJECT DeviceObject, PIRP Irp)
{
    UNREFERENCED_PARAMETER(DeviceObject);
    Irp->IoStatus.Status = STATUS_SUCCESS;
    Irp->IoStatus.Information = 0;
    IoCompleteRequest(Irp, IO_NO_INCREMENT);
    return STATUS_SUCCESS;
}

static NTSTATUS DispatchIoControl(PDEVICE_OBJECT DeviceObject, PIRP Irp)
{
    UNREFERENCED_PARAMETER(DeviceObject);

    PIO_STACK_LOCATION sl = IoGetCurrentIrpStackLocation(Irp);
    NTSTATUS status = STATUS_SUCCESS;
    ULONG outLen = 0;

    if (sl->Parameters.DeviceIoControl.IoControlCode != IOCTL_GADGET_PERF_CLOCKS)
    {
        status = STATUS_INVALID_DEVICE_REQUEST;
    }
    else if (!g_gpAratAvailable)
    {
        /* CPU lacks APERF/MPERF — never RDMSR them; gadget falls back to PDH */
        status = STATUS_NOT_SUPPORTED;
    }
    else
    {
        ULONG count = KeQueryActiveProcessorCountEx(ALL_PROCESSOR_GROUPS);
        if (count > GADGET_PERF_MAX_CPUS) count = GADGET_PERF_MAX_CPUS;

        ULONG needed = FIELD_OFFSET(GADGET_PERF_DATA, Cpus) + count * (ULONG)sizeof(GADGET_PERF_CPU);
        if (sl->Parameters.DeviceIoControl.OutputBufferLength < needed)
        {
            status = STATUS_BUFFER_TOO_SMALL;
        }
        else
        {
            PGADGET_PERF_DATA data = (PGADGET_PERF_DATA)ExAllocatePoolUninitialized(
                NonPagedPool, needed, 'FPGC');
            if (data == NULL)
            {
                status = STATUS_INSUFFICIENT_RESOURCES;
            }
            else
            {
                RtlZeroMemory(data, needed);
                data->CpuCount = count;
                data->Tsc = (ULONGLONG)__rdtsc();
                for (ULONG i = 0; i < count; i++)
                    ReadCpuCounters(i, &data->Cpus[i].Aperf, &data->Cpus[i].Mperf);

                /* METHOD_BUFFERED: SystemBuffer is the output area */
                RtlCopyMemory(Irp->AssociatedIrp.SystemBuffer, data, needed);
                outLen = needed;
                ExFreePoolWithTag(data, 'FPGC');
            }
        }
    }

    Irp->IoStatus.Status = status;
    Irp->IoStatus.Information = outLen;
    IoCompleteRequest(Irp, IO_NO_INCREMENT);
    return status;
}

/* IoCreateDeviceSecure is EXPORTED by ntoskrnl.exe but missing from the WDK
   import libraries, so it is resolved dynamically via MmGetSystemRoutineAddress.
   Unlike the 2026-12-06 revision, the descriptor it receives was composed from
   documented structures (GadgetPerfSd.h) AND accepted by
   RtlValidSecurityDescriptor() first; on any failure we fall back to
   IoCreateDevice with the default security — a degraded but SAFE boot. */
typedef NTSTATUS (*PFN_IO_CREATE_DEVICE_SECURE)(
    _In_ PDRIVER_OBJECT DriverObject,
    _In_ ULONG DeviceExtensionSize,
    _In_ PUNICODE_STRING DeviceName,
    _In_ DEVICE_TYPE DeviceType,
    _In_ ULONG DeviceCharacteristics,
    _In_ BOOLEAN Exclusive,
    _In_opt_ PSECURITY_DESCRIPTOR DeviceSecurityDescriptor,
    _Out_ PDEVICE_OBJECT *DeviceObject);

NTSTATUS DriverEntry(_In_ DRIVER_OBJECT* DriverObject, _In_ PUNICODE_STRING RegistryPath)
{
    UNREFERENCED_PARAMETER(RegistryPath);

    NTSTATUS status;
    PDEVICE_OBJECT dev = NULL;
    UNICODE_STRING devName = RTL_CONSTANT_STRING(GADGET_PERF_DEVICE_NAME);
    UNICODE_STRING linkName = RTL_CONSTANT_STRING(GADGET_PERF_LINK_NAME);

    /* ── CPU feature gate (must precede any RDMSR of 0xE7/0xE8) ── */
    int info[4];
    __cpuidex(info, 6, 0);
    g_gpAratAvailable = (info[2] & 0x1) != 0;
    if (!g_gpAratAvailable)
        DbgPrint("GadgetPerf: APERF/MPERF not supported by this CPU — IOCTL disabled\n");

    /* ── security descriptor: documented composition + hard validation ── */
    GP_SD_BLOB sdBlob;
    GpBuildWorldReadSd(&sdBlob);
    PSECURITY_DESCRIPTOR sd = NULL;
    if (RtlValidSecurityDescriptor((PSECURITY_DESCRIPTOR)&sdBlob))
        sd = (PSECURITY_DESCRIPTOR)&sdBlob;
    else
        DbgPrint("GadgetPerf: RtlValidSecurityDescriptor REJECTED the blob — default SD fallback\n");

    UNICODE_STRING fnName = RTL_CONSTANT_STRING(L"IoCreateDeviceSecure");
    PFN_IO_CREATE_DEVICE_SECURE pCreateSecure =
        (PFN_IO_CREATE_DEVICE_SECURE)MmGetSystemRoutineAddress(&fnName);

    if (pCreateSecure != NULL && sd != NULL)
    {
        status = pCreateSecure(DriverObject, 0, &devName, FILE_DEVICE_UNKNOWN,
                               FILE_DEVICE_SECURE_OPEN, FALSE, sd, &dev);
        if (!NT_SUCCESS(status))
        {
            /* never let a device-security hiccup take the machine down */
            DbgPrint("GadgetPerf: IoCreateDeviceSecure failed (%08x) — default SD fallback\n", status);
            dev = NULL;
            status = IoCreateDevice(DriverObject, 0, &devName, FILE_DEVICE_UNKNOWN,
                                    FILE_DEVICE_SECURE_OPEN, FALSE, &dev);
        }
    }
    else
    {
        status = IoCreateDevice(DriverObject, 0, &devName, FILE_DEVICE_UNKNOWN,
                                FILE_DEVICE_SECURE_OPEN, FALSE, &dev);
    }
    if (!NT_SUCCESS(status)) return status;

    dev->Flags &= ~DO_DEVICE_INITIALIZING;

    status = IoCreateSymbolicLink(&linkName, &devName);
    if (!NT_SUCCESS(status))
    {
        IoDeleteDevice(dev);
        return status;
    }

    DriverObject->MajorFunction[IRP_MJ_CREATE] = DispatchCreate;
    DriverObject->MajorFunction[IRP_MJ_DEVICE_CONTROL] = DispatchIoControl;
    DriverObject->DriverUnload = GadgetPerfUnload;

    DbgPrint("GadgetPerf: loaded — %u logical processors, ARAT=%u, device %wS\n",
             KeQueryActiveProcessorCountEx(ALL_PROCESSOR_GROUPS), g_gpAratAvailable,
             GADGET_PERF_LINK_NAME);
    return STATUS_SUCCESS;
}