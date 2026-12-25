# Digital Clock gadget (DigitalClock)

![Digital Clock](../../docs/screenshots/DigitalClock.png)


Shows:

- **Big clock** — `HH:MM` in bold, with `:SS` in the **same size but non-bold** (AM/PM shrinks in 12-hour mode)
- **Date line** — e.g. "Sun, 5 December, 2026" (short weekday shown before the date by default; it can also be placed after or hidden)
- **Info line** — Day-of-year, ISO week number and quarter (each optional)
- **Uptime** — system uptime since last boot ("UT Current: 0d 5h 30m 45s")

Right-click anywhere for the common menu: **Always on top**, **Auto-update**, **Scale**
(100–200%), **Opacity** (20–100%), **Options…**, **Exit**. Settings persist in
`%APPDATA%\DigitalClock\config.json`.

Options → **Format**: 12-hour clock, show seconds, show date, weekday position
(Hidden / Before date / After date).
Options → **Lines**: day-of-year / week (ISO) / quarter / uptime toggles.
Options → **NTP**: server used by the gadget's "Sync time" button.

## Build

Requires the .NET 8 SDK.

```powershell
dotnet build src\DigitalClock\DigitalClock.csproj -c Release
```

Output: `src\DigitalClock\bin\Release\net8.0-windows\DigitalClock.exe` (framework-dependent;
needs the .NET 8 Desktop Runtime to run). Publish with `.\release-csharp.ps1`.
