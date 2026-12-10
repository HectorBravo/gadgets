# AI Tasks Log

## Summary

| Created | Task | Status | Type | Subtasks | Time Spent | Blockers |
|---------|------|--------|------|----------|------------|----------|
| 10-12-2026 04:16:00 | [T29: CPU optimization - remove AllowsTransparency software rendering, event-driven footer, pause timers when minimized, 1Hz clock, cached graph pens](#task-t29-cpu-optimization---remove-per-pixel-transparency-software-rendering-event-driven-footer-pause-timers-when-minimized) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 10/10 | 35m | none |
| 10-12-2026 03:05:00 | [T26: Network meter net-a ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â hand cursor over the country link (Tag=clickable was set without Cursor=Hand); cursor change verified on the shipped binary via UIA-free pointer probe (GetCursorInfo vs IDC_HAND)](#task-t26-network-meter-net-a--hand-cursor-over-the-country-link) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 25m | none |
| 06-12-2026 03:29:02 | [T24: Round 22 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â real flag IMAGE (embedded flagcdn PNGs via LFS) + orange Google-Maps country link; bestia_full ext-IP fix via default-route fingerprint (route table changes without link transitions); CPU driver popup rework (no auto-notification, "Activate real clock metering" line flashes FOREVER, one-click INSTALL)](#task-t24-round-22--real-flag-image-embedded-flagcdn-pngs-via-lfs--orange-googlemaps-country-link-bestiafull-ext-ip-fix-via-default-route-fingerprint-route-table-changes-without-link-transitions-cpu-driver-popup-rework) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 6/7 | 30m | user reboot to activate driver |
| 06-12-2026 01:45:00 | [T23: Round 21 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Last Change blinks on first stamp; country flag emoji (ip-api countryCode ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ regional indicators); GadgetPerf driver guidance line + one-time notification window in CpuMeter (install/enable-testsigning/reboot guidance, 30 s re-check); docs updated (root README, CpuMeter README, NetworkMeter README, new driver/README.md); driver files staged in bin\driver\; PowerShell quoting bug in the country fetch fixed](#task-t23-round-21--last-change-blinks-on-first-stamp-country-flag-emoji-ip-api-countrycode--regional-indicators-gadgetperf-driver-guidance-line--one-time-notification-window-in-cpumeter) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 7/8 | 25m | user reboot to activate driver |
| 06-12-2026 01:11:00 | [T22: Round 20 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â signed APERF/MPERF kernel driver built+signed+installed (test-signing on, reboot pending); GadgetPerfClient in CpuMeter (driver > PDH > heuristic); ext-IP delayed re-fetch (+3/+8/+20 s) for tunnel switches; single-interface aggregate shown when individual graphs hidden (network + drives)](#task-t22-round-20--signed-aperfmperr-kernel-driver-builtsignedinstalled-test-signing-on-reboot-pending-gadgetperfclient-in-cpumeter-driver--pdh--heuristic-ext-ip-delayed-re-fetch-3820-s-for-tunnel-switches-single-interface-aggregate-shown-when-individual) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 7/8 | 15m | user reboot to activate driver |
| 06-12-2026 00:25:00 | [T21: Round 19 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ext-IP "Last Change" line + all-adapter link tracking (bestia bug) + 5-min poll; "Last test" label; filter labels un-inverted (net+drives); CPU signed APERF/MPERF driver requested (awaiting toolchain approval)](#task-t21-round-19--ext-ip-last-change-line--all-adapter-link-tracking-bestia-bug--5-min-poll-last-test-label-filter-labels-un-inverted-netdrives-cpu-signed-aperfmperr-driver-requested-awaiting-toolchain-approval) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 12m | resolved by T22 |
| 05-12-2026 23:55:00 | [T20: Round 18 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ext-IP "No connection" + link-transition forced refresh; drives KB/sÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã‚Âicon gap; CPU 2/3+1/3 bars, thread clocks removed, honest idle clock model (parked=0%, ~40 MHz floor, sticky nominal detection), stale-clock fixes](#task-t20-round-18--ext-ip-no-connection--link-transition-forced-refresh-drives-kbsicon-gap-cpu-2313-bars-thread-clocks-removed-honest-idle-clock-model) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 8/8 | 10m | none |
| 05-12-2026 13:04:08 | [T19: Round 17 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â network aggregate excludes virtual/VPN adapters; low-traffic filter redesigned (ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥2 s over 2 KB/s inside the history window, network + drives); toggles split into two lines; per-graph own maximum; SPD speed-test prefix; orange ext-IP link; clock title/date/seconds; CPU wider bars + true-clock fix (PDH instance parsing + VBS detection) + Ark 12700K 3.6/4.9](#task-t19-round-17--network-aggregate-excludes-virtualvpn-adapters-low-traffic-filter-redesign-per-graph-maxima-spd-prefix-clock-titledateseconds-cpu-true-clock-fix) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 9/9 | 8m | none |
| 05-12-2026 08:00:00 | [T18: Round 16 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU per-socket header colours + PDH true clocks + Ark rated base/turbo (12700K) + 3:1 load/clock bars + 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo scale + instant registry name; graphs 10s time-gridlines; orange clickable affordances everywhere](#task-t18-round-16--cpu-per-socket-header-colours--pdh-true-clocks--ark-rated-baseturbo-12700k--31-loadclock-bars--0turbo-scale--instant-registry-name-graphs-10s-time-gridlines-orange-clickable-affordances-everywhere) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 7/7 | 60m | none |
| 05-12-2026 07:22:16 | [T17: Round 15 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â dual/multi-CPU socket split (RelationProcessorPackage affinity offset 32/40, verified live+synthetic), remove label colons across gadgets, P/E CLK single line, network adapter 2nd-line regression (WMI timeout + refresh de-block + 60s retry)](#task-t17-round-15--dualmulti-cpu-socket-split-relationprocessorpackage-affinity-offset-3240-verified-livesynthetic-remove-label-colons-across-gadgets-pe-clk-single-line-network-adapter-2nd-line-regression-wmi-timeout--refresh-de-block--60s-retry) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 4/4 | 45m | none |
| 05-12-2026 04:06:14 | [T16: Round 14 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU thinner bars + per-core clock bar (baseÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo), per-side P/E base+turbo, P/E clock lines, header order; network low-traffic filter + speed-test text/order/date](#task-t16-round-14--cpu-thinner-bars--per-core-clock-bar-baseturbo-pe-split-baseturboclk-lines-cpu-header-order-network-low-traffic-filter--speed-test-textorderdate) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 12/12 | 30m | none |
| 05-12-2026 02:26:57 | [T15: Round 13 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â defaults (opacity 100% / always-on-top true), value+unit spacing; CPU per-socket sections via RelationProcessorPackage (dual/multi-CPU fix) with base+turbo, clock highest/avg, caches line, memory above the core bars; network speed-test icon rows + Test Ext. header + single-interface aggregate off + Wi-Fi auto show/hide; drives single-drive aggregate off; speedtest from exe folder](#task-t15-round-13--defaults-cpu-per-socket-multi-cpu-fix-networkdrives-polish) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 14/14 | 50m | none |
| 04-12-2026 18:03:28 | [T14: Round 12 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â network speed-test (Ookla CLI live) + ext-IP country + per-interface graph toggle; drives rate line right-aligned like network + graph toggle; CPU L1/L2/L3 caches + per-processor sections with memory separated](#task-t14-round-12--network-speed-test-ookla-cli-live--ext-ip-country--per-interface-graph-toggle-drives-rate-line-right-aligned-like-network--graph-toggle-cpu-l1l2l3-caches--per-processor-sections-with-memory-separated) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 12/12 | 1h 0m | none |
| 03-12-2026 06:06:17 | [T13: Round 11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â drives read/write icons hug values (Dock.Right), WireGuard adapter 2nd line via MSFT_NetAdapter (name+GUID), network options live-refresh (returned adapter un-greys, new tunnel selectable)](#task-t13-round-11--drives-readwrite-icons-hug-values-dockright-wireguard-adapter-2nd-line-via-msft_netadapter-nameguid-network-options-live-refresh-returned-adapter-un-greys-new-tunnel-selectable) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 6/6 | 20m | none |
| 03-12-2026 04:10:00 | [T11: Round 8+9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â drives rates VERIFIED with live 10 GB copy (LogicalDisk-first), TickList drag oscillation fix, Wi-Fi per-GUID SSID/band, interface names left+fit-only font, IP dash when down, neutral scope, aggregated right-aligned, ext-IP blink, bin published](#task-t11-round-89--drives-rates-verified-with-live-10-gb-copy-logicaldisk-first-ticklist-drag-oscillation-fix-wi-fi-per-guid-ssidband-interface-names-leftfit-only-font-ip-dash-when-down-neutral-scope-aggregated-right-aligned-ext-ip-blink-bin-published) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 11/11 | 70m | none |
| 03-12-2026 05:35:00 | [T12: Round 10 - update-line blink, network reorder persists, wifi channel, transient-iface memory](#task-t12-round-10--update-line-blink-network-reorder-persists-wifi-channel-transient-iface-memory) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 7/7 | 15m | none |
| 03-12-2026 03:53:51 | [T10: Round 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â menu PopupAnimation via ContextMenu template, snap rect-republish, update on startup+30min, ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ left, CPU name Viewbox, drives icons+byte offsets 16/24+volume-first, network names/IP-link/rate rows/Gbps/ExtIP hover, TickList adjacent-step drag](#task-t10-round-7--menu-popupanimation-via-contextmenu-template-snap-rect-republish-update-on-startup30min--left-cpu-name-viewbox-drives-iconsbyte-offsets-1624volume-first-network-namesip-linkrate-rsgbgpsextip-hover-ticklist-adjacent-step-drag) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 13/13 | 25m | none |
| 03-12-2026 02:33:00 | [T9: Round 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â instant menu (popup anim), snap proximity, drag-by-text fix, footer build line + manual update, CPU P/H colors + sockets + compact, drives one-line agg + byte-offset fix, network descriptions/WiFi/IP/down/ExtIP](#task-t9-round-6--instant-menu-popup-anim-snap-proximity-drag-by-text-fix-footer-build-line--manual-update-cpu-ph-colors--sockets--compact-drives-one-line-agg--byte-offset-fix-network-descriptionswifidownextip) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 17/17 | 55m | none |
| 03-12-2026 00:42:48 | [T8: Round 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â per-monitor snap, hover legend, drag-by-text, instant menu, CPU temps/sockets, network one-liners](#task-t8-round-5--per-monitor-snap-hover-legend-drag-by-text-instant-menu-cpu-tempssockets-network-one-liners) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 15/15 | 20m | none |
| 02-12-2026 23:25:51 | [T7: Round 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â icons in taskbar+exe, wifi icon, fonts, snap edges, graphs, tick-lists](#task-t7-round-4--icons-in-taskbar-exe-wifi-icon-fonts-snap-edges-graphs-tick-lists) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 12/12 | 10m | none |

> ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ **9 completed task(s)** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â [View completed tasks](#completed-tasks)
---
## Task T29: CPU optimization - remove per-pixel transparency (software rendering), event-driven footer, pause timers when minimized

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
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
- [x] T29.10 (user) close the running gadgets and deploy the new build to bin\ (running exes lock the files) — DONE 04:35: old exes backed up as <Name>.20261210_043*.old, framework-dependent publish (exe + GadgetCore.dll + deps + runtimeconfig) copied per gadget (.NET 8 Desktop Runtime 8.0.34 present), all 4 gadgets relaunched from bin\, screenshot-verified, steady-state CPU 2.8-5.6% of one core each
- [x] T29.11 (user decision) flashing "New version available (20261202_0809-sc)" line: latest GitHub release is OLDER than the local build, so CheckAsync offers it (by design "newer OR older") -> user chose 10-12-2026 04:38: LEAVE AS-IS (flasher keeps running); no code/release/stamp change

### Full Context Notes for AI Agents

> Repo: D:\Repos\gadgets (github.com/HectorBravo/gadgets), branch feat/ai-round-14 (AI branch from previous rounds; clean tree at start). Windows 11 Pro build 26300. No .sln - build each csproj.
> Key files: src\GadgetCore\GadgetWindow.cs (AllowsTransparency line 69, Background=Brushes.Transparent line 71, Opacity line 74, vt 1s footer timer lines 167-170, pt 2s snap timer lines 172-177, SetUpdateStatus lines 45-50, RefreshUpdateLineVisibility lines 197-236), src\GadgetCore\UpdateFlasher.cs (infinite color animation), src\GadgetCore\LineGraph.cs (OnRender allocates Pen/Brush/StreamGeometry/FormattedText; SetSeries -> InvalidateVisual), src\DigitalClock\MainWindow.cs (250ms timer lines 133-137), src\CpuMeter\MainWindow.cs:125-128, src\DrivesMeter\MainWindow.cs:130-133, src\NetworkMeter\MainWindow.cs:361-364 (1s timers), src\GadgetCore\Snap.cs (Publish writes %TEMP%\RustGadgets\<name>.rect; OtherRects treats >10s-old files as stale, line 179), src\GadgetCore\UpdateNotifier.cs (calls host.InvalidateUpdateLine() when _info changes - lines 41, 67; 30-min timer + 6s startup check).
> MenuStyle.cs:91 popups keep AllowsTransparency=True (transient, open only while menu shown) - leave as-is.
> Build: `dotnet build src\<Proj>\<Proj>.csproj -c Release`. Shipped exes live in bin\ and the USER'S gadgets are running from there - never kill user processes; for verification launch my own instance (env GADGET_TEST_XY="x,y" sets startup position), screenshot via GetWindowRect + CopyFromScreen into the session ai_artifacts folder, then kill ONLY my PID.
> Window.Opacity without AllowsTransparency: WPF applies uniform alpha via SetLayeredWindowAttributes (GPU-composited, no software-render mode). Verify visually + measure CPU after the change; if opacity misbehaves, revisit.
> Parallel task: DNS churn monitor background process PID 23260 writes c:\temp\ai_artifacts\20261210_041151_gadget-cpu-dns\dns_churn.txt after a 120s window - read it, report findings, and delete the session ai_artifacts folder at the end.

---

## Task T25: BSOD incident 2026-12-10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â root cause, machine made safe, driver hardened

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#da3633;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">hotfix</span>
- **Created**: 10-12-2026 00:30:00
- **Last Updated**: 10-12-2026 01:55:00
- **Time Spent**: 45m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [50ee973](https://github.com/HectorBravo/gadgets/commit/50ee973) (log), [e3dd05a](https://github.com/HectorBravo/gadgets/commit/e3dd05a) (hardening), [bf8bf7f](https://github.com/HectorBravo/gadgets/commit/bf8bf7f) (driver route removed)
- **Blockers**: none
- **Findings & Notes**:
  - **CRASH #1 (00:13, `121026-9437-01`) = MY DRIVER.** Bucket `AV_W_(null)_GadgetPerf!unknown_function`; trap shows `nt!IoCreateDeviceSecure+0x44: mov [r13],r10` writing through a wild pointer, called from `GadgetPerf+0x13ac`. Root cause: hand-rolled self-relative security descriptor used field order Owner/Group/**Sacl**/Dacl/Control instead of the documented `Revision, Sbz1, Control, Owner, Group, Dacl, Sacl` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ kernel read `Sacl = 0x8000` (past the 68-byte buffer) and dereferenced garbage. It fired at BOOT because I registered the service with **`start= auto`** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the aggravating decision, worse than the bug itself.
  - **CRASH #2 (00:31, `121026-17296-01`) and #3 (01:03, `121026-17078-01`) = NVIDIA GPU**: bucket `0x116_IMAGE_nvlddmkm.sys` (VIDEO_TDR_FAILURE, TDR recovery failed). **GadgetPerf was NOT loaded in the 01:03 session** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â proved with `lm m Gadget` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ empty module list inside that dump.
  - **Instability predates the driver entirely**: Kernel-Power 41 on 28-11 (x2), 29-11, 02-12, 05-12; the 05-12 dump (`120526-19765-01`) is also `VIDEO_TDR_FAILURE`. The driver first existed 06-12 01:22.
  - **My second mistake**: `SdTest.c` Gate 3 handed the descriptor to the kernel via `SetFileSecurityW` (ran 00:56, created `C:\temp\gp_sdtest.tmp`, process died 0xC0000005). Not the cause of crash #3 (proven above), but it contradicted "verify without loading" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â **gate deleted, exe and temp file removed.**
  - **Machine safety (verified live)**: service start type = **4 DISABLED**; binary renamed `GadgetPerf.sys.UNSAFE-DO-NOT-LOAD-20261210` (no boot path can load it); `driverquery` shows nothing Gadget-named loaded; test signing still ON (the watermark ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â removable with `bcdedit /set testsigning off`).
  - **Repo safety (verified)**: `Install-GadgetPerf.ps1` `start= auto` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ **`start= demand`**, copied into `bin\driver\` (the path the gadget INSTALL button resolves ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â it still held the auto-start version); both READMEs corrected, incident documented. An earlier attempt at that edit silently no-op'd (I called a non-existent tool name, `edit_files`) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â caught only by re-auditing with `Select-String`.
  - **Driver hardening (not loaded)**: SD built only from documented structures in `driver/GadgetPerfSd.h` with compile-time layout asserts (48-byte blob, SidStart at 36); `DriverEntry` pre-validates with `RtlValidSecurityDescriptor` and falls back to plain `IoCreateDevice`; RDMSR 0xE7/0xE8 gated on CPUID leaf 6 ECX bit 0 (ARAT); processor-group-correct affinity; guarded pool alloc.
  - **RESOLUTION (10-12 01:55, user chose "2 then 3")**: the kernel-driver route was removed from the product entirely. Machine: service deleted, `C:\Program Files\GadgetPerf` deleted, my signing cert removed from `LocalMachine\Root` + `TrustedPublisher` + `My`, `bcdedit /set testsigning off` (watermark gone at next boot). Repo: `driver/` deleted (`git rm`), `src/CpuMeter/GadgetPerfClient.cs`, `DriverStatusChecker.cs`, `DriverNotification.cs` deleted, guidance line + popup removed from `MainWindow.cs` (593ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢513 lines), driver-clock path removed from `Sampler.cs` (clocks now PDH ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ load-curve only), unused `Blinker.FlashForever/StopFlashing` deleted, `bin\driver\` staging removed, both READMEs rewritten. All 5 projects build 0 errors; shipped `bin\CpuMeter.exe` 650 KB (sha256 8BF3EB3EÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦), 8 s launch smoke passed. One locked `bin\CpuMeter.*.old` remains until the user closes the still-running old gadget image.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (10-12-2026 01:15:00) After two crashes, do you still want the APERF/MPERF driver? (1) keep, but only ever a `start= demand` build that passed every gate, started manually by you; (2) uninstall completely and keep estimated clocks; (3) drop the kernel route for another clock source.
- [ ] (10-12-2026 01:15:00) The NVIDIA TDRs (0x116 x2 today, plus 05-12) are unrelated to my code but will keep crashing the machine ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â want me to investigate them (clean driver install, temps, XMP/overclock, TDR delay)?

**Confirmed (user provided):**

- (10-12-2026 00:25:00) "install the system toolchains, I'll reboot later" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ installed; the reboot produced the crashes analysed above.

### Subtasks / Plan

- [x] Subtask 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Attribute the three 10-12 dumps (`!analyze -v`, buckets, `lm m Gadget`)
- [x] Subtask 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Make the machine boot-safe (service disabled, old .sys renamed)
- [x] Subtask 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Remove the auto-start landmine from both installer copies + both READMEs
- [x] Subtask 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Delete the kernel-facing SetFileSecurity gate and its artefacts
- [x] Subtask 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Rebuild the SD from documented structs + compile-time asserts + `RtlValidSecurityDescriptor` pre-validation + `IoCreateDevice` fallback
- [x] Subtask 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ~~Re-run user-mode gates + `/analyze`~~ MOOT: the driver was removed instead (user chose option 2)
- [x] Subtask 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ~~ABI audit vs `GadgetPerfClient.cs`~~ MOOT: the client was deleted
- [x] Subtask 8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â User decision taken (option 2 then 3): driver uninstalled, cert + test signing removed, code/docs purged, GPU TDR investigation delivered

### Full Context Notes for AI Agents

> Self-contained recovery source.

**Machine**: Windows 11 24H2 build 26100, i7-12700K (20 logical), NVIDIA GPU, VBS/Hyper-V on, Secure Boot off, **test signing ON**. Shell elevated. Power plan never-sleep (so idle sleep can't kill a running debugger).

**Evidence** (scratch `%TEMP%\ai_artifacts\20261210_003000_driver-bsod-investigation\`): `kd_dec10.txt` (crash #1 GadgetPerf AV in IoCreateDeviceSecure), `kd_0103.txt` (crash #3 = 0x116 nvlddmkm), `kd_mods2.txt` (proof `lm m Gadget` is empty in crash #3), `kd_120526-19765-01.txt` (05-12 also 0x116), `disasm.txt`, `headers.txt`.

**kd invocation that works** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â symbols take 30-40 s, so launch with `Start-Process` + output redirects and poll (a foreground call dies at the 30 s tool timeout); feed commands through `-cf <file>` because inline `-c "!analyze -v; q"` quoting gets mangled:
`kd -z "C:\Windows\Minidump\<name>.dmp" -y "srv*C:\Temp\sym*https://msdl.microsoft.com/download/symbols" -cf cmds.txt`

**Compiler invocation that works** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â write a .bat and run it with `cmd /c`; never inline PowerShell (quote mangling):
`cl /c /Zl /Gs /Oxs /W4 GadgetPerf.c /I"C:\Program Files (x86)\Windows Kits\10\Include\10.0.26100.0\km" /I"...\km\crt" /I"...\shared" /D_AMD64_=1 /DAMD64 /DWINNT=1 /Fo:out.obj`
Test exe: `cl /nologo /W4 SdTest.c /link advapi32.lib /OUT:sdtest.exe` (never put the .lib before `/link`).

**Code state**: `driver/GadgetPerf.c` (rewritten), `driver/GadgetPerfSd.h` (new), `driver/SdTest.c` (Gate 3 removed) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â driver compiles; the test needs `ConvertSecurityDescriptor` resolved dynamically (absent from the import lib).

**NEVER repeat**: (1) hand-written SD bytes with guessed field order; (2) `start= auto` for anything I ship; (3) passing an unproven structure to a kernel entry point (SetFileSecurity, IoCreateDeviceSecure, ...) as a "safe test" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the kernel is not a harness; (4) assuming an edit applied ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â always re-audit with `Select-String`, and never call a tool name that is not in my toolset (a silently-ignored `edit_files` call left the auto-start landmine in place for a whole turn).

**If the user declines the driver**: `sc stop GadgetPerf` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `sc delete GadgetPerf` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ delete `C:\Program Files\GadgetPerf` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ optionally `bcdedit /set testsigning off` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ in `src/CpuMeter/` drop `GadgetPerfClient` usage (stay on PDH/heuristic), remove the guidance line + notification, delete the installer and the driver doc sections.




## Task T24: Round 22 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â real flag image + Google Maps link; bestia_full route-fingerprint fix; driver popup rework

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 06-12-2026 03:29:02
- **Last Updated**: 06-12-2026 04:00:00
- **Time Spent**: 30m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: none (driver activation still needs the user's reboot)
- **Findings & Notes**:
  - **net-a (real flag + maps link)**: regional-indicator emoji replaced with REAL flag PNGs ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â 195 flagcdn.com w40 images (~54 KB) in `src\NetworkMeter\Flags\`, embedded via `<EmbeddedResource>` (NOT `<Resource>` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â WPF Resource items pack into `.g.resources` and are NOT enumerable as manifest resources; that was the bug that made flags render Collapsed). Resource names are FULL PATHS (`RootNS.Flags.es.png`) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ code = segment after the LAST dot. `Flags.cs` builds a frozen BitmapImage cache on first use; GBÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢gb-eng, unknownÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢UN flag. Country line: white "Country " label + 20ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â13 flag Image + orange country name; whole line clickable (`Tag="clickable"`) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `https://www.google.com/maps/place/<country>` in the default browser. `ExternalIp.CountryWithFlag`/`FlagEmoji` removed; new `CountryCode` property.
  - **net-c (bestia_full root cause)**: live probe ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â toggling bestiaÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢bestia_full produces NO OperationalStatus transition (both tunnels stay Up); what changes is the DEFAULT-ROUTE table (bestia_full gets Nexthop 0.0.0.0). New `DefaultRouteFingerprint()` in Network MainWindow runs `route.exe print` (read-only, no elevation), fingerprints the 0.0.0.0/0 rows; a change triggers the same forced re-fetch + (+3/+8/+20 s) schedule as a link transition. NOTE: the BCL has NO IsDefaultRoute/NextHop on GatewayIPAddressInformation ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â that compile error is why route.exe is used.
  - **cpu-b**: `DriverNotification.Show` auto-popup REMOVED from `CheckDriverStatus` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the flashing line is the only automatic affordance (user request).
  - **cpu-c**: new `Blinker.FlashForever`/`StopFlashing` (RepeatBehavior.Forever, 0.36 s half-cycle); guidance line flashes indefinitely; `StopFlashing` + Collapsed when DriverStatus.Ok.
  - **cpu-d**: line text now "Activate real clock metering ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â click for detailsÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦"; click opens the reworked popup: explains APERF/MPERF = CoreTemp method, ONE **INSTALL** button runs `Install-GadgetPerf.ps1` elevated (it already does cert+build+sign+testsigning+service in one click); when testsigning=ON the popup offers **REBOOT** (`shutdown /r /t 5`); no auto-dismiss (user opened it on purpose). Gadget keeps fallback clocks meanwhile.
  - **git-lfs**: repo `.gitattributes` already had `*.png filter=lfs diff=lfs merge=lfs -text`; `git lfs install --local` run (v3.8.1) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the 195 flag PNGs commit as LFS pointers automatically (user requirement).
  - **Editor gotcha (again)**: `editor` insert_line JOINED line 44/45 (last string literal lost) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â had to repair via ReadAllLines/WriteAllLines; verify after multi-chunk writes.
  - Render-verified: flag VISIBLE 20ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â13 next to "Spain", orange value; CPU guidance line shows "Activate real clock metering ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â installed, a REBOOT is required (click for details)".
  - Live probes: exit IP 176.86.74.66 = Spain (bestia_full IS routing now); ip-api/ipify/ifconfig all agree; the ExternalIp fetch path works (probe2/probe3).

### Subtasks / Plan

- [x] 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Embed 195 flag PNGs (flagcdn w40) + Flags.cs lookup (EmbeddedResource, full-path key parsing).
- [x] 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Country line: flag image + orange clickable Google Maps link.
- [x] 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â bestia_full: default-route fingerprint ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ forced ext-IP re-fetch + retry schedule.
- [x] 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU: remove auto notification; guidance line flashes forever; "Activate real clock metering" text.
- [x] 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU: one-click INSTALL popup (reboot button when testsigning on).
- [x] 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build 0 errors ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â5, render-verified (flag + line), publish FD + swap bin + smoke.
- [ ] 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â User reboot ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ driver RUNNING ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ verify true per-core clocks vs CoreTemp.

### Full Context Notes for AI Agents

> Round 22. Flags: `src\NetworkMeter\Flags.cs` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â csproj MUST use `<EmbeddedResource Include="Flags\**\*.png" />` (Resource packs into .g.resources, invisible to GetManifestResourceNames); resource name = `HectorBravo.Gadgets.NetworkMeter.Flags.<code>.png`; code = substring after LAST '.'; gb-engÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ENG mapping; GB falls back to ENG then UN. Country line fields: `_countryLine` (Tag=clickable, MouseLeftButtonUpÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢OpenCountryMaps), `_countryFlag` (Image 20ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â13), `_countryVal` (orange Run); rebuild trigger = country OR code change; `_prevCountryCode` reset with `_prevCountry` when ShowExtIP off. Route fingerprint: `DefaultRouteFingerprint()` static in Network MainWindow ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â route.exe print, lines starting "0.0.0.0 ", cols[2] joined with ';'; compared against `_prevDefaultRoutes` (first non-empty baseline skipped; emptyÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢skip). Blinker.FlashForever/StopFlashing in GadgetCore. CpuMeter: CheckDriverStatus no longer calls DriverNotification (only line repaint on state change); DriverLineClicked ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ DriverNotification.Show popup (INSTALL elevated powershell -File installer; REBOOT shutdown /r /t 5; no timer). Install-GadgetPerf.ps1 unchanged (one-click: cert+build+sign+testsigning+sc create). LFS: .gitattributes `*.png` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ lfs; hooks installed via `git lfs install --local`. After user reboot: `sc query GadgetPerf` = RUNNING, guidance line auto-hides (30 s re-check), clocks match CoreTemp. Dual-Xeon Ark values still pending from user.

---
## Task T23: Round 21 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Last Change blink on start, country flag emoji, driver guidance + notification, docs

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 06-12-2026 01:45:00
- **Last Updated**: 06-12-2026 02:05:00
- **Time Spent**: 25m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: none (driver activation needs the user's next reboot)
- **Findings & Notes**:
  - **net-a (Last Change blink)**: the line only flashed on a stamp CHANGE after the first (`_prevLastChange != null` guard) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â on gadget start the first stamp arrived silently. Fixed: flash when `_prevLastChange != null || lc != null` (first stamp included), matching the IP/country behaviour.
  - **net-b (flag emoji)**: `ExternalIp` now also requests `countryCode` from ip-api.com and exposes `CountryWithFlag` ("United Arab Emirates ÃƒÆ’Ã‚Â°Ãƒâ€¦Ã‚Â¸ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡Ãƒâ€šÃ‚Â¦ÃƒÆ’Ã‚Â°Ãƒâ€¦Ã‚Â¸ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡Ãƒâ€šÃ‚Âª") ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â regional-indicator symbols U+1F1E6+ from the alpha-2 code. Render-verified live (UAE flag shown). BUG found+fixed on the way: the nested `\"...\"` in the child PowerShell `-Command` broke the Windows command-line parser (quote terminated the token early ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `ExpressionsMustBeFirstInPipeline`); replaced with `Write-Output ($j.country + '|' + $j.countryCode)` (single quotes only).
  - **cpu-a (driver guidance)**: user reports "no new service visible" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the service IS registered (`sc query GadgetPerf` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ KERNEL_DRIVER AUTO_START, STOPPED, exit 577 = signature rejected until the reboot activates test-signing; testsigning=Yes confirmed, last boot 05-12 20:20 predates the install). Added: `DriverStatusChecker.cs` (device probe via CreateFileW, service lookup via registry, `bcdedit /enum` test-signing read, installer lookup next-to-exeÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢repo, `RunElevated`), a blinking orange guidance line under the model name in CpuMeter (30 s re-check; click runs the elevated fix), and `DriverNotification.cs` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â a one-time 20 s auto-dismissing window next to the gadget with INSTALL / ENABLE / Dismiss buttons. Render-verified: line shows "GadgetPerf installed ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â a REBOOT is requiredÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦".
  - **docs**: root README (driver section + layout), `src/CpuMeter/README.md` (rewritten: clock source priority, guidance line, driver install), `src/NetworkMeter/README.md` (rewritten: flag, Last Change, filter, aggregate rules), NEW `driver/README.md` (interface, manual build, install/uninstall, limitations incl. the testsigning answer). Driver files staged to `bin\driver\` so the published gadget finds the installer next to the exe.
  - **testsigning question (answered to user)**: YES ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â with test signing OFF the self-signed driver cannot load, so true APERF/MPERF clocks are lost (gadget silently falls back to PDH/heuristic). Options: keep testsigning on (desktop watermark), or an EV cert + Microsoft attestation signing (paid pipeline).
  - All 5 build 0 errors; CpuMeter (673 KB) + NetworkMeter (682 KB) published + swapped into `bin\` (SHA-match); 8 s smoke 2/2 (own PIDs).

### Subtasks / Plan

- [x] 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Last Change blinks on the first stamp (gadget start).
- [x] 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Country flag emoji (+ countryCode fetch; PS quoting bug fixed).
- [x] 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DriverStatusChecker + guidance line + one-time notification window.
- [x] 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Docs: root README, CpuMeter README, NetworkMeter README, driver/README.md.
- [x] 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Stage driver files in bin\driver\ (installer discoverable next to exe).
- [x] 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build/publish/swap/smoke (2/2 alive) + render verification.
- [ ] 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â User reboot ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ driver RUNNING ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ verify true per-core clocks vs CoreTemp.

### Full Context Notes for AI Agents

Round 21. Key files: `src\NetworkMeter\ExternalIp.cs` (CountryWithFlag + FlagEmoji; FetchCountryBlocking returns (name, code) parsed from `name|code`; the child PS command MUST avoid nested double quotes ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â use Write-Output with single-quoted separators), `src\NetworkMeter\MainWindow.cs` (blink condition `lc != _prevLastChange` + `(_prevLastChange != null || lc != null)`; country line uses CountryWithFlag), `src\CpuMeter\DriverStatusChecker.cs` (Check/TestSigningEnabled/FindInstaller/RunElevated), `src\CpuMeter\DriverNotification.cs` (declare `Window? win`/`DispatcherTimer? timer` BEFORE the button lambdas ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â C# definite-assignment), `src\CpuMeter\MainWindow.cs` (CheckDriverStatus every 30 s in Refresh; ApplyDriverLine; DriverLineClicked). Driver facts unchanged from T22: IOCTL 0x222080, `\\.\GadgetPerf`, cert thumbprint 8FFB4748722F8A3337A035437D38391FF4F1B2E8. After the user reboots: `sc query GadgetPerf` = RUNNING, gadget guidance line disappears automatically (30 s re-check), per-core MHz should match CoreTemp.

---
## Task T22: Round 20 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â signed APERF/MPERF kernel driver + GadgetPerfClient; ext-IP delayed re-fetch; single-interface aggregate rule

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 06-12-2026 01:11:00
- **Last Updated**: 06-12-2026 01:25:00
- **Time Spent**: 15m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: none (driver activation needs the user's next reboot)
- **Findings & Notes**:
  - **cpu-a (driver BUILT + INSTALLED)**: `driver\GadgetPerf.c` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â WDM driver, one control device `\\.\GadgetPerf` (symbolic link `\GLOBAL??\GadgetPerf`), IOCTL_GADGET_PERF_CLOCKS = CTL_CODE(FILE_DEVICE_UNKNOWN, 0x820, METHOD_BUFFERED, FILE_ANY_ACCESS) = 0x222080, returns {CpuCount, Reserved, Tsc, Cpus[512]ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â{Aperf,Mperf}} (16-byte header). MSRs read by pinning to each logical CPU (KeSetSystemAffinityThreadEx). Device SD built manually (self-relative, GENERIC_READÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Everyone) and applied via IoCreateDeviceSecure resolved through MmGetSystemRoutineAddress (it is exported by ntoskrnl.exe ordinal 346 but MISSING from the WDK import libs ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â dumpbin-verified). Compiled with VS 2022 BuildTools cl 19.44 + WDK 10.0.26100.0 km headers/libs (cl /Zl /Gs /Oxs; link /DRIVER /SUBSYSTEM:NATIVE /NODEFAULTLIB ntoskrnl.lib hal.lib). Signed with self-signed cert 'CN=GadgetPerf Test Signing' (thumbprint 8FFB4748722F8A3337A035437D38391FF4F1B2E8, LocalMachine\My, trusted in Root+TrustedPublisher), signtool verified. `bcdedit /set testsigning on` CONFIRMED (enum shows "testsigning Yes"). Service 'GadgetPerf' type=kernel start=auto binPath=C:\Program Files\GadgetPerf\GadgetPerf.sys registered; currently STOPPED (error 577) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â loads after the user reboots. Repro script: `driver\Install-GadgetPerf.ps1` (elevated; builds/signs/installs idempotently).
  - **Gadget side**: new `src\CpuMeter\GadgetPerfClient.cs` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CreateFileW read-only open (retry ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤30 s, give up after 20 consecutive failures), DeviceIoControl buffered 8208-byte out buffer, TSC rate calibrated from ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂTsc/ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚Âwall between calls (0.5ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ20 GHz sanity band), per-CPU MHz = ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂAPERF/ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂMPERF ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â TscMhz (clamped 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ20000; ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂMPERF=0 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ parked ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 0). Sampler.Sample(): `RefreshDriverClocks` runs first; when the driver answers, `_driverActive=true` and BOTH the load-curve heuristic AND PDH are skipped; otherwise existing fallbacks run unchanged. Pre-reboot the gadget behaves exactly as r18 (verified: 8 s smoke alive).
  - **net-c (bestia ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ bestia_full)**: besides the r19 all-adapter transition trigger + 5-min poll, link transitions now schedule DELAYED re-fetches at +3 s, +8 s, +20 s (restart on every new transition) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â a tunnel switch takes seconds to settle routes/DNS, so an immediate fetch can still observe the old exit. NOTE for the user: if bestia_full is split-tunnel the external IP legitimately never changes; the gadget now catches every real change.
  - **Single-interface aggregate rule (user request)**: network `_aggSection.Visibility = samples.Count > 1 || !showGraphs`; drives `showAgg = shown.Count > 1 || !Cfg.Data.ShowPerDriveGraph` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â with one interface/drive and individual graphs hidden, the aggregate row+graph now stays visible so there is always a graph.
  - All 5 projects build 0 errors; CpuMeter (665 KB), NetworkMeter (682 KB), DrivesMeter (333 KB) published FD + swapped into `bin\` (SHA256-match; timestamped `.20261206_012327.old` backups remain until the user closes the running gadgets); 8 s launch-survive smoke 3/3 (own PIDs only).

### Subtasks / Plan

- [x] 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Driver source review/fix (pool type, DriverUnload, SD, dynamic IoCreateDeviceSecure).
- [x] 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Compile + link + sign + verify (cl/link/signtool from BuildTools+WDK).
- [x] 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â testsigning on + service registered; Install-GadgetPerf.ps1 added to repo.
- [x] 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetPerfClient.cs + Sampler integration (driver > PDH > heuristic).
- [x] 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Ext-IP delayed re-fetch (+3/+8/+20 s) after link transitions.
- [x] 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Single-interface aggregate visibility rule (network + drives).
- [x] 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build/publish/swap/smoke (3/3 alive).
- [ ] 8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â User reboot ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ driver loads ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ verify true per-core clocks vs CoreTemp.

### Full Context Notes for AI Agents

Round 20. Driver facts: IOCTL 0x222080; out struct = u32 CpuCount, u32 Reserved, u64 Tsc @8, then 16-byte {Aperf,Mperf} pairs indexed by logical processor; device name `\\.\GadgetPerf` (GLOBAL?? link). Client: `src\CpuMeter\GadgetPerfClient.cs` (TryRead returns false until TSC calibrated ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â needs ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥2 reads ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥0.5 s apart; then ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥300 ms between deltas). Sampler hook: `RefreshDriverClocks(now)` at the top of the clock pipeline in Sample(); `_driverActive` gates `RefreshClocks`/`RefreshTrueClocks`. Network retry schedule: `_extIpRetryAt`/`_extIpRetryStep`/`ExtIpRetryDelaySec={3,8,20}` in MainWindow.Refresh(). Aggregate rules: network MainWindow L~460, drives MainWindow L~201. Cert thumbprint 8FFB4748722F8A3337A035437D38391FF4F1B2E8 (LocalMachine\My); uninstall = `sc.exe delete GadgetPerf` + `bcdedit /set testsigning off` + reboot. Dual-Xeon Ark values still pending from user. After the user reboots: check `sc query GadgetPerf` = RUNNING, then compare gadget per-core MHz against CoreTemp (they should now match ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â same MSR source).

---
## Task T21: Round 19 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ext-IP Last Change line, all-adapter link tracking, 5-min poll, Last test label, filter labels un-inverted; CPU signed driver requested

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 06-12-2026 00:25:00
- **Last Updated**: 06-12-2026 00:37:00
- **Time Spent**: 12m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: cpu-a ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â WDK/VS Build Tools install + test-signing reboot needs user approval (question asked 06-12-2026 00:40, timed out unanswered; NOTHING installed)
- **Findings & Notes**:
  - **net-a**: `ExternalIp.LastChange` stamped on every DIFFERENT valid IPv4 (first fetch included; failed fetch is not a change). New "Last Change dd MMM yyyy HH:mm:ss" line (month title-cased ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "06 Dic 2026 00:24:36") under the Country line, blinks on update, hidden with ShowExtIP.
  - **net-b**: speed-test label "Last" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Last test".
  - **net-c (bestia bug root cause)**: r18 tracked link transitions only over `samples` = SELECTED interfaces; bestia_full (WireGuard) not in the saved selection ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ its up/down was never seen ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ no forced re-fetch. FIXED: track ALL adapters via GetAllNetworkInterfaces each tick (loopback excluded); an adapter that VANISHES while up (transient Wintun) counts as down ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ forced re-fetch. PLUS a 5-minute periodic forced re-fetch (silent re-routes). NOTE from live probe: adapter "bestia" currently has ONLY LAN routes (192.168.1.0/24, 10.20.10.0/24 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â no 0.0.0.0/0) and the current exit IP is UAE (176.205.225.195); if the user's bestia_full profile is split-tunnel, the external IP legitimately won't change when it toggles ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the gadget now detects every real change either way.
  - **net-d / drives-a**: filter labels were state-inverted. Now: filter OFF ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Filter low traffic" (offers the action), filter ON ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "No low-traffic filter". Same convention both gadgets.
  - **cpu-a (signed driver)**: user approved building the APERF/MPERF kernel driver. Env probe: admin=True, SecureBoot=False (test-signing viable), winget v1.30.310 present, but NO Visual Studio / WDK installed ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ toolchain install (~several GB) + `bcdedit /set testsigning on` + reboot needed ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â asked user for approval before installing (host rule: never install without explicit approval).
  - Verified in renders (shots19): Last Change line, "Last test", both filter labels correct. NetworkMeter 662 KB sha E6D456D2, DrivesMeter 325 KB sha AD5F84FA swapped into `bin\` (SHA-match), 8 s smoke 2/2 (own PIDs). CpuMeter/DigitalClock untouched this round.

### Subtasks / Plan

- [x] 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ExternalIp.LastChange + "Last Change" line.
- [x] 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â "Last test" label.
- [x] 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â All-adapter transition tracking (vanished = down) + 5-min forced poll.
- [x] 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Un-invert filter labels (network + drives).
- [x] 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build/render/publish/smoke for NetworkMeter + DrivesMeter.
- [ ] 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU signed APERF/MPERF driver: awaiting user approval for VS Build Tools + WDK install and test-signing reboot.

### Full Context Notes for AI Agents

Round 19. Key files: `src\NetworkMeter\ExternalIp.cs` (LastChange stamped in Enqueue loop under lock), `src\NetworkMeter\MainWindow.cs` (_lastChangeLine/_lastChangeVal fields + FmtLastChange helper; allNow dictionary built from GetAllNetworkInterfaces in Refresh(); _lastExtIpPoll + ExtIpPollInterval=5min; FilterTxt swapped), `src\DrivesMeter\MainWindow.cs` (FilterTxt swapped L86-89). Driver plan when approved: winget VS 2022 BuildTools (C++ workload) + WDK; KMDF or legacy WDM driver reading IA32_APERF (0xE8)/IA32_MPERF (0xE7) per logical CPU via KeSetSystemAffinityThread or per-processor DPC, exposed through a control device (DeviceIoControl) returning per-CPU {aperf, mperf, tsc} deltas; gadget computes MHz = ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂAPERF/ÃƒÆ’Ã…Â½ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂMPERF ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â TSC-rate; sign with a self-signed cert (New-SelfSignedCertificate, code-signing EKU), trust it in LocalMachine root+trusted publishers, `bcdedit /set testsigning on`, reboot, install driver as auto-start service (sc create) so the non-elevated gadget can open it. CoreTemp proves MSR reads work on this VBS box. KnownFrequencies Ark table stays for rated base/turbo (12700K P 3600/4900, E 2700/3600); dual-Xeon values still pending from user.

---

## Task T20: Round 18 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ext-IP "No connection" + link-transition refresh; drives gap; CPU bar split + honest clocks

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 05-12-2026 23:55:00
- **Last Updated**: 05-12-2026 24:05:00
- **Time Spent**: 10m
- **Branch**: [`feat/ai-round-14`](https://github.com/hectorbravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: none
- **Findings & Notes**:
  - **Virtual/real adapter detection (question answered)**: `NetworkSampler.IsVirtual()` classifies by (1) `NetworkInterfaceType` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Tunnel = VPN (WireGuard/Tailscale/NordLynx/OpenVPN/TAP verified on this box), Loopback; (2) name/description keywords ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â VMware, Virtual, TAP, Bluetooth, Wi-Fi Direct, etc. **VMware VMnet adapters ARE virtual** (host software switch, not a physical NIC) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â excluded from the aggregate; the user asked whether they should be: they should NOT be counted as physical, but the user can still select them per-interface. The aggregate sums physical-only (Ethernet/Wireless80211 without virtual keywords).
  - **net-b**: `ExternalIp.Display` prints "No connection" on fetch failure (was "n/a"); `RefreshForced()` re-fetches even mid-flight (pending flag, loop-after-complete); MainWindow tracks `_prevLink` per interface and calls `RefreshForced()` on any upÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã‚Âdown transition (VPN connect/drop changes the external IP).
  - **drives-a**: rate icon cells now carry `Margin(8,0,3,0)` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the visible "KB/s ÃƒÆ’Ã‚Â¢Ãƒâ€šÃ‚ÂÃƒâ€šÃ‚Â£ ÃƒÆ’Ã‚Â¢Ãƒâ€šÃ‚ÂÃƒâ€šÃ‚Â£ ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼" gap matching the network meter.
  - **cpu-a**: thread rows show NO clock number and NO clock bar (`Kind == Thread` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `mhz.Text = ""`, `cfrac = 0`); physical rows keep them.
  - **cpu-b**: three root causes fixed: (1) parked logicals (busyDelta ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤ 0) now report 0% instead of freezing the last %; (2) idle clock floor 800/600 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 40 MHz (CoreTemp shows tens of MHz on idle/parked, even <100 MHz here and single digits on the Xeon); (3) stale-clock bugs ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â PDH nominal detection made STICKY (`_pdhNominal` never applies PDH again once proven nominal under VBS) + `_pdhApplied` wipe + removed the 500 ms clock throttle so clock always matches the current tick's load (render forensics showed a 0%-row with 2757 MHz from a skipped update).
  - **cpu-c**: bar split changed 3/4+1/4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ **2/3 + 1/3** (`2*`/`1*` star columns) with a 2px gap between the bars (both bars have Margin 2 left/right).
  - **cpu-d (kernel driver)**: answered ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â a signed kernel driver CAN read APERF/MPERF MSRs (the CoreTemp method) but requires: test-signing enabled (reboot, `bcdedit /set testsigning on`) OR a purchased EV cert + attestation-signing pipeline; admin to load; C code compiled via WDK. Not shipped because it needs user decisions + admin; offered as a next step.
  - Renders verified (`shots18c`): CPU rows consistent (idle ~648/1023/1255, busy 3255, 0% rows low), threads no clock; drives gap visible.
  - Published FD exes swapped into `bin\` (SHA256-match: CpuMeter 650 KB 1B43BDBD, NetworkMeter 662 KB A839386F, DrivesMeter 325 KB 58965787, DigitalClock 321 KB 97E82252); 8 s launch-survive smoke 4/4 (own PIDs only).

### Subtasks / Plan

- [x] 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Answer: how virtual/real is detected; VMware = virtual (already excluded).
- [x] 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ExternalIp: "No connection" + RefreshForced; MainWindow link-transition tracking.
- [x] 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives: icon gap margin.
- [x] 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU: 2/3+1/3 bars + gap; thread clocks removed.
- [x] 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU: parked=0%, 40 MHz floor, sticky nominal, no throttle.
- [x] 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Answer kernel-driver question.
- [x] 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build + render verify + publish/swap + smoke.
- [x] 8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Log + commit/push.

### Full Context Notes for AI Agents

Round 18. Same repo layout as T19 notes. Key facts: `ExternalIp` Display/Country now map "n/a" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "No connection"/"ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â"; forced refresh uses a `_forced` flag + loop. CPU sampler: `_pdhNominal` sticky; `pcts[i]=0` when busyDeltaÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤0; `RefreshClocks` no throttle (id=40 floor, sqrt climb); MainWindow thread rows blank. Bar columns `2*`/`1*`. The dual-Xeon rated frequencies still await the exact model from the user. If the user wants true APERF/MPERF, the next step is a test-signed kernel driver (needs user approval + admin + WDK).

## Task T19: Round 17 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â network aggregate excludes virtual/VPN adapters, low-traffic filter redesign, per-graph maxima, SPD prefix, clock title/date/seconds, CPU true-clock fix

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 13:04:08
- **Last Updated**: 05-12-2026 13:12:32
- **Time Spent**: 8m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [b696323](https://github.com/HectorBravo/gadgets/commit/b696323) (code), [b5f2487](https://github.com/HectorBravo/gadgets/commit/b5f2487) (plan log)
- **Blockers**: none
- **Findings & Notes**:
  - User re-flagged several r16 items because their gadgets were still the 07:21 (r15) build ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â r16 (per-socket CPU header colours, 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo clock scale, 10 s graph gridlines, orange affordances, instant registry name) stays as-is and must be re-published; they must relaunch from `bin\`.
  - **CPU true-clock root causes (live-probed this box)**: (1) PDH instance names come back as `"0,16"` WITHOUT parentheses here, and the r16 parser skipped every non-`(` name ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `_freqPdh` empty ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ the crude load heuristic always ran (over-reports idle clocks vs CoreTemp). (2) This box runs **VBS/Hyper-V** (`HypervisorPresent=True`): PDH `Processor Frequency` then returns a CONSTANT nominal 3600 MHz for every logical CPU, and `% of Maximum Frequency` shows physically impossible values under load ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ under VBS no user-mode per-logical frequency source is trustworthy; CPUID leaf 0x16 is masked by the hypervisor and cannot be emitted from managed code; the only direct source is a signed kernel driver reading APERF/MPERF (out of scope). Fix: parse both instance formats, detect the constant/nominal case, and fall back to an improved load-curve heuristic (idle ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€¹Ã¢â‚¬Â  800/600 MHz floor ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ class turbo under load) that matches CoreTemp idle behaviour.
  - **cpu-f**: registry `~MHz` = 3610 uniform across all 20 logicals (P and E alike ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â registry cannot split classes). Ark table entry for the 12700K corrected to P 3600/4900, E 2700/3600 (r16 had P 3700 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â wrong vs Ark). Dual-Xeon rated values need the exact model (user to confirm / run the gadget and read the P Base line).
  - Network virtual-adadapter classification probed live: WireGuard/Tailscale/NordLynx/OpenVPN/TAP = `NetworkInterfaceType.Tunnel` (53); VMware VMnet + Bluetooth = `Ethernet` type but virtual by name/description; Wi-Fi Direct = `Wireless80211` but virtual. Aggregate counts ONLY physical (Ethernet/Wireless80211 without virtual keywords) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the speed-test double-count is gone.
  - Low-traffic filter redesign (user rule): an interface/drive is SHOWN iff ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥2 different seconds inside the selected history window exceed 2 KB/s max transfer; hidden otherwise; at start (no history) hidden until the rule is met. Replaces the r14 2-min hysteresis. Same rule in Drives + its own orange toggle line + options checkbox.
  - Clock date: the SAVED setting carried the pre-r17 `Weekday=None`, so the new default never applied ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â added a one-time `WeekdayMigrated` upgrade to Before (an explicit later "Hidden" choice sticks).
  - Verified in renders (`shots17`/`shots17b`): clock title + "Sat, 5 December, 2026" + same-size non-bold seconds; network SPD line, two orange toggle lines, orange ext-IP, per-graph maxima (292,188 vs 2,842 KB/s), aggregate physical-only; drives two toggle lines + per-drive maxima; CPU orange CPU0 header, Ark P 3.60/4.90 E 2.70/3.60, wider bars + right-aligned MHz, 10 s gridlines.
  - All 5 projects build 0 errors; FD single-file exes published 13:11 and swapped into `bin\` via rename trick (SHA256-match: CpuMeter 650 KB, NetworkMeter 662 KB, DrivesMeter 325 KB, DigitalClock 321 KB); 8 s launch-survive smoke 4/4 (own PIDs only). `*.old.exe` files linger until the user restarts their running gadgets ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â harmless.

### Subtasks / Plan

- [x] 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network Sampler: `Virtual` flag on IfSample + IsVirtual classification (type + name/desc keywords); aggregate rings sum physical-only.
- [x] 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network Sampler/MainWindow: window-based `MeetsTrafficThreshold` (ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥2 s > 2 KB/s in the history window); toggles split into two lines.
- [x] 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network MainWindow: per-graph own maximum (drop shared FixedMax); `SPD ` prefix on the speed-test rates line; ext-IP link orange.
- [x] 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives: `FilterLowTraffic` setting + Sampler threshold method + toggle line after the graphs toggle + options checkbox; per-drive graphs keep own maxima.
- [x] 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DigitalClock: title header line; date `Sun, 5 December, 2026` (short weekday + comma, default Before + one-time migration); seconds same size as HH:MM, non-bold.
- [x] 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU Sampler: fix PDH instance parsing + VBS constant detection + load-curve heuristic; Ark 12700K 3600/4900/2700/3600.
- [x] 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU MainWindow: wider core bars (slimmer idx/mhz/pct columns, MHz right-aligned against %).
- [x] 8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build all 5 + render-harness verification screenshots.
- [x] 9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Publish FD exes to `bin\` (rename trick) + smoke test + log finalisation + commit/push.

### Full Context Notes for AI Agents

Round 17. Same repo layout as T16/T18 notes. Key probes this session: PDH `Processor Information` category resolves by ENGLISH name on this Spanish box via .NET `PerformanceCounterCategory`, but instance names lack parentheses (`"0,16"`); `Processor Frequency` constant 3600 under VBS; interface list shows Tunnels (type 53) for WireGuard/Tailscale/NordLynx/OpenVPN/TAP, VMware/Bluetooth as Ethernet-type virtuals, Wi-Fi Direct as Wireless-type virtual. Drives filter mirrors network (2 KB/s, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥2 s in window). DigitalClock date arrays live in MainWindow (Months/Weekdays); `WeekdayPos` enum in Settings (default was None ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ change to Before). CPU row grid columns in RebuildSections: idx 28 | 3* | 1* | mhz 36 | pct 32 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ widen.

---

## Task T18: Round 16 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU per-socket header colours + PDH true clocks + Ark rated base/turbo (12700K) + 3:1 load/clock bars + 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo scale + instant registry name; graphs 10s time-gridlines; orange clickable affordances everywhere

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 08:00:00
- **Last Updated**: 05-12-2026 10:55:00
- **Time Spent**: 60m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: none
- **Findings & Notes**:
  - Session resumed after context exhaustion mid-way through the orange-clickable-affordance step; r16 CPU edits (socket colours, PDH clocks, Ark table, bar split, 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo) were already in the working tree but DID NOT COMPILE ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â two errors found and fixed here: `Theme.Hex` returns `Color` (added public `Theme.FrozenBrush(string)` and switched `SocketPalette` to it) and the interrupted CPUID DynamicMethod emitted the nonexistent `OpCodes.Cpuid` (removed the whole CPUID path ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â it cannot be emitted from managed code and Hyper-V/VBS masks leaf 0x16 anyway; the Ark `KnownFrequencies` table stays as the sole rated source, 12700K entry P 3700/4900, E 2700/3600).
  - Orange affordances (r16 global-c) applied to: footer ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ (GadgetWindow), network ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ refresh + "Run test" + "Web test" + StyleToggle (graphs/low-traffic toggles), drives "Show/Hide individual graphs", clock "Sync time". Value text stays light blue; only clickable things are orange (#e0a030).
  - Verified in renders (`vis\shots16`): CPU0 header orange, P/E Base+Turbo Ark lines, P CLK Avg 2832 MHz (PDH true), 3:1 load/clock bars, 10 s vertical gridlines in all graphs; network/drives/clock orange links + footer build/update line.
  - All 5 projects build 0 errors; FD single-file exes published 10:50 and swapped into `bin\` via rename trick (old instances held the locks): CpuMeter 646 KB, DrivesMeter 325 KB, NetworkMeter 662 KB, DigitalClock 321 KB; 8 s launch-survive smoke 4/4 (own PIDs only). `*.old.exe` files linger until the user restarts their running gadgets ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â harmless.
  - User's currently-running gadgets are still the 07:21 build ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â they must relaunch from `bin\` to get r16.

### Subtasks / Plan

- [x] Subtask 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Fix r16 build errors (FrozenBrush for SocketPalette; remove un-emittable CPUID DynamicMethod).
- [x] Subtask 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Orange clickable affordances: footer ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³, network refresh/Run test/Web test/toggles, drives graphs toggle, clock Sync time.
- [x] Subtask 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Rebuild all 5 projects (0 errors).
- [x] Subtask 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Render-harness verification of r16 CPU + network + drives + clock layouts.
- [x] Subtask 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Publish FD exes + swap into `bin\` (rename trick) + smoke 4/4.
- [x] Subtask 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Task log T18 entry + summary row.
- [x] Subtask 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Commit + push.

---

## Task T17: Round 15 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â dual/multi-CPU socket split (RelationProcessorPackage affinity offset 32/40, verified live+synthetic), remove label colons across gadgets, P/E CLK single line, network adapter 2nd-line regression (WMI timeout + refresh de-block + 60s retry)

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 05-12-2026 07:22:16
- **Last Updated**: 05-12-2026 07:22:16
- **Time Spent**: 45m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: pending
- **Blockers**: none
- **Findings & Notes**:
  - CPU (b) **root cause + fix**: `BuildSocketMapPackage` read the `GROUP_AFFINITY` mask at entry+8 / group at entry+16 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â both are zero in the real `PROCESSOR_RELATIONSHIP` layout, so every logical CPU collapsed to socket 0 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "only CPU0". Byte dump: `@0 Type, @4 EntryLength, @30 ActiveGroupCount, @32 Mask(u64), @40 Group(u16)` (group 0xFFFF ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¡ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 0). Corrected `BuildSocketMapPackage` + `BuildSocketMapNuma` to read `@32/@40` and iterate `ActiveGroupCount` groups. **Verified** via standalone `sockval` probe: live box ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 1 socket/20 CPUs; synthetic dual single-group ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 0-3=socket0, 4-7=socket1; synthetic two-group straddle ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ OK. Generalises to N sockets.
  - Cross-gadget (cpu-a "apply everywhere"): removed `: ` from every differently-coloured white-label run across Cpu/Network/Drives MainWindow (regex `new Run("<Label>: "` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `new Run("<Label> "`); zero coloured-label colons remain.
  - CPU (a): `P CLK`/`E CLK` set to `TextWrapping.NoWrap` (fit one line); labels already non-bold + class-coloured (P blue / E green).
  - Network (a) adapter 2nd-line **regression**: `git diff 042a745 HEAD` proves the TickList `Label2` render + OptionsWindow description path are UNCHANGED since r11 (user-confirmed working) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ NOT a code regression; it is the data path. `MSFT_NetAdapter` WMI hangs >30 s on some boxes; options live-refresh had `if (AdapterInfo.Pending ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦) return;` suppressing the 2nd line for the whole query, and a failed query froze the cache 5 min. **Fix**: `scope.Options.Timeout=12s`; drop the `Pending` block (keep only `IsBusy`; rebuild idempotent via `Sig()`); on empty back-date `_descAt` by 4 min ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ retry ~60 s. Registry class-key source evaluated (57 ms, 23 rows) but its `NetCfgInstanceId` GUIDs ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â  BCL `Id` GUIDs ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ rejected (wrong-mapping risk).
  - All 5 build 0 errors. Render harness re-captured: CPU single-line P/E CLK + colon-free confirmed. Network options 2nd line not visible in the sandbox capture ONLY because WMI is wedged here (>30 s), not a code issue.
  - `bin\` refreshed framework-dependent single-file (07:21): CpuMeter 645 KB, DrivesMeter 324 KB, NetworkMeter 661 KB, DigitalClock 320 KB; 9 s launch-survive smoke 4/4 (own PIDs only).

### Subtasks / Plan

- [x] Subtask 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Fix dual/multi-socket split (RelationProcessorPackage/Numa affinity offset 32/40) + prove via live+synthetic probe.
- [x] Subtask 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Remove `Label:` colons across Cpu/Network/Drives coloured label/value runs.
- [x] Subtask 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU P CLK / E CLK single-line (NoWrap).
- [x] Subtask 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network adapter 2nd-line regression: WMI 12 s timeout + de-block live-refresh + 60 s retry-on-empty.

---

## Task T16: Round 14 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU thinner bars + per-core clock bar (baseÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo), P/E split base+turbo+clk lines, CPU header order; network low-traffic filter + speed-test text/order/date

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 04:06:14
- **Last Updated**: 05-12-2026 04:36:30
- **Time Spent**: 30m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [4df2ed4](https://github.com/HectorBravo/gadgets/commit/4df2ed4)
- **Blockers**: none
- **Findings & Notes**:
  - CPU (a): core rows now `[idx][load bar 3/4 width][new clock bar baseÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo][MHz][%]`; the clock bar's fill maps the live effective clock between that core's class Base and its observed Turbo, coloured by class (P blue / H white / E green).
  - CPU (b/c): per-side (P-side incl. its threads, vs E-side) Base from registry `~MHz` and per-side observed turbo (sticky peak effective clock) so P and E numbers are never mixed. Header now prints per-class `Base`/`Turbo`, then two clock lines `P CLK High/Avg` (blue) and `E CLK High/Avg` (green, only when E-cores present). The old `@ 2.50GHz x2` suffix was removed from the model-name line.
  - CPU (d): header order switched to P-cores ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ threads ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ E-cores.
  - NOTE (b limitation): Windows exposes no per-core max-turbo without a kernel driver, so "Turbo" is the observed boost peak per class ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â tracks real boost but may differ from the Intel spec figure. Flagged as a pending confirmation below.
  - Network (a): new `FilterLowTraffic` setting (default true) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Sampler keeps a per-interface rolling max up/down over the last 2 min and flags `LowTraffic`; the gadget hides those while keeping them checked in options. Aggregate/totals still include them (independent ring), only the per-interface display is filtered.
  - Network (b/c/d/e): `Ping:` capitalised with space-separated values (no `-`); speed-test rates now ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼down then ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²up; `Test Ext.` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `Test Externally`; `Last:` month title-cased ("Dic").
  - All 5 projects build 0 errors; render harness captured cpu/network/opts confirming the new layout.
  - `bin\` refreshed with framework-dependent exes (04:33ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ04:34), all SHA256-equal to `publish-fd`; launch-and-survive smoke test passed (only my own PIDs started/stopped).

### User Confirmations

**Pending (awaiting user response):**

- [ ] (05-12-2026 04:06:14) CPU max-turbo: Windows exposes no per-core max-turbo without a kernel driver, so "Turbo" stays the sticky observed peak effective clock per class (P-side / E-side). The value will track actual boost but may not equal the Intel spec number. OK, or should I drop the turbo label and only show Base + live Highest/Avg?
- [ ] (05-12-2026 04:06:14) "Test Externally" now needs a wider row than "Test Ext." ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â if it doesn't fit at the fixed gadget width, is it OK to wrap the Speed Test header links onto their own line?
- [ ] (05-12-2026 04:06:14) Network low-traffic filter: threshold 2 KB/s over the last 2 minutes. Should hidden-but-selected interfaces also be counted in the aggregate graph/totals, or excluded while hidden? (I'm excluding them from display but they stay checked in options.)

**Confirmed (user provided):**

- None yet.

### Subtasks / Plan

- [x] 1 - Sampler: CoreEntry/CoreStat add Side (P-side vs E-side); per-side sticky peak turbo + base from registry `~MHz`; ProcInfo gains PBase/PTurbo/PCount/PHighest/PAvg + EBase/ETurbo/ECount/EHighest/EAvg (completed)
- [x] 2 - MainWindow(CPU): row `[idx][thinner load bar][new clock bar baseÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢turbo][mhz][pct]`; clock bar colour matches the class (completed)
- [x] 3 - MainWindow(CPU): header order ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ P-cores, threads, E-cores (completed)
- [x] 4 - MainWindow(CPU): BaseTurbo line shows per-class Base/Turbo; replace single Clock line with `P CLK High/Avg` (blue) + `E CLK High/Avg` (green, E only if present) (completed)
- [x] 5 - Settings(Network): `FilterLowTraffic` (default true) (completed)
- [x] 6 - Sampler(Network): per-interface last-2-min max up/down ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ LowTraffic flag on IfSample (completed)
- [x] 7 - MainWindow(Network): hide LowTraffic interfaces when the filter is on (keep them checked in options) (completed)
- [x] 8 - MainWindow(Network): "Ping:" capitalised, no `-` separators; swap down/up order in the speed-test rates + ping lines (completed)
- [x] 9 - MainWindow(Network): "Test Ext." ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Test Externally" (completed)
- [x] 10 - MainWindow(Network): `Last:` month title-cased ("Dic" not "dic") (completed)
- [x] 11 - Build all 5 + render harness screenshots (cpu/network/opts) (completed, 0 errors)
- [x] 12 - publish FD exes to bin + smoke test + finalise log (completed)

### Full Context Notes for AI Agents

Round 14. Repo `D:\Repos\gadgets`, solution under `src\`: GadgetCore + CpuMeter + DrivesMeter + NetworkMeter + DigitalClock (net8.0-windows WPF). Width const `GadgetWindow.GadgetWidth=236`. Theme: White labels, Blue `#87cefa` values, Green/Yellow usage; per-core colours P=Blue H=White E=Green (r13). Build: `dotnet build src\<p>\<p>.csproj -c Release --nologo` (filter `: error`). If `obj\GadgetCore.dll` locked run `dotnet build-server shutdown`. Publish FD single-file: `dotnet publish src\<p>\<p>.csproj -c Release -o src\<p>\bin\publish-fd -r win-x64 --self-contained false -p:PublishSingleFile=true`. bin copy needs the user's running gadgets closed (they lock bin\*.exe) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â use the rename-`.old` trick if needed; never kill the user's processes. Render harness: copy a prior `vis.csproj` (globs current `src\`), `dotnet bin\Release\net8.0-windows\vis.dll shots`, pumps 12 s, writes pngs.

CPU key files: `src\CpuMeter\Sampler.cs` (CoreEntry record struct ~L97, CoreStat ~L11, ProcInfo ~L16, Sample() per-core emit ~L139-159, BuildProcInfo ~L189, registry `~MHz` per logical `_baseClock[]` ~L536-552, ordered P-then-threads-then-E ~L522-528), `src\CpuMeter\MainWindow.cs` (Section class ~L32, RebuildSections row grid ~L254-281 columns idx34|bar|mhz|pct34, UpdateSections ~L290). Core load bar is `UsageBar` (src\GadgetCore\UsageBar.cs, Fraction 0..1, OnRender dark track+fill).

Network key files: `src\NetworkMeter\Sampler.cs` (IfSample record L7, per-interface rings `_ifHist` + `HistFor` L38, Sample() L48), `src\NetworkMeter\MainWindow.cs` (speed-test section L138-243: spRatesLine ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²up ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼down L213-218, spPingLine L224-232, spLossLine Last L237-242, RefreshSpeed() L475 date `dd MMM HH:mm` L487; ResolveSelected L291, Refresh() L336 block rebuild L411), `src\NetworkMeter\Settings.cs` (add FilterLowTraffic), `src\NetworkMeter\OptionsWindow.cs` (Misc tab L162 add the checkbox). Aggregate/totals use `_sampler.TxHist/RxHist` (aggregate over selected, independent of display filter). The user culture renders `MMM` as lowercase "dic" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ must TitleCase.

---

## Task T15: Round 13 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â defaults, CPU per-socket (multi-CPU fix), network/drives polish

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> (all code done, builds clean, render-verified, **bin\ updated + smoke-tested 4/4 alive**; awaiting user desktop test)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 05-12-2026 02:26:57
- **Last Updated**: 05-12-2026 02:30:35
- **Time Spent**: 50m
- **Branch**: [`feat/ai-round-13`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-13)
- **Commit(s)**: [2ec2119](https://github.com/HectorBravo/gadgets/commit/2ec2119) (code), [802ba81](https://github.com/HectorBravo/gadgets/commit/802ba81) (log)
- **Blockers**: none. The `bin\` copy blocker was resolved **without touching the user's running instances** using the Windows rename-the-running-image trick (`bin\<p>.exe` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `<p>.exe.old`, then copy the new build into the real name ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â a running image can be renamed even though it can't be overwritten). All 4 `bin\` exes now SHA256-MATCH the round-13 `publish-fd` builds (CpuMeter 638 KB, NetworkMeter 658 KB, DrivesMeter 325 KB, DigitalClock 321 KB, all 05/12 02:26). The four `<p>.exe.old` backups (04/12) are the old running images and remain locked until the user closes their instances ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â safe to delete after relaunch.

### Findings & Notes
- Global defaults: `Config.cs` `Opacity` was already `1.0`; `AlwaysOnTop` flipped `false ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ true` (reverses the round-1 "not on top by default" per the user's change of mind).
- Value+unit spacing done centrally in `Fmt.cs` (Bytes/Rate/RateU/BitRate/LinkSpeed/LinkSpeedLong now put a space before the unit).
- **Dual/multi-CPU "only CPU0" root cause**: socket attribution used `RelationNumaNode`, which collapses a dual socket to one node when BIOS NUMA is off/interleaved. Fixed to `RelationProcessorPackage` (one entry per physical package; payload `GROUP_AFFINITY {Mask @8, Group @16}`), NUMA kept as fallback. Downstream per-section grouping is already N-general (CPU0/CPU1/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦/CPUn).
- CPU clock model: per-socket **Highest** (max `_clockNow`) + **Average** (mean) + **Base** (`Win32_Processor.MaxClockSpeed`, per socket) + **Turbo** clamped to `max(observed-peak, base)` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Windows exposes no per-core turbo without a kernel driver, so turbo is the best available estimate.
- CPU layout: per-processor info blocks (Header / Base+Turbo / Clock highest+avg / L1+L2+L3, all wrap-enabled so the clock line no longer clips), then the **Memory** section, then all core bars grouped per processor (numbered within the socket, P blue / H white / E green).
- Network speed-test regrouped: header row "Speed Test   Run test ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â· Test Ext."; a `ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â² up ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²green / ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ down ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼yellow` line (icons not words); a `ping: ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬ÂÃƒâ€šÃ‚Â¦ idle - ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â² upLat - ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ downLat` line; a `Loss: ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦ Last: <dd MMM HH:mm>` line. No blinking on these by design.
- Network aggregate header+totals+graph wrapped in `_aggSection`, hidden when ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤1 interface (`r13 net-d`). Wi-Fi adapters auto-managed in `ResolveSelected` (kept if up, dropped if down, auto-added on join).
- Drives: `_aggrRow` + aggregate graph hidden when ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤1 drive (`showAgg = samples.Count > 1`).
- `SpeedTest.CliPath()` now also checks the running exe's folder (`Environment.ProcessPath`) before PATH.

### Subtasks / Plan
- [x] 1 - Config: AlwaysOnTop default true (opacity already 1.0)
- [x] 2 - Fmt: space between value and unit (all helpers)
- [x] 3 - Sampler: RelationProcessorPackage socket map (+ NUMA fallback) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â dual/multi-CPU fix
- [x] 4 - Sampler: per-socket Highest/Average/Base/Turbo + per-socket base via WMI MaxClockSpeed; strip "@ xGHz" / "ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬ÂN" from names
- [x] 5 - MainWindow(CPU): info blocks (Base/Turbo, Clock highest+avg, caches own line) + memory above bars + grouped bars
- [x] 6 - MainWindow(CPU): wrap the info lines so the clock line can't clip (render fix)
- [x] 7 - Turbo clamp to ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥ base (render showed turbo < base at idle)
- [x] 8 - Network speed-test section: header+links line, icon up/down line, ping line, Loss+Last line, date format
- [x] 9 - Network `_aggSection` hidden when ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤1 interface
- [x] 10 - Network `ResolveSelected`: Wi-Fi auto show/hide
- [x] 11 - Drives aggregate hidden when ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤1 drive
- [x] 12 - SpeedTest: also look for speedtest.exe beside the gadget exe
- [x] 13 - build all 5 (0 errors) + render harness screenshots (cpu/network/drives/opts all correct)
- [x] 14 - publish framework-dependent exes to each publish-fd; **copied to `bin\` via rename trick + smoke-tested 4/4 alive**

### Full Context Notes for AI Agents
Gadget width const `GadgetWindow.GadgetWidth=236`; Theme: White labels, Blue `#87cefa` values, Green/Yellow/Red ramp via `Theme.Usage`, `Theme.Body=13`. CPU render (i7-12700K, verified PNG): model line clean; `CPU0  8 P-cores, 4 E-cores, 8 threads`; `Base: 3,60 GHz   Turbo: ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦`; `Clock: Highest: 2832 MHz  Average: 1764 MHz` (wraps); `L1 64 KB  L2 2 MB  L3 25 MB`; Memory (Speed/RAM/Commit/Swap, right-aligned %) ABOVE the core bars; bars `P 1, H 2, P 3, H 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦ E 17-20`. To re-render: rebuild a vis harness (vis.csproj globs current src, `dotnet bin\Release\net8.0-windows\vis.dll shots`, pumps 12 s) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the round-13 one was cleaned up. Publish: `dotnet publish src\<p>\<p>.csproj -c Release -o src\<p>\bin\publish-fd -r win-x64 --self-contained false -p:PublishSingleFile=true`; if `obj\GadgetCore.dll` is locked run `dotnet build-server shutdown` then retry. **DONE this session**: bin updated via rename trick (all 4 SHA256-match), smoke test 4/4 alive after 9 s, own PIDs only stopped. Remaining next step once the user signs off: merge `feat/ai-round-13` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `main` and cut the four releases (grouped ÃƒÆ’Ã‚Â°Ãƒâ€¦Ã‚Â¸Ãƒâ€¦Ã‚Â¡ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬/ÃƒÆ’Ã‚Â°Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚ÂÃƒÂ¢Ã¢â€šÂ¬Ã‚Âº/ÃƒÆ’Ã‚Â°Ãƒâ€¦Ã‚Â¸ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒâ€šÃ‚Â§ changelog); then the final post-merge log commit + FF the AI branch.

## Task T14: Round 12 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â network speed-test (Ookla CLI live) + ext-IP country + per-interface graph toggle; drives rate line right-aligned like network + graph toggle; CPU L1/L2/L3 caches + per-processor sections with memory separated

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 04-12-2026 18:03:28
- **Last Updated**: 04-12-2026 19:04:00
- **Time Spent**: 1h 0m
- **Branch**: [`feat/ai-round-12`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-12)
- **Commit(s)**: [d375080](https://github.com/HectorBravo/gadgets/commit/d375080) (code); log [2e8b2ed](https://github.com/HectorBravo/gadgets/commit/2e8b2ed)
- **Blockers**: none
- **Findings & Notes**:
  - **Ookla CLI** (`speedtest.exe` 1.2.0.84 on user PATH at d:\destr0): captured the raw stdout stream to learn exactly when each value is printed (120 CR-updates). Format: `Server: <name> (id: N)` / `ISP: <isp>` / `Idle Latency: 3.97 ms (ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦)` then `Download: <x> Mbps [bar] <n>%   - latency: <y> ms` (CR-updating) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ final `Download: <x> Mbps (data used ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦)` + `  <y> ms  (jitter ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦)`; same for Upload; then `Packet Loss: 0.0%`. Flags used: `--progress=yes --accept-license --accept-gdpr -f human-readable`. The CLI emits progress even when stdout is redirected (proven).
  - Country: external IP via api.ipify.org (existing); country needs a geo provider ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ add a background fetch (ip-api.com/json/<ip> ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ country), TTL-cached with the IP, blink on change.
  - Clickable links inside a gadget must set `Tag = "clickable"` (GadgetWindow.OnMouseDownÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢IsClickable lets the press through) and use `MouseLeftButtonUp` (Hyperlink needs NavigateUri or RequestNavigate never fires ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â see r6g note in code).
  - **CRITICAL ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â live streaming**: the Ookla CLI refreshes progress with a **lone `\r`** (no `\n`). .NET `Process.BeginOutputReadLine`/`OutputDataReceived` only fires on `\n`/EOF, so a probe proved the event stream stayed EMPTY for the whole run ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â live progress would never reach the UI. Fix: `SpeedTest.cs` reads the raw `BaseStream` itself (`PumpStream`), decoding UTF-8 incrementally and splitting on BOTH `\r` and `\n`. (probe1 manual read streamed all ~108 updates; probe2 via OutputDataReceived got 0 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ confirmed.)
  - **CRITICAL ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU caches per socket**: `GetLogicalProcessorInformationEx(RelationCache)` entry (elen=56). Verified offsets on the i7-12700K: `Level` @entry+8, `CacheSize` (bytes) @entry+12 (gave 49152/32768/1310720/26214400 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 48/32 KB, 1.25 MB, 25 MB ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ), `Type` @+16. The **GROUP_AFFINITY Mask is @entry+40 and Group @entry+48** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â NOT @32/@40 (the earlier draft read mask@32 which is a constant `0x0001000000000000`, not the affinity). Reading @32 made every cache attribute to socket 0 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ on the user's **dual Xeon** CPU1 would show no caches. Fixed to @40/@48 (guard elen>=50).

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

Gadget width const GadgetWindow.GadgetWidth=236. Theme: White labels, Blue values (#87cefa), Green/Yellow/Red ramp via Theme.Usage; Body font 13. Network gadget order in MainWindow ctor: header, [totals built later], extGrid(ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³+ExtIP), _ifRows, aggrHdr, totalsRow(ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ right), graph. Country + speed-test go BELOW extGrid. Drives rate style reference = network IfBlock._ratesLine (single TextBlock, HorizontalAlignment=Right, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²green value ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼yellow value inline). CPU MainWindow layout (current): header, _cpuName(Viewbox), _procRows (one TextBlock/proc: counts), _speedLine (per-proc clock + MEM), _memRows (RAM/Commit/Swap via AddMemRow left+pct right), _coresHost (flat rows, global 1-based), graph. CPU rework: group per processor ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â each proc section = header line (name + P/E/T counts colored) + clock line + cache line (L1/L2/L3), then that proc's core rows (number within the section); RAM/Commit/Swap become their own "Memory" section (not under a proc). CoreÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢socket via Sampler._socketMap; need Sampler to expose cores grouped by socket + per-socket caches. TickList.IsBusy used by network options live-refresh (r11). Render harness pattern: copy vis.csproj + Program.cs from an earlier ai_artifacts\*\vis folder into the session ai dir, `dotnet run -c Release` (it Show()s each window off-screen at Left=-32000 and RenderTargetBitmap to shots\*.png). Publish: `dotnet publish src\<p>\<p>.csproj -c Release -o src\<p>\bin\publish-fd -r win-x64 --self-contained false -p:PublishSingleFile=true`, copy exe to bin. PowerShell here mangles multi-command arrays + treats git stderr as error ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ run one self-contained command per call; git push verify via `git ls-remote origin <br>`.

## Task T13: Round 11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â drives read/write icons hug values (Dock.Right), WireGuard adapter 2nd line via MSFT_NetAdapter (name+GUID), network options live-refresh (returned adapter un-greys, new tunnel selectable)

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> (all code done + render-verified; awaiting user desktop test)
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 03-12-2026 06:06:17
- **Last Updated**: 03-12-2026 06:06:17
- **Time Spent**: 20m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [4a0c892](https://github.com/HectorBravo/gadgets/commit/4a0c892) (log) + [042a745](https://github.com/HectorBravo/gadgets/commit/042a745) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **drives-a (icons left-aligned)**: `MainWindow.MakeRateCell` added the ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ TextBlock to the DockPanel WITHOUT `DockPanel.SetDock(icon, Dock.Right)` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ the icon defaulted to `Dock.Left` and floated to the far edge, leaving a gap to its number. Set icon dock = Right (and `HorizontalAlignment.Right` on the panel) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ icon hugs value, group right-aligned, matches the network ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼. Render-verified (drives.png).
  - **network-a (WireGuard 2nd line missing) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ROOT CAUSE FOUND on the user's box**: the adapter description came from `Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL`; WireGuard/wintun tunnels have a NULL NetConnectionID, so `bestia` never appeared and got no 2nd line. Switched the source to `MSFT_NetAdapter` (`root\StandardCimv2`: `Name, InterfaceDescription, InterfaceGuid`) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ covers WireGuard; maps by connection name AND interface GUID (BCL `Id` == `InterfaceGuid`, exact) so renames/reappear-with-new-id resolve too. Verified: `bestia ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "WireGuard Tunnel"`. `ManagementScope` is NOT IDisposable ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ instantiate (no `using`).
  - **network-b/c (options list static) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â periodic live refresh**: OptionsWindow built the list once; a `bestia_full` tunnel created after opening couldn't be selected and a returned "absent" adapter stayed grayed. Refactored into `Build(current)` reused by a repeating 1.5 s DispatcherTimer (LoadedÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢start, ClosedÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢stop): re-attaches each row to its live adapter by id-then-name (un-grey on return), appends newly-appeared adapters unchecked, preserves order+checks; rebuilds only when `Sig(Key~Checked~Dimmed~Label2)` changes (so a mid-drag is never torn down ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â guarded by new `TickList.IsBusy`); calls `SaveSelection` when the checked-id set changes (persists a returned adapter's fresh id).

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

Drives: src/DrivesMeter/MainWindow.cs `MakeRateCell(icon,value)` now: DockPanel `LastChildFill=false, HorizontalAlignment=Right`, value `Dock.Right`, icon TextBlock `Dock.Right` added after ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ renders `[icon][value]` at right. Network descriptions: src/NetworkMeter/AdapterInfo.cs now has `_descByName` + `_descByGuid` (both merged across refreshes), `Describe(connectionName, interfaceId)` (GUID map first then name map), `NormGuid` (strip {} + spaces, upper), `DescriptionFor(name)=Describe(name,null)` kept for options callers that lack the id; `RefreshSoon` throttle lowered 30sÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢20s; the WMI query is `MSFT_NetAdapter` in scope `root\StandardCimv2` via `var scope = new ManagementScope(...)` (NOT `using` - not IDisposable). Sampler.cs uses `AdapterInfo.Describe(ni.Name, ni.Id)`. OptionsWindow.cs: `Build(current)` local fn (first-build from cfg vs refresh from `_tick.Entries`), `Sig`/`SelSig` local fns, `liveRebuild` DispatcherTimer 1500ms gated by `AdapterInfo.Pending || _tick.IsBusy`. TickList.cs added `public bool IsBusy => _dragEntry != null;`. Ground truth (this machine): BCL bestia Id `{4B338825-9FD8-5FDD-6402-79FDF89D1F4C}` == MSFT InterfaceGuid; Win32_NetworkAdapter list omits bestia (null NetConnectionID). Render harness: c:\temp\ai_artifacts\20261203_060218_round11\vis.csproj ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ shots\{network,drives,...}.png. bin\ exes framework-dependent (Cpu 629KB, Network 645KB, Drives/Clock 320KB), 4/4 alive after 9s.

## Task T12: Round 10 - update-line blink, network reorder persists, wifi channel, transient-iface memory

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> (all code done + render-verified; awaiting user desktop test)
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
  - Wi-Fi line: redundant speed replaced by channel (opcode 8): "Wi-Fi: destr0_5G - ch 36" + 5GHz right-aligned; blink-on-change rule applied to these values.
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


## Task T11: Round 8+9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â drives rates VERIFIED with live 10 GB copy (LogicalDisk-first), TickList drag oscillation fix, Wi-Fi per-GUID SSID/band, interface names left+fit-only font, IP dash when down, neutral scope, aggregated right-aligned, ext-IP blink, bin published

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span> (all code done; 5 projects build 0 errors; drives rates **proved against a real 10 GB copy**; render-harness verified; smoke-tested; `bin\` republished framework-dependent; **awaiting user desktop test**)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 04:10:00
- **Last Updated**: 03-12-2026 05:41:00
- **Time Spent**: 70m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [692bbfa](https://github.com/HectorBravo/gadgets/commit/692bbfa) (log) + [0b26284](https://github.com/HectorBravo/gadgets/commit/0b26284) (code)
- **Blockers**: none
- **Findings & Notes**:
  - **Drives rates (mandatory) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â FIXED + PROVEN**: `Sampler.Counters` now uses the **LogicalDisk** perf counters ("Disk Read/Write Bytes/sec" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Task Manager's own source) FIRST, IOCTL volume/physical only as fallbacks. Verified by driving the real production `Sampler.Sample(["C:"])` while copying 10 GB of the user's gguf file to C:\ via the same code path: sampler read 1,530ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ2,285 MB/s / write 1,513ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ1,628 MB/s vs real 1,545 MB/s. Old IOCTL-first only saw cache misses (~14 MB/s) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â NTFS writes land in RAM and flush lazily; only LogicalDisk reflects a cached copy.
  - **TickList drag oscillation**: swaps only with the IMMEDIATE neighbour and only after crossing its centre ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ cannot flip per MouseMove; save fires on mouse-up. Network order applied (block key = ids in resolved saved order).
  - **Wi-Fi SSID/band** (raw wlanapi dump root cause): channel opcode **8** (not 9); profile name is a **null-terminated WCHAR at offset 8** of the opcode-7 payload (Length prefix absent; dump: size 604, uni@8="destr0_5G"); per-interface GUID map; virtual disconnected adapters no longer inherit the SSID (render confirmed).
  - **Interface name font**: Viewbox DownOnly keeps Theme.Body, shrinks only if it doesn't fit; centering was the inner TextBlock ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ explicit Left alignment fixed.
  - **IP dash when down**, neutral `ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â` scope with no address, **aggregated right-aligned**, 5-s **blink** on link up/down, speed change, internal/external IP change (`Core/Blinker.cs`).
  - **Ext IP click**: line rebuilt every second ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ Hyperlink mid-recreate swallowed clicks; now rebuilt only on value change.
  - **Single-file crash r9 (user report: gadgets close ~5 s after launching from bin\\)**: `UpdateService.BuildStamp` used `Assembly.GetExecutingAssembly().Location` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â EMPTY in single-file publishes ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `new FileInfo("")` throws `ArgumentException: The path is empty` on the 5-s footer DispatcherTimer ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `0xE0434352` unhandled crash (event log .NET 1026). Fixed: new `UpdateService.AppExePath` (ProcessPath ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ Assembly.Location ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ MainModule ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ BaseDirectory), `AppDir`, `BuildStamp` never throws (MinValue ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ footer shows "build ?"), swap-script uses `AppDir`, and `GadgetApplication` now marks `DispatcherUnhandledException` handled app-wide as a safety net. Verified: all four bin exes alive 25 s (old death ~5-6 s).
  - `bin\` republished framework-dependent single-file (0.31ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ0.62 MB) per user preference.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (03-12-2026 04:58:00) Drag reorder stable now (no per-second flip), drives + network lists?
- [ ] (03-12-2026 04:58:00) Drives: big-file copy shows ~2 GB/s read/write in the gadget (proved in CI here)?
- [ ] (03-12-2026 04:58:00) Wi-Fi line only on the real Wi-Fi adapter (SSID + band right), updates ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤5 s on switch?
- [ ] (03-12-2026 04:58:00) Blink visible on cable unplug/plug and IP change?
- [ ] (03-12-2026 04:58:00) Dual-Xeon: CPU0 and CPU1 both listed (NUMA socket split)?

**Confirmed (user provided):**

- (03-12-2026 03:20:00) round-7 review ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "snap works now; menu appears correctly; drives copy speed NOT working; drag doesn't work / order not saved; wifi network name not showing" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â all four negatives addressed this round.

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives rates: LogicalDisk counters first (Task Manager source)
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Verify LIVE: production Sampler driven during a 10 GB gguf copy (r ~2.3 GB/s, w ~1.6 GB/s vs real 1.55)
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â TickList stable single-step drag + save on release (drives + network)
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network order applied in gadget (block key = resolved saved order)
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Wi-Fi per-GUID SSID/band (opcode 8 channel; name@8 null-terminated)
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Interface name Theme font with fit-only shrink, left-aligned
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `IP: ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â` when down + neutral scope when no address
- [x] S8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Aggregated right-aligned; ext-IP change blink; rebuild-on-change only
- [x] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build 5 projects (0 errors) + render harness PNGs + 7 s smoke (own PIDs killed)
- [x] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Publish framework-dependent single-file exes to `bin\` (0.31ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ0.62 MB)
- [x] S11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â HOTFIX single-file 5-s crash (empty Assembly.Location ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ FileInfo("") throw on footer timer): safe AppExePath/AppDir/BuildStamp + app-wide DispatcherUnhandledException net; verified 25 s alive ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â4

### Full Context Notes for AI Agents

**Branch/flow**: rounds 5ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ9 all live on `feat/ai-round-5-feedback` (pushed tip before this round: `a0a60c7`); main untouched; `bin\` git-ignored. Publish: `dotnet publish src\<P>\<P>.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o src\<P>\bin\publish-fd` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ copy exe to `bin\`.

**Drives rates chain** (`src/DrivesMeter/Sampler.cs`): `Counters()` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `LogicalRate()` PRIMARY (`PerformanceCounter("LogicalDisk","Disk Read/Write Bytes/sec", instance "C:")`, first NextValue primes) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ fallback `VolumeCounters()` (`\\.\C:` IOCTL_DISK_PERFORMANCE=0x00070020, exact 88-byte buffer, bytes @16/@24) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `PhysicalCounters()` (`\\.\PhysicalDriveN`). WHY: same-drive cached copies never hit the disk; only LogicalDisk reflects them. Proof app: `c:\temp\ai_artifacts\20261203_043604_r8-verify\verify\` (drives REAL Sampler; deletes its probe copy; 10 GB in ~6.6 s) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â re-run it if the user disputes numbers again.

**TickList** (`src/GadgetCore/TickList.cs`): drag starts on `texts.PreviewMouseLeftButtonDown` (row.CaptureMouse); `row.MouseMove` swaps ONLY with immediate next/prev once pointer crosses that neighbour's centre (`TranslatePoint`), one swap per event; `_entries`+`Children` moved together; MouseLeftButtonUp/LostMouseCapture fire `OnChanged` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ OptionsWindow saves immediately. Network: `SaveSelection()` persists `_tick.Entries` order (Ids+Names); `ResolveSelected()` maps id-then-name preserving order; block key = joined ids ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ rebuild on order change. `NetSettings.Interfaces` is `List<string>?`: null = never configured (all up), empty = all deselected.

**wlanapi** (`src/NetworkMeter/AdapterInfo.cs`): `WifiInfos()` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `Dictionary<Guid,(string? Ssid,string? Band)>` cached 5 s; enum stride 532 (GUID@0, desc@16, state@528); SSID opcode **7** = null-terminated WCHAR at **+8** (no Length prefix in payload); band opcode **8** DWORD channel (1-14ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢2.4GHz, 36-177ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢5GHz, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥178ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢6GHz). Sampler attaches only when wireless && up via `Guid.TryParse(ni.Id)`; fallback single-connected entry for non-GUID ids. Raw dump tool: `c:\temp\ai_artifacts\20261203_044531_r9-verify\rawwifi\`.

**IfBlock layout** (`src/NetworkMeter/MainWindow.cs`): name Viewbox(Stretch=Uniform, DownOnly; inner TextBlock explicitly HorizontalAlignment=Left + TextAlignment=Left ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â else it renders centered) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ desc(11px Muted) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ wifi grid(left "Wi-Fi: SSID ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â· Mbit/s" | right band Blue, value only) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ row1 Grid[IP left ("ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â" when down) | Link right ("Down" Red)] ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ row2 Grid[scope Private Green/Public Yellow/"ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â" Muted | rates right ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²Green ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼Yellow] ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ per-if LineGraph (FixedMax shared, cfg height). Aggregated header + totalsRow HorizontalAlignment=Right above aggregate graph. Ext IP: "External IP:" + ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ refresh left + Hyperlink(NavigateUri https://myip.com REQUIRED for RequestNavigate) rebuilt ONLY when displayed value changes (per-second rebuild killed clicks); Blinker on change.

**Blinker** (`src/GadgetCore/Blinker.cs`): Opacity DoubleAnimation 0.22ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â1.0, 0.36 s half-cycle, repeats `seconds/(2*half)`, FillBehavior.Stop. Used by IfBlock (_linkVal on up/down or speed change; _ipAddr on ip change) and Ext IP line.

**Render harness**: `c:\temp\ai_artifacts\20261203_044531_r9-verify\vis.csproj` refs the 4 gadget csproj; pumps Dispatcher ~4.5 s; RenderTargetBitmap of each window's Content ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ cpu.png/drives.png/network.png (all verified per spec this round). Nested helper projects in the folder need `<Compile Remove="wprobe/**;rawwifi/**" />`.

**CPU multi-socket**: `_socketMap` from `GetLogicalProcessorInformationEx(RelationNumaNode)`; `BuildProcInfo()` groups by NUMA node (dual Xeon ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ CPU0/CPU1) with group/64 fallback. UNTESTED on this single-socket box ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â user's dual Xeon is the acceptance test.

**Env quirks**: Spanish-locale PowerShell (localized build messages; "CompilaciÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â³n correcta"=success); inside double-quoted strings avoid `"$p:"` (use `${p}`); console harnesses need explicit `using System;`/`System.Windows.Media.Imaging` (no ImplicitUsings); `cmd /c "dotnet run > log 2>&1"` instead of PS pipe+`2>&1 | Select-String` (fakes NativeCommandError); kill ONLY self-launched PIDs.

---

## Task T10: Round 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â menu PopupAnimation via ContextMenu template, snap rect-republish, update on startup+30min, ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ left, CPU name Viewbox, drives icons+byte offsets 16/24+volume-first, network names/IP-link/rate rows/Gbps/ExtIP hover, TickList adjacent-step drag

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> (all code done, all 5 projects build 0 errors, render-verified via harness, smoke-tested, bin\ published framework-dependent; **awaiting user desktop test** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â same branch as T8/T9, merge all when approved)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 03:53:51
- **Last Updated**: 03-12-2026 03:53:51
- **Time Spent**: 25m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: pending (log commit + code commit this round)
- **Blockers**: none
- **Findings & Notes**:
  - General a (menu still needs 1 px move): the r6 "implicit Popup style PopupAnimation=None" never applied to the top-level ContextMenu because the ContextMenu default template sets PART_Popup's PopupAnimation via a **local attribute** (beats an implicit style). ROOT FIX: a custom `MenuStyle.ContextMenuTemplate()` with `PART_Popup PopupAnimation="None"` set as ContextMenu's `Control.Template`. ContextMenu has NO public `PopupAnimation` property/DP (both a style setter and an instance set failed to compile) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the template is the only lever.
  - General b (magnet to another gadget only works after that gadget moves): the `.rect` files expire after 10 s and were published only on LocationChanged/settle. FIX: GadgetWindow now republishes its own rect on a 2 s DispatcherTimer so other gadgets always see a fresh rect while it sits still. (Per-monitor + >16 px perpendicular-overlap gating from r6 kept.)
  - General c: UpdateNotifier now checks on startup (~6 s) and every 30 min (was 1 h, no startup).
  - General d: footer ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ moved to column 0 (LEFT), build/update text column 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â matches the network ExtIP refresh button position.
  - CPU a: model name wrapped in a Viewbox (Stretch=Uniform, StretchDirection=DownOnly) so long dual-Xeon names fit one line.
  - Drives a (icons "removed"): the app-wide implicit TextBlock style is Foreground=black; MakeRateCell's ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ icon TextBlock set no Foreground ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ black-on-dark = invisible. FIX: icon takes `value.Foreground`.
  - Drives b (wrong values + broken graphs) + drives c (C/D/E identical): r6's "byte offsets 56/64" was WRONG ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DISK_PERFORMANCE puts ReadTransferCount/WriteTransferCount (BYTES) at **16/24**; 56/64 are ReadTime/WriteTime (durations) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ ~100ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â wrong rates ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ graphs flat. Reverted to 16/24 in VolumeCounters + PhysicalCounters. Also now prefer **Volume** counter first (only one that separates partitions sharing one physical disk ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ C/D/E differ). NOTE: Explorer's copy speed is largely RAM-cache; these are the volume's real byte counters (Task Manager tracks these). Needs user re-test of the big copy.
  - Network a (names removed): the r6 refactor set `_nameLine.Text=s.Name` with NO Foreground ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ black-on-dark. FIX: `_nameLine.Foreground=Theme.White` (and _wifiLine). Names + adapter descriptions both show.
  - Network b: interface now two rows ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â row1 `IP: <addr>` LEFT + `Link: <x>Gbps` RIGHT; row2 `Private/Public` LEFT + `ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â² up (green) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ down (yellow)` RIGHT. Fmt.LinkSpeed reverted to full units (Gbps/Mbps/Kbps).
  - Network c: ExtIP Hyperlink ToolTip = "Click to open myip.com in the browser" (NavigateUri set so click works).
  - drives d / network (drag jiggle): the live reorder jumped straight to the target slot, then the neighbour's shifted midpoint re-triggered a swap-back at the same pointer ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ oscillation. FIX: move ONE adjacent slot toward the target per mouse-move (`step = to>from? from+1 : from-1`) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â stable and smooth.
- **Full Context Notes for AI Agents**:
  - Files changed: `src/GadgetCore/MenuStyle.cs` (ContextMenuTemplate + style), `src/GadgetCore/GadgetWindow.cs` (2 s Snap.Publish timer; footer column swap; OpenMenu comment), `src/GadgetCore/UpdateNotifier.cs` (startup + 30 min), `src/GadgetCore/Fmt.cs` (LinkSpeed full units), `src/GadgetCore/TickList.cs` (adjacent-step drag), `src/CpuMeter/MainWindow.cs` (Viewbox name), `src/DrivesMeter/Sampler.cs` (offsets 16/24 + volume-first), `src/DrivesMeter/MainWindow.cs` (MakeRateCell icon foreground), `src/NetworkMeter/MainWindow.cs` (IfBlock rewrite: name/desc/wifi/row1/row2, _nameLine Foreground, ExtIP tooltip).
  - Render harness: `c:\temp\ai_artifacts\20261203_035205_round7-verify` (compiles src globs; PNGs in its `--nologo` subdir). All four windows + two options render correctly.
  - Cannot verify headless (need user desktop): right-click menu timing, drag feel, snap magnetism, live cable-down, big-copy rate magnitude, Wi-Fi band.

---

## Task T9: Round 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â instant menu (popup anim), snap proximity, drag-by-text fix, footer build line + manual update, CPU P/H colors + sockets + compact, drives one-line agg + byte-offset fix, network descriptions/WiFi/IP/down/ExtIP

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> (all code done, render-verified, smoke-tested, bin\ published framework-dependent; **awaiting user desktop test** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â same branch as T8, merge both when approved)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 02:33:00
- **Last Updated**: 03-12-2026 03:05:00
- **Time Spent**: 55m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: [aa9f279](https://github.com/HectorBravo/gadgets/commit/aa9f279f1a2b) (log), [32dde83](https://github.com/HectorBravo/gadgets/commit/32dde83f5c90e9a3806063186be328330d8c0cf1) (code)
- **Blockers**: none
- **Findings & Notes**:
  - General a (menu needs mouse jiggle): ROOT CAUSE = WPF popup fade animation on WS_EX_LAYERED windows (not composited until next mouse pass). FIX: app-wide implicit Popup style PopupAnimation=None (MenuStyle.Apply) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ContextMenu has no PopupAnimation property.
  - General b (far windows as magnets): snap pairing requires >16 px perpendicular overlap (gadgets + windows).
  - General c: TickList drag = capture on the text (PreviewMouseLeftButtonDown ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ row.CaptureMouse ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ midpoint reorder ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ save on up). OLE DoDragDrop was broken on layered windows.
  - General d (footer): permanent bottom line `build yyyyMMdd HH:mm` + ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ manual check; found ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ flashing update line; none ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 8 s muted status. UpdateService.BuildStamp = exe build time.
  - CPU a: P light blue / H white / E green (letter+number). Per-core temp REMOVED (28ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â° was ACPI thermal zone, unrelated to cores; no non-admin source).
  - CPU b: sockets via LPI RelationNumaNode map (GROUPs don't split sockets) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ per-socket P/E/threads lines.
  - CPU c/d: mem % right-aligned; processor model line via WMI ("ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬ÂN" duals); MEM MHz via Win32_PhysicalMemory.
  - Drives a: **IOCTL_DISK_PERFORMANCE bytes at 56/64** (16/24 = ServiceTime/ReadTime ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 100ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â low rates). Cached copies legitimately show lower disk rates.
  - Drives b/c: aggregate "Aggregated" header + one line ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼, DockPanel right-aligned value cells (also per-drive).
  - Network a: user item truncated ("100G is ok but only for the gadget, ") ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ ASK.
  - Network b: "Link: <speed>" left + ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ right-aligned, one line.
  - Network c: driver description (WMI NetConnectionIDÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Name) 2nd line in options + gadget; delayed one-shot options rebuild preserving checks/order.
  - Network d: "Wi-Fi: <SSID> ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â· <Mbit/s>" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â SSID via WlanQueryInterface(opcode 7) profileName (connected only). **Frequency omitted** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ pending user. Rate = ni.Speed.
  - Network e: IPv4 left + Private/Public right (RFC1918/CGNAT/link-local; green/yellow).
  - Network f: OperationalStatus every tick ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Link: Down" red ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¤1 s; down excluded from aggregate.
  - Network g: **Ext IP click ROOT CAUSE: Hyperlink without NavigateUri never fires** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ NavigateUri + handler + Tag="clickable" guard; label "External IP".

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â MenuStyle implicit Popup style + comment
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Snap overlap gates
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â TickList capture-drag + Label2
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Footer (build/Update/Status modes + ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³) + UpdateNotifier
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU colors swap, temps removed, compact rows
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU NUMA socket lines + model + MEM MHz
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives byte offsets 56/64
- [x] S8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives aggregate one-liner + rate cells
- [x] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network AdapterInfo.cs (WMI desc / SSID / IsPrivate)
- [x] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network sampler live state + desc + IP + SSID
- [x] S11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â IfBlock lines (desc, rates, Wi-Fi, IP+scope, Down)
- [x] S12 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network options desc + delayed rebuild; LinkSpeedLong
- [x] S13 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â External IP NavigateUri + guard + rename
- [x] S14 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â System.Management ref
- [x] S15 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Render-harness screenshots reviewed (cpu/drives/network/clock/options)
- [x] S16 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Real-exe smoke test (4 launched, killed own PIDs)
- [x] S17 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â bin\ framework-dependent publish

### User Confirmations

**Pending (awaiting user response):**

- [ ] (03-12-2026 03:05:00) Network a ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â request was truncated after "100G is ok but only for the gadget, "; what followed?
- [ ] (03-12-2026 03:05:00) Wi-Fi line shows SSID + rate but not frequency ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â OK, or derive band from channel?
- [ ] (03-12-2026 03:05:00) Drives: re-test the C: big copy after the byte-offset fix (Explorer 2 GB/s = cached rate; counters = real disk traffic, should now be much closer).
- [ ] (03-12-2026 03:05:00) CPU temps: drop entirely, or a single ACPI "CPU temp" line?

**Confirmed (user provided):**

- None yet for this round.

### Full Context Notes for AI Agents

Branch `feat/ai-round-5-feedback` carries T8+T9; `main` = round 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â merge both after user's desktop test. bin\ = FRAMEWORK-DEPENDENT (user preference): copy exe+dlls+runtimeconfig from `src\<Proj>\bin\Release\net8.0-windows`. Render harness = `c:\temp\ai_artifacts\20261203_025310_round6-verify\vis.csproj` (compiles all gadget sources minus Program.cs; windows off-screen at Left=-32000; 12 s pump; RTBÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢PNG; PNGs to args[0] or harness root). No interactive desktop here ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â all gadget "screenshots" are RTB renders. Snap: Threshold 18 / Gap 6 / vOver,hOver >16. IOCTL_DISK_PERFORMANCE: exact-size 88-byte buffer, bytes @56/64. wlanapi: opcode 7; profileName length @32, WCHARs @36; state connected=5; iface stride 532. AdapterInfo: 5-min WMI cache, Pending flag feeds the options rebuild. Risky on user hardware (unverifiable here): dual-Xeon NUMAÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢socket assumption (1 node/socket unless SNC), SSID struct stride, drives IOCTL permission path.

---

## Task T8: Round 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â per-monitor snap, hover legend, drag-by-text, instant menu, CPU temps/sockets, network one-liners

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span> (code done + render-verified + smoke-tested; awaiting user desktop test before merge)
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 03-12-2026 00:42:48
- **Last Updated**: 03-12-2026 01:03:00
- **Time Spent**: 20m
- **Branch**: [`feat/ai-round-5-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-5-feedback)
- **Commit(s)**: pending
- **Blockers**: none
- **Findings & Notes**:
  - General a: `Snap.cs` magnets restricted to the monitor the gadget overlaps most (`OwnMonitor`); spanning windows stay magnets (overlap > 1/8 monitor area).
  - General b: `LineGraph` hover legend (tooltip with each series' value at hovered time; hidden while dragging).
  - General c: `TickList` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the item TEXT drags (no handle); tooltip = label + "Drag to reorder".
  - General d: right-click menu opens on right-button **down**.
  - CPU a: P = light blue, H = white, E = green (number shares the color).
  - CPU b: per-CORE temps need a kernel driver; best-effort `MSAcpi_ThermalZoneTemperature` (root\WMI, 10 s bg refresh) mapped zoneÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢group; right of % (works non-elevated here: TZ00=28ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â°); hidden when BIOS exposes none.
  - CPU f/d: per-socket lines `CPU0: 8 P-cores, 4 E-cores, 8 threads` / `CPU0: 1733 MHz  MEM: 3600 MHz`; sockets = groups (`logical/64`); MEM from `Win32_PhysicalMemory.ConfiguredClockSpeed` (5-min cache).
  - CPU e: compact rows (FontSize 11, no margins, cols 34/auto/auto/34/30).
  - Drives: per-drive graph height = `cfg.GraphHeight`; options checked-lookup normalized (`C:\` vs `C::`); counters physical-IOCTL-first (matches Task Manager; NTFS write-cache note); "Aggregated" header + compact ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ (same in Network).
  - Network: `Interfaces` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `List<string>?` (**null=auto, empty=explicit none**); All/None/Sort removed; saved order kept; one-line rates with compact `Fmt.LinkSpeed` (100G/2,5G/100M); ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ refresh + Hyperlink IPÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢myip.com; link speed re-read every 1 s.
  - Build 0 errors ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â5; render harness OK; smoke: 4/4 alive 6 s; published framework-dependent to `bin\`.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (03-12-2026 01:03:00) CPU temps: socket ACPI temp on each core row acceptable (true per-core needs a driver)? Shown on your Xeons?
- [ ] (03-12-2026 01:03:00) Drives rates physical-first; Explorer 1,9 GB/s bursts are RAM-cached so disk counters read lower ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â OK?
- [ ] (03-12-2026 01:03:00) Network link units compact ("100G") ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â OK?
- [ ] (03-12-2026 01:03:00) Merge to main + GitHub releases when you confirm testing.

**Confirmed (user provided):** None yet.

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Snap: magnets limited to current monitor; spanning windows kept
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â LineGraph hover legend
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â TickList drag-by-text (drives + network options)
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Context menu instant (right-button-down)
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU P=blue / H=white / E=green (number too)
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU temperature column (ACPI zone best-effort)
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU per-socket header lines + MEM MHz
- [x] S8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CPU compact rows
- [x] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives per-drive graph height from options
- [x] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives options checked-state fix (NormKey)
- [x] S11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Drives counters physical-first
- [x] S12 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â "Aggregated" header + compact values (drives + network)
- [x] S13 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network none/auto semantics + no buttons + order kept
- [x] S14 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Network one-line rates, compact link units, ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ + clickable Ext IP
- [x] S15 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build + render + smoke + framework-dependent publish to bin\

### Full Context Notes for AI Agents

> **Purpose**: resume context without other history.

- Branch `feat/ai-round-5-feedback` (from round-4 tip `5755c1a`). NOTHING merged to main yet ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â user must confirm after testing.
- `Snap.cs`: `Apply` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `OwnMonitor` most-area; `OtherWindows(self, monRect)` skips own PID/tool/cloaked/shell classes, uses DWM frame bounds; Threshold 18 px, Gap 6 px.
- `LineGraph.cs`: `_tip` ToolTip (`Placement=Mouse`); sample index from x via `Capacity` fill-offset.
- `TickList.cs`: row = CheckBox + TextBlock; drag armed after min distance; `DataObject(typeof(TickEntry), e)`.
- `GadgetWindow.cs`: `OnMouseRightButtonDown`ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢open; clamp uses `Int32Rect.X/.Y` (NOT Left/Top).
- `CpuMeter/Sampler.cs`: `CoreStat(Pct,ClockMhz,Kind,TempC=NaN)`; `ProcInfo(Name,PCores,ECores,Threads,EffMhz)`; `_zoneTemps` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `logical/64`; ternary tuple needs named literals `(p: 0, e: 0, mhzSum: 0UL, mhzN: 0)`; `_ordered` = P-core, its threads, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦, then E.
- `CpuMeter/MainWindow.cs`: `_procRows` + `_speedLine`; row tuple `(idx,bar,mhz,pct,temp)`; temp col width 30.
- `NetworkMeter/Settings.cs`: `List<string>? Interfaces` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â null=auto, empty=none (pre-r5 empty lists revert to auto ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â user must re-pick "none").
- `NetworkMeter/MainWindow.cs` root order: title, `_extGrid`(ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³+ExtIP), `_ifRows`, `aggrHdr`, `totalsRow`, `_graph`.
- `DrivesMeter/Sampler.cs`: `Counters()` PhysicalÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢VolumeÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢perf; `MainWindow` `_aggrRow` rows header/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼; `OptionsWindow` `NormKey`.
- Verification: vis harness `c:\temp\ai_artifacts\20261202_233234_round4-verify\vis`; outputs `c:\temp\ai_artifacts\20261203_005543_round5-verify\shots3\`.
- Publish: `dotnet publish src\X\X.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o bin`.

---

## Task T7: Round 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â icons in taskbar+exe, wifi icon, fonts, snap edges, graphs, tick-lists

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 02-12-2026 23:25:51
- **Last Updated**: 02-12-2026 23:25:51
- **Time Spent**: 0m
- **Branch**: [`feat/ai-round-4-feedback`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-4-feedback)
- **Commit(s)**: [97a89df](https://github.com/HectorBravo/gadgets/commit/97a89df), [d3e9b10](https://github.com/HectorBravo/gadgets/commit/d3e9b106a5859c485be02759f34ad29cc7f4875a) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â **awaiting user test of `bin\` before merge to main**
- **Blockers**: none
- **Findings & Notes**:
- User tests from `bin\` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â publish **framework-dependent** single-file exes there (NOT self-contained): 0.3ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ0.6 MB each (was 154 MB self-contained). All 4 smoke-tested (launch + 4 s alive, killed by recorded PID only).
- Taskbar icon root cause: `Window.Icon = DrawingImage` never converts to the shell's HICON. Fixed via `Icons.Raster()` (RenderTargetBitmap 32ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â32). Explorer file icon: real `.ico` (16/32/48 BMP + 256 PNG) generated by `tools/icon-gen` and embedded via `<ApplicationIcon>` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â regenerate with `dotnet run --project tools/icon-gen -- <repo-root>` after touching `Icons.cs`.
- Off-screen render harness re-verified the look (c:\temp\ai_artifacts\20261202_233234_round4-verify\shots\*.png): P/E/H chips correctly colored (P white, H light blue, E green, order P1,H2,ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦,P15,H16,E17-E20), wifi icon, per-interface graphs with SHARED y-scale (54,33KB/s ceiling everywhere), totals above the aggregate graph, tick-lists render with handles + checks.
- Found & fixed during visual check: Drives "Aggr Reads / Aggr Writes" overlapped at the bigger font ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ now two lines.
- Drives `Sampler.GraphLen` 160ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢600 so the 30 sÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦10 min history slider is honored on drives graphs (rings 600 doubles/drive ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â trivial).

### User Confirmations

**Pending (awaiting user response):**

- [ ] (02-12-2026 23:34:51) Taskbar/Explorer icons: verify on your desktop (cannot render taskbar headless) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â each gadget button + exe file icon should now show.
- [ ] (02-12-2026 23:34:51) Snap behavior on your monitors (top/right edges with the 6 px separation, snap to other windows) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â code fixed but needs a real drag test.
- [ ] (02-12-2026 23:34:51) Right-click opens the menu on right-BUTTON-DOWN now (instant) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â confirm it feels right and doesn't fight the submenus.
- [ ] (02-12-2026 23:34:51) CPU chip format "P 12" (letter + space + number, both colored) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â was this what you meant by "separate the E/P/H from the number"?
- [ ] (02-12-2026 23:34:51) Drives "Aggr Reads / Aggr Writes" now on TWO lines (overlap at the bigger font) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â OK?

### Subtasks / Plan

- [x] S1 Icons: WiFi glyph for Network + `Icons.Raster()` (DrawingImageÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢BitmapSource) so Window.Icon survives HICON conversion (taskbar)
- [x] S2 Embed real `.ico` in each exe (tools/icon-gen + ApplicationIcon in csproj)
- [x] S3 Fonts: bump body label/value sizes to Theme.Body (13) across Cpu/Drives/Network (clock untouched)
- [x] S4 CPU core chip: kind letter + space + number, BOTH colored by kind (P white / E green / H blue)
- [x] S5 Network graphs: per-if graph Capacity+Height follow settings (GraphHeight/history slider) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 2-min default axis
- [x] S6 Network: shared y-scale (FixedMax forces min 0) aggregate ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â per-interface
- [x] S7 Network: totals ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ row moved just above the aggregate graph
- [x] S8 Drives: HistorySeconds setting (default 120) + history slider 30ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ600 + trim graph arrays
- [x] S9 TickList control (checkbox + drag-drop reorder) in GadgetCore
- [x] S10 Drives Options: TickList of all fixed/removable drives (no typing, no dupes, ordered)
- [x] S11 Network Options: same TickList (keep All/None + sort buttons)
- [x] S12 Build all + off-screen render verification + publish FDD to bin\ + push

### Full Context Notes for AI Agents

> Self-contained knowledge base to resume without other context.

**Already in working tree (uncommitted when this task started)** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â do not redo: Snap.cs (monitor edges snap INSIDE with Gap; OtherWindows() magnet via EnumWindows+DWM frame bounds, skips tool/cloaked/shell windows and own pid), GadgetWindow.cs (PreviewMouseRightButtonDown ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ OpenMenu() instant; opacity change re-arms snapping via Dispatcher.BeginInvoke settle), LabeledSlider.cs (max-label spacing guard, max always rendered).

**Icons**: all four MainWindow.cs set `Icon = Icons.X` but X is a DrawingImage ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â WPF's taskbar HICON conversion is unreliable for DrawingImage (user sees no taskbar icon). Fix = `Icons.Raster(ImageSource)` returning a RenderTargetBitmap (32ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â32, transparent bg, UI thread); use in all four windows. For the **exe file icon**: tools/icon-gen (WPF console referencing GadgetCore, [STAThread]) writes per-gadget `.ico` with 16/32/48 BMP(32bpp BGRA + AND-mask) + 256 PNG entries; add `<ApplicationIcon>app.ico</ApplicationIcon>` to the 4 gadget csprojs; commit tool + generated icos.

**TickList** (`src/GadgetCore/TickList.cs`): StackPanel of rows (CheckBox + label). Entry(Key,Label,Checked); public SetItems/Entries/SetAll/SortBy + OnChanged callback; drag reorder: row MouseMove past SystemParameters.MinimumHorizontalDragDistance ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ DoDragDrop(entry), row AllowDrop, DragOverÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Move, DropÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢reorder. Light theme via MenuStyle. Drives options: DriveInfo.GetDrives() Fixed+Removable, key "C:", label "C: Vol (Fixed, 931 GB)"; OnChanged ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ cfg.Data.Slots = checked keys in order, Save. MainWindow.ActiveSlots() keeps skipping legacy "off". Network options: same control; keep Select all/None + Name/Link-speed sort buttons.

**Fonts**: Theme gets `public const double Body = 13;`. Bump: Cpu mem lines 11ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body, clock 12ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body, core rows 10.5ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢12 (chip col 32ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢36); Network totals/ext/speed/rates 11ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body, nameLine 12ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body; Drives aggr 11ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body, usedFree 11ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body, rwLine 11ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Body, totalLine set Body; name/pct 13 stays. Clock gadget untouched.

**Network graphs**: IfBlock `_graph` had `Capacity=600` fixed ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ per Update set `_graph.Capacity = capSeconds` and `Height = clamp(GraphHeight,30,240)`; aggregate graph `Capacity = cap` too. Shared y-scale: compute global max across all per-if trimmed series + aggregate series each tick ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ FixedMax on every graph; LineGraph.OnRender must force min=0 when FixedMax set. Totals ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ row: remove from after header; insert just before `_graph`.

**CPU chip**: Run(kindChar + " ") + Run(number), BOTH colored kindBrush.

**Drives history**: DrivesSettings gets `double HistorySeconds { get; set; } = 120;` + options LabeledSlider(30,600,10," s") + MainWindow trims aggregate snapshots and per-drive hist to cap; graph Capacity = cap (was Sampler.GraphLen).

**Verification**: rebuild vis harness in this session's ai_artifacts folder (WPF csproj compiling GadgetCore sources + gadget sources minus Program.cs; instantiate each MainWindow, pump dispatcher ~9 s, RenderTargetBitmap the window Content ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ PNG). Capture cpu/drives/network (+options windows).

**Publish**: `dotnet publish src\<P>\<P>.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o bin` for the 4 gadgets (runtime-dependent single exe).

**Do NOT merge to main** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â user tests bin\ first. Push branch only.

---

## Task T6: Review round 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â update-check change, P/E/H cores, icons, taskbar, graph/layout fixes

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 02-12-2026 07:37:18
- **Last Updated**: 02-12-2026 08:14:00
- **Time Spent**: 40m
- **Branch**: [`feat/ai-review-round-3`](https://github.com/HectorBravo/gadgets/tree/feat/ai-review-round-3)
- **Commit(s)**: [53b4530](https://github.com/HectorBravo/gadgets/commit/53b4530aba076bf49a6dea9150d28f6c987c99e1), [d993fe4](https://github.com/HectorBravo/gadgets/commit/d993fe4), [1a2402d](https://github.com/HectorBravo/gadgets/commit/1a2402de9f177de6b445c19c105db1edb8ca9a13), merge [03a268e](https://github.com/HectorBravo/gadgets/commit/03a268e)
- **Blockers**: none
- **Findings & Notes**:
- **OFF-SCREEN RENDER HARNESS** works (c:\temp\ai_artifacts\20261202_073718_round3\vis): builds the real gadget windows in-process, pumps the dispatcher ~9 s, renders ContentHost via RenderTargetBitmap ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ PNGs; inspected cpu/drives/network/clock. Desktop capture is impossible in this session (GDI/WPF/PrintWindow all black ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â no interactive desktop).
- CPU topology (Win11 24H2 build 26100+): GetLogicalProcessorInformationEx(RelationProcessorCore=0) entries are LPI_PROCESSOR_CORE_RELATION: byte@8=Version, byte@9=EffectiveClass, u16 group@24, u64 group-local affinity mask@32. Verified empirically: P cores {0,1}ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦{14,15} class 1; E cores {16}ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦{19} class 0. RelationAll(0xFFFFFFFF) probe returns size=0 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â do NOT use. Classic layout (count@8 + {number,group} array@16) kept for builds <26100.
- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- True swap = pagefile via WMI Win32_PageFileUsage (AllocatedBaseSize/CurrentUsage MB), background refresh every 10 s (System.Management package). Verified: 96 MB / 63,48 GB (65000 MB alloc).
- Drives per-drive graphs were empty because the ring-cleanup built key letter.TrimEnd("\"")+":" from already-colon slots ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "C::" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ purged every tick. Fixed with normalized HashSet comparison.
- Menu popup behavior (hover-only submenus, no overlap) cannot be rendered off-screen ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â needs user desktop check.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (02-12-2026 07:37:18) #7 slider design (re-ask): ticks on the track + min/max/intermediate numbers under the bar + current value under the thumb ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â OK?

**Confirmed (user provided):**

- (02-12-2026 07:37:18) Colors decision ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ correct as implemented.
- (02-12-2026 07:37:18) 236-DIP fixed width decision ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ correct.
- (02-12-2026 07:37:18) Update check ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ must offer update when local build time DIFFERS from the gadget's latest GitHub release (newer or older), per nvidia_app strategy.
- (02-12-2026 07:37:18) Drive-label color decision ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ correct.
- (02-12-2026 07:37:18) Interface picker decision ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ good.
- (02-12-2026 07:37:18) CPU core classes ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ WRONG: label each row's index with P / E / H (P core, E core, hyperthread) in Theme colors, and order rows: P-core, its thread, next P-coreÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦ then E-cores (original gadget order).

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â UpdateService: "different than latest release" check (ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±30 min tolerance)
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â MenuStyle: submenus open only on hover (template via XAML, IsSubmenuOpen binding) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â fixes auto-open/overlap
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetWindow: ShowInTaskbar=true (system menu/Close/Move from taskbar) + test-position env hook
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Icons: crisp descriptive CPU/drive/network/clock icons (header Image + Window.Icon/taskbar)
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CpuMeter: P/E/H classification + original ordering; Commit line; true Swap (GetSystemInfo); thinner taller bars; mhz right next to %; wider bar; InvalidateVisual on fraction change (bar-disappeared bug)
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â NetworkMeter: per-interface graph; totals indicator row (ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ aggregate)
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DrivesMeter: graphs showing data (verify volume IOCTL); layout Used+Free / Total+bar on one line
- [x] S8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build all 4 + screenshot verification (launch new builds, capture PNGs, iterate until matching the spec)
- [ ] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Menus screenshot check (BLOCKED: popups need an interactive desktop; user to verify) (submenus not open at right-click)
- [ ] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Docs + commit/push + releases (self-contained, all four) + merge to main + delete branch + final log

### Full Context Notes for AI Agents

**Round-3 requirements (from user, 02-12):**
- Decisions: 1,2,4,6 approved; 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ update check = timestamps DIFFERENT (not newer-only); 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ P/E/H prefix on core index + order P,thread,P,threadÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦,E after.
- New: descriptive icons (CPU/drive/network) header top-left + taskbar; Network totals indicator row.
- Bugs: a) submenus open+overlap at right-click (MenuStyle template trigger opens PART_Popup on Role=SubmenuHeader ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â must bind IsSubmenuOpen); b) taskbar buttons (currently ShowInTaskbar=false); CPU: Swap row shows committed bytes (keep as Commit on next line; real swap = GetSystemInfo ulTotalPageFile-ullAvailPageFile), core bars disappeared + make thinner, mhz right of bar next to pct (mhz before pct), wider bars; Network: no per-interface graphs (add); Drives: graphs show no data (check VolumeCounters IOCTL), 4-line layout wrong ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ Used+Free one line, Total+bar second line.
**Screenshot verification MANDATORY** (user asked explicitly). Launch built exes with env GADGET_TEST_XY="x,y" (GadgetWindow reads it), capture via PowerShell CopyFromScreen + GetWindowRect, inspect PNGs. Kill only launched PIDs.
**Toolchain:** .NET 8 (8.0.428), gh CLI. Build: dotnet build src\<Proj>\<Proj>.csproj -c Release. Releases: .\release-csharp.ps1 -SelfContained -NotesFile <file> ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ tags <gadget>/<stamp>-sc. UpdateService tag prefix match + asset[0].
**Sampler topology:** GetLogicalProcessorInformationEx(RelationAll) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ RelationProcessorCore groups {group,count,processors[],effClass after array}. effClass>=128 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ P, <128 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ E (Intel ADL: P=166/167, E=0..3); no eff ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ SMT>1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ P only. Order: P-groups (each: core then siblings), then E-groups. Verify on this machine with a console harness (this box: Xeon? check counts).
**Drives:** DriveInfo.Name = "C:"; VolumeCounters CreateFileW(\\.\C:,0,...) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ IOCTL 0x00070020 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â verify with harness that bytes/s > 0 under activity; graphs got no data per user.

---
## Task T5: Windows Restart Manager registration for all 4 gadgets (auto-relaunch after reboot)

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 02-12-2026 06:16:01
- **Last Updated**: 02-12-2026 06:17:58
- **Time Spent**: 18m
- **Branch**: [`feat/ai-gadget-application-restart`](https://github.com/HectorBravo/gadgets/tree/feat/ai-gadget-application-restart)
- **Commit(s)**: [da94821](https://github.com/HectorBravo/gadgets/commit/da948214491f19a1fd013e3bec8494cc36b659ce) (code), [790b664](https://github.com/HectorBravo/gadgets/commit/790b6640e2d2cb96c424550a42790b53cc7a04b1) (merge ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ main)
- **Blockers**: none
- **Findings & Notes**:
  - Port of the `nvidia_app` T53 feature: makes each gadget "restartable" so Windows relaunches it after a reboot / Windows Update via `kernel32!RegisterApplicationRestart`.
  - **DRY design**: all 4 gadgets (`CpuMeter`, `DigitalClock`, `DrivesMeter`, `NetworkMeter`) share one `GadgetApplication` (constructed once per process in each `Program.Main`), so the registration lives in `GadgetCore` (`ApplicationRestart.Register()`) called from `GadgetApplication`'s constructor ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â zero changes to the four `Program.cs` files, exactly one registration per process.
  - Flags: `RESTART_NO_LOGOFF | RESTART_NO_HIBERNATE` (same as nvidia_app) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â back on reboot/shutdown/update; a quiet sign-out or hibernate does not relaunch; crash/hang recovery still restarts. NULL cmd line ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ Windows appends `/Restart` (gadgets ignore it, open normally). Wrapped in `try/catch` so registration never breaks startup.
  - **Build:** all 4 gadget projects `dotnet build -c Release` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ **0 errors, 0 warnings**.
  - **Runtime/reboot verification:** not yet run (needs a live reboot on the target box, same caveat as nvidia_app T53). Requires the OS sign-in option "Automatically save my restartable appsÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦" to be enabled.
  - **Base/branch isolation:** this was built on a **separate `git worktree` off `main`** because the primary working tree is on `fix/ai-ntp-clock-jump-crash` with **uncommitted T4 WIP** (`src/GadgetCore/SntpClient.cs`) and `tmp_ntptest/`. That branch and its WIP were **not touched**. Note `main` here does NOT yet contain T4's commits (`cff8596`, `17b4b54`).
### User Confirmations

**Pending (awaiting user response):**

None yet.

**Confirmed (user provided):**

- (02-12-2026 06:16:01) "Add the same feature to the gadgets in the repo D:\Repos\gadgets" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ (implemented + built on an isolated worktree off main).
- (02-12-2026 06:17:58) "Merge feat/ai-gadget-application-restart into main now (no release), or leave for review?" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Merge into main now (no release), then sync the AI branch ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â like last time"

### Subtasks / Plan

- [x] Subtask 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Explore repo; pick DRY design (shared `GadgetApplication` ctor).
- [x] Subtask 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Add `src/GadgetCore/ApplicationRestart.cs`; call `ApplicationRestart.Register()` from `GadgetApplication` ctor.
- [x] Subtask 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build all 4 gadgets ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ 0/0.
- [x] Subtask 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Committed on the AI branch + `git push -u` (`b35b9b8` log, `da94821` code).
- [x] Subtask 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Merged into `main` (`790b664`) + final log; **no** release run (per user).

### Full Context Notes for AI Agents

> Self-contained recovery notes.

- **Repo:** `D:/Repos/gadgets` (remote `https://github.com/HectorBravo/gadgets.git`). C#/.NET 8 WPF (`net8.0-windows`). 4 gadgets + shared `src/GadgetCore` (ns `HectorBravo.Gadgets.Core`). No root `AGENTS.md`; no project-map freshness mandate.
- **Entry points:** each gadget `src/<G>/Program.cs` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `public static class Program` with `[STAThread] public static void Main()` doing `var app = new GadgetApplication { ShutdownMode = ShutdownMode.OnExplicitShutdown }; app.Run(new MainWindow());`.
- **Change (on worktree branch):**
  1. NEW `src/GadgetCore/ApplicationRestart.cs`: `[Flags] public enum RestartFlags` (NoCrash 0x1, NoReboot 0x2, NoHibernate 0x4, NoShutdown 0x8, NoLogoff 0x10, NoHang 0x40) + `public static class ApplicationRestart` with `[DllImport("kernel32.dll", CharSet=CharSet.Unicode)] private static extern int RegisterApplicationRestart(string?, RestartFlags)` and `public static void Register()` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `RegisterApplicationRestart(null, NoLogoff|NoHibernate)` in `try/catch`.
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
  - **Crash root cause CONFIRMED**: `TimeSync.ApplyOffset` called Win32 `SetSystemTime()` with an unvalidated NTP offset. Event log shows the OS clock jumped to **year 2096** (Kernel-Power 41 + EventLog 6008 logged at 23/11/2096). Chrome's Preferences sessions event_log timestamps confirm: crash events at 15649002275654012 (= 2096-11-23). A bogus/huge clock step destabilises kernel drivers/cert validation ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ two hard crashes; post-reboot cert errors were residual clock skew.
  - **Fix**: (a) `SntpClient` now validates reply version/LI/stratum, rejects Kiss-o'-death, verifies Origin field matches our transmit (RFC 4330), refuses implausible server timestamps; (b) `TimeSync.ApplyOffset` hard-caps at ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±15 min, delegates to `w32tm /resync /force` (SYSTEM service with its own clamps); direct `SetSystemTime` only for small validated offsets + year range check.
  - **Tab rescue verdict**: Chrome rollback CANNOT restore tab groups ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â live group metadata is never persisted in `Sessions/Tabs_*` files (byte-pattern search: zero group markers); the crash prevented the good snapshot (post-crash restore had `tab_count:0, window_count:1`). Fallback executed per user instruction: exported **186 URLs** from the 21:08 pre-crash snapshot + parkHistory remnants + full History DB (14.8k) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `tmp_tabrescue/open_tabs_snapshot.csv` + `tabs_rescue_all.{json,html}`.
  - Session Buddy IndexedDB stores only tab screenshots (no URLs); its LES db holds a small compressed parkHistory blob (~3 entries readable).
  - **(02-12-2026, resumed session) Residual bug found by verification test**: `NtpTicksEpoch` in SntpClient was `621355968000000000` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the Unix 1970 epoch, not `DateTime(1900,1,1).Ticks` (= `599266080000000000`). Every measured offset carried a +2,208,988,800 s (70-year) error ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â harmless only because TimeSync rejected it, but it made sync useless and the sanity check inconsistent. Fixed in [6871c64](https://github.com/HectorBravo/gadgets/commit/6871c64).
  - **Verification evidence (02-12-2026, harness compiling the exact repo sources)**: ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±400 d / ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±72000 d / 15 min+1 s / NaN / ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±Inf offsets ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ ALL "rejected: offset too large" before touching the OS; live `SntpClient.QueryAsync("pool.ntp.org")` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ offset ÃƒÆ’Ã‚Â¢Ãƒâ€¹Ã¢â‚¬Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢0.234 s, rtt 13 ms (was +70 years pre-fix); system clock untouched by tests; all 5 projects rebuild clean; freshly built DigitalClock runs. NOTE: the dev shell is elevated ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ the apply paths (w32tm/SetSystemTime) were deliberately NOT exercised; only reject paths + read-only query.
### User Confirmations

**Pending (awaiting user response):**

- [ ] (24-11-2026 21:53:20) Tab groups are unrecoverable from disk ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â confirm the CSV/HTML export approach is acceptable, or ask whether you want me to attempt Session Buddy's own "Restore" UI first (its saved-session list may still exist in its popup).

**Confirmed (user provided):**

- (24-11-2026 21:47:00) Recovery delivery choice ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Try option 2 first (Chrome rollback), fall back to option 1 automatically if parsing shows the rollback won't carry the groups" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â done: rollback proven impossible, fallback executed.

### Subtasks / Plan

- [x] Subtask 1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Investigate crash cause (event log + code audit)
- [x] Subtask 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Harden SntpClient (reply validation, origin match, kiss-o'-death)
- [x] Subtask 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Harden TimeSync (ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±15 min cap, w32tm delegation, year range guard)
- [x] Subtask 4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Tab rescue analysis: prove rollback viability; extract recoverable URLs (CSV/HTML/JSON)
- [x] Subtask 5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Rebuild all gadgets + verify DigitalClock runs; live-test sync (small offset OK, huge offset rejected) (done 02-12-2026: all 5 build clean, DigitalClock alive, live offset ÃƒÆ’Ã‚Â¢Ãƒâ€¹Ã¢â‚¬Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢0.234 s, all reject paths confirmed)
- [x] Subtask 6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Release new digital-clock version with changelog; merge to main; delete branch
- [x] Subtask 7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Final task log update

### Full Context Notes for AI Agents

**Crash evidence chain**: Kernel-Power 41 / EventLog 6008 stamped 23/11/2096. Chrome Preferences `sessions.event_log` crash entries at ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Âµs-1601 timestamps = 2096-11-23; post-crash restore had `tab_count:0, window_count:1` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ tabs lost because the good in-memory state died with the crash and Chrome restored an empty session. Old code applied ANY offset via SetSystemTime with no bounds check.

**New code**:
- `src/GadgetCore/SntpClient.cs`: LIÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â 3, VNÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€šÃ‚Â¥2, modeÃƒÆ’Ã‚Â¢Ãƒâ€¹Ã¢â‚¬Â Ãƒâ€¹Ã¢â‚¬Â {1,4}, stratum 1..15 (KoD code shown), Origin(24-31) within ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±60s of our transmit, T2/T3 within ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â±365d of local. Offset formula unchanged.
- `src/GadgetCore/TimeSync.cs`: `ApplyOffset` returns string outcome. MaxSafeOffset=15min ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ reject; else try `w32tm /resync /force` (null=success); fallback direct SetSystemTime with yearÃƒÆ’Ã‚Â¢Ãƒâ€¹Ã¢â‚¬Â Ãƒâ€¹Ã¢â‚¬Â [1970,2106].
- Caller: `src/DigitalClock/MainWindow.cs SyncTimeAsync` prints `{offset}s ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â {outcome}`.

**Build/test gotchas**: `dotnet build` can report success while emitting a STALE dll (string-search the dll for a new literal to verify; `-t:Rebuild`; if bin\Debug vanishes, plain `dotnet build` recreates). Console test project must be `net8.0-windows` + `UseWPF=true`. Kill gadget processes before building (they lock GadgetCore.dll).

**Tab rescue artifacts** (`D:\Repos\gadgets\tmp_tabrescue\`, git-untracked): `backup/` Chrome Sessions copies; `les/`+`idb/` Session Buddy db copies; `rescue_tabs.py` extractor (`py tmp_tabrescue\rescue_tabs.py`); deliverables `open_tabs_snapshot.csv` (186 URLs, junk-filtered), `tabs_rescue_all.json/html` (14.8k incl. History).

**Next**: live-test sync ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ publish digital-clock release only ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ final log + merge to main + delete branch.

---

## Task T3: Review round 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â 21 global + 17 gadget-specific fixes

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span>
- **Created**: 24-11-2026 04:21:45
- **Last Updated**: 24-11-2026 10:07:00
- **Time Spent**: 6h 5m
- **Branch**: [`feat/ai-gadget-review-round-2`](https://github.com/HectorBravo/gadgets/tree/feat/ai-gadget-review-round-2)
- **Commit(s)**: [d3f8171](https://github.com/HectorBravo/gadgets/commit/d3f8171), [b210543](https://github.com/HectorBravo/gadgets/commit/b210543), [8b49fbe](https://github.com/HectorBravo/gadgets/commit/8b49fbe); merged to main as [ae64659](https://github.com/HectorBravo/gadgets/commit/ae64659)
- **Releases**: self-contained stamp 20261124_1005 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â cpu-meter, drives-meter, network-meter, digital-clock (all with full changelog notes)
- **Blockers**: none
- **Findings & Notes**:
  - User reviewed the 4 C#/WPF gadgets and reported 21 global issues + gadget-specific issues (Drives 9, Clock 2, Network 5, CPU 3). All implemented in one pass; user asleep ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ best-judgement choices recorded below for confirmation tomorrow.
  - **User clarification (during task)**: percentage values currently color-coded by load (CPU total %, per-core %, drive used %, RAM/Swap %) KEEP their current green/yellow/red colors ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â NOT switched to light blue.

### User Confirmations

**Pending (awaiting user response):**

- [ ] (24-11-2026 04:21:45) #13/#20: gadget title ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ white+bold; labels (Used:/Free:/Total:/Int. IP/Ext. IP/RAM/SwapÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ white; values ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ light blue (#87cefa), EXCEPT percentage-of-load values which keep the green/yellow/red ramp. Digital Clock keeps all its current colors. Confirm?
- [ ] (24-11-2026 04:21:45) #17 fixed width: ~236 DIP content width (ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€¹Ã¢â‚¬Â  Drives Meter at 100%, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€¹Ã¢â‚¬Â 250 window px incl. border); height auto-fits; Scale multiplies everything. Confirm exact width?
- [ ] (24-11-2026 04:21:45) #16 auto-update: flashing light-blue line at the BOTTOM of the gadget body; click ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ download zip ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ PS helper swaps + relaunches. No elevation; if exe folder isn't writable the swap fails and the line stays for retry. OK?
- [ ] (24-11-2026 04:21:45) Drives #9 volume labels ("Datos", "Multimedia"): same font size as drive letter (13), white. Confirm color?
- [ ] (24-11-2026 04:21:45) CPU #3 core classes via GetLogicalProcessorInformationEx: physical cores = white, E-cores = green, threads = light blue; on non-hybrid CPUs everything shows as normal (white). OK?
- [ ] (24-11-2026 04:21:45) Network #4: checkboxes + All/None buttons + Up/Down ordering saved in config; Auto mode kept. OK?
- [ ] (24-11-2026 04:21:45) #7 slider marks: ticks on the track + min/max/evenly-spaced intermediate numbers under the bar + current value under the thumb. OK?

**Confirmed (user provided):**

- (24-11-2026 04:30:00) Percentage-of-load colors (CPU load, drive usage %, RAM/Swap %) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "keep the colors as they are now" (green/yellow/red ramp), not light blue.

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetCore: Theme (white bold title, white labels, light-blue values, keep Usage() ramp) + light menu/window styling (#3, #13, #20)
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetCore: unify ConfigStore<T:BaseSettings> (fix double-store overwrite), defaults AlwaysOnTop=false / Opacity=1.0 / opaque panel, ResizeMode=NoResize + SizeToContent, fixed width, LayoutTransform scale ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ window resizes (#1, #2, #5, #8, #11)
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetCore: live "magnet" snap with small separation gap during drag (#4)
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetCore: LineGraph time-proportional x-axis + ring buffers + graph-height option (#6, #10, #18), freeze fixes (#19)
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetCore: shared OptionsWindow base (light theme, no scrollbars, uniform tab size) + LabeledSlider control (#7, #9)
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GadgetCore: update-available flashing light-blue bottom line + apply/relaunch (#16), immediate menu open (#15)
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DrivesMeter: "C" without colon; per-drive graphs (default on); aggregate reads+writes graph plotting + Aggr Reads/Writes rows; fix 0 rates (#D1ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ#D4)
- [x] S8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DrivesMeter: rate unit Auto/GB/s/MB/s/KB/s (4 sig digits w/ dot); bar under Free line aligned FÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢%; read green / write yellow (text+icon+lines); label size (#D5ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ#D9)
- [x] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â DigitalClock: SNTP "Sync time" icon+text, NTP server option (pool.ntp.org); seconds light blue like HH:MM (#C1, #C2)
- [x] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â NetworkMeter: link speed own line in light blue; rate unit setting; upload green / download yellow; All/None + ordering; Ext IP before first interface (#N1ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ#N5)
- [x] S11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â CpuMeter: cores numbered from 1, "Core n" text replaced by per-core effective MHz; core/thread/E-core label colors (#P1ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ#P3)
- [x] S12 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Efficiency pass: reuse visual tree instead of rebuilding each tick, ring buffers, cheap sampling (#18, #19, #21)
- [x] S13 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Build all 4 Release clean + smoke run
- [x] S14 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Docs/CHANGELOG, commit+push, publish releases (self-contained), merge to main, delete AI branches

### Full Context Notes for AI Agents

**Repo/toolchain:** `D:\Repos\gadgets`, remote `https://github.com/HectorBravo/gadgets`. .NET SDK 8.0.428, gh 2.105.0. No solution; each gadget csproj ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `..\GadgetCore\GadgetCore.csproj` (net8.0-windows, UseWPF, code-built WPF, no XAML). Build: `dotnet build src\<Proj>\<Proj>.csproj -c Release`. Releases: `.\release-csharp.ps1 [-SelfContained]`, tag `<gadget>/<yyyyMMdd_HHmm>[-sc]`; UpdateService compares release PublishedAt vs exe LastWriteTime.

**Root-cause map:**
- #2 opacity: PanelBg had alpha 235 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ panel translucent even at Window.Opacity=1. Fix: opaque panel, translucency only via Window.Opacity.
- #8/#14 settings lost / toggles stop working: base ctor got a SECOND `ConfigStore<BaseSettings>("Name")` while the gadget held `ConfigStore<TDerived>("Name")` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â same file, last writer wins ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ fields wiped (e.g. ShowSeconds). Fix: `GadgetWindow<T> where T : BaseSettings` with ONE store shared by gadget + base.
- #3 menus unreadable: dark ContextMenu bg + default Aero item templates ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ white selection bar / white-on-white submenus. Fix: explicit light styles (white-ish bg, black text) for ContextMenu/MenuItem (all roles)/Separator applied app-wide + light Options windows.
- #6 graph fills width early: `x = w*i/(count-1)`. Fix: map over configured time capacity so N samples occupy N/cap of the width.
- #5/#11/#17: ResizeMode=NoResize, SizeToContent=WidthAndHeight, fixed content width (236 DIP), LayoutTransform instead of RenderTransform ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ window follows scaled size automatically.
- #4/#12/#15: live snap during drag (mouse move + SetWindowPos) with ~6px separation; menu opened immediately on MouseRightButtonUp with `IsOpen=true`; submenu flip near right edge fixed once window rect matches visual size (LayoutTransform).
- #19 frozen network graph: exceptions during enumeration + full UI rebuild each tick; fix robust sampling + in-place updates.
- #21 efficiency: keep TextBlock references and update Text only; Ring<T> buffers instead of List.RemoveAt(0); cache volumeÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢disk map + adapter list; one NtQuerySystemInformation call/s.

**Colors decided:** Title = white bold (except Digital Clock unchanged). Labels = Theme.White. Values = Theme.Blue (#87cefa) EXCEPT percent-of-load which keeps Theme.Usage() ramp. Drives read=green, write=yellow; Network upload=green, download=yellow (+graph lines). Menus: bg #FFFFFF, text #000000, hover #E8F2FE, submenu identical.

**Files:** src/GadgetCore/{Theme,Config,GadgetWindow,Snap,LineGraph,UsageBar,Fmt,UpdateNotifier}.cs + new {MenuStyle.cs, OptionsBase.cs, LabeledSlider.cs, Ring.cs, SntpClient.cs}; gadget MainWindow/Sampler/Settings/OptionsWindow ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â4; READMEs.

**State:** branch `feat/ai-gadget-review-round-2` from main @ 45a94ba. Next: rewrite GadgetCore (S1ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œS6), then gadgets (S7ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œS12), build, docs, releases, merge.

---

## Task T2: Migrate all 4 gadgets Rust ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ C#/WPF

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span>
- **Created**: 23-11-2026 12:00:57
- **Last Updated**: 23-11-2026 12:36:24
- **Time Spent**: 18m
- **Branch**: [`feat/ai-rust-desktop-gadgets`](https://github.com/HectorBravo/gadgets/tree/feat/ai-rust-desktop-gadgets) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â reused the existing AI branch (C# work continues here; ahead of origin by 3 commits: `47ee25c` base+CpuMeter, `30c107f` gitignore bin/obj, `9bbd38a` wip checkpoint DrivesMeter partial)
- **Commit(s)**: [cce6324](https://github.com/HectorBravo/gadgets/commit/cce6324) (log resume), [107a4c9](https://github.com/HectorBravo/gadgets/commit/107a4c9) (DrivesMeter UI + NetworkMeter + DigitalClock ports), [a142d27](https://github.com/HectorBravo/gadgets/commit/a142d27) (log), [10cefe9](https://github.com/HectorBravo/gadgets/commit/10cefe9) (release script), [a80759a](https://github.com/HectorBravo/gadgets/commit/a80759a) (-SelfContained mode), [5e7e2f3](https://github.com/HectorBravo/gadgets/commit/5e7e2f3) (remove Rust + docs C# canonical)
- **Blockers**: none
- **Findings & Notes**:
  - **Git history is INTACT** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â the "corrupted history" was only that `ai/AI_TASKLOG.md` was never updated for the C# migration; commits (`47ee25c`, `30c107f`, `9bbd38a`) are all present and recoverable via `git log`. Resumed from those + reading every source file.
  - **Why C#**: Rust/egui gadgets rejected by user ("right click doesn't work, graphs don't work, texts overlapped, dragging broken" + visuals far from reference). Migrated to C#/WPF (net8.0-windows), same proven pattern as `D:\Repos\nvidia_app`.
  - **Status at resume**: `src/GadgetCore` ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦; `src/CpuMeter` ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (reference pattern); `src/DrivesMeter` ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¡Ãƒâ€šÃ‚Â  partial (Sampler+Settings+csproj done; MISSING Program/MainWindow/OptionsWindow); `src/NetworkMeter` ÃƒÆ’Ã‚Â¢Ãƒâ€šÃ‚ÂÃƒâ€¦Ã¢â‚¬â„¢ empty; `src/DigitalClock` ÃƒÆ’Ã‚Â¢Ãƒâ€šÃ‚ÂÃƒâ€¦Ã¢â‚¬â„¢ empty.
  - Rust sources kept at repo root as visual/behavior reference until C# parity confirmed.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (23-11-2026 11:07:00) Migrate all 4 gadgets to C#/WPF, mirroring `D:\Repos\nvidia_app`; keep Rust sources until parity confirmed. ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "migrate to C# as you don't seem to be a good rust developer"

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `GadgetCore` (Config, Theme, GadgetWindow base w/ drag+snap+menu+scale+opacity, LineGraph, Snap IPC, Fmt, UpdateService, UpdateNotifier) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ prior session
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `CpuMeter` full C# port ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ prior session (reference pattern)
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `DrivesMeter` Sampler + Settings + csproj ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ prior session
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `DrivesMeter`: add Program.cs, MainWindow.cs (per-drive Used/Free/Total + ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²read/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼write MB/s + usage bar + aggregated activity graph), OptionsWindow.cs (drive slots C:..off, ShowGraph) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (+ moved UsageBar to GadgetCore so all gadgets share it; fixed missing `using System.Text` in Sampler)
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `NetworkMeter` full port (csproj, Settings, Sampler via System.Net.NetworkInformation, MainWindow per-NIC blocks+graphs+external IP, OptionsWindow) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (Sampler uses NetworkInterface IPv4-stat deltas instead of fragile MIB_IF_ROW2; ExternalIp.cs = hidden powershell api.ipify.org fetcher)
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `DigitalClock` full port (csproj, Settings, Sampler uptime+ISO week, MainWindow big time/date/info lines, OptionsWindow Format/Lines/General) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (uses System.Globalization.ISOWeek + GetTickCount64)
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `dotnet build` all 4; fix compile errors until clean ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ all Release OK (0 errors); fixed NetworkMeter ni.Speed longÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ulong cast + removed unused _openOptions field
- [x] S8 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Push to `feat/ai-rust-desktop-gadgets` (upstream already set) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ pushed; remote tip = local HEAD `107a4c9`, branch synced with origin
- [x] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â GitHub Releases for the C# builds: added `release-csharp.ps1` (framework-dependent + `-SelfContained` single-file modes); published framework-dependent releases tag `<gadget>/20261123_1220`; later self-contained `_1226-sc` removed per user, plus old Rust-era releases (`_1054`, `_0903`) deleted ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ only the 4 C# `_1220` releases remain
- [ ] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Docs + cleanup: deleted all Rust source folders (cpu-meter/, drives-meter/, network-meter/, digital-clock/, gadget-core/) + build_env.bat via `git rm`; rewrote root README to C#/WPF canonical; added per-gadget READMEs under src/; cleaned `.gitignore` of Rust patterns. Commit `5e7e2f3`.

### Full Context Notes for AI Agents

**Build/toolchain:** .NET SDK 8.0.428 working. Build: `dotnet build D:\Repos\gadgets\src\<Proj>\<Proj>.csproj -c Release`. No solution file; each gadget csproj references `..\GadgetCore\GadgetCore.csproj`. All net8.0-windows, UseWPF=true, code-built WPF (no XAML).

**Established C# pattern (mirror GadgetCore + CpuMeter exactly):**
- Namespace root `HectorBravo.Gadgets.<Proj>`; core `HectorBravo.Gadgets.Core`.
- csproj: WinExe, AssemblyName=`<Proj>`, ProjectReference GadgetCore.
- Program.cs: `[STAThread] static Main()` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; app.Run(new MainWindow());`
- `MainWindow : GadgetWindow`. Base ctor `(string snapName, ConfigStore<BaseSettings>)`. CpuMeter passes a *separate* `ConfigStore<BaseSettings>("CpuMeter")` to base AND its own `ConfigStore<CpuSettings>("CpuMeter")`; follow this. Build UI into `ContentHost.Children` (Grid inside scaled Border). Header = Grid [icon | title(Theme.TitleFg bold) | right pct]. `DispatcherTimer { Interval=1s }`ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢Refresh(); also Refresh on Loaded. `OpenOptions = () => { var w=new OptionsWindow(_cfg){Owner=this}; w.Show(); };`. End ctor with `new UpdateNotifier(this, new UpdateService("<slug>","<Exe>.exe"))`.
- Slugs/exes: cpu-meter/CpuMeter.exe, drives-meter/DrivesMeter.exe, network-meter/NetworkMeter.exe, digital-clock/DigitalClock.exe.
- OptionsWindow : Window ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â dark bg `#161a23`, TabControl/TabItems, CheckBox bound to cfg.Data (Checked/Unchecked ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ set + Save).

**GadgetCore API:** ConfigStore<T>(.Data,.Save(),.Path); BaseSettings(X?,Y?,Width=250,Height=430,AlwaysOnTop,Scale,Opacity). GadgetWindow: ContentHost(Grid), OpenOptions(Action?), UpdateLineProvider, OnUpdateClick, SaveGeometry(). Theme: PanelBg,Border,Fg,Muted,TitleFg(#ffd24a),Green(#bfffb2),DeepGreen(#158000),Yellow(#ffe14d),Red,Blue(#87cefa),GraphBg,GridPen,BorderPen; Usage(frac),CoreColors[],Hex(str),fonts Ui/Mono. LineGraph:SetSeries(List<Series>),FixedMax?,LegendFormat(Func<double,string>); Series(Name,IReadOnlyList<double>,Color). Fmt.Bytes/Rate/BitRate. Snap, UpdateService(slug,exe), UpdateNotifier(window,svc).

**UsageBar decision:** currently defined in `HectorBravo.Gadgets.CpuMeter` (MainWindow.cs) as public class with Fraction+Color. MOVE it to GadgetCore (new file `src/GadgetCore/UsageBar.cs`, namespace HectorBravo.Gadgets.Core) so Drives/Network reuse it; delete from CpuMeter and add `using HectorBravo.Gadgets.Core;` there (already imported).

**DrivesMeter (Sampler done):** DriveSample(Letter,Label,Total,Free,ReadBps,WriteBps); Sampler.Sample(IReadOnlyList<string>)ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢List<DriveSample>; Sampler.ActivityHist(List<double> newest-last, GraphLen=160). Settings DrivesSettings{List<string> Slots={"C:"..}; bool ShowGraph}. Active slots = take until first "off", drop empty. MainWindow: header [ÃƒÆ’Ã‚Â°Ãƒâ€¦Ã‚Â¸ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬ÂÃƒÂ¢Ã¢â€šÂ¬Ã…Â¾ "Drives"]; per-drive block `C:`+right %badge, `Used: x  Free: y`, `Total: z`, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²read MB/s ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼write MB/s(Yellow), thin UsageBar; bottom aggregated activity LineGraph(LegendFormat=Fmt.Rate) from ActivityHist. OptionsWindow: Drives tab (5 slot TextBoxes ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ uppercase letter or "off"), General tab (ShowGraph).

**NetworkMeter (port from network-meter/src):** Settings NetworkSettings{List<string> InterfaceNames=new(); double GraphHeight=70; int HistorySeconds=120; int ExternalRefreshMinutes=5}. Empty names = auto(all up non-loopback). Sampler via System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces(): Name/Description, OperationalStatus==Up, Speed(bps), Type!=Loopback, GetIPv4Statistics().BytesReceived/Sent for rate deltas, UnicastAddresses where AddressFamily==InterNetwork for internal IPv4. Rates = delta/elapsed. External IP: background hidden powershell `Invoke-RestMethod https://api.ipify.org`, cache, ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ button + auto every N min. MainWindow: ScrollArea(StackPanel) per-NIC blocks (name header +(speed), Int.IP value +(down)red, row ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²Mbit/s Yellow ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼MB/s Green, LineGraph h=GraphHeight two Series TX#ffe14d/RX#bfffb2); bottom Ext.IP + ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³. OptionsWindow: Interfaces tab (Auto radio + checkbox list w/status), General tab (graph height/history/refresh sliders).

**DigitalClock (port from digital-clock/src):** Settings ClockSettings{bool Use12h,ShowSeconds=true,ShowDate=true; WeekdayPos Weekday=None; bool ShowDayOfYear=true,ShowWeek=true,ShowQuarter=true,ShowUptime=true}. enum WeekdayPos{None,Before,After}. Sampler: DateTime.Now + GetTickCount64(kernel32)/1000 uptime. DayOfYear prop; ISO week via System.Globalization.ISOWeek.GetWeekOfYear(date); quarter=(month-1)/3+1. MainWindow: big `{hh:02}:{mm:02}` size40 Blue, smaller `:{ss:02}` size20 Fg (or AM/PM 12h-no-sec). Date line Yellow "23 November, 2026" weekday None/Before("Wednesday ...")/After("... (Wednesday)"). Info line Green joined 2 spaces "Day: N  Week: N  Quarter: N". Uptime Fg "UT Current: 0d 5h 30m 45s". Timer ~250ms. OptionsWindow tabs Format/Lines/General.

**Git identity (every git cmd):** `$env:GIT_AUTHOR_NAME='AI_bot'; $env:GIT_COMMITTER_NAME='AI_bot'` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â never set email/config. Msgs `<type>(<scope>): [ai] ...`. Branch exists & tracks origin ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ plain `git push`.

**Current state:** GadgetCore+CpuMeter complete. DrivesMeter needs Program/MainWindow/OptionsWindow (+move UsageBar to core). NetworkMeter+DigitalClock need everything. Next: S4, then S5/S6, build S7, push S8.

---


## Task T1: Rust desktop gadgets (cpu/drives/network/clock)

- **Status**: <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">in_progress</span>
- **Type**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>
- **Created**: 23-11-2026 01:21:00
- **Last Updated**: 24-11-2026 07:55:00
- **Time Spent**: 6h 10m
- **Branch**: [`feat/ai-rust-desktop-gadgets`](https://github.com/HectorBravo/gadgets/tree/feat/ai-rust-desktop-gadgets) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â pushed with -u (local tracks remote)
- **Commit(s)**: [48f8a08](https://github.com/HectorBravo/gadgets/commit/48f8a08) (branch+log), [9be0c66](https://github.com/HectorBravo/gadgets/commit/9be0c66) (core+cpu-meter), [325632e](https://github.com/HectorBravo/gadgets/commit/325632e) (drives-meter+snap)
- **Blockers**: none
- **Findings & Notes**:
  - Repo: https://github.com/HectorBravo/gadgets ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â currently only a stub README.md on `main`.
  - Reference app (update-notifier pattern): `D:\Repos\nvidia_app` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `src/NvidiaMonitor/UpdateService.cs`: GitHub Releases tags `<type>/<yyyyMMdd_HHmm>`, hourly re-check, flashing "New version available (click to update)" link, PowerShell swap-helper relaunch. We mirror this per gadget with tag prefix = gadget name.
  - Windows 7 gadgets being replaced live on the user's desktop: Drives Meter and CPU Usage visible top-right; original .gadget zips in `D:\Programas\Gadgets` (extracted by user to `D:\Programas\Gadgets\extract`; reference screenshot stored at `docs/reference/original_gadgets.png`, git-ignored).
  - **All 4 gadgets implemented, compiled (GNU toolchain) and running**: CpuMeter, DrivesMeter, NetworkMeter, DigitalClock. Common base `gadget-core` (window/snap/menu/config/graph/updater). First GitHub release published for cpu-meter (`cpu-meter/20261123_0903`).
  - **Push (RESOLVED)**: plain `git push` works now from this shell (earlier hangs were stale credential/GPG state; the trick was to let it run without piping tricks and verify via `git ls-remote`). Branch `feat/ai-rust-desktop-gadgets` fully synced with origin (tip e225a65).
  - **Screenshot blocker**: `Graphics.CopyFromScreen` fails with "bad controller" on all 3 monitors since the machine crash (~07:40 24-11). Reboot expected to fix; then capture each gadget ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `<gadget>/screenshot.png`.

### User Confirmations

**Pending (awaiting user response):**

- None yet.

**Confirmed (user provided):**

- (23-11-2026 11:07:00) Rust gadgets rejected on the user's machine ("right click doesn't work, graphs don't work, texts overlapped, dragging broken" + visuals far from the reference screenshots) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ **"migrate to C# as you don't seem to be a good rust developer"** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â full migration of all 4 gadgets to C#/WPF (net8.0-windows), same proven pattern as `D:\Repos\nvidia_app` (code-built WPF, dark Theme.cs, GitHub Releases UpdateService). Rust sources kept for reference until parity is confirmed.

- (23-11-2026 00:45:00) Which toolchain? ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "Install Windows SDK 10 first so MSVC builds work" ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â later amended below.
- (23-11-2026 01:21:00) After repeated SDK install failures (MSVC linker OK but no Windows SDK libs; registry claims SDK 10.1.18362 installed yet `C:\Program Files (x86)\Windows Kits\10` missing ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â user deleted it manually) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "proceed with the coding with the GNU toolchain, the nice exes can wait".
- (23-11-2026 00:50:00) Network meter ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ external IP is machine-wide (plain-text HTTP service + manual refresh icon + auto-refresh every 5 min); per-NIC graph plots TX and RX with height auto-scaling; NO session/total transfer figures.
- (23-11-2026 00:50:00) Config storage ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ JSON file per gadget (`%APPDATA%\<Gadget>\config.json`); no runtime/historical data persisted.
- (23-11-2026 00:40:00) Repo layout ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ each gadget independent: own folder, own binary, own GitHub Releases namespace, own README with screenshot.

### Subtasks / Plan

- [x] S1 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Create `feat/ai-rust-desktop-gadgets` branch + push (with -u) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ pushed, upstream set (`git branch -vv` verified)
- [x] S2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `gadget-core`: config JSON (%APPDATA%), borderless window (drag, snap to screen edges + other gadgets), right-click menu (Always on top / Scale 100ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ200% / Opacity 20ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ100% / OptionsÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦ / Exit), options-window scaffolding, update notifier (GitHub Releases per gadget, one-click download+swap) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦
- [x] S3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `gadget-core` build + smoke test with a dummy gadget ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (cpu-meter doubles as smoke test)
- [x] S4 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `cpu-meter`: total CPU %, clock speed, RAM used/free/total + swap (numbers + bars), per-core bars `[n]` + % ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ runs live, verified via screenshot crop
- [x] S5 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `drives-meter`: per-drive Used/Free/Total + read/write rates + usage bar; aggregated activity graph; options: pick drives (empty = off) ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ compiles + runs
- [x] S6 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `network-meter` ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (agent-b): per-NIC name, internal IP, TX/RX rates, auto-scaled two-line graph; machine-wide external IP (ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ + 5-min auto via api.ipify.org); options: Interfaces/General tabs
- [x] S7 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `digital-clock` ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (agent-b): big time w/ seconds, date, day-of-year/week/quarter, uptime; Format/Lines/General option tabs
- [x] S8b ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â network-meter + digital-clock live verification ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (processes alive & responding)
- [ ] S9 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Screenshots per gadget ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ README.md ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¡Ãƒâ€šÃ‚Â  blocked: screen capture broken system-wide since ~07:40 24-11 (`CopyFromScreen` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ "bad controller" on all monitors; likely GPU driver state after the crash). READMEs reference `screenshot.png`; add files when capture works (reboot should fix).
- [x] S10 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â `release.ps1` per gadget ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ + first real release published: tag `cpu-meter/20261123_0903` on GitHub Releases (gh CLI)
- [x] S11 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Root README linking the 4 gadgets ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦
- [x] S12 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Final clean-state build of all 4 ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ (release profile: CpuMeter 5.9MB, DrivesMeter 5.7MB, NetworkMeter 5.8MB, DigitalClock 5.6MB)
- [x] S13 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Push AI branch ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â¦ synced with origin (tip e225a65; verified via `git ls-remote`)
- [ ] S14 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Post-merge: fast-forward AI branch onto final log, re-push

### Full Context Notes (cont.) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â Environment & verified deps

**Toolchain (verified 23-11-2026):**
- Windows, PowerShell 5.x, cargo 1.99.1; default toolchain `stable-x86_64-pc-windows-msvc`, also installed `stable-x86_64-pc-windows-gnu`.
- **MSVC target broken**: VS2022 BuildTools OK (`link.exe` at `...\VC\Tools\MSVC\14.44.35207\bin\Hostx86\x64`) but NO Windows SDK ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `LNK1181 kernel32.lib`. Registry `HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots` claims SDK 10.1.18362 (KitsRoot10=`C:\Program Files (x86)\Windows Kits\10\`) but folder missing (user deleted manually). Do NOT retry installs; user chose GNU.
- **GNU works** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â build command:
  `cmd /c 'set PATH=D:\SDK_ARM\msys64\mingw64\bin;%PATH% && cargo +stable-x86_64-pc-windows-gnu build'`
- Offline SDK installer kept at `D:\dlc\Windows Kits\10\WindowsSDK` for a future MSVC fix (select "Windows SDK for Desktop C++ amd64 Apps", run elevated).
- `build_env.bat` at repo root = vcvars helper, only useful after SDK libs exist.

**Verified dependency set (probe crate compiled OK):**
- `eframe = { version = "0.37", default-features = false, features = ["glow","persistence","default_fonts"] }` (feature name is `default_fonts`, NOT `winit_default_fonts`).
- `windows-sys = "0.61"` features: Win32_Foundation, Win32_UI_WindowsAndMessaging, Win32_UI_Shell, Win32_System_LibraryLoader, Win32_Graphics_Gdi, Win32_Storage_FileSystem, Win32_NetworkManagement_IpHelper, Win32_NetworkManagement_Ndis, Win32_Networking_WinSock, Win32_System_ProcessStatus, Win32_System_Threading, Win32_Globalization.
- `serde` (+derive), `serde_json`, `dirs-lite`.
- Updater HTTP: no Rust HTTP crate ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â spawn hidden PowerShell (`Invoke-RestMethod` GitHub API / `Invoke-WebRequest` download) mirroring nvidia_app's helper-script approach.

**Repo layout (agreed):**
```
gadget-core/            shared base crate (path dep for all gadgets)
cpu-meter/  drives-meter/  network-meter/  digital-clock/   each: Cargo.toml, src/, release.ps1, README.md (+screenshot.png)
ai/AI_TASKLOG.md
```
Binaries: `CpuMeter.exe`, `DrivesMeter.exe`, `NetworkMeter.exe`, `DigitalClock.exe`. Config: `%APPDATA%\<exe stem>\config.json` (serde_json; only user settings + window pos/size ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â never runtime samples).

**Visual target (user screenshots + live capture):** dark translucent rounded panel, thin border. Header: icon + name + overall % badge.
- CPU: `Clock: 3600MHz`; Used/Free/Total columns; RAM line % + bar; swap line; per-core rows `[0]`ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦`[15]` colored bar + %.
- Drives: `C:` + % badge, `Used: x  Free: y`, `Total: z`, ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²read/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼write MB/s, thin usage bar; bottom aggregated activity graph.
- Network (per NIC): name, internal IP; machine-wide external IP; ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â²/ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¼ rates; two-line TX/RX graph auto-scaled in height.
- Clock: big time w/ seconds, date, uptime.
- Right-click menu everywhere: Always on top ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã¢â‚¬Å“ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ / Scale ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¶ 100ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ200% / Opacity ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Å“Ãƒâ€šÃ‚Â¶ 20ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ40ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ60ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ80ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ100% / OptionsÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦ (separate tabbed window) / Exit.

**Update notifier:** tag `<gadget>/<yyyyMMdd_HHmm>` on https://github.com/HectorBravo/gadgets releases; check at startup + hourly; flashing blue "New version available: <tag> (click to update)" line in menu/header; click ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ download zip ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ PS helper waits for exit, backs up *.exe, extracts, relaunches.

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

## Task T27: Round 27 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â graph max label over the visible window only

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
  - Single file, shared by all three graph gadgets: `src\GadgetCore\LineGraph.cs` (`OnRender`). The old code computed `min`/`max` over **every** sample in every series, and the floor was the data min. All callers (`CpuMeter\MainWindow.cs:180`, `NetworkMeter\MainWindow.cs:629,713`, `DrivesMeter\MainWindow.cs`) already `Trim` their ring snapshots to the last `cap` samples before calling `SetSeries`, so normally the two agree ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â but the *label semantics and the floor* were still wrong, and nothing in `LineGraph` itself guaranteed "visible only" if a caller ever over-supplied.
  - **Fix**: `cap` now = `Capacity > 0 ? Capacity : max(2, n)` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â deliberately **never grown past the window** (the old `Math.Max(Capacity, n)` would silently widen the window when a caller over-supplied, defeating the clip). Each series is clipped to its newest `cap` samples (`start = max(0, count - cap)`) for BOTH the vertical scale and the polyline, so the top-right label can never reflect a scrolled-out sample. Floor pinned to `min = 0`. Only the max label is drawn now, in **white** (`Theme.White`); the `DrawLabel` helper takes a `Brush` parameter. The bottom-right min label line is deleted.
  - `OnMouseMove` (hover tooltip) had the same `Math.Max(Capacity, n)` cap and indexed `ser.Samples[k]` from the **array start** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â for a series longer than the window it would report scrolled-out values. Rewritten to use the identical `start`/`m` visible slice as the plot, so hover matches what's drawn.
  - **Proof (numeric harness, temp)**: `lgcheck` referenced GadgetCore and rendered `LineGraph` into a `RenderTargetBitmap`, capturing the value passed to `LegendFormat` (called exactly once per drawn label). Cases: (A) spike inside a 60-window ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ label 100; **(B) a 100-spike at index 5 with 100 samples fed into a 60-wide window ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ label = 5, NOT 100** (this is precisely the user's "stale high value" bug, now fixed); (C) two series up=40/down=70 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ label 70 (max across series); (D) all zeros ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ guard gives 1, one label. `ALL GRAPH CHECKS PASS`. A visual artefact confirmed the white top-right label, the removed bottom label, and the 0 baseline.
  - All 5 projects build 0 errors. Published FD single-file and swapped into `bin\` (rename running exe ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `.<stamp>.old`, copy new in, SHA256-match): CpuMeter 650 KB `C072A560`, NetworkMeter 734 KB `E7349D31`, DrivesMeter 325 KB `7D201447`. 8 s launch-survive smoke 3/3, only my own PIDs started/stopped. Locked `bin\*.<stamp>.old` files (the previous builds) clear when the user closes the running gadgets.

---


## Task T26: Network meter net-a ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â hand cursor over the country link

- **Status**: <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">done</span>
- **Type**: <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span>
- **Created**: 10-12-2026 03:05:00
- **Last Updated**: 10-12-2026 03:35:00
- **Time Spent**: 25m
- **Branch**: [`feat/ai-round-14`](https://github.com/HectorBravo/gadgets/tree/feat/ai-round-14)
- **Commit(s)**: [3a8bda7](https://github.com/HectorBravo/gadgets/commit/3a8bda7)
- **Blockers**: none
- **Findings & Notes**:
  - Root cause: `src\NetworkMeter\MainWindow.cs` `_countryLine` set `Tag = "clickable"` (so presses bypassed the drag handler and the click worked) but **never set `Cursor = Cursors.Hand`** ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â unlike every other affordance (`_extIpLine`, the ÃƒÆ’Ã‚Â¢Ãƒâ€¦Ã‚Â¸Ãƒâ€šÃ‚Â³ button, both toggles, `StyleToggle`, `GadgetWindow` links), which all set both.
  - Fix at `MainWindow.cs:176-180`: set `Cursor = Cursors.Hand` on `_countryLine` and on `_countryFlag` (belt-and-braces). `_countryVal` is a **`Run`** (inline) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â it has no `Cursor` property; inlines inherit the owning `TextBlock`'s cursor, so it needs no setting (a first edit that set it failed to compile and was removed).
  - **Verification method worth reusing** (UI Automation returned 0 elements cross-process, so it was not used): launched my own instance, captured its window, located the country row by pixel analysis (row band yÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â°Ãƒâ€¹Ã¢â‚¬Â 53-60 in the 238-wide window), then `SetCursorPos` over each target and read the live cursor with `GetCursorInfo`. **`CURSORINFO` field order matters**: `cbSize, flags, hCursor, ptHotSpot` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â getting it wrong reads `flags` as the handle (returned 0 for every probe). Handles compared against `LoadCursorW(NULL, 32649)` (IDC_HAND) and `32512` (IDC_ARROW).
  - Results on the **shipped** `bin\NetworkMeter.exe`: External IP value ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ HAND; country label ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ HAND; flag ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ HAND; country name ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ HAND; Last Change text (not a link) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ ARROW; blank area ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ ARROW. Pointer position restored afterwards; only my own PID was started/stopped.
  - Shipped: `dotnet publish ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â¦ -r win-x64 --self-contained false -p:PublishSingleFile=true` ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ `bin\NetworkMeter.exe` 734 KB (hash-matched to the publish output). A locked `bin\NetworkMeter.<stamp>.old` (the previous build) remains until the user closes their running Network Meter gadget.

---



## Completed Tasks

| Created | Task | Type | Subtasks | Time Spent |
|---------|------|------|----------|------------|
| 10-12-2026 04:38:00 | [T30: Round 30 - CPU usage graph fixed 0-100% axis (FixedMax=100); total% + graph confirmed system-wide average across all logical processors (Nt class 8), not one processor](#task-t30-round-30--cpu-usage-graph-fixed-0-100-axis) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 15m |
| 10-12-2026 03:47:00 | [T28: Round 28 - enlarge graph max-value label 9 to 11 to match per-core clock font (LineGraph, Cpu/Network/Drives)](#task-t28-round-28--enlarge-the-graph-max-value-label-font-9-to-11) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 3/3 | 10m |
| 10-12-2026 03:37:00 | [T27: Round 27 Ã¢â‚¬â€ graph max label over the VISIBLE window only (scrolled-out spike ignored); floor pinned to 0; bottom-right min label removed; label white; hover realigned (GadgetCore\LineGraph Ã¢â€ â€™ Cpu/Network/Drives)](#task-t27-round-27--graph-max-label-over-the-visible-window-only) | <span style="background-color:#9e6a03;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">fix</span> | 5/5 | 20m |
| 10-12-2026 00:30:00 | [T25: BSOD incident 2026-12-10 - driver crash root-caused (malformed security descriptor + start= auto), machine made boot-safe, kernel-driver route removed from the product](#task-t25-bsod-incident-2026-12-10--root-cause-machine-made-safe-driver-hardened) | <span style="background-color:#da3633;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">hotfix</span> | 8/8 | 1h 20m |
| 02-12-2026 07:37:18 | [T6: Review round 3 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â update-check, P/E/H cores, icons, taskbar, graph/layout fixes](#task-t6-review-round-3--update-check-peh-cores-icons-taskbar-graphlayout-fixes) | <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span> | 9/10 (S9 = user desktop check) | 40m |
| 24-11-2026 04:21:45 | [T3: Review round 2 ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â 21 global + 17 gadget-specific fixes](#task-t3-review-round-2--21-global--17-gadget-specific-fixes) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 14/14 | 6h 5m |
| 02-12-2026 06:16:01 | [T5: Windows Restart Manager registration for all 4 gadgets (auto-relaunch after reboot)](#task-t5-windows-restart-manager-registration-for-all-4-gadgets-auto-relaunch-after-reboot)  <span style="background-color:#22863a;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">feat</span>  5/5  18m |
| 24-11-2026 21:33:00 | [T4: Fix DigitalClock sync-time crash + Chrome tab rescue](#task-t4-fix-digitalclock-sync-time-crash--chrome-tab-rescue) |  | 7/7 | 50m |
| 23-11-2026 12:00:57 | [T2: Migrate all 4 gadgets Rust ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ C#/WPF](#task-t2-migrate-all-4-gadgets-rust--csharpwpf) | <span style="background-color:#0969da;color:#fff;padding:2px 8px;border-radius:12px;font-size:12px;">refactor</span> | 10/10 | 18m |
