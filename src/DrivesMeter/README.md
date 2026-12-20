# Drives Meter gadget (DrivesMeter)

![Drives Meter](../../docs/screenshots/DrivesMeter.png)


Shows, top to bottom:

- Orange toggles: **Hide/Show individual graphs** and **Filter low traffic** (a drive is shown only when â‰¥2 different seconds inside the history window exceed 2 KB/s)
- Then one block per configured drive:
  - **Drive letter** (+ volume label) and a usage **%** badge (green/yellow/red)
  - **Used / Free** space
  - **Total** space plus live **â–² read** / **â–¼ write** rates (MB/s)
  - A thin usage bar
  - An optional per-drive activity graph (reads green / writes yellow), each scaled to its own maximum
- At the bottom, an aggregated disk-activity graph across all shown drives

Right-click anywhere for the common menu: **Always on top**, **Auto-update**, **Scale**
(100â€“200%), **Opacity** (20â€“100%), **Optionsâ€¦**, **Exit**. The window drags by
its header and snaps to screen edges and other gadgets. Settings persist in
`%APPDATA%\DrivesMeter\config.json`.

Options â†’ **Drives**: tick the drives to show (drag to reorder; saved immediately).
Options â†’ **Graphs**: "Show aggregate graph", "Show per-drive graphs", "Filter low
traffic", graph height and history length.
Options â†’ **Units**: read/write rate unit (Auto / GB/s / MB/s / KB/s).

## Build

Requires the .NET 8 SDK.

```powershell
dotnet build src\DrivesMeter\DrivesMeter.csproj -c Release
```

Output: `src\DrivesMeter\bin\Release\net8.0-windows\DrivesMeter.exe` (framework-dependent;
needs the .NET 8 Desktop Runtime to run). Publish with `.\release-csharp.ps1`.
