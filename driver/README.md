# GadgetPerf — true per-core clock driver (optional)

A tiny legacy WDM kernel driver that exposes, per logical processor, the raw
**IA32_APERF (0xE8)** and **IA32_MPERF (0xE7)** MSR counters plus the current TSC —
the same data source CoreTemp uses. CpuMeter samples it and computes the true
effective clock of every core:

```
effective_MHz = (ΔAPERF / ΔMPERF) × TSC_MHz
```

(the TSC rate is calibrated in user mode from ΔTsc/Δwall-clock between calls).
Parked cores report 0 MHz, exactly like CoreTemp.

**Why a driver at all?** On boxes with VBS/Hyper-V, user-mode sources are unreliable:
PDH `Processor Frequency` returns a constant nominal value for every core, and CPUID
leaf 0x16 is masked by the hypervisor. Only kernel-mode MSR reads give the truth.

## Files

| File | Purpose |
|------|---------|
| `GadgetPerf.c` | The driver: one control device `\\.\GadgetPerf`, one IOCTL returning the counter snapshot |
| `Install-GadgetPerf.ps1` | One-shot elevated installer: builds, self-signs, trusts the cert, enables test signing, registers the auto-start service |

## Interface

- Device: `\\.\GadgetPerf` (symbolic link `\GLOBAL??\GadgetPerf`), created with a
  security descriptor granting **Everyone read access** (the counters are not
  sensitive; the driver has no write dispatch).
- IOCTL: `CTL_CODE(FILE_DEVICE_UNKNOWN, 0x820, METHOD_BUFFERED, FILE_ANY_ACCESS)`
  = `0x222080`. Output buffer (≥ `16 + 16·CpuCount` bytes):

```c
typedef struct _GADGET_PERF_DATA {
    ULONG           CpuCount;   // active logical processors
    ULONG           Reserved;
    ULONGLONG       Tsc;        // __rdtsc() at sample time
    // followed by CpuCount × { ULONGLONG Aperf; ULONGLONG Mperf; }
    //   indexed by logical processor number
} GADGET_PERF_DATA;
```

MSRs are read by pinning to each logical processor in turn
(`KeSetSystemAffinityThreadEx`) — cheap at 1 Hz.

## Building (manual)

Requires **VS 2022 Build Tools** (C++ x64) and the **Windows SDK/WDK** headers+libs
(`Include\<ver>\km`, `Lib\<ver>\km\x64`). From a Developer prompt for x64:

```bat
cl /c /Zl /Gs /Oxs /W3 GadgetPerf.c ^
   /I"%WindowsSdkDir%Include\<ver>\km" /I"%WindowsSdkDir%Include\<ver>\km\crt" ^
   /I"%WindowsSdkDir%Include\<ver>\shared" /D_AMD64_=1 /DAMD64 /DWINNT=1

set LIB=%WindowsSdkDir%Lib\<ver>\km\x64
link /DRIVER /SUBSYSTEM:NATIVE /ENTRY:DriverEntry /MACHINE:X64 /NODEFAULTLIB ^
     /OUT:GadgetPerf.sys GadgetPerf.obj ntoskrnl.lib hal.lib
```

Note: `IoCreateDeviceSecure` is exported by `ntoskrnl.exe` but missing from the WDK
import libraries — the driver resolves it dynamically via `MmGetSystemRoutineAddress`
(with a plain-`IoCreateDevice` fallback).

## Installing

Easiest (does everything below, including the certificate):

```powershell
# ELEVATED PowerShell
.\driver\Install-GadgetPerf.ps1
# then REBOOT — the driver only loads under test-signing mode
```

What the script does step by step:

1. Creates (or reuses) a self-signed code-signing certificate
   `CN=GadgetPerf Test Signing` in `LocalMachine\My` and trusts it in the
   **Trusted Root** + **Trusted Publisher** stores.
2. Compiles + links `GadgetPerf.sys` (commands above).
3. Signs it (`signtool sign /fd SHA256`) and verifies the signature.
4. Copies it to `C:\Program Files\GadgetPerf\GadgetPerf.sys`.
5. `bcdedit /set testsigning on` (requires the reboot to take effect; shows the
   desktop watermark until disabled).
6. Registers the kernel service **on demand** (never auto-start):
   `sc create GadgetPerf type= kernel start= demand binPath= "C:\Program Files\GadgetPerf\GadgetPerf.sys"`.
7. Nothing loads yet — activation is explicit and deliberate: `sc start GadgetPerf`.

### Why `demand` and never `auto` — incident 2026-12-10

A build of this driver registered with `start= auto` panicked the machine at
boot (BSOD 0x50 inside `nt!IoCreateDeviceSecure+0x44`, minidump
`121026-9437-01`) because of a malformed security descriptor. An auto-start
driver loads *before* you can react, so any defect in it makes Windows
unbootable. With `start= demand` the driver runs only when you explicitly
start it: a reboot is always a clean recovery, and a bad build costs you one
`sc stop GadgetPerf`.

**Repo rule: never register or re-enable this driver as auto-start, and never
load a build that has not passed the user-mode gates in `driver/SdTest.c`
plus MSVC `/analyze`.**

After `sc start GadgetPerf`, `sc query GadgetPerf` shows RUNNING and the device
is usable; CpuMeter picks it up automatically (no gadget changes needed). It
does NOT come back after a reboot by itself — by design; start it again, or
leave the estimated (PDH/heuristic) clocks.

After the reboot, `sc query GadgetPerf` shows RUNNING and `\\.\GadgetPerf` exists;
CpuMeter picks it up automatically (no gadget changes needed).

## Uninstalling

```powershell
sc.exe stop GadgetPerf
sc.exe delete GadgetPerf
Remove-Item 'C:\Program Files\GadgetPerf' -Recurse -Force
bcdedit /set testsigning off    # then reboot; removes the watermark
# optional: remove the cert from LocalMachine\My, Root and TrustedPublisher
```

## Notes & limitations

- **Test signing**: a self-signed kernel driver only loads while `testsigning` is
  ON. Turning it off makes the driver (and thus true per-core clocks) unavailable —
  CpuMeter silently falls back to PDH / the load-curve estimate. A production
  alternative is an EV certificate + Microsoft attestation signing (paid pipeline).
- MSRs are read per logical processor by thread pinning; on >64-logical/group
  systems the group handling would need extending (current target: ≤512 CPUs,
  single group — covers the known machines).
- The driver is read-only by design: no write IO control, no user-supplied buffer
  interpretation beyond the output size check.