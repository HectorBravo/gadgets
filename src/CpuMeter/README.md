# CPU Usage gadget (CpuMeter)

Shows, top to bottom:

- **CPU Usage** — total utilization % (green/yellow/red by load) + processor model
- **Per-processor blocks** — P/E/thread counts, per-class `P Base / P Turbo / E Base /
  E Turbo` (Intel Ark rated values for known chips), live `P CLK / E CLK` high+average
  effective clocks, and L1/L2/L3 cache sizes
- **Memory** — RAM / Commit / Swap used+total with % and usage bars, memory speed
- **Per-core rows** — `P/H/E n` label, load bar (2/3 of the bar space), clock bar
  (1/3, scaled 0 → max turbo, coloured by clock step), live MHz and %; SMT threads
  show no clock (the silicon reports one clock per physical core)
- Mini history graph of total CPU load

While the **GadgetPerf** driver (below) is not active, an orange guidance line
appears under the model name — clicking it runs the installer or enables test
signing (elevated), and a one-time notification window explains the situation.

Clock sources, in priority order:

1. **GadgetPerf kernel driver** — true per-logical-processor APERF/MPERF effective
   MHz (the CoreTemp method; works under VBS/Hyper-V).
2. **PDH** `Processor Information\Processor Frequency` — true on non-VBS boxes;
   detected-and-discarded when it returns the constant nominal value under VBS.
3. **Load-curve estimate** — idle ≈ 40 MHz climbing to the class turbo with load.

Right-click anywhere for the common menu: **Always on top**, **Scale**
(100–200%), **Opacity** (20–100%), **Options…**, **Exit**. The window drags by
its header and snaps to screen edges and other gadgets. Settings persist in
`%APPDATA%\CpuMeter\config.json`.

## Build

Requires the .NET 8 SDK.

```powershell
dotnet build src\CpuMeter\CpuMeter.csproj -c Release
```

Output: `src\CpuMeter\bin\Release\net8.0-windows\CpuMeter.exe` (framework-dependent;
needs the .NET 8 Desktop Runtime to run). Publish a new version with
`.\release-csharp.ps1` from the repo root — all running copies then offer a one-click update.

## GadgetPerf driver (optional — true per-core clocks)

The gadget works fully without it (fallback clocks above), but for the exact
per-core frequencies CoreTemp shows, install the optional **GadgetPerf** kernel
driver from the repo's `driver\` folder:

```powershell
# ELEVATED PowerShell, from the repo root
.\driver\Install-GadgetPerf.ps1
# then REBOOT
```

The installer builds `GadgetPerf.c` with the VS Build Tools + WDK, self-signs it,
trusts the certificate, enables Windows test signing and registers the auto-start
service. Details, manual build steps and uninstall: [../../driver/README.md](../../driver/README.md).