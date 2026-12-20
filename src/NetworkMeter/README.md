# Network Meter gadget (NetworkMeter)

![Network Meter](../../docs/screenshots/NetworkMeter.png)

Shows one block per selected network adapter, top to bottom:

- **Adapter name** (+ negotiated link speed, e.g. "1Gbps link")
- **IP** â€” the adapter's internal IPv4 ("â€”" when the link is down)
- **Link** speed (right-aligned; "Down" in red when the cable goes away)
- Wi-Fi line (SSID Â· channel, band right-aligned) when wireless
- **Private/Public** scope (left) and **â–² up / â–¼ down** rates (right)
- An auto-scaled two-line graph of up (green) and down (yellow) history â€” each
  graph has its OWN maximum, never a shared ceiling

Above the adapters:

- **External IP** line (orange link â€” click opens myip.com), showing "No connection"
  when there is no internet. It re-fetches on every link up/down transition (with
  delayed retries at +3/+8/+20 s so VPN/tunnel switches settle), every 5 minutes,
  and on demand (âŸ³).
- **Country** line â€” an embedded **flag image** (from flagcdn) next to the country name; the whole line is an orange link that opens that country in **Google Maps** in the default browser.
- **Last Change** line â€” when the external IP last changed
  ("Last Change 06 Dec 2026 18:33"); blinks on every update, including the
  first value after gadget start.
- **Speed Test** section â€” Run test / Test Externally links, live â–²/â–¼ rates with
  the `SPD` prefix, ping, loss and last-test timestamp.
- Orange toggles: **Hide/Show individual graphs** and **Filter low traffic**
  (an interface is shown only when â‰¥2 different seconds inside the history window
  exceed 2 KB/s).

The aggregate graph sums PHYSICAL adapters only â€” VPN/tunnel/virtual adapters
(WireGuard, Tailscale, VMware, â€¦) are excluded so a tunneled connection never
double-counts the traffic.

Right-click anywhere for the common menu: **Always on top**, **Auto-update**, **Scale**
(100â€“200%), **Opacity** (20â€“100%), **Optionsâ€¦**, **Exit**. Settings persist in
`%APPDATA%\NetworkMeter\config.json`.

Options â†’ **Interfaces**: tick the adapters to show (drag to reorder; the list
live-refreshes while the window is open, so a tunnel that just appeared is offered).
Options â†’ **Graphs**: graph height and history length.
Options â†’ **Units**: upload/download rate unit (Auto / GB/s / MB/s / KB/s).
Options â†’ **Misc**: "Show external IP line" toggle. (The low-traffic filter is not a
checkbox here â€” it is the toggle line on the gadget itself.)

## Build

Requires the .NET 8 SDK.

```powershell
dotnet build src\NetworkMeter\NetworkMeter.csproj -c Release
```

Output: `src\NetworkMeter\bin\Release\net8.0-windows\NetworkMeter.exe` (framework-dependent;
needs the .NET 8 Desktop Runtime to run). Publish with `.\release-csharp.ps1`.