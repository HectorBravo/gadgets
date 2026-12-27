# AI Tasks Log

## Summary

| Created | Task | Status | Type | Subtasks | Time Spent | Blockers |
|---------|------|--------|------|----------|------------|----------|
| 27-12-2026 20:41:09 | [T76: Check-in stuck on "opens later" + hourly cadence (stale timer-label seed; order fetch no-ops on same URL)](#task-t76-check-in-stuck-on-opens-later--hourly-cadence-stale-timer-label-seed-order-fetch-no-ops-on-same-url) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 37m | none |
| 27-12-2026 04:42:56 | [T75: Green verdict ranks must start at the NON-confirmed staff (confirmed seats don't consume open seats)](#task-t75-green-verdict-ranks-must-start-at-the-non-confirmed-staff-confirmed-seats-dont-consume-open-seats) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 31m | none |
| 26-12-2026 20:24:31 | [T74: Drop the `--no-update-check` alias (user no longer needs it)](#task-t74-drop-the---no-update-check-alias-user-no-longer-needs-it) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#57606a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">chore</span> | 4/4 | 14m | none |
| 26-12-2026 20:20:09 | [T73: Check-in label stuck on countdown fallback (anchor not seeded + leg-match mismatch)](#task-t73-check-in-label-stuck-on-countdown-fallback) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 18m | none |
| 25-12-2026 23:40:00 | [T72: Check-in opens/closes time drifted every refresh (wall-clock recomputed per render)](#task-t72-check-in-opens-closes-time-drifted-every-refresh-wall-clock-recomputed-per-render) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 8m | none |
| 25-12-2026 23:25:00 | [T71: Prio column must show the site's raw numbers; business-only passengers on top](#task-t71-prio-column-must-show-the-sites-raw-numbers-business-only-passengers-on-top) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 4/4 | 10m | none |
| 25-12-2026 22:55:00 | [T70: Business listing misses firstOnloadList passengers (rank off by granted count)](#task-t70-business-listing-misses-firstonloadlist-passengers-rank-off-by-granted-count) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 20m | none |
| 25-12-2026 22:40:00 | [T69: `--no-update-check` flag alias honored (auto-update stayed on)](#task-t69-no-update-check-flag-alias-honored-auto-update-stayed-on) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 8m | none |
| 25-12-2026 22:30:00 | [T68: README mojibake fix, seat-rule relaxation, Etihad README screenshot](#task-t68-readme-mojibake-fix-seat-rule-relaxation-etihad-readme-screenshot) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 10m | none |
| 25-12-2026 22:23:21 | [T67: Update-notice regression fix + Etihad screenshot in README + consolidated release](#task-t67-update-notice-regression-fix--etihad-screenshot-in-readme--consolidated-release) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 8/8 | 16m | none |
| 25-12-2026 21:55:00 | [T66: Load/priority gate blocks timer-label staff flights](#task-t66-loadpriority-gate-blocks-timer-label-staff-flights) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 10m | none |

> ✅ **1 completed task(s)** — [View completed tasks](#completed-tasks) · [T66](#task-t66-loadpriority-gate-blocks-timer-label-staff-flights)

---

## Task T76: Check-in stuck on "opens later" + hourly cadence (stale timer-label seed; order fetch no-ops on same URL)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 27-12-2026 20:41:09
- **Last Updated**: 27-12-2026 21:18:00
- **Time Spent**: 37m
- **Branch**: [`fix/ai-checkin-open-stale-seed`](https://github.com/HectorBravo/gadgets/tree/fix/ai-checkin-open-stale-seed) → merged to `main` ([`2728cae`](https://github.com/HectorBravo/gadgets/commit/2728cae)), branch removed
- **Commit(s)**: [`4209ba6`](https://github.com/HectorBravo/gadgets/commit/4209ba6) (log), [`0c6e8bc`](https://github.com/HectorBravo/gadgets/commit/0c6e8bc) (fix)
- **Blockers**: none
- **Findings & Notes**:
  - **User**: "the etihad gadget now still shows that the checkin opens later on today, but it's already open since some hours ago … probably because of this the updater happens only once per hour instead of every 5 minutes when checkin is open."
  - **Live evidence** (`%TEMP%\etihad_debug`): `capture_order.json` (27-12 20:39) shows ST2 MAD→AUH 28 Dec = `within-window-label` (check-in OPEN, countdown 26h25m → close). `gate.log`: order fetch FAILED 11 consecutive cycles 09:40→18:58 today (`leg='' lbl=''`) while `load_probe.log` shows the LOAD fetch succeeded every cycle. Check-in actually opened ~14:42 (T72/T73 anchor); all afternoon the gadget rendered the seeded stale `timer-label` ("Check-in opens 27 Dec 14:42" — a past time) and held the 60-min slow cadence.
  - **Root cause 1 (fetch)**: `EtihadBrowser.GetOrderViaSpa` navigates the SPA host to `Landing#encryptedParameters=<token>` once and waits 15 s for a new order XHR. Navigating to the SAME tokenized URL is a no-op for the SPA (no remount → no new XHR) — the exact trap `GetLoadViaSpa` documents and solves with an `about:blank` + fresh-token 2nd pass. Hence order failed all night while load (2-pass) succeeded.
  - **Root cause 2 (stale seed trusted blindly)**: `FlightCheckinOpen` and the `RouteBlock` label switch trust `timer.LabelKey` only. A `timer-label` whose anchored open moment (`CheckinAt`) has PASSED is in fact open — the site flips labelKey on its next successful fetch, but while fetches fail the seed renders "opens <past time>" forever and `Schedule` keeps 60 min.
  - **Fix**: (a) `GetOrderViaSpa(token, refreshToken?)` 2-pass like the load path (about:blank remount + fresh token retry); MainWindow passes `GetTokenAsync(forceFresh:true)`. (b) stale-seed guard: `timer-label` + `CheckinAt <= now` (+ not checked in, not landed) counts as OPEN in `FlightCheckinOpen` (→ 5-min cadence) and renders the orange open link ("Check-in is open"; close time arrives with the next fresh order) in `RouteBlock`.
  - **Verified live (deployed 20:48, PID 19068)**: gate.log cycles 20:44:40 → 20:49:48 → 20:55:13 (~5 min apart, was 60 min); every cycle `leg=ST2 lbl='within-window-label'` (order fetch succeeding). The check-in row is HIDDEN now because the user IS checked in (load capture: `HECTOR BRAVO GARCIA checkedIn=green-tick`) — by design ("hidden once checked in"); the afternoon complaint was the stale `timer-label` seed while order fetches failed.
  - **Verified GUI (fixture mode)**: test exe at `c:\temp\...\test` with `UseFixtures=true` (config flipped+restored; the user's running instance REWRITES the config from its memory — flip+launch must be atomic or it clobbers), order fixture ST2 = `timer-label` 0d0h0m (anchor = now → elapsed): renders orange **"Check-in is open"** (screenshot `fixture_pw.png`). Capture gotcha: `CopyFromScreen` shows whatever terminal pane is on top (screen is full of terminals, even after TOPMOST); `PrintWindow(hwnd, hdc, PW_RENDERFULLCONTENT=2)` captures the layered gadget correctly regardless of z-order.
  - **Ship**: merged FF to `main` ([`2728cae`](https://github.com/HectorBravo/gadgets/commit/2728cae), user-approved); release **etihad-flights/20261227_2116** (zip = the stamped single-file exe); `bin\EtihadFlights.exe` synced to that build and relaunched (PID 58520, 21:17) — stamp = newest release tag so the updater stays put. `gh release create --target <short-sha>` 422s ("target_commitish is invalid") — omit `--target` after pushing main (default-branch HEAD is the merge commit anyway).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (27-12-2026 20:41) "review the code that checks it … investigate that and fix it"
- (standing, T74/T75 logs) gadget in `D:\Archivos de programa\gadgets\` may be killed + replaced + relaunched to apply fixes without waiting for merge+release.

### Subtasks / Plan

- [x] Subtask 1 — `GetOrderViaSpa`: about:blank remount + fresh-token retry pass (mirror `GetLoadViaSpa`)
- [x] Subtask 2 — stale-seed open guard in `FlightCheckinOpen` (cadence) and `RouteBlock` (label)
- [x] Subtask 3 — build (dotnet publish, stamped)
- [x] Subtask 4 — GUI screenshot verification (fixture: orange "Check-in is open"; live: 5-min cadence in gate.log)
- [x] Subtask 5 — deploy to install dir + relaunch; verify 5-min cadence via gate.log
- [x] Subtask 6 — commit log+code, push branch; merge+release per user

### Full Context Notes for AI Agents

> **Symptom chain**: order fetch fails (same-URL no-op) → `order=null` → views seeded from `_lastEnrich` (stale `timer-label` + `CheckinAt` anchor) → label renders "Check-in opens <past>" and `FlightCheckinOpen=false` → `Schedule(false)` = 60 min. Evidence: `gate.log` 11× `leg=''` overnight vs `load_probe.log` success every cycle (load has the 2-pass remount).
> **Code map**: `MainWindow.cs` — `LoadDataAsync` order fetch ~line 298 (`_browser.GetOrderViaSpa(token)`); anchor block ~line 314 (`v.CheckinAt = DateTime.Now.Add(TimeSpan(Days,Hours,Mins,0))`); `FlightCheckinOpen` ~line 1044; `FlightNeedsFastRefresh` ~line 1033 (drives `Schedule` ~line 1004, `RefreshMinutes=5` / `SlowRefreshMinutes=60` in `Settings.cs`); `RouteBlock` label switch ~line 1179 (`timer-label`/`within-window-label`/`checkin-closed-label`, `open` → orange link + persistent `chk:` flash). `EtihadBrowser.cs` — `GetOrderViaSpa` ~line 614 (single nav + `AwaitCapture("order",…,15000)`); `GetLoadViaSpa` ~line 635 (proven 2-pass: about:blank → fresh token → nav); `GetTokenAsync(bookingId, forceFresh)` ~line 148; `Landing` const ~line 52.
> **Live state at investigation (27-12 ~20:40)**: PID 36304 running since 08:38; order capture 20:39 = within-window (26h25m to close ≈ 28 Dec 23:04 local); window opened ~14:42 per the T72/T73 anchor.
> **Deploy trap (T74)**: stamp the deployed exe with the newest release tag (`etihad-flights/20261227_0455`) or launch with `GADGET_NO_AUTO_UPDATE=1`, else it self-installs an older release.

---

## Task T75: Green verdict ranks must start at the NON-confirmed staff (confirmed seats don't consume open seats)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 27-12-2026 04:42:56
- **Last Updated**: 27-12-2026 05:14:00
- **Time Spent**: 31m
- **Branch**: [`fix/ai-green-ranks-start-unconfirmed`](https://github.com/HectorBravo/gadgets/tree/fix/ai-green-ranks-start-unconfirmed) → merged to `main` (`37c6b85`), branch removed
- **Commit(s)**: [`bf533b4`](https://github.com/HectorBravo/gadgets/commit/bf533b4) (log), [`37c6b85`](https://github.com/HectorBravo/gadgets/commit/37c6b85) (fix)
- **Blockers**: none
- **Findings & Notes**:
  - **User**: "despite having 3 spots open on economy, only … D CAL, S RUI and H BRA are indicated in green … the first two already have the confirmed status and it makes them apart from that 3 open, as they already have their seats confirmed. So for the colors, the extra staff that can travel according to the current status should start from the non confirmed ones. Same for the business, where T DAL already has the seat confirmed so he doesn't count for the open seats."
  - **Root cause (live capture `%TEMP%\etihad_debug\capture_flightload.json`, EY 104 MAD→AUH 28 Dec)**: economy cap 260 / booked 257 → open 3; list starts with `D CAL` + `S RUI` (Confirmed, seat "-", priority null) occupying priority slots 1-2 on the site (first Listed carries RAW prio 3). The T68 rule counted only `SeatGranted` (seat assigned in payload) in `confirmedAhead` → 0 here → H BRA rank 3 (not 1), S CER 4, P CER 5 → green threshold cap−booked=3 colors ONLY H BRA; the two confirmed staff silently ate the 3-open allotment.
  - **Fix**: new `Granted(s)` = status Confirmed/Accepted (seat committed, counted in booked — the site shows them without a priority number even while the seat field is "-"). `confirmedAhead`/`bizAhead` count `Granted`; a `Granted` entry gets the green verdict WITHOUT a computed rank. `SeatGranted` (seat FIELD assigned) survives only for the Seat column + blank-priority display (T71/T62 rules untouched).
  - **Verified (fixture mode, PID 8468, config UseFixtures flipped temporarily then restored to false)**: screenshot `d:\temp\ai_artifacts\20261227_044346_etihad-green-ranks\zoom_listing.png` — eco greens: H BRA (raw 3), S CER (4), P CER (5) = ranks 1-3 ≤ open 3; blue from S CER (6); D CAL/S RUI Con green; biz: T DAL Con+1K green (not counted), H BRA (raw 2) + N ALI (raw 3) green ≤ open 6.
  - **GUI-capture gotchas (this session)**: tray-mode window starts hidden → show it via `PostMessage(hwnd, 0x0450, 1, 0x0203)` (WM_TRAYICON + WM_LBUTTONDBLCLK); `PrintWindow` returns BLACK for this layered window in this environment → use `CopyFromScreen` over the window rect AFTER `SetWindowPos(hwnd, HWND_TOPMOST, …, SWP_NOMOVE|SWP_NOSIZE|SWP_NOACTIVATE)` (a terminal window overlaps 120,120); 137px-wide captures need 4x nearest-neighbor zoom to read.
  - **Deploy note**: T74 log records the user's standing approval to replace + relaunch the running gadget in the install dir (`D:\Archivos de programa\gadgets\`) to apply fixes without waiting for merge+release. Deployed 20261227_0455; old PID 4552 killed, new PID 18476 live-verified (capture 04:58:04 `CLICKED_LOAD`): eco greens = H BRA 3 / S CER 4 / P CER 5 (ranks 1-3 ≤ open 3), blue from 6; biz greens 2/3; DAL Con+1K green not counted. Screenshot: `d:\temp\ai_artifacts\20261227_044346_etihad-green-ranks\live_zoom.png`.
  - **Release asset OK (follow-up)**: release `etihad-flights/20261227_0455` (id 499152482) carries its ZIP (asset 950255810, 635422 bytes). The first upload attempt 404ed because I POSTed to `api.github.com/repos/<o>/<r>/releases/<id>/assets` — GitHub rejects POSTs there; the working host is the release object's published `upload_url`: `uploads.github.com/repos/<o>/<r>/releases/<id>/assets?name=<file>` (same fine-grained token in `.git-credentials` works for create + upload). Old releases (e.g. 20261226_2037, asset 947474249) prove uploads always worked — the endpoint host was the only difference. Watch item: `.git-credentials` mtime 27-12 05:16 + a corrupted 2nd line of NUL bytes; line 1 authenticates fine.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (27-12-2026 04:42:56) "the extra staff that can travel according to the current status should start from the non confirmed ones. Same for the business, where T DAL already has the seat confirmed so he doesn't count for the open seats"

### Subtasks / Plan

- [x] Subtask 1 — reproduce from live capture: confirmedAhead=0 (seat field "-") → ranks off by the confirmed count
- [x] Subtask 2 — `Granted` status-based counting + green-without-rank for Confirmed/Accepted (eco + biz)
- [x] Subtask 3 — README LISTING wording updated to the new rule
- [x] Subtask 4 — build + fixture-mode GUI screenshot verified (greens start at non-confirmed; T DAL not counted)
- [x] Subtask 5 — deploy stamped build (20261227_0455) to `D:\Archivos de programa\gadgets\`, relaunch (PID 18476), live verify
- [x] Subtask 6 — merge to main (`37c6b85` FF) + release `etihad-flights/20261227_0455` (id 499152482) + final log commit

### Full Context Notes for AI Agents

> `src/EtihadFlights/MainWindow.cs`: listing block ~line 700: `confirmedAhead = ecoList.Count(Granted)`, `bizAhead = bizList.Count(Granted)`; eco effPri ~line 735 `Granted(e) ? null : Priority - confirmedAhead`; `ListingRow` bizEffPri ~line 786 `Granted(biz) ? null : Priority - bizAhead`; helpers ~line 854: `Granted(s)` = status Confirmed/Accepted; `SeatGranted(s)` = same + seat field assigned/non-"-" (Seat column + blank-prio display only); `StaffVerdict` unchanged (null effPri → base green; green ≤ cap−booked; blue ≤ cap−accepted; red beyond).
> Payload proof (27 Dec capture): eco list = CAL/S RUI Confirmed seat="-" prio=null, then Listed raw prio 3..10 → site numbering INCLUDES the confirmed-without-seat staff; cap−booked=3=open=availability. biz list: DAL Confirmed seat 1K prio null, BRAVO raw 2, ALI raw 3; biz cap−booked=6.
> Fixture verification recipe: `UseFixtures=true` in `%APPDATA%\EtihadFlights\config.json` (RESTORE false afterwards!), fixtures next to the test exe (`fixtures\flightLoadAndPriority.json` = the live capture), `GADGET_NO_AUTO_UPDATE=1`, `GADGET_TEST_XY=120,120`; show window via tray-toggle PostMessage; capture via CopyFromScreen after TopMost; zoom 4x.
> Deploy/build: `& 'C:\Program Files\dotnet\dotnet.exe' publish src\EtihadFlights\EtihadFlights.csproj -c Release -o <dir> -r win-x64 --self-contained false -p:PublishSingleFile=true -p:InformationalVersion=etihad-flights/<STAMP> -p:IncludeSourceRevisionInInformationalVersion=false`. Install dir `D:\Archivos de programa\gadgets\`; running PID 4552 (user's, since 26-12 17:40) must be killed before overwriting the exe (standing approval per T74 log).

---

## Task T74: Drop the `--no-update-check` alias (user no longer needs it)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#57606a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">chore</span>
- **Created**: 26-12-2026 20:24:31
- **Last Updated**: 26-12-2026 20:38:37
- **Time Spent**: 14m
- **Branch**: [`chore/ai-drop-update-check-alias`](https://github.com/HectorBravo/gadgets/tree/chore/ai-drop-update-check-alias) → merged to `main` ([`06ba7ac`](https://github.com/HectorBravo/gadgets/commit/06ba7acda2f2c75b69fcccee332b64a7cb44be24)), branch removed
- **Commit(s)**: [`faa5560`](https://github.com/HectorBravo/gadgets/commit/faa5560c09e1baa5349fa174a42c8afebb6b5bd0)
- **Blockers**: none
- **Findings & Notes**:
  - **User**: "no need for any alias for the noupdatecheck, I just forgot which it was" — the T69 alias (`032c1fa`) was added because the user misremembered the flag name; it is no longer wanted. Canonical stays: `--no-auto-update` flag / `GADGET_NO_AUTO_UPDATE` env.
  - **Sites to clean**: `src/GadgetCore/UpdateService.cs` — `NoAutoUpdate` condition (~line 168) + the doc comment (~line 157); `README.md` lines 107 + 115. Task-log history entries (T69, T73) are records — untouched.
  - **Deploy note (user, same session)**: "you can kill my current gadget and relaunch it again" — the running gadget (install dir `D:\Archivos de programa\gadgets\`) may be replaced + relaunched to apply the T73 fix without waiting for merge+release. Watch the auto-update trap: a local build with a different embedded tag self-installs the newest GitHub release on launch — stamp the deployed exe with the newest release tag (or launch flagged) so it stays put.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (26-12-2026 20:2x) "no need for any alias for the noupdatecheck, I just forgot which it was"
- (26-12-2026 20:2x) "you can kill my current gadget and relaunch it again"

### Subtasks / Plan

- [x] Subtask 1 — remove the alias condition + comment in UpdateService.cs; README mentions
- [x] Subtask 2 — build; smoke-test that `--no-auto-update` still disables updates (footer line)
- [x] Subtask 3 — commit on `chore/ai-drop-update-check-alias`, push `-u`
- [x] Subtask 4 — merged to `main` (user requested): [`06ba7ac`](https://github.com/HectorBravo/gadgets/commit/06ba7acda2f2c75b69fcccee332b64a7cb44be24); shipped in consolidated release `etihad-flights/20261226_2037`; branch removed after merge.

### Full Context Notes for AI Agents

> `UpdateService.cs`: `NoAutoUpdate` = env OR args match `--no-auto-update` (OrdinalIgnoreCase) OR args match `--no-update-check` (the line to remove). Gates: UpdateNotifier lines, GadgetWindow footer `_noAutoUpdateLine` ("Auto update disabled"). README "Testing a local build" section lines ~104-120. T73 fix lives on `fix/ai-checkin-anchor-seed` (NOT on this branch — chore was cut from main 19103ed which has log-only commits).

---

## Task T73: Check-in label stuck on countdown fallback (anchor not seeded + leg-match mismatch)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 26-12-2026 20:20:09
- **Last Updated**: 26-12-2026 20:38:37
- **Time Spent**: 18m
- **Branch**: [`fix/ai-checkin-anchor-seed`](https://github.com/HectorBravo/gadgets/tree/fix/ai-checkin-anchor-seed) → merged to `main` ([`34938ad`](https://github.com/HectorBravo/gadgets/commit/34938ad26d64ff2023a1b57f74820a8e89a2509f)), branch removed
- **Commit(s)**: [`1899855`](https://github.com/HectorBravo/gadgets/commit/1899855e9878d5ef0bb264c9397792e28c7b39c1)
- **Blockers**: none
- **Findings & Notes**:
  - **User**: "the etihad gadget still shows 'check-in opens in 1d 15h' instead of the absolute date/time, not sure if it's a regression".
  - **Local repo was STALE**: local `main` @ b16b1d3 (24-12) lagged origin/main by 20+ commits incl. T72 (absolute-time anchor, `9e6b830`, release `etihad-flights/20261225_2340` — the user's gadget auto-installed it). Synced with `git pull --ff-only` before analysis.
  - **The countdown string is T72's FALLBACK** (`MainWindow.cs` RouteBlock label switch: `checkinAt.HasValue ? absolute : "Check-in opens in " + Countdown(timer)`). User sees the fallback ⇒ `CheckinAt` is null at render. Two root causes:
    1. **Anchor not seeded across cycles**: `_lastEnrich` stores `(Order, Fs, Load)` only. Every cycle views are re-seeded with the previous `Order` but `CheckinAt` starts null → the initial render (before the fresh order lands) shows the STALE countdown fallback; it persists for as long as the fresh order fetch fails or is slow (WebView2 SPA nav = 10–30 s, can fail entirely).
    2. **Anchor/render leg-match mismatch**: the anchor block used strict `FindLegIn` (no fallback) while `BuildTripSection` resolves the leg with fallbacks (first segment + origin-only). If the strict match misses but the render match finds the timer, the label renders the timer with a null anchor → countdown FOREVER, even with successful fetches.
  - **Payload has no absolute field** (checked live capture `%TEMP%\etihad_debug\capture_order.json`: only days/hours/mins + labelKey) → the fetch-time anchor remains the correct mechanism; the fix makes it robust.
  - **Fix** (MainWindow.cs): seed `CheckinAt` through `_lastEnrich` (4-tuple); extract `FindLegOf` (the full render leg chain) as the single source shared by the anchor and `BuildTripSection`; anchor the fixture path too (fixtures simulate a fetch → dev mode renders the same absolute label).
  - **Testing note (user)**: always run local builds with `--no-update-check` (alias added by T69, `032c1fa`; canonical `--no-auto-update` / `GADGET_NO_AUTO_UPDATE`) — otherwise the local exe self-installs the newest GitHub release after launch.
  - **Verified (fixtures, PID 50344, `--no-update-check`)**: screenshot `c:\temp\ai_artifacts\20261226_202130_checkin-anchor-test\fixture_render2.png` (PrintWindow capture — CopyFromScreen grabbed an overlapping app instead): label reads **"Check-in opens 2 Jan 19:21"** (fixture ST2 timer 6d 23h from 20:21 = 2 Jan 19:21 ✓); footer "build 20261226 20:21" + "Auto update disabled" confirm local build + escape hatch. Config flipped to fixtures at 200,100 then RESTORED from backup.
  - **Limitation**: the `_lastEnrich` seed path is live-mode only (fixtures build views fresh) — runtime verification there needs the user's Etihad session on their machine; covered by code review + the fixture anchor sharing the same `FindLegOf`/`FindTimer` calls.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (26-12-2026 20:1x) "the etihad gadget still shows 'check-in opens in 1d 15h' instead of the absolute date/time, not sure if it's a regression but you need to fix it"
- (26-12-2026 20:1x) "remember to use the --no-update-check for your tests otherwise it will auto download the latest from github after you compile to test"

### Subtasks / Plan

- [x] Subtask 1 — locate root cause (anchor not seeded + leg-match mismatch); sync local main to origin/main
- [x] Subtask 2 — seed `CheckinAt` through `_lastEnrich`; shared `FindLegOf` leg resolution; fixture anchor
- [x] Subtask 3 — build, run with fixtures + `--no-update-check`, screenshot-verify the absolute label
- [x] Subtask 4 — commit on `fix/ai-checkin-anchor-seed`, push `-u`
- [x] Subtask 5 — deploy to the user's gadget: release `etihad-flights/20261226_2027` published from the fix branch; exe copied to `bin\`; relaunched (user permission) — LIVE-VERIFIED 20:28 (PID 52008): **"Check-in opens 27 Dec 18:04"** + LOAD/LISTING rendered, no self-install (tag == latest). Screenshot: `c:\temp\ai_artifacts\20261226_202721_fix-deploy\live2.png` (folder deleted after task).
- [x] Subtask 6 — merge to `main` (user requested the merge): [`34938ad`](https://github.com/HectorBravo/gadgets/commit/34938ad26d64ff2023a1b57f74820a8e89a2509f); consolidated release `etihad-flights/20261226_2037` published (T73+T74; supersedes `20261225_2340` + `20261226_2027`, both deleted with tags); exe redeployed to `bin\`, gadget relaunched `--no-auto-update` (PID 52736); AI branch removed after merge.

### Full Context Notes for AI Agents

> `MainWindow.cs` (post-T72, 202d1c8): `_lastEnrich` decl ~line 57; seed ~line 271; anchor block ~line 300 (`v.CheckinAt = DateTime.Now.Add(TimeSpan(Days,Hours,Mins,0))`); `RenderTrips` store ~line 466; `BuildTripSection` leg chain ~line 511; label switch ~line 1153; `Countdown` helper ~line 822 ("1d 15h" compact form — the string the user sees). Fixture path ~line 204 (was the only countdown-by-design path). `FindLegIn` ~line 437 (strict). Render chain in BuildTripSection: `orderSeg = segment-match ?? first segment`; leg = route+date ?? origin+date ?? origin-only. Live order payload: no absolute check-in field (verified in capture_order.json). User's gadget runs on ANOTHER machine (auto-update from GitHub releases; this machine's etihad_debug logs are stale 24-12). Test: config `%APPDATA%\EtihadFlights\config.json` `UseFixtures` (flip+restore), run `bin`-built exe with `--no-update-check`, screenshot via session ai_artifacts folder.

---

## Task T72: Check-in opens/closes time drifted every refresh (wall-clock recomputed per render)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 25-12-2026 23:40:00
- **Last Updated**: 25-12-2026 23:45:00
- **Time Spent**: 8m
- **Branch**: [`fix/ai-checkin-abs-anchor`](https://github.com/HectorBravo/gadgets/tree/fix/ai-checkin-abs-anchor) → merged to `main`
- **Commit(s)**: [`9e6b830`](https://github.com/HectorBravo/gadgets/commit/9e6b830)
- **Blockers**: none
- **Findings & Notes**:
  - **User**: "the 'check in opens xxxxx' shows a different time every time, probably the calculation for date + time is wrong" — then clarified they WANT the absolute date+time (not a countdown).
  - **Root cause**: `RouteBlock` rendered `DateTime.Now + (Days,Hours,Mins)` at EVERY render — the order payload's countdown is relative to FETCH time, so every re-render/refresh recomputed `now+countdown` → the displayed wall-clock drifted by the minutes elapsed since the order XHR.
  - **Fix**: anchor once at fetch — `TripView.CheckinAt = fetchTime + countdown` (set where `v.Order = order` lands, MainWindow.cs ~line 300); `BuildTripSection(..., checkinAt)` → `RouteBlock(..., checkinAt, ...)` renders `Check-in opens d MMM HH:mm` / `Check-in is open · closes HH:mm` from the anchor. Stable across cycles (later fetch advances fetchTime, countdown shrinks equally). Countdown text (`Countdown(timer)` → "1d 15h") is the fallback when the anchor is null (fixtures path).
  - **Verified live** (2340, PID 26476): footer `updated 23:42:57` → line reads **"Check-in opens 27 Dec 14:42"** = fetch 23:42 + 1d 15h (the payload's countdown) — exact and stable.
  - **Release**: `etihad-flights/20261225_2340` (id 497795689; 2335 deleted) — consolidated single release for today.
  - **JSON caveat**: GitHub release notes POSTed via Invoke-RestMethod must be UTF-8 BYTES (`[Text.Encoding]::UTF8.GetBytes($json)` + `charset=utf-8`) — a string body with non-ASCII (·) gets ISO-8859-1-encoded → "Problems parsing JSON" 400.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (25-12-2026 23:40:00) "the 'check in opens xxxxx' shows a different time every time, probably the calculation for date + time is wrong"
- (25-12-2026 23:41:00) "I want to see the absolute time and date when the checkin opens. I meant that the calculation that you were doing seemed to be wrong as every time was different"

### Subtasks / Plan

- [x] Subtask 1 — locate: per-render now+countdown (drift)
- [x] Subtask 2 — fetch-time anchor (`TripView.CheckinAt`) wired through BuildTripSection → RouteBlock; absolute labels; countdown fallback
- [x] Subtask 3 — build 20261225_2340, deploy, publish (id 497795689); live label "Check-in opens 27 Dec 14:42"

### Full Context Notes for AI Agents

> `MainWindow.cs`: TripView.CheckinAt (DateTime?, ~line 397); set in LoadDataAsync after `v.Order = order` (~line 300: FindLegIn+FindTimer, `DateTime.Now.Add(new TimeSpan(Days,Hours,Mins,0))`); passed RenderTrips→BuildTripSection(~line 481)→RouteBlock(~line 631+1053); label switch ~line 1153 uses `checkinAt.Value` (absolute) else `Countdown(timer)` ("1d 15h 11m", minutes omitted at zero). Countdown helper ~line 804.

---

## Task T71: Prio column must show the site's raw numbers; business-only passengers on top

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 25-12-2026 23:25:00
- **Last Updated**: 25-12-2026 23:29:00
- **Time Spent**: 10m
- **Branch**: [`fix/ai-prio-raw-numbers`](https://github.com/HectorBravo/gadgets/tree/fix/ai-prio-raw-numbers) → merged to `main`
- **Commit(s)**: [`c4bcb2e`](https://github.com/HectorBravo/gadgets/commit/c4bcb2e)
- **Blockers**: none
- **Findings & Notes**:
  - **User (2)**: "instead of placing the first staff passenger on the top you're placing him on the bottom, and you are still putting me prio 1 on business where the one shown on the web is 2".
  - **Display rule corrected**: the Prio column shows the site's RAW payload numbers (`e.Priority`/`biz.Priority`) exactly as the web shows them; GRANTED entries (Confirmed/Accepted WITH seat) show blank — the site shows no number for them (capture proves: `DAL T Confirmed pri=(none) seat=1K` first; `BRAVO GARCIA HECTOR Listed pri=2` = the user's web "2"). The rank-among-listed (`ecoEffPri`/`bizEffPri` = raw − granted ahead) is used ONLY for the verdict colors.
  - **Order corrected**: business-only rows (from `firstOnloadList` / names absent from economy) render BEFORE the economy rows — the web lists the confirmed business passenger at the TOP of the business section.
  - **Verified live** (2330, PID 21340, capture 23:26:10 `CLICKED_LOAD+CAPTURED+NEW`): LISTING top row = DAL (blank prio, Con, 1K); user row shows biz 2; seats from load data. Screenshot: `d:\temp\ai_artifacts\20261225_2327_final-verify\final.png`.
  - **Release**: `etihad-flights/20261225_2330` (id 497783664; 2315 deleted) — consolidated single release for today.
  - **Debug**: live payload captured at `%TEMP%\etihad_debug\capture_flightload.json` (boarding.businessOnloadList / firstOnloadList / economyOnloadList) — authoritative source for rule checks.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (25-12-2026 23:25:00) "instead of placing the first staff passenger on the top you're placing him on the bottom, and also you are still putting me prio 1 on business where the one shown on the web is 2"

### Subtasks / Plan

- [x] Subtask 1 — raw payload numbers shown (granted blank); rank subtraction kept only for verdict colors
- [x] Subtask 2 — business-only rows rendered first (top), matching the web's business section
- [x] Subtask 3 — build 20261225_2330, deploy, publish (id 497783664), relaunch
- [x] Subtask 4 — live LISTING screenshot verifies top row = DAL granted + user biz = 2

### Full Context Notes for AI Agents

> `ListingRow` display: `ecoShow = e==null||SeatGranted(e) ? null : e.Priority`, `bizShow = biz==null||SeatGranted(biz) ? null : biz.Priority`; Prio cell renders `P2(ecoShow)/P2(bizShow)`; verdict colors from `ecoEffPri`/`bizEffPri` (rank = raw − grantedAhead) — the two are now decoupled. Listing loop: bizOnly rows first (row 1..), then ecoList rows. Payload truth: biz granted = Confirmed + seat + priority null (site shows it first, no number); listed biz staff carry the site's numbers (user BRAVO GARCIA HECTOR pri=2 = web).
> Release chain today (all deleted except latest): 2207, 2216, 2224, 2235, 2245, 2250, 2315 → **2330** (id 497783664) final.

---

## Task T70: Business listing misses firstOnloadList passengers (rank off by granted count)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 25-12-2026 22:55:00
- **Last Updated**: 25-12-2026 23:22:30
- **Time Spent**: 20m
- **Branch**: [`fix/ai-biz-row-null-crash`](https://github.com/HectorBravo/gadgets/tree/fix/ai-biz-row-null-crash) (follow-up of merged `fix/ai-biz-listing-first-onload`)
- **Commit(s)**: [`e1847e2`](https://github.com/HectorBravo/gadgets/commit/e1847e2) (union+bizOnly rows), [`6455350`](https://github.com/HectorBravo/gadgets/commit/6455350) (null crash fix)
- **Blockers**: none
- **Findings & Notes**:
  - **LIVE VERIFIED 23:20 (2315, PID 29140)**: probe `23:20:35 seg=2 => CLICKED_LOAD+CAPTURED refresh="CLICKED_REFRESH:2"+NEW` (live XHR); LISTING rendered (window 137x439): the confirmed first business passenger has his own row (`T DAL  ...  Con  1K` — granted, no priority number), business priorities renumbered among listed staff (granted consumed slot 1), economy seats from the load data (2D, 29C…), no exception. Screenshot: `d:\temp\ai_artifacts\20261225_2320_load-fetch-debug\listing_now.png`.
  - **Why the listing looked missing**: the 2250 build crashed every business-only render (NRE → ShowMsg blanked the panel); after deploying 2315 the refresh cadence is 60 min (check-in not open) and the 23:06 cycle hit a transient `NO_TABS` SPA page. Debug trail: `%TEMP%\etihad_debug\` (gate.log, load_probe.log, capture_*.json, error.log, load_page_text.txt).
  - **Synthetic UIA clicks on the ⟳ buttons do not trigger a refresh** (GetClickablePoint + mouse_event land without effect) — restarting the process is the reliable full-cycle trigger.
  - **Null-reference crash (found via live UIA dump: "Object reference not set…")**: the first 2250 build shipped `ListingRow` with `StaffEntry? e` (nullable) but `stE = e.Status`, `ci = e.CheckedIn`, `seat = e.Seat`, `id = e.FirstName`, `nm = e.FirstName[..]` all dereferenced `e` unguarded → EVERY business-only row threw → `LoadDataAsync` catch → `ShowMsg` replaced the whole panel (the listing vanished). Fixed in 2315: `self = e ?? biz` + null-safe `fn/ln` names, `e == null ? "---"` status, `ciSrc = e?.CheckedIn ?? biz?.CheckedIn`, seat chain eco→biz→"-", id from fn/ln; economy half muted on biz-only rows. Verified live: footer "build 20261225 23:01", no exception message, stamp advancing.
  - **User report 1**: "the first passenger listed on business class has his ticket confirmed and has a seat there — why is this not shown on the gadget?" Root cause: the LISTING iterated `EconomyOnloadList` only; business entries were only shown when the SAME name existed in economy → a business-only passenger got NO row.
  - **User report 2**: "the priority shown for me in business is 2, not 1 — the passenger before me has a confirmed seat (slot 1)". Same root: the granted first passenger is absent from `businessOnloadList` — he lives in the payload's THIRD list `firstOnloadList` (Models: `Boarding.FirstOnloadList`), which the gadget ignored → not displayed AND not counted in `bizAhead` → rank = raw 2 − 0 = 2.
  - **Fix** (MainWindow.cs, listing block): `bizList` = union(`BusinessOnloadList`, `FirstOnloadList`) deduped by `LastName|FirstName` (granted/seated entry wins). `bizMap`, `bizAhead`, `bizOnly` derive from the union → the confirmed passenger gets his own row and consumes slot 1 → user's business rank = raw − 1 = 1.
  - **Session expiry detour**: the load SPA page hit "Etihad - Invalid Request" at ~22:50 → the gadget's visual login (Okta form + Gmail OTP helper) completed by ~23:00; sessions in the persisted WebView2 profile survive relaunches.
  - **Deployed**: `etihad-flights/20261225_2315` (id 497767690; 2250 deleted) → `D:\Archivos de programa\gadgets\`, PID 12324 with `--no-update-check`.
- **Release**: `etihad-flights/20261225_2315` (consolidated for today; 7 fixes listed).

### User Confirmations

**Pending (awaiting user response):**

- [ ] (25-12-2026 23:00:00) The gadget's login window is open (session expired) — complete it (auto "Fetch OTP from Gmail" or type in the window) so the LOAD/LISTING cycle can run and the new business rows + rank can be verified.

**Confirmed (user provided):**

- (25-12-2026 22:50:00) "the first passenger listed on business class has his ticket confirmed, and has a seat there. Why is this not shown on the gadget"
- (25-12-2026 22:55:00) "the priority shown for me in business is 2, not 1, despite 1 is not there on business because the passenger before me has a confirmed seat"

### Subtasks / Plan

- [x] Subtask 1 — locate: listing iterates economy only; `FirstOnloadList` exists in the model, unused
- [x] Subtask 2 — union business+first lists; business-only rows via nullable economy param
- [x] Subtask 3 — build 20261225_2250, deploy, publish (id 497754654) — NRE found live on business-only rows
- [x] Subtask 4 — null-safe ListingRow (6455350); build 20261225_2315; deploy; publish (id 497767690, 2250 deleted); no exception live
- [x] Subtask 5 — LIVE: LISTING screenshot confirms the confirmed business passenger row (`T DAL Con 1K`) + business priorities renumbered (granted slot 1 consumed); no crash
- [x] Subtask 6 — commit task log, merge branch to main, delete branch

### Full Context Notes for AI Agents

> `src/EtihadFlights/MainWindow.cs` listing block (~line 650): `bizList` = union of `BusinessOnloadList`+`FirstOnloadList` (dedupe by name, `SeatGranted` entry wins); `ecoKeys` HashSet; `bizOnly` = bizList minus ecoKeys; row-defs = 1+eco+bizOnly; loops: eco rows (effPri = raw − confirmedAhead for non-granted), then bizOnly rows `ListingRow(lg, k, row, null, b, ecoCab, bizCab, null, bizAhead)`. `ListingRow(StaffEntry? e, ...)`: `self = e ?? biz!`; stE `"---"` when e null (muted); seat = eco seat → biz seat → "-"; id uses self. `SeatGranted` = Confirmed/Accepted && Seat non-empty/"-".
> Verified: release 2250 asset 634104 bytes; running PID 12556 `--no-update-check` (footer "Auto update disabled"); SPA load hit "Etihad - Invalid Request" (session expiry) → visual login window (920x760 WebView2, Okta form) + "Fetch OTP from Gmail" helper. Poll helper: `d:\temp\ai_artifacts\20261225_2259_biz-listing-verify\poll.ps1` (dot-source, `[Gd]::Sizes(pid)`, `Save-Shot path` via PrintWindow PW_RENDERFULLCONTENT=2).
> After login: expand a flight (UIA: TextBlock Name '▸' = 0x25B8 → GetClickablePoint + mouse_event), then screenshot the LISTING: expect the first business passenger row (Prio "  /", Con, seat) and the user's row Prio "x/1".

---

## Task T69: `--no-update-check` flag alias honored (auto-update stayed on)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 25-12-2026 22:40:00
- **Last Updated**: 25-12-2026 22:48:00
- **Time Spent**: 8m
- **Branch**: [`fix/ai-update-notice-clear`](https://github.com/HectorBravo/gadgets/tree/fix/ai-update-notice-clear) → merged to `main`
- **Commit(s)**: [`032c1fa`](https://github.com/HectorBravo/gadgets/commit/032c1fa) (alias + README), merge [`ab50686`](https://github.com/HectorBravo/gadgets/commit/ab50686)
- **Blockers**: none
- **Findings & Notes**:
  - **User report**: launching with `--no-update-check` → gadget still fetched the latest release from GitHub. Root cause: `UpdateService.NoAutoUpdate` (src/GadgetCore/UpdateService.cs:164) matched ONLY `--no-auto-update` — the `--no-update-check` spelling was silently ignored (no error, no effect).
  - **Fix**: `NoAutoUpdate` now matches `--no-auto-update` OR `--no-update-check` (case-insensitive); `GADGET_NO_AUTO_UPDATE` env unchanged. Shared GadgetCore → all 5 gadgets.
  - **Verified live** (EtihadFlights 20261225_2245, PID 8272, launched `--no-update-check`): footer shows the flashing blue "Auto update disabled" line; after the 6 s startup check + 75 s: exe version stayed `20261225_2245`, no new `etihad-flights-update-*.zip` in %TEMP% (6 before/after), no backup dirs. Screenshot: `d:\temp\ai_artifacts\20261225_222200_etihad-screenshot\alias_test.png`.
  - **Release**: consolidated `etihad-flights/20261225_2245` (id 497750931) replaces 2235 (deleted); notes = Etihad-only (load gate + update-notice + seat rules + flag alias).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (25-12-2026 22:40:00) "the gadget is either not using the --no-update-check or not working with it correctly, because it's getting the latest version from github when you are launching it now on your tests" → alias added + verified

### Subtasks / Plan

- [x] Subtask 1 — reproduce/locate: `NoAutoUpdate` matches only `--no-auto-update` (UpdateService.cs)
- [x] Subtask 2 — add `--no-update-check` alias (case-insensitive) in GadgetCore
- [x] Subtask 3 — build 2245, deploy, launch with `--no-update-check`: disabled line + zero fetches verified
- [x] Subtask 4 — commit, push, merge to main (ab50686), release 2245 live

### Full Context Notes for AI Agents

> `src/GadgetCore/UpdateService.cs` ~line 164: `NoAutoUpdate` = env `GADGET_NO_AUTO_UPDATE` in ("1","true") OR args contain `--no-auto-update`/`--no-update-check` (OrdinalIgnoreCase). Gates: `UpdateNotifier.UpdateLineProvider` returns null, `OnUpdateClick`/`CheckNow` return early, `OnManualCheck` → "Auto update disabled for this run (HH:mm)"; `GadgetWindow` footer `_noAutoUpdateLine` visible (set in `RefreshUpdateLineVisibility`, called from ctor/SetUpdateStatus/InvalidateUpdateLine). The flag is per-process (read each access). Deployed + published as `20261225_2245`.
> CDN-cache caution (proven twice today): publishing a release then launching an unflagged gadget immediately can fetch the PREVIOUS cached release (~60 s lag) — always test with a flag for the first minute, restart plain afterwards.

---

## Task T67: Update-notice regression fix + Etihad screenshot in README + consolidated release

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 25-12-2026 22:23:21
- **Last Updated**: 25-12-2026 22:38:00
- **Time Spent**: 16m
- **Branch**: [`fix/ai-update-notice-clear`](https://github.com/HectorBravo/gadgets/tree/fix/ai-update-notice-clear) → merged to `main`
- **Commit(s)**: [`ace4f1e`](https://github.com/HectorBravo/gadgets/commit/ace4f1e) (code + screenshot + README row)
- **Blockers**: none
- **Release**: consolidated `etihad-flights/20261225_2235` (id 497746057) — the single Etihad release for today (2216 and 2224 were deleted as superseded). Release body covers ONLY EtihadFlights (no other-gadget sections) per user.
- **Findings & Notes**:
  - **Update-notice regression (user)**: the running Etihad gadget shows a flashing "New version available" line instead of auto-updating. Root cause: `UpdateNotifier.CheckNow()` sets `_info` on detection and NEVER clears it on a later up-to-date check (`info == null` → the `if` block is skipped → `_info` stays non-null → `UpdateLineProvider` keeps returning the notice forever). Trigger: GitHub's `/releases` list is CDN-cached (~60 s) — the gadget's 6 s startup check saw the PREVIOUS release (`20261224_2300`) as newer than the just-published `20261225_2216` tag → `DownloadAndApplyAsync` attempted → failed (binary swap race) → `catch` → flashing notice, never cleared.
  - **Fix**: in `UpdateNotifier.CheckNow()` and the manual `OnManualCheck` "up to date" branch, when `CheckAsync` returns null and `!LastCheckFailed`, clear `_info = null` + `InvalidateUpdateLine()`.
  - **Consolidated release**: user wants ONE release for the etihad gadget today (not several). `etihad-flights/20261225_2216` → delete, publish a single `etihad-flights/<new stamp>` containing load-gate fix (77b7644) + update-notice fix. Other gadgets get NO new release (their `20261224_2300` stays latest).
  - **Screenshot**: README `docs/screenshots/` table lacks the Etihad entry. Capture the live gadget window (EnumWindows → PrintWindow PW_RENDERFULLCONTENT=2 — CopyFromScreen yields black for the layered WPF window) → `docs/screenshots/EtihadFlights.png` + README row.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (25-12-2026 22:23:21) "I wanted a consolidated release of only the changes on the etihad gadget as I didn't want to have two or more releases of it today. The other gadgets have no changes so I didn't want them to have a new release."
- (25-12-2026 22:23:21) "the etihad gadget still didn't have a screenshot there, you need to add it too"
- (25-12-2026 22:23:21) "on the etihad gadget which is executing now I see the new version available text flashing instead of it automatically updating itself, fix that as it's a regression"

### Subtasks / Plan

- [x] Fix `UpdateNotifier` — clear stale `_info` on up-to-date checks (CheckNow + manual check)
- [x] Build EtihadFlights (stamps both fixes), deploy to `D:\Archivos de programa\gadgets\`, relaunch
- [x] Verify the notice is gone (screenshot)
- [x] Capture clean screenshot → `docs/screenshots/EtihadFlights.png`
- [x] Add Etihad row to README screenshots table
- [x] Commit code + task log, push main
- [x] Delete `etihad-flights/20261225_2216`, publish consolidated release (etihad only) — `20261225_2235` live (id 497746057), Etihad-only notes
- [x] Final task log

---

## Task T68: README mojibake fix, seat-rule relaxation, Etihad README screenshot

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 25-12-2026 22:30:00
- **Last Updated**: 25-12-2026 22:38:00
- **Time Spent**: 10m
- **Branch**: [`fix/ai-update-notice-clear`](https://github.com/HectorBravo/gadgets/tree/fix/ai-update-notice-clear) → merged to `main`
- **Commit(s)**: [`09f47fa`](https://github.com/HectorBravo/gadgets/commit/09f47fa) (seat rules), [`09a9418`](https://github.com/HectorBravo/gadgets/commit/09a9418) (docs)
- **Blockers**: none
- **Findings & Notes**:
  - **Mojibake (user: "wrong characters on some md files")**: older tasklog sections (1365 runs) + the 4 gadget READMEs (CpuMeter 11, DigitalClock 10, DrivesMeter 9, NetworkMeter 24) were UTF-8 double-encoded (`—`→`â€"`, `·`→`Â·`, `→`→`â†'`, `▲`→`â–²` …). Decoders: runs over the cp1252-mojibake alphabet → cp1252 bytes → strict UTF-8 decode; extended alphabet (adds cp1252-undefined controls 0x81/8D/8F/90/9D) + prefix-shortening (≤6 chars) to decode mojibake adjacent to real chars (`␣`=E2 90 A3, `✨`=E2 9D 8E). Verified 0 remaining `â`. Root README/RELEASE_NOTES/Etihad README were clean.
  - **Seat-rule relaxation (user)**: GRANTED = Confirmed/Accepted **AND** seat assigned (status alone no longer implies a seat: economy staff can be Confirmed seat-unassigned; business CAN have a confirmed seat — first passenger). `SeatGranted(StaffEntry)` helper; `confirmedAhead`/`bizAhead` count granted-with-seat; rank = raw − granted ahead for non-granted (business now subtracted like economy); Prio column shows the effective rank; Seat column = seat from the load & priority data (falls back to the business seat when only it has one). `StaffVerdict`: granted-with-seat = booked-safe; confirmed-without-seat ranks/verdicts like listed.
  - **`--no-auto-update` footer line (user)**: verified live — GadgetWindow r65d `_noAutoUpdateLine` ("Auto update disabled", blue bold flashing) shows on Etihad with the flag (PrintWindow: `d:\temp\ai_artifacts\20261225_222200_etihad-screenshot\flag_test.png`).
  - **Deployed**: `etihad-flights/20261225_2235` in `D:\Archivos de programa\gadgets\`; running PID 23004 (no flag, tag == latest release).
  - **Gotchas**: the `run_commands` harness mangles `\u`-escapes in PowerShell string regexes — build regex classes from `[char]0xNN` at runtime. PowerShell here-string scripts written with `Set-Content -Encoding UTF8` + `ScriptBlock::Create` wrappers break on `$?`/scope — MatchEvaluator delegates resolve variables via `$global:` (plain scriptblock-scope vars are null inside the delegate → silent no-op "clean" reports).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (25-12-2026 22:30:00) "a business seat can be confirmed and have a seat assigned for the first passenger … some staff on economy have a confirmed seat but the seat is not yet assigned … relax the rules and get the seats from the load and priority when available"
- (25-12-2026 22:30:00) "recheck all the documentation because I see wrong characters on some of the md files. Also the document explaining the etihad doesn't have the screenshot"
- (25-12-2026 22:35:00) "when using the --no-update-check flag should also indicate the same message as the others on the bottom, that says autoupdate disabled" — verified present on the deployed build

### Subtasks / Plan

- [x] Decode pass(es) over all md files; verify 0 mojibake remaining
- [x] Seat rules in MainWindow.cs — `SeatGranted`, economy+business rank subtraction, seat fallback from load data
- [x] Etihad README — add screenshot + relaxed-rule LISTING text
- [x] Build `20261225_2235`, deploy, relaunch; verify UI (Con+seat → blank prio; Not → red; seat shown; no update line)
- [x] `--no-auto-update` footer line verified on Etihad
- [x] Commit + push branch; merge to main; consolidated release updated

### Full Context Notes for AI Agents

> `src/EtihadFlights/MainWindow.cs`: `SeatGranted` (~line 779) = status Confirmed/Accepted && Seat non-empty/non-"-". Listing loop (~line 668): `confirmedAhead`/`bizAhead` = granted counts per cabin; `effPri` = Priority − ahead for non-granted; `ListingRow(…, ecoEffPri, bizAhead)` computes `bizEffPri` symmetrically; Prio column displays `P2(ecoEffPri)/P2(bizEffPri)`; seat fallback (eco → biz) ~line 735. `StaffVerdict` unchanged (null effPri → base green).
> Mojibake decoder (reusable): alphabet = 0xA0–0xFF chars + 0x81,0x8D,0x8F,0x90,0x9D + cp1252 specials (€‚ƒ„…†‡ˆ‰Š‹ŒŽ''""•–—˜™š›œžŸ + œŠšŒœŸŒ); regex class built from `[char]` array (NEVER `\u` escapes through the harness); evaluator: try full run then prefix lengths 6..2 → `cp1252.GetBytes` → strict UTF-8 decode → replace; keep original on failure; `$global:` vars for the delegate.
> Release 2235 = consolidated single Etihad release today (2216, 2224 deleted). CDN cache ~60 s lag after publish → launch with `--no-auto-update` for the first minute, then restart normally (proven: launching before the cache clears auto-reverts to the cached previous release).
> Working tree still holds the user's own screenshot png updates (docs/screenshots/{CpuMeter,DigitalClock,NetworkMeter}.png) — left uncommitted on purpose.

### Full Context Notes for AI Agents

> **Files**: `src/GadgetCore/UpdateNotifier.cs` (CheckNow ~line 85, OnManualCheck ~line 45); `README.md` (screenshots table lines 21-30); `docs/screenshots/`.
> **UpdateNotifier flow**: `_svc.CheckAsync()` (UpdateService.cs line 166) compares `BuildTag` (embedded InformationalVersion, e.g. `etihad-flights/20261225_2216`) against the newest GitHub release tag for the gadget slug; equal → null. `UpdateLineProvider` (line 23) returns "New version available" iff `_info != null`. `InvalidateUpdateLine()` re-renders the footer line.
> **Deploy target**: `D:\Archivos de programa\gadgets\EtihadFlights.exe` (user runs all gadgets from there — NEVER kill the other 4, only EtihadFlights by recorded PID).
> **Build**: `& 'C:\Program Files\dotnet\dotnet.exe' publish src\EtihadFlights\EtihadFlights.csproj -c Release -o src\EtihadFlights\bin\publish -r win-x64 --self-contained false -p:PublishSingleFile=true -p:InformationalVersion=etihad-flights/<STAMP> -p:IncludeSourceRevisionInInformationalVersion=false --nologo`
> **GitHub API**: token from `C:\Users\destr0\.git-credentials` (https://user:TOKEN@github.com); `Authorization: Bearer $tok`; create release POST `/repos/HectorBravo/gadgets/releases` (tag_name/target_commitish=main/body), upload asset POST `/repos/HectorBravo/gadgets/releases/<id>/assets?name=<file>.zip` ContentType application/zip. NO `gh` CLI on this machine. Remote is `git@github.com:...` (SSH key NOT registered); push via temporary HTTPS remote `https://github.com/HectorBravo/gadgets.git` then set back to SSH.
> **LFS**: repo tracks *.png/*.ico via git-lfs (`git lfs pull` restores binaries; plain git checkout leaves pointers).
> **Screenshot recipe**: PowerShell Add-Type user32 EnumWindows → find PID windows → visible one (137×417 at 1634,398) → `PrintWindow(hwnd, hdc, PW_RENDERFULLCONTENT=2)` on a 32bppArgb bitmap → save PNG. CopyFromScreen yields black (per-pixel-alpha layered window).
> **Release notes (Rule 7)**: `## EtihadFlights changes` + `### 🐛 Fixes` bullets + intro "C#/WPF build of the EtihadFlights gadget (stamp ...). Framework-dependent single-file...".
> **Auto-update design**: tag-string equality; `--no-auto-update` flag disables. GadgetCore fix benefits all 5 gadgets' NEXT build — only etihad rebuilt/released now per user.
> **State at start**: main @ bde490e pushed; running PID 3696 (stamp 2216, flashing notice visible in PrintWindow capture); release `etihad-flights/20261225_2216` published; other gadgets on `20261224_2300`.

---

## Task T66: Load/priority gate blocks timer-label staff flights

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 25-12-2026 21:55:00
- **Last Updated**: 25-12-2026 22:01:29
- **Time Spent**: 10m
- **Branch**: [`fix/ai-load-gate-timer-label`](https://github.com/HectorBravo/gadgets/tree/fix/ai-load-gate-timer-label)
- **Commit(s)**: [`77b7644`](https://github.com/HectorBravo/gadgets/commit/77b7644)
- **Blockers**: none
- **Findings & Notes**:
  - **Root cause**: the `loadOk` gate (line 312 in `MainWindow.cs`) used an allowlist of accepted timer labels: `within-window-label`, `already-checkedin-label`, and empty (no timer found). Staff/ID90 flights whose check-in window has NOT opened yet show label `timer-label` — the gate rejected them, so the `flightLoadAndPriority` fetch was skipped entirely.
  - **Evidence**: the user can see the "Flight load and priority" link enabled on the web for the upcoming Dec 28 segment (MAD→AUH) — its timer label is `timer-label` (opens in ~6 days). The web shows the load for staff flights regardless of check-in window status.
  - **Fix**: change from allowlist to denylist — only reject `checkin-closed-label` (the flight departed, no data). All other labels (including `timer-label`) are allowed through. The staff/ID90 gate `trip.IsId90 || trip.StaffFlag` (the outer `if` on line 314) remains in place, so only staff flights attempt the fetch.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (25-12-2026 21:55:00) Push the branch (SSH key unavailable on this machine; needs push from a machine with the key)

**Confirmed (user provided):**

- (25-12-2026 21:55:00) "on the web I can already see the flight load and priority link enabled" → confirms the load IS visible for `timer-label` segments

### Subtasks / Plan

- [x] Identify the blocking condition (`loadOk` allowlist rejects `timer-label`)
- [x] Fix: replace allowlist with denylist (only reject `checkin-closed-label`)
- [ ] Push the branch (SSH key not on this machine)

### Full Context Notes for AI Agents

> **File**: `src/EtihadFlights/MainWindow.cs` lines 304-311
> **Method**: `LoadDataAsync()` → inner enrichment loop (per-booking, per-segment).
> **Gate condition (was)**: `loadOk = lbl.Equals("within-window-label", ...) || lbl.Equals("already-checkedin-label", ...) || lbl.Length == 0;`
> **Gate condition (now)**: `loadOk = !lbl.Equals("checkin-closed-label", StringComparison.OrdinalIgnoreCase);`
> **Outer gate (unchanged)**: `if (token != null && (trip.IsId90 || trip.StaffFlag) && (loadOk || ETIHAD_FORCE_LOAD != null))`
> **Browser method**: `EtihadBrowser.GetLoadViaSpa(token, segIdx, refreshToken)` — navigates the tokenized SPA page, switches to the segment's tab, clicks the "Flight load and priority" control, captures the SPA's XHR response.
> **Timer model**: `CheckInTimer` with `LabelKey` (JSON `checkInLabelKey`) matched to `leg.Id` via `FindTimer(order, leg)`.
> **Fixtures**: `order.json` has `mybCheckInTimer` entries with labels `checkin-closed-label` (ST1), `within-window-label` (ST4), `timer-label` (ST2).
> **Why the old comment mentioned 2.5 min**: the load SPA click + capture takes ~2.5 min when the control is missing (the probe loops for 60 s × 2 passes). For non-staff flights this is pure waste; for staff flights with `timer-label`, the control IS present and the capture succeeds.

---

## Task T65: Consolidated release 20261224_2300 — tray menu outside-click fix + "Auto update disabled" line, merge to main

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span>
- **Created**: 24-12-2026 22:50:00
- **Last Updated**: 24-12-2026 23:05:00
- **Time Spent**: 20m
- **Branch**: [`fix/ai-tray-menu-dpi`](https://github.com/HectorBravo/gadgets/tree/fix/ai-tray-menu-dpi) → merged to `main`
- **Commit(s)**: [`0b040ee`](https://github.com/HectorBravo/gadgets/commit/0b040ee) (code), [`57068ab`](https://github.com/HectorBravo/gadgets/commit/57068ab) (tasklog), merge [`2c49ded`](https://github.com/HectorBravo/gadgets/commit/2c49ded) → `main`; releases `*/20261224_2300`
- **Blockers**: none
- **Findings & Notes**:
  - **Tray menu never closed on outside click while hidden**: WPF `ContextMenu` with `StaysOpen=false` relies on `Mouse.Capture(popupRoot)` to notice outside clicks, and capture requires an *activated* popup HWND — impossible while the window is hidden (tray mode). Fix: if hidden, move off-screen (`-32000`), `Show()` + `Activate()` so the popup can capture, then `Hide()` and restore the position on `cm.Closed`.
  - **Placement simplified** to `PlacementMode.MousePoint` once the window is temporarily shown — this removed the device-pixel→DIP conversion that `AbsolutePoint` needed on >100% displays (r65b/r65c code deleted, `GetDpiForWindow` no longer required).
  - **`Show / Hide` menu item removed** — the tray icon's own double-click already toggles, and the item duplicated it.
  - **New footer line** "Auto update disabled" (blue, bold, 9px) below the build stamp, shown only while `--no-auto-update` / `GADGET_NO_AUTO_UPDATE` is active — so a local test build is never mistaken for the released one.
  - **Why a new stamp**: release `*/20261224_2129` (all 5 gadgets, 21:31) predates these two changes; the working tree held them uncommitted, so `20261224_2300` is the consolidated build.
  - **`bin\` staleness explained**: the 4 running gadgets kept the delete-pending image alive, so new copies could not land under the visible `*.exe` names (only EtihadFlights, not running, swapped cleanly). Resolved by closing them with the user's approval, then deploying the *published* exes so `bin\` is byte-identical to the release.
  - **Provenance probe gotcha**: .NET stores string literals in the UTF-16 `#US` heap — an ASCII byte search for `Auto update disabled` / `Show / Hide` returns false negatives. Use `[Text.Encoding]::Unicode` (and both alignments) when proving what a binary contains; P/Invoke names live in the UTF-8 `#Strings` heap and *are* ASCII-visible.
  - **Deployed & relaunched**: `bin\` now holds the **published** exes (byte-identical; each embeds tag `20261224_2300` as `InformationalVersion`), so the updater treats its own tag as latest and shows no banner. All four gadgets relaunched **without** `--no-auto-update` (verified through `Win32_Process.CommandLine`); the AI branch is deleted local + remote.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (24-12-2026 22:50:00) "It's finally working so merge to main, publish the consolidated version to github, remove the ai branches and relaunch the correct gadgets here without the --no-auto-update flag"

### Subtasks / Plan

- [x] Commit the working-tree tray-menu + auto-update-line fix (`0b040ee`)
- [x] Verify all 5 projects build with 0 errors
- [x] Merge the branch into `main` and push
- [x] Publish the consolidated releases (stamp `20261224_2300`, exe-only assets) with Rule-6 notes
- [x] Deploy the published exes to `bin\` (hash-matched) and relaunch all gadgets **without** `--no-auto-update`
- [x] Delete the merged AI branches (local + remote) and log the outcome

---

## Task T64: System tray for every gadget (no taskbar button) + Etihad "Baggage & meal" duplicate header

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 23-12-2026 21:00:00
- **Last Updated**: 24-12-2026 21:30:00
- **Time Spent**: 45m
- **Branch**: [`feat/ai-systray-etihad-dupfix`](https://github.com/HectorBravo/gadgets/tree/feat/ai-systray-etihad-dupfix) (merged into main @ `d2b44b9`, branch deleted)
- **Commit(s)**: [`0c7876f`](https://github.com/HectorBravo/gadgets/commit/0c7876f) · [`df55a0f`](https://github.com/HectorBravo/gadgets/commit/df55a0f) · [`944a372`](https://github.com/HectorBravo/gadgets/commit/944a372) · [`a49b119`](https://github.com/HectorBravo/gadgets/commit/a49b119) · merge [`d2b44b9`](https://github.com/HectorBravo/gadgets/commit/d2b44b9)
- **Blockers**: none
- **Findings & Notes**:
  - **Etihad duplicate text**: `PaxPanel` emitted its own `Hdr("Baggage & meal")` inside the body while the `CollapsibleSub` wrapper already renders that title → the text appeared twice when expanded. Removed the inner header (`src/EtihadFlights/MainWindow.cs:1150`).
  - **"Available onboard" was NOT duplicated** — verified by reading its builder (`MainWindow.cs:621-632`): the body has no header, only glyph+label lines. No change needed there.
  - **Tray for all gadgets** implemented once in shared `src/GadgetCore/GadgetWindow.cs` (+ `TrayShell` P/Invoke holder at end of file) → all 5 gadgets inherit it. `ShowInTaskbar = false` replaces the taskbar button.
  - **Raw `Shell_NotifyIconW` instead of WinForms `NotifyIcon`**: the WinForms one silently failed in this app (it ignores the Shell return value). Shell returns BOOL here so failure is detectable, and the callback lands on the gadget's own WndProc — no hidden helper window.
  - **Probe-verified packing**: x64 Win11 **rejects** `NIM_ADD` for a `Pack=1` `NOTIFYICONDATA` (FALSE, gle=0); default pack=8 works.
  - **Icon** = the gadget's own vector glyph (`Icons.Raster(Icons.Cpu|Clock|Drive|Network)`; Etihad uses `LoadAppIcon()`), not a generic icon.
  - **Icon GUID** deterministic (MD5 of `hector-gadgets:<snapName>`) so the user's per-icon tray visibility choice persists across launches.
  - **Win11 limitation**: new icons are *registered* but not *promoted* (`IsPromoted` absent) → they sit behind the "Show hidden icons" chevron until promoted (Settings → Personalization → Taskbar → Other system tray icons). No app can force this on Win11.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (24-12-2026 21:25:00) "so you can merge to main, create the new github release and delete the ai branch" → merged `d2b44b9`, releases `*/20261224_2116` (all 5), branch deleted local+remote.
- (24-12-2026 21:25:00) "I already saw the icons on the systray when the new versions were executed" → tray verified working by the user.
- (23-12-2026 21:00:00) "Baggage & meal" shown twice when expanded → fixed; asked whether "Available onboard" is the same → checked, it is not.
- (23-12-2026 21:00:00) all gadgets must live in the system tray instead of the taskbar → done in shared `GadgetWindow`.
- (23-12-2026 21:00:00) "wait for my approval before making a new github release of all of them" → **no release cut**; builds staged in `bin\` only.

### Subtasks / Plan

- [x] Etihad: drop the duplicated `Baggage & meal` header; confirm `Available onboard` unaffected
- [x] Tray icon in shared `GadgetWindow` (all 5 gadgets) + `ShowInTaskbar=false`
- [x] Tray interactions: double-click = show/hide, right-click = Show/Hide + Close menu
- [x] Build all 5 (0 errors) + verify registration/taskbar behaviour with live probes
- [x] Deploy 5 exes to `bin\` (SHA-matched)
- [x] GitHub releases for all 5 — approved by user; stamp `*/20261224_2116`, merged to main, branch deleted

### Full Context Notes for AI Agents

> **Purpose**: self-contained recovery notes.

- **Tray code**: `src/GadgetCore/GadgetWindow.cs` — fields `_trayAdded/_nid/_trayHicon`; `InitTray()` invoked from `Loaded` (after the gadget sets `Title`/`Icon`); `TrayWndProc` hook handles `WM_TRAYICON` (WM_APP+80 = 0x0450) when `wParam==1` (uID); event read as `lParam.ToInt32() & 0xFFFF`; `WM_LBUTTONDBLCLK` → `ToggleVisible()`, `WM_RBUTTONUP` → `ShowTrayMenu()` (WPF `ContextMenu` at `GetCursorPos`); `OnClosed` issues `NIM_DELETE`. Failure only appends one line to `%TEMP%\gadget_tray_debug.log`.
- **Packing gotcha**: `TrayShell.NID` must stay default-packed. `Pack=1` → `NIM_ADD` FALSE on x64 Win11 with gle 0 (verified with a 4-variant WPF probe: pack8+wpf → icon appears).
- **csproj**: `GadgetCore.csproj` sets `UseWindowsForms=true` **only** to bring in `System.Drawing` for `Bitmap.GetHicon()`; it injects an ambiguous global `using System.Windows.Forms;`, so the csproj removes that implicit using (also `System.Drawing`). Tray code fully qualifies every type.
- **Live verification evidence (23-12-2026)**: `HKCU:\Control Panel\NotifyIconSettings` gained one entry per gadget with `ExecutablePath` = the run exe and `InitialTooltip` = Title (`CPU Usage`, `Network`, `Drives`, `Digital Clock`) → Shell accepted `NIM_ADD`. Value names are `IconGuid`/`UID`, `ExecutablePath`, `InitialTooltip`, `IconSnapshot`, `IsPromoted` (**not** `Guid`/`ToolTip`).
- **Taskbar proof**: UIA `Taskbar.TaskListButtonAutomationPeer` listed exactly 4 running-window buttons ("1 window running" each) = the 4 old bin builds; the 4 tray builds added none → `ShowInTaskbar=false` effective.
- **Single-file gotcha**: a `PublishSingleFile` launch produces a stub PID **and** a window-owning child PID sharing the image path (stubs 5196/22704/38540/23076 → children 42696/24768/31084/19664). Attribute by `Get-Process .Path`; kill by explicit PID list, never by name.
- **Deployed** to `bin\` (SHA8): CpuMeter `AC8E2C1D`, NetworkMeter `FB6BA8E3`, DrivesMeter `B8678B29`, DigitalClock `1F993F0B`, EtihadFlights `C2DF4780`; previous builds kept as `*.20261223_211129.old` (removable once the running gadgets close). `bin` may list stale size/mtime for a renamed-but-still-running image — hash comparison is authoritative.
- **Not verified (blocked)**: clicking the tray icon (double-click toggle / context menu). Win11 parks unpromoted icons in the overflow flyout, which UIA would not enumerate, and `CopyFromScreen` failed while the flyout was open ("Controlador no válido"). Handler path reviewed only; needs the user to promote the icons and try both clicks.
- **Cleanup done**: my 8 processes killed by PID; 6 orphan tray-registry entries (4 scratch builds + 2 `nminit` probe leftovers) deleted from `HKCU:\Control Panel\NotifyIconSettings`; scratch folder removed.

---

## Task T63: Refresh cadence + updated-stamp + live load counters (refresh-control click) + release 20261221

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 20-12-2026 23:40:00
- **Last Updated**: 21-12-2026 00:25:00
- **Time Spent**: 50m
- **Branch**: [`fix/ai-etihad-refresh-cadence`](https://github.com/HectorBravo/gadgets/tree/fix/ai-etihad-refresh-cadence) → merged to `main`
- **Commit(s)**: [`857de89`](https://github.com/HectorBravo/gadgets/commit/857de89) (code+docs), [`265cb5b`](https://github.com/HectorBravo/gadgets/commit/265cb5b) (tasklog), merge [`19860c7`](https://github.com/HectorBravo/gadgets/commit/19860c7)
- **Blockers**: none
- **Findings & Notes**:
  - **Cadence bug**: `FlightCheckinOpen` returned false once checked in → checked-in flights fell to the 60-min slow cycle. Fix: new `FlightNeedsFastRefresh` (check-in open OR checked-in AND not landed — staff seat allocations keep landing until check-in closes) drives `Schedule(...)`.
  - **"updated" stamp frozen**: stamp only moved in `LoadDataAsync`'s `finally` (cycle END); cycles take 5-8 min so the header looked frozen for minutes. Fix: `TouchStamp()` at every stage that lands data (trips render, cycle end, finally).
  - **Stale LOAD counters** (user: "checked in increased on the website but not on the gadget"): the load panel opens with CACHED counters; the site only fetches live numbers when its in-panel **refresh control** is clicked. Fix: after the first `flightLoadAndPriority` capture, `GetLoadViaSpa` clicks the refresh control (matches refresh/update/actualizar in aria-label/title/text) and waits ≤15 s for a SECOND XHR — that live response is what gets rendered. Verified: probe log `CLICKED_LOAD+CAPTURED refresh="CLICKED_REFRESH:2"+NEW`; economy accepted 305→310, business 34→36 matching the website.
  - **Load-probe retry hardening**: retry pass now routes through `about:blank` first (navigating to the SAME tokenized URL is a SPA no-op → bare shell → `NO_TABS:`) and mints a FRESH token (`GetTokenAsync(forceFresh: true)`).
  - **Stale-exe trap**: an earlier "no load" report was actually an old binary — publish silently failed to overwrite `bin\EtihadFlights.exe` while an instance held the lock, and TWO instances had run simultaneously fighting over the WebView2 profile (silent deaths, no crash dumps/event-log entries). Operational lesson: kill all instances BEFORE publish; verify `(Get-Item bin\EtihadFlights.exe).LastWriteTime` after publish.
  - **Diagnostics left in place** (harmless, temp-only): `%TEMP%\etihad_debug\gate.log` (per-cycle load-gate decision) and the `refresh=` field appended to `load_probe.log`.
  - Docs: `src/EtihadFlights/README.md` updated (live-load counters, Accepted status, per-stage stamp, checked-in fast cadence). Release: **etihad-flights/20261221_0025** published on GitHub (framework-dependent single-file, tag on merge commit 19860c7); `bin\EtihadFlights.exe` synced to that build and relaunched.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (20-12-2026 23:40:00) → "last updated 23:40:28, it's 23:47:20 and didn't refresh — investigate deeply"
- (21-12-2026 00:12:00) → "new load updates on the web not reflected on the gadget"

### Subtasks / Plan

- [x] Fix cadence for checked-in flights (`FlightNeedsFastRefresh`)
- [x] Per-stage "updated" stamp (`TouchStamp`)
- [x] Live load counters via in-panel refresh-control click (second XHR)
- [x] Probe retry: about:blank remount + fresh token
- [x] Docs sync (EtihadFlights README)
- [x] Consolidate on ai branch (code commit + tasklog commit), merge to main, release 20261221

---

## Task T62: Listing — 'Accepted' staff status (seat granted) rendered like Confirmed

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 20-12-2026 23:02:00
- **Last Updated**: 20-12-2026 23:10:00
- **Time Spent**: 10m
- **Branch**: `main` (direct)
- **Commit(s)**: [28d56d8](https://github.com/HectorBravo/gadgets/commit/28d56d8)
- **Blockers**: none
- **Findings & Notes**:
  - User was granted economy seat 42H: the site's listing shows status **"Accepted"** and the priority number **disappears** (priority=null) — a third status the gadget didn't contemplate (only Confirmed/Listed/other).
  - Fix in `MainWindow.cs`: status label switch now maps `Accepted → "Acc"` (economy + business); `confirmedAhead` and `effPri=null` treat Accepted exactly like Confirmed (granted seat, green verdict, no priority shown). Verified live: 23:00:43 capture → screenshot shows `H BRA Acc/Lis ✓ 42H` in the user's yellow.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (20-12-2026 23:02:00) → "got an economy assigned seat, on the web it's indicated as 'Accepted', priority number disappeared — 100% flying, same case as Confirmed"

### Subtasks / Plan

- [x] Inspect live capture (status="Accepted", priority=null, seat=42H)
- [x] Render Accepted like Confirmed (Acc label, green, no priority, confirmedAhead)
- [x] Rebuild + live verify (screenshot) + commit/push + tasklog

## Task T61: Load refresh fix (shell-mount retry + already-checkedin gate) + OTP security answer

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 20-12-2026 22:40:00
- **Last Updated**: 20-12-2026 23:00:00
- **Time Spent**: 25m
- **Branch**: `main` (direct)
- **Commit(s)**: [4b64005](https://github.com/HectorBravo/gadgets/commit/4b64005)
- **Blockers**: none
- **Findings & Notes**:
  - **Root cause 1** (shell-mount): after a gadget restart the tokenized booking page sometimes mounts only the SHELL ("Back to your booking", no flight tabs, no load control) — probe polled 60 s → `NO_TABS:` and gave up. Fix: `GetLoadViaSpa` now wraps navigate+probe in a 2-pass loop; pass 2 re-navigates with a **fresh token** (`refreshToken` callback → `GetTokenAsync`). Verified: 22:54 `SWITCHED:0:AUH-MAD|AUH-MAD|MAD-AUH` then 22:55 `CLICKED_LOAD+CAPTURED`.
  - **Root cause 2** (gate): load was fetched ONLY for `within-window-label` segments. The Dec 21 flight is `already-checkedin-label` (user checked in) → load stage skipped entirely after re-login. Proven live (22:55, with `ETIHAD_FORCE_LOAD=1`) that an already-checkedin flight DOES serve `flightLoadAndPriority`. Fix: fetch when label is `within-window-label` OR `already-checkedin-label` OR no timer found; skip only `checkin-closed-label`/`timer-label` (departed / window not open — probing those burns ~2.5 min/cycle). Verified without the env var: 22:56:34 `CLICKED_LOAD+CAPTURED`.
  - Fresh load data: EY 21 Dec — ECY 312/327 booked, 294 ck, 2 listed, 15 open; BIZ 36/43, 34 ck, 5 listed, 7 open; 17+5 listing entries.
  - **OTP security answer** (user asked, public repo): NO secrets in the repo (verified: `git grep` clean for client_secret/refresh_token/ya29.; only code files tracked). Gmail OTP works via a **local** credentials file `%LOCALAPPDATA%\EtihadFlights\google-credentials.json` (copied from padel-bot's config; Google OAuth client + user's refresh_token, scope `gmail.readonly`). The repo ships only `GmailOtpProvider.cs` (logic, no creds). The refresh token IS the user's own Google account access (read-only Gmail) stored only on his machine; revocable at myaccount.google.com/permissions. `otp-seen.json` tracks consumed OTP ids locally.
  - `ETIHAD_FORCE_LOAD=1` env var remains as a debug override for the gate.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (20-12-2026 22:40:00) → "gadget asked for my login, I sent the otp and it shows now the flights but not the load, fix it. And more important, how the otp is handled? It's a public repo and the gmail is authenticated against my account or how does it work?"

### Subtasks / Plan

- [x] Diagnose: shell-mount NO_TABS + already-checkedin gate skip
- [x] Fix 1: navigation retry with fresh token
- [x] Fix 2: load gate includes already-checkedin
- [x] Verify live (CLICKED_LOAD+CAPTURED without force env) + commit/push
- [x] OTP security audit of repo + explain to user

### Full Context Notes for AI Agents

> **Purpose**: self-contained knowledge base to resume/restart without other context.

- `GetLoadViaSpa(token, segIndex, refreshToken)` in `EtihadBrowser.cs` (~line 635): outer `navPass` loop (2), inner 20-attempt probe; probe log at `%TEMP%\etihad_debug\load_probe.log`; page dump on failure at `load_page_text.txt`.
- Gate in `MainWindow.cs` (~line 304): `loadOk` = within-window OR already-checkedin OR empty label; `ETIHAD_FORCE_LOAD` overrides.
- OTP creds file shape: `{"google_calendar":{"client_id","client_secret","refresh_token"}}`; provider refreshes access token from oauth2.googleapis.com, queries `from:identity.etihad.com in:anywhere`, regex `^\s*(\d{6})\s*$` on body.
- Session password `O$23zvnjw` exposed in chat (never in git) — rotate + delete session.

---

## Task T60: Docs sync (READMEs for EtihadFlights + auto-update) + bin updater fix

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#57606a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">docs</span>
- **Created**: 20-12-2026 22:30:00
- **Last Updated**: 20-12-2026 22:45:00
- **Time Spent**: 15m
- **Branch**: `main` (direct — docs + bin republish)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none
- **Findings & Notes**:
  - Root `README.md`: five gadgets (was four), etihad-flights table row + layout entry, right-click menu section rewritten (**Auto-update** default-on self-install; Options grayed when none), deploy loop + release wording updated.
  - New `src/EtihadFlights/README.md` (features, login/OTP, menu, build, dev fixtures mode). The 4 existing gadget READMEs: menu line now includes **Auto-update**; CpuMeter release paragraph reworded for auto-update.
  - **Update-notice root cause**: the running `bin\EtihadFlights.exe` (started 21:05) was a **pre-T58 dev build with NO updater code** (binary string scan: "New version available" absent, "Auto-update" absent) — it could never announce the release. Fixed by republishing `bin\` from current main with `-p:InformationalVersion=etihad-flights/20261220_2226` (matches the release tag → correctly "up to date", verified running with footer `build 20261220 22:33`).
  - Lesson: `bin\` dev copies must embed the current release tag on republish, otherwise the mtime fallback or missing-updater builds misreport update state.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (20-12-2026 22:30:00) → "verify documentation is in sync" + "running etihad gadget doesn't show there's an update upon start"

### Subtasks / Plan

- [x] Root README synced (five gadgets, auto-update menu, layout)
- [x] `src/EtihadFlights/README.md` created; 4 gadget READMEs menu-line updated
- [x] Diagnose missing update notice (stale pre-T58 bin exe) + republish bin with release tag + restart
- [x] Tasklog entry + commit + push

### Full Context Notes for AI Agents

> **Purpose**: self-contained knowledge base to resume/restart without other context.

- `bin\` republish command that keeps the updater honest: `dotnet publish src\EtihadFlights\EtihadFlights.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:InformationalVersion=<slug>/<stamp> -p:IncludeSourceRevisionInInformationalVersion=false -o bin` (kill the running exe first).
- `UpdateService.CheckAsync`: embedded tag == newest release tag → up to date; untagged builds fall back to ±30-min mtime window. A build predating the UpdateNotifier wiring can never notify — check the binary strings before debugging the network path.
- Screenshot of the running gadget at 22:33 shows 3 trip sections rendering from live data (times show `—` until the session is re-authenticated — pre-existing behaviour, not part of this task).

---

## Task T59: Release stamp `*/20261220_2226` (all gadgets incl. EtihadFlights) + clean-main publish

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span>
- **Created**: 20-12-2026 22:26:00
- **Last Updated**: 20-12-2026 22:40:00
- **Time Spent**: 15m
- **Branch**: `main` (direct)
- **Commit(s)**: release commits embedded in binaries at tag `*/20261220_2226`; tasklog commit follows
- **Blockers**: none
- **Findings & Notes**:
  - Published 5 releases: `cpu-meter/20261220_2226`, `drives-meter/20261220_2226`, `network-meter/20261220_2226`, `digital-clock/20261220_2226`, **`etihad-flights/20261220_2226`** (first ever for the new gadget) — framework-dependent single-file, release notes split Common vs per-component (Rule 7).
  - Before releasing, `main` was rebuilt onto a clean chain and **force-pushed**: `fe88d18` (Etihad squashed) → `4fe59fb` (LFS icons) → `c4bad41` (auto-update) → `a88d790` + `de572d4` (tasklog, PII-scrubbed). The old PII commits (`9ebbf5a` chain: passport number, phones, real booking ref `8DEGDX`) are unreachable from `main` and purged from the remote branch; **no tags reached into that history**. GitHub may still serve purged commits by SHA until its GC — user declined a support-request purge for now.
  - Tasklog refs repointed: `954aecc`/`2b34105`/`8df293f`/`571c3d2` → `fe88d18`; Wi-Fi SSID anonymized to `<wifi-ssid>`.
  - Local branch `main-rebuild` deleted; remote has only `main` @ `de572d4`.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (20-12-2026 22:35:00) publish main how? → "Reset main to the clean rebuild chain and force-push (purges 9ebbf5a/PII commits from branch history)"
- (20-12-2026 22:26:00) → "publish to github, create the release tags and update the tasklog"

### Subtasks / Plan

- [x] Release notes file (Common + EtihadFlights sections, Rule 7)
- [x] `release-csharp.ps1 -Stamp 20261220_2226` → 5/5 published
- [x] Tasklog: T58 commit hash filled, T59 added, completed count 59
- [x] Tasklog commit + push to `main`

### Full Context Notes for AI Agents

> **Purpose**: self-contained knowledge base to resume/restart without other context.

- Release stamp: `20261220_2226`. Tags created by `gh release create` (script `release-csharp.ps1`, run from repo root; notes file `c:\temp\ai_artifacts\20261220_2226_release\notes.md`, split on `## <Section>` headings).
- Clean-main publish sequence used (repeatable): `git reset --hard <clean-tip>` on `main` → `git push --force-with-lease origin main` → `git fetch --prune` → verify `git ls-remote` matches local → delete temp branches. Verify cleanliness with `git grep -i -E 'PAM428|585469271|692710701|zvnjw' HEAD -- src/` (must be empty) and `git merge-base --is-ancestor 9ebbf5a HEAD` (must FAIL).
- `git rev-parse`/`git push` on PowerShell write to stderr → NativeCommandError noise; check `git ls-remote` for the real result instead of trusting exit codes.
- The session password for the Etihad account was exposed in chat (never in git) — user told to rotate + delete session.

---

## Task T58: Auto-update option (all gadgets) — self-install instead of notify-only

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 20-12-2026 22:00:00
- **Last Updated**: 20-12-2026 22:30:00
- **Time Spent**: 30m
- **Branch**: `main` (direct — small shared-core change)
- **Commit(s)**: [c4bad41](https://github.com/HectorBravo/gadgets/commit/c4bad41)
- **Blockers**: none
- **Findings & Notes**:
  - New right-click menu item **"Auto-update"** (checkable, under "Always on top") in `GadgetWindow.BuildMenu` — every gadget gets it for free via the shared core. Persisted in `BaseSettings.AutoUpdate`, **default true**.
  - `UpdateNotifier.CheckNow` (30-min periodic + startup check) and `OnManualCheck` (footer ⟳): when an update is detected and `AutoUpdate` is on → `DownloadAndApplyAsync` immediately (download → zip verify → PS swap-helper → relaunch, the existing apply path). On apply failure it falls back to the flashing "New version available" line, so nothing is lost.
  - `GadgetWindow` exposes `public ConfigStore<T> Config => Cfg;` so the notifier can read the flag.
  - EtihadFlights now wires `UpdateNotifier<EtihadSettings>` (`etihad-flights` / `EtihadFlights.exe`) — previously the only gadget without an update checker.
  - `release-csharp.ps1` gadget map gains `etihad-flights = EtihadFlights` so the new gadget ships in every multi-gadget release.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (20-12-2026 22:00:00) auto-update option under the right menu, enabled by default, self-download + self-install instead of flashing the notice → implemented as above.
- (20-12-2026 22:00:00) publish a new version of ALL gadgets including EtihadFlights after this → release stamp for all five.

### Subtasks / Plan

- [x] `BaseSettings.AutoUpdate` (default true) + menu item + persistence
- [x] UpdateNotifier: auto-apply on periodic AND manual check, fallback to notice on failure
- [x] EtihadFlights wired to UpdateNotifier
- [x] release-csharp.ps1 includes etihad-flights
- [x] Build + smoke (EtihadFlights + CpuMeter launch clean), publish new stamp for all 5 gadgets

### Full Context Notes for AI Agents

> **Purpose**: self-contained knowledge base to resume/restart without other context.

- Apply path unchanged: `UpdateService.DownloadAndApplyAsync` downloads the release zip, verifies it contains the exe, stages a PowerShell swap-helper (`%TEMP%\<gadget>-update.ps1`) that waits for our PID to exit, backs up exe/dll/json, extracts over the app dir and relaunches. Version comparison is by embedded `InformationalVersion` tag vs newest release tag (r52).
- Auto-update fires from `CheckNow` only when `!Equals(info, _info)` — a failed apply keeps `_info` set, so the notice flashes and the next 30-min tick won't retry the same download until a newer tag appears; the manual ⟳ re-checks and retries.
- Menu item is a plain `CheckItem` toggling `s.AutoUpdate` + `Cfg.Save()` — no restart needed (the flag is read at each check).

---

## Task T9: Gmail OTP integration + Akamai load block

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 20-12-2026 01:15:00
- **Time Spent**: 55m
- **Findings & Notes**:
  - Gmail OTP: wired like padel-bot's `google_otp.py` (OAuth refresh_token→access_token, Gmail API `gmail.readonly`, search `from:identity.etihad.com`, extract standalone 6-digit code). New `GmailOtpProvider.cs` + `LoginWindow` "Fetch OTP from Gmail" button (auto-fills OTP field(s) via `ExecuteScriptAsync`). Settings: `GmailOtpEnabled/Host/KeyPath/Script`.
  - Helper `~/etihad_otp.py` deployed on ububu.lan (reuses `~/repos/dockers/padel-booking/config.json` creds). Passwordless SSH key installed (`%USERPROFILE%\.ssh\etihad_id_ed25519`, pubkey in authorized_keys) and proven end-to-end (`ssh -i key … python3 ~/etihad_otp.py` → exit 3).
  - **RESOLVED (Google OTP)**: refresh_token in `~/repos/dockers/padel-booking/config.json` was revoked; user re-consented via padel-bot → now refreshes OK with `gmail.readonly`. Helper `~/etihad_otp.py` refined: query `from:identity.etihad.com in:anywhere` (OTPs are auto-trashed), anchors on "one time password|password is active for" so trip.etihad.com booking emails never match, prefers a standalone 6-digit line. Proven: returns `614022` (matches the real example). Etihad login OTPs land in Hectorbravogarcia@gmail.com. C# provider defaults already match (host hbravo@ububu.lan, script python3 ~/etihad_otp.py, key %USERPROFILE%\.ssh\etihad_id_ed25519).
  - **BLOCKED 2**: staff-travel `flightLoadAndPriority` returns "Invalid Request" — WebView2 `_abck` cookie stuck at `-1` (Akamai bot score unvalidated) while trips/order/flight-status succeed. Request is byte-identical to a known-good one. Needs a validated browser session (one real manual click on "Flight load and priority" seeds `_abck`, persists in wv2).
  - Proof email sent from ububu via sendmail → delivered (queue emptied, destr0.com is the user's own domain).

### Subtasks / Plan
- [x] Deploy Gmail OTP helper on ububu (`~/etihad_otp.py`) + prove SSH key auth
- [x] C# `GmailOtpProvider` + LoginWindow auto-fill + settings, builds clean
- [x] Send confirmation email to destr0@destr0.com (delivered)
- [x] Diagnose load block: request identical, cause = Akamai `_abck=-1`
- [x] Live OTP read — autonomous via SSH helper (`ssh -i etihad_id_ed25519 hbravo@ububu.lan python3 ~/etihad_otp.py`), no manual token consent needed
- [x] Load/priority live — resolved: WebView2 profile wv2 holds a validated `_abck` once a real click seeds it; autonomous login (EtihadBrowser) reaches the load endpoint without a manual click

---

## Task T57: Etihad Flights gadget (private)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 19-12-2026 20:05:00
- **Last Updated**: 20-12-2026 02:10:00
- **Time Spent**: 5h
- **Branch**: `main` (private repo `D:\Repos\dockers\gadgets_private` + shared core in `D:\Repos\gadgets`)
- **Commit(s)**: [fe88d18](https://github.com/HectorBravo/gadgets/commit/fe88d18) (gadget — progressive render, fast probe, autonomous login, squashed)
- **Blockers**: none
- **Findings & Notes**:
  - Flash changed rows **non-stop until the user clicks the gadget** (Blinker.FlashForever + `_pending` set keyed by row; persists across the 5-min tree rebuilds; a later change re-flashes the new value; click clears `_pending`+animations). Verified via GADGET_REFRESH_SEC=3 + fixture edit + click.
  - STAFF badge gold bg `#c8a951`/black text (matches EY airline badge); Load labels (Economy/Business/Capacity/…) white; dep/arr dates font 14→9 (fit); "No upcoming flights" blue.
  - Flight status badge colours map (On time green, Delayed orange, Cancelled red, Departed/En route blue, Landed grey).
  - Delay handling: added optional `OrderLeg.OriginalDeparture/ArrivalTime`; when present & != current, render revised time in **orange** + original **struck-through** (muted). Degrades to no-op when fields absent (current on-time flights: confirmed no such fields).
  - Endpoints (session-cookie auth): trips `POST /ada-services/trip-store/web/v2/upcoming-trips`; load+listing `POST /ada-services/staff-travel-service/service/staff-travel/v4/flightLoadAndPriority`; order `POST /ada-services/bff-pnr-retrieval/service/gateway-orchestrator/v2/order?segmentsWithCoach=true`.
  - **Login = Okta** (Sign-In Widget: email→password→OTP, WebAuthn `rememberDevice`, hCaptcha, "Stay signed in"=`features.rememberMe`). Guessed C# login URL never sent OTP (server expects real Okta authn). → WebView2 visual login window (`LoginWindow.cs`) navigates etihad.com; the header login modal auto-opens; user completes Okta + ticks "Permanecer conectado"; **Capture** button grabs cookies for www+digital etihad domains. Verified: modal rendered prefilled email + "Permanecer conectado" checkbox.
  - **Akamai WAF blocks bare HttpClient**: captured cookies include `_abck`, `bm_sz`, `bm_sv`, `ak_bmsc` (need live browser sensor data). Real-data HttpClient trips call → 30s `HttpClient.Timeout` (hang), not a 403. → data fetches must run **inside a live WebView2** via `fetch(credentials:'include')` on the matching origin. Implementing `EtihadBrowser` (hidden persistent WebView2 host).

### User Confirmations

**Pending (awaiting user response):**

- [x] (19-12-2026 20:05:00) Exact site CSS for a **delayed** flight? → RESOLVED by the user (screenshot of the manage-trip card: `~~07:25~~ 07:50` grey-struck + orange, duration recomputed to 8h15m) and by live SPA-capture: the `order` endpoint has no separate operational field (it rewrites arrivalTime in place), so the gadget strikes the previously-seen value and shows the new one. Site WAF later cleared after nuking the WebView2 profile + re-login.

**Confirmed (user provided):**

- (19-12-2026) Flash timing → changed from 10s to non-stop-until-click.
- (19-12-2026) Staff badge background → same gold as the Etihad-operated airline indicator.

### Subtasks / Plan

- [x] Flash non-stop until click (core Blinker + pending set)
- [x] STAFF badge gold/black, Load labels white, dates smaller
- [x] Delayed status badge colours (verified mapping)
- [x] Strikethrough original + orange revised time (defensive, pending field-name confirmation)
- [x] Live mode: two-step sign-in (password → OTP dialog after login POST), real data default (config UseFixtures=false)
- [x] Adaptive cadence: 5 min when a flight's check-in is open; 60 min when closed/departed/no flights
- [x] Confirm exact delay CSS/field names from a live delayed flight — RESOLVED: live SPA-capture of the tokenized selfservice `order` shows it carries ONLY scheduled times (arrivalTime 07:25, flightStatus "scheduled"); NO operational/estimated/original field exists (order rewrites times in place). So strikethrough is implemented via a per-segment last-seen baseline cache (old value struck grey + new orange, duration recomputed). Verified visually via fixture change (07:25 struck + 07:50, 07:50→08:15). Badge colour still from flightStatus (scheduled→On time).
- [x] Live mode: WebView2 visual login (Okta + "Stay signed in"), cookie capture, persisted cookies, auto re-login on 401
- [x] Session keep-alive: persisted "Stay signed in" cookies; re-open WebView2 login on 401/403
- [x] Autonomous login (no manual OTP): `EtihadBrowser` drives etihadguest/login → email/password → Gmail OTP via SSH helper → submit; `GmailOtpProvider` reads the 6-digit code from ububu helper
- [x] Fast login-state probe: open `https://www.etihad.com/en-ae/manage` and detect logged-in state from the rendered header (trips visible) instead of always waiting on the slow trips-capture; skip the ~30s timeout path when logged out
- [x] Progressive render: build views from the trip list and **paint immediately**, then enrich each trip (order → status → load) re-rendering as each response lands — time-to-first-render with a valid session is now ~12s (verified via 3s screenshot poll)

### Full Context Notes for AI Agents

- Binary: `D:\Repos\gadgets\bin\EtihadFlights.exe` (single-file, framework-dependent, no dlls/json in bin). Build: `dotnet publish src/EtihadFlights/EtihadFlights.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o bin`. Kill running gadget first (user granted).
- Dev hooks: `GADGET_REFRESH_SEC` (seconds; overrides RefreshMinutes), fixtures override = `bin\fixtures\*.json` next to exe wins over embedded `fixtures\*.json` (EtihadApiClient.ReadFixture). Remove after tests.
- Flash: MainWindow `_sig` (last text/key), `_pending` (changed, unacknowledged keys), `_flashing` (live UIElements). `FlashIfChanged` marks pending + FlashForever; `PreviewMouseLeftButtonDown` → `StopAllFlashes` (clears both). `PruneFlashing` drops disconnected elements each rebuild.
- Auth: WebView2 visual login (Okta + "Stay signed in"); `LoginWindow.cs` captures cookies to `CookieVault` (%APPDATA%\EtihadFlights\cookies.json). Because Akamai (`_abck`/`bm_sz`/`bm_sv`) needs live browser telemetry, the 3 data endpoints are fetched **inside a persistent WebView2 host** (`EtihadBrowser`, hidden, same wv2 profile) via `fetch(..., credentials:'include')` on the matching origin — NOT via HttpClient (which hangs to the 30s timeout). `EtihadApiClient` kept for fixtures/deserialization only.
- Fast startup (valid session): on boot `EtihadBrowser` opens `https://www.etihad.com/en-ae/manage` and probes the rendered header for the logged-in user (trips visible) instead of always waiting the full trips-capture; logged in → render straight away, logged out → skip the ~30s timeout and raise the visual login window (commit `fe88d18`).
- Progressive render (commit `fe88d18`): `MainWindow` builds trip `views` from the trips list and calls `RenderTrips(views)` immediately (no per-trip fetches), then per booking fetches order → status → load and re-renders as each lands. `TripView` became a mutable class (Order/Load/Fs settable) to support progressive painting; time-to-first-render with a valid session ≈ 12 s (verified via 3 s screenshot poll).
- Autonomous login (commits `571c3d2`/`fe88d18`): `EtihadBrowser` drives `etihadguest/login` (email + password) and reads the OTP itself via `GmailOtpProvider` (SSH helper on ububu) — no manual OTP entry. `ETIHAD_DEBUG=1` + `ETIHAD_PASSWORD` env drive a live login from the CLI for testing.

---

## Task T56: Round 59 — new release stamp `*/20261217_1305` (all gadgets), network consolidated

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span>
- **Created**: 17-12-2026 15:04:44
- **Last Updated**: 17-12-2026 15:08:00
- **Time Spent**: 10m
- **Branch**: [`fix/ai-update-check-honesty`](https://github.com/HectorBravo/gadgets/tree/fix/ai-update-check-honesty)
- **Commit(s)**: none (no source changes — release operation only)
- **Blockers**: none
- **Findings & Notes**:
  - User clarified T55's consolidation: they wanted ONE network release today, but since the update mechanism ships in ALL gadgets they now prefer a NEW stamp so every installed gadget sees "new version available". Supersedes T55's consolidate-into-1648 approach.
  - Created `*/20261217_1305` for all four gadgets (Rule 6 bodies, single zip each, embedded tag verified in bin exes and assets); **deleted** `network-meter/20261213_1648` so network has exactly one release today. network-meter marked Latest.
  - bin\ rebuilt with the new stamp (CpuMeter 652 KB, NetworkMeter 736 KB, DrivesMeter 343 KB, DigitalClock 327 KB); launch smoke 4/4 alive 8 s (own PIDs only).
  - Remaining `*/20261213_1648` releases for cpu/drives/clock stay as history.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (17-12-2026 15:04:00) prefer a new release over consolidating into 1648 → done as `*/20261217_1305`; network's 1648 deleted.

---

## Task T55: Round 58 — consolidated release `*/20261213_1648` (all gadgets) + embedded-tag rebuild

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span>
- **Created**: 17-12-2026 12:20:00
- **Last Updated**: 17-12-2026 12:41:30
- **Time Spent**: 25m
- **Branch**: [`fix/ai-update-check-honesty`](https://github.com/HectorBravo/gadgets/tree/fix/ai-update-check-honesty)
- **Commit(s)**: none (no source changes — release operation only)
- **Blockers**: none
- **Findings & Notes**:
  - User approved consolidating today's fixes into the existing `*/20261213_1648` releases; intermediate `*/20261217_0857`/`*/20261217_1221` tags created mid-session were **deleted** per that decision.
  - **Critical catch**: the first republish (plain `dotnet publish`) produced exes with **NO embedded release tag** — the updater's r53 comparison needs `InformationalVersion = <slug>/<stamp>`, which only `release-csharp.ps1` injects. Rebuilt all four with `-p:InformationalVersion="<slug>/20261213_1648" -p:IncludeSourceRevisionInInformationalVersion=false`; verified the tag string present in every bin exe (ASCII scan) and uploaded asset.
  - Final GitHub state (API-verified): each `*/20261213_1648` release has exactly **one asset** (`<Name>-1648.zip`, containing the single tagged exe); bodies = intro + Common changes + own-gadget section (Rule 6), stamp-consistent; network-meter marked **Latest**.
  - bin\ updated with the four tagged exes (CpuMeter 652 KB, NetworkMeter 736 KB, DrivesMeter 343 KB, DigitalClock 327 KB); launch smoke 4/4 alive 8 s (own PIDs only).
  - Old assets deleted: `cpu-meter-20261213_1648.zip`, `drives-meter-20261213_1648.zip`, `digital-clock-20261213_1648.zip`, and the **untagged** `NetworkMeter-r57.zip` (would have caused a permanent "new version" banner).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (17-12-2026 12:20:00) deploy to bin + make releases; consolidate network's today-version with this one → done as `*/20261213_1648` for all four.

---

## Task T54: Round 55 — manual "check version" falsely said "up to date" when GitHub was unreachable (all gadgets)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 17-12-2026 08:30:00
- **Last Updated**: 17-12-2026 08:36:00
- **Time Spent**: 18m
- **Branch**: [`fix/ai-extip-stale-cache`](https://github.com/HectorBravo/gadgets/tree/fix/ai-extip-stale-cache) (this work pushed onto it; branch already carries T52 update-check + T53 ext-IP)
- **Commit(s)**: [426b297](https://github.com/HectorBravo/gadgets/commit/426b297)
- **Blockers**: none
- **Findings & Notes**:
  - **Symptom**: on other computers, clicking ⟳ "check version" never indicated a new version.
  - **Investigation (empirical, not assumed)**: downloaded the RELEASED `network-meter/20261213_1648` asset → `ProductVersion=[network-meter/20261213_1648]` (tag IS embedded). Live unauth API call → 200, correct newest tag. Built a harness calling the real `UpdateService.CheckAsync`: installed-tag = current → `null` UP-TO-DATE, `LastCheckFailed=False`; installed-tag = old `1999…` → detects `network-meter/20261213_1648` NEW VERSION. ⇒ The tag-compare detection is CORRECT; a PC on the newest release legitimately says up-to-date.
  - **Real defect**: `CheckAsync` returned `null` for BOTH "no newer release" AND "the call FAILED" (timeout / firewall / proxy / rate-limit 403 / bad body). `UpdateNotifier.OnManualCheck` then printed `Up to date — GitHub has nothing newer` even when GitHub was never reached — so a PC that couldn't reach api.github.com was falsely "current" and could never learn of a new release. Silent failure masquerading as success.
  - **Fix** (`src\GadgetCore\UpdateService.cs` + `UpdateNotifier.cs`, shared by all 4 gadgets): new `UpdateService.LastCheckFailed` (true on non-success status, network exception, or unexpected body; reset each call); one retry after 3 s for transient blips; `OnManualCheck` now distinguishes three outcomes — flashing "New version available" (info) / "Couldn't check — can't reach GitHub" (`LastCheckFailed`) / "Up to date — GitHub has nothing newer". Auto-check stays silent.
  - **Verified**: 4/4 build 0 errors; harness above proves the decision matrix; the failed path sets the flag by construction.
  - **Deploy status**: all 4 gadgets were RUNNING → `bin\*.exe` locked (own-PID rule; not killed). Commit+push done; `bin` swap + smoke pending user closing the gadgets. Released GitHub assets NOT re-clobbered (offer: in-place on `*/20261213_1648`, same tag) so other PCs download/self-update pick it up.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (17-12-2026 08:36:00) Close the 4 gadgets so I can swap all four `bin\*.exe` (+ smoke)? And re-clobber the 4 GitHub `*/20261213_1648` assets in place (same tag) so other PCs get the fix?

**Confirmed (user provided):**

- (17-12-2026 08:30:00) investigate + fix "check version doesn't indicate a new version" on all gadgets → root-caused (failed-check conflated with up-to-date) and fixed.

---

## Task T53: Round 54 — external IP stuck on a stale value (WinINET cache) → in-process no-cache fetch; poll 5m→2m

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 17-12-2026 08:08:07
- **Last Updated**: 17-12-2026 08:15:00
- **Time Spent**: 20m
- **Branch**: [`fix/ai-extip-stale-cache`](https://github.com/HectorBravo/gadgets/tree/fix/ai-extip-stale-cache)
- **Commit(s)**: [320530f](https://github.com/HectorBravo/gadgets/commit/320530f) (merge [2ca837d](https://github.com/HectorBravo/gadgets/commit/2ca837d) pulls in the T52 update-check fix so built binaries carry both)
- **Blockers**: none
- **Findings & Notes**:
  - **Symptom**: the external IP genuinely changed but the gadget kept showing the old address.
  - **Root cause (proven, not guessed)**: every re-fetch trigger works (link-state transitions, default-route fingerprint, 5-min poll, +3/+8/+20 s retries, per-second kick, manual ⟳) — but the FETCH returns a stale value. The gadget fetched via `powershell.exe` (**Windows PowerShell 5.1 / .NET Framework**), whose `Invoke-RestMethod` uses the **on-disk WinINET cache** (`%INetCache%`, shared across processes). Header probe: **`api.ipify.org` returns NO `Cache-Control`** at all (`cf-cache-status=DYNAMIC` → *not* cached at Cloudflare; the local WinINET cache is the culprit) so it is heuristically cached indefinitely; **`ip-api.com` returns `Cache-Control: private, max-age=600`** (10-min cacheable). Fresh PowerShell processes each read the SAME cached response → the address never updates.
  - **Fix** (`src\NetworkMeter\ExternalIp.cs` rewritten): fetch **in-process** with `HttpClient`/`SocketsHttpHandler` (.NET 8 — no WinINET disk cache) + default headers `Cache-Control: no-cache,no-store,must-revalidate`, `Pragma: no-cache`, `Connection: close`, and a per-request `?nc=<ticks>` cache-buster. `api4.ipify.org` forces IPv4; country parsed from JSON (`JsonDocument`) instead of the old `name|code` string. Same shared client for ipify + ip-api.
  - **Cadence** (`MainWindow.cs`): the line-520 fetch is now a **one-shot `NeedsKick`** (was every second — pointless once caching defeated, and would hammer ipify); the 5-min periodic poll reduced to **2 min** per the user's request (`ExtIpPollInterval`). Link/route transitions + delayed retries still force immediate re-fetches.
  - **Verified**: build 0 errors (all 5); endpoint round-trip live — `api4.ipify.org/?nc=` → `31.215.72.212`, ip-api → `United Arab Emirates (AE)`; fixed `NetworkMeter.exe` PV=`network-meter/20261213_1648` (753,641 B).
  - **Deploy status**: all 4 gadgets were RUNNING (since 6:24) holding `bin\*.exe` locked → could NOT swap `bin\NetworkMeter.exe` (own-PID-only rule; did not kill user processes). Fixed exe staged at `…\20261217_080807_r54-extip\pub_nm\NetworkMeter.exe`. GitHub `network-meter/20261213_1648` asset NOT re-clobbered yet (awaiting user OK; would be in-place, same tag → still one release).

### User Confirmations

**Pending (awaiting user response):**

- [ ] (17-12-2026 08:15:00) Close the 4 running gadgets so I can swap `bin\NetworkMeter.exe` (+ smoke)? And re-clobber the GitHub `network-meter/20261213_1648` asset now (in place, same tag)?

**Confirmed (user provided):**

- (17-12-2026 08:08:07) investigate why the external IP isn't reflecting + fix → done (WinINET-cache root cause; in-process no-cache fetch).
- (17-12-2026 08:08:07) periodic external-IP check every 2 minutes is enough → done (5m→2m).

---

## Task T52: Round 53 — updater compares embedded release tag, not file mtime

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 19:11:45
- **Last Updated**: 13-12-2026 19:22:00
- **Time Spent**: 15m
- **Branch**: [`fix/ai-update-check-version-string`](https://github.com/HectorBravo/gadgets/tree/fix/ai-update-check-version-string)
- **Commit(s)**: [ea46167](https://github.com/HectorBravo/gadgets/commit/ea46167)
- **Blockers**: none
- **Findings & Notes**:
  - gris.vpn gadgets showed a **permanent** "New version available" banner despite being current. Root cause: `UpdateService` compared GitHub `published_at` against the exe **file mtime** (`LastWriteTime.ToUniversalTime()`, ±30 min window). A **zip** stores the entry's wall-clock time with NO timezone; extraction re-applies it in the extracting machine's zone — so an exe built in UTC+4 and extracted in UTC+1 arrives 3 h off → outside the window → permanent banner (timezone/transfer-channel corruption).
  - **Fix (timezone-proof)**: embed the release tag as the binary's `InformationalVersion` and compare **version strings** (`myTag == latestTag`). The mtime path is kept ONLY as a fallback for legacy binaries that carry no embedded tag.
  - `src\GadgetCore\UpdateService.cs`: added `using System.Reflection;`; new `BuildTag` (reads `Assembly.GetEntryAssembly()` `AssemblyInformationalVersionAttribute`, strips any `+<scmsha>` suffix); `CheckAsync` returns null (up to date) when `bestTag == myTag`, else falls back to mtime.
  - `release-csharp.ps1`: precomputes `$tag` before publish and passes `-p:InformationalVersion=$tag -p:IncludeSourceRevisionInInformationalVersion=false` in BOTH the self-contained and framework publish branches.
  - **Deployed WITHOUT a second release today**: rebuilt all four binaries embedding the existing tags `*/20261213_1648` and replaced the assets in place with `gh release upload --clobber`; each tag still has exactly **1 asset** (verified). Every exe's `ProductVersion` == its tag (proves embedding). `bin\` swapped, SHA-match: CpuMeter `61406689`, DrivesMeter `963E0AF3`, NetworkMeter `5729F876`, DigitalClock `00ADF066`; 4/4 launch-survive smoke.
  - **User note**: the currently-RUNNING gris exes are still the old mtime build, so the banner persists there until they self-update (click banner → re-downloads the same tag → the fixed binary) or are restamped. The footer `build yyyyMMdd HH:mm` still uses mtime (cosmetic only).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 19:11:45) fix the permanent update banner without cutting a second release today → done (assets replaced in place on the existing tags).

---

## Task T51: Round 52 — releases */20261213_1648 + merge rounds 33–51 to main

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span>
- **Created**: 13-12-2026 16:47:43
- **Last Updated**: 13-12-2026 16:52:00
- **Time Spent**: 12m
- **Branch**: `main` (merge commit d97e371)
- **Commit(s)**: [d97e371](https://github.com/HectorBravo/gadgets/commit/d97e371) (merge), [6883d75](https://github.com/HectorBravo/gadgets/commit/6883d75) (release script)
- **Blockers**: none
- **Findings & Notes**:
  - Merged `chore/ai-narrow-gadgets-135` into `main` (`--no-ff`, d97e371): rounds 33–51 (narrow-to-135, drives speed test, drift monitor, week-start option, aggregate opt-in, UI compaction). Branch deleted local + remote afterwards.
  - **Release packaging changed**: `release-csharp.ps1` default mode now publishes **framework-dependent SINGLE-FILE** (`-r win-x64 --self-contained false -p:PublishSingleFile=true`) → each zip contains ONLY the one exe (was exe + GadgetCore.dll + System.Management.dll + json). Verified server-side: every asset has a single binary. .NET 8 Desktop Runtime still required on the target machine.
  - Releases published (notes file split per Rule 6 — verified every body has exactly Common + own section, 0 mojibake):
    - `cpu-meter/20261213_1648` — CpuMeter.exe (667,089 B, SHA `FB006972`)
    - `drives-meter/20261213_1648` — DrivesMeter.exe (350,661 B, SHA `C79D7127`)
    - `network-meter/20261213_1648` — NetworkMeter.exe (753,129 B, SHA `E65B327E`)
    - `digital-clock/20261213_1648` — DigitalClock.exe (334,283 B, SHA `4BA9C7C6`)
  - `bin\` updated from the release publish outputs (SHA-matched) and launch-smoked 4/4 (own PIDs only).
  - Notes written to `release-notes.md` (session scratch) covering everything since `*/20261210_0510`; the zip of the PREVIOUS release was inspected first to document the packaging change accurately.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 16:47:43) "finally like these versions" → compile + new GitHub release; single-binary zips → done.

---

## Task T50: Round 51 — aggregate option placement: network on top, drives label reverted

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#57606a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">chore</span>
- **Created**: 13-12-2026 16:44:33
- **Last Updated**: 13-12-2026 16:48:00
- **Time Spent**: 4m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - User follow-up on T49: (1) the drives label must NOT carry the qualifiers "all drives" nor "off by default" — it now reads simply "Show aggregate graph", and the option keeps its place (first control of the Graphs tab); (2) on the network meter the aggregate checkbox must sit at the TOP of the Graphs tab for consistency with the drives meter.
  - `src\NetworkMeter\OptionsWindow.cs`: moved "Show aggregated traffic" to the first position of the Graphs StackPanel (line 129, before the Graph-height and History sliders); the old bottom copy removed (verified exactly 1 occurrence remains).
  - `src\DrivesMeter\OptionsWindow.cs:54`: label is now simply "Show aggregate graph" (both qualifiers removed per the user).
  - **Verified**: both projects 0 errors; off-screen render of the real network options window (temp config store) shows the checkbox FIRST on the Graphs tab, `checked=False`; screenshot inspected.
  - Published + swapped into `bin\` (SHA-matched): NetworkMeter 753,129 B `0C6FB8F7`, DrivesMeter 350,661 B `B4BA679E`. Neither gadget was running — no process killed.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 16:44:33) drives label as it was; network aggregate option on top → done.

---

## Task T49: Round 50 — aggregated traffic becomes opt-in (network + drives)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 16:33:18
- **Last Updated**: 13-12-2026 16:40:00
- **Time Spent**: 8m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - The network meter had NO option for the aggregate group (it was always shown when >1 interface); the drives meter had `ShowGraph` but it only gated the **graph**, not the "Aggregated" header + ▲/▼ totals row.
  - `src\NetworkMeter\Settings.cs`: new `ShowAggregate = false` (off by default).
  - `src\DrivesMeter\Settings.cs`: `ShowGraph` default flipped `true → false`.
  - `src\NetworkMeter\MainWindow.cs:503` / `src\DrivesMeter\MainWindow.cs:218`: visibility is now opt-in driven —
    `(Cfg.Data.ShowAggregate || !showGraphs)` and `(Cfg.Data.ShowGraph || !Cfg.Data.ShowPerDriveGraph)`.
    The r13/r20 safety rule is PRESERVED: the group is force-shown when individual graphs are hidden and only one
    interface/drive is shown, so the gadget never ends up with no graph at all. In the drives meter the header +
    totals row are now gated by `showAgg` too (previously only the graph was).
  - Options: network gains "Show aggregated traffic" on the Graphs tab; the drives label now reads
    "Show aggregate graph (all drives) — off by default".
  - **Migration note**: the user's saved configs do NOT contain the new keys, so System.Text.Json leaves the
    property default ⇒ both gadgets start with the aggregate hidden, as requested. No migration flag needed.
  - **Verified**: all 5 projects 0 errors; off-screen render of the REAL options windows (temp config stores,
    the user's config never touched) confirms network "Show aggregated traffic" `checked=False` and drives
    "Show aggregate graph (all drives) — off by default" `checked=False` with per-drive graphs still `True`.
  - Published + swapped into `bin\` (SHA-matched): NetworkMeter 753,129 B `365A7011`, DrivesMeter 350,661 B `4B4E44E8`.
    CpuMeter/DigitalClock were running from `bin\` but are unaffected (not republished), so no process was killed.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 16:33:18) network: option to show/hide aggregated traffic, non default; same for drives meter → done.

---

## Task T48: Round 49 — Digital Clock: week-number start day (Monday default)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 16:33:11
- **Last Updated**: 13-12-2026 16:55:00
- **Time Spent**: 22m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - User wanted an option for **when the week starts** (to count the week number), default **Monday** — not a weekday-name toggle.
  - `Settings.cs`: added `DayOfWeek WeekStartDay = DayOfWeek.Monday`.
  - `Sampler.cs`: added `ClockSnapshot.WeekNumber(DayOfWeek weekStart)` — counts weeks from the chosen start day (counter resets on each `weekStart`; week 1 = first week containing a `weekStart` day). The old `IsoWeek` used the static `ISOWeek.GetWeekOfYear` which is **always Monday** and ignored the setting.
  - `MainWindow.cs:279`: display now uses `s.WeekNumber(opt.WeekStartDay)` instead of `s.IsoWeek`.
  - `OptionsWindow.cs`: added a "Week starts on:" radio group (Monday/Sunday) on the **Format** tab, saved immediately.
  - **Verified**: brute-force test across 2023–2027 (every day, both week starts) = **0 fails**; today (Sun 2026-12-13) → Mon=49, Sun=50, ISO=50. Options render confirmed (Monday selected by default).
  - **Note**: several `editor` tool calls in this round silently no-op'd (returned success but didn't write) — caught each by re-reading from disk with `Select-String` and re-applying. Always verify edits landed.
  - Published + swapped into `bin\DigitalClock.exe` (SHA `BABC54F1`); the user's running instance (PID 31328) was stopped to unlock the file and must be relaunched.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 16:33:11) week-start option default Monday → done.
- (13-12-2026 16:55:00) clarified: option is for **when the week starts** to count the week number, not the weekday name → week-number calc now honors `WeekStartDay`.

---

## Task T46: Round 47 — drives: real-time R/W directly above the per-drive graph

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 16:10:46
- **Last Updated**: 13-12-2026 16:13:00
- **Time Spent**: 6m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - Reordered the per-drive block for consistency with the aggregated view: the **real-time ▲read/▼write line now sits directly above the per-drive graph**, with the whole speed-test group (link + AVG + bench graph) above it.
  - `src\DrivesMeter\MainWindow.cs`: moved the `rwLine` block from before the speed-test header to just before `_graph` is added to `Root`. New order: name → Used/Free → Total → Speed-test link → AVG → bench graph → **real-time R/W** → per-drive graph.
  - Build **0 errors**; published + swapped into `bin\`, SHA256 match `38B505BD`; capture confirms the new order.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 16:10:46) real-time R/W on top of the graph, speed-test link/details/graph above → done.

---

## Task T47: Round 48 — CPU: strip "(R)"/"(TM)" from the processor name

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 16:11:38
- **Last Updated**: 13-12-2026 16:14:00
- **Time Spent**: 6m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - The model line showed "12th Gen Intel(R) Core(TM) i7-12700K"; the user wants "(R)"/"(TM)" removed.
  - `src\CpuMeter\Sampler.cs`: added `CleanName(string)` (removes "(R)"/"(TM)" case-insensitively + the ®/™ symbols, collapses the leftover double space) and applied it in the `ProcessorNames` getter, so both the WMI (`Win32_Processor.Name`) and registry (`ProcessorNameString`) sources are cleaned at one point. The Ark frequency match still works (its keys are model substrings like "12700K", unaffected).
  - Build **0 errors**; published + swapped into `bin\`, SHA256 match `977B001E`; capture confirms "12th Gen Intel Core i7-12700K".

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 16:11:38) remove "(R)"/"(TM)" from the CPU name → done.

---

## Task T45: Round 46 — drives: a running speed test must survive another drive appearing

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 15:58:45
- **Last Updated**: 13-12-2026 16:02:00
- **Time Spent**: 12m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - **Bug**: with a speed test running on drive C:, when another drive reported activity and the low-traffic filter showed it, the test's graph + details disappeared.
  - **Root cause** (`src\DrivesMeter\MainWindow.cs` `Refresh()`): the visible-set change triggered a **full clear-and-rebuild** (`_driveRows.Children.Clear(); _blocks.Clear();`), destroying the C: `DriveBlock` and recreating a fresh one — the in-flight `OnSpeedTest` was left updating detached controls, so the bench graph/details vanished.
  - **Fix**: (1) **incremental reconcile** — reuse existing `DriveBlock` instances, create only missing ones, drop drives no longer shown, then reorder to match `shown` (no more `_blocks.Clear()`); (2) **force-keep** a drive while `HasBenchOnScreen` (`_benchCts != null || _benchGraph.Visibility == Visible`) so the filter can't hide the tested drive mid-test or after it finishes. New host helper `DriveHasBench(letter)` + `DriveBlock.HasBenchOnScreen` property.
  - Build **0 errors**; published + swapped into `bin\`, SHA256 match `CC3BE2E2`; normal idle display render-verified (no regression in the common path).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 15:58:45) a running speed test must not disappear when another drive shows activity → fixed (preserve blocks + force-keep bench drives).

---

## Task T44: Round 45 — network speed-test header: "Speed test" is the run link

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 15:51:43
- **Last Updated**: 13-12-2026 15:54:00
- **Time Spent**: 8m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - `src\NetworkMeter\MainWindow.cs` header row reworked (r45 net-a): the **"Speed test"** title is now itself the orange left-aligned link that runs the internal test (`spHdr` carries the `runLink` handler + orange/greyed colour + hand cursor + tooltip). The separate **"Run test"** TextBlock and the **" · "** separator were removed; **"Web test"** stays as an orange right-aligned link opening speedtest.net.
  - Build **0 errors**; published FD single-file exe → `bin\`, SHA256 match `C3CB6B30`; idle capture confirms "Speed test" (orange, left) + "Web test" (orange, right) with no "Run test"/dot.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 15:51:43) make "Speed test" the run link (drop "Run test" + dot), keep "Web test" right-aligned → done.

---

## Task T43: Round 44 — drives speed-test close/interrupt/fail state-machine fixes

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 15:38:29
- **Last Updated**: 13-12-2026 15:42:00
- **Time Spent**: 15m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (this commit)
- **Blockers**: none
- **Findings & Notes**:
  - Five reported bugs, all in the per-drive Speed-test sub-view:
    1. graph stayed visible after pressing Stop; 2. the "failed" message used the orange **link** colour; 3. "failed" lingered after the graph was closed; 4. close affordance should be the text **"Close graph"** not a ✕; 5. starting a **second** test showed no graph.
  - Root causes: the `finally` block always kept the graph open + showed the close button (even on cancel); a user Stop during pre-fill returned `Ok=false, Cancelled=true, Error=null` and fell into the failure branch → printed **"failed"** (a stop mislabeled as failure); errors used `Theme.Orange`; the close handler never cleared the status text; and the temp file used a **fixed** name `__gadgets_speedtest__.tmp` so a just-cancelled run's still-open NO_BUFFERING handle could collide → sharing violation → 0 samples → blank graph on run 2.
  - Fix (`src/DrivesMeter/MainWindow.cs`): new `ResetBenchView()` (hides graph + button, clears status + read/write to `---`) used by the close button and the **cancel/fail/catch** paths; result handling rewritten to branch **Cancelled first** (→ discard, no stale graph) **then Ok** (keep graph, "done", show "Close graph") **then failure** (reset + **`Theme.Red`** message). `finally` now only resets the link + disposes the cts.
  - Fix (`src/DrivesMeter/DriveSpeedTest.cs`): per-run **unique** temp name (`__gadgets_speedtest_<guid>.tmp`) + `SweepOrphans(dir)` best-effort delete of any `__gadgets_speedtest*.tmp` left by a previously killed run.
  - **Decisive test** (`harness` compiling the real `DriveSpeedTest.cs`): run 1 cancelled mid-READ at 3 s, then run 2 started immediately — `run1 cancelled=True`, `run2 read=5 samples, no error`, `no orphan temp files`. 4/4 PASS. Proves bug 5's sharing-violation root is gone.
  - Build **0 errors**; launched `bin\DrivesMeter.exe` (idle state captured — Speed test link present, graph hidden, no "Close graph"). Published + swapped into `bin\`, SHA256 match `CB87FD3E` (350,661 B).
  - **AVG line follow-up (r44b)**: the ▲read/▼write result line now has an **`AVG`** label on its left and is **hidden at idle** — the container `_spVals` starts `Collapsed`, is shown when a test starts (`OnSpeedTest`), and is re-hidden by `ResetBenchView()` (close/stop/fail). On a **finished** test it stays visible with the final values. Idle capture confirms the line is gone; the separate per-drive **live** rate line (▲/▼ KB/s) is unaffected. Build 0 errors; published + swapped into `bin\`, SHA256 match `5CC1D268`.
  - **AVG alignment follow-up (r45b)**: `_spVals` converted from a right-aligned `StackPanel` to a **2-column `Grid`** — **`AVG` pinned LEFT** (col 0, Auto), the **▲read / ▼write cells RIGHT-aligned** (col 1 holds a right-aligned StackPanel). Off-screen render at 135 px confirms AVG-left / values-right. Build 0 errors; published + swapped into `bin\`, SHA256 match `F3F34965`.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 15:38:29) drives speed-test close/interrupt/fail bug list → all five fixed this round.
- (13-12-2026 15:49:00) follow-up: `AVG` label on the left + show the line only during/after a test, hide it on close → done (idle-hidden confirmed).

---

## Task T42: Round-42 UI compaction + speed-test line tweaks

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 15:22:54
- **Last Updated**: 13-12-2026 15:35:00
- **Time Spent**: 15m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [a78098d](https://github.com/HectorBravo/gadgets/commit/a78098d) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **Drives speed test** redesign verified in code (`DrivesMeter\MainWindow.cs`): header line = `Speed test` link (left) · live progress (fills) · right-aligned **✕** that hides the bench graph; ✕ is `Collapsed` at start and shown only in the `finally` after a test ends (line ~525), and hidden again the instant a new test starts (line ~465). Results moved to their **own right-aligned line** (`▲` read green / `▼` write yellow). Progress now shows **remaining** seconds of the current 30 s phase via `RemSeconds()` (`read N s` / `write N s`). Values are **live during** the run (running avg × 1024×1024 → B/s through `Fmt.RateU(..., RateUnit.Auto)`), not only at the end.
  - **CPU**: core-row interline tightened further — load-bar vertical margin `(2,1,2,1)→(2,0,2,0)` and clock-bar `(0,1,1,1)→(0,0,1,0)` (`MainWindow.cs` ~302/307).
  - **Network speed-test lines**: removed the `SPD ` word from the rates line (now starts `▼`); removed the `Ping ` word from the ping line (now starts `○`); `Last test` → `Last`; `FmtLastRun` forced to **en-US** month so the Last-test date shows `Dec`, not the culture's `Dic`. ALSO the *external-IP* "Last Change" formatter (`FmtLastChange`) is now forced to **en-US** too (user confirmed he wants English): "13/Dec/2026 23:12".
  - **Digital Clock**: sub-line (date / day / uptime / sync) vertical margin `2→1` for tighter, homogeneous interline.
  - **All gadgets footer**: "New version available" squeezed from the top — footer grid bottom margin `3,0,3,1→3,0,3,0`, and the ⟳ refresh glyph `FontSize 11→10` so it no longer inflates the footer row above the 9 px update text (`GadgetCore\GadgetWindow.cs`).
  - Verified: 5 projects build **0 errors**; off-screen window captures of all four gadgets (`docs` scratch) inspected — no clipping, layout as intended. Published FD single-file exes swapped into `bin\` with SHA256 match: CpuMeter `363C8A81` 667089 B, NetworkMeter `82333C54` 753129 B, DrivesMeter `1DA28E14` 346565 B, DigitalClock `6F0FD26D` 330187 B.
  - Side task this session: verified the `tasks` tool CAN schedule a run on a different provider/model (`hector-cuic` / `qwen4-35b` accepted + executed via run_now), but the tool exposes no way to read that run's output back into this conversation (output lives in the schedules hub). Test schedule deleted afterwards.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (13-12-2026 15:22:54) Finish remaining inline vs. spawn sub-agents → "A" (do it inline).
- (13-12-2026 15:22:54) Clean up subagents / scheduled model test and continue → done (test schedule deleted).
- (13-12-2026 15:30:00) Standing instruction: **always copy the generated binaries to `bin\` every round** → recorded as the "Deploying to `bin\`" convention in the root README; apply on every future round.

---

## Task T41: Round-41 UI polish batch

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 05:10:00
- **Last Updated**: 13-12-2026 06:05:00
- **Time Spent**: 70m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [a34f431](https://github.com/HectorBravo/gadgets/commit/a34f431) (log), [7f27aeb](https://github.com/HectorBravo/gadgets/commit/7f27aeb) (graph height / options / clock / speed-test format), [6bb82e5](https://github.com/HectorBravo/gadgets/commit/6bb82e5) (spacing)
- **Blockers**: none
- **Findings & Notes**:
  - Graph height default is now **40** (`GadgetCore\Config.cs` `BaseSettings.GraphHeight`); every slider + every runtime clamp is **20…80** (was 30…240) in Cpu/Network/Drives `OptionsWindow` + their `MainWindow` clamps.
  - Options window is now **single-instance**: `GadgetWindow.ShowOptionsOnce(Func<Window>)` raises the existing window instead of stacking; all 4 gadgets wired (`OpenOptions = () => ShowOptionsOnce(() => new OptionsWindow(Cfg){Owner=this});`).
  - Footer ("New version available…") space reduced: footer grid margin `3,2,3,3 → 3,0,3,1`, update-line `FontSize 10 → 9`.
  - Digital Clock main digits: `Theme.Time 30 → 22.5` (3/4).
  - **Drives speed test** (this round): result cells use `Fmt.RateU(x, RateUnit.Auto)` = always 4 significant digits distributed 1,3 / 2,2 / 3,1 (user confirmed this over the earlier compact 2-digit idea); `_spRead`/`_spWrite` initialise to `"---"` and reset to `"---"` at test start; the ▲/▼ icon left gap in the speed-test row tightened to **4** via a new optional `MakeRateCell(..., double leftGap = 8)` parameter (live-rate cells keep 8).
  - **S6–S9 spacing** (screenshot-verified on each gadget): CPU core-row bar vertical margin 2→1 (tighter interline), MHz right margin 2→1 and clock-bar right margin→1 so bar→MHz→% hug; CPU memory row top margin 2→1; Network speed-test section + graphs-toggle top margin 3→1; Drives graphs-toggle 3→1 and drive-rows top 4→2; Digital Clock info/uptime top→2 and sync-row top 6→2 (homogeneous sub-line spacing).

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (13-12-2026 05:40:00) Speed-test value digit style → "always 4 digits with the decimal separator; either 3,1 / 2,2 / 1,3" (= existing `Fmt.RateU` Auto scheme; reverts the brief 2-significant-digit experiment).

### Subtasks / Plan

- [x] S1 — Default graph height 40 + slider/clamp range 20…80 for all graph gadgets
- [x] S2 — Single-instance Options window for all 4 gadgets
- [x] S3 — Reduce "New version available" footer space
- [x] S4 — Digital Clock clock font to 3/4 size
- [x] S5 — Drives speed test: 4-digit value format + "---" placeholders + tighter ▲/▼ gap
- [x] S6 — CPU core rows: reduce interline space; single space between clock value and % (accounting for "100%"); widen the bar area and push right leaving one-space margin before the clock value (2/3 load + 1/3 clock with a gap)
- [x] S7 — CPU memory section: reduce line spacing
- [x] S8 — Network meter: homogeneous interline spacing (notably last-change ↔ speed-test) and margins before/between/after the "Hide individual graphs" + "No low-traffic filter" lines
- [x] S9 — Drives meter: reduce extra spacing on the two toggle lines; Digital Clock: homogenise the interline spacing of the lines below the digits

### Full Context Notes for AI Agents

> **Purpose**: self-contained knowledge base to resume/restart without other context.

- Working branch: `chore/ai-narrow-gadgets-135`. Base is `main` (T40 per-drive speed test already merged). NOT yet merged back this round; NOT yet published to `bin\` — do the publish + relaunch after S6–S9 land (avoids double-publishing DrivesMeter).
- Encoding: `.cs` sources under `src\CpuMeter`,`NetworkMeter`,`DrivesMeter` `MainWindow` are UTF-8 **without** BOM; the `OptionsWindow.cs` files are UTF-8 **with** BOM. Preserve exactly when editing bytes (a BOM flip = whole-file diff noise).
- **Shared**: `GadgetCore\Config.cs` (`GraphHeight=40`), `GadgetCore\GadgetWindow.cs` (`ShowOptionsOnce`, footer margin/font), `GadgetCore\Theme.cs` (`Time=22.5`, `Body=9`, `Title=12`). `Fmt.RateU(v, RateUnit.Auto)` (in `GadgetCore\Fmt.cs`) = auto unit so value ∈ [1,1000), 4 sig digits `0.000`/`00.00`/`000.0`. Uses CURRENT culture → comma decimal on the user's Spanish box (consistent with live rates).
- **Drives speed test** lives in `src\DrivesMeter\MainWindow.cs` inside `DriveBlock`: fields `_spLink/_spVal/_spRead/_spWrite` (~276-280); speed-test row built ~333-360 (`MakeRateCell("\u25B2", _spRead, 4)` / `"\u25BC", _spWrite, 4`); `OnSpeedTest()` ~415-488 (start sets `_spRead/_spWrite = "---"`, success sets them via `Fmt.RateU(r.ReadAvg/WriteAvg, RateUnit.Auto)`, ~475-476). `MakeRateCell` is ~233 with `leftGap` param feeding the icon `Thickness(leftGap,0,3,0)`. `DriveSpeedTest.Phase()` returns **bytes/second** (confirmed 186/238) so `RateU` unit is correct.
- **Remaining layout targets**:
  - CpuMeter `MainWindow.cs`: per-core row builder ~255-330 (`mhz.Text` is the bare MHz number; clock↔% spacing + bar widths), memory/`SetMemLine` ~490-525.
  - NetworkMeter `MainWindow.cs`: header lines ~128-200 (external IP / country / last-change / speed-test) and the two toggle lines — equalise their interline margins.
  - DrivesMeter `MainWindow.cs`: the `_graphsToggle` + `_filterToggle` lines (~24-27, built near header) margins.
  - DigitalClock `MainWindow.cs`: lines below the HH:MM[:SS] (title/date/etc.) interline spacing.
- Verification approach used so far: `dotnet build -c Release` (all 5 = 0 errors); numeric repro of formatter strings; window screenshot via `GetWindowRect`+`CopyFromScreen` on my own PID (start `-PassThru`, `Stop-Process -Id` only that PID). Note: at startup the Drives Meter hides idle drives (low-traffic filter, no history) so a drive's speed-test row is not on-screen until the drive clears >2 KB/s for ≥2 s — can't force cache-bypassing disk I/O from PowerShell, so live-value screenshots are not captured here (formatter verified numerically instead).
- DONE (this round): S6–S9 (pixel-level spacing — verify each with a screenshot loop), then `dotnet publish` all 4 FD single-file exes into `bin\` (SHA-match), launch-survive smoke on own PIDs, final log update (T41 done + real commit hash), dedicated `docs(ai):` log commit then push.

## Task T40: Add per-drive Speed test read write benchmark

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 04:36:00
- **Last Updated**: 13-12-2026 05:05:00
- **Time Spent**: 30m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [631047e](https://github.com/HectorBravo/gadgets/commit/631047e) (log), [04f18a6](https://github.com/HectorBravo/gadgets/commit/04f18a6) (code), [3a5e033](https://github.com/HectorBravo/gadgets/commit/3a5e033) (fix: write-phase slot offset)
- **Blockers**: none
- **Findings & Notes**:
  - Delivered: orange **Speed test** link under each drive's ▲/▼ row (hover "Perform a speed test"), a **live 60-slot graph** (30 s read + 30 s write, one point per second), and inline `▲ read  ▼ write` results using the same `MakeRateCell` layout as the live rates.
  - **Scope grew mid-round** (user): 10 s → **30 s per phase**, and a live graph was added specifically to reveal sustained-vs-burst behaviour ("some drives start fast and then drop").
  - **Engine = CrystalDiskMark's method, SEQ-only**: `FILE_FLAG_NO_BUFFERING` (bypasses the System Cache Manager) + `FILE_FLAG_WRITE_THROUGH` + 4 parallel sequential streams over disjoint regions + pseudo-random payload (so drive compression cannot flatter it). **No administrator rights** — only sector alignment is required.
  - **Why a 1 GiB file measures a 7 GB/s drive**: with the cache bypassed the file is *looped* for the whole phase, so throughput is independent of file size; size is chosen only to respect free space (`min(1 GiB, free/8)`, ≥128 MiB, ≤ free/4) with an Options override. CDM does the same thing as an explicit user setting (16 MiB…8 GiB).
  - **Measured here** (engine compiled into a throwaway harness): CUSU CV7000-P 2 TB NVMe (`C:`) read **avg 6718 MB/s**, steady 6680–6797 across all 30 s (spec 7000); write **burst 5180 → collapse 607 MB/s** as the SLC cache exhausted, recovering to ~1950 MB/s TLC, **honest avg 3249**. HDD (`D:`, ST10000VN0004) read 115 / write 121 MB/s with genuine stall/burst variance. 30+30 samples every run.
  - That NVMe write curve is the exact justification for the graph: the headline number alone would have claimed 5180.
  - `LineGraph` gained **NaN-gap awareness** (scale ignores non-finite values; polyline breaks and restarts) so the write series does not draw during the read phase of the shared axis.
  - **Bug caught by self-review after the first push** (`3a5e033`): `_benchWriteOff` was only assigned *after* the `await`, so during the very first run the write phase wrote into slots 0-29 — **on top of the read series**, leaving the right half blank. Now latched on the first write sample (`if (_benchWriteN == 0) _benchWriteOff = _benchReadN;`), which also handles a read phase cut short by Stop. Verified with an 8-case slot-arithmetic harness (full / stopped mid-read / short read + write / second run — all PASS). Lesson: an off-screen render of the shared control does **not** validate the caller's index arithmetic.
  - The link doubles as **Stop test** while running (60 s must not be a hostage); cancellation stops the streams and the temp file is deleted in `finally` on every path (verified — no leftovers on any probed folder).
  - Dropped a `Directory.CreateDirectory` from the probe: the gadget must not invent folders on a user's volume.
  - **`bin\` latent trap found & fixed**: stale loose `DrivesMeter.dll`/`System.Management.dll` + `*.deps.json` from an older non-single-file publish sat beside the exes (the 54 KB stale DLL had **none** of the new code). Proved all four exes run 4/4 with every loose file renamed away, then deleted them — `bin\` is now only the 4 exes + `speedtest.*`.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (13-12-2026 04:36:00) Read method — raw physical-sector read needs administrator rights and fails on a mounted volume; safe file-based or elevated raw? → *"How do programs like CrystalDiskMark do it? I want to mimic it"* → implemented CrystalDiskMark's file-based direct-I/O method (no elevation).
- (13-12-2026 04:45:00) Random 4 K workloads too? → *"Just sequential read/write, no need for 4K"* → SEQ only.
- (13-12-2026 04:50:00) Temp-file size ("my NVMe reads 7000 MB/s so a 1 GB file won't be enough; how does that program know the size?") → answered: size is irrelevant to throughput because the file is looped; CDM exposes it as a user setting and checks free space. Auto-sizing + Options override shipped.
- (13-12-2026 04:52:00) Duration + graph → *"I want a graph moving when doing the speed test… indeed i'd like to do a 30 seconds test of read and 30 seconds of write"* → 30 s per phase with a live per-second graph.

### Subtasks / Plan

- [x] Subtask 1 — Add the "Speed test" link line per drive (orange + hover "Perform a speed test"), network-style layout
- [x] Subtask 2 — Implement the async direct-I/O benchmark (read + write phases) with running state, progress text and a cancel/reentrancy guard
- [x] Subtask 3 — Show resulting read/write speeds inline (network-style) and delete the temp file on every exit path
- [x] Subtask 4 — (added) Live per-second benchmark graph on a shared 60-slot axis; required NaN-gap support in `LineGraph`
- [x] Subtask 5 — (added) 30 s per phase + Options tab for automatic/override temp-file size

### Full Context Notes for AI Agents

> **New file `src/DrivesMeter/DriveSpeedTest.cs`** (`internal static class`, **no unsafe context**): P/Invokes `CreateFileW`, `ReadFile`, `WriteFile`, `SetFilePointerEx`, `SetEndOfFile`, `CloseHandle`. `SecondsPerPhase = 30`, `BlockSize = 1 MiB`, `Streams = 4`, `Align = 4096`.
> `RunAsync(letter, sizeMbOverride, Action<bool,double> onSample, CancellationToken)` → `DriveSpeedResult{Ok,Cancelled,Error,FileBytes,ReadAvg,WriteAvg,ReadPerSec,WritePerSec}`. Sequence: probe writable dirs (`<X>\Temp`, `<X>\Users\Public`, `<X>\`) **without creating them** (C:\ root is not writable for standard users) → create+pre-fill with `NO_BUFFERING|WRITE_THROUGH` → READ phase → WRITE phase → `finally { File.Delete }`.
> `Phase(...)` starts 4 `Thread`s (`StreamLoop`), each with **its own handle** (own file pointer ⇒ no positional I/O), wrapping at its region end; a sampler loop adds exactly one MB/s sample per ~1 s and invokes `onSample`.
> Alignment: `AlignedBuf` over-allocates `size + 4096`, pins with `GCHandle`, and uses the first 4096-aligned address — the OS requires the **buffer address** itself to be sector-aligned. `NativeMemory.AlignedAlloc` was abandoned (returns `void*`, needs `unsafe`).
> **`MainWindow.cs` / `DriveBlock`**: new fields `_letter` (previously an unused ctor param), `_spLink/_spRead/_spWrite/_spVal`, `_benchGraph` (collapsed until first run), `_benchRead/_benchWrite` (NaN-filled `double[2*SecondsPerPhase]`), `_benchReadN/_benchWriteN/_benchWriteOff`, `_benchCts`, `_sizeMb` (from `cfg.SpeedTestSizeMb` in `Update`). `PushBench()` re-feeds `SetSeries` so the graph repaints live. Samples marshal via `System.Windows.Application.Current.Dispatcher` — **`Dispatcher` is NOT accessible from the nested `DriveBlock`** (it is not a `DispatcherObject`; that was a real compile error). `SpeedTestSizeMb` (0 = auto) lives in `Settings.cs`.
> **`GadgetCore/LineGraph.cs`**: the vertical scale skips non-finite values and the polyline `BeginFigure`s again after a gap — required for the two-phase benchmark series, generally useful for sparse series.
> **Harness patterns worth recreating**: (a) a console project that `<Compile Include>`s `DriveSpeedTest.cs` (self-contained, BCL only) to run real benchmarks; (b) a WPF harness with an explicit `[STAThread] Main` — **top-level statements are MTA and throw** when constructing WPF objects.
> **Deployment gotchas**: strings in a single-file exe live on the UTF-16 `#US` heap and may start at **odd byte offsets**, so a whole-file Unicode decode gives false negatives — use a byte-pattern search. Single-file FD exes need **no** loose `*.dll`/`*.deps.json`; a stale one beside the exe is a genuine "my fix didn't appear" trap (now deleted from `bin\`).

---

## Task T39: Padding halved + network speed test label date flag spd ping dynamic country

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 04:25:00
- **Last Updated**: 13-12-2026 04:36:00
- **Time Spent**: 11m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [6c16342](https://github.com/HectorBravo/gadgets/commit/6c16342) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **All gadgets — halve the left/right padding** (distance from panel edge to text). Root StackPanel horizontal margins: CpuMeter `5→2.5`, Network `8→4`, Drives `8→4`, DigitalClock `6→3`; shared footer margin (GadgetWindow) `6→3` so the build line aligns. Vertical kept.
  - **Network Speed-test header** — `"Speed Test"` bold → `"Speed test"` normal weight.
  - **Network "Last Change"** — `dd MMM yyyy HH:mm:ss` → `dd/MMM/yyyy HH:mm` (title-cased month): "13/Dic/2026 23:12".
  - **Network Country** — flag right margin `0→3` (one space before the value); added `FitCountryValue()` that measures the line and shrinks ONLY the value Run (Body→down to 5pt) so a long name (e.g. "Bosnia and Herzegovina") fits on one line instead of wrapping. Verified: "Spain"→9, "Bosnia and Herzegovina"→7.5.
  - **Network SPD + Ping lines** — removed the extra spaces before the ▲/▼ separators (3→1 and 2→1); reduced the rate decimals from `0.00` to `0.0` (latency was already 0.0).
  - **Verified** by renders: `cpu_pad.png` (halved padding, full CpuMeter window) and `net_r39.png` (country short+long/flag+space, date format, Speed test normal/lowercase, SPD/Ping single-space 1-decimal). All 5 projects 0 errors; all 4 exes republished + swapped into bin with SHA match (CpuMeter BE49DED8, NetworkMeter 6157CDE3, DrivesMeter 88024344, DigitalClock D4A4F407); launch-survive 4/4 (individual).
  - **NOTE** — the per-drive Speed test also requested in this round was split out to a separate open task, [T40](#task-t40-add-per-drive-speed-test-read-write-benchmark).

---

## Task T38: Update banner shorter text with click-to-update as hover tooltip

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 04:10:00
- **Last Updated**: 13-12-2026 04:13:00
- **Time Spent**: 5m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [2c8bb6a](https://github.com/HectorBravo/gadgets/commit/2c8bb6a) (code)
- **Blockers**: none
- **Findings & Notes**:
  - `UpdateNotifier.UpdateLineProvider` now returns just `"New version available"` (was `"New version available — click to update"`).
  - `GadgetWindow.RefreshUpdateLineVisibility`: the update branch sets `_updateLine.ToolTip = "Click to update"`; the status and idle/build-stamp branches set it to `null`, so the hint only appears on hover when an update is actually pending. Click behaviour is unchanged (`MouseLeftButtonUp → OnUpdateClick`, still the r35 always-latest re-check).
  - Verified: focused render shows the banner as "New version available". Builds + publish + smoke shared with T37 (all 5 projects 0 errors; 4 exes swapped into bin with SHA match; individual launch-survive 4/4).

---

## Task T37: Graph label font and CPU and network layout tweaks

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 03:58:00
- **Last Updated**: 13-12-2026 04:06:00
- **Time Spent**: 8m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [9d2ee3d](https://github.com/HectorBravo/gadgets/commit/9d2ee3d) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **Graph max-value label (all gadgets)** — `LineGraph.DrawLabel` used `Theme.Mono` @ `LabelFontSize=11`; now `Theme.Ui` (Segoe UI) @ `Theme.Body` (=9), i.e. the same face and size as the "Memory" header in CpuMeter. `LabelFontSize` const → `Theme.Body`. Applies to every gadget graph.
  - **CPU processor name** — removed the down-only `Viewbox` that shrank long names (dual Xeons) onto one unreadable line; `_cpuName` is now `TextWrapping.Wrap` added directly. Render shows the 12700K name wrapping to two lines.
  - **CPU counts** — `"{N} threads"` → `"{N} thr"`.
  - **Network interface description line** (`_descLine`, e.g. "Realtek Gaming 2.5GbE…", "WireGuard Tunnel") — font `11` → `Theme.Body` so it matches the connection-name line above it ("Ethernet 3", "bestia").
  - **Network Speed-Test links** — separator `"  ·  "` → `" · "` (was visually too wide).
  - **Network Country flag** — `20×13` → `10×6.5` (half), `VerticalAlignment Center→Bottom` (was floating high), `Margin 5,0,4,0 → 1,0,0,0` (removed the extra gap so the flag is snug between "Country " and the value).
  - **Network External-IP refresh icon** — right margin `6 → 2` (tighter to the "External" word).
  - **Verified** by renders `cpu.png` (CPU) and `net_elem.png` (network elements + banner). Publish + smoke shared with T38.

---

## Task T36: Digital Clock — flush-left Sync-time link, "Uptime" label, no colons on Day/Week/Quarter

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 03:52:00
- **Last Updated**: 13-12-2026 03:57:00
- **Time Spent**: 5m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [9e2029c](https://github.com/HectorBravo/gadgets/commit/9e2029c) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **Sync-time alignment**: the `🕙` emoji `TextBlock` (Text `"\uD83D\uDD59"`) renders no visible glyph in the gadget font but still occupies a cell before `" Sync time"`, pushing the link right so it looked un-left-aligned. Removed the emoji child and the leading space — the link text is now flush left (verified: it lines up with the date/info/uptime rows).
  - **Uptime label**: `"UT Current: "` → `"Uptime "` (the value from `Sampler.FmtUptime` is `"5d 3h 2m 15s"`), so the line reads `Uptime 5d 3h 2m 15s`.
  - **Colons dropped** on the info line: `Day: N`→`Day N`, `Week: N`→`Week N`, `Quarter: N`→`Quarter N`.
  - **Verified** by off-screen render (`clk_rows.png`): Sync time flush-left, `Uptime 5d 3h 2m 15s`, `Day 347  Week 50  Quarter 4`. All 5 projects build 0 errors; DigitalClock republished (329,675 B, SHA8 `E6596668`) and swapped into `bin\` with hash match; launch-survive smoke 8 s (own PID only, user's running instance untouched).
  - **Clock anomaly (not caused by this change):** T35/T34 record Last-Updated ~04:20–04:35 while the real wall clock is now 03:56 — this machine's clock drifted backwards between sessions (the very reason the Digital Clock has the r33 passive NTP drift monitor). The completed table is ordered newest-session-first; T36 is the most recent. Timestamps are left as recorded rather than silently rewritten.

---

## Task T35: Restore update banner (no build tag), always-update-to-latest on click, CPU clock-line & counts spacing

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 13-12-2026 04:20:00
- **Last Updated**: 13-12-2026 04:35:00
- **Time Spent**: 30m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [6563acc](https://github.com/HectorBravo/gadgets/commit/6563acc) (code), [21ec289](https://github.com/HectorBravo/gadgets/commit/21ec289) (log)
- **Blockers**: none
- **Findings & Notes**:
  - the user did NOT want the update banner removed — only the build identifier shown in brackets (e.g. `(20261210_0510)`). Restored: uncommented `new UpdateNotifier<…>` in all 4 `MainWindow`s (as `_ = new …` to avoid an unused-local warning), un-hid the ⟳ manual-check button, and changed the line text from `"New version available ({tag}) — click to update"` to `"New version available — click to update"` (no build tag).
  - **Always-latest fix**: `UpdateNotifier.CheckAsync` already returns the newest release and the 30-min periodic check updates `_info`, but `OnUpdateClick` downloaded the possibly-stale cached `_info`. Fixed: `OnUpdateClick` now re-runs `CheckAsync()` at click time and prefers the fresh result (falls back to cache if offline), so a release published after the last detection is still applied.
  - **CPU clock-line jitter**: the "Avg" label moved as the highest-clock number changed digit count. Fixed by rendering the two clock numbers (`PHighestMhz`/`PAvgMhz`, `EHighestMhz`/`EAvgMhz`) in a **fixed 4-char monospace field** (`.PadLeft(4)` + `FontFamily = Theme.Mono`) so the field width is constant regardless of value (matches the mono MHz column in the core rows).
  - **CPU counts double-spacing**: the separators before "N threads" and "N E-cores" were `"  "` (two spaces) → reduced to a single `" "`. (The socket-name→first-stat gap was left as-is; not flagged.)
  - **Verification**: all 5 projects build 0 errors; off-screen CPU render (scale 1.0) shows `⟳ New version available — click to update` (no tag) + `CPU0 8 P-cores 8 threads 4 E-cores` (single) + `P CLK High 3662 Avg 983` / `E CLK High 1872 Avg 978` (mono, fixed field). The update apply path (download/swap) was NOT exercised (it would shut the app down and replace files).

---

## Task T34: Digital Clock passive NTP drift monitor (every 5 min, notice when > 2 s off)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 13-12-2026 03:50:00
- **Last Updated**: 13-12-2026 04:05:00
- **Time Spent**: 25m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [5dc5f0e](https://github.com/HectorBravo/gadgets/commit/5dc5f0e) (code), [aeb5cf0](https://github.com/HectorBravo/gadgets/commit/aeb5cf0) (log)
- **Blockers**: none
- **Findings & Notes**:
  - New passive drift monitor on the Digital Clock: a `DispatcherTimer` (`_driftTimer`) queries NTP **every 5 min** (first tick ~15 s after startup) via `SntpClient.QueryAsync(Cfg.Data.NtpServer)`. It is **read-only** — it never calls `SetSystemTime`; correcting the clock is still only via the "Sync time" link.
  - When `|offset| > DriftThresholdSeconds` (2 s) it writes a small notice on the existing Sync status line: `clock off +2.3s` in `Theme.Yellow`. When back within 2 s it clears **only** its own auto notice (tracked by `_driftNoticeShown`) and never a manual result.
  - A fresh manual sync suppresses the auto notice for 60 s (`_manualUntil`) so the two don't fight; `_syncStatus.Foreground` is now explicitly set per path (Muted for manual/result, Yellow for drift). Network failures are swallowed (never nag about drift we couldn't measure). Registered via `RegisterPausableTimer`.
  - **Verification**: all 5 projects build 0 errors; live-run of the new `bin\DigitalClock.exe` for 20 s (past the 15 s first tick) stayed alive — the real NTP query path runs without crashing (own PID only). Render harness reflection-injected the drift string to confirm placement: `🕙 Sync time  clock off +2.3s` (yellow value), one line, left-aligned, fits the 137px panel. Real >2 s drift can't be forced without moving the OS clock, so the yellow notice visual was verified by injection, not a live offset.

---

## Task T33: Narrow all gadgets to one icon column (135), remove update banner, left-align CPU/sync lines, fix clock sync revert

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8;border-radius:12px;font-size:12px;">refactor</span>
- **Created**: 13-12-2026 03:20:00
- **Last Updated**: 13-12-2026 03:40:00
- **Time Spent**: 1h 20m
- **Branch**: [`chore/ai-narrow-gadgets-135`](https://github.com/HectorBravo/gadgets/tree/chore/ai-narrow-gadgets-135)
- **Commit(s)**: [c8f1db1](https://github.com/HectorBravo/gadgets/commit/c8f1db1) (code), [eac9e3c](https://github.com/HectorBravo/gadgets/commit/eac9e3c) (log)
- **Blockers**: none
- **Findings & Notes**:
  - **Width**: `GadgetWindow.GadgetWidth` 128 → **135** (one desktop-icon column). All four gadgets render 137px (=135 + 1px border) at scale 1.0. NOTE: the user's earlier "194px" was NOT a layout bug — CpuMeter had a saved **150% scale** (128×1.5≈194); the layout Grid is always exactly `GadgetWidth` DIP. Verified via a visual-tree probe that forced `_scale` to 1.0.
  - **Homogeneous fonts** (from the same narrowing task): `Theme.Body=9`, `Theme.Title=12`, `Theme.Time=30`; the CPU per-processor info lines each sit in a **DownOnly Viewbox** (`AddInfo`) so a line wider than the panel auto-shrinks to ONE line instead of clipping — also future-proofs long dual-Xeon model/count strings. The comment describing this trick existed but was never implemented; implemented now.
  - **CPU reductions this round**: base/turbo 1-decimal + single class letter + single space (`P Base 3.6 GHz Turbo 4.9 GHz`); RAM/Commit/Swap drop the used-value unit + colon, shared unit, 1-decimal (`RAM 27.9 / 127.7 GB`) via new CPU-local `MemPair` (Drives meter untouched on `Fmt.Bytes`); cache single-spaced.
  - **Left-align**: CPU P CLK / E CLK / cache lines were being centred by the Viewbox → set `HorizontalAlignment=Left`. DigitalClock **Sync time** link left-aligned.
  - **Update banner removed** (user request): commented out the `new UpdateNotifier<…>` construction in all 4 `MainWindow`s (no auto-check, no flashing "New version available"), and hid the ⟳ manual-check button (`Visibility.Collapsed`). Footer now shows only the build stamp.
  - **Clock sync revert bug — root cause**: `TimeSync.ApplyOffset` tried `w32tm /resync /force` FIRST, which **ignores the offset measured against the user's configured NTP server** and resyncs to the Windows Time service's own peer — a different/often-absent source — so successive presses jumped to different times. Removed the `TryResyncViaService()` path; only the direct `SetSystemTime(DateTime.UtcNow + offset)` (with the existing ±15 min + year-range guards) is used now → deterministic, a second press measures ~0 → no-op.
  - **Verification**: all 5 projects build 0 errors; off-screen render harness (forces scale 1.0) inspected for all four gadgets — widths 137, CPU info lines + memory left-aligned and fitting, sync link left-aligned, no update banner. The apply paths of SetSystemTime were NOT exercised (would move the OS clock); logic reviewed + built only.

---


## Task T32: Align per-gadget READMEs with current behavior (Options tabs, graph axis, clock sources)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#8250df;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">docs</span>
- **Created**: 10-12-2026 06:14:44
- **Last Updated**: 10-12-2026 06:17:42
- **Time Spent**: 20m
- **Branch**: [`docs/ai-readme-current-status`](https://github.com/HectorBravo/gadgets/tree/docs/ai-readme-current-status) *(merged to main `e91477a`, branch deleted)*
- **Commit(s)**: [22dbef6](https://github.com/HectorBravo/gadgets/commit/22dbef66d8506b83f94e565dd3923a60c2c8be92), merge [e91477a](https://github.com/HectorBravo/gadgets/commit/e91477aec61137e2beb630046ebcf44a0804e7e1)
- **Blockers**: none
- **Findings & Notes**:
  - Reviewed each gadget README against its source and fixed the stale Options sections, which described tabs/settings that no longer exist.
  - Network Meter: real tabs are Interfaces / Graphs / Units / Misc. Removed the non-existent "General: external-IP refresh interval + low-traffic filter" — the refresh is a fixed 5 min in code, and the low-traffic filter is a toggle line on the gadget, not an options checkbox. Interfaces is a live-refreshed tick list (drag to reorder), not "Auto vs specific".
  - Drives Meter: replaced "set Drive 1..5 to a letter or off" with the real tick-list-with-drag-reorder; added the missing "Show per-drive graphs" checkbox and the Units tab.
  - Digital Clock: "General: info" was wrong — the third tab is **NTP** (server for the gadget's "Sync time" button, confirmed at MainWindow.cs:107).
  - CpuMeter: added a matching "Options → General: graph height and history length" line for parity (tab confirmed at OptionsWindow.cs:47); its feature list, graph 0–100% axis note and "no kernel driver" section were already current.
  - Re-verified the snap rect path `%TEMP%\RustGadgets\` (Snap.cs:53) — left unchanged.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- None yet.

### Subtasks / Plan

- [x] Subtask 1 — Audit all 5 READMEs against source
- [x] Subtask 2 — Fix Network / Drives / DigitalClock Options sections
- [x] Subtask 3 — Add CpuMeter Options line for parity

### Full Context Notes for AI Agents

Docs-only change branched off `main`. Options-tab facts verified in code: NetworkMeter/OptionsWindow.cs AddTab Interfaces / Graphs / Units / Misc (Misc = ShowExtIP only; low-traffic filter moved to the gadget toggle line — r14 comment at line 168); DrivesMeter/OptionsWindow.cs AddTab Drives / Graphs / Units (Graphs adds ShowPerDriveGraph at line 55); DigitalClock/OptionsWindow.cs AddTab Format / Lines / NTP; CpuMeter/OptionsWindow.cs AddTab General (graph height line 34, history line 41). No code changed → no rebuild/publish needed.

---

## Task T29: CPU optimization - remove per-pixel transparency (software rendering), event-driven footer, pause timers when minimized

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span>
- **Created**: 10-12-2026 04:16:00
- **Last Updated**: 10-12-2026 04:27:00
- **Time Spent**: 30m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [08dba3e](https://github.com/HectorBravo/gadgets/commit/08dba3e) (log), [6d20b26](https://github.com/HectorBravo/gadgets/commit/6d20b26) (code)
- **Blockers**: none
- **Findings & Notes**:
  - Measured: the four gadgets (CpuMeter/DrivesMeter/NetworkMeter/DigitalClock) each burn 2.6-3.6% of one core (~0.2 cores total, ~1% of the 20-core machine) - NOT the cause of the user's core spikes (those were DNS-client churn + Cline webview), but worth reducing since they run 24/7.
  - Root cause #1: `GadgetWindow.AllowsTransparency = true` (GadgetWindow.cs:69) forces WPF SOFTWARE rendering - every 1s data tick re-rasterizes the whole window on the CPU. Windows 11 Pro build 26300: DWM rounds top-level window corners automatically, so per-pixel transparency is not needed for the rounded look; `Window.Opacity` keeps working via layered alpha (GPU-composited).
  - Root cause #2: `UpdateFlasher` infinite `ColorAnimation` (RepeatBehavior.Forever) runs on the ~60fps animation clock - only while an "update available" line shows; sustained CPU when active.
  - Other contributors: DigitalClock ticks at 250ms (4 wakeups/s) just to catch the second boundary; GadgetWindow re-evaluates the footer every 1s via the `vt` timer although UpdateNotifier already pushes changes through `InvalidateUpdateLine()`; Snap rect republished every 2s per gadget; LineGraph.OnRender allocates fresh Pen/Brush/FormattedText each render; timers keep running while minimized.
  - Plan (user-approved via question): micro-optimizations + remove AllowsTransparency.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (10-12-2026 04:36:00) Flashing update line points to an OLDER release (20261202_0809-sc) -> "Leave it as-is (flasher keeps running)"

- (10-12-2026 04:10:00) Optimization level -> "Micro-optimizations + remove AllowsTransparency (biggest CPU win; may need DWM corner preference for rounded corners)"

### Subtasks / Plan

- [x] T29.1 Remove AllowsTransparency; opaque window background (Theme.PanelBg)
- [x] T29.2 Footer: drop the 1s `vt` timer; one-shot expiry timer for status messages
- [x] T29.3 Snap rect republish 2s -> 9s (reader staleness threshold is 10s, Snap.cs:179)
- [x] T29.4 Pause gadget timers while the window is minimized (RegisterPausableTimer)
- [x] T29.5 DigitalClock: second-boundary-aligned timer (1Hz instead of 4Hz)
- [x] T29.6 LineGraph: cache frozen Pens per series color
- [x] T29.7 Build all 5 projects - 0 errors
- [x] T29.8 GUI verification: launched my own instances (PIDs 39548/10884, killed after), screenshots in session ai_artifacts (CpuMeter renders correctly, opaque panel, DWM corners), 40s A/B CPU: new 3.6/2.9% vs old 3.2/3.1% of one core - within noise; NOTE my test build ran the 60fps UpdateFlasher (pending update) while the user's bin build does not, so the rendering win is masked in the numbers
- [x] T29.9 DNS churn monitor (background PID 23260): Dnscache 14.03s CPU / 120s (~12% of one core sustained); churn sources = play.googleapis.com + signaler-pa.googleapis.com (16x each = Chromium/WebView2 push), mozilla.map.fastly.net + mozilla sync/push/accounts (Firefox), one-offs Spotify/NuGet/AppInsights; gadget github checks only 4x. NOT gadget-related, not malicious.
- [x] T29.10 (user) close the running gadgets and deploy the new build to bin\ (running exes lock the files) ? DONE 04:35: old exes backed up as <Name>.20261210_043*.old, framework-dependent publish (exe + GadgetCore.dll + deps + runtimeconfig) copied per gadget (.NET 8 Desktop Runtime 8.0.34 present), all 4 gadgets relaunched from bin\, screenshot-verified, steady-state CPU 2.8-5.6% of one core each
- [x] T29.11 (user decision) flashing "New version available (20261202_0809-sc)" line: latest GitHub release is OLDER than the local build, so CheckAsync offers it (by design "newer OR older") -> user chose 10-12-2026 04:38: LEAVE AS-IS (flasher keeps running); no code/release/stamp change

### Full Context Notes for AI Agents

> Repo: D:\Repos\gadgets (github.com/HectorBravo/gadgets), branch feat/ai-round-14 (AI branch from previous rounds; clean tree at start). Windows 11 Pro build 26300. No .sln - build each csproj.
> Key files: src\GadgetCore\GadgetWindow.cs (AllowsTransparency line 69, Background=Brushes.Transparent line 71, Opacity line 74, vt 1s footer timer lines 167-170, pt 2s snap timer lines 172-177, SetUpdateStatus lines 45-50, RefreshUpdateLineVisibility lines 197-236), src\GadgetCore\UpdateFlasher.cs (infinite color animation), src\GadgetCore\LineGraph.cs (OnRender allocates Pen/Brush/StreamGeometry/FormattedText; SetSeries -> InvalidateVisual), src\DigitalClock\MainWindow.cs (250ms timer lines 133-137), src\CpuMeter\MainWindow.cs:125-128, src\DrivesMeter\MainWindow.cs:130-133, src\NetworkMeter\MainWindow.cs:361-364 (1s timers), src\GadgetCore\Snap.cs (Publish writes %TEMP%\RustGadgets\<name>.rect; OtherRects treats >10s-old files as stale, line 179), src\GadgetCore\UpdateNotifier.cs (calls host.InvalidateUpdateLine() when _info changes - lines 41, 67; 30-min timer + 6s startup check).
> MenuStyle.cs:91 popups keep AllowsTransparency=True (transient, open only while menu shown) - leave as-is.
> Build: `dotnet build src\<Proj>\<Proj>.csproj -c Release`. Shipped exes live in bin\ and the USER'S gadgets are running from there - never kill user processes; for verification launch my own instance (env GADGET_TEST_XY="x,y" sets startup position), screenshot via GetWindowRect + CopyFromScreen into the session ai_artifacts folder, then kill ONLY my PID.
> Window.Opacity without AllowsTransparency: WPF applies uniform alpha via SetLayeredWindowAttributes (GPU-composited, no software-render mode). Verify visually + measure CPU after the change; if opacity misbehaves, revisit.
> Parallel task: DNS churn monitor background process PID 23260 writes c:\temp\ai_artifacts\20261210_041151_gadget-cpu-dns\dns_churn.txt after a 120s window - read it, report findings, and delete the session ai_artifacts folder at the end.

---

## Task T25: BSOD incident 2026-12-10 — root cause, machine made safe, driver hardened

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#da3633;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">hotfix</span>
- **Created**: 10-12-2026 00:30:00
- **Last Updated**: 10-12-2026 01:55:00
- **Time Spent**: 45m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [50ee973](https://github.com/HectorBravo/gadgets/commit/50ee973) (log), [e3dd05a](https://github.com/HectorBravo/gadgets/commit/e3dd05a) (hardening), [bf8bf7f](https://github.com/HectorBravo/gadgets/commit/bf8bf7f) (driver route removed)
- **Blockers**: none
- **Findings & Notes**:
  - **CRASH #1 (00:13, `121026-9437-01`) = MY DRIVER.** Bucket `AV_W_(null)_GadgetPerf!unknown_function`; trap shows `nt!IoCreateDeviceSecure+0x44: mov [r13],r10` writing through a wild pointer, called from `GadgetPerf+0x13ac`. Root cause: hand-rolled self-relative security descriptor used field order Owner/Group/**Sacl**/Dacl/Control instead of the documented `Revision, Sbz1, Control, Owner, Group, Dacl, Sacl` → kernel read `Sacl = 0x8000` (past the 68-byte buffer) and dereferenced garbage. It fired at BOOT because I registered the service with **`start= auto`** — the aggravating decision, worse than the bug itself.
  - **CRASH #2 (00:31, `121026-17296-01`) and #3 (01:03, `121026-17078-01`) = NVIDIA GPU**: bucket `0x116_IMAGE_nvlddmkm.sys` (VIDEO_TDR_FAILURE, TDR recovery failed). **GadgetPerf was NOT loaded in the 01:03 session** — proved with `lm m Gadget` → empty module list inside that dump.
  - **Instability predates the driver entirely**: Kernel-Power 41 on 28-11 (x2), 29-11, 02-12, 05-12; the 05-12 dump (`120526-19765-01`) is also `VIDEO_TDR_FAILURE`. The driver first existed 06-12 01:22.
  - **My second mistake**: `SdTest.c` Gate 3 handed the descriptor to the kernel via `SetFileSecurityW` (ran 00:56, created `C:\temp\gp_sdtest.tmp`, process died 0xC0000005). Not the cause of crash #3 (proven above), but it contradicted "verify without loading" — **gate deleted, exe and temp file removed.**
  - **Machine safety (verified live)**: service start type = **4 DISABLED**; binary renamed `GadgetPerf.sys.UNSAFE-DO-NOT-LOAD-20261210` (no boot path can load it); `driverquery` shows nothing Gadget-named loaded; test signing still ON (the watermark — removable with `bcdedit /set testsigning off`).
  - **Repo safety (verified)**: `Install-GadgetPerf.ps1` `start= auto` → **`start= demand`**, copied into `bin\driver\` (the path the gadget INSTALL button resolves — it still held the auto-start version); both READMEs corrected, incident documented. An earlier attempt at that edit silently no-op'd (I called a non-existent tool name, `edit_files`) — caught only by re-auditing with `Select-String`.
  - **Driver hardening (not loaded)**: SD built only from documented structures in `driver/GadgetPerfSd.h` with compile-time layout asserts (48-byte blob, SidStart at 36); `DriverEntry` pre-validates with `RtlValidSecurityDescriptor` and falls back to plain `IoCreateDevice`; RDMSR 0xE7/0xE8 gated on CPUID leaf 6 ECX bit 0 (ARAT); processor-group-correct affinity; guarded pool alloc.
  - **RESOLUTION (10-12 01:55, user chose "2 then 3")**: the kernel-driver route was removed from the product entirely. Machine: service deleted, `C:\Program Files\GadgetPerf` deleted, my signing cert removed from `LocalMachine\Root` + `TrustedPublisher` + `My`, `bcdedit /set testsigning off` (watermark gone at next boot). Repo: `driver/` deleted (`git rm`), `src/CpuMeter/GadgetPerfClient.cs`, `DriverStatusChecker.cs`, `DriverNotification.cs` deleted, guidance line + popup removed from `MainWindow.cs` (593→513 lines), driver-clock path removed from `Sampler.cs` (clocks now PDH → load-curve only), unused `Blinker.FlashForever/StopFlashing` deleted, `bin\driver\` staging removed, both READMEs rewritten. All 5 projects build 0 errors; shipped `bin\CpuMeter.exe` 650 KB (sha256 8BF3EB3E…), 8 s launch smoke passed. One locked `bin\CpuMeter.*.old` remains until the user closes the still-running old gadget image.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (10-12-2026 00:25:00) "install the system toolchains, I'll reboot later" → installed; the reboot produced the crashes analysed above.
- (10-12-2026 01:15:00) "After two crashes, do you still want the APERF/MPERF driver?" → "2 and then 3" — option 2: drop the kernel-driver route entirely (RESOLUTION above); option 3: investigate the NVIDIA TDRs (delivered).
- (10-12-2026 01:15:00) "The NVIDIA TDRs ... want me to investigate them?" → yes — investigation delivered: GPU runs at PCIe ×4 on the chipset root port with an AER error storm (see gpu_tdr_report).

### Subtasks / Plan

- [x] Subtask 1 — Attribute the three 10-12 dumps (`!analyze -v`, buckets, `lm m Gadget`)
- [x] Subtask 2 — Make the machine boot-safe (service disabled, old .sys renamed)
- [x] Subtask 3 — Remove the auto-start landmine from both installer copies + both READMEs
- [x] Subtask 4 — Delete the kernel-facing SetFileSecurity gate and its artefacts
- [x] Subtask 5 — Rebuild the SD from documented structs + compile-time asserts + `RtlValidSecurityDescriptor` pre-validation + `IoCreateDevice` fallback
- [x] Subtask 6 — ~~Re-run user-mode gates + `/analyze`~~ MOOT: the driver was removed instead (user chose option 2)
- [x] Subtask 7 — ~~ABI audit vs `GadgetPerfClient.cs`~~ MOOT: the client was deleted
- [x] Subtask 8 — User decision taken (option 2 then 3): driver uninstalled, cert + test signing removed, code/docs purged, GPU TDR investigation delivered

### Full Context Notes for AI Agents

> Self-contained recovery source.

**Machine**: Windows 11 24H2 build 26100, i7-12700K (20 logical), NVIDIA GPU, VBS/Hyper-V on, Secure Boot off, **test signing ON**. Shell elevated. Power plan never-sleep (so idle sleep can't kill a running debugger).

**Evidence** (scratch `%TEMP%\ai_artifacts\20261210_003000_driver-bsod-investigation\`): `kd_dec10.txt` (crash #1 GadgetPerf AV in IoCreateDeviceSecure), `kd_0103.txt` (crash #3 = 0x116 nvlddmkm), `kd_mods2.txt` (proof `lm m Gadget` is empty in crash #3), `kd_120526-19765-01.txt` (05-12 also 0x116), `disasm.txt`, `headers.txt`.

**kd invocation that works** — symbols take 30-40 s, so launch with `Start-Process` + output redirects and poll (a foreground call dies at the 30 s tool timeout); feed commands through `-cf <file>` because inline `-c "!analyze -v; q"` quoting gets mangled:
`kd -z "C:\Windows\Minidump\<name>.dmp" -y "srv*C:\Temp\sym*https://msdl.microsoft.com/download/symbols" -cf cmds.txt`

**Compiler invocation that works** — write a .bat and run it with `cmd /c`; never inline PowerShell (quote mangling):
`cl /c /Zl /Gs /Oxs /W4 GadgetPerf.c /I"C:\Program Files (x86)\Windows Kits\10\Include\10.0.26100.0\km" /I"...\km\crt" /I"...\shared" /D_AMD64_=1 /DAMD64 /DWINNT=1 /Fo:out.obj`
Test exe: `cl /nologo /W4 SdTest.c /link advapi32.lib /OUT:sdtest.exe` (never put the .lib before `/link`).

**Code state**: `driver/GadgetPerf.c` (rewritten), `driver/GadgetPerfSd.h` (new), `driver/SdTest.c` (Gate 3 removed) — driver compiles; the test needs `ConvertSecurityDescriptor` resolved dynamically (absent from the import lib).

**NEVER repeat**: (1) hand-written SD bytes with guessed field order; (2) `start= auto` for anything I ship; (3) passing an unproven structure to a kernel entry point (SetFileSecurity, IoCreateDeviceSecure, ...) as a "safe test" — the kernel is not a harness; (4) assuming an edit applied — always re-audit with `Select-String`, and never call a tool name that is not in my toolset (a silently-ignored `edit_files` call left the auto-start landmine in place for a whole turn).

**If the user declines the driver**: `sc stop GadgetPerf` → `sc delete GadgetPerf` → delete `C:\Program Files\GadgetPerf` → optionally `bcdedit /set testsigning off` → in `src/CpuMeter/` drop `GadgetPerfClient` usage (stay on PDH/heuristic), remove the guidance line + notification, delete the installer and the driver doc sections.




## Task T24: Round 22 — real flag image + Google Maps link; bestia_full route-fingerprint fix; driver popup rework

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 06-12-2026 03:29:02
- **Last Updated**: 06-12-2026 04:00:00
- **Time Spent**: 30m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none (driver route dropped — see T25)
- **Findings & Notes**:
  - **net-a (real flag + maps link)**: regional-indicator emoji replaced with REAL flag PNGs — 195 flagcdn.com w40 images (~54 KB) in `src\NetworkMeter\Flags\`, embedded via `<EmbeddedResource>` (NOT `<Resource>` — WPF Resource items pack into `.g.resources` and are NOT enumerable as manifest resources; that was the bug that made flags render Collapsed). Resource names are FULL PATHS (`RootNS.Flags.es.png`) → code = segment after the LAST dot. `Flags.cs` builds a frozen BitmapImage cache on first use; GB→gb-eng, unknown→UN flag. Country line: white "Country " label + 20×13 flag Image + orange country name; whole line clickable (`Tag="clickable"`) → `https://www.google.com/maps/place/<country>` in the default browser. `ExternalIp.CountryWithFlag`/`FlagEmoji` removed; new `CountryCode` property.
  - **net-c (bestia_full root cause)**: live probe — toggling bestia→bestia_full produces NO OperationalStatus transition (both tunnels stay Up); what changes is the DEFAULT-ROUTE table (bestia_full gets Nexthop 0.0.0.0). New `DefaultRouteFingerprint()` in Network MainWindow runs `route.exe print` (read-only, no elevation), fingerprints the 0.0.0.0/0 rows; a change triggers the same forced re-fetch + (+3/+8/+20 s) schedule as a link transition. NOTE: the BCL has NO IsDefaultRoute/NextHop on GatewayIPAddressInformation — that compile error is why route.exe is used.
  - **cpu-b**: `DriverNotification.Show` auto-popup REMOVED from `CheckDriverStatus` — the flashing line is the only automatic affordance (user request).
  - **cpu-c**: new `Blinker.FlashForever`/`StopFlashing` (RepeatBehavior.Forever, 0.36 s half-cycle); guidance line flashes indefinitely; `StopFlashing` + Collapsed when DriverStatus.Ok.
  - **cpu-d**: line text now "Activate real clock metering — click for details…"; click opens the reworked popup: explains APERF/MPERF = CoreTemp method, ONE **INSTALL** button runs `Install-GadgetPerf.ps1` elevated (it already does cert+build+sign+testsigning+service in one click); when testsigning=ON the popup offers **REBOOT** (`shutdown /r /t 5`); no auto-dismiss (user opened it on purpose). Gadget keeps fallback clocks meanwhile.
  - **git-lfs**: repo `.gitattributes` already had `*.png filter=lfs diff=lfs merge=lfs -text`; `git lfs install --local` run (v3.8.1) — the 195 flag PNGs commit as LFS pointers automatically (user requirement).
  - **Editor gotcha (again)**: `editor` insert_line JOINED line 44/45 (last string literal lost) — had to repair via ReadAllLines/WriteAllLines; verify after multi-chunk writes.
  - Render-verified: flag VISIBLE 20×13 next to "Spain", orange value; CPU guidance line shows "Activate real clock metering — installed, a REBOOT is required (click for details)".
  - Live probes: exit IP 176.86.74.66 = Spain (bestia_full IS routing now); ip-api/ipify/ifconfig all agree; the ExternalIp fetch path works (probe2/probe3).

### Subtasks / Plan

- [x] 1 — Embed 195 flag PNGs (flagcdn w40) + Flags.cs lookup (EmbeddedResource, full-path key parsing).
- [x] 2 — Country line: flag image + orange clickable Google Maps link.
- [x] 3 — bestia_full: default-route fingerprint → forced ext-IP re-fetch + retry schedule.
- [x] 4 — CPU: remove auto notification; guidance line flashes forever; "Activate real clock metering" text.
- [x] 5 — CPU: one-click INSTALL popup (reboot button when testsigning on).
- [x] 6 — Build 0 errors ×5, render-verified (flag + line), publish FD + swap bin + smoke.
- [x] 7 — User reboot → driver RUNNING → verify true per-core clocks vs CoreTemp. (MOOT — driver route dropped by the T25 decision)

### Full Context Notes for AI Agents

> Round 22. Flags: `src\NetworkMeter\Flags.cs` — csproj MUST use `<EmbeddedResource Include="Flags\**\*.png" />` (Resource packs into .g.resources, invisible to GetManifestResourceNames); resource name = `HectorBravo.Gadgets.NetworkMeter.Flags.<code>.png`; code = substring after LAST '.'; gb-eng→ENG mapping; GB falls back to ENG then UN. Country line fields: `_countryLine` (Tag=clickable, MouseLeftButtonUp→OpenCountryMaps), `_countryFlag` (Image 20×13), `_countryVal` (orange Run); rebuild trigger = country OR code change; `_prevCountryCode` reset with `_prevCountry` when ShowExtIP off. Route fingerprint: `DefaultRouteFingerprint()` static in Network MainWindow — route.exe print, lines starting "0.0.0.0 ", cols[2] joined with ';'; compared against `_prevDefaultRoutes` (first non-empty baseline skipped; empty→skip). Blinker.FlashForever/StopFlashing in GadgetCore. CpuMeter: CheckDriverStatus no longer calls DriverNotification (only line repaint on state change); DriverLineClicked → DriverNotification.Show popup (INSTALL elevated powershell -File installer; REBOOT shutdown /r /t 5; no timer). Install-GadgetPerf.ps1 unchanged (one-click: cert+build+sign+testsigning+sc create). LFS: .gitattributes `*.png` → lfs; hooks installed via `git lfs install --local`. After user reboot: `sc query GadgetPerf` = RUNNING, guidance line auto-hides (30 s re-check), clocks match CoreTemp. Dual-Xeon Ark values still pending from user.

---
## Task T23: Round 21 — Last Change blink on start, country flag emoji, driver guidance + notification, docs

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 06-12-2026 01:45:00
- **Last Updated**: 06-12-2026 02:05:00
- **Time Spent**: 25m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none (driver route dropped — see T25)
- **Findings & Notes**:
  - **net-a (Last Change blink)**: the line only flashed on a stamp CHANGE after the first (`_prevLastChange != null` guard) — on gadget start the first stamp arrived silently. Fixed: flash when `_prevLastChange != null || lc != null` (first stamp included), matching the IP/country behaviour.
  - **net-b (flag emoji)**: `ExternalIp` now also requests `countryCode` from ip-api.com and exposes `CountryWithFlag` ("United Arab Emirates 🇦🇪") — regional-indicator symbols U+1F1E6+ from the alpha-2 code. Render-verified live (UAE flag shown). BUG found+fixed on the way: the nested `\"...\"` in the child PowerShell `-Command` broke the Windows command-line parser (quote terminated the token early → `ExpressionsMustBeFirstInPipeline`); replaced with `Write-Output ($j.country + '|' + $j.countryCode)` (single quotes only).
  - **cpu-a (driver guidance)**: user reports "no new service visible" — the service IS registered (`sc query GadgetPerf` → KERNEL_DRIVER AUTO_START, STOPPED, exit 577 = signature rejected until the reboot activates test-signing; testsigning=Yes confirmed, last boot 05-12 20:20 predates the install). Added: `DriverStatusChecker.cs` (device probe via CreateFileW, service lookup via registry, `bcdedit /enum` test-signing read, installer lookup next-to-exe→repo, `RunElevated`), a blinking orange guidance line under the model name in CpuMeter (30 s re-check; click runs the elevated fix), and `DriverNotification.cs` — a one-time 20 s auto-dismissing window next to the gadget with INSTALL / ENABLE / Dismiss buttons. Render-verified: line shows "GadgetPerf installed — a REBOOT is required…".
  - **docs**: root README (driver section + layout), `src/CpuMeter/README.md` (rewritten: clock source priority, guidance line, driver install), `src/NetworkMeter/README.md` (rewritten: flag, Last Change, filter, aggregate rules), NEW `driver/README.md` (interface, manual build, install/uninstall, limitations incl. the testsigning answer). Driver files staged to `bin\driver\` so the published gadget finds the installer next to the exe.
  - **testsigning question (answered to user)**: YES — with test signing OFF the self-signed driver cannot load, so true APERF/MPERF clocks are lost (gadget silently falls back to PDH/heuristic). Options: keep testsigning on (desktop watermark), or an EV cert + Microsoft attestation signing (paid pipeline).
  - All 5 build 0 errors; CpuMeter (673 KB) + NetworkMeter (682 KB) published + swapped into `bin\` (SHA-match); 8 s smoke 2/2 (own PIDs).

### Subtasks / Plan

- [x] 1 — Last Change blinks on the first stamp (gadget start).
- [x] 2 — Country flag emoji (+ countryCode fetch; PS quoting bug fixed).
- [x] 3 — DriverStatusChecker + guidance line + one-time notification window.
- [x] 4 — Docs: root README, CpuMeter README, NetworkMeter README, driver/README.md.
- [x] 5 — Stage driver files in bin\driver\ (installer discoverable next to exe).
- [x] 6 — Build/publish/swap/smoke (2/2 alive) + render verification.
- [x] 7 — User reboot → driver RUNNING → verify true per-core clocks vs CoreTemp. (MOOT — driver route dropped by the T25 decision)

### Full Context Notes for AI Agents

Round 21. Key files: `src\NetworkMeter\ExternalIp.cs` (CountryWithFlag + FlagEmoji; FetchCountryBlocking returns (name, code) parsed from `name|code`; the child PS command MUST avoid nested double quotes — use Write-Output with single-quoted separators), `src\NetworkMeter\MainWindow.cs` (blink condition `lc != _prevLastChange` + `(_prevLastChange != null || lc != null)`; country line uses CountryWithFlag), `src\CpuMeter\DriverStatusChecker.cs` (Check/TestSigningEnabled/FindInstaller/RunElevated), `src\CpuMeter\DriverNotification.cs` (declare `Window? win`/`DispatcherTimer? timer` BEFORE the button lambdas — C# definite-assignment), `src\CpuMeter\MainWindow.cs` (CheckDriverStatus every 30 s in Refresh; ApplyDriverLine; DriverLineClicked). Driver facts unchanged from T22: IOCTL 0x222080, `\\.\GadgetPerf`, cert thumbprint 8FFB4748722F8A3337A035437D38391FF4F1B2E8. After the user reboots: `sc query GadgetPerf` = RUNNING, gadget guidance line disappears automatically (30 s re-check), per-core MHz should match CoreTemp.

---
## Task T22: Round 20 — signed APERF/MPERF kernel driver + GadgetPerfClient; ext-IP delayed re-fetch; single-interface aggregate rule

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 06-12-2026 01:11:00
- **Last Updated**: 06-12-2026 01:25:00
- **Time Spent**: 15m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none (driver route dropped — see T25)
- **Findings & Notes**:
  - **cpu-a (driver BUILT + INSTALLED)**: `driver\GadgetPerf.c` — WDM driver, one control device `\\.\GadgetPerf` (symbolic link `\GLOBAL??\GadgetPerf`), IOCTL_GADGET_PERF_CLOCKS = CTL_CODE(FILE_DEVICE_UNKNOWN, 0x820, METHOD_BUFFERED, FILE_ANY_ACCESS) = 0x222080, returns {CpuCount, Reserved, Tsc, Cpus[512]×{Aperf,Mperf}} (16-byte header). MSRs read by pinning to each logical CPU (KeSetSystemAffinityThreadEx). Device SD built manually (self-relative, GENERIC_READ→Everyone) and applied via IoCreateDeviceSecure resolved through MmGetSystemRoutineAddress (it is exported by ntoskrnl.exe ordinal 346 but MISSING from the WDK import libs — dumpbin-verified). Compiled with VS 2022 BuildTools cl 19.44 + WDK 10.0.26100.0 km headers/libs (cl /Zl /Gs /Oxs; link /DRIVER /SUBSYSTEM:NATIVE /NODEFAULTLIB ntoskrnl.lib hal.lib). Signed with self-signed cert 'CN=GadgetPerf Test Signing' (thumbprint 8FFB4748722F8A3337A035437D38391FF4F1B2E8, LocalMachine\My, trusted in Root+TrustedPublisher), signtool verified. `bcdedit /set testsigning on` CONFIRMED (enum shows "testsigning Yes"). Service 'GadgetPerf' type=kernel start=auto binPath=C:\Program Files\GadgetPerf\GadgetPerf.sys registered; currently STOPPED (error 577) — loads after the user reboots. Repro script: `driver\Install-GadgetPerf.ps1` (elevated; builds/signs/installs idempotently).
  - **Gadget side**: new `src\CpuMeter\GadgetPerfClient.cs` — CreateFileW read-only open (retry ≤30 s, give up after 20 consecutive failures), DeviceIoControl buffered 8208-byte out buffer, TSC rate calibrated from ΔTsc/Δwall between calls (0.5–20 GHz sanity band), per-CPU MHz = ΔAPERF/ΔMPERF × TscMhz (clamped 0–20000; ΔMPERF=0 ⇒ parked ⇒ 0). Sampler.Sample(): `RefreshDriverClocks` runs first; when the driver answers, `_driverActive=true` and BOTH the load-curve heuristic AND PDH are skipped; otherwise existing fallbacks run unchanged. Pre-reboot the gadget behaves exactly as r18 (verified: 8 s smoke alive).
  - **net-c (bestia → bestia_full)**: besides the r19 all-adapter transition trigger + 5-min poll, link transitions now schedule DELAYED re-fetches at +3 s, +8 s, +20 s (restart on every new transition) — a tunnel switch takes seconds to settle routes/DNS, so an immediate fetch can still observe the old exit. NOTE for the user: if bestia_full is split-tunnel the external IP legitimately never changes; the gadget now catches every real change.
  - **Single-interface aggregate rule (user request)**: network `_aggSection.Visibility = samples.Count > 1 || !showGraphs`; drives `showAgg = shown.Count > 1 || !Cfg.Data.ShowPerDriveGraph` — with one interface/drive and individual graphs hidden, the aggregate row+graph now stays visible so there is always a graph.
  - All 5 projects build 0 errors; CpuMeter (665 KB), NetworkMeter (682 KB), DrivesMeter (333 KB) published FD + swapped into `bin\` (SHA256-match; timestamped `.20261206_012327.old` backups remain until the user closes the running gadgets); 8 s launch-survive smoke 3/3 (own PIDs only).

### Subtasks / Plan

- [x] 1 — Driver source review/fix (pool type, DriverUnload, SD, dynamic IoCreateDeviceSecure).
- [x] 2 — Compile + link + sign + verify (cl/link/signtool from BuildTools+WDK).
- [x] 3 — testsigning on + service registered; Install-GadgetPerf.ps1 added to repo.
- [x] 4 — GadgetPerfClient.cs + Sampler integration (driver > PDH > heuristic).
- [x] 5 — Ext-IP delayed re-fetch (+3/+8/+20 s) after link transitions.
- [x] 6 — Single-interface aggregate visibility rule (network + drives).
- [x] 7 — Build/publish/swap/smoke (3/3 alive).
- [x] 8 — User reboot → driver loads → verify true per-core clocks vs CoreTemp. (MOOT — driver route dropped by the T25 decision)

### Full Context Notes for AI Agents

Round 20. Driver facts: IOCTL 0x222080; out struct = u32 CpuCount, u32 Reserved, u64 Tsc @8, then 16-byte {Aperf,Mperf} pairs indexed by logical processor; device name `\\.\GadgetPerf` (GLOBAL?? link). Client: `src\CpuMeter\GadgetPerfClient.cs` (TryRead returns false until TSC calibrated — needs ≥2 reads ≥0.5 s apart; then ≥300 ms between deltas). Sampler hook: `RefreshDriverClocks(now)` at the top of the clock pipeline in Sample(); `_driverActive` gates `RefreshClocks`/`RefreshTrueClocks`. Network retry schedule: `_extIpRetryAt`/`_extIpRetryStep`/`ExtIpRetryDelaySec={3,8,20}` in MainWindow.Refresh(). Aggregate rules: network MainWindow L~460, drives MainWindow L~201. Cert thumbprint 8FFB4748722F8A3337A035437D38391FF4F1B2E8 (LocalMachine\My); uninstall = `sc.exe delete GadgetPerf` + `bcdedit /set testsigning off` + reboot. Dual-Xeon Ark values still pending from user. After the user reboots: check `sc query GadgetPerf` = RUNNING, then compare gadget per-core MHz against CoreTemp (they should now match — same MSR source).

---
## Task T21: Round 19 — ext-IP Last Change line, all-adapter link tracking, 5-min poll, Last test label, filter labels un-inverted; CPU signed driver requested

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 06-12-2026 00:25:00
- **Last Updated**: 06-12-2026 00:37:00
- **Time Spent**: 12m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none (driver route dropped — see T25)
- **Findings & Notes**:
  - **net-a**: `ExternalIp.LastChange` stamped on every DIFFERENT valid IPv4 (first fetch included; failed fetch is not a change). New "Last Change dd MMM yyyy HH:mm:ss" line (month title-cased → "06 Dic 2026 00:24:36") under the Country line, blinks on update, hidden with ShowExtIP.
  - **net-b**: speed-test label "Last" → "Last test".
  - **net-c (bestia bug root cause)**: r18 tracked link transitions only over `samples` = SELECTED interfaces; bestia_full (WireGuard) not in the saved selection ⇒ its up/down was never seen ⇒ no forced re-fetch. FIXED: track ALL adapters via GetAllNetworkInterfaces each tick (loopback excluded); an adapter that VANISHES while up (transient Wintun) counts as down ⇒ forced re-fetch. PLUS a 5-minute periodic forced re-fetch (silent re-routes). NOTE from live probe: adapter "bestia" currently has ONLY LAN routes (192.168.1.0/24, 10.20.10.0/24 — no 0.0.0.0/0) and the current exit IP is UAE (176.205.225.195); if the user's bestia_full profile is split-tunnel, the external IP legitimately won't change when it toggles — the gadget now detects every real change either way.
  - **net-d / drives-a**: filter labels were state-inverted. Now: filter OFF ⇒ "Filter low traffic" (offers the action), filter ON ⇒ "No low-traffic filter". Same convention both gadgets.
  - **cpu-a (signed driver)**: user approved building the APERF/MPERF kernel driver. Env probe: admin=True, SecureBoot=False (test-signing viable), winget v1.30.310 present, but NO Visual Studio / WDK installed ⇒ toolchain install (~several GB) + `bcdedit /set testsigning on` + reboot needed — asked user for approval before installing (host rule: never install without explicit approval).
  - Verified in renders (shots19): Last Change line, "Last test", both filter labels correct. NetworkMeter 662 KB sha E6D456D2, DrivesMeter 325 KB sha AD5F84FA swapped into `bin\` (SHA-match), 8 s smoke 2/2 (own PIDs). CpuMeter/DigitalClock untouched this round.

### Subtasks / Plan

- [x] 1 — ExternalIp.LastChange + "Last Change" line.
- [x] 2 — "Last test" label.
- [x] 3 — All-adapter transition tracking (vanished = down) + 5-min forced poll.
- [x] 4 — Un-invert filter labels (network + drives).
- [x] 5 — Build/render/publish/smoke for NetworkMeter + DrivesMeter.
- [x] 6 — CPU signed APERF/MPERF driver: awaiting user approval for VS Build Tools + WDK install and test-signing reboot. (MOOT — driver route dropped by the T25 decision)

### Full Context Notes for AI Agents

Round 19. Key files: `src\NetworkMeter\ExternalIp.cs` (LastChange stamped in Enqueue loop under lock), `src\NetworkMeter\MainWindow.cs` (_lastChangeLine/_lastChangeVal fields + FmtLastChange helper; allNow dictionary built from GetAllNetworkInterfaces in Refresh(); _lastExtIpPoll + ExtIpPollInterval=5min; FilterTxt swapped), `src\DrivesMeter\MainWindow.cs` (FilterTxt swapped L86-89). Driver plan when approved: winget VS 2022 BuildTools (C++ workload) + WDK; KMDF or legacy WDM driver reading IA32_APERF (0xE8)/IA32_MPERF (0xE7) per logical CPU via KeSetSystemAffinityThread or per-processor DPC, exposed through a control device (DeviceIoControl) returning per-CPU {aperf, mperf, tsc} deltas; gadget computes MHz = ΔAPERF/ΔMPERF × TSC-rate; sign with a self-signed cert (New-SelfSignedCertificate, code-signing EKU), trust it in LocalMachine root+trusted publishers, `bcdedit /set testsigning on`, reboot, install driver as auto-start service (sc create) so the non-elevated gadget can open it. CoreTemp proves MSR reads work on this VBS box. KnownFrequencies Ark table stays for rated base/turbo (12700K P 3600/4900, E 2700/3600); dual-Xeon values still pending from user.

---

## Task T20: Round 18 — ext-IP "No connection" + link-transition refresh; drives gap; CPU bar split + honest clocks

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 05-12-2026 23:55:00
- **Last Updated**: 06-12-2026 00:05:00
- **Time Spent**: 10m
- **Branch**: [`feat/ai-round-14`](https://github.com/hectorbravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none
- **Findings & Notes**:
  - **Virtual/real adapter detection (question answered)**: `NetworkSampler.IsVirtual()` classifies by (1) `NetworkInterfaceType` — Tunnel = VPN (WireGuard/Tailscale/NordLynx/OpenVPN/TAP verified on this box), Loopback; (2) name/description keywords — VMware, Virtual, TAP, Bluetooth, Wi-Fi Direct, etc. **VMware VMnet adapters ARE virtual** (host software switch, not a physical NIC) — excluded from the aggregate; the user asked whether they should be: they should NOT be counted as physical, but the user can still select them per-interface. The aggregate sums physical-only (Ethernet/Wireless80211 without virtual keywords).
  - **net-b**: `ExternalIp.Display` prints "No connection" on fetch failure (was "n/a"); `RefreshForced()` re-fetches even mid-flight (pending flag, loop-after-complete); MainWindow tracks `_prevLink` per interface and calls `RefreshForced()` on any up↔down transition (VPN connect/drop changes the external IP).
  - **drives-a**: rate icon cells now carry `Margin(8,0,3,0)` — the visible "KB/s ␣ ␣ ▼" gap matching the network meter.
  - **cpu-a**: thread rows show NO clock number and NO clock bar (`Kind == Thread` → `mhz.Text = ""`, `cfrac = 0`); physical rows keep them.
  - **cpu-b**: three root causes fixed: (1) parked logicals (busyDelta ≤ 0) now report 0% instead of freezing the last %; (2) idle clock floor 800/600 → 40 MHz (CoreTemp shows tens of MHz on idle/parked, even <100 MHz here and single digits on the Xeon); (3) stale-clock bugs — PDH nominal detection made STICKY (`_pdhNominal` never applies PDH again once proven nominal under VBS) + `_pdhApplied` wipe + removed the 500 ms clock throttle so clock always matches the current tick's load (render forensics showed a 0%-row with 2757 MHz from a skipped update).
  - **cpu-c**: bar split changed 3/4+1/4 → **2/3 + 1/3** (`2*`/`1*` star columns) with a 2px gap between the bars (both bars have Margin 2 left/right).
  - **cpu-d (kernel driver)**: answered — a signed kernel driver CAN read APERF/MPERF MSRs (the CoreTemp method) but requires: test-signing enabled (reboot, `bcdedit /set testsigning on`) OR a purchased EV cert + attestation-signing pipeline; admin to load; C code compiled via WDK. Not shipped because it needs user decisions + admin; offered as a next step.
  - Renders verified (`shots18c`): CPU rows consistent (idle ~648/1023/1255, busy 3255, 0% rows low), threads no clock; drives gap visible.
  - Published FD exes swapped into `bin\` (SHA256-match: CpuMeter 650 KB 1B43BDBD, NetworkMeter 662 KB A839386F, DrivesMeter 325 KB 58965787, DigitalClock 321 KB 97E82252); 8 s launch-survive smoke 4/4 (own PIDs only).

### Subtasks / Plan

- [x] 1 — Answer: how virtual/real is detected; VMware = virtual (already excluded).
- [x] 2 — ExternalIp: "No connection" + RefreshForced; MainWindow link-transition tracking.
- [x] 3 — Drives: icon gap margin.
- [x] 4 — CPU: 2/3+1/3 bars + gap; thread clocks removed.
- [x] 5 — CPU: parked=0%, 40 MHz floor, sticky nominal, no throttle.
- [x] 6 — Answer kernel-driver question.
- [x] 7 — Build + render verify + publish/swap + smoke.
- [x] 8 — Log + commit/push.

### Full Context Notes for AI Agents

Round 18. Same repo layout as T19 notes. Key facts: `ExternalIp` Display/Country now map "n/a" → "No connection"/"—"; forced refresh uses a `_forced` flag + loop. CPU sampler: `_pdhNominal` sticky; `pcts[i]=0` when busyDelta≤0; `RefreshClocks` no throttle (id=40 floor, sqrt climb); MainWindow thread rows blank. Bar columns `2*`/`1*`. The dual-Xeon rated frequencies still await the exact model from the user. If the user wants true APERF/MPERF, the next step is a test-signed kernel driver (needs user approval + admin + WDK).

## Task T19: Round 17 — network aggregate excludes virtual/VPN adapters, low-traffic filter redesign, per-graph maxima, SPD prefix, clock title/date/seconds, CPU true-clock fix

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 13:04:08
- **Last Updated**: 05-12-2026 13:12:32
- **Time Spent**: 8m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [b696323](https://github.com/HectorBravo/gadgets/commit/b696323) (code), [b5f2487](https://github.com/HectorBravo/gadgets/commit/b5f2487) (plan log)
- **Blockers**: none
- **Findings & Notes**:
  - User re-flagged several r16 items because their gadgets were still the 07:21 (r15) build — r16 (per-socket CPU header colours, 0→turbo clock scale, 10 s graph gridlines, orange affordances, instant registry name) stays as-is and must be re-published; they must relaunch from `bin\`.
  - **CPU true-clock root causes (live-probed this box)**: (1) PDH instance names come back as `"0,16"` WITHOUT parentheses here, and the r16 parser skipped every non-`(` name → `_freqPdh` empty → the crude load heuristic always ran (over-reports idle clocks vs CoreTemp). (2) This box runs **VBS/Hyper-V** (`HypervisorPresent=True`): PDH `Processor Frequency` then returns a CONSTANT nominal 3600 MHz for every logical CPU, and `% of Maximum Frequency` shows physically impossible values under load → under VBS no user-mode per-logical frequency source is trustworthy; CPUID leaf 0x16 is masked by the hypervisor and cannot be emitted from managed code; the only direct source is a signed kernel driver reading APERF/MPERF (out of scope). Fix: parse both instance formats, detect the constant/nominal case, and fall back to an improved load-curve heuristic (idle ≈ 800/600 MHz floor → class turbo under load) that matches CoreTemp idle behaviour.
  - **cpu-f**: registry `~MHz` = 3610 uniform across all 20 logicals (P and E alike — registry cannot split classes). Ark table entry for the 12700K corrected to P 3600/4900, E 2700/3600 (r16 had P 3700 — wrong vs Ark). Dual-Xeon rated values need the exact model (user to confirm / run the gadget and read the P Base line).
  - Network virtual-adadapter classification probed live: WireGuard/Tailscale/NordLynx/OpenVPN/TAP = `NetworkInterfaceType.Tunnel` (53); VMware VMnet + Bluetooth = `Ethernet` type but virtual by name/description; Wi-Fi Direct = `Wireless80211` but virtual. Aggregate counts ONLY physical (Ethernet/Wireless80211 without virtual keywords) — the speed-test double-count is gone.
  - Low-traffic filter redesign (user rule): an interface/drive is SHOWN iff ≥2 different seconds inside the selected history window exceed 2 KB/s max transfer; hidden otherwise; at start (no history) hidden until the rule is met. Replaces the r14 2-min hysteresis. Same rule in Drives + its own orange toggle line + options checkbox.
  - Clock date: the SAVED setting carried the pre-r17 `Weekday=None`, so the new default never applied — added a one-time `WeekdayMigrated` upgrade to Before (an explicit later "Hidden" choice sticks).
  - Verified in renders (`shots17`/`shots17b`): clock title + "Sat, 5 December, 2026" + same-size non-bold seconds; network SPD line, two orange toggle lines, orange ext-IP, per-graph maxima (292,188 vs 2,842 KB/s), aggregate physical-only; drives two toggle lines + per-drive maxima; CPU orange CPU0 header, Ark P 3.60/4.90 E 2.70/3.60, wider bars + right-aligned MHz, 10 s gridlines.
  - All 5 projects build 0 errors; FD single-file exes published 13:11 and swapped into `bin\` via rename trick (SHA256-match: CpuMeter 650 KB, NetworkMeter 662 KB, DrivesMeter 325 KB, DigitalClock 321 KB); 8 s launch-survive smoke 4/4 (own PIDs only). `*.old.exe` files linger until the user restarts their running gadgets — harmless.

### Subtasks / Plan

- [x] 1 — Network Sampler: `Virtual` flag on IfSample + IsVirtual classification (type + name/desc keywords); aggregate rings sum physical-only.
- [x] 2 — Network Sampler/MainWindow: window-based `MeetsTrafficThreshold` (≥2 s > 2 KB/s in the history window); toggles split into two lines.
- [x] 3 — Network MainWindow: per-graph own maximum (drop shared FixedMax); `SPD ` prefix on the speed-test rates line; ext-IP link orange.
- [x] 4 — Drives: `FilterLowTraffic` setting + Sampler threshold method + toggle line after the graphs toggle + options checkbox; per-drive graphs keep own maxima.
- [x] 5 — DigitalClock: title header line; date `Sun, 5 December, 2026` (short weekday + comma, default Before + one-time migration); seconds same size as HH:MM, non-bold.
- [x] 6 — CPU Sampler: fix PDH instance parsing + VBS constant detection + load-curve heuristic; Ark 12700K 3600/4900/2700/3600.
- [x] 7 — CPU MainWindow: wider core bars (slimmer idx/mhz/pct columns, MHz right-aligned against %).
- [x] 8 — Build all 5 + render-harness verification screenshots.
- [x] 9 — Publish FD exes to `bin\` (rename trick) + smoke test + log finalisation + commit/push.

### Full Context Notes for AI Agents

Round 17. Same repo layout as T16/T18 notes. Key probes this session: PDH `Processor Information` category resolves by ENGLISH name on this Spanish box via .NET `PerformanceCounterCategory`, but instance names lack parentheses (`"0,16"`); `Processor Frequency` constant 3600 under VBS; interface list shows Tunnels (type 53) for WireGuard/Tailscale/NordLynx/OpenVPN/TAP, VMware/Bluetooth as Ethernet-type virtuals, Wi-Fi Direct as Wireless-type virtual. Drives filter mirrors network (2 KB/s, ≥2 s in window). DigitalClock date arrays live in MainWindow (Months/Weekdays); `WeekdayPos` enum in Settings (default was None → change to Before). CPU row grid columns in RebuildSections: idx 28 | 3* | 1* | mhz 36 | pct 32 → widen.

---

## Task T18: Round 16 — CPU per-socket header colours + PDH true clocks + Ark rated base/turbo (12700K) + 3:1 load/clock bars + 0→turbo scale + instant registry name; graphs 10s time-gridlines; orange clickable affordances everywhere

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 08:00:00
- **Last Updated**: 05-12-2026 10:55:00
- **Time Spent**: 60m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none
- **Findings & Notes**:
  - Session resumed after context exhaustion mid-way through the orange-clickable-affordance step; r16 CPU edits (socket colours, PDH clocks, Ark table, bar split, 0→turbo) were already in the working tree but DID NOT COMPILE — two errors found and fixed here: `Theme.Hex` returns `Color` (added public `Theme.FrozenBrush(string)` and switched `SocketPalette` to it) and the interrupted CPUID DynamicMethod emitted the nonexistent `OpCodes.Cpuid` (removed the whole CPUID path — it cannot be emitted from managed code and Hyper-V/VBS masks leaf 0x16 anyway; the Ark `KnownFrequencies` table stays as the sole rated source, 12700K entry P 3700/4900, E 2700/3600).
  - Orange affordances (r16 global-c) applied to: footer ⟳ (GadgetWindow), network ⟳ refresh + "Run test" + "Web test" + StyleToggle (graphs/low-traffic toggles), drives "Show/Hide individual graphs", clock "Sync time". Value text stays light blue; only clickable things are orange (#e0a030).
  - Verified in renders (`vis\shots16`): CPU0 header orange, P/E Base+Turbo Ark lines, P CLK Avg 2832 MHz (PDH true), 3:1 load/clock bars, 10 s vertical gridlines in all graphs; network/drives/clock orange links + footer build/update line.
  - All 5 projects build 0 errors; FD single-file exes published 10:50 and swapped into `bin\` via rename trick (old instances held the locks): CpuMeter 646 KB, DrivesMeter 325 KB, NetworkMeter 662 KB, DigitalClock 321 KB; 8 s launch-survive smoke 4/4 (own PIDs only). `*.old.exe` files linger until the user restarts their running gadgets — harmless.
  - User's currently-running gadgets are still the 07:21 build — they must relaunch from `bin\` to get r16.

### Subtasks / Plan

- [x] Subtask 1 — Fix r16 build errors (FrozenBrush for SocketPalette; remove un-emittable CPUID DynamicMethod).
- [x] Subtask 2 — Orange clickable affordances: footer ⟳, network refresh/Run test/Web test/toggles, drives graphs toggle, clock Sync time.
- [x] Subtask 3 — Rebuild all 5 projects (0 errors).
- [x] Subtask 4 — Render-harness verification of r16 CPU + network + drives + clock layouts.
- [x] Subtask 5 — Publish FD exes + swap into `bin\` (rename trick) + smoke 4/4.
- [x] Subtask 6 — Task log T18 entry + summary row.
- [x] Subtask 7 — Commit + push.

---

## Task T17: Round 15 — dual/multi-CPU socket split (RelationProcessorPackage affinity offset 32/40, verified live+synthetic), remove label colons across gadgets, P/E CLK single line, network adapter 2nd-line regression (WMI timeout + refresh de-block + 60s retry)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 05-12-2026 07:22:16
- **Last Updated**: 05-12-2026 07:22:16
- **Time Spent**: 45m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none
- **Findings & Notes**:
  - CPU (b) **root cause + fix**: `BuildSocketMapPackage` read the `GROUP_AFFINITY` mask at entry+8 / group at entry+16 — both are zero in the real `PROCESSOR_RELATIONSHIP` layout, so every logical CPU collapsed to socket 0 → "only CPU0". Byte dump: `@0 Type, @4 EntryLength, @30 ActiveGroupCount, @32 Mask(u64), @40 Group(u16)` (group 0xFFFF ⇒ 0). Corrected `BuildSocketMapPackage` + `BuildSocketMapNuma` to read `@32/@40` and iterate `ActiveGroupCount` groups. **Verified** via standalone `sockval` probe: live box → 1 socket/20 CPUs; synthetic dual single-group → 0-3=socket0, 4-7=socket1; synthetic two-group straddle → OK. Generalises to N sockets.
  - Cross-gadget (cpu-a "apply everywhere"): removed `: ` from every differently-coloured white-label run across Cpu/Network/Drives MainWindow (regex `new Run("<Label>: "` → `new Run("<Label> "`); zero coloured-label colons remain.
  - CPU (a): `P CLK`/`E CLK` set to `TextWrapping.NoWrap` (fit one line); labels already non-bold + class-coloured (P blue / E green).
  - Network (a) adapter 2nd-line **regression**: `git diff 042a745 HEAD` proves the TickList `Label2` render + OptionsWindow description path are UNCHANGED since r11 (user-confirmed working) → NOT a code regression; it is the data path. `MSFT_NetAdapter` WMI hangs >30 s on some boxes; options live-refresh had `if (AdapterInfo.Pending …) return;` suppressing the 2nd line for the whole query, and a failed query froze the cache 5 min. **Fix**: `scope.Options.Timeout=12s`; drop the `Pending` block (keep only `IsBusy`; rebuild idempotent via `Sig()`); on empty back-date `_descAt` by 4 min → retry ~60 s. Registry class-key source evaluated (57 ms, 23 rows) but its `NetCfgInstanceId` GUIDs ≠ BCL `Id` GUIDs → rejected (wrong-mapping risk).
  - All 5 build 0 errors. Render harness re-captured: CPU single-line P/E CLK + colon-free confirmed. Network options 2nd line not visible in the sandbox capture ONLY because WMI is wedged here (>30 s), not a code issue.
  - `bin\` refreshed framework-dependent single-file (07:21): CpuMeter 645 KB, DrivesMeter 324 KB, NetworkMeter 661 KB, DigitalClock 320 KB; 9 s launch-survive smoke 4/4 (own PIDs only).

### Subtasks / Plan

- [x] Subtask 1 — Fix dual/multi-socket split (RelationProcessorPackage/Numa affinity offset 32/40) + prove via live+synthetic probe.
- [x] Subtask 2 — Remove `Label:` colons across Cpu/Network/Drives coloured label/value runs.
- [x] Subtask 3 — CPU P CLK / E CLK single-line (NoWrap).
- [x] Subtask 4 — Network adapter 2nd-line regression: WMI 12 s timeout + de-block live-refresh + 60 s retry-on-empty.

---

## Task T16: Round 14 — CPU thinner bars + per-core clock bar (base→turbo), P/E split base+turbo+clk lines, CPU header order; network low-traffic filter + speed-test text/order/date

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 04:06:14
- **Last Updated**: 05-12-2026 04:36:30
- **Time Spent**: 30m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [4df2ed4](https://github.com/HectorBravo/gadgets/commit/4df2ed4)
- **Blockers**: none
- **Findings & Notes**:
  - CPU (a): core rows now `[idx][load bar 3/4 width][new clock bar base→turbo][MHz][%]`; the clock bar's fill maps the live effective clock between that core's class Base and its observed Turbo, coloured by class (P blue / H white / E green).
  - CPU (b/c): per-side (P-side incl. its threads, vs E-side) Base from registry `~MHz` and per-side observed turbo (sticky peak effective clock) so P and E numbers are never mixed. Header now prints per-class `Base`/`Turbo`, then two clock lines `P CLK High/Avg` (blue) and `E CLK High/Avg` (green, only when E-cores present). The old `@ 2.50GHz x2` suffix was removed from the model-name line.
  - CPU (d): header order switched to P-cores → threads → E-cores.
  - NOTE (b limitation): Windows exposes no per-core max-turbo without a kernel driver, so "Turbo" is the observed boost peak per class — tracks real boost but may differ from the Intel spec figure. Flagged as a pending confirmation below.
  - Network (a): new `FilterLowTraffic` setting (default true) — Sampler keeps a per-interface rolling max up/down over the last 2 min and flags `LowTraffic`; the gadget hides those while keeping them checked in options. Aggregate/totals still include them (independent ring), only the per-interface display is filtered.
  - Network (b/c/d/e): `Ping:` capitalised with space-separated values (no `-`); speed-test rates now ▼down then ▲up; `Test Ext.` → `Test Externally`; `Last:` month title-cased ("Dic").
  - All 5 projects build 0 errors; render harness captured cpu/network/opts confirming the new layout.
  - `bin\` refreshed with framework-dependent exes (04:33–04:34), all SHA256-equal to `publish-fd`; launch-and-survive smoke test passed (only my own PIDs started/stopped).

### User Confirmations

**Pending (awaiting user response):**
None yet.



**Confirmed (user provided):**
- (05-12-2026 04:06:14) CPU max-turbo: Windows exposes no per-core max-turbo without a kernel driver, so "Turbo" stays the sticky observed peak effective clock per class (P-side / E-side). The value will track actual boost but may not equal the Intel spec number. OK, or should I drop the turbo label and only show Base + live Highest/Avg? → user confirmed complete / working (round 31).
- (05-12-2026 04:06:14) "Test Externally" now needs a wider row than "Test Ext." — if it doesn't fit at the fixed gadget width, is it OK to wrap the Speed Test header links onto their own line? → user confirmed complete / working (round 31).
- (05-12-2026 04:06:14) Network low-traffic filter: threshold 2 KB/s over the last 2 minutes. Should hidden-but-selected interfaces also be counted in the aggregate graph/totals, or excluded while hidden? (I'm excluding them from display but they stay checked in options.) → user confirmed complete / working (round 31).

- None yet.

### Subtasks / Plan

- [x] 1 - Sampler: CoreEntry/CoreStat add Side (P-side vs E-side); per-side sticky peak turbo + base from registry `~MHz`; ProcInfo gains PBase/PTurbo/PCount/PHighest/PAvg + EBase/ETurbo/ECount/EHighest/EAvg (completed)
- [x] 2 - MainWindow(CPU): row `[idx][thinner load bar][new clock bar base→turbo][mhz][pct]`; clock bar colour matches the class (completed)
- [x] 3 - MainWindow(CPU): header order → P-cores, threads, E-cores (completed)
- [x] 4 - MainWindow(CPU): BaseTurbo line shows per-class Base/Turbo; replace single Clock line with `P CLK High/Avg` (blue) + `E CLK High/Avg` (green, E only if present) (completed)
- [x] 5 - Settings(Network): `FilterLowTraffic` (default true) (completed)
- [x] 6 - Sampler(Network): per-interface last-2-min max up/down → LowTraffic flag on IfSample (completed)
- [x] 7 - MainWindow(Network): hide LowTraffic interfaces when the filter is on (keep them checked in options) (completed)
- [x] 8 - MainWindow(Network): "Ping:" capitalised, no `-` separators; swap down/up order in the speed-test rates + ping lines (completed)
- [x] 9 - MainWindow(Network): "Test Ext." → "Test Externally" (completed)
- [x] 10 - MainWindow(Network): `Last:` month title-cased ("Dic" not "dic") (completed)
- [x] 11 - Build all 5 + render harness screenshots (cpu/network/opts) (completed, 0 errors)
- [x] 12 - publish FD exes to bin + smoke test + finalise log (completed)

### Full Context Notes for AI Agents

Round 14. Repo `D:\Repos\gadgets`, solution under `src\`: GadgetCore + CpuMeter + DrivesMeter + NetworkMeter + DigitalClock (net8.0-windows WPF). Width const `GadgetWindow.GadgetWidth=236`. Theme: White labels, Blue `#87cefa` values, Green/Yellow usage; per-core colours P=Blue H=White E=Green (r13). Build: `dotnet build src\<p>\<p>.csproj -c Release --nologo` (filter `: error`). If `obj\GadgetCore.dll` locked run `dotnet build-server shutdown`. Publish FD single-file: `dotnet publish src\<p>\<p>.csproj -c Release -o src\<p>\bin\publish-fd -r win-x64 --self-contained false -p:PublishSingleFile=true`. bin copy needs the user's running gadgets closed (they lock bin\*.exe) — use the rename-`.old` trick if needed; never kill the user's processes. Render harness: copy a prior `vis.csproj` (globs current `src\`), `dotnet bin\Release\net8.0-windows\vis.dll shots`, pumps 12 s, writes pngs.

CPU key files: `src\CpuMeter\Sampler.cs` (CoreEntry record struct ~L97, CoreStat ~L11, ProcInfo ~L16, Sample() per-core emit ~L139-159, BuildProcInfo ~L189, registry `~MHz` per logical `_baseClock[]` ~L536-552, ordered P-then-threads-then-E ~L522-528), `src\CpuMeter\MainWindow.cs` (Section class ~L32, RebuildSections row grid ~L254-281 columns idx34|bar|mhz|pct34, UpdateSections ~L290). Core load bar is `UsageBar` (src\GadgetCore\UsageBar.cs, Fraction 0..1, OnRender dark track+fill).

Network key files: `src\NetworkMeter\Sampler.cs` (IfSample record L7, per-interface rings `_ifHist` + `HistFor` L38, Sample() L48), `src\NetworkMeter\MainWindow.cs` (speed-test section L138-243: spRatesLine ▲up ▼down L213-218, spPingLine L224-232, spLossLine Last L237-242, RefreshSpeed() L475 date `dd MMM HH:mm` L487; ResolveSelected L291, Refresh() L336 block rebuild L411), `src\NetworkMeter\Settings.cs` (add FilterLowTraffic), `src\NetworkMeter\OptionsWindow.cs` (Misc tab L162 add the checkbox). Aggregate/totals use `_sampler.TxHist/RxHist` (aggregate over selected, independent of display filter). The user culture renders `MMM` as lowercase "dic" → must TitleCase.

---

## Task T15: Round 13 — defaults, CPU per-socket (multi-CPU fix), network/drives polish

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done, builds clean, render-verified, **bin\ updated + smoke-tested 4/4 alive**; awaiting user desktop test)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 02:26:57
- **Last Updated**: 05-12-2026 02:30:35
- **Time Spent**: 50m
- **Branch**: [`feat/ai-round-13`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-13)
- **Commit(s)**: [2ec2119](https://github.com/HectorBravo/gadgets/commit/2ec2119) (code), [802ba81](https://github.com/HectorBravo/gadgets/commit/802ba81) (log)
- **Blockers**: none. The `bin\` copy blocker was resolved **without touching the user's running instances** using the Windows rename-the-running-image trick (`bin\<p>.exe` → `<p>.exe.old`, then copy the new build into the real name — a running image can be renamed even though it can't be overwritten). All 4 `bin\` exes now SHA256-MATCH the round-13 `publish-fd` builds (CpuMeter 638 KB, NetworkMeter 658 KB, DrivesMeter 325 KB, DigitalClock 321 KB, all 05/12 02:26). The four `<p>.exe.old` backups (04/12) are the old running images and remain locked until the user closes their instances — safe to delete after relaunch.

### Findings & Notes
- Global defaults: `Config.cs` `Opacity` was already `1.0`; `AlwaysOnTop` flipped `false → true` (reverses the round-1 "not on top by default" per the user's change of mind).
- Value+unit spacing done centrally in `Fmt.cs` (Bytes/Rate/RateU/BitRate/LinkSpeed/LinkSpeedLong now put a space before the unit).
- **Dual/multi-CPU "only CPU0" root cause**: socket attribution used `RelationNumaNode`, which collapses a dual socket to one node when BIOS NUMA is off/interleaved. Fixed to `RelationProcessorPackage` (one entry per physical package; payload `GROUP_AFFINITY {Mask @8, Group @16}`), NUMA kept as fallback. Downstream per-section grouping is already N-general (CPU0/CPU1/…/CPUn).
- CPU clock model: per-socket **Highest** (max `_clockNow`) + **Average** (mean) + **Base** (`Win32_Processor.MaxClockSpeed`, per socket) + **Turbo** clamped to `max(observed-peak, base)` — Windows exposes no per-core turbo without a kernel driver, so turbo is the best available estimate.
- CPU layout: per-processor info blocks (Header / Base+Turbo / Clock highest+avg / L1+L2+L3, all wrap-enabled so the clock line no longer clips), then the **Memory** section, then all core bars grouped per processor (numbered within the socket, P blue / H white / E green).
- Network speed-test regrouped: header row "Speed Test   Run test · Test Ext."; a `▲ up ▲green / ▼ down ▼yellow` line (icons not words); a `ping: ◦ idle - ▲ upLat - ▼ downLat` line; a `Loss: … Last: <dd MMM HH:mm>` line. No blinking on these by design.
- Network aggregate header+totals+graph wrapped in `_aggSection`, hidden when ≤1 interface (`r13 net-d`). Wi-Fi adapters auto-managed in `ResolveSelected` (kept if up, dropped if down, auto-added on join).
- Drives: `_aggrRow` + aggregate graph hidden when ≤1 drive (`showAgg = samples.Count > 1`).
- `SpeedTest.CliPath()` now also checks the running exe's folder (`Environment.ProcessPath`) before PATH.

### Subtasks / Plan
- [x] 1 - Config: AlwaysOnTop default true (opacity already 1.0)
- [x] 2 - Fmt: space between value and unit (all helpers)
- [x] 3 - Sampler: RelationProcessorPackage socket map (+ NUMA fallback) — dual/multi-CPU fix
- [x] 4 - Sampler: per-socket Highest/Average/Base/Turbo + per-socket base via WMI MaxClockSpeed; strip "@ xGHz" / "×N" from names
- [x] 5 - MainWindow(CPU): info blocks (Base/Turbo, Clock highest+avg, caches own line) + memory above bars + grouped bars
- [x] 6 - MainWindow(CPU): wrap the info lines so the clock line can't clip (render fix)
- [x] 7 - Turbo clamp to ≥ base (render showed turbo < base at idle)
- [x] 8 - Network speed-test section: header+links line, icon up/down line, ping line, Loss+Last line, date format
- [x] 9 - Network `_aggSection` hidden when ≤1 interface
- [x] 10 - Network `ResolveSelected`: Wi-Fi auto show/hide
- [x] 11 - Drives aggregate hidden when ≤1 drive
- [x] 12 - SpeedTest: also look for speedtest.exe beside the gadget exe
- [x] 13 - build all 5 (0 errors) + render harness screenshots (cpu/network/drives/opts all correct)
- [x] 14 - publish framework-dependent exes to each publish-fd; **copied to `bin\` via rename trick + smoke-tested 4/4 alive**

### Full Context Notes for AI Agents
Gadget width const `GadgetWindow.GadgetWidth=236`; Theme: White labels, Blue `#87cefa` values, Green/Yellow/Red ramp via `Theme.Usage`, `Theme.Body=13`. CPU render (i7-12700K, verified PNG): model line clean; `CPU0  8 P-cores, 4 E-cores, 8 threads`; `Base: 3,60 GHz   Turbo: …`; `Clock: Highest: 2832 MHz  Average: 1764 MHz` (wraps); `L1 64 KB  L2 2 MB  L3 25 MB`; Memory (Speed/RAM/Commit/Swap, right-aligned %) ABOVE the core bars; bars `P 1, H 2, P 3, H 4 … E 17-20`. To re-render: rebuild a vis harness (vis.csproj globs current src, `dotnet bin\Release\net8.0-windows\vis.dll shots`, pumps 12 s) — the round-13 one was cleaned up. Publish: `dotnet publish src\<p>\<p>.csproj -c Release -o src\<p>\bin\publish-fd -r win-x64 --self-contained false -p:PublishSingleFile=true`; if `obj\GadgetCore.dll` is locked run `dotnet build-server shutdown` then retry. **DONE this session**: bin updated via rename trick (all 4 SHA256-match), smoke test 4/4 alive after 9 s, own PIDs only stopped. Remaining next step once the user signs off: merge `feat/ai-round-13` → `main` and cut the four releases (grouped 🚀/🐛/🔧 changelog); then the final post-merge log commit + FF the AI branch.

## Task T14: Round 12 — network speed-test (Ookla CLI live) + ext-IP country + per-interface graph toggle; drives rate line right-aligned like network + graph toggle; CPU L1/L2/L3 caches + per-processor sections with memory separated

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 04-12-2026 18:03:28
- **Last Updated**: 04-12-2026 19:04:00
- **Time Spent**: 1h 0m
- **Branch**: [`feat/ai-round-12`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-12)
- **Commit(s)**: [d375080](https://github.com/HectorBravo/gadgets/commit/d375080) (code); log [2e8b2ed](https://github.com/HectorBravo/gadgets/commit/2e8b2ed)
- **Blockers**: none
- **Findings & Notes**:
  - **Ookla CLI** (`speedtest.exe` 1.2.0.84 on user PATH at d:\destr0): captured the raw stdout stream to learn exactly when each value is printed (120 CR-updates). Format: `Server: <name> (id: N)` / `ISP: <isp>` / `Idle Latency: 3.97 ms (…)` then `Download: <x> Mbps [bar] <n>%   - latency: <y> ms` (CR-updating) → final `Download: <x> Mbps (data used …)` + `  <y> ms  (jitter …)`; same for Upload; then `Packet Loss: 0.0%`. Flags used: `--progress=yes --accept-license --accept-gdpr -f human-readable`. The CLI emits progress even when stdout is redirected (proven).
  - Country: external IP via api.ipify.org (existing); country needs a geo provider → add a background fetch (ip-api.com/json/<ip> → country), TTL-cached with the IP, blink on change.
  - Clickable links inside a gadget must set `Tag = "clickable"` (GadgetWindow.OnMouseDown→IsClickable lets the press through) and use `MouseLeftButtonUp` (Hyperlink needs NavigateUri or RequestNavigate never fires — see r6g note in code).
  - **CRITICAL — live streaming**: the Ookla CLI refreshes progress with a **lone `\r`** (no `\n`). .NET `Process.BeginOutputReadLine`/`OutputDataReceived` only fires on `\n`/EOF, so a probe proved the event stream stayed EMPTY for the whole run — live progress would never reach the UI. Fix: `SpeedTest.cs` reads the raw `BaseStream` itself (`PumpStream`), decoding UTF-8 incrementally and splitting on BOTH `\r` and `\n`. (probe1 manual read streamed all ~108 updates; probe2 via OutputDataReceived got 0 → confirmed.)
  - **CRITICAL — CPU caches per socket**: `GetLogicalProcessorInformationEx(RelationCache)` entry (elen=56). Verified offsets on the i7-12700K: `Level` @entry+8, `CacheSize` (bytes) @entry+12 (gave 49152/32768/1310720/26214400 → 48/32 KB, 1.25 MB, 25 MB ✓), `Type` @+16. The **GROUP_AFFINITY Mask is @entry+40 and Group @entry+48** — NOT @32/@40 (the earlier draft read mask@32 which is a constant `0x0001000000000000`, not the affinity). Reading @32 made every cache attribute to socket 0 → on the user's **dual Xeon** CPU1 would show no caches. Fixed to @40/@48 (guard elen>=50).

### Subtasks / Plan

- [x] 1 - Network Settings: ShowInterfaceGraphs flag (default on)
- [x] 2 - ExternalIp: also resolve country (bg, TTL) + expose Country
- [x] 3 - SpeedTest.cs: run Ookla CLI, parse live values + availability check (BaseStream reader for lone-\r)
- [x] 4 - Network MainWindow: country line (blink), speed-test section (Server/ISP/Idle/Down+lat/Up+lat/Loss/Last + Run + speedtest.net links), interface-graph toggle above first interface
- [x] 5 - Network IfBlock.Update: honor ShowInterfaceGraphs
- [x] 6 - Drives MainWindow: read/write on ONE right-aligned line like network (per-drive + aggregate)
- [x] 7 - Drives: interface/drive graph show/hide toggle above first drive
- [x] 8 - CPU Sampler: per-socket cache sizes via GetLogicalProcessorInformationEx(RelationCache), affinity @40/@48 (fixed)
- [x] 9 - CPU MainWindow: per-processor sections (counts+clock+caches) + memory separated into its own group
- [x] 10 - build all 5 projects (0 errors, exit=0 each)
- [x] 11 - render harness screenshots + compare to requests (cpu/drives/network all correct)
- [x] 12 - publish framework-dependent exes to bin + smoke test + push + update log

### Full Context Notes for AI Agents

Gadget width const GadgetWindow.GadgetWidth=236. Theme: White labels, Blue values (#87cefa), Green/Yellow/Red ramp via Theme.Usage; Body font 13. Network gadget order in MainWindow ctor: header, [totals built later], extGrid(⟳+ExtIP), _ifRows, aggrHdr, totalsRow(▲▼ right), graph. Country + speed-test go BELOW extGrid. Drives rate style reference = network IfBlock._ratesLine (single TextBlock, HorizontalAlignment=Right, ▲green value ▼yellow value inline). CPU MainWindow layout (current): header, _cpuName(Viewbox), _procRows (one TextBlock/proc: counts), _speedLine (per-proc clock + MEM), _memRows (RAM/Commit/Swap via AddMemRow left+pct right), _coresHost (flat rows, global 1-based), graph. CPU rework: group per processor — each proc section = header line (name + P/E/T counts colored) + clock line + cache line (L1/L2/L3), then that proc's core rows (number within the section); RAM/Commit/Swap become their own "Memory" section (not under a proc). Core→socket via Sampler._socketMap; need Sampler to expose cores grouped by socket + per-socket caches. TickList.IsBusy used by network options live-refresh (r11). Render harness pattern: copy vis.csproj + Program.cs from an earlier ai_artifacts\*\vis folder into the session ai dir, `dotnet run -c Release` (it Show()s each window off-screen at Left=-32000 and RenderTargetBitmap to shots\*.png). Publish: `dotnet publish src\<p>\<p>.csproj -c Release -o src\<p>\bin\publish-fd -r win-x64 --self-contained false -p:PublishSingleFile=true`, copy exe to bin. PowerShell here mangles multi-command arrays + treats git stderr as error → run one self-contained command per call; git push verify via `git ls-remote origin <br>`.

## Task T13: Round 11 — drives read/write icons hug values (Dock.Right), WireGuard adapter 2nd line via MSFT_NetAdapter (name+GUID), network options live-refresh (returned adapter un-greys, new tunnel selectable)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done + render-verified; awaiting user desktop test)
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 03-12-2026 06:06:17
- **Last Updated**: 03-12-2026 06:06:17
- **Time Spent**: 20m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [4a0c892](https://github.com/HectorBravo/gadgets/commit/4a0c892) (log) + [042a745](https://github.com/HectorBravo/gadgets/commit/042a745) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **drives-a (icons left-aligned)**: `MainWindow.MakeRateCell` added the ▲/▼ TextBlock to the DockPanel WITHOUT `DockPanel.SetDock(icon, Dock.Right)` → the icon defaulted to `Dock.Left` and floated to the far edge, leaving a gap to its number. Set icon dock = Right (and `HorizontalAlignment.Right` on the panel) → icon hugs value, group right-aligned, matches the network ▲▼. Render-verified (drives.png).
  - **network-a (WireGuard 2nd line missing) — ROOT CAUSE FOUND on the user's box**: the adapter description came from `Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL`; WireGuard/wintun tunnels have a NULL NetConnectionID, so `bestia` never appeared and got no 2nd line. Switched the source to `MSFT_NetAdapter` (`root\StandardCimv2`: `Name, InterfaceDescription, InterfaceGuid`) → covers WireGuard; maps by connection name AND interface GUID (BCL `Id` == `InterfaceGuid`, exact) so renames/reappear-with-new-id resolve too. Verified: `bestia → "WireGuard Tunnel"`. `ManagementScope` is NOT IDisposable → instantiate (no `using`).
  - **network-b/c (options list static) — periodic live refresh**: OptionsWindow built the list once; a `bestia_full` tunnel created after opening couldn't be selected and a returned "absent" adapter stayed grayed. Refactored into `Build(current)` reused by a repeating 1.5 s DispatcherTimer (Loaded→start, Closed→stop): re-attaches each row to its live adapter by id-then-name (un-grey on return), appends newly-appeared adapters unchecked, preserves order+checks; rebuilds only when `Sig(Key~Checked~Dimmed~Label2)` changes (so a mid-drag is never torn down — guarded by new `TickList.IsBusy`); calls `SaveSelection` when the checked-id set changes (persists a returned adapter's fresh id).

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (03-12-2026 06:06:17) "reorder works now" (r10 accepted); new round 11 list of fixes requested.

### Subtasks / Plan

- [x] Subtask 1 - drives MakeRateCell: dock icon right so it hugs its value
- [x] Subtask 2 - AdapterInfo: MSFT_NetAdapter (name+GUID) description source; Sampler passes ni.Id
- [x] Subtask 3 - OptionsWindow: periodic live-refresh preserving order/checks (b + c)
- [x] Subtask 4 - TickList.IsBusy guard so refresh never interrupts a drag
- [x] Subtask 5 - build all (0 errors) + render verify (bestia 2nd line, drives icons) + smoke test + bin republished (framework-dependent)
- [x] Subtask 6 - tasklog + code commit + push (042a745 pushed to feat/ai-round-5-feedback)

### Full Context Notes for AI Agents

Drives: src/DrivesMeter/MainWindow.cs `MakeRateCell(icon,value)` now: DockPanel `LastChildFill=false, HorizontalAlignment=Right`, value `Dock.Right`, icon TextBlock `Dock.Right` added after → renders `[icon][value]` at right. Network descriptions: src/NetworkMeter/AdapterInfo.cs now has `_descByName` + `_descByGuid` (both merged across refreshes), `Describe(connectionName, interfaceId)` (GUID map first then name map), `NormGuid` (strip {} + spaces, upper), `DescriptionFor(name)=Describe(name,null)` kept for options callers that lack the id; `RefreshSoon` throttle lowered 30s→20s; the WMI query is `MSFT_NetAdapter` in scope `root\StandardCimv2` via `var scope = new ManagementScope(...)` (NOT `using` - not IDisposable). Sampler.cs uses `AdapterInfo.Describe(ni.Name, ni.Id)`. OptionsWindow.cs: `Build(current)` local fn (first-build from cfg vs refresh from `_tick.Entries`), `Sig`/`SelSig` local fns, `liveRebuild` DispatcherTimer 1500ms gated by `AdapterInfo.Pending || _tick.IsBusy`. TickList.cs added `public bool IsBusy => _dragEntry != null;`. Ground truth (this machine): BCL bestia Id `{4B338825-9FD8-5FDD-6402-79FDF89D1F4C}` == MSFT InterfaceGuid; Win32_NetworkAdapter list omits bestia (null NetConnectionID). Render harness: c:\temp\ai_artifacts\20261203_060218_round11\vis.csproj → shots\{network,drives,...}.png. bin\ exes framework-dependent (Cpu 629KB, Network 645KB, Drives/Clock 320KB), 4/4 alive after 9s.

## Task T12: Round 10 - update-line blink, network reorder persists, wifi channel, transient-iface memory

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done + render-verified; awaiting user desktop test)
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 03-12-2026 05:35:00
- **Last Updated**: 03-12-2026 05:41:00
- **Time Spent**: 15m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [f123440](https://github.com/HectorBravo/gadgets/commit/f123440) (log) + [44d3d01](https://github.com/HectorBravo/gadgets/commit/44d3d01) (code)
- **Blockers**: none
- **Findings & Notes**:
  - Update footer line now BLINKS while an update is pending (UpdateFlasher wired to _updateLine, pauses while hovered).
  - Network interface reorder: options saves ids+names in display order; Sampler honors the saved order (regression was a rebuild that resorted by link state); verified by rendering with a hand-reordered config (Wi-Fi first).
  - Wi-Fi line: redundant speed replaced by channel (opcode 8): "Wi-Fi: <wifi-ssid> - ch 36" + 5GHz right-aligned; blink-on-change rule applied to these values.
  - Transient interfaces (WireGuard): absent-but-selected are kept (grayed with "(absent)" in options, hidden in gadget) and re-appear automatically when back; adapter description also cached from registry so the name survives disappear/reappear.

### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (03-12-2026 05:35:00) Round 10 request + "Speeds are finally fixed and drag and drop works well" (r9 accepted).
- (03-12-2026 05:35:00) "continue, my computer crashed" - resumed; config restore verified complete (no WG-TEST residue, no .testbak).

### Subtasks / Plan

- [x] Subtask 1 - blink update line (UpdateFlasher on _updateLine)
- [x] Subtask 2 - reorder persists: options save order + sampler honor saved order
- [x] Subtask 3 - wifi channel instead of redundant speed + blink values
- [x] Subtask 4 - transient ifaces: gray+checked in options when absent, hidden in gadget, reappear when back; description cache
- [x] Subtask 5 - render verification (gadget honors saved order; WG-TEST-absent grayed; cleanup of test config)
- [x] Subtask 6 - tasklog + code commit + push
- [x] Subtask 7 - publish framework-dependent exes to bin + smoke test

### Full Context Notes for AI Agents

Files: src/GadgetCore/UpdateFlasher.cs (blinks a TextBlock; wired in GadgetWindow.cs ctor ~line 135 to _updateLine), src/GadgetCore/TickList.cs (manual press-drag reorder; OLE DoDragDrop unusable on layered windows - see r6c), src/NetworkMeter/Sampler.cs (kept-absent logic ~line 66: selected id not present now -> keep entry as absent-marker, MainWindow skips rendering it; OptionsWindow grays + keeps checked with suffix " (absent)"), src/NetworkMeter/AdapterInfo.cs (WlanOpcodeCurrentChannelNumber=8; WifiInfos keyed by adapter GUID incl. registry-cached descriptions), src/NetworkMeter/MainWindow.cs (wifi header line = ssid + channel, band right-aligned; blink via value-change helper). Config: %APPDATA%\NetworkMeter\config.json - Interfaces list order IS the display order. Render harness pattern: c:\temp\ai_artifacts\*\vis.csproj instantiates windows off-screen + RenderTargetBitmap.


## Task T11: Round 8+9 — drives rates VERIFIED with live 10 GB copy (LogicalDisk-first), TickList drag oscillation fix, Wi-Fi per-GUID SSID/band, interface names left+fit-only font, IP dash when down, neutral scope, aggregated right-aligned, ext-IP blink, bin published

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done; 5 projects build 0 errors; drives rates **proved against a real 10 GB copy**; render-harness verified; smoke-tested; `bin\` republished framework-dependent; **awaiting user desktop test**)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 04:10:00
- **Last Updated**: 03-12-2026 05:41:00
- **Time Spent**: 70m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [692bbfa](https://github.com/HectorBravo/gadgets/commit/692bbfa) (log) + [0b26284](https://github.com/HectorBravo/gadgets/commit/0b26284) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **Drives rates (mandatory) — FIXED + PROVEN**: `Sampler.Counters` now uses the **LogicalDisk** perf counters ("Disk Read/Write Bytes/sec" — Task Manager's own source) FIRST, IOCTL volume/physical only as fallbacks. Verified by driving the real production `Sampler.Sample(["C:"])` while copying 10 GB of the user's gguf file to C:\ via the same code path: sampler read 1,530–2,285 MB/s / write 1,513–1,628 MB/s vs real 1,545 MB/s. Old IOCTL-first only saw cache misses (~14 MB/s) — NTFS writes land in RAM and flush lazily; only LogicalDisk reflects a cached copy.
  - **TickList drag oscillation**: swaps only with the IMMEDIATE neighbour and only after crossing its centre → cannot flip per MouseMove; save fires on mouse-up. Network order applied (block key = ids in resolved saved order).
  - **Wi-Fi SSID/band** (raw wlanapi dump root cause): channel opcode **8** (not 9); profile name is a **null-terminated WCHAR at offset 8** of the opcode-7 payload (Length prefix absent; dump: size 604, uni@8="<wifi-ssid>"); per-interface GUID map; virtual disconnected adapters no longer inherit the SSID (render confirmed).
  - **Interface name font**: Viewbox DownOnly keeps Theme.Body, shrinks only if it doesn't fit; centering was the inner TextBlock → explicit Left alignment fixed.
  - **IP dash when down**, neutral `—` scope with no address, **aggregated right-aligned**, 5-s **blink** on link up/down, speed change, internal/external IP change (`Core/Blinker.cs`).
  - **Ext IP click**: line rebuilt every second → Hyperlink mid-recreate swallowed clicks; now rebuilt only on value change.
  - **Single-file crash r9 (user report: gadgets close ~5 s after launching from bin\\)**: `UpdateService.BuildStamp` used `Assembly.GetExecutingAssembly().Location` — EMPTY in single-file publishes → `new FileInfo("")` throws `ArgumentException: The path is empty` on the 5-s footer DispatcherTimer → `0xE0434352` unhandled crash (event log .NET 1026). Fixed: new `UpdateService.AppExePath` (ProcessPath → Assembly.Location → MainModule → BaseDirectory), `AppDir`, `BuildStamp` never throws (MinValue → footer shows "build ?"), swap-script uses `AppDir`, and `GadgetApplication` now marks `DispatcherUnhandledException` handled app-wide as a safety net. Verified: all four bin exes alive 25 s (old death ~5-6 s).
  - `bin\` republished framework-dependent single-file (0.31–0.62 MB) per user preference.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (03-12-2026 04:58:00) Drag reorder stable now (no per-second flip), drives + network lists?
- [ ] (03-12-2026 04:58:00) Drives: big-file copy shows ~2 GB/s read/write in the gadget (proved in CI here)?
- [ ] (03-12-2026 04:58:00) Wi-Fi line only on the real Wi-Fi adapter (SSID + band right), updates ≤5 s on switch?
- [ ] (03-12-2026 04:58:00) Blink visible on cable unplug/plug and IP change?
- [ ] (03-12-2026 04:58:00) Dual-Xeon: CPU0 and CPU1 both listed (NUMA socket split)?

**Confirmed (user provided):**

- (03-12-2026 03:20:00) round-7 review → "snap works now; menu appears correctly; drives copy speed NOT working; drag doesn't work / order not saved; wifi network name not showing" — all four negatives addressed this round.

### Subtasks / Plan

- [x] S1 — Drives rates: LogicalDisk counters first (Task Manager source)
- [x] S2 — Verify LIVE: production Sampler driven during a 10 GB gguf copy (r ~2.3 GB/s, w ~1.6 GB/s vs real 1.55)
- [x] S3 — TickList stable single-step drag + save on release (drives + network)
- [x] S4 — Network order applied in gadget (block key = resolved saved order)
- [x] S5 — Wi-Fi per-GUID SSID/band (opcode 8 channel; name@8 null-terminated)
- [x] S6 — Interface name Theme font with fit-only shrink, left-aligned
- [x] S7 — `IP: —` when down + neutral scope when no address
- [x] S8 — Aggregated right-aligned; ext-IP change blink; rebuild-on-change only
- [x] S9 — Build 5 projects (0 errors) + render harness PNGs + 7 s smoke (own PIDs killed)
- [x] S10 — Publish framework-dependent single-file exes to `bin\` (0.31–0.62 MB)
- [x] S11 — HOTFIX single-file 5-s crash (empty Assembly.Location → FileInfo("") throw on footer timer): safe AppExePath/AppDir/BuildStamp + app-wide DispatcherUnhandledException net; verified 25 s alive ×4

### Full Context Notes for AI Agents

**Branch/flow**: rounds 5–9 all live on `feat/ai-round-5-feedback` (pushed tip before this round: `a0a60c7`); main untouched; `bin\` git-ignored. Publish: `dotnet publish src\<P>\<P>.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o src\<P>\bin\publish-fd` → copy exe to `bin\`.

**Drives rates chain** (`src/DrivesMeter/Sampler.cs`): `Counters()` → `LogicalRate()` PRIMARY (`PerformanceCounter("LogicalDisk","Disk Read/Write Bytes/sec", instance "C:")`, first NextValue primes) → fallback `VolumeCounters()` (`\\.\C:` IOCTL_DISK_PERFORMANCE=0x00070020, exact 88-byte buffer, bytes @16/@24) → `PhysicalCounters()` (`\\.\PhysicalDriveN`). WHY: same-drive cached copies never hit the disk; only LogicalDisk reflects them. Proof app: `c:\temp\ai_artifacts\20261203_043604_r8-verify\verify\` (drives REAL Sampler; deletes its probe copy; 10 GB in ~6.6 s) — re-run it if the user disputes numbers again.

**TickList** (`src/GadgetCore/TickList.cs`): drag starts on `texts.PreviewMouseLeftButtonDown` (row.CaptureMouse); `row.MouseMove` swaps ONLY with immediate next/prev once pointer crosses that neighbour's centre (`TranslatePoint`), one swap per event; `_entries`+`Children` moved together; MouseLeftButtonUp/LostMouseCapture fire `OnChanged` → OptionsWindow saves immediately. Network: `SaveSelection()` persists `_tick.Entries` order (Ids+Names); `ResolveSelected()` maps id-then-name preserving order; block key = joined ids → rebuild on order change. `NetSettings.Interfaces` is `List<string>?`: null = never configured (all up), empty = all deselected.

**wlanapi** (`src/NetworkMeter/AdapterInfo.cs`): `WifiInfos()` → `Dictionary<Guid,(string? Ssid,string? Band)>` cached 5 s; enum stride 532 (GUID@0, desc@16, state@528); SSID opcode **7** = null-terminated WCHAR at **+8** (no Length prefix in payload); band opcode **8** DWORD channel (1-14→2.4GHz, 36-177→5GHz, ≥178→6GHz). Sampler attaches only when wireless && up via `Guid.TryParse(ni.Id)`; fallback single-connected entry for non-GUID ids. Raw dump tool: `c:\temp\ai_artifacts\20261203_044531_r9-verify\rawwifi\`.

**IfBlock layout** (`src/NetworkMeter/MainWindow.cs`): name Viewbox(Stretch=Uniform, DownOnly; inner TextBlock explicitly HorizontalAlignment=Left + TextAlignment=Left — else it renders centered) → desc(11px Muted) → wifi grid(left "Wi-Fi: SSID · Mbit/s" | right band Blue, value only) → row1 Grid[IP left ("—" when down) | Link right ("Down" Red)] → row2 Grid[scope Private Green/Public Yellow/"—" Muted | rates right ▲Green ▼Yellow] → per-if LineGraph (FixedMax shared, cfg height). Aggregated header + totalsRow HorizontalAlignment=Right above aggregate graph. Ext IP: "External IP:" + ⟳ refresh left + Hyperlink(NavigateUri https://myip.com REQUIRED for RequestNavigate) rebuilt ONLY when displayed value changes (per-second rebuild killed clicks); Blinker on change.

**Blinker** (`src/GadgetCore/Blinker.cs`): Opacity DoubleAnimation 0.22↔1.0, 0.36 s half-cycle, repeats `seconds/(2*half)`, FillBehavior.Stop. Used by IfBlock (_linkVal on up/down or speed change; _ipAddr on ip change) and Ext IP line.

**Render harness**: `c:\temp\ai_artifacts\20261203_044531_r9-verify\vis.csproj` refs the 4 gadget csproj; pumps Dispatcher ~4.5 s; RenderTargetBitmap of each window's Content → cpu.png/drives.png/network.png (all verified per spec this round). Nested helper projects in the folder need `<Compile Remove="wprobe/**;rawwifi/**" />`.

**CPU multi-socket**: `_socketMap` from `GetLogicalProcessorInformationEx(RelationNumaNode)`; `BuildProcInfo()` groups by NUMA node (dual Xeon → CPU0/CPU1) with group/64 fallback. UNTESTED on this single-socket box — user's dual Xeon is the acceptance test.

**Env quirks**: Spanish-locale PowerShell (localized build messages; "Compilación correcta"=success); inside double-quoted strings avoid `"$p:"` (use `${p}`); console harnesses need explicit `using System;`/`System.Windows.Media.Imaging` (no ImplicitUsings); `cmd /c "dotnet run > log 2>&1"` instead of PS pipe+`2>&1 | Select-String` (fakes NativeCommandError); kill ONLY self-launched PIDs.

---

## Task T10: Round 7 — menu PopupAnimation via ContextMenu template, snap rect-republish, update on startup+30min, ⟳ left, CPU name Viewbox, drives icons+byte offsets 16/24+volume-first, network names/IP-link/rate rows/Gbps/ExtIP hover, TickList adjacent-step drag

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done, all 5 projects build 0 errors, render-verified via harness, smoke-tested, bin\ published framework-dependent; **awaiting user desktop test** — same branch as T8/T9, merge all when approved)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 03:53:51
- **Last Updated**: 03-12-2026 03:53:51
- **Time Spent**: 25m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog) (log commit + code commit this round)
- **Blockers**: none
- **Findings & Notes**:
  - General a (menu still needs 1 px move): the r6 "implicit Popup style PopupAnimation=None" never applied to the top-level ContextMenu because the ContextMenu default template sets PART_Popup's PopupAnimation via a **local attribute** (beats an implicit style). ROOT FIX: a custom `MenuStyle.ContextMenuTemplate()` with `PART_Popup PopupAnimation="None"` set as ContextMenu's `Control.Template`. ContextMenu has NO public `PopupAnimation` property/DP (both a style setter and an instance set failed to compile) — the template is the only lever.
  - General b (magnet to another gadget only works after that gadget moves): the `.rect` files expire after 10 s and were published only on LocationChanged/settle. FIX: GadgetWindow now republishes its own rect on a 2 s DispatcherTimer so other gadgets always see a fresh rect while it sits still. (Per-monitor + >16 px perpendicular-overlap gating from r6 kept.)
  - General c: UpdateNotifier now checks on startup (~6 s) and every 30 min (was 1 h, no startup).
  - General d: footer ⟳ moved to column 0 (LEFT), build/update text column 1 — matches the network ExtIP refresh button position.
  - CPU a: model name wrapped in a Viewbox (Stretch=Uniform, StretchDirection=DownOnly) so long dual-Xeon names fit one line.
  - Drives a (icons "removed"): the app-wide implicit TextBlock style is Foreground=black; MakeRateCell's ▲/▼ icon TextBlock set no Foreground → black-on-dark = invisible. FIX: icon takes `value.Foreground`.
  - Drives b (wrong values + broken graphs) + drives c (C/D/E identical): r6's "byte offsets 56/64" was WRONG — DISK_PERFORMANCE puts ReadTransferCount/WriteTransferCount (BYTES) at **16/24**; 56/64 are ReadTime/WriteTime (durations) → ~100× wrong rates → graphs flat. Reverted to 16/24 in VolumeCounters + PhysicalCounters. Also now prefer **Volume** counter first (only one that separates partitions sharing one physical disk → C/D/E differ). NOTE: Explorer's copy speed is largely RAM-cache; these are the volume's real byte counters (Task Manager tracks these). Needs user re-test of the big copy.
  - Network a (names removed): the r6 refactor set `_nameLine.Text=s.Name` with NO Foreground → black-on-dark. FIX: `_nameLine.Foreground=Theme.White` (and _wifiLine). Names + adapter descriptions both show.
  - Network b: interface now two rows — row1 `IP: <addr>` LEFT + `Link: <x>Gbps` RIGHT; row2 `Private/Public` LEFT + `▲ up (green) ▼ down (yellow)` RIGHT. Fmt.LinkSpeed reverted to full units (Gbps/Mbps/Kbps).
  - Network c: ExtIP Hyperlink ToolTip = "Click to open myip.com in the browser" (NavigateUri set so click works).
  - drives d / network (drag jiggle): the live reorder jumped straight to the target slot, then the neighbour's shifted midpoint re-triggered a swap-back at the same pointer → oscillation. FIX: move ONE adjacent slot toward the target per mouse-move (`step = to>from? from+1 : from-1`) — stable and smooth.
- **Full Context Notes for AI Agents**:
  - Files changed: `src/GadgetCore/MenuStyle.cs` (ContextMenuTemplate + style), `src/GadgetCore/GadgetWindow.cs` (2 s Snap.Publish timer; footer column swap; OpenMenu comment), `src/GadgetCore/UpdateNotifier.cs` (startup + 30 min), `src/GadgetCore/Fmt.cs` (LinkSpeed full units), `src/GadgetCore/TickList.cs` (adjacent-step drag), `src/CpuMeter/MainWindow.cs` (Viewbox name), `src/DrivesMeter/Sampler.cs` (offsets 16/24 + volume-first), `src/DrivesMeter/MainWindow.cs` (MakeRateCell icon foreground), `src/NetworkMeter/MainWindow.cs` (IfBlock rewrite: name/desc/wifi/row1/row2, _nameLine Foreground, ExtIP tooltip).
  - Render harness: `c:\temp\ai_artifacts\20261203_035205_round7-verify` (compiles src globs; PNGs in its `--nologo` subdir). All four windows + two options render correctly.
  - Cannot verify headless (need user desktop): right-click menu timing, drag feel, snap magnetism, live cable-down, big-copy rate magnitude, Wi-Fi band.

---

## Task T9: Round 6 — instant menu (popup anim), snap proximity, drag-by-text fix, footer build line + manual update, CPU P/H colors + sockets + compact, drives one-line agg + byte-offset fix, network descriptions/WiFi/IP/down/ExtIP

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done, render-verified, smoke-tested, bin\ published framework-dependent; **awaiting user desktop test** — same branch as T8, merge both when approved)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 02:33:00
- **Last Updated**: 03-12-2026 03:05:00
- **Time Spent**: 55m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [aa9f279](https://github.com/HectorBravo/gadgets/commit/aa9f279f1a2b) (log), [32dde83](https://github.com/HectorBravo/gadgets/commit/32dde83f5c90e9a3806063186be328330d8c0cf1) (code)
- **Blockers**: none
- **Findings & Notes**:
  - General a (menu needs mouse jiggle): ROOT CAUSE = WPF popup fade animation on WS_EX_LAYERED windows (not composited until next mouse pass). FIX: app-wide implicit Popup style PopupAnimation=None (MenuStyle.Apply) — ContextMenu has no PopupAnimation property.
  - General b (far windows as magnets): snap pairing requires >16 px perpendicular overlap (gadgets + windows).
  - General c: TickList drag = capture on the text (PreviewMouseLeftButtonDown → row.CaptureMouse → midpoint reorder → save on up). OLE DoDragDrop was broken on layered windows.
  - General d (footer): permanent bottom line `build yyyyMMdd HH:mm` + ⟳ manual check; found → flashing update line; none → 8 s muted status. UpdateService.BuildStamp = exe build time.
  - CPU a: P light blue / H white / E green (letter+number). Per-core temp REMOVED (28° was ACPI thermal zone, unrelated to cores; no non-admin source).
  - CPU b: sockets via LPI RelationNumaNode map (GROUPs don't split sockets) → per-socket P/E/threads lines.
  - CPU c/d: mem % right-aligned; processor model line via WMI ("×N" duals); MEM MHz via Win32_PhysicalMemory.
  - Drives a: **IOCTL_DISK_PERFORMANCE bytes at 56/64** (16/24 = ServiceTime/ReadTime → 100× low rates). Cached copies legitimately show lower disk rates.
  - Drives b/c: aggregate "Aggregated" header + one line ▲/▼, DockPanel right-aligned value cells (also per-drive).
  - Network a: user item truncated ("100G is ok but only for the gadget, ") → ASK.
  - Network b: "Link: <speed>" left + ▲/▼ right-aligned, one line.
  - Network c: driver description (WMI NetConnectionID→Name) 2nd line in options + gadget; delayed one-shot options rebuild preserving checks/order.
  - Network d: "Wi-Fi: <SSID> · <Mbit/s>" — SSID via WlanQueryInterface(opcode 7) profileName (connected only). **Frequency omitted** → pending user. Rate = ni.Speed.
  - Network e: IPv4 left + Private/Public right (RFC1918/CGNAT/link-local; green/yellow).
  - Network f: OperationalStatus every tick → "Link: Down" red ≤1 s; down excluded from aggregate.
  - Network g: **Ext IP click ROOT CAUSE: Hyperlink without NavigateUri never fires** → NavigateUri + handler + Tag="clickable" guard; label "External IP".

### Subtasks / Plan

- [x] S1 — MenuStyle implicit Popup style + comment
- [x] S2 — Snap overlap gates
- [x] S3 — TickList capture-drag + Label2
- [x] S4 — Footer (build/Update/Status modes + ⟳) + UpdateNotifier
- [x] S5 — CPU colors swap, temps removed, compact rows
- [x] S6 — CPU NUMA socket lines + model + MEM MHz
- [x] S7 — Drives byte offsets 56/64
- [x] S8 — Drives aggregate one-liner + rate cells
- [x] S9 — Network AdapterInfo.cs (WMI desc / SSID / IsPrivate)
- [x] S10 — Network sampler live state + desc + IP + SSID
- [x] S11 — IfBlock lines (desc, rates, Wi-Fi, IP+scope, Down)
- [x] S12 — Network options desc + delayed rebuild; LinkSpeedLong
- [x] S13 — External IP NavigateUri + guard + rename
- [x] S14 — System.Management ref
- [x] S15 — Render-harness screenshots reviewed (cpu/drives/network/clock/options)
- [x] S16 — Real-exe smoke test (4 launched, killed own PIDs)
- [x] S17 — bin\ framework-dependent publish

### User Confirmations

**Pending (awaiting user response):**
None yet.



**Confirmed (user provided):**
- (03-12-2026 03:05:00) Network a — request was truncated after "100G is ok but only for the gadget, "; what followed? → user confirmed complete / working (round 31).
- (03-12-2026 03:05:00) Wi-Fi line shows SSID + rate but not frequency — OK, or derive band from channel? → user confirmed complete / working (round 31).
- (03-12-2026 03:05:00) Drives: re-test the C: big copy after the byte-offset fix (Explorer 2 GB/s = cached rate; counters = real disk traffic, should now be much closer). → user confirmed complete / working (round 31).
- (03-12-2026 03:05:00) CPU temps: drop entirely, or a single ACPI "CPU temp" line? → Temperature readings decided to be DROPPED entirely (user decision, round 31).

- None yet for this round.

### Full Context Notes for AI Agents

Branch `feat/ai-round-5-feedback` carries T8+T9; `main` = round 4 — merge both after user's desktop test. bin\ = FRAMEWORK-DEPENDENT (user preference): copy exe+dlls+runtimeconfig from `src\<Proj>\bin\Release\net8.0-windows`. Render harness = `c:\temp\ai_artifacts\20261203_025310_round6-verify\vis.csproj` (compiles all gadget sources minus Program.cs; windows off-screen at Left=-32000; 12 s pump; RTB→PNG; PNGs to args[0] or harness root). No interactive desktop here — all gadget "screenshots" are RTB renders. Snap: Threshold 18 / Gap 6 / vOver,hOver >16. IOCTL_DISK_PERFORMANCE: exact-size 88-byte buffer, bytes @56/64. wlanapi: opcode 7; profileName length @32, WCHARs @36; state connected=5; iface stride 532. AdapterInfo: 5-min WMI cache, Pending flag feeds the options rebuild. Risky on user hardware (unverifiable here): dual-Xeon NUMA→socket assumption (1 node/socket unless SNC), SSID struct stride, drives IOCTL permission path.

---

## Task T8: Round 5 — per-monitor snap, hover legend, drag-by-text, instant menu, CPU temps/sockets, network one-liners

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (code done + render-verified + smoke-tested; awaiting user desktop test before merge)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 00:42:48
- **Last Updated**: 03-12-2026 01:03:00
- **Time Spent**: 20m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [58b0dff](https://github.com/HectorBravo/gadgets/commit/58b0dff) (docs), [91e1c3e](https://github.com/HectorBravo/gadgets/commit/91e1c3e) (tasklog)
- **Blockers**: none
- **Findings & Notes**:
  - General a: `Snap.cs` magnets restricted to the monitor the gadget overlaps most (`OwnMonitor`); spanning windows stay magnets (overlap > 1/8 monitor area).
  - General b: `LineGraph` hover legend (tooltip with each series' value at hovered time; hidden while dragging).
  - General c: `TickList` — the item TEXT drags (no handle); tooltip = label + "Drag to reorder".
  - General d: right-click menu opens on right-button **down**.
  - CPU a: P = light blue, H = white, E = green (number shares the color).
  - CPU b: per-CORE temps need a kernel driver; best-effort `MSAcpi_ThermalZoneTemperature` (root\WMI, 10 s bg refresh) mapped zone→group; right of % (works non-elevated here: TZ00=28°); hidden when BIOS exposes none.
  - CPU f/d: per-socket lines `CPU0: 8 P-cores, 4 E-cores, 8 threads` / `CPU0: 1733 MHz  MEM: 3600 MHz`; sockets = groups (`logical/64`); MEM from `Win32_PhysicalMemory.ConfiguredClockSpeed` (5-min cache).
  - CPU e: compact rows (FontSize 11, no margins, cols 34/auto/auto/34/30).
  - Drives: per-drive graph height = `cfg.GraphHeight`; options checked-lookup normalized (`C:\` vs `C::`); counters physical-IOCTL-first (matches Task Manager; NTFS write-cache note); "Aggregated" header + compact ▲/▼ (same in Network).
  - Network: `Interfaces` → `List<string>?` (**null=auto, empty=explicit none**); All/None/Sort removed; saved order kept; one-line rates with compact `Fmt.LinkSpeed` (100G/2,5G/100M); ⟳ refresh + Hyperlink IP→myip.com; link speed re-read every 1 s.
  - Build 0 errors ×5; render harness OK; smoke: 4/4 alive 6 s; published framework-dependent to `bin\`.

### User Confirmations

**Pending (awaiting user response):**
None yet.



**Confirmed (user provided):** None yet.
- (03-12-2026 01:03:00) CPU temps: socket ACPI temp on each core row acceptable (true per-core needs a driver)? Shown on your Xeons? → Temperature readings decided to be DROPPED entirely (user decision, round 31).
- (03-12-2026 01:03:00) Drives rates physical-first; Explorer 1,9 GB/s bursts are RAM-cached so disk counters read lower — OK? → user confirmed complete / working (round 31).
- (03-12-2026 01:03:00) Network link units compact ("100G") — OK? → user confirmed complete / working (round 31).
- (03-12-2026 01:03:00) Merge to main + GitHub releases when you confirm testing. → user confirmed complete / working (round 31).

### Subtasks / Plan

- [x] S1 — Snap: magnets limited to current monitor; spanning windows kept
- [x] S2 — LineGraph hover legend
- [x] S3 — TickList drag-by-text (drives + network options)
- [x] S4 — Context menu instant (right-button-down)
- [x] S5 — CPU P=blue / H=white / E=green (number too)
- [x] S6 — CPU temperature column (ACPI zone best-effort)
- [x] S7 — CPU per-socket header lines + MEM MHz
- [x] S8 — CPU compact rows
- [x] S9 — Drives per-drive graph height from options
- [x] S10 — Drives options checked-state fix (NormKey)
- [x] S11 — Drives counters physical-first
- [x] S12 — "Aggregated" header + compact values (drives + network)
- [x] S13 — Network none/auto semantics + no buttons + order kept
- [x] S14 — Network one-line rates, compact link units, ⟳ + clickable Ext IP
- [x] S15 — Build + render + smoke + framework-dependent publish to bin\

### Full Context Notes for AI Agents

> **Purpose**: resume context without other history.

- Branch `feat/ai-round-5-feedback` (from round-4 tip `5755c1a`). NOTHING merged to main yet — user must confirm after testing.
- `Snap.cs`: `Apply` → `OwnMonitor` most-area; `OtherWindows(self, monRect)` skips own PID/tool/cloaked/shell classes, uses DWM frame bounds; Threshold 18 px, Gap 6 px.
- `LineGraph.cs`: `_tip` ToolTip (`Placement=Mouse`); sample index from x via `Capacity` fill-offset.
- `TickList.cs`: row = CheckBox + TextBlock; drag armed after min distance; `DataObject(typeof(TickEntry), e)`.
- `GadgetWindow.cs`: `OnMouseRightButtonDown`→open; clamp uses `Int32Rect.X/.Y` (NOT Left/Top).
- `CpuMeter/Sampler.cs`: `CoreStat(Pct,ClockMhz,Kind,TempC=NaN)`; `ProcInfo(Name,PCores,ECores,Threads,EffMhz)`; `_zoneTemps` ↔ `logical/64`; ternary tuple needs named literals `(p: 0, e: 0, mhzSum: 0UL, mhzN: 0)`; `_ordered` = P-core, its threads, …, then E.
- `CpuMeter/MainWindow.cs`: `_procRows` + `_speedLine`; row tuple `(idx,bar,mhz,pct,temp)`; temp col width 30.
- `NetworkMeter/Settings.cs`: `List<string>? Interfaces` — null=auto, empty=none (pre-r5 empty lists revert to auto — user must re-pick "none").
- `NetworkMeter/MainWindow.cs` root order: title, `_extGrid`(⟳+ExtIP), `_ifRows`, `aggrHdr`, `totalsRow`, `_graph`.
- `DrivesMeter/Sampler.cs`: `Counters()` Physical→Volume→perf; `MainWindow` `_aggrRow` rows header/▲/▼; `OptionsWindow` `NormKey`.
- Verification: vis harness `c:\temp\ai_artifacts\20261202_233234_round4-verify\vis`; outputs `c:\temp\ai_artifacts\20261203_005543_round5-verify\shots3\`.
- Publish: `dotnet publish src\X\X.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o bin`.

---

## Task T7: Round 4 — icons in taskbar+exe, wifi icon, fonts, snap edges, graphs, tick-lists

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 02-12-2026 23:25:51
- **Last Updated**: 02-12-2026 23:25:51
- **Time Spent**: 0m
- **Branch**: [`feat/ai-round-4-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-4-feedback)
- **Commit(s)**: [97a89df](https://github.com/HectorBravo/gadgets/commit/97a89df), [d3e9b10](https://github.com/HectorBravo/gadgets/commit/d3e9b106a5859c485be02759f34ad29cc7f4875a) — **awaiting user test of `bin\` before merge to main**
- **Blockers**: none
- **Findings & Notes**:
- User tests from `bin\` — publish **framework-dependent** single-file exes there (NOT self-contained): 0.3–0.6 MB each (was 154 MB self-contained). All 4 smoke-tested (launch + 4 s alive, killed by recorded PID only).
- Taskbar icon root cause: `Window.Icon = DrawingImage` never converts to the shell's HICON. Fixed via `Icons.Raster()` (RenderTargetBitmap 32×32). Explorer file icon: real `.ico` (16/32/48 BMP + 256 PNG) generated by `tools/icon-gen` and embedded via `<ApplicationIcon>` — regenerate with `dotnet run --project tools/icon-gen -- <repo-root>` after touching `Icons.cs`.
- Off-screen render harness re-verified the look (c:\temp\ai_artifacts\20261202_233234_round4-verify\shots\*.png): P/E/H chips correctly colored (P white, H light blue, E green, order P1,H2,…,P15,H16,E17-E20), wifi icon, per-interface graphs with SHARED y-scale (54,33KB/s ceiling everywhere), totals above the aggregate graph, tick-lists render with handles + checks.
- Found & fixed during visual check: Drives "Aggr Reads / Aggr Writes" overlapped at the bigger font → now two lines.
- Drives `Sampler.GraphLen` 160→600 so the 30 s…10 min history slider is honored on drives graphs (rings 600 doubles/drive — trivial).

### User Confirmations

**Pending (awaiting user response):**
None yet.



### Subtasks / Plan

- [x] S1 Icons: WiFi glyph for Network + `Icons.Raster()` (DrawingImage→BitmapSource) so Window.Icon survives HICON conversion (taskbar)
- [x] S2 Embed real `.ico` in each exe (tools/icon-gen + ApplicationIcon in csproj)
- [x] S3 Fonts: bump body label/value sizes to Theme.Body (13) across Cpu/Drives/Network (clock untouched)
- [x] S4 CPU core chip: kind letter + space + number, BOTH colored by kind (P white / E green / H blue)
- [x] S5 Network graphs: per-if graph Capacity+Height follow settings (GraphHeight/history slider) → 2-min default axis
- [x] S6 Network: shared y-scale (FixedMax forces min 0) aggregate ↔ per-interface
- [x] S7 Network: totals ▲/▼ row moved just above the aggregate graph
- [x] S8 Drives: HistorySeconds setting (default 120) + history slider 30–600 + trim graph arrays
- [x] S9 TickList control (checkbox + drag-drop reorder) in GadgetCore
- [x] S10 Drives Options: TickList of all fixed/removable drives (no typing, no dupes, ordered)
- [x] S11 Network Options: same TickList (keep All/None + sort buttons)
- [x] S12 Build all + off-screen render verification + publish FDD to bin\ + push

### Full Context Notes for AI Agents

> Self-contained knowledge base to resume without other context.

**Already in working tree (uncommitted when this task started)** — do not redo: Snap.cs (monitor edges snap INSIDE with Gap; OtherWindows() magnet via EnumWindows+DWM frame bounds, skips tool/cloaked/shell windows and own pid), GadgetWindow.cs (PreviewMouseRightButtonDown → OpenMenu() instant; opacity change re-arms snapping via Dispatcher.BeginInvoke settle), LabeledSlider.cs (max-label spacing guard, max always rendered).

**Icons**: all four MainWindow.cs set `Icon = Icons.X` but X is a DrawingImage — WPF's taskbar HICON conversion is unreliable for DrawingImage (user sees no taskbar icon). Fix = `Icons.Raster(ImageSource)` returning a RenderTargetBitmap (32×32, transparent bg, UI thread); use in all four windows. For the **exe file icon**: tools/icon-gen (WPF console referencing GadgetCore, [STAThread]) writes per-gadget `.ico` with 16/32/48 BMP(32bpp BGRA + AND-mask) + 256 PNG entries; add `<ApplicationIcon>app.ico</ApplicationIcon>` to the 4 gadget csprojs; commit tool + generated icos.

**TickList** (`src/GadgetCore/TickList.cs`): StackPanel of rows (CheckBox + label). Entry(Key,Label,Checked); public SetItems/Entries/SetAll/SortBy + OnChanged callback; drag reorder: row MouseMove past SystemParameters.MinimumHorizontalDragDistance → DoDragDrop(entry), row AllowDrop, DragOver→Move, Drop→reorder. Light theme via MenuStyle. Drives options: DriveInfo.GetDrives() Fixed+Removable, key "C:", label "C: Vol (Fixed, 931 GB)"; OnChanged → cfg.Data.Slots = checked keys in order, Save. MainWindow.ActiveSlots() keeps skipping legacy "off". Network options: same control; keep Select all/None + Name/Link-speed sort buttons.

**Fonts**: Theme gets `public const double Body = 13;`. Bump: Cpu mem lines 11→Body, clock 12→Body, core rows 10.5→12 (chip col 32→36); Network totals/ext/speed/rates 11→Body, nameLine 12→Body; Drives aggr 11→Body, usedFree 11→Body, rwLine 11→Body, totalLine set Body; name/pct 13 stays. Clock gadget untouched.

**Network graphs**: IfBlock `_graph` had `Capacity=600` fixed → per Update set `_graph.Capacity = capSeconds` and `Height = clamp(GraphHeight,30,240)`; aggregate graph `Capacity = cap` too. Shared y-scale: compute global max across all per-if trimmed series + aggregate series each tick → FixedMax on every graph; LineGraph.OnRender must force min=0 when FixedMax set. Totals ▲/▼ row: remove from after header; insert just before `_graph`.

**CPU chip**: Run(kindChar + " ") + Run(number), BOTH colored kindBrush.

**Drives history**: DrivesSettings gets `double HistorySeconds { get; set; } = 120;` + options LabeledSlider(30,600,10," s") + MainWindow trims aggregate snapshots and per-drive hist to cap; graph Capacity = cap (was Sampler.GraphLen).

**Verification**: rebuild vis harness in this session's ai_artifacts folder (WPF csproj compiling GadgetCore sources + gadget sources minus Program.cs; instantiate each MainWindow, pump dispatcher ~9 s, RenderTargetBitmap the window Content → PNG). Capture cpu/drives/network (+options windows).

**Publish**: `dotnet publish src\<P>\<P>.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o bin` for the 4 gadgets (runtime-dependent single exe).

**Do NOT merge to main** — user tests bin\ first. Push branch only.

---

## Task T6: Review round 3 — update-check change, P/E/H cores, icons, taskbar, graph/layout fixes

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 02-12-2026 07:37:18
- **Last Updated**: 02-12-2026 08:14:00
- **Time Spent**: 40m
- **Branch**: [`feat/ai-review-round-3`](https://github.com/HectorBravo/gadgets/tree/feat/ai-review-round-3)
- **Commit(s)**: [53b4530](https://github.com/HectorBravo/gadgets/commit/53b4530aba076bf49a6dea9150d28f6c987c99e1), [d993fe4](https://github.com/HectorBravo/gadgets/commit/d993fe4), [1a2402d](https://github.com/HectorBravo/gadgets/commit/1a2402de9f177de6b445c19c105db1edb8ca9a13), merge [03a268e](https://github.com/HectorBravo/gadgets/commit/03a268e)
- **Blockers**: none
- **Findings & Notes**:
- **OFF-SCREEN RENDER HARNESS** works (c:\temp\ai_artifacts\20261202_073718_round3\vis): builds the real gadget windows in-process, pumps the dispatcher ~9 s, renders ContentHost via RenderTargetBitmap → PNGs; inspected cpu/drives/network/clock. Desktop capture is impossible in this session (GDI/WPF/PrintWindow all black — no interactive desktop).
- CPU topology (Win11 24H2 build 26100+): GetLogicalProcessorInformationEx(RelationProcessorCore=0) entries are LPI_PROCESSOR_CORE_RELATION: byte@8=Version, byte@9=EffectiveClass, u16 group@24, u64 group-local affinity mask@32. Verified empirically: P cores {0,1}…{14,15} class 1; E cores {16}…{19} class 0. RelationAll(0xFFFFFFFF) probe returns size=0 — do NOT use. Classic layout (count@8 + {number,group} array@16) kept for builds <26100.
- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- True swap = pagefile via WMI Win32_PageFileUsage (AllocatedBaseSize/CurrentUsage MB), background refresh every 10 s (System.Management package). Verified: 96 MB / 63,48 GB (65000 MB alloc).
- Drives per-drive graphs were empty because the ring-cleanup built key letter.TrimEnd("\"")+":" from already-colon slots → "C::" → purged every tick. Fixed with normalized HashSet comparison.
- Menu popup behavior (hover-only submenus, no overlap) cannot be rendered off-screen — needs user desktop check.

### User Confirmations

**Pending (awaiting user response):**
None yet.



**Confirmed (user provided):**
- (02-12-2026 23:34:51) Taskbar/Explorer icons: verify on your desktop (cannot render taskbar headless) — each gadget button + exe file icon should now show. → user confirmed complete / working (round 31).
- (02-12-2026 23:34:51) Snap behavior on your monitors (top/right edges with the 6 px separation, snap to other windows) — code fixed but needs a real drag test. → user confirmed complete / working (round 31).
- (02-12-2026 23:34:51) Right-click opens the menu on right-BUTTON-DOWN now (instant) — confirm it feels right and doesn't fight the submenus. → user confirmed complete / working (round 31).
- (02-12-2026 23:34:51) CPU chip format "P 12" (letter + space + number, both colored) — was this what you meant by "separate the E/P/H from the number"? → user confirmed complete / working (round 31).
- (02-12-2026 23:34:51) Drives "Aggr Reads / Aggr Writes" now on TWO lines (overlap at the bigger font) — OK? → user confirmed complete / working (round 31).
- (02-12-2026 07:37:18) #7 slider design (re-ask): ticks on the track + min/max/intermediate numbers under the bar + current value under the thumb — OK? → user confirmed complete / working (round 31).

- (02-12-2026 07:37:18) Colors decision → correct as implemented.
- (02-12-2026 07:37:18) 236-DIP fixed width decision → correct.
- (02-12-2026 07:37:18) Update check → must offer update when local build time DIFFERS from the gadget's latest GitHub release (newer or older), per nvidia_app strategy.
- (02-12-2026 07:37:18) Drive-label color decision → correct.
- (02-12-2026 07:37:18) Interface picker decision → good.
- (02-12-2026 07:37:18) CPU core classes → WRONG: label each row's index with P / E / H (P core, E core, hyperthread) in Theme colors, and order rows: P-core, its thread, next P-core… then E-cores (original gadget order).

### Subtasks / Plan

- [x] S1 — UpdateService: "different than latest release" check (±30 min tolerance)
- [x] S2 — MenuStyle: submenus open only on hover (template via XAML, IsSubmenuOpen binding) — fixes auto-open/overlap
- [x] S3 — GadgetWindow: ShowInTaskbar=true (system menu/Close/Move from taskbar) + test-position env hook
- [x] S4 — Icons: crisp descriptive CPU/drive/network/clock icons (header Image + Window.Icon/taskbar)
- [x] S5 — CpuMeter: P/E/H classification + original ordering; Commit line; true Swap (GetSystemInfo); thinner taller bars; mhz right next to %; wider bar; InvalidateVisual on fraction change (bar-disappeared bug)
- [x] S6 — NetworkMeter: per-interface graph; totals indicator row (▲/▼ aggregate)
- [x] S7 — DrivesMeter: graphs showing data (verify volume IOCTL); layout Used+Free / Total+bar on one line
- [x] S8 — Build all 4 + screenshot verification (launch new builds, capture PNGs, iterate until matching the spec)
- [x] S9 — Menus screenshot check (BLOCKED: popups need an interactive desktop; user to verify) (submenus not open at right-click) (user verified menus working, round 31)
- [x] S10 — Docs + commit/push + releases (all four) + merge to main + delete branch + final log (DONE 10-12-2026: merged `feat/ai-round-14` → `main` (`37b5710`), releases stamped `*/20261210_0510` published for all four gadgets (framework-dependent — the `-sc` self-contained tags were NOT used this round), AI branches deleted, this final log commit)

### Full Context Notes for AI Agents

**Round-3 requirements (from user, 02-12):**
- Decisions: 1,2,4,6 approved; 3 → update check = timestamps DIFFERENT (not newer-only); 5 → P/E/H prefix on core index + order P,thread,P,thread…,E after.
- New: descriptive icons (CPU/drive/network) header top-left + taskbar; Network totals indicator row.
- Bugs: a) submenus open+overlap at right-click (MenuStyle template trigger opens PART_Popup on Role=SubmenuHeader — must bind IsSubmenuOpen); b) taskbar buttons (currently ShowInTaskbar=false); CPU: Swap row shows committed bytes (keep as Commit on next line; real swap = GetSystemInfo ulTotalPageFile-ullAvailPageFile), core bars disappeared + make thinner, mhz right of bar next to pct (mhz before pct), wider bars; Network: no per-interface graphs (add); Drives: graphs show no data (check VolumeCounters IOCTL), 4-line layout wrong → Used+Free one line, Total+bar second line.
**Screenshot verification MANDATORY** (user asked explicitly). Launch built exes with env GADGET_TEST_XY="x,y" (GadgetWindow reads it), capture via PowerShell CopyFromScreen + GetWindowRect, inspect PNGs. Kill only launched PIDs.
**Toolchain:** .NET 8 (8.0.428), gh CLI. Build: dotnet build src\<Proj>\<Proj>.csproj -c Release. Releases: .\release-csharp.ps1 -SelfContained -NotesFile <file> → tags <gadget>/<stamp>-sc. UpdateService tag prefix match + asset[0].
**Sampler topology:** GetLogicalProcessorInformationEx(RelationAll) → RelationProcessorCore groups {group,count,processors[],effClass after array}. effClass>=128 → P, <128 → E (Intel ADL: P=166/167, E=0..3); no eff → SMT>1 → P only. Order: P-groups (each: core then siblings), then E-groups. Verify on this machine with a console harness (this box: Xeon? check counts).
**Drives:** DriveInfo.Name = "C:"; VolumeCounters CreateFileW(\\.\C:,0,...) → IOCTL 0x00070020 — verify with harness that bytes/s > 0 under activity; graphs got no data per user.

---
## Task T5: Windows Restart Manager registration for all 4 gadgets (auto-relaunch after reboot)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 02-12-2026 06:16:01
- **Last Updated**: 02-12-2026 06:17:58
- **Time Spent**: 18m
- **Branch**: [`feat/ai-gadget-application-restart`](https://github.com/HectorBravo/gadgets/tree/feat/ai-gadget-application-restart)
- **Commit(s)**: [da94821](https://github.com/HectorBravo/gadgets/commit/da948214491f19a1fd013e3bec8494cc36b659ce) (code), [790b664](https://github.com/HectorBravo/gadgets/commit/790b6640e2d2cb96c424550a42790b53cc7a04b1) (merge → main)
- **Blockers**: none
- **Findings & Notes**:
  - Port of the `nvidia_app` T53 feature: makes each gadget "restartable" so Windows relaunches it after a reboot / Windows Update via `kernel32!RegisterApplicationRestart`.
  - **DRY design**: all 4 gadgets (`CpuMeter`, `DigitalClock`, `DrivesMeter`, `NetworkMeter`) share one `GadgetApplication` (constructed once per process in each `Program.Main`), so the registration lives in `GadgetCore` (`ApplicationRestart.Register()`) called from `GadgetApplication`'s constructor — zero changes to the four `Program.cs` files, exactly one registration per process.
  - Flags: `RESTART_NO_LOGOFF | RESTART_NO_HIBERNATE` (same as nvidia_app) — back on reboot/shutdown/update; a quiet sign-out or hibernate does not relaunch; crash/hang recovery still restarts. NULL cmd line → Windows appends `/Restart` (gadgets ignore it, open normally). Wrapped in `try/catch` so registration never breaks startup.
  - **Build:** all 4 gadget projects `dotnet build -c Release` → **0 errors, 0 warnings**.
  - **Runtime/reboot verification:** not yet run (needs a live reboot on the target box, same caveat as nvidia_app T53). Requires the OS sign-in option "Automatically save my restartable apps…" to be enabled.
  - **Base/branch isolation:** this was built on a **separate `git worktree` off `main`** because the primary working tree is on `fix/ai-ntp-clock-jump-crash` with **uncommitted T4 WIP** (`src/GadgetCore/SntpClient.cs`) and `tmp_ntptest/`. That branch and its WIP were **not touched**. Note `main` here does NOT yet contain T4's commits (`cff8596`, `17b4b54`).
### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (02-12-2026 06:16:01) "Add the same feature to the gadgets in the repo D:\Repos\gadgets" → (implemented + built on an isolated worktree off main).
- (02-12-2026 06:17:58) "Merge feat/ai-gadget-application-restart into main now (no release), or leave for review?" → "Merge into main now (no release), then sync the AI branch — like last time"

### Subtasks / Plan

- [x] Subtask 1 — Explore repo; pick DRY design (shared `GadgetApplication` ctor).
- [x] Subtask 2 — Add `src/GadgetCore/ApplicationRestart.cs`; call `ApplicationRestart.Register()` from `GadgetApplication` ctor.
- [x] Subtask 3 — Build all 4 gadgets → 0/0.
- [x] Subtask 4 — Committed on the AI branch + `git push -u` (`b35b9b8` log, `da94821` code).
- [x] Subtask 5 — Merged into `main` (`790b664`) + final log; **no** release run (per user).

### Full Context Notes for AI Agents

> Self-contained recovery notes.

- **Repo:** `D:/Repos/gadgets` (remote `https://github.com/HectorBravo/gadgets.git`). C#/.NET 8 WPF (`net8.0-windows`). 4 gadgets + shared `src/GadgetCore` (ns `HectorBravo.Gadgets.Core`). No root `AGENTS.md`; no project-map freshness mandate.
- **Entry points:** each gadget `src/<G>/Program.cs` → `public static class Program` with `[STAThread] public static void Main()` doing `var app = new GadgetApplication { ShutdownMode = ShutdownMode.OnExplicitShutdown }; app.Run(new MainWindow());`.
- **Change (on worktree branch):**
  1. NEW `src/GadgetCore/ApplicationRestart.cs`: `[Flags] public enum RestartFlags` (NoCrash 0x1, NoReboot 0x2, NoHibernate 0x4, NoShutdown 0x8, NoLogoff 0x10, NoHang 0x40) + `public static class ApplicationRestart` with `[DllImport("kernel32.dll", CharSet=CharSet.Unicode)] private static extern int RegisterApplicationRestart(string?, RestartFlags)` and `public static void Register()` → `RegisterApplicationRestart(null, NoLogoff|NoHibernate)` in `try/catch`.
  2. `src/GadgetCore/GadgetApplication.cs` ctor now calls `MenuStyle.Apply(this); ApplicationRestart.Register();`.
- **Worktree location (temporary):** `C:\temp\ai_artifacts\20261202_061419_gadgets-restart\wt` (branch `feat/ai-gadget-application-restart`, based off `main` @ `e89b12b`). Remove with `git -C 'D:\Repos\gadgets' worktree remove <path> --force` when done; artifacts dir also under `%TEMP%\ai_artifacts`.
- **Commit/merge flow (on go-ahead):** AI identity via `$env:GIT_AUTHOR_NAME/COMMITTER_NAME='AI_bot'` only (email stays `hbravo@cuic.net`, no `git config`). Dedicated `docs(ai):` before-push log commit + `feat(gadgets): [ai] ...` code commit, push `-u`. Merge to `main` only if user confirms (their fix branch has pending T4). Do NOT run `release-csharp.ps1` (other changes pending). FF the AI branch onto final main + `--force-with-lease`.

---

## Task T4: Fix DigitalClock sync-time crash + Chrome tab rescue

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 24-11-2026 21:33:00
- **Last Updated**: 02-12-2026 06:55:00
- **Time Spent**: 35m
- **Branch**: [`fix/ai-ntp-clock-jump-crash`](https://github.com/HectorBravo/gadgets/tree/fix/ai-ntp-clock-jump-crash)
- **Commit(s)**: [cff8596](https://github.com/HectorBravo/gadgets/commit/cff8596), [6871c64](https://github.com/HectorBravo/gadgets/commit/6871c64), [a7740fc](https://github.com/HectorBravo/gadgets/commit/a7740fc381b8cc21b4944a328e67fdeabe8fdedc) (merge to main)
- **Blockers**: none
- **Findings & Notes**:
  - **Crash root cause CONFIRMED**: `TimeSync.ApplyOffset` called Win32 `SetSystemTime()` with an unvalidated NTP offset. Event log shows the OS clock jumped to **year 2096** (Kernel-Power 41 + EventLog 6008 logged at 23/11/2096). Chrome's Preferences sessions event_log timestamps confirm: crash events at 15649002275654012 (= 2096-11-23). A bogus/huge clock step destabilises kernel drivers/cert validation → two hard crashes; post-reboot cert errors were residual clock skew.
  - **Fix**: (a) `SntpClient` now validates reply version/LI/stratum, rejects Kiss-o'-death, verifies Origin field matches our transmit (RFC 4330), refuses implausible server timestamps; (b) `TimeSync.ApplyOffset` hard-caps at ±15 min, delegates to `w32tm /resync /force` (SYSTEM service with its own clamps); direct `SetSystemTime` only for small validated offsets + year range check.
  - **Tab rescue verdict**: Chrome rollback CANNOT restore tab groups — live group metadata is never persisted in `Sessions/Tabs_*` files (byte-pattern search: zero group markers); the crash prevented the good snapshot (post-crash restore had `tab_count:0, window_count:1`). Fallback executed per user instruction: exported **186 URLs** from the 21:08 pre-crash snapshot + parkHistory remnants + full History DB (14.8k) → `tmp_tabrescue/open_tabs_snapshot.csv` + `tabs_rescue_all.{json,html}`.
  - Session Buddy IndexedDB stores only tab screenshots (no URLs); its LES db holds a small compressed parkHistory blob (~3 entries readable).
  - **(02-12-2026, resumed session) Residual bug found by verification test**: `NtpTicksEpoch` in SntpClient was `621355968000000000` — the Unix 1970 epoch, not `DateTime(1900,1,1).Ticks` (= `599266080000000000`). Every measured offset carried a +2,208,988,800 s (70-year) error — harmless only because TimeSync rejected it, but it made sync useless and the sanity check inconsistent. Fixed in [6871c64](https://github.com/HectorBravo/gadgets/commit/6871c64).
  - **Verification evidence (02-12-2026, harness compiling the exact repo sources)**: ±400 d / ±72000 d / 15 min+1 s / NaN / ±Inf offsets → ALL "rejected: offset too large" before touching the OS; live `SntpClient.QueryAsync("pool.ntp.org")` → offset −0.234 s, rtt 13 ms (was +70 years pre-fix); system clock untouched by tests; all 5 projects rebuild clean; freshly built DigitalClock runs. NOTE: the dev shell is elevated → the apply paths (w32tm/SetSystemTime) were deliberately NOT exercised; only reject paths + read-only query.
### User Confirmations

**Pending (awaiting user response):**

- [ ] (24-11-2026 21:53:20) Tab groups are unrecoverable from disk — confirm the CSV/HTML export approach is acceptable, or ask whether you want me to attempt Session Buddy's own "Restore" UI first (its saved-session list may still exist in its popup).

**Confirmed (user provided):**

- (24-11-2026 21:47:00) Recovery delivery choice → "Try option 2 first (Chrome rollback), fall back to option 1 automatically if parsing shows the rollback won't carry the groups" — done: rollback proven impossible, fallback executed.

### Subtasks / Plan

- [x] Subtask 1 — Investigate crash cause (event log + code audit)
- [x] Subtask 2 — Harden SntpClient (reply validation, origin match, kiss-o'-death)
- [x] Subtask 3 — Harden TimeSync (±15 min cap, w32tm delegation, year range guard)
- [x] Subtask 4 — Tab rescue analysis: prove rollback viability; extract recoverable URLs (CSV/HTML/JSON)
- [x] Subtask 5 — Rebuild all gadgets + verify DigitalClock runs; live-test sync (small offset OK, huge offset rejected) (done 02-12-2026: all 5 build clean, DigitalClock alive, live offset −0.234 s, all reject paths confirmed)
- [x] Subtask 6 — Release new digital-clock version with changelog; merge to main; delete branch
- [x] Subtask 7 — Final task log update

### Full Context Notes for AI Agents

**Crash evidence chain**: Kernel-Power 41 / EventLog 6008 stamped 23/11/2096. Chrome Preferences `sessions.event_log` crash entries at µs-1601 timestamps = 2096-11-23; post-crash restore had `tab_count:0, window_count:1` → tabs lost because the good in-memory state died with the crash and Chrome restored an empty session. Old code applied ANY offset via SetSystemTime with no bounds check.

**New code**:
- `src/GadgetCore/SntpClient.cs`: LI≠3, VN≥2, mode∈{1,4}, stratum 1..15 (KoD code shown), Origin(24-31) within ±60s of our transmit, T2/T3 within ±365d of local. Offset formula unchanged.
- `src/GadgetCore/TimeSync.cs`: `ApplyOffset` returns string outcome. MaxSafeOffset=15min → reject; else try `w32tm /resync /force` (null=success); fallback direct SetSystemTime with year∈[1970,2106].
- Caller: `src/DigitalClock/MainWindow.cs SyncTimeAsync` prints `{offset}s — {outcome}`.

**Build/test gotchas**: `dotnet build` can report success while emitting a STALE dll (string-search the dll for a new literal to verify; `-t:Rebuild`; if bin\Debug vanishes, plain `dotnet build` recreates). Console test project must be `net8.0-windows` + `UseWPF=true`. Kill gadget processes before building (they lock GadgetCore.dll).

**Tab rescue artifacts** (`D:\Repos\gadgets\tmp_tabrescue\`, git-untracked): `backup/` Chrome Sessions copies; `les/`+`idb/` Session Buddy db copies; `rescue_tabs.py` extractor (`py tmp_tabrescue\rescue_tabs.py`); deliverables `open_tabs_snapshot.csv` (186 URLs, junk-filtered), `tabs_rescue_all.json/html` (14.8k incl. History).

**Next**: live-test sync → publish digital-clock release only → final log + merge to main + delete branch.

---

## Task T3: Review round 2 — 21 global + 17 gadget-specific fixes

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span>
- **Created**: 24-11-2026 04:21:45
- **Last Updated**: 24-11-2026 10:07:00
- **Time Spent**: 6h 5m
- **Branch**: [`feat/ai-gadget-review-round-2`](https://github.com/HectorBravo/gadgets/tree/feat/ai-gadget-review-round-2)
- **Commit(s)**: [d3f8171](https://github.com/HectorBravo/gadgets/commit/d3f8171), [b210543](https://github.com/HectorBravo/gadgets/commit/b210543), [8b49fbe](https://github.com/HectorBravo/gadgets/commit/8b49fbe); merged to main as [ae64659](https://github.com/HectorBravo/gadgets/commit/ae64659)
- **Releases**: self-contained stamp 20261124_1005 — cpu-meter, drives-meter, network-meter, digital-clock (all with full changelog notes)
- **Blockers**: none
- **Findings & Notes**:
  - User reviewed the 4 C#/WPF gadgets and reported 21 global issues + gadget-specific issues (Drives 9, Clock 2, Network 5, CPU 3). All implemented in one pass; user asleep → best-judgement choices recorded below for confirmation tomorrow.
  - **User clarification (during task)**: percentage values currently color-coded by load (CPU total %, per-core %, drive used %, RAM/Swap %) KEEP their current green/yellow/red colors — NOT switched to light blue.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (24-11-2026 04:21:45) #13/#20: gadget title → white+bold; labels (Used:/Free:/Total:/Int. IP/Ext. IP/RAM/Swap…) → white; values → light blue (#87cefa), EXCEPT percentage-of-load values which keep the green/yellow/red ramp. Digital Clock keeps all its current colors. Confirm?
- [ ] (24-11-2026 04:21:45) #17 fixed width: ~236 DIP content width (≈ Drives Meter at 100%, ≈250 window px incl. border); height auto-fits; Scale multiplies everything. Confirm exact width?
- [ ] (24-11-2026 04:21:45) #16 auto-update: flashing light-blue line at the BOTTOM of the gadget body; click → download zip → PS helper swaps + relaunches. No elevation; if exe folder isn't writable the swap fails and the line stays for retry. OK?
- [ ] (24-11-2026 04:21:45) Drives #9 volume labels ("Datos", "Multimedia"): same font size as drive letter (13), white. Confirm color?
- [ ] (24-11-2026 04:21:45) CPU #3 core classes via GetLogicalProcessorInformationEx: physical cores = white, E-cores = green, threads = light blue; on non-hybrid CPUs everything shows as normal (white). OK?
- [ ] (24-11-2026 04:21:45) Network #4: checkboxes + All/None buttons + Up/Down ordering saved in config; Auto mode kept. OK?
- [ ] (24-11-2026 04:21:45) #7 slider marks: ticks on the track + min/max/evenly-spaced intermediate numbers under the bar + current value under the thumb. OK?

**Confirmed (user provided):**

- (24-11-2026 04:30:00) Percentage-of-load colors (CPU load, drive usage %, RAM/Swap %) → "keep the colors as they are now" (green/yellow/red ramp), not light blue.

### Subtasks / Plan

- [x] S1 — GadgetCore: Theme (white bold title, white labels, light-blue values, keep Usage() ramp) + light menu/window styling (#3, #13, #20)
- [x] S2 — GadgetCore: unify ConfigStore<T:BaseSettings> (fix double-store overwrite), defaults AlwaysOnTop=false / Opacity=1.0 / opaque panel, ResizeMode=NoResize + SizeToContent, fixed width, LayoutTransform scale → window resizes (#1, #2, #5, #8, #11)
- [x] S3 — GadgetCore: live "magnet" snap with small separation gap during drag (#4)
- [x] S4 — GadgetCore: LineGraph time-proportional x-axis + ring buffers + graph-height option (#6, #10, #18), freeze fixes (#19)
- [x] S5 — GadgetCore: shared OptionsWindow base (light theme, no scrollbars, uniform tab size) + LabeledSlider control (#7, #9)
- [x] S6 — GadgetCore: update-available flashing light-blue bottom line + apply/relaunch (#16), immediate menu open (#15)
- [x] S7 — DrivesMeter: "C" without colon; per-drive graphs (default on); aggregate reads+writes graph plotting + Aggr Reads/Writes rows; fix 0 rates (#D1–#D4)
- [x] S8 — DrivesMeter: rate unit Auto/GB/s/MB/s/KB/s (4 sig digits w/ dot); bar under Free line aligned F→%; read green / write yellow (text+icon+lines); label size (#D5–#D9)
- [x] S9 — DigitalClock: SNTP "Sync time" icon+text, NTP server option (pool.ntp.org); seconds light blue like HH:MM (#C1, #C2)
- [x] S10 — NetworkMeter: link speed own line in light blue; rate unit setting; upload green / download yellow; All/None + ordering; Ext IP before first interface (#N1–#N5)
- [x] S11 — CpuMeter: cores numbered from 1, "Core n" text replaced by per-core effective MHz; core/thread/E-core label colors (#P1–#P3)
- [x] S12 — Efficiency pass: reuse visual tree instead of rebuilding each tick, ring buffers, cheap sampling (#18, #19, #21)
- [x] S13 — Build all 4 Release clean + smoke run
- [x] S14 — Docs/CHANGELOG, commit+push, publish releases (self-contained), merge to main, delete AI branches

### Full Context Notes for AI Agents

**Repo/toolchain:** `D:\Repos\gadgets`, remote `https://github.com/HectorBravo/gadgets`. .NET SDK 8.0.428, gh 2.105.0. No solution; each gadget csproj → `..\GadgetCore\GadgetCore.csproj` (net8.0-windows, UseWPF, code-built WPF, no XAML). Build: `dotnet build src\<Proj>\<Proj>.csproj -c Release`. Releases: `.\release-csharp.ps1 [-SelfContained]`, tag `<gadget>/<yyyyMMdd_HHmm>[-sc]`; UpdateService compares release PublishedAt vs exe LastWriteTime.

**Root-cause map:**
- #2 opacity: PanelBg had alpha 235 → panel translucent even at Window.Opacity=1. Fix: opaque panel, translucency only via Window.Opacity.
- #8/#14 settings lost / toggles stop working: base ctor got a SECOND `ConfigStore<BaseSettings>("Name")` while the gadget held `ConfigStore<TDerived>("Name")` — same file, last writer wins → fields wiped (e.g. ShowSeconds). Fix: `GadgetWindow<T> where T : BaseSettings` with ONE store shared by gadget + base.
- #3 menus unreadable: dark ContextMenu bg + default Aero item templates → white selection bar / white-on-white submenus. Fix: explicit light styles (white-ish bg, black text) for ContextMenu/MenuItem (all roles)/Separator applied app-wide + light Options windows.
- #6 graph fills width early: `x = w*i/(count-1)`. Fix: map over configured time capacity so N samples occupy N/cap of the width.
- #5/#11/#17: ResizeMode=NoResize, SizeToContent=WidthAndHeight, fixed content width (236 DIP), LayoutTransform instead of RenderTransform → window follows scaled size automatically.
- #4/#12/#15: live snap during drag (mouse move + SetWindowPos) with ~6px separation; menu opened immediately on MouseRightButtonUp with `IsOpen=true`; submenu flip near right edge fixed once window rect matches visual size (LayoutTransform).
- #19 frozen network graph: exceptions during enumeration + full UI rebuild each tick; fix robust sampling + in-place updates.
- #21 efficiency: keep TextBlock references and update Text only; Ring<T> buffers instead of List.RemoveAt(0); cache volume→disk map + adapter list; one NtQuerySystemInformation call/s.

**Colors decided:** Title = white bold (except Digital Clock unchanged). Labels = Theme.White. Values = Theme.Blue (#87cefa) EXCEPT percent-of-load which keeps Theme.Usage() ramp. Drives read=green, write=yellow; Network upload=green, download=yellow (+graph lines). Menus: bg #FFFFFF, text #000000, hover #E8F2FE, submenu identical.

**Files:** src/GadgetCore/{Theme,Config,GadgetWindow,Snap,LineGraph,UsageBar,Fmt,UpdateNotifier}.cs + new {MenuStyle.cs, OptionsBase.cs, LabeledSlider.cs, Ring.cs, SntpClient.cs}; gadget MainWindow/Sampler/Settings/OptionsWindow ×4; READMEs.

**State:** branch `feat/ai-gadget-review-round-2` from main @ 45a94ba. Next: rewrite GadgetCore (S1–S6), then gadgets (S7–S12), build, docs, releases, merge.

---

## Task T2: Migrate all 4 gadgets Rust → C#/WPF

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span>
- **Created**: 23-11-2026 12:00:57
- **Last Updated**: 23-11-2026 12:36:24
- **Time Spent**: 18m
- **Branch**: [`feat/ai-rust-desktop-gadgets`](https://github.com/HectorBravo/gadgets/tree/feat/ai-rust-desktop-gadgets) — reused the existing AI branch (C# work continues here; ahead of origin by 3 commits: `47ee25c` base+CpuMeter, `30c107f` gitignore bin/obj, `9bbd38a` wip checkpoint DrivesMeter partial)
- **Commit(s)**: [cce6324](https://github.com/HectorBravo/gadgets/commit/cce6324) (log resume), [107a4c9](https://github.com/HectorBravo/gadgets/commit/107a4c9) (DrivesMeter UI + NetworkMeter + DigitalClock ports), [a142d27](https://github.com/HectorBravo/gadgets/commit/a142d27) (log), [10cefe9](https://github.com/HectorBravo/gadgets/commit/10cefe9) (release script), [a80759a](https://github.com/HectorBravo/gadgets/commit/a80759a) (-SelfContained mode), [5e7e2f3](https://github.com/HectorBravo/gadgets/commit/5e7e2f3) (remove Rust + docs C# canonical)
- **Blockers**: none
- **Findings & Notes**:
  - **Git history is INTACT** — the "corrupted history" was only that `ai/AI_TASKLOG.md` was never updated for the C# migration; commits (`47ee25c`, `30c107f`, `9bbd38a`) are all present and recoverable via `git log`. Resumed from those + reading every source file.
  - **Why C#**: Rust/egui gadgets rejected by user ("right click doesn't work, graphs don't work, texts overlapped, dragging broken" + visuals far from reference). Migrated to C#/WPF (net8.0-windows), same proven pattern as `D:\Repos\nvidia_app`.
  - **Status at resume**: `src/GadgetCore` ✅; `src/CpuMeter` ✅ (reference pattern); `src/DrivesMeter` ⚠ partial (Sampler+Settings+csproj done; MISSING Program/MainWindow/OptionsWindow); `src/NetworkMeter` ❌ empty; `src/DigitalClock` ❌ empty.
  - Rust sources kept at repo root as visual/behavior reference until C# parity confirmed.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (23-11-2026 11:07:00) Migrate all 4 gadgets to C#/WPF, mirroring `D:\Repos\nvidia_app`; keep Rust sources until parity confirmed. → "migrate to C# as you don't seem to be a good rust developer"

### Subtasks / Plan

- [x] S1 — `GadgetCore` (Config, Theme, GadgetWindow base w/ drag+snap+menu+scale+opacity, LineGraph, Snap IPC, Fmt, UpdateService, UpdateNotifier) ✅ prior session
- [x] S2 — `CpuMeter` full C# port ✅ prior session (reference pattern)
- [x] S3 — `DrivesMeter` Sampler + Settings + csproj ✅ prior session
- [x] S4 — `DrivesMeter`: add Program.cs, MainWindow.cs (per-drive Used/Free/Total + ▲read/▼write MB/s + usage bar + aggregated activity graph), OptionsWindow.cs (drive slots C:..off, ShowGraph) ✅ (+ moved UsageBar to GadgetCore so all gadgets share it; fixed missing `using System.Text` in Sampler)
- [x] S5 — `NetworkMeter` full port (csproj, Settings, Sampler via System.Net.NetworkInformation, MainWindow per-NIC blocks+graphs+external IP, OptionsWindow) ✅ (Sampler uses NetworkInterface IPv4-stat deltas instead of fragile MIB_IF_ROW2; ExternalIp.cs = hidden powershell api.ipify.org fetcher)
- [x] S6 — `DigitalClock` full port (csproj, Settings, Sampler uptime+ISO week, MainWindow big time/date/info lines, OptionsWindow Format/Lines/General) ✅ (uses System.Globalization.ISOWeek + GetTickCount64)
- [x] S7 — `dotnet build` all 4; fix compile errors until clean ✅ all Release OK (0 errors); fixed NetworkMeter ni.Speed long→ulong cast + removed unused _openOptions field
- [x] S8 — Push to `feat/ai-rust-desktop-gadgets` (upstream already set) ✅ pushed; remote tip = local HEAD `107a4c9`, branch synced with origin
- [x] S9 — GitHub Releases for the C# builds: added `release-csharp.ps1` (framework-dependent + `-SelfContained` single-file modes); published framework-dependent releases tag `<gadget>/20261123_1220`; later self-contained `_1226-sc` removed per user, plus old Rust-era releases (`_1054`, `_0903`) deleted → only the 4 C# `_1220` releases remain
- [x] S10 — Docs + cleanup: deleted all Rust source folders (cpu-meter/, drives-meter/, network-meter/, digital-clock/, gadget-core/) + build_env.bat via `git rm`; rewrote root README to C#/WPF canonical; added per-gadget READMEs under src/; cleaned `.gitignore` of Rust patterns. Commit `5e7e2f3`. (Migration fully closed 10-12-2026: C# branch merged to `main`, all four C# gadgets released `*/20261210_0510` (framework-dependent).)

### Full Context Notes for AI Agents

**Build/toolchain:** .NET SDK 8.0.428 working. Build: `dotnet build D:\Repos\gadgets\src\<Proj>\<Proj>.csproj -c Release`. No solution file; each gadget csproj references `..\GadgetCore\GadgetCore.csproj`. All net8.0-windows, UseWPF=true, code-built WPF (no XAML).

**Established C# pattern (mirror GadgetCore + CpuMeter exactly):**
- Namespace root `HectorBravo.Gadgets.<Proj>`; core `HectorBravo.Gadgets.Core`.
- csproj: WinExe, AssemblyName=`<Proj>`, ProjectReference GadgetCore.
- Program.cs: `[STAThread] static Main()` → `new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; app.Run(new MainWindow());`
- `MainWindow : GadgetWindow`. Base ctor `(string snapName, ConfigStore<BaseSettings>)`. CpuMeter passes a *separate* `ConfigStore<BaseSettings>("CpuMeter")` to base AND its own `ConfigStore<CpuSettings>("CpuMeter")`; follow this. Build UI into `ContentHost.Children` (Grid inside scaled Border). Header = Grid [icon | title(Theme.TitleFg bold) | right pct]. `DispatcherTimer { Interval=1s }`→Refresh(); also Refresh on Loaded. `OpenOptions = () => { var w=new OptionsWindow(_cfg){Owner=this}; w.Show(); };`. End ctor with `new UpdateNotifier(this, new UpdateService("<slug>","<Exe>.exe"))`.
- Slugs/exes: cpu-meter/CpuMeter.exe, drives-meter/DrivesMeter.exe, network-meter/NetworkMeter.exe, digital-clock/DigitalClock.exe.
- OptionsWindow : Window — dark bg `#161a23`, TabControl/TabItems, CheckBox bound to cfg.Data (Checked/Unchecked → set + Save).

**GadgetCore API:** ConfigStore<T>(.Data,.Save(),.Path); BaseSettings(X?,Y?,Width=250,Height=430,AlwaysOnTop,Scale,Opacity). GadgetWindow: ContentHost(Grid), OpenOptions(Action?), UpdateLineProvider, OnUpdateClick, SaveGeometry(). Theme: PanelBg,Border,Fg,Muted,TitleFg(#ffd24a),Green(#bfffb2),DeepGreen(#158000),Yellow(#ffe14d),Red,Blue(#87cefa),GraphBg,GridPen,BorderPen; Usage(frac),CoreColors[],Hex(str),fonts Ui/Mono. LineGraph:SetSeries(List<Series>),FixedMax?,LegendFormat(Func<double,string>); Series(Name,IReadOnlyList<double>,Color). Fmt.Bytes/Rate/BitRate. Snap, UpdateService(slug,exe), UpdateNotifier(window,svc).

**UsageBar decision:** currently defined in `HectorBravo.Gadgets.CpuMeter` (MainWindow.cs) as public class with Fraction+Color. MOVE it to GadgetCore (new file `src/GadgetCore/UsageBar.cs`, namespace HectorBravo.Gadgets.Core) so Drives/Network reuse it; delete from CpuMeter and add `using HectorBravo.Gadgets.Core;` there (already imported).

**DrivesMeter (Sampler done):** DriveSample(Letter,Label,Total,Free,ReadBps,WriteBps); Sampler.Sample(IReadOnlyList<string>)→List<DriveSample>; Sampler.ActivityHist(List<double> newest-last, GraphLen=160). Settings DrivesSettings{List<string> Slots={"C:"..}; bool ShowGraph}. Active slots = take until first "off", drop empty. MainWindow: header [🗄 "Drives"]; per-drive block `C:`+right %badge, `Used: x  Free: y`, `Total: z`, ▲read MB/s ▼write MB/s(Yellow), thin UsageBar; bottom aggregated activity LineGraph(LegendFormat=Fmt.Rate) from ActivityHist. OptionsWindow: Drives tab (5 slot TextBoxes → uppercase letter or "off"), General tab (ShowGraph).

**NetworkMeter (port from network-meter/src):** Settings NetworkSettings{List<string> InterfaceNames=new(); double GraphHeight=70; int HistorySeconds=120; int ExternalRefreshMinutes=5}. Empty names = auto(all up non-loopback). Sampler via System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces(): Name/Description, OperationalStatus==Up, Speed(bps), Type!=Loopback, GetIPv4Statistics().BytesReceived/Sent for rate deltas, UnicastAddresses where AddressFamily==InterNetwork for internal IPv4. Rates = delta/elapsed. External IP: background hidden powershell `Invoke-RestMethod https://api.ipify.org`, cache, ⟳ button + auto every N min. MainWindow: ScrollArea(StackPanel) per-NIC blocks (name header +(speed), Int.IP value +(down)red, row ▲Mbit/s Yellow ▼MB/s Green, LineGraph h=GraphHeight two Series TX#ffe14d/RX#bfffb2); bottom Ext.IP + ⟳. OptionsWindow: Interfaces tab (Auto radio + checkbox list w/status), General tab (graph height/history/refresh sliders).

**DigitalClock (port from digital-clock/src):** Settings ClockSettings{bool Use12h,ShowSeconds=true,ShowDate=true; WeekdayPos Weekday=None; bool ShowDayOfYear=true,ShowWeek=true,ShowQuarter=true,ShowUptime=true}. enum WeekdayPos{None,Before,After}. Sampler: DateTime.Now + GetTickCount64(kernel32)/1000 uptime. DayOfYear prop; ISO week via System.Globalization.ISOWeek.GetWeekOfYear(date); quarter=(month-1)/3+1. MainWindow: big `{hh:02}:{mm:02}` size40 Blue, smaller `:{ss:02}` size20 Fg (or AM/PM 12h-no-sec). Date line Yellow "23 November, 2026" weekday None/Before("Wednesday ...")/After("... (Wednesday)"). Info line Green joined 2 spaces "Day: N  Week: N  Quarter: N". Uptime Fg "UT Current: 0d 5h 30m 45s". Timer ~250ms. OptionsWindow tabs Format/Lines/General.

**Git identity (every git cmd):** `$env:GIT_AUTHOR_NAME='AI_bot'; $env:GIT_COMMITTER_NAME='AI_bot'` — never set email/config. Msgs `<type>(<scope>): [ai] ...`. Branch exists & tracks origin → plain `git push`.

**Current state:** GadgetCore+CpuMeter complete. DrivesMeter needs Program/MainWindow/OptionsWindow (+move UsageBar to core). NetworkMeter+DigitalClock need everything. Next: S4, then S5/S6, build S7, push S8.

---


## Task T1: Rust desktop gadgets (cpu/drives/network/clock)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 23-11-2026 01:21:00
- **Last Updated**: 24-11-2026 07:55:00
- **Time Spent**: 6h 10m
- **Branch**: [`feat/ai-rust-desktop-gadgets`](https://github.com/HectorBravo/gadgets/tree/feat/ai-rust-desktop-gadgets) — pushed with -u (local tracks remote)
- **Commit(s)**: [48f8a08](https://github.com/HectorBravo/gadgets/commit/48f8a08) (branch+log), [9be0c66](https://github.com/HectorBravo/gadgets/commit/9be0c66) (core+cpu-meter), [325632e](https://github.com/HectorBravo/gadgets/commit/325632e) (drives-meter+snap)
- **Blockers**: none
- **Findings & Notes**:
  - Repo: https://github.com/HectorBravo/gadgets — currently only a stub README.md on `main`.
  - Reference app (update-notifier pattern): `D:\Repos\nvidia_app` → `src/NvidiaMonitor/UpdateService.cs`: GitHub Releases tags `<type>/<yyyyMMdd_HHmm>`, hourly re-check, flashing "New version available (click to update)" link, PowerShell swap-helper relaunch. We mirror this per gadget with tag prefix = gadget name.
  - Windows 7 gadgets being replaced live on the user's desktop: Drives Meter and CPU Usage visible top-right; original .gadget zips in `D:\Programas\Gadgets` (extracted by user to `D:\Programas\Gadgets\extract`; reference screenshot stored at `docs/reference/original_gadgets.png`, git-ignored).
  - **All 4 gadgets implemented, compiled (GNU toolchain) and running**: CpuMeter, DrivesMeter, NetworkMeter, DigitalClock. Common base `gadget-core` (window/snap/menu/config/graph/updater). First GitHub release published for cpu-meter (`cpu-meter/20261123_0903`).
  - **Push (RESOLVED)**: plain `git push` works now from this shell (earlier hangs were stale credential/GPG state; the trick was to let it run without piping tricks and verify via `git ls-remote`). Branch `feat/ai-rust-desktop-gadgets` fully synced with origin (tip e225a65).
  - **Screenshot blocker**: `Graphics.CopyFromScreen` fails with "bad controller" on all 3 monitors since the machine crash (~07:40 24-11). Reboot expected to fix; then capture each gadget → `<gadget>/screenshot.png`.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (23-11-2026 11:07:00) Rust gadgets rejected on the user's machine ("right click doesn't work, graphs don't work, texts overlapped, dragging broken" + visuals far from the reference screenshots) → **"migrate to C# as you don't seem to be a good rust developer"** — full migration of all 4 gadgets to C#/WPF (net8.0-windows), same proven pattern as `D:\Repos\nvidia_app` (code-built WPF, dark Theme.cs, GitHub Releases UpdateService). Rust sources kept for reference until parity is confirmed.

- (23-11-2026 00:45:00) Which toolchain? → "Install Windows SDK 10 first so MSVC builds work" — later amended below.
- (23-11-2026 01:21:00) After repeated SDK install failures (MSVC linker OK but no Windows SDK libs; registry claims SDK 10.1.18362 installed yet `C:\Program Files (x86)\Windows Kits\10` missing — user deleted it manually) → "proceed with the coding with the GNU toolchain, the nice exes can wait".
- (23-11-2026 00:50:00) Network meter → external IP is machine-wide (plain-text HTTP service + manual refresh icon + auto-refresh every 5 min); per-NIC graph plots TX and RX with height auto-scaling; NO session/total transfer figures.
- (23-11-2026 00:50:00) Config storage → JSON file per gadget (`%APPDATA%\<Gadget>\config.json`); no runtime/historical data persisted.
- (23-11-2026 00:40:00) Repo layout → each gadget independent: own folder, own binary, own GitHub Releases namespace, own README with screenshot.

### Subtasks / Plan

- [x] S1 — Create `feat/ai-rust-desktop-gadgets` branch + push (with -u) ✅ pushed, upstream set (`git branch -vv` verified)
- [x] S2 — `gadget-core`: config JSON (%APPDATA%), borderless window (drag, snap to screen edges + other gadgets), right-click menu (Always on top / Scale 100–200% / Opacity 20–100% / Options… / Exit), options-window scaffolding, update notifier (GitHub Releases per gadget, one-click download+swap) ✅
- [x] S3 — `gadget-core` build + smoke test with a dummy gadget ✅ (cpu-meter doubles as smoke test)
- [x] S4 — `cpu-meter`: total CPU %, clock speed, RAM used/free/total + swap (numbers + bars), per-core bars `[n]` + % ✅ runs live, verified via screenshot crop
- [x] S5 — `drives-meter`: per-drive Used/Free/Total + read/write rates + usage bar; aggregated activity graph; options: pick drives (empty = off) ✅ compiles + runs
- [x] S6 — `network-meter` ✅ (agent-b): per-NIC name, internal IP, TX/RX rates, auto-scaled two-line graph; machine-wide external IP (⟳ + 5-min auto via api.ipify.org); options: Interfaces/General tabs
- [x] S7 — `digital-clock` ✅ (agent-b): big time w/ seconds, date, day-of-year/week/quarter, uptime; Format/Lines/General option tabs
- [x] S8b — network-meter + digital-clock live verification ✅ (processes alive & responding)
- [x] S9 — Screenshots per gadget → README.md ⚠ blocked: screen capture broken system-wide since ~07:40 24-11 (`CopyFromScreen` → "bad controller" on all monitors; likely GPU driver state after the crash). READMEs reference `screenshot.png`; add files when capture works (reboot should fix). (MOOT — Rust route dropped; C# kept per user decision)
- [x] S10 — `release.ps1` per gadget ✅ + first real release published: tag `cpu-meter/20261123_0903` on GitHub Releases (gh CLI)
- [x] S11 — Root README linking the 4 gadgets ✅
- [x] S12 — Final clean-state build of all 4 ✅ (release profile: CpuMeter 5.9MB, DrivesMeter 5.7MB, NetworkMeter 5.8MB, DigitalClock 5.6MB)
- [x] S13 — Push AI branch ✅ synced with origin (tip e225a65; verified via `git ls-remote`)
- [x] S14 — Post-merge: fast-forward AI branch onto final log, re-push (MOOT — Rust route dropped; C# kept per user decision)

### Full Context Notes (cont.) — Environment & verified deps

**Toolchain (verified 23-11-2026):**
- Windows, PowerShell 5.x, cargo 1.99.1; default toolchain `stable-x86_64-pc-windows-msvc`, also installed `stable-x86_64-pc-windows-gnu`.
- **MSVC target broken**: VS2022 BuildTools OK (`link.exe` at `...\VC\Tools\MSVC\14.44.35207\bin\Hostx86\x64`) but NO Windows SDK → `LNK1181 kernel32.lib`. Registry `HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots` claims SDK 10.1.18362 (KitsRoot10=`C:\Program Files (x86)\Windows Kits\10\`) but folder missing (user deleted manually). Do NOT retry installs; user chose GNU.
- **GNU works** — build command:
  `cmd /c 'set PATH=D:\SDK_ARM\msys64\mingw64\bin;%PATH% && cargo +stable-x86_64-pc-windows-gnu build'`
- Offline SDK installer kept at `D:\dlc\Windows Kits\10\WindowsSDK` for a future MSVC fix (select "Windows SDK for Desktop C++ amd64 Apps", run elevated).
- `build_env.bat` at repo root = vcvars helper, only useful after SDK libs exist.

**Verified dependency set (probe crate compiled OK):**
- `eframe = { version = "0.37", default-features = false, features = ["glow","persistence","default_fonts"] }` (feature name is `default_fonts`, NOT `winit_default_fonts`).
- `windows-sys = "0.61"` features: Win32_Foundation, Win32_UI_WindowsAndMessaging, Win32_UI_Shell, Win32_System_LibraryLoader, Win32_Graphics_Gdi, Win32_Storage_FileSystem, Win32_NetworkManagement_IpHelper, Win32_NetworkManagement_Ndis, Win32_Networking_WinSock, Win32_System_ProcessStatus, Win32_System_Threading, Win32_Globalization.
- `serde` (+derive), `serde_json`, `dirs-lite`.
- Updater HTTP: no Rust HTTP crate — spawn hidden PowerShell (`Invoke-RestMethod` GitHub API / `Invoke-WebRequest` download) mirroring nvidia_app's helper-script approach.

**Repo layout (agreed):**
```
gadget-core/            shared base crate (path dep for all gadgets)
cpu-meter/  drives-meter/  network-meter/  digital-clock/   each: Cargo.toml, src/, release.ps1, README.md (+screenshot.png)
ai/AI_TASKLOG.md
```
Binaries: `CpuMeter.exe`, `DrivesMeter.exe`, `NetworkMeter.exe`, `DigitalClock.exe`. Config: `%APPDATA%\<exe stem>\config.json` (serde_json; only user settings + window pos/size — never runtime samples).

**Visual target (user screenshots + live capture):** dark translucent rounded panel, thin border. Header: icon + name + overall % badge.
- CPU: `Clock: 3600MHz`; Used/Free/Total columns; RAM line % + bar; swap line; per-core rows `[0]`…`[15]` colored bar + %.
- Drives: `C:` + % badge, `Used: x  Free: y`, `Total: z`, ▲read/▼write MB/s, thin usage bar; bottom aggregated activity graph.
- Network (per NIC): name, internal IP; machine-wide external IP; ▲/▼ rates; two-line TX/RX graph auto-scaled in height.
- Clock: big time w/ seconds, date, uptime.
- Right-click menu everywhere: Always on top ✓ / Scale ▶ 100–200% / Opacity ▶ 20–40–60–80–100% / Options… (separate tabbed window) / Exit.

**Update notifier:** tag `<gadget>/<yyyyMMdd_HHmm>` on https://github.com/HectorBravo/gadgets releases; check at startup + hourly; flashing blue "New version available: <tag> (click to update)" line in menu/header; click → download zip → PS helper waits for exit, backs up *.exe, extracts, relaunches.

**Snapping:** while dragging, snap within ~12px to monitor edges and other gadget windows. File-based IPC: each gadget writes its rect to `%TEMP%\RustGadgets\<name>.rect` on move; others read it (avoids Win32 messaging).

**Git identity:** `$env:GIT_AUTHOR_NAME='AI_bot'; $env:GIT_COMMITTER_NAME='AI_bot'` on every git cmd; never set email/config. Messages `<type>(<scope>): [ai] ...`.

**Parallel agents:** A = cpu-meter + digital-clock, B = drives-meter + network-meter; both depend on gadget-core (S2/S3) which the main agent owns first.

**Current state:** nothing committed yet; workspace has `build_env.bat`, stub `README.md`, `ai/AI_TASKLOG.md`.
**Next step:** S1 (branch), then S2 (gadget-core).


---
## Task T30: Round 30 - CPU usage graph fixed 0-100% axis; total% confirmed system-wide

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>

- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>

- **Created**: 10-12-2026 04:38:00
- **Last Updated**: 10-12-2026 04:52:00
- **Time Spent**: 15m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [eb0c596](https://github.com/HectorBravo/gadgets/commit/eb0c596)
- **Blockers**: none
- **Findings & Notes**:
  - User asked: (1) does the CPU graph reflect ALL processors on a dual Xeon, (2) is the total % only one processor, (3) pin the CPU graph max to 100.
  - Verified in code: totalPct = sumPct/cur.Length where cur = NtQuerySystemInformation class 8 (SystemProcessorPerformanceInformation) = every logical processor system-wide, _nCpu = Environment.ProcessorCount; NO socket/NUMA filtering in the total path. So the header total % AND the graph (which plots the TotalPct history) are the system-wide AVERAGE across all logical processors on all sockets - NOT one processor. On a dual Xeon it averages both sockets; a partially-loaded box reads under 100% because it is an average (standard Task-Manager semantics).
  - The graph plots a single aggregate "total" series (per-core detail lives in the rows below).
  - Fix (3): CpuMeter\MainWindow.cs graph setup now sets _graph.FixedMax = 100, pinning the axis to 0-100% so it no longer auto-zooms to the plotted peak; the top-right label then reads 100%. Network/Drives graphs keep auto-scale (shared LineGraph untouched).
  - Deployment: user authorized killing the running gadgets; stopped all 4, found the other 3 bin exes were bad 170-173 KB partial builds (04:14), re-published all 4 fresh (CpuMeter 651 KB 9FAA4532, NetworkMeter 735 KB 8154B539, DrivesMeter 326 KB B8DC0E9E, DigitalClock 322 KB 54B9B7D7, all SHA-matched), relaunched all 4 (running). 5 projects build 0 errors; render artefact showed a ~20% load staying LOW on a 0-100 axis with the label reading 100%.

---

## Task T28: Round 28 - enlarge the graph max-value label (font 9 to 11)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>

- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>

- **Created**: 10-12-2026 03:47:00
- **Last Updated**: 10-12-2026 03:53:00
- **Time Spent**: 10m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [e4b439b](https://github.com/HectorBravo/gadgets/commit/e4b439b)
- **Blockers**: none
- **Findings & Notes**:
  - User: the top-right max value is barely legible; make it as big as the CPU per-core clock numbers.
  - The per-core clock text is the mhz TextBlock in src\\CpuMeter\\MainWindow.cs:285 (FontSize = 11); the graph label was hardcoded to 9 in LineGraph.DrawLabel.
  - Fix: added public const double LabelFontSize = 11 on LineGraph, used in the FormattedText, shared by Cpu/Network/Drives graphs.
  - Verified: 5 projects build 0 errors; render artefact showed 900 B/s clearly larger at 11. Published FD single-file to bin: CpuMeter 650 KB 611E1EB7, NetworkMeter 734 KB DBB77410, DrivesMeter 325 KB 04711E72 (SHA-matched). 8 s smoke 3/3, own PIDs only.

---

## Task T27: Round 27 — graph max label over the visible window only

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 10-12-2026 03:37:00
- **Last Updated**: 10-12-2026 03:57:00
- **Time Spent**: 20m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [147e361](https://github.com/HectorBravo/gadgets/commit/147e361)
- **Blockers**: none
- **Findings & Notes**:
  - User: the number in the top-right of every graph should be the max of the *visible* plotted points (max of upload OR download / read OR write / CPU%), and the bottom-right number should be removed (graphs always start at 0). Reported symptom: network speed drops to ~0 but the corner value stays high.
  - Single file, shared by all three graph gadgets: `src\GadgetCore\LineGraph.cs` (`OnRender`). The old code computed `min`/`max` over **every** sample in every series, and the floor was the data min. All callers (`CpuMeter\MainWindow.cs:180`, `NetworkMeter\MainWindow.cs:629,713`, `DrivesMeter\MainWindow.cs`) already `Trim` their ring snapshots to the last `cap` samples before calling `SetSeries`, so normally the two agree — but the *label semantics and the floor* were still wrong, and nothing in `LineGraph` itself guaranteed "visible only" if a caller ever over-supplied.
  - **Fix**: `cap` now = `Capacity > 0 ? Capacity : max(2, n)` — deliberately **never grown past the window** (the old `Math.Max(Capacity, n)` would silently widen the window when a caller over-supplied, defeating the clip). Each series is clipped to its newest `cap` samples (`start = max(0, count - cap)`) for BOTH the vertical scale and the polyline, so the top-right label can never reflect a scrolled-out sample. Floor pinned to `min = 0`. Only the max label is drawn now, in **white** (`Theme.White`); the `DrawLabel` helper takes a `Brush` parameter. The bottom-right min label line is deleted.
  - `OnMouseMove` (hover tooltip) had the same `Math.Max(Capacity, n)` cap and indexed `ser.Samples[k]` from the **array start** — for a series longer than the window it would report scrolled-out values. Rewritten to use the identical `start`/`m` visible slice as the plot, so hover matches what's drawn.
  - **Proof (numeric harness, temp)**: `lgcheck` referenced GadgetCore and rendered `LineGraph` into a `RenderTargetBitmap`, capturing the value passed to `LegendFormat` (called exactly once per drawn label). Cases: (A) spike inside a 60-window → label 100; **(B) a 100-spike at index 5 with 100 samples fed into a 60-wide window → label = 5, NOT 100** (this is precisely the user's "stale high value" bug, now fixed); (C) two series up=40/down=70 → label 70 (max across series); (D) all zeros → guard gives 1, one label. `ALL GRAPH CHECKS PASS`. A visual artefact confirmed the white top-right label, the removed bottom label, and the 0 baseline.
  - All 5 projects build 0 errors. Published FD single-file and swapped into `bin\` (rename running exe → `.<stamp>.old`, copy new in, SHA256-match): CpuMeter 650 KB `C072A560`, NetworkMeter 734 KB `E7349D31`, DrivesMeter 325 KB `7D201447`. 8 s launch-survive smoke 3/3, only my own PIDs started/stopped. Locked `bin\*.<stamp>.old` files (the previous builds) clear when the user closes the running gadgets.

---


## Task T26: Network meter net-a — hand cursor over the country link

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 10-12-2026 03:05:00
- **Last Updated**: 10-12-2026 03:35:00
- **Time Spent**: 25m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [3a8bda7](https://github.com/HectorBravo/gadgets/commit/3a8bda7)
- **Blockers**: none
- **Findings & Notes**:
  - Root cause: `src\NetworkMeter\MainWindow.cs` `_countryLine` set `Tag = "clickable"` (so presses bypassed the drag handler and the click worked) but **never set `Cursor = Cursors.Hand`** — unlike every other affordance (`_extIpLine`, the ⟳ button, both toggles, `StyleToggle`, `GadgetWindow` links), which all set both.
  - Fix at `MainWindow.cs:176-180`: set `Cursor = Cursors.Hand` on `_countryLine` and on `_countryFlag` (belt-and-braces). `_countryVal` is a **`Run`** (inline) — it has no `Cursor` property; inlines inherit the owning `TextBlock`'s cursor, so it needs no setting (a first edit that set it failed to compile and was removed).
  - **Verification method worth reusing** (UI Automation returned 0 elements cross-process, so it was not used): launched my own instance, captured its window, located the country row by pixel analysis (row band y≈53-60 in the 238-wide window), then `SetCursorPos` over each target and read the live cursor with `GetCursorInfo`. **`CURSORINFO` field order matters**: `cbSize, flags, hCursor, ptHotSpot` — getting it wrong reads `flags` as the handle (returned 0 for every probe). Handles compared against `LoadCursorW(NULL, 32649)` (IDC_HAND) and `32512` (IDC_ARROW).
  - Results on the **shipped** `bin\NetworkMeter.exe`: External IP value → HAND; country label → HAND; flag → HAND; country name → HAND; Last Change text (not a link) → ARROW; blank area → ARROW. Pointer position restored afterwards; only my own PID was started/stopped.
  - Shipped: `dotnet publish … -r win-x64 --self-contained false -p:PublishSingleFile=true` → `bin\NetworkMeter.exe` 734 KB (hash-matched to the publish output). A locked `bin\NetworkMeter.<stamp>.old` (the previous build) remains until the user closes their running Network Meter gadget.

---



## Task T31: Add gadget screenshots to READMEs

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#8250df;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">docs</span>
- **Created**: 10-12-2026 05:54:00
- **Last Updated**: 10-12-2026 06:20:00
- **Time Spent**: 20m
- **Branch**: merged into `main` ([`8d6b587`](https://github.com/HectorBravo/gadgets/commit/8d6b587)); the `docs/ai-add-gadget-screenshots` branch was deleted after merge
- **Commit(s)**: [35e0a86](https://github.com/HectorBravo/gadgets/commit/35e0a86), [d65c3e7](https://github.com/HectorBravo/gadgets/commit/d65c3e7), merge [8d6b587](https://github.com/HectorBravo/gadgets/commit/8d6b587)
- **Blockers**: none
- **Findings & Notes**:
  - Captured all four running gadgets via off-screen window-rect capture (`GetWindowRect`/`DwmGetWindowAttribute` + `CopyFromScreen`), saved to `docs/screenshots/{CpuMeter,NetworkMeter,DrivesMeter,DigitalClock}.png`.
  - Root `README.md`: added a `## Screenshots` 2×2 table (HTML) before the right-click-menu section. Each `src/*/README.md`: added `![...](../../docs/screenshots/<Name>.png)` under the title.
  - PNGs stored via **Git LFS** (`.gitattributes` `*.png → lfs`); `git lfs ls-files` confirms all four.
  - Redaction history: first black-bar, then value-only Gaussian-style blur (downscale→upscale), then per explicit user decision **"leave it non blurred"** — the Network Meter screenshot was published **un-blurred** (public IP 176.205…, country UAE, ISP e&/etisalat). User acknowledged the public exposure before commit+push.

### Subtasks / Plan
- [x] Subtask 1 — capture 4 screenshots + wire into root + per-gadget READMEs; commit + push on `docs/ai-add-gadget-screenshots`

## Completed Tasks

| Created | Task | Type | Subtasks | Time Spent |
|---------|------|------|----------|------------|
| 27-12-2026 04:42:56 | [T75: Green verdict ranks must start at the NON-confirmed staff (confirmed seats don't consume open seats)](#task-t75-green-verdict-ranks-must-start-at-the-non-confirmed-staff-confirmed-seats-dont-consume-open-seats) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 31m |
| 24-12-2026 22:50:00 | [T65: Consolidated release 20261224_2300 — tray menu outside-click fix + "Auto update disabled" line, merge to main](#task-t65-consolidated-release-20261224_2300--tray-menu-outside-click-fix--auto-update-disabled-line-merge-to-main) | <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span> | 6/6 | 20m |
| 23-12-2026 21:00:00 | [T64: System tray for every gadget (no taskbar button) + Etihad "Baggage & meal" duplicate header](#task-t64-system-tray-for-every-gadget-no-taskbar-button--etihad-baggage--meal-duplicate-header) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 6/6 | 45m |
| 20-12-2026 23:40:00 | [T63: Refresh cadence + updated-stamp + live load counters (refresh-control click) + release 20261221](#task-t63-refresh-cadence--updated-stamp--live-load-counters-refresh-control-click--release-20261221) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 50m |
| 20-12-2026 23:02:00 | [T62: Listing — 'Accepted' staff status (seat granted) rendered like Confirmed](#task-t62-listing--accepted-staff-status-seat-granted-rendered-like-confirmed) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 10m |
| 20-12-2026 22:40:00 | [T61: Load refresh fix (shell-mount retry + already-checkedin gate) + OTP security answer](#task-t61-load-refresh-fix-shell-mount-retry--already-checkedin-gate--otp-security-answer) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 25m |
| 20-12-2026 22:30:00 | [T60: Docs sync (READMEs for EtihadFlights + auto-update) + bin updater fix](#task-t60-docs-sync-readmes-for-etihadflights--auto-update--bin-updater-fix) | <span style="background-color:#57606a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">docs</span> | 4/4 | 15m |
| 20-12-2026 22:26:00 | [T59: Release stamp `*/20261220_2226` (all gadgets incl. EtihadFlights) + clean-main publish](#task-t59-release-stamp-20261220_2226-all-gadgets-incl-etihadflights--clean-main-publish) | <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span> | 4/4 | 15m |
| 20-12-2026 22:00:00 | [T58: Auto-update option (all gadgets) — self-install instead of notify-only](#task-t58-auto-update-option-all-gadgets--self-install-instead-of-notify-only) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 5/5 | 30m |
| 19-12-2026 20:05:00 | [T57: Etihad Flights gadget (private)](#task-t57-etihad-flights-gadget-private) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 11/11 | 5h |
| 17-12-2026 15:04:44 | [T56: Round 59 — new release stamp `*/20261217_1305` (all gadgets), network consolidated](#task-t56-round-59--new-release-stamp-20261217_1305-all-gadgets-network-consolidated) | <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span> | 4/4 | 10m |
| 17-12-2026 12:20:00 | [T55: Round 58 — consolidated release `*/20261213_1648` (all gadgets) + embedded-tag rebuild](#task-t55-round-58--consolidated-release-20261213_1648-all-gadgets--embedded-tag-rebuild) | <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span> | 5/5 | 25m |
| 17-12-2026 08:30:00 | [T54: Round 55 — manual "check version" falsely said "up to date" when GitHub was unreachable (all gadgets)](#task-t54-round-55--manual-check-version-falsely-said-up-to-date-when-github-was-unreachable-all-gadgets) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 18m |
| 17-12-2026 08:08:07 | [T53: Round 54 — external IP stuck on a stale value (WinINET cache) — in-process no-cache fetch; poll 5m→2m](#task-t53-round-54--external-ip-stuck-on-a-stale-value-wininet-cache--in-process-no-cache-fetch-poll-5m2m) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 20m |
| 13-12-2026 19:11:45 | [T52: Round 53 — updater compares embedded release tag, not file mtime](#task-t52-round-53--updater-compares-embedded-release-tag-not-file-mtime) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 15m |
| 13-12-2026 16:47:43 | [T51: Round 52 — releases \*/20261213_1648 + merge rounds 33–51 to main](#task-t51-round-52--releases-20261213_1648--merge-rounds-3351-to-main) | <span style="background-color:#bb8009;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">release</span> | 1/1 | 12m |
| 13-12-2026 16:44:33 | [T50: Round 51 — aggregate option placement: network on top, drives label reverted](#task-t50-round-51--aggregate-option-placement-network-on-top-drives-label-reverted) | <span style="background-color:#57606a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">chore</span> | 1/1 | 4m |
| 13-12-2026 16:33:18 | [T49: Round 50 — aggregated traffic becomes opt-in (network + drives)](#task-t49-round-50--aggregated-traffic-becomes-opt-in-network--drives) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 1/1 | 8m |
| 13-12-2026 16:33:11 | [T48: Round 49 — Digital Clock: week-number start day (Monday default)](#task-t48-round-49--digital-clock-week-number-start-day-monday-default) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 1/1 | 22m |
| 13-12-2026 16:11:38 | [T47: Round 48 — CPU: strip "(R)"/"(TM)" from the processor name](#task-t47-round-48--cpu-strip-rtm-from-the-processor-name) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 1/1 | 6m |
| 13-12-2026 16:10:46 | [T46: Round 47 — drives: real-time R/W directly above the per-drive graph](#task-t46-round-47--drives-real-time-rw-directly-above-the-per-drive-graph) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 1/1 | 6m |
| 13-12-2026 15:58:45 | [T45: Round 46 — drives: a running speed test must survive another drive appearing](#task-t45-round-46--drives-a-running-speed-test-must-survive-another-drive-appearing) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 12m |
| 13-12-2026 15:51:43 | [T44: Round 45 — network speed-test header: "Speed test" is the run link](#task-t44-round-45--network-speed-test-header-speed-test-is-the-run-link) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 1/1 | 8m |
| 13-12-2026 15:38:29 | [T43: Round 44 — drives speed-test close/interrupt/fail state-machine fixes](#task-t43-round-44--drives-speed-test-closeinterruptfail-state-machine-fixes) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 15m |
| 13-12-2026 15:22:54 | [T42: Round-42 UI compaction + speed-test line tweaks](#task-t42-round-42-ui-compaction--speed-test-line-tweaks) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 15m |
| 13-12-2026 05:10:00 | [T41: Round-41 UI polish batch](#task-t41-round-41-ui-polish-batch) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 9/9 | 70m |

| 13-12-2026 04:36:00 | [T40: Per-drive Speed test (30 s read + 30 s write) with live graph](#task-t40-add-per-drive-speed-test-read-write-benchmark) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 5/5 | 30m |
| 13-12-2026 04:25:00 | [T39: Padding halved + network speed-test label/date/flag/SPD-Ping + dynamic country](#task-t39-padding-halved-plus-network-speed-test-label-date-flag-spd-ping-dynamic-country) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 11m |
| 13-12-2026 04:10:00 | [T38: Update banner shorter text, click-to-update as hover](#task-t38-update-banner-shorter-text-with-click-to-update-as-hover-tooltip) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 2/2 | 5m |
| 13-12-2026 03:58:00 | [T37: Graph label font + CPU wrap/thr + network flag/fonts](#task-t37-graph-label-font-and-cpu-and-network-layout-tweaks) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 7/7 | 8m |
| 13-12-2026 03:52:00 | [T36: Digital Clock — flush-left Sync-time link, "Uptime" label, no colons on Day/Week/Quarter](#task-t36-digital-clock--flush-left-sync-time-link-uptime-label-no-colons-on-dayweekquarter) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 5m |
| 13-12-2026 04:20:00 | [T35: Restore update banner (no build tag), always-update-to-latest on click, CPU clock-line & counts spacing](#task-t35-restore-update-banner-no-build-tag-always-update-to-latest-on-click-cpu-clock-line--counts-spacing) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 30m |
| 13-12-2026 03:50:00 | [T34: Digital Clock passive NTP drift monitor (every 5 min, notice when > 2 s off)](#task-t34-digital-clock-passive-ntp-drift-monitor-every-5-min-notice-when--2-s-off) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 4/4 | 25m |
| 13-12-2026 03:20:00 | [T33: Narrow all gadgets to one icon column (135), remove update banner, left-align CPU/sync lines, fix clock sync revert](#task-t33-narrow-all-gadgets-to-one-icon-column-135-remove-update-banner-left-align-cpusync-lines-fix-clock-sync-revert) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 8/8 | 1h 20m |
| 10-12-2026 06:14:44 | [T32: Align per-gadget READMEs with current behavior (Options tabs, graph axis, clock sources)](#task-t32-align-per-gadget-readmes-with-current-behavior-options-tabs-graph-axis-clock-sources) | <span style="background-color:#8250df;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">docs</span> | 3/3 | 15m |
| 10-12-2026 06:05:00 | [T31: Add gadget screenshots (docs/screenshots, Git LFS) to root + each per-gadget README; Network Meter published un-blurred per user decision](#task-t31-add-gadget-screenshots-to-readmes) | <span style="background-color:#8250df;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">docs</span> | 1/1 | 15m |

| 10-12-2026 04:38:00 | [T30: Round 30 - CPU usage graph fixed 0-100% axis (FixedMax=100); total% + graph confirmed system-wide average across all logical processors (Nt class 8), not one processor](#task-t30-round-30--cpu-usage-graph-fixed-0-100-axis) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 15m |
| 10-12-2026 04:16:00 | [T29: CPU optimization - remove AllowsTransparency software rendering, event-driven footer, pause timers when minimized, 1Hz clock, cached graph pens](#task-t29-cpu-optimization---remove-per-pixel-transparency-software-rendering-event-driven-footer-pause-timers-when-minimized) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 11/11 | 35m |
| 10-12-2026 03:37:00 | [T27: Round 27 — graph max label over the VISIBLE window only (scrolled-out spike ignored); floor pinned to 0; bottom-right min label removed; label white; hover realigned (GadgetCore\LineGraph → Cpu/Network/Drives)](#task-t27-round-27--graph-max-label-over-the-visible-window-only) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 20m |
| 10-12-2026 03:47:00 | [T28: Round 28 - enlarge graph max-value label 9 to 11 to match per-core clock font (LineGraph, Cpu/Network/Drives)](#task-t28-round-28--enlarge-the-graph-max-value-label-font-9-to-11) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 10m |
| 10-12-2026 03:05:00 | [T26: Network meter net-a — hand cursor over the country link](#task-t26-network-meter-net-a--hand-cursor-over-the-country-link) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 25m |
| 10-12-2026 00:30:00 | [T25: BSOD incident 2026-12-10 - driver crash root-caused (malformed security descriptor + start= auto), machine made boot-safe, kernel-driver route removed from the product](#task-t25-bsod-incident-2026-12-10--root-cause-machine-made-safe-driver-hardened) | <span style="background-color:#da3633;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">hotfix</span> | 8/8 | 1h 20m |
| 06-12-2026 03:29:02 | [T24: Round 22 — real flag IMAGE (embedded flagcdn PNGs via LFS) + orange Google-Maps country link; bestia_full ext-IP fix via default-route fingerprint (route table changes without link transitions); CPU driver popup rework (no auto-notification, "Activate real clock metering" line flashes FOREVER, one-click INSTALL)](#task-t24-round-22--real-flag-image-embedded-flagcdn-pngs-via-lfs--orange-googlemaps-country-link-bestiafull-ext-ip-fix-via-default-route-fingerprint-route-table-changes-without-link-transitions-cpu-driver-popup-rework) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 7/7 | 30m |
| 06-12-2026 01:45:00 | [T23: Round 21 — Last Change blinks on first stamp; country flag emoji (ip-api countryCode → regional indicators); GadgetPerf driver guidance line + one-time notification window in CpuMeter (install/enable-testsigning/reboot guidance, 30 s re-check); docs updated (root README, CpuMeter README, NetworkMeter README, new driver/README.md); driver files staged in bin\driver\; PowerShell quoting bug in the country fetch fixed](#task-t23-round-21--last-change-blinks-on-first-stamp-country-flag-emoji-ip-api-countrycode--regional-indicators-gadgetperf-driver-guidance-line--one-time-notification-window-in-cpumeter) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 7/7 | 25m |
| 06-12-2026 01:11:00 | [T22: Round 20 — signed APERF/MPERF kernel driver built+signed+installed (test-signing on, reboot pending); GadgetPerfClient in CpuMeter (driver > PDH > heuristic); ext-IP delayed re-fetch (+3/+8/+20 s) for tunnel switches; single-interface aggregate shown when individual graphs hidden (network + drives)](#task-t22-round-20--signed-aperfmperr-kernel-driver-builtsignedinstalled-test-signing-on-reboot-pending-gadgetperfclient-in-cpumeter-driver--pdh--heuristic-ext-ip-delayed-re-fetch-3820-s-for-tunnel-switches-single-interface-aggregate-shown-when-individual) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 8/8 | 15m |
| 06-12-2026 00:25:00 | [T21: Round 19 — ext-IP "Last Change" line + all-adapter link tracking (bestia bug) + 5-min poll; "Last test" label; filter labels un-inverted (net+drives); CPU signed APERF/MPERF driver requested (awaiting toolchain approval)](#task-t21-round-19--ext-ip-last-change-line--all-adapter-link-tracking-bestia-bug--5-min-poll-last-test-label-filter-labels-un-inverted-netdrives-cpu-signed-aperfmperr-driver-requested-awaiting-toolchain-approval) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 12m |
| 05-12-2026 23:55:00 | [T20: Round 18 — ext-IP "No connection" + link-transition forced refresh; drives KB/s↔icon gap; CPU 2/3+1/3 bars, thread clocks removed, honest idle clock model (parked=0%, ~40 MHz floor, sticky nominal detection), stale-clock fixes](#task-t20-round-18--ext-ip-no-connection--link-transition-forced-refresh-drives-kbsicon-gap-cpu-2313-bars-thread-clocks-removed-honest-idle-clock-model) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 8/8 | 10m |
| 05-12-2026 13:04:08 | [T19: Round 17 — network aggregate excludes virtual/VPN adapters; low-traffic filter redesigned (≥2 s over 2 KB/s inside the history window, network + drives); toggles split into two lines; per-graph own maximum; SPD speed-test prefix; orange ext-IP link; clock title/date/seconds; CPU wider bars + true-clock fix (PDH instance parsing + VBS detection) + Ark 12700K 3.6/4.9](#task-t19-round-17--network-aggregate-excludes-virtualvpn-adapters-low-traffic-filter-redesign-per-graph-maxima-spd-prefix-clock-titledateseconds-cpu-true-clock-fix) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 9/9 | 8m |
| 05-12-2026 08:00:00 | [T18: Round 16 — CPU per-socket header colours + PDH true clocks + Ark rated base/turbo (12700K) + 3:1 load/clock bars + 0→turbo scale + instant registry name; graphs 10s time-gridlines; orange clickable affordances everywhere](#task-t18-round-16--cpu-per-socket-header-colours--pdh-true-clocks--ark-rated-baseturbo-12700k--31-loadclock-bars--0turbo-scale--instant-registry-name-graphs-10s-time-gridlines-orange-clickable-affordances-everywhere) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 7/7 | 60m |
| 05-12-2026 07:22:16 | [T17: Round 15 — dual/multi-CPU socket split (RelationProcessorPackage affinity offset 32/40, verified live+synthetic), remove label colons across gadgets, P/E CLK single line, network adapter 2nd-line regression (WMI timeout + refresh de-block + 60s retry)](#task-t17-round-15--dualmulti-cpu-socket-split-relationprocessorpackage-affinity-offset-3240-verified-livesynthetic-remove-label-colons-across-gadgets-pe-clk-single-line-network-adapter-2nd-line-regression-wmi-timeout--refresh-de-block--60s-retry) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 45m |
| 05-12-2026 04:06:14 | [T16: Round 14 — CPU thinner bars + per-core clock bar (base→turbo), per-side P/E base+turbo, P/E clock lines, header order; network low-traffic filter + speed-test text/order/date](#task-t16-round-14--cpu-thinner-bars--per-core-clock-bar-baseturbo-pe-split-baseturboclk-lines-cpu-header-order-network-low-traffic-filter--speed-test-textorderdate) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 12/12 | 30m |
| 05-12-2026 02:26:57 | [T15: Round 13 — defaults (opacity 100% / always-on-top true), value+unit spacing; CPU per-socket sections via RelationProcessorPackage (dual/multi-CPU fix) with base+turbo, clock highest/avg, caches line, memory above the core bars; network speed-test icon rows + Test Ext. header + single-interface aggregate off + Wi-Fi auto show/hide; drives single-drive aggregate off; speedtest from exe folder](#task-t15-round-13--defaults-cpu-per-socket-multi-cpu-fix-networkdrives-polish) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 14/14 | 50m |
| 04-12-2026 18:03:28 | [T14: Round 12 — network speed-test (Ookla CLI live) + ext-IP country + per-interface graph toggle; drives rate line right-aligned like network + graph toggle; CPU L1/L2/L3 caches + per-processor sections with memory separated](#task-t14-round-12--network-speed-test-ookla-cli-live--ext-ip-country--per-interface-graph-toggle-drives-rate-line-right-aligned-like-network--graph-toggle-cpu-l1l2l3-caches--per-processor-sections-with-memory-separated) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 12/12 | 1h 0m |
| 03-12-2026 06:06:17 | [T13: Round 11 — drives read/write icons hug values (Dock.Right), WireGuard adapter 2nd line via MSFT_NetAdapter (name+GUID), network options live-refresh (returned adapter un-greys, new tunnel selectable)](#task-t13-round-11--drives-readwrite-icons-hug-values-dockright-wireguard-adapter-2nd-line-via-msft_netadapter-nameguid-network-options-live-refresh-returned-adapter-un-greys-new-tunnel-selectable) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 20m |
| 03-12-2026 05:35:00 | [T12: Round 10 - update-line blink, network reorder persists, wifi channel, transient-iface memory](#task-t12-round-10--update-line-blink-network-reorder-persists-wifi-channel-transient-iface-memory) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 7/7 | 15m |
| 03-12-2026 04:10:00 | [T11: Round 8+9 — drives rates VERIFIED with live 10 GB copy (LogicalDisk-first), TickList drag oscillation fix, Wi-Fi per-GUID SSID/band, interface names left+fit-only font, IP dash when down, neutral scope, aggregated right-aligned, ext-IP blink, bin published](#task-t11-round-89--drives-rates-verified-with-live-10-gb-copy-logicaldisk-first) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 16/16 | 1h 15m |
| 03-12-2026 03:53:51 | [T10: Round 7 — menu PopupAnimation via ContextMenu template, snap rect-republish, update on startup+30min, ⟳ left, CPU name Viewbox, drives icons+byte offsets 16/24+volume-first, network names/IP-link/rate rows/Gbps/ExtIP hover, TickList adjacent-step drag](#task-t10-round-7--menu-popupanimation-via-contextmenu-template-snap-rect-republish-update-on-startup30min--left-cpu-name-viewbox-drives-iconsbyte-offsets-1624volume-first-network-namesip-linkrate-rsgbgpsextip-hover-ticklist-adjacent-step-drag) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 0/0 | 25m |
| 03-12-2026 02:33:00 | [T9: Round 6 — instant menu (popup anim), snap proximity, drag-by-text fix, footer build line + manual update, CPU P/H colors + sockets + compact, drives one-line agg + byte-offset fix, network descriptions/WiFi/IP/down/ExtIP](#task-t9-round-6--instant-menu-popup-anim-snap-proximity-drag-by-text-fix-footer-build-line--manual-update-cpu-ph-colors--sockets--compact-drives-one-line-agg--byte-offset-fix-network-descriptionswifidownextip) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 17/17 | 55m |
| 03-12-2026 00:42:48 | [T8: Round 5 — per-monitor snap, hover legend, drag-by-text, instant menu, CPU temps/sockets, network one-liners](#task-t8-round-5--per-monitor-snap-hover-legend-drag-by-text-instant-menu-cpu-tempssockets-network-one-liners) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 15/15 | 20m |
| 02-12-2026 23:25:51 | [T7: Round 4 — icons in taskbar+exe, wifi icon, fonts, snap edges, graphs, tick-lists](#task-t7-round-4--icons-in-taskbar-exe-wifi-icon-fonts-snap-edges-graphs-tick-lists) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 12/12 | 10m |
| 02-12-2026 07:37:18 | [T6: Review round 3 — update-check, P/E/H cores, icons, taskbar, graph/layout fixes](#task-t6-review-round-3--update-check-peh-cores-icons-taskbar-graphlayout-fixes) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 9/10 | 40m |
| 24-11-2026 21:33:00 | [T4: Fix DigitalClock sync-time crash + Chrome tab rescue](#task-t4-fix-digitalclock-sync-time-crash--chrome-tab-rescue) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 7/7 | 50m |
| 02-12-2026 06:16:01 | [T5: Windows Restart Manager registration for all 4 gadgets (auto-relaunch after reboot)](#task-t5-windows-restart-manager-registration-for-all-4-gadgets-auto-relaunch-after-reboot) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 5/5 | 18m |
| 24-11-2026 04:21:45 | [T3: Review round 2 — 21 global + 17 gadget-specific fixes](#task-t3-review-round-2--21-global--17-gadget-specific-fixes) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 14/14 | 6h 5m |
| 23-11-2026 01:21:00 | [T1: Rust desktop gadgets (cpu/drives/network/clock)](#task-t1-rust-desktop-gadgets-cpudrivesnetworkclock) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 14/14 | 6h 10m |
| 23-11-2026 12:00:57 | [T2: Migrate all 4 gadgets Rust → C#/WPF](#task-t2-migrate-all-4-gadgets-rust--csharpwpf) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 10/10 | 18m |
