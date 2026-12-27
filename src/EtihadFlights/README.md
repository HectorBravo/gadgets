# Etihad Flights gadget (EtihadFlights)

![Etihad Flights](../../docs/screenshots/EtihadFlights.png)

Monitors upcoming Etihad trips — for **ID90/staff tickets** it shows the staff
travel **flight load and priority** data (the standby waitlist), and for regular
tickets the regular flight information.

Shows, per upcoming trip:

- **Trip header** — booking reference + orange/blue **STAFF** badge when the
  booking is a staff ticket
- **Flight details** — operating-airline badge (gold `EY`, blue for partner
  codeshares), flight number, aircraft type (link opens the aircraft page on
  etihad.com), departure/arrival **times and terminals**, non-stop/layover
  status and duration, on-board services
- **Live flight status** — acceptance/boarding/baggage state, with a coloured
  status pill (On time / Delayed / Cancelled / …) right of each flight line
- **LOAD** — two columns (Economy | Business) with capacity, booked (red when
  overbooked), checked-in, listed and open-for-staff counters. The counters are
  LIVE: the gadget clicks the load panel's own refresh control and captures the
  second (live) XHR — the first response is cached by the site and can be
  minutes stale.
- **LISTING** — staff priority listing merged across cabins: priority
  (economy/business), name, status (`Con`firmed / `Acc`epted / `Lis`ted /
  `Not` accepted), checked-in tick, seat. Confirmed/Accepted entries show no
  priority number and are always green — their seat is committed (counted in
  booked), so they do NOT consume the open-seat allotment. Non-confirmed staff
  rank from 1 after them; the verdict color then reflects the OPEN seats
  (capacity − booked): green within the open count, blue when paid no-shows at
  check-in close are needed, red when the checked-in count kicks them out. The
  seat column shows whatever the load & priority data provides (business can
  already have a confirmed seat for the first passenger). Your own row is
  highlighted in green.

Changed values **flash until you click the gadget** (a later update re-flashes
with the new value). The "updated HH:mm:ss" stamp moves at every stage that
lands data (trips, order/status, load), not only at cycle end. Data refreshes
every 5 minutes while a flight's check-in is open **or you are checked in and
not landed** (staff seat allocations keep landing until check-in closes), hourly
otherwise, plus a manual ⟳ refresh button.

## Login

The gadget logs in to etihad.com itself (WebView2): email + password, and the
one-time password is fetched automatically from Gmail (`GmailOtpEnabled`,
default on — same OAuth client as padel-bot, credentials at
`%LOCALAPPDATA%\EtihadFlights\google-credentials.json`). The browser session
is persisted, so OTP prompts are rare; a visual login window appears only when
the session needs re-authentication.

Right-click anywhere for the common menu: **Always on top**, **Auto-update**
(on by default — self-installs new releases), **Scale** (100–200%), **Opacity**
(20–100%), **Exit**. This gadget has no options window. Settings persist in
`%APPDATA%\EtihadFlights\config.json`.

## Build

Requires the .NET 8 SDK.

```powershell
dotnet build src\EtihadFlights\EtihadFlights.csproj -c Release
```

Output: `src\EtihadFlights\bin\Release\net8.0-windows\win-x64\EtihadFlights.exe`
(framework-dependent; needs the .NET 8 Desktop Runtime to run). Publish with
`.\release-csharp.ps1` from the repo root (`etihad-flights` slug).

## Dev mode

Set `"UseFixtures": true` in the config (or ship `fixtures\*.json` next to the
exe — a local file wins over the embedded ones) to render canned data without
touching the website. `GADGET_REFRESH_SEC=<n>` overrides the refresh interval
for testing.
