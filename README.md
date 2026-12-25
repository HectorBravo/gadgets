# Desktop Gadgets (C#/WPF)

Native Windows desktop gadgets in the spirit of the Windows 7 Sidebar gadgets,
written in **C# / WPF** (`net8.0-windows`). Five independent apps share a common
base library (`src/GadgetCore`): borderless translucent window, drag-to-move with
snapping to screen edges and other gadgets, and a common right-click menu.

> The project was originally written in Rust (eframe/egui); that implementation
> has been fully replaced by this C#/WPF one and removed from the repo.

| Gadget | App | Description | README |
|--------|-----|-------------|--------|
| **cpu-meter** | `CpuMeter.exe` | Total CPU %, clock speed, RAM/swap (used/free/total + bars), per-core usage bars | [src/CpuMeter/README.md](src/CpuMeter/README.md) |
| **drives-meter** | `DrivesMeter.exe` | Per-drive used/free/total + read/write rates, aggregated activity graph | [src/DrivesMeter/README.md](src/DrivesMeter/README.md) |
| **network-meter** | `NetworkMeter.exe` | Per-NIC internal IP, TX/RX rates with auto-scaled dual-line graph, machine-wide external IP | [src/NetworkMeter/README.md](src/NetworkMeter/README.md) |
| **digital-clock** | `DigitalClock.exe` | Big clock with seconds, date, day-of-year/week/quarter lines, system uptime | [src/DigitalClock/README.md](src/DigitalClock/README.md) |
| **etihad-flights** | `EtihadFlights.exe` | Etihad trip monitor — flight details + ID90 staff standby load/priority listing | [src/EtihadFlights/README.md](src/EtihadFlights/README.md) |

## Screenshots

<table>
  <tr>
    <td align="center"><b>Network Meter</b><br><img src="docs/screenshots/NetworkMeter.png" width="190" alt="Network Meter"></td>
    <td align="center"><b>CPU Usage</b><br><img src="docs/screenshots/CpuMeter.png" width="190" alt="CPU Usage"></td>
  </tr>
  <tr>
    <td align="center"><b>Drives Meter</b><br><img src="docs/screenshots/DrivesMeter.png" width="190" alt="Drives Meter"></td>
    <td align="center"><b>Digital Clock</b><br><img src="docs/screenshots/DigitalClock.png" width="190" alt="Digital Clock"></td>
  </tr>
  <tr>
    <td align="center" colspan="2"><b>Etihad Flights</b><br><img src="docs/screenshots/EtihadFlights.png" width="190" alt="Etihad Flights"></td>
  </tr>
</table>

## Common right-click menu (every gadget)

- **Always on top** — toggle window topmost
- **Auto-update** — on by default: a newer GitHub Release is downloaded and
  self-installed automatically (relaunch included); with it off, a flashing
  **"New version available"** line appears instead and clicking it applies the update
- **Scale** — 100% / 125% / 150% / 200%
- **Opacity** — 20% / 40% / 60% / 80% / 100%
- **Options…** — opens the gadget options as a separate window (grayed out for
  gadgets that have none, e.g. Etihad Flights)
- **Exit**

## Layout

```text
src/
  GadgetCore/     shared base library (window, snap, menu, config, graph, updater)
  CpuMeter/       -> CpuMeter.exe
  DrivesMeter/    -> DrivesMeter.exe
  NetworkMeter/   -> NetworkMeter.exe
  DigitalClock/   -> DigitalClock.exe
  EtihadFlights/  -> EtihadFlights.exe
```

