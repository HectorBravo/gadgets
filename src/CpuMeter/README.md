# CPU Usage gadget (CpuMeter)

![CPU Usage](../../docs/screenshots/CpuMeter.png)


Shows, top to bottom:

- **CPU Usage** â€” total utilization % (green/yellow/red by load) + processor model
- **Per-processor blocks** â€” P/E/thread counts, per-class `P Base / P Turbo / E Base /
  E Turbo` (Intel Ark rated values for known chips), live `P CLK / E CLK` high+average
  effective clocks, and L1/L2/L3 cache sizes
- **Memory** â€” RAM / Commit / Swap used+total with % and usage bars, memory speed
- **Per-core rows** â€” `P/H/E n` label, load bar (2/3 of the bar space), clock bar
  (1/3, scaled 0 â†’ max turbo, coloured by clock step), live MHz and %; SMT threads
  show no clock (the silicon reports one clock per physical core)
- Mini history graph of total CPU load (fixed **0â€“100%** axis; the white top-right label is the max of the visible points)

Clock sources, in priority order:

1. **PDH** `Processor Information\Processor Frequency` - true per-logical values on
   non-VBS boxes; detected and discarded when it returns the constant nominal value
   under VBS/Hyper-V.
2. **Load-curve estimate** - idle ~40 MHz climbing to the class turbo with load, used
   whenever PDH cannot provide true values.

Right-click anywhere for the common menu: **Always on top**, **Auto-update**, **Scale**
(100â€“200%), **Opacity** (20â€“100%), **Optionsâ€¦**, **Exit**. The window drags by
its header and snaps to screen edges and other gadgets. Settings persist in
`%APPDATA%\CpuMeter\config.json`.

Options â†’ **General**: graph height and history length.

## Build

Requires the .NET 8 SDK.

```powershell
dotnet build src\CpuMeter\CpuMeter.csproj -c Release
```

Output: `src\CpuMeter\bin\Release\net8.0-windows\CpuMeter.exe` (framework-dependent;
needs the .NET 8 Desktop Runtime to run). Publish a new version with
`.\release-csharp.ps1` from the repo root â€” running copies then auto-update to it (Auto-update is on by default).

## Why there is no kernel driver

Per-core MHz came briefly from a signed APERF/MPERF kernel driver (the CoreTemp method).
It caused boot-time crashes and was **removed on 2026-12-10**: the gadget now uses only
user-mode sources, so it needs no elevation, no test signing and no reboot. The incident,
its root cause and the safety rules that came from it are documented in
[`../../ai/AI_TASKLOG.md`](../../ai/AI_TASKLOG.md) (task T25).
