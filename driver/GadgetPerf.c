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

    MSRs are read by pinning the calling thread to each logical processor
    in turn (KeSetSystemAffinityThreadEx) — cheap at 1 Hz for ≤ 512 CPUs.

    The device is created with the system default SD; the one-time install
    script grants Everyone read access on \\.\GadgetPerf via Set-Acl so the
    non-elevated gadget can open it (the counters are not sensitive).

--*/

#include <ntddk.h>

#define GADGET_PERF_DEVICE_NAME  L"\\Device\\GadgetPerf"
#define GADGET_PERF_LINK_NAME    L"\\GLOBAL??\\GadgetPerf"

#define IOCTL_GADGET_PERF_CLOCKS CTL_CODE(FILE_DEVICE_UNKNOWN, 0x820, METHOD_BUFFERED, FILE_ANY_ACCESS)

#define GADGET_PERF_MAX_CPUS     512
#define GADGET_MSR_APERF         0xE8    /* IA32_APERF — actual core cycles   */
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

/* Read APERF+MPERF of ONE logical processor by pinning to it. */
static NTSTATUS ReadCpuCounters(ULONG cpu, PULONGLONG aperf, PULONGLONG mperf)
{
    KAFFINITY target = (KAFFINITY)(1ULL << cpu);
    KAFFINITY old = KeSetSystemAffinityThreadEx(target);
    *aperf = (ULONGLONG)__readmsr(GADGET_MSR_APERF);
    *mperf = (ULONGLONG)__readmsr(GADGET_MSR_MPERF);
    KeSetSystemAffinityThreadEx(old);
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
    else
    {
        ULONG count = KeQueryActiveProcessorCountEx(ALL_PROCESSOR_GROUPS);
        if (count > GADGET_PERF_MAX_CPUS) count = GADGET_PERF_MAX_CPUS;

        ULONG needed = FIELD_OFFSET(GADGET_PERF_DATA, Cpus) + count * sizeof(GADGET_PERF_CPU);
        if (sl->Parameters.DeviceIoControl.OutputBufferLength < needed)
        {
            status = STATUS_BUFFER_TOO_SMALL;
        }
        else
        {
            PGADGET_PERF_DATA data = (PGADGET_PERF_DATA)ExAllocatePoolWithQuotaTag(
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

/* Build a SELF-RELATIVE security descriptor granting GENERIC_READ to Everyone
   (S-1-1-0) so the non-elevated gadget can open \\.\GadgetPerf. The counters
   are not sensitive; writes are impossible (no write dispatch).
   Layout (all offsets from the SD start):
     [0]  Owner  -> 20   [4] Group -> 32   [8] Sacl -> 0   [12] Dacl -> 44
     [16] Control = SE_SELF_RELATIVE
     [20] Owner SID = World (12 bytes)      [32] Group SID = World (12 bytes)
     [44] ACL rev2, size 26, 1 ace          [50] ACE allowed, GENERIC_READ, World SID
*/
static NTSTATUS BuildOpenSd(PSECURITY_DESCRIPTOR* SdOut)
{
    static const UCHAR worldSid[12] = {
        0x01, 0x01,                                       /* rev=1, 1 subauth */
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00,               /* world authority  */
        0x00, 0x00, 0x00, 0x00                            /* subauth 0        */
    };
    const ULONG total = 68;
    PUCHAR sd = (PUCHAR)ExAllocatePoolWithQuotaTag(NonPagedPool, total, 'FPSD');
    if (sd == NULL) return STATUS_INSUFFICIENT_RESOURCES;
    RtlZeroMemory(sd, total);

    /* SECURITY_DESCRIPTOR header (self-relative: ULONG offsets) */
    *(PULONG)(sd + 0)  = 20;          /* Owner  */
    *(PULONG)(sd + 4)  = 32;          /* Group  */
    *(PULONG)(sd + 8)  = 0;           /* Sacl   */
    *(PULONG)(sd + 12) = 44;          /* Dacl   */
    *(PULONG)(sd + 16) = 0x00008000;  /* SE_SELF_RELATIVE */

    RtlCopyMemory(sd + 20, worldSid, 12);   /* Owner = World */
    RtlCopyMemory(sd + 32, worldSid, 12);   /* Group = World */

    /* ACL */
    sd[44] = 0x02;                          /* AclRevision 2 */
    sd[45] = 0x00;                          /* Sbz1 */
    *(PUSHORT)(sd + 46) = 26;               /* AclSize = 6 + 20 */
    *(PUSHORT)(sd + 48) = 1;                /* AceCount */

    /* ACCESS_ALLOWED_ACE: type, flags, mask, sid */
    sd[50] = 0x00;                          /* ACCESS_ALLOWED_ACE_TYPE */
    sd[51] = 0x00;                          /* AceFlags */
    *(PULONG)(sd + 52) = 0x80000000;        /* GENERIC_READ */
    RtlCopyMemory(sd + 56, worldSid, 12);

    *SdOut = (PSECURITY_DESCRIPTOR)sd;
    return STATUS_SUCCESS;
}

/* IoCreateDeviceSecure is EXPORTED by ntoskrnl.exe (ordinal 346) but is
   missing from the WDK import libraries, so it is resolved dynamically via
   MmGetSystemRoutineAddress — the standard technique for this situation.
   Falls back to plain IoCreateDevice (default SD) if resolution fails. */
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
    PSECURITY_DESCRIPTOR sd = NULL;
    UNICODE_STRING devName = RTL_CONSTANT_STRING(GADGET_PERF_DEVICE_NAME);
    UNICODE_STRING linkName = RTL_CONSTANT_STRING(GADGET_PERF_LINK_NAME);

    status = BuildOpenSd(&sd);
    if (!NT_SUCCESS(status)) return status;

    UNICODE_STRING fnName = RTL_CONSTANT_STRING(L"IoCreateDeviceSecure");
    PFN_IO_CREATE_DEVICE_SECURE pCreateSecure =
        (PFN_IO_CREATE_DEVICE_SECURE)MmGetSystemRoutineAddress(&fnName);
    if (pCreateSecure != NULL)
    {
        status = pCreateSecure(DriverObject, 0, &devName, FILE_DEVICE_UNKNOWN,
                               FILE_DEVICE_SECURE_OPEN, FALSE, sd, &dev);
    }
    else
    {
        status = IoCreateDevice(DriverObject, 0, &devName, FILE_DEVICE_UNKNOWN,
                                FILE_DEVICE_SECURE_OPEN, FALSE, &dev);
    }
    ExFreePool(sd);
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

    DbgPrint("GadgetPerf: loaded — %u logical processors, device %wS\n",
             KeQueryActiveProcessorCountEx(ALL_PROCESSOR_GROUPS), GADGET_PERF_LINK_NAME);
    return STATUS_SUCCESS;
}