Each gadget keeps its settings in `%APPDATA%\<Gadget>\config.json` (settings only —
no runtime data is ever persisted). Gadgets discover each other and snap via
small rect files under `%TEMP%\RustGadgets\`.

## Building

Requires the **.NET 8 SDK**. Each app targets `net8.0-windows` with WPF.

```powershell
dotnet build src\CpuMeter\CpuMeter.csproj -c Release
# or publish a framework-dependent bundle:
dotnet publish src\CpuMeter\CpuMeter.csproj -c Release -o src\CpuMeter\bin\publish
```

The published apps are **framework-dependent**: the target machine needs the
**.NET 8 Desktop Runtime** installed. For a no-prerequisite single-file exe, use
the self-contained mode of the release script (see below).

### Deploying to `bin\` (standing convention)

> **After every change round, always publish and copy the generated binaries into
> the repo's top-level `bin\`** (the folder the user actually runs from), and
> SHA-verify each copy. Do not consider a round complete until `bin\` reflects it.

```powershell
foreach ($g in 'CpuMeter','NetworkMeter','DrivesMeter','DigitalClock','EtihadFlights') {
  dotnet publish "src\$g\$g.csproj" -c Release -r win-x64 --self-contained false `
    -p:PublishSingleFile=true -o "$env:TEMP\pub_$g"
  Copy-Item "$env:TEMP\pub_$g\$g.exe" "bin\$g.exe" -Force
  # verify: (Get-FileHash "$env:TEMP\pub_$g\$g.exe").Hash -eq (Get-FileHash "bin\$g.exe").Hash
}
```

If a gadget is running, close it first (or use the rename-swap trick) — a locked
exe will not copy. `bin\` also holds `speedtest.exe` / `speedtest.md` used by the
Network Meter's speed test.

### Testing a local build (MANDATORY for agents/tests)

> **A locally-built exe whose embedded release tag differs from the newest GitHub
> release will, on launch, immediately download that release and self-install it —
> silently reverting the local build in `bin\`.** This is the auto-update feature
> working as designed; it destroyed several test deployments before the escape
> hatch below existed (2026-12-24).

Every gadget therefore accepts a **temporary auto-update disable**, honoured for
that process only (nothing is persisted):

- command-line flags: `CpuMeter.exe --no-auto-update` (alias: `--no-update-check`)
- environment variable: `GADGET_NO_AUTO_UPDATE=1` (or `true`)

With it set, the gadget never checks GitHub, never shows "New version available",
and never self-installs — the manual ⟳ reports "Auto-update disabled for this run",
and a flashing **"Auto update disabled"** line shows below the build stamp.

**Rule:** when launching a freshly-built exe for testing or smoke checks, ALWAYS
pass `--no-auto-update` (alias `--no-update-check`, or set the env var for the
launch). Only launch plain (no flag) when you deliberately want the gadget to
update itself to the latest release. GitHub's releases list is CDN-cached ~60 s
after publishing: right after a publish an unflagged launch can see the PREVIOUS
release as "newer" and download it — keep the flag on for the first minute after
publishing.

### CpuMeter clock readings

Per-core effective clocks come from **PDH** (`Processor Information\Processor Frequency`)
when it reports true values, and from a **load-curve estimate** when the box runs with
VBS/Hyper-V (where PDH only returns the constant nominal frequency). No kernel driver is
needed or used: an earlier APERF/MPERF driver experiment caused boot-time crashes and was
deliberately removed on 2026-12-10 - the gadgets require no elevation, no test signing and
no reboot. The incident and its root cause are documented in [ai/AI_TASKLOG.md](ai/AI_TASKLOG.md)
(task T25).

## Releasing

`release-csharp.ps1` at the repo root builds, packages and publishes all five
gadgets to GitHub Releases with tags `<gadget>/<yyyyMMdd_HHmm>` (which the running
apps' update checker looks for):

```powershell
.\release-csharp.ps1                 # framework-dependent zips (small; needs .NET 8 Desktop Runtime)
.\release-csharp.ps1 -SelfContained  # one big self-contained single-file exe per gadget (no install needed)
```

Each release's zip is picked up automatically by all running copies of that
gadget: with **Auto-update** on (the default) they download and self-install it
and relaunch; with it off they flash a "New version available" line that applies
the update on click.

