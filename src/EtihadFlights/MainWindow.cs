using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Text.Json;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.EtihadFlights;

public class MainWindow : GadgetWindow<EtihadSettings>
{
    private readonly EtihadBrowser _browser = new();
    private bool _browserInited;
    private readonly DispatcherTimer _timer;
    private bool _loading;
    private DateTime _lastUpdate;

    private readonly TextBlock _refreshBtn = new();
    private readonly TextBlock _timestamp = new();
    private readonly StackPanel _tripsPanel = new();

    // per-element text from the previous render, keyed by row id — used to flash changed rows
    private readonly Dictionary<string, string> _sig = new();
    // true while the cycle is still enriching (seed → order → load → status): intermediate
    // renders update the UI but must NOT touch _sig or flash — only the FINAL render of the
    // cycle compares against the previous complete cycle, so changes flash exactly once
    private bool _suppressFlash;
    // the manual login window, if open — recovery closes it and starts the flow over
    private LoginWindow? _loginWin;

    /// <summary>Close the manual login window if one is open (auto-recovery starts over).</summary>
    private void CloseLoginWindow()
    {
        try { _loginWin?.Close(); } catch { }
        _loginWin = null;
    }
    // elements currently flashing (FlashForever); cleared when the user clicks the gadget
    private readonly List<UIElement> _flashing = new();
    // keys whose value changed and are not yet acknowledged (a click); keep flashing across refreshes
    private readonly HashSet<string> _pending = new();
    // chk:* elements that must keep flashing until the check-in STATUS changes (a gadget click
    // does NOT stop them — only the status change does: closed / checked in / window gone)
    private readonly HashSet<UIElement> _chkFlashing = new();
    // per-segment collapse state (default expanded)
    private readonly Dictionary<string, bool> _expanded = new();
    // per-sub-section collapse state (Available onboard / Baggage & meal) — collapsed by default
    private readonly Dictionary<string, bool> _subExpanded = new();
    // per-segment last-seen departure/arrival time+date. The order API has no "original" schedule
    // field — it rewrites times in place — so a schedule change is detected by comparing against
    // the previously-seen value; the old time/date is then shown struck through (as on the site).
    private readonly Dictionary<string, (string depT, string arrT, string depD, string arrD)> _prevTimes = new();
    // last fully-rendered enrichment per segment key — seeds the NEXT refresh so the UI never
    // regresses to the bare (pre-enrichment) stage while fresh order/load data is being fetched
    private readonly Dictionary<string, (OrderResponse? order, FlightStatusResponse? fs, FlightLoadResponse? load, DateTime? checkinAt)> _lastEnrich = new();
    private string? _nextKey;   // soonest upcoming segment key (expanded by default)


    public MainWindow() : base("EtihadFlights", new ConfigStore<EtihadSettings>("EtihadFlights"))
    {
        Title = "Etihad";
        Icon = LoadAppIcon();
        // clicking anywhere on the gadget acknowledges all pending changes (stops every flash)
        PreviewMouseLeftButtonDown += (_, _) => StopAllFlashes();

        var root = new StackPanel { Margin = new Thickness(4, 5, 4, 4) };
        ContentHost.Children.Add(root);

        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var icon = new Image { Source = LoadLogo(), Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(icon, 0); header.Children.Add(icon);

        var title = new TextBlock
        {
            Text = "Etihad flights",
            Foreground = Theme.TitleFg,
            FontSize = Theme.Title,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(title, 1); header.Children.Add(title);

        _refreshBtn.Text = "\u27F3";
        _refreshBtn.Foreground = Theme.Orange;
        _refreshBtn.FontSize = 11;
        _refreshBtn.Cursor = Cursors.Hand;
        _refreshBtn.Margin = new Thickness(4, 0, 0, 0);
        _refreshBtn.VerticalAlignment = VerticalAlignment.Center;
        _refreshBtn.ToolTip = "Refresh now";
        _refreshBtn.Tag = "clickable";
        _refreshBtn.MouseLeftButtonUp += async (_, ev) => { ev.Handled = true; await LoadDataAsync(); };
        Grid.SetColumn(_refreshBtn, 2); header.Children.Add(_refreshBtn);
        root.Children.Add(header);

        _timestamp.FontSize = 8;
        _timestamp.Foreground = Theme.Muted;
        _timestamp.Margin = new Thickness(0, 1, 0, 3);
        root.Children.Add(_timestamp);

        _tripsPanel.Margin = new Thickness(0, 0, 0, 2);
        root.Children.Add(_tripsPanel);

        // hidden WebView2 hosts, one per flow, that run the authenticated fetches; the 0×0 Canvas
        // keeps them out of sight (Canvas.SetLeft only offsets inside a Canvas)
        var hosts = new Canvas { Width = 0, Height = 0 };
        foreach (var w in new[] { _browser.Www, _browser.Ss })
        {
            w.Width = 900; w.Height = 650;
            Canvas.SetLeft(w, -6000);
            hosts.Children.Add(w);
        }
        ContentHost.Children.Add(hosts);

        _timer = new DispatcherTimer
        {
            Interval = int.TryParse(Environment.GetEnvironmentVariable("GADGET_REFRESH_SEC"), out int s) && s > 0
                ? TimeSpan.FromSeconds(s)
                : TimeSpan.FromMinutes(Cfg.Data.SlowRefreshMinutes)
        };
        _timer.Tick += async (_, _) => await LoadDataAsync();

        // update checker (T58): 30-min periodic check + startup check, auto-update when enabled
        _ = new UpdateNotifier<EtihadSettings>(this, new UpdateService("etihad-flights", "EtihadFlights.exe"));
        Loaded += async (_, _) =>
        {
            if (!_browserInited && !Cfg.Data.UseFixtures)
            {
                _browserInited = true;
                ShowMsg("Loading…");
                try { await _browser.InitAsync(); } catch (Exception ex) { ShowMsg("Browser init: " + ex.Message); }
            }
            await LoadDataAsync();
        };
        RegisterPausableTimer(_timer);
        _timer.Start();
    }

    /// <summary>Show the WebView2 login; on success reload the data hosts to pick up the new cookies.
    /// Returns true if the user signed in. Blocks (modal) until the user clicks Capture.</summary>
    private void OtpLog(string m)
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "fetch.log"), $"\n===== {DateTime.Now:HH:mm:ss} AUTOLOGIN ===== {m}\n");
        }
        catch { }
    }

    private async Task<bool> ShowLoginAsync()
    {
        // Automated recovery: with a password (from env, not persisted) + the Gmail OTP helper,
        // sign in headfully in the shared login host. Best on a freshly-nuked profile: the organic
        // flow lets Akamai's sensor validate, unlike a restart-damaged session.
        var pw = Environment.GetEnvironmentVariable("ETIHAD_PASSWORD");
        if (!string.IsNullOrEmpty(pw) && Cfg.Data.GmailOtpEnabled)
        {
            var otp = new GmailOtpProvider(Cfg.Data);
            long start = DateTimeOffset.Now.ToUnixTimeSeconds();
            OtpLog($"autologin start (email={Cfg.Data.Email})");
            bool ok = await _browser.AutoLoginAsync(Cfg.Data.Email, pw, async () =>
            {
                var (code, err) = await otp.FetchAsync(start, 40);
                if (code.Length == 0 && err.Length > 0) OtpLog($"otp provider: {err}");
                return code;
            }, OtpLog);
            OtpLog($"autologin result ok={ok}");
            if (ok) { await _browser.ReloadAsync(); return true; }
        }
        // fallback: manual login window (close any stale one first — recovery starts over)
        CloseLoginWindow();
        var win = new LoginWindow(Cfg.Data) { Owner = this };
        _loginWin = win;
        var result = win.ShowDialog() == true;
        _loginWin = null;
        if (result && win.Captured.Count > 0)
        {
            CookieVault.Save(win.Captured);
            await _browser.ReloadAsync();   // hosts share the wv2 profile → pick up session cookies
            return true;
        }
        return false;
    }
    private async Task LoadDataAsync()
    {
        if (_loading) return;
        _loading = true;
        _refreshBtn.Text = "\u2026";
        try
        {
            // one section per upcoming segment (a round trip = outbound + return, both shown)
            var views = new List<TripView>();
            var today = DateTime.Today;
            bool Upcoming(Segment s) => DateOnly.TryParse(s.DepartureDate, out var d) && d >= DateOnly.FromDateTime(today);
            if (Cfg.Data.UseFixtures)
            {
                var tripsF = EtihadApiClient.LoadTripsFixture();
                var loadF = EtihadApiClient.LoadFlightLoadFixture();
                var orderF = EtihadApiClient.LoadOrderFixture();
                var fstatusF = EtihadApiClient.LoadFlightStatusFixture();
                foreach (var t in tripsF.TripList)
                    foreach (var sg in SegmentsOf(t).Where(Upcoming))
                    {
                        bool isThis = t.BookingId == orderF?.RecordLocator;
                        // attach load/status fixtures ONLY to the segment they describe (by date)
                        var orderFv = isThis ? orderF : null;
                        var tmrF = FindTimer(orderFv, FindLegOf(orderFv, sg));
                        var v = new TripView(t, sg, $"{t.BookingId}:{sg.Origin}{sg.Destination}{sg.DepartureDate}")
                        {
                            Order = orderFv,
                            Load = isThis && loadF?.Load?.DepartureDate == sg.DepartureDate ? loadF : null,
                            Fs = isThis ? fstatusF : null,
                            // fixtures simulate a fetch: anchor like the live path so the dev mode
                            // renders the same absolute label (T73)
                            CheckinAt = tmrF != null ? DateTime.Now.Add(new TimeSpan(tmrF.Days, tmrF.Hours, tmrF.Mins, 0)) : null,
                        };
                        views.Add(v);
                    }
            }
            else
            {
                if (!_browser.Ready) { ShowMsg("Loading…"); Schedule(false); return; }
                // fast pre-check: probe login state before burning ~30 s on trips-capture timeouts
                if (await _browser.NeedsLoginAsync())
                {
                    ShowMsg("Signing in…");
                    if (!await ShowLoginAsync()) { Schedule(false); return; }
                }
                var t = await _browser.GetTripsViaSpa();
                if (!t.Ok)
                {
                    // auto-recovery: close any stale manual login window and start the sign-in
                    // flow over. When Akamai flagged the session the challenge page replaced
                    // /manage, so wipe ALL cookies first — the organic fresh-profile flow is what
                    // lets the sensor re-validate. Bounded retries (2) before giving up.
                    bool blocked = await _browser.IsAkamaiBlockedAsync();
                    for (int attempt = 1; attempt <= 2 && !t.Ok; attempt++)
                    {
                        OtpLog($"recovery attempt {attempt} (akamai blocked={blocked})");
                        CloseLoginWindow();
                        ShowMsg(blocked ? "Blocked by anti-bot — re-signing in…" : "Sign in required — re-signing in…");
                        if (blocked) await _browser.NukeSessionAsync();
                        if (!await ShowLoginAsync()) break;
                        t = await _browser.GetTripsViaSpa();
                        blocked = false;   // after a fresh login the challenge should be gone
                    }
                }
                if (!t.Ok)
                {
                    ShowMsg("Sign in required — click \u27F3.");
                    Schedule(false); return;
                }
                if (t.Ok)
                {
                    var trips = JsonSerializer.Deserialize(
                        JsonSerializer.Deserialize<JsonElement>(t.Text), ApiJsonContext.Default.TripsResponse);
                    if (trips != null)
                    {
                        // 1) build views from the trip list and render IMMEDIATELY (no per-trip fetches yet)
                        foreach (var trip in trips.TripList)
                            foreach (var sg in SegmentsOf(trip).Where(Upcoming))
                            {
                                var key = $"{trip.BookingId}:{sg.Origin}{sg.Destination}{sg.DepartureDate}";
                                // seed with the LAST known enrichment so the UI never drops to the
                                // bare stage while this cycle's order/load fetches are in flight
                                var v = new TripView(trip, sg, key);
                                if (_lastEnrich.TryGetValue(key, out var last))
                                { v.Order = last.order; v.Fs = last.fs; v.Load = last.load; v.CheckinAt = last.checkinAt; }
                                views.Add(v);
                            }
                        views = views.OrderBy(v => v.Segment.DepartureDate).ThenBy(v => v.Segment.Origin).ToList();
                        _nextKey = DefaultExpandKey(views);
                        TouchStamp();
                        _suppressFlash = true;   // enrichment stages: no flashing until the whole cycle is done
                        RenderTrips(views);

                        // 2) enrich progressively: order → status → load per booking, re-rendering as each arrives.
                        // The views were SEEDED with last cycle's data (detailed initial render); always fetch
                        // fresh, but only overwrite a view when the fetch succeeds — a failure keeps the seed.
                        foreach (var trip in trips.TripList)
                        {
                            OrderResponse? order = null;
                            FlightStatusResponse? fstatus = null;
                            var token = await _browser.GetTokenAsync(trip.BookingId);
                            foreach (var v in views.Where(v => v.Trip == trip))
                            {
                                if (order == null && token != null)
                                {
                                    // fresh-token retry callback: a same-URL navigation is a no-op
                                    // for the SPA (no new order XHR) — the 2nd pass remounts via
                                    // about:blank with a FRESH token (T76, like the load path)
                                    var o = await _browser.GetOrderViaSpa(token,
                                        () => _browser.GetTokenAsync(trip.BookingId, forceFresh: true));
                                    if (o.Ok) order = JsonSerializer.Deserialize(
                                        JsonSerializer.Deserialize<JsonElement>(o.Text), ApiJsonContext.Default.OrderResponse);
                                    var fsr = _browser.LastFlightStatus();
                                    if (fsr is { Ok: true }) fstatus = JsonSerializer.Deserialize(
                                        JsonSerializer.Deserialize<JsonElement>(fsr.Text), ApiJsonContext.Default.FlightStatusResponse);
                                }
                                if (order != null)
                                {
                                    v.Order = order;
                                    // anchor the countdown to an absolute time ONCE, at fetch time:
                                    // fetchTime + site countdown = the moment it points to. Later
                                    // cycles shift both sides equally → the displayed time is stable.
                                    // FindLegOf = the RENDER's leg chain (T73): the anchor must find the
                                    // same timer RouteBlock renders, else the label falls back to the
                                    // stale countdown fallback forever.
                                    var tmrC = FindTimer(order, FindLegOf(order, v.Segment));
                                    if (tmrC != null)
                                        v.CheckinAt = DateTime.Now.Add(new TimeSpan(tmrC.Days, tmrC.Hours, tmrC.Mins, 0));
                                }
                                if (fstatus != null) v.Fs = fstatus;
                                RenderTrips(views);   // status badge as soon as the order lands

                                // load/priority: for staff/ID90 flights the control is visible on the
                                // web whenever the segment is upcoming (proven 2026-12-25: the site
                                // shows flightLoadAndPriority for a timer-label segment). Skip only
                                // when check-in is closed (departed) — those have no data.
                                var leg = order == null ? null : FindLegIn(order.Segments?.FirstOrDefault(s => FindLegIn(s, v.Segment) != null), v.Segment);
                                var timer = FindTimer(order, leg);
                                var lbl = timer?.LabelKey ?? "";
                                var loadOk = !lbl.Equals("checkin-closed-label", StringComparison.OrdinalIgnoreCase);
                                try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "etihad_debug", "gate.log"),
                                    $"{DateTime.Now:HH:mm:ss} key={v.Key} leg={leg?.Id} lbl='{lbl}' loadOk={loadOk} token={(token != null)} staff={(trip.IsId90 || trip.StaffFlag)}\n"); } catch { }
                                if (token != null && (trip.IsId90 || trip.StaffFlag)
                                    && (loadOk || Environment.GetEnvironmentVariable("ETIHAD_FORCE_LOAD") != null))
                                {
                                    // the tokenized page opens on the PNR's FIRST segment (possibly the
                                    // missed one) and its tabs show only route codes — pass this
                                    // segment's index among the trip's segments so the browser switches
                                    // to the right flight before clicking the load control
                                    var allSegs = SegmentsOf(trip);
                                    var segIdx = allSegs.FindIndex(s => s.Origin == v.Segment.Origin
                                        && s.Destination == v.Segment.Destination
                                        && s.DepartureDate == v.Segment.DepartureDate);
                                    if (segIdx < 0) segIdx = 0;
                                    var l = await _browser.GetLoadViaSpa(token, segIdx,
                                        () => _browser.GetTokenAsync(trip.BookingId, forceFresh: true));
                                    if (l.Ok)
                                    {
                                        v.Load = JsonSerializer.Deserialize(
                                            JsonSerializer.Deserialize<JsonElement>(l.Text), ApiJsonContext.Default.FlightLoadResponse);
                                        RenderTrips(views);   // LOAD + LISTING as soon as it lands
                                    }
                                }
                            }
                            // the flight-status XHR can land after the order capture — pick it up
                            // now (actual times / "Arrived late" badge) and repaint this trip's views
                            var fsrLate = _browser.LastFlightStatus();
                            if (fsrLate is { Ok: true })
                            {
                                var fsl = JsonSerializer.Deserialize(
                                    JsonSerializer.Deserialize<JsonElement>(fsrLate.Text), ApiJsonContext.Default.FlightStatusResponse);
                                foreach (var v in views.Where(v => v.Trip == trip)) v.Fs = fsl;
                                RenderTrips(views);
                            }
                        }
                    }
                }
                else
                {
                    ShowMsg($"Not signed in ({t.Status}) — click \u27F3 to sign in.");
                    Schedule(false); return;
                }
            }
            // soonest departure first; the actionable flight (check-in open, else next not-landed) is expanded
            views = views.OrderBy(v => v.Segment.DepartureDate).ThenBy(v => v.Segment.Origin).ToList();
            _nextKey = DefaultExpandKey(views);
            TouchStamp();
            _suppressFlash = false;   // cycle complete — this render compares against the previous COMPLETE cycle
            RenderTrips(views);
            // adaptive cadence: fast when any flight has check-in open, else slow (incl. no flights / departed)
            Schedule(views.Any(FlightNeedsFastRefresh));
        }
        catch (Exception ex)
        {
            try { Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "etihad_debug"));
                  File.WriteAllText(Path.Combine(Path.GetTempPath(), "etihad_debug", "error.log"), ex.ToString()); } catch { }
            _tripsPanel.Children.Clear();
            _tripsPanel.Children.Add(new TextBlock { Text = ex.Message, Foreground = Theme.Muted, FontSize = Theme.Body, TextWrapping = TextWrapping.Wrap });
        }
        finally
        {
            _loading = false;
            _suppressFlash = false;
            _refreshBtn.Text = "\u27F3";
            TouchStamp();
        }
    }




    // mutable so the first render can happen before enrichment finishes (progressive rendering)
    private sealed class TripView(Trip trip, Segment segment, string key)
    {
        public Trip Trip { get; } = trip;
        public Segment Segment { get; } = segment;
        public string Key { get; } = key;
        public OrderResponse? Order { get; set; }
        public FlightLoadResponse? Load { get; set; }
        public FlightStatusResponse? Fs { get; set; }
        /// <summary>The absolute moment the check-in countdown points to (opens — or closes when
        /// the window is open). Anchored ONCE at order-fetch time: fetchTime + site countdown.
        /// Stable across refreshes (a later fetch advances the fetch time and the site countdown
        /// shrinks by the same amount). Rendering must NOT recompute now+countdown per render —
        /// that is what made the "opens" time drift on every refresh (fixed 2026-12-25).
        /// Seeded across cycles via _lastEnrich (T73): a render whose fresh order fetch failed keeps
        /// the previous anchor instead of regressing to the stale countdown fallback.</summary>
        public DateTime? CheckinAt { get; set; }
    }

    /// <summary>Upcoming-segment source: prefer segmentDetails; the site sometimes returns only
    /// multiCitySegments (segmentDetails null) with the flight id in trip.flightId ("EY-101-20261221").
    /// The flightId applies ONLY to segments on that exact date — other segments keep a null number
    /// (they are matched to the order legs by route+date instead).</summary>
    private static List<Segment> SegmentsOf(Trip t)
    {
        if (t.SegmentDetails is { Count: > 0 }) return t.SegmentDetails;
        var list = new List<Segment>();
        string? carrier = null, number = null, idDate = null;
        if (!string.IsNullOrEmpty(t.FlightId))
        {
            var parts = t.FlightId.Split('-');
            if (parts.Length >= 3) { carrier = parts[0]; number = parts[1]; idDate = parts[2]; }
            else if (parts.Length >= 2) { carrier = parts[0]; number = parts[1]; }
        }
        foreach (var m in t.MultiCitySegments ?? [])
        {
            bool sameDate = idDate != null && idDate.Length == 8
                && m.DepartureDate != null && m.DepartureDate.Replace("-", "") == idDate;
            list.Add(new Segment(m.Origin, m.Destination, m.DepartureDate, m.IsUpcoming,
                m.FareFamily ?? "", sameDate ? carrier : null, sameDate ? number : null, null));
        }
        return list;
    }

    /// <summary>Match an order segment/leg to a trips segment by route + departure date
    /// (flight number is NOT a safe key: the missed and rebooked outbound are both EY101).</summary>
    private static OrderLeg? FindLegIn(OrderSegment? s, Segment seg) =>
        s?.Legs?.FirstOrDefault(l =>
            l.OriginAirportCode == seg.Origin
            && l.DestinationAirportCode == seg.Destination
            && l.DepartureDate == seg.DepartureDate)
        ?? s?.Legs?.FirstOrDefault(l => l.OriginAirportCode == seg.Origin && l.DepartureDate == seg.DepartureDate);

    /// <summary>Resolve the order leg describing a trip segment — the FULL render chain (segment
    /// match, else first segment; leg: route+date, else origin+date, else origin-only). Shared by
    /// BuildTripSection's timer and the check-in anchor (T73) so the two can never disagree — a
    /// mismatch left the label stuck on the stale countdown fallback.</summary>
    private static OrderLeg? FindLegOf(OrderResponse? order, Segment seg)
    {
        if (order == null) return null;
        var orderSeg = order.Segments?.FirstOrDefault(s => FindLegIn(s, seg) != null)
                       ?? order.Segments?.FirstOrDefault();
        var legs = orderSeg?.Legs ?? new();
        return FindLegIn(orderSeg, seg)
               ?? legs.FirstOrDefault(l => l.OriginAirportCode == seg.Origin && l.DepartureDate == seg.DepartureDate)
               ?? legs.FirstOrDefault(l => l.OriginAirportCode == seg.Origin);
    }

    /// <summary>The per-segment check-in timer (order.mybCheckInTimer), matched via the leg id.</summary>
    private static CheckInTimer? FindTimer(OrderResponse? order, OrderLeg? leg) =>
        leg == null ? null
        : (order?.CheckInTimers ?? []).FirstOrDefault(t => t.FlightId == leg.Id);

    /// <summary>"Check-in closes in 6 hour(s) and 58 minute(s)" style text from a timer; null when zero.</summary>
    private static string? TimerText(CheckInTimer? t)
    {
        if (t == null || (t.Days == 0 && t.Hours == 0 && t.Mins == 0)) return null;
        var parts = new List<string>();
        if (t.Days > 0) parts.Add($"{t.Days} day{(t.Days > 1 ? "s" : "")}");
        if (t.Hours > 0) parts.Add($"{t.Hours} hour{(t.Hours > 1 ? "s" : "")}");
        if (t.Mins > 0) parts.Add($"{t.Mins} minute{(t.Mins > 1 ? "s" : "")}");
        return string.Join(" and ", parts);
    }


    private void RenderTrips(List<TripView> views)
    {
        PruneFlashing();
        // remember the enrichment shown, so the NEXT refresh seeds from it instead of the bare stage
        foreach (var v in views)
            _lastEnrich[v.Key] = (v.Order, v.Fs, v.Load, v.CheckinAt);
        // recompute the default-expanded flight on EVERY render: order/timer data lands
        // progressively, so an early render must not lock in the wrong (e.g. landed) flight
        _nextKey = DefaultExpandKey(views);
        _tripsPanel.Children.Clear();
        if (views.Count == 0)
        {
            _tripsPanel.Children.Add(new TextBlock { Text = "No upcoming flights", Foreground = Theme.Blue, FontSize = Theme.Body });
            return;
        }
        for (int i = 0; i < views.Count; i++)
        {
            if (i > 0)
                _tripsPanel.Children.Add(new Separator { Background = Theme.Muted, Opacity = 0.4, Margin = new Thickness(0, 2, 0, 4) });
            var v = views[i];
            _tripsPanel.Children.Add(BuildTripSection(v.Trip, v.Segment, v.Load, v.Order, v.Fs, v.CheckinAt));
        }
    }

    // aircraft make → (model, "Available onboard" items as (glyph,label)) — matches the site's flight-details panel
    static (string model, (string glyph, string label)[] services) AircraftInfo(string? make) => make switch
    {
        "351" => ("Airbus A350-1000", new[] { ("\U0001F4FA", "TV"), ("\U0001F4F6", "Wi-Fi"), ("\U0001F50C", "Power adapter"), ("\U0001F50B", "USB charging") }),
        "789" => ("Boeing 787-9", new[] { ("\U0001F4FA", "TV"), ("\U0001F4F6", "Wi-Fi"), ("\U0001F50C", "Power adapter"), ("\U0001F50B", "USB charging") }),
        "787" => ("Boeing 787-10", new[] { ("\U0001F4FA", "TV"), ("\U0001F4F6", "Wi-Fi"), ("\U0001F50C", "Power adapter"), ("\U0001F50B", "USB charging") }),
        "333" => ("Airbus A330", new[] { ("\U0001F4FA", "TV"), ("\U0001F4F6", "Wi-Fi"), ("\U0001F50C", "Power adapter") }),
        _ => ("", System.Array.Empty<(string, string)>()),
    };

    // order flightStatus → (label, badge bg, badge fg) matching the site's flight-status colours
    static (string? label, System.Windows.Media.Brush bg, System.Windows.Media.Brush fg) FlightStatusInfo(string? code)
    {
        var c = (code ?? "").Trim().ToLowerInvariant().Replace("_", "").Replace(" ", "");
        return c switch
        {
            "scheduled" or "planned" or "ontime" => ("On time", Theme.DeepGreen, Brushes.White),
            "delayed" or "delay" => ("Delayed", Theme.Orange, Brushes.Black),
            "cancelled" or "canceled" => ("Cancelled", Theme.Red, Brushes.White),
            "departed" => ("Departed", Theme.Blue, Brushes.Black),
            "enroute" => ("En route", Theme.Blue, Brushes.Black),
            "boarding" => ("Boarding", Theme.DeepGreen, Brushes.White),
            "landed" or "arrived" => ("Landed", Theme.Muted, Brushes.Black),
            "diverted" => ("Diverted", Theme.Orange, Brushes.Black),
            "cancelled_ct" => ("Cancelled", Theme.Red, Brushes.White),
            "" => (null!, System.Windows.Media.Brushes.Transparent, System.Windows.Media.Brushes.Transparent),
            _ => (char.ToUpperInvariant(c[0]) + c[1..], Theme.Muted, Brushes.Black),
        };
    }

    private UIElement BuildTripSection(Trip trip, Segment seg, FlightLoadResponse? load, OrderResponse? order, FlightStatusResponse? fs, DateTime? checkinAt)
    {
        var sec = new StackPanel();
        var p = new StackPanel { Margin = new Thickness(0, 1, 0, 6), Visibility = Visibility.Visible };   // collapsible body (onboard onwards)
        var k = $"{trip.BookingId}:{seg.Origin}{seg.Destination}{seg.DepartureDate}";   // unique per segment (date included — two EY101s coexist)
        bool expanded = _expanded.TryGetValue(k, out var ex) ? ex : k == _nextKey;   // default: only next flight open

        // the leg (terminal/times/model/status) from the order, matched to this segment by
        // route + DATE (flight number alone is ambiguous: the missed and rebooked flights are both EY101)
        var orderSeg = order?.Segments?.FirstOrDefault(s => FindLegIn(s, seg) != null)
                       ?? order?.Segments?.FirstOrDefault();
        var legs = orderSeg?.Legs ?? new();
        var leg = FindLegOf(order, seg);   // the render chain — single source shared with the check-in anchor (T73)
        var model = leg?.AirCraftDetails?.Model ?? AircraftInfo(leg?.AirCraftDetails?.Make).model;
        var svc = AircraftInfo(leg?.AirCraftDetails?.Make).services;
        var timer = FindTimer(order, leg);
        // operating carrier for the badge: the order carries it per leg, but wet-lease/codeshare
        // legs (e.g. "Wamos Air For Etihad Airways") omit it — then fall back to the trip's
        // non-EY code. Before enrichment (no leg yet) default to EY, never the trip list.
        var opCode = leg?.OperatingAirlineCode;
        if (leg != null && string.IsNullOrEmpty(opCode))
            opCode = (trip.OperatingAirlines ?? []).FirstOrDefault(c => !string.Equals(c, "EY", StringComparison.OrdinalIgnoreCase))
                     ?? leg.MarketingAirlineCode ?? "EY";
        if (string.IsNullOrEmpty(opCode)) opCode = "EY";

        // ── header: booking ref (left) · staff badge · status badge + collapse arrow (right) ──
        // badges live in their own auto columns so a long ref can never overlap them
        var header = new Grid { Cursor = System.Windows.Input.Cursors.Hand, Margin = new Thickness(0, 0, 0, 2), Background = System.Windows.Media.Brushes.Transparent };
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var refLine = new TextBlock { FontSize = Theme.Body, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        refLine.Inlines.Add(new Run(trip.BookingId) { Foreground = Theme.White, FontWeight = FontWeights.Bold });
        if (trip.StaffFlag)
        {
            // ref + STAFF badge share the left column in a horizontal panel: the badge sits
            // next to the ref (left side) without ever overlapping it
            var left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            left.Children.Add(refLine);
            left.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(Theme.Hex("#c8a951")),
                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0),
                Padding = new Thickness(3, 0, 3, 0),
                Child = new TextBlock { Text = "STAFF", FontSize = 7.5, FontWeight = FontWeights.Bold, Foreground = Brushes.Black },
            });
            Grid.SetColumn(left, 0); header.Children.Add(left);
        }
        else
        {
            Grid.SetColumn(refLine, 0); header.Children.Add(refLine);
        }

        // match this segment's operational flight-status by journey DATE + route + number
        // (both outbound flights are EY101 — number alone would match the wrong journey)
        var fsFlt = fs?.FlightStatus?
            .Where(j => j.SearchDate == seg.DepartureDate
                        && (j.SearchOrigin == seg.Origin || j.SearchDestination == seg.Destination))
            .SelectMany(j => j.Ond ?? []).SelectMany(o => o.Flights ?? [])
            .FirstOrDefault(f => f.Number == seg.MarketingFlightNumber)
            ?? fs?.FlightStatus?
            .Where(j => j.SearchDate == seg.DepartureDate)
            .SelectMany(j => j.Ond ?? []).SelectMany(o => o.Flights ?? [])
            .FirstOrDefault();

        // badge: operational status ("Arrived late", "Scheduled"…) coloured by statusType when
        // available; otherwise the order's static flightStatus via the label map
        (string? label, System.Windows.Media.Brush bg, System.Windows.Media.Brush fg) st;
        if (!string.IsNullOrEmpty(fsFlt?.Status))
        {
            var type = (fsFlt!.StatusType ?? "").Trim().ToLowerInvariant();
            st = type switch
            {
                "success" => (fsFlt.Status, Theme.DeepGreen, Brushes.White),
                "warning" => (fsFlt.Status, Theme.Orange, Brushes.Black),
                "error" or "danger" or "critical" => (fsFlt.Status, Theme.Red, Brushes.White),
                _ => (fsFlt.Status, Theme.Muted, Brushes.Black),
            };
        }
        else st = FlightStatusInfo(leg?.FlightStatus);
        var (stLabel, stBg, stFg) = st;
        if (stLabel != null)
        {
            var badge = new Border
            {
                CornerRadius = new CornerRadius(2), Background = stBg, Padding = new Thickness(3, 0, 3, 0),
                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 1, 0),
                Child = new TextBlock { Text = stLabel, FontSize = 7.5, FontWeight = FontWeights.Bold, Foreground = stFg, Margin = new Thickness(0) },
            };
            Grid.SetColumn(badge, 2); header.Children.Add(badge);
            FlashIfChanged($"status:{k}", badge, stLabel);
        }

        var arrow = new TextBlock { Text = expanded ? "\u25BE" : "\u25B8", Foreground = Theme.White, FontSize = 13, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(1, 0, 0, 0) };
        Grid.SetColumn(arrow, 3); header.Children.Add(arrow);
        FlashIfChanged($"ref:{k}", refLine, trip.BookingId + (trip.StaffFlag ? " STAFF" : ""));

        // toggle collapse on header click
        void Toggle(object? s, System.Windows.Input.MouseButtonEventArgs e)
        {
            bool open = p.Visibility != Visibility.Visible;
            p.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            arrow.Text = open ? "\u25BE" : "\u25B8";
            _expanded[k] = open;
        }
        header.MouseLeftButtonUp += Toggle;   // transparent header covers the whole row incl. the arrow (single toggle)
        sec.Children.Add(header);

        // staff/ID90 check-in is the green-tick on the current traveller in the boarding listing (not the paid-ticket leg flag)
        bool checkedIn = leg?.CheckedInFlag == true
            || (load?.Boarding?.EconomyOnloadList ?? []).Any(e => e.IsCurrentStaffTraveler && e.CheckedIn == "green-tick")
            || (load?.Boarding?.BusinessOnloadList ?? []).Any(e => e.IsCurrentStaffTraveler && e.CheckedIn == "green-tick");

        sec.Children.Add(RouteBlock(k, seg, leg, model, opCode, Math.Max(0, legs.Count - 1), checkedIn, timer, checkinAt, load?.Load, fsFlt));
        p.Visibility = expanded ? Visibility.Visible : Visibility.Collapsed;

        if (svc.Length > 0)
        {
            var ob = new StackPanel();
            foreach (var (glyph, label) in svc)
            {
                var ln = new TextBlock { FontSize = 8, Foreground = Theme.Blue, Margin = new Thickness(0, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
                ln.Inlines.Add(new Run($"{glyph} ") { Foreground = Theme.Blue, FontFamily = new FontFamily("Segoe UI Emoji, Segoe UI Symbol") });
                ln.Inlines.Add(new Run(label) { Foreground = Theme.Blue });
                ob.Children.Add(ln);
                FlashIfChanged($"svc:{k}:{label}", ln, label);   // flash the value, never the "Available onboard" label
            }
            p.Children.Add(CollapsibleSub($"{k}:onboard", "Available onboard", ob));
        }

        // ── Baggage & meal (from the order traveller data, meal derived from cabin) ──
        var pax = PaxPanel(k, leg);
        if (pax != null) p.Children.Add(CollapsibleSub($"{k}:baggage", "Baggage & meal", pax));

        if (load?.Load?.CabinCounters is { Count: > 0 } cabs)
        {
            p.Children.Add(Hdr("LOAD"));
            p.Children.Add(LoadTable(k, cabs));
        }

        if (load?.Boarding != null)
        {
            p.Children.Add(Hdr("LISTING"));
            var lg = new Grid();
            // star columns so the listing spans the widget width; the Prio column needs extra room:
            // its split cell (" 6/ 1") must never overflow under the Name cell (clipped first digit)
            double[] w = { 1.35, 1.35, 1.6, 0.5, 1.0 };
            for (int c = 0; c < 5; c++) lg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w[c], GridUnitType.Star) });
            var ecoList = load.Boarding.EconomyOnloadList ?? [];
            // The web's business section merges TWO payload lists: businessOnloadList AND
            // firstOnloadList — confirmed passengers (e.g. the first passenger with a seat
            // assigned) land in firstOnloadList, so the gadget must union them: they are shown
            // AND they consume the site's priority slots (the first listed staff after a
            // granted entry is number 1). A name in both lists keeps the granted (seated) entry.
            var bizList = (load.Boarding.BusinessOnloadList ?? [])
                .Concat(load.Boarding.FirstOnloadList ?? [])
                .GroupBy(e => e.LastName + "|" + e.FirstName)
                .Select(g => g.OrderBy(e => SeatGranted(e) ? 0 : 1).First())
                .ToList();
            var bizMap = bizList.ToDictionary(e => e.LastName + "|" + e.FirstName);
            var ecoCab = load.Load?.CabinCounters?.FirstOrDefault(c => c.CabinName == "economy");
            var bizCab = load.Load?.CabinCounters?.FirstOrDefault(c => c.CabinName == "business");
            // The site numbers priorities from 1 INCLUDING the Confirmed/Accepted staff — even
            // while their seat field is still "-" (capture 2026-12-27: D CAL + S RUI Confirmed
            // seat="-" prio=null occupy slots 1-2; the first Listed carries raw prio 3). The
            // verdict needs the rank AMONG UNCONFIRMED staff, so subtract EVERY confirmed/
            // accepted entry ahead. User 2026-12-27: confirmed staff already hold a seat
            // (counted in booked) — they do NOT consume the open-seat allotment; the green
            // ranks start from the non-confirmed ones (first listed after 2 confirmed = 1).
            int confirmedAhead = ecoList.Count(Granted);
            int bizAhead = bizList.Count(Granted);
            // Passengers listed ONLY in business (no economy entry) get their own rows — e.g.
            // the first business passenger, confirmed with a seat assigned: invisible before,
            // because the listing iterated the economy entries only.
            var ecoKeys = new HashSet<string>(ecoList.Select(e => e.LastName + "|" + e.FirstName));
            var bizOnly = bizList
                .Where(b => !ecoKeys.Contains(b.LastName + "|" + b.FirstName))
                .GroupBy(b => b.LastName + "|" + b.FirstName).Select(g => g.First()).ToList();
            for (int r = 0; r < 1 + ecoList.Count + bizOnly.Count; r++) lg.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            string[] hd = { "Prio", "Name", "Status", "Ci", "Seat" };
            for (int c = 0; c < 5; c++)
            {
                var t = new TextBlock { Text = hd[c], FontSize = 8, Foreground = Theme.White, FontWeight = FontWeights.Bold, Margin = new Thickness(c == 0 ? 0 : 2, 0, c == 4 ? 0 : 2, 1) };
                Grid.SetColumn(t, c); Grid.SetRow(t, 0); lg.Children.Add(t);
            }
            int row = 1;
            // Business-only passengers first: the site lists the confirmed business passenger
            // (granted, seat assigned) at the TOP of its business section, so his row goes first
            foreach (var b in bizOnly)
            {
                ListingRow(lg, k, row, null, b, ecoCab, bizCab, null, bizAhead);
                row++;
            }
            foreach (var e in ecoList)
            {
                int? effPri = Granted(e) ? null
                    : e.Priority.HasValue ? e.Priority - confirmedAhead : null;
                ListingRow(lg, k, row, e, bizMap.GetValueOrDefault(e.LastName + "|" + e.FirstName),
                    ecoCab, bizCab, effPri, bizAhead);
                row++;
            }
            p.Children.Add(lg);
        }

        sec.Children.Add(p);
        return sec;
    }


    private UIElement LoadRow(string booking, CabinCounters c)
    {
        int cap = P(c.Counters.Capacity), bkd = P(c.Counters.Booked);
        int ck = P(c.Counters.Accepted), sb = P(c.Counters.Standby);
        int ls = P(c.Counters.Listed), op = P(c.Counters.Availability);
        bool over = bkd > cap;
        string lbl = c.CabinName == "economy" ? "ECY" : "BIZ";
        var ln = new TextBlock { FontSize = 9, Margin = new Thickness(0, 0, 0, 1) };
        ln.Inlines.Add(new Run($"{lbl} ") { Foreground = Theme.White, FontWeight = FontWeights.Bold });
        ln.Inlines.Add(new Run($"{bkd}/{cap}") { Foreground = over ? Theme.Red : Theme.White });
        ln.Inlines.Add(new Run(" ck") { Foreground = Theme.Muted });
        ln.Inlines.Add(new Run($" {ck}") { Foreground = Theme.Green });
        ln.Inlines.Add(new Run(" sb") { Foreground = Theme.Muted });
        ln.Inlines.Add(new Run($" {sb}") { Foreground = Theme.Yellow });
        ln.Inlines.Add(new Run(" ls") { Foreground = Theme.Muted });
        ln.Inlines.Add(new Run($" {ls}") { Foreground = Theme.White });
        ln.Inlines.Add(new Run(" op") { Foreground = Theme.Muted });
        ln.Inlines.Add(new Run($" {op}") { Foreground = op > 0 ? Theme.Green : Theme.Red });
        FlashIfChanged($"load:{booking}:{c.CabinName}", ln, $"{bkd}/{cap} {ck} {sb} {ls} {op}");
        return ln;
    }

    private void ListingRow(Grid lg, string booking, int row, StaffEntry? e, StaffEntry? biz,
        CabinCounters? ecoCab, CabinCounters? bizCab, int? ecoEffPri, int bizAhead)
    {
        var self = e ?? biz!;   // identity/seat/check-in source: the economy entry, or the business-only one
        var pc = self.IsCurrentStaffTraveler ? Theme.Yellow : Theme.Blue;
        // per-cabin fly-ability verdict (independent — never mixed across cabins), using the
        // rank AMONG UNCONFIRMED staff (ecoEffPri/bizEffPri): green = safe vs booked (incl.
        // GRANTED staff — Confirmed/Accepted, whose committed seat already counts as booked),
        // blue = LUCKY (needs paid no-shows at check-in close), red = checked-in count kicks
        // them out. Confirmed/Accepted entries get the green verdict WITHOUT a computed rank —
        // they hold a seat and are NOT part of the open-seat allotment (user 2026-12-27: the
        // green ranks start from the non-confirmed ones). Business granted entries (e.g. the
        // confirmed first passenger) are subtracted ahead like economy. Only the NAME keeps a
        // distinct identity color (yellow for me).
        var ecoV = StaffVerdict(ecoEffPri, ecoCab, Theme.Green);
        int? bizEffPri = biz == null ? null
            : Granted(biz) ? null
            : biz.Priority.HasValue ? biz.Priority - bizAhead : null;
        var bizV = biz == null ? Theme.Green : StaffVerdict(bizEffPri, bizCab, Theme.Green);
        string fn = self.FirstName ?? "", ln = self.LastName ?? "";
        string nm = $"{(fn.Length > 0 ? fn[..1] : "?")} {(ln.Length > 0 ? ln[..3] : "?")}";
        // "Accepted" = seat granted (same fly-ability as Confirmed, no priority); "Not" = rejected
        string stE = e == null ? "---" : e.Status switch { "Confirmed" => "Con", "Accepted" => "Acc", "Listed" => "Lis", _ => "Not" };
        string stB = biz == null ? "---" : biz.Status switch { "Confirmed" => "Con", "Accepted" => "Acc", "Listed" => "Lis", _ => "Not" };
        string ciSrc = (e?.CheckedIn ?? biz?.CheckedIn) ?? "";
        string ci = ciSrc == "green-tick" ? "\u2713" : ciSrc == "red-cross" ? "\u2717" : "-";
        // seat from the load & priority data when available: economy first, business when it is
        // the only cabin that has one assigned
        string seat = !string.IsNullOrWhiteSpace(e?.Seat) && e!.Seat != "-" ? e.Seat
            : (!string.IsNullOrWhiteSpace(biz?.Seat) && biz!.Seat != "-" ? biz.Seat : "-");
        // key includes the row index: two staff can share a name (e.g. two "P GAR"), and a
        // name-only key would make them fight over the same flash signature → permanent flash
        string id = $"{booking}:{row}:{fn}|{ln}";

        TextBlock C(int col, string txt, System.Windows.Media.Brush b)
        {
            var t = new TextBlock { Text = txt, FontSize = 8, Foreground = b, FontFamily = new FontFamily("Consolas"), Margin = new Thickness(col == 0 ? 0 : 2, 0, col == 4 ? 0 : 2, 1) };
            Grid.SetColumn(t, col); Grid.SetRow(t, row); lg.Children.Add(t);
            return t;
        }
        // two-cabin cell: left half (economy) + "/" + right half (business), each in its own verdict color
        TextBlock CSplit(int col, string left, System.Windows.Media.Brush lb, string right, System.Windows.Media.Brush rb, bool leftPad)
        {
            var t = new TextBlock { FontSize = 8, FontFamily = new FontFamily("Consolas"), Margin = new Thickness(col == 0 ? 0 : 2, 0, col == 4 ? 0 : 2, 1) };
            t.Inlines.Add(new System.Windows.Documents.Run(leftPad ? left.PadLeft(2) : left) { Foreground = lb });
            t.Inlines.Add(new System.Windows.Documents.Run("/") { Foreground = Theme.Muted });
            t.Inlines.Add(new System.Windows.Documents.Run(leftPad ? right.PadRight(2) : right) { Foreground = rb });
            Grid.SetColumn(t, col); Grid.SetRow(t, row); lg.Children.Add(t);
            return t;
        }

        // Prio column = the site's RAW number, exactly as the web shows it (user 2026-12-25:
        // web shows 2 → gadget must show 2); granted entries show blank like the site.
        // The rank AMONG LISTED (ecoEffPri/bizEffPri) is used ONLY for the verdict colors.
        int? ecoShow = e == null || SeatGranted(e) ? null : e.Priority;
        int? bizShow = biz == null || SeatGranted(biz) ? null : biz.Priority;
        string priTxt = $"{P2(ecoShow)}/{P2(bizShow)}";
        FlashIfChanged($"list:{id}:pri",
            CSplit(0, P2(ecoShow), e == null ? Theme.Muted : ecoV, P2(bizShow), bizV, true), priTxt);
        C(1, nm, pc);
        string stTxt = $"{stE}/{stB}";
        // "Not" (not accepted) keeps its red regardless of the verdict; a business-only row's
        // economy half ("---") is muted
        FlashIfChanged($"list:{id}:st",
            CSplit(2, stE, stE == "Not" ? Theme.Red : e == null ? Theme.Muted : ecoV, stB, stB == "Not" ? Theme.Red : bizV, false), stTxt);
        FlashIfChanged($"list:{id}:ci", C(3, ci, ci == "\u2713" ? Theme.Green : ci == "\u2717" ? Theme.Red : Theme.Muted), ci);
        FlashIfChanged($"list:{id}:seat", C(4, seat, seat != "-" ? Theme.Green : Theme.Muted), seat);
    }

    private static string FmtPri(int? e, int? b) => $"{e,2}/{b,-2}";
    private static string P2(int? v) => (v.HasValue ? v.Value.ToString() : "").PadLeft(2);

    /// <summary>The order's mybCheckInTimer countdown (days/hours/mins) as compact stable text,
    /// e.g. "5d 23h 11m" / "3h 40m" / "25m". Shown as-is: the payload is relative by design.</summary>
    private static string Countdown(CheckInTimer t)
    {
        var parts = new List<string>();
        if (t.Days > 0) parts.Add($"{t.Days}d");
        if (t.Days > 0 || t.Hours > 0) parts.Add($"{t.Hours}h");
        if (t.Mins > 0 || parts.Count == 0) parts.Add($"{t.Mins}m");
        return string.Join(" ", parts);
    }

    /// <summary>FLYING status — Confirmed/Accepted: the seat is committed (the site shows
    /// these entries without a priority number and counts them in the booked total, even
    /// while the seat field is still "-"). Such entries occupy priority slots ahead of the
    /// listed staff (subtracted in confirmedAhead/bizAhead) and get the green verdict
    /// without a computed rank — user 2026-12-27: they do NOT consume the open-seat
    /// allotment; the green ranks start from the non-confirmed ones.</summary>
    private static bool Granted(StaffEntry s) => s.Status is "Confirmed" or "Accepted";

    /// <summary>Seat FIELD assigned in the load data — drives the Seat column and the
    /// blank-priority display only (the site shows the number only while the seat is
    /// unassigned). The verdict/counting uses Granted (status), not this.</summary>
    private static bool SeatGranted(StaffEntry s) =>
        s.Status is "Confirmed" or "Accepted" && !string.IsNullOrWhiteSpace(s.Seat) && s.Seat != "-";

    /// <summary>Fly-ability verdict per cabin (economy and business are independent).
    /// green = safe against the BOOKED count (effPri ≤ cap − booked), or granted
    /// (Confirmed/Accepted — committed seat already counted in booked — no priority);
    /// blue = LUCKY — cannot make it against booked, but paid no-shows at check-in close
    /// free seats that may reach them (effPri ≤ cap − checked-in);
    /// red = the checked-in count kicks them out (effPri > cap − checked-in).
    /// `effPri` is the rank AMONG UNCONFIRMED staff: the site numbers priorities from 1
    /// including the confirmed staff, so the first listed staff (e.g. displayed 3 after
    /// 2 confirmed) is rank 1 and competes for the OPEN seats (cap − booked).</summary>
    private static System.Windows.Media.Brush StaffVerdict(int? effPri, CabinCounters? cab, System.Windows.Media.Brush baseB)
    {
        if (effPri == null || cab == null) return baseB;
        int cap = P(cab.Counters.Capacity), bkd = P(cab.Counters.Booked), acc = P(cab.Counters.Accepted);
        if (effPri.Value <= Math.Max(0, cap - bkd)) return baseB;          // green — plenty of slots
        if (effPri.Value <= Math.Max(0, cap - acc)) return Theme.Blue;      // blue — needs no-shows
        return Theme.Red;                                                   // red — kicked out
    }

    // first non-empty among candidate schedule-change fields (original vs scheduled naming varies)
    private static string? Orig(params string?[] xs) => xs.FirstOrDefault(s => !string.IsNullOrEmpty(s));

    private static int P(string? s) => int.TryParse(s, out var v) ? v : 0;
    private static string ShortDate(string iso)
        => DateTime.TryParse(iso, out var d) ? d.ToString("d MMM", System.Globalization.CultureInfo.GetCultureInfo("en-US")) : iso;
    private static TextBlock Hdr(string t) => new() { Text = t, Foreground = Theme.White, FontSize = 9, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 4, 0, 1) };

    /// <summary>A collapsible sub-section: a clickable header (arrow + title) that toggles the
    /// body, COLLAPSED by default. The open/closed state is persisted in _subExpanded so the
    /// user's choice survives the tree rebuild on every refresh. Used for "Available onboard"
    /// and "Baggage & meal" (two independent sections).</summary>
    private UIElement CollapsibleSub(string stateKey, string title, UIElement body)
    {
        bool open = _subExpanded.TryGetValue(stateKey, out var ex) && ex;   // default collapsed
        var panel = new StackPanel { Margin = new Thickness(0, 2, 0, 1) };
        // full-width clickable row: title left, arrow right — same size/style as the per-flight arrow
        var hdr = new Grid
        {
            Background = System.Windows.Media.Brushes.Transparent,
            Tag = "clickable",   // so the window drag doesn't steal the press (GadgetWindow.IsClickable)
        };
        hdr.ColumnDefinitions.Add(new ColumnDefinition());
        hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var titleTb = new TextBlock
        {
            Text = title, Foreground = Theme.White, FontSize = 9, FontWeight = FontWeights.Bold,
            VerticalAlignment = VerticalAlignment.Center, Cursor = System.Windows.Input.Cursors.Hand,
        };
        Grid.SetColumn(titleTb, 0); hdr.Children.Add(titleTb);
        var arrow = new TextBlock
        {
            Text = open ? "\u25BE" : "\u25B8", FontSize = 13, Foreground = Theme.White,
            VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right,
            Cursor = System.Windows.Input.Cursors.Hand,
        };
        Grid.SetColumn(arrow, 1); hdr.Children.Add(arrow);
        hdr.MouseLeftButtonUp += (_, _) =>
        {
            bool nowOpen = body.Visibility != Visibility.Visible;
            body.Visibility = nowOpen ? Visibility.Visible : Visibility.Collapsed;
            arrow.Text = nowOpen ? "\u25BE" : "\u25B8";
            _subExpanded[stateKey] = nowOpen;
        };
        panel.Children.Add(hdr);
        body.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        panel.Children.Add(body);
        return panel;
    }

    /// <summary>Flash `el` non-stop (until the user clicks the gadget) when its text differs
    /// from the previous render of `key`. The key stays "pending" so it keeps flashing across
    /// tree rebuilds; a later change updates the value and keeps flashing with the newest text.
    /// `persistent` keys (open check-in) survive the click-stop: they flash until the status changes.</summary>
    private void FlashIfChanged(string key, UIElement el, string text, bool persistent = false)
    {
        // during the enrichment stages the data is still "loading" — don't flash and don't
        // touch _sig, so the FINAL render compares against the previous COMPLETE cycle
        if (_suppressFlash) return;
        bool seen = _sig.TryGetValue(key, out var last);
        _sig[key] = text;
        if (seen && last != text) _pending.Add(key);   // value changed → mark pending
        if (persistent) _pending.Add(key);             // open check-in → flash until the status changes
        // a chk: status that is no longer "open" (closed / checked in / opens later) stops the flash:
        // the status change itself is the acknowledgment the user wanted
        else if (key.StartsWith("chk:", StringComparison.Ordinal)) _pending.Remove(key);
        if (_pending.Contains(key))
        {
            Blinker.FlashForever(el);                  // (re)start flash on the (rebuilt) element
            _flashing.Add(el);
            if (key.StartsWith("chk:", StringComparison.Ordinal)) _chkFlashing.Add(el);
        }
    }

    /// <summary>Clear every running flash (user acknowledged the changes by clicking the gadget),
    /// EXCEPT the open-check-in link: that one keeps flashing until the check-in status changes.</summary>
    private void StopAllFlashes()
    {
        foreach (var el in _flashing) if (!_chkFlashing.Contains(el)) Blinker.Stop(el);
        _flashing.RemoveAll(el => _chkFlashing.Contains(el));
        _chkFlashing.Clear();   // rebuilt elements re-register on the next render; the animation keeps running
        _pending.RemoveWhere(k => !k.StartsWith("chk:", StringComparison.Ordinal));
    }

    /// <summary>Drop tracked elements no longer in the visual tree (tree is rebuilt each refresh).</summary>
    private void PruneFlashing()
    {
        _flashing.RemoveAll(el => PresentationSource.FromVisual(el) == null);
        _chkFlashing.RemoveWhere(el => PresentationSource.FromVisual(el) == null);
    }

    /// <summary>Traveler-perspective default expansion: the flight you can act on —
    /// check-in open — wins; else the next not-yet-landed flight. Landed flights
    /// (like a missed one) stay collapsed: their details are of no use anymore.</summary>
    private static string? DefaultExpandKey(List<TripView> views)
    {
        var open = views.FirstOrDefault(FlightCheckinOpen);
        if (open != null) return open.Key;
        foreach (var v in views)
        {
            if (FltLanded(v)) continue;
            return v.Key;
        }
        return views.Count > 0 ? views[0].Key : null;
    }

    /// <summary>True when the flight is in the past (date) or the order/flight-status says
    /// it has landed/arrived — a missed flight keeps no actionable details.</summary>
    private static bool FltLanded(TripView v)
    {
        if (DateTime.TryParse(v.Segment.DepartureDate, out var d) && d.Date < DateTime.Today) return true;
        var orderSeg = v.Order?.Segments?.FirstOrDefault(s => FindLegIn(s, v.Segment) != null);
        var leg = FindLegIn(orderSeg, v.Segment);
        var st = (leg?.FlightStatus ?? "").Trim().ToLowerInvariant().Replace("_", "").Replace(" ", "");
        return st is "landed" or "arrived" or "arrivedlate" or "cancelled" or "canceled";
    }

    /// <summary>Set the refresh cadence: fast (RefreshMinutes) when a flight's check-in is open, else slow.</summary>
    private void Schedule(bool urgent)
    {
        var iv = int.TryParse(Environment.GetEnvironmentVariable("GADGET_REFRESH_SEC"), out int s) && s > 0
            ? TimeSpan.FromSeconds(s)
            : TimeSpan.FromMinutes(urgent ? Cfg.Data.RefreshMinutes : Cfg.Data.SlowRefreshMinutes);
        _timer.Stop();
        _timer.Interval = iv;
        _timer.Start();
    }

    private void ShowMsg(string m)
    {
        _tripsPanel.Children.Clear();
        _tripsPanel.Children.Add(new TextBlock { Text = m, Foreground = Theme.Muted, FontSize = Theme.Body, TextWrapping = TextWrapping.Wrap });
    }

    /// <summary>Refresh the "updated HH:mm:ss" stamp NOW. Called at every stage that puts
    /// fresh data on screen (trips render, order lands, load lands, cycle end) — previously the
    /// stamp only moved in LoadDataAsync's finally block, so a slow 5-8 min cycle looked frozen.</summary>
    private void TouchStamp()
    {
        _lastUpdate = DateTime.Now;
        _timestamp.Text = $"updated {_lastUpdate:HH:mm:ss}";
    }

    /// <summary>True when this flight's check-in is open for the user — driven by the order's
    /// per-segment mybCheckInTimer ("within-window-label") and the checked-in state.</summary>
    /// <summary>Fast cadence while a flight is actionable: check-in open, OR already checked in
    /// and not landed (staff seat allocations keep landing until check-in closes 1 h before departure).</summary>
    private static bool FlightNeedsFastRefresh(TripView v)
    {
        if (FlightCheckinOpen(v)) return true;
        if (FltLanded(v)) return false;
        var orderSeg = v.Order?.Segments?.FirstOrDefault(s => FindLegIn(s, v.Segment) != null);
        var leg = FindLegIn(orderSeg, v.Segment);
        return leg?.CheckedInFlag == true
            || (v.Load?.Boarding?.EconomyOnloadList ?? []).Any(e => e.IsCurrentStaffTraveler && e.CheckedIn == "green-tick")
            || (v.Load?.Boarding?.BusinessOnloadList ?? []).Any(e => e.IsCurrentStaffTraveler && e.CheckedIn == "green-tick");
    }

    private static bool FlightCheckinOpen(TripView v)
    {
        var orderSeg = v.Order?.Segments?.FirstOrDefault(s => FindLegIn(s, v.Segment) != null);
        var leg = FindLegIn(orderSeg, v.Segment);
        var timer = FindTimer(v.Order, leg);
        if (timer != null)
        {
            if (string.Equals(timer.LabelKey, "within-window-label", StringComparison.OrdinalIgnoreCase))
                return leg?.CheckedInFlag != true;
            // Stale-seed guard (T76): a timer-label whose anchored OPEN moment has already
            // PASSED is open — the site flips labelKey to within-window on its next successful
            // order fetch, but while fetches fail the seed would otherwise report "opens
            // <past time>" forever and hold the 60-min slow cadence for hours.
            return string.Equals(timer.LabelKey, "timer-label", StringComparison.OrdinalIgnoreCase)
                   && leg?.CheckedInFlag != true
                   && !FltLanded(v)
                   && v.CheckinAt.HasValue && v.CheckinAt.Value <= DateTime.Now;
        }
        // no timer (e.g. order not yet loaded): fall back to the load acceptance status
        bool checkedIn = leg?.CheckedInFlag == true
            || (v.Load?.Boarding?.EconomyOnloadList ?? []).Any(e => e.IsCurrentStaffTraveler && e.CheckedIn == "green-tick")
            || (v.Load?.Boarding?.BusinessOnloadList ?? []).Any(e => e.IsCurrentStaffTraveler && e.CheckedIn == "green-tick");
        var acc = v.Load?.Load?.LegDCSStatuses?.AcceptanceStatus;
        return !checkedIn && string.Equals(acc, "OPEN", StringComparison.OrdinalIgnoreCase);
    }



    private static ImageSource LoadLogo()
    {
        var asm = System.Reflection.Assembly.GetExecutingAssembly();
        var name = asm.GetManifestResourceNames().First(n => n.EndsWith("app.png"));
        using var s = asm.GetManifestResourceStream(name)!;
        using var ms = new System.IO.MemoryStream();
        s.CopyTo(ms);
        var bmp = new System.Windows.Media.Imaging.BitmapImage();
        bmp.BeginInit();
        bmp.StreamSource = ms;
        bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }

    private static ImageSource LoadAppIcon() => Icons.Raster(LoadLogo(), 32);

    /// <summary>3-column trip card (Departure | flight · Non-stop | Arrival) mimicking manage-trip,
    /// with city names, terminals, duration, airline badge and aircraft link.</summary>
    private UIElement RouteBlock(string key, Segment? seg, OrderLeg? leg, string model, string op, int stops, bool checkedIn, CheckInTimer? timer, DateTime? checkinAt, LoadData? load, FsFlight? fsFlt)
    {
        var fn = leg != null ? $"{leg.MarketingAirlineCode ?? op}{leg.MarketingFlightNumber}"
            : load?.FlightDesignator is { } fd ? $"{fd.CarrierCode}{fd.FlightNumber}"
            : $"{op}{seg?.MarketingFlightNumber ?? ""}";
        var dur = fsFlt?.Duration ?? leg?.FlightDuration;
        // times/dates fall back to the flightLoad response when order (terminal/times) is unavailable
        string depT = leg?.DepartureTime ?? load?.DepartureTime ?? "";
        string arrT = leg?.ArrivalTime ?? load?.ArrivalTime ?? "";

        var g = new Grid { Margin = new Thickness(0, 2, 0, 3) };
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.05, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.05, GridUnitType.Star) });
        for (int i = 0; i < 3; i++) g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        // ── Departure (left) ──
        var depDate = leg?.DepartureDate ?? load?.DepartureDate ?? seg?.DepartureDate ?? "";
        var arrDate = leg?.ArrivalDate ?? load?.ArrivalDate ?? "";
        bool nextDay = !string.IsNullOrEmpty(depDate) && !string.IsNullOrEmpty(arrDate) && string.CompareOrdinal(arrDate, depDate) > 0;
        // Operational times come from flight-status (authoritative); fall back to the order times
        // and a last-seen baseline only when flight-status is unavailable for this segment.
        var fsd = fsFlt?.Departure;
        var fsa = fsFlt?.Arrival;
        // display priority: ACTUAL (flown/delayed) > estimated > scheduled — matches the site
        if (fsd != null) { depDate = fsd.ActualDate ?? fsd.EstimatedDate ?? fsd.ScheduledDate ?? depDate; }
        if (fsa != null) { arrDate = fsa.ActualDate ?? fsa.EstimatedDate ?? fsa.ScheduledDate ?? arrDate; }
        nextDay = !string.IsNullOrEmpty(depDate) && !string.IsNullOrEmpty(arrDate) && string.CompareOrdinal(arrDate, depDate) > 0;

        if (!_prevTimes.TryGetValue(key, out var base0))
            _prevTimes[key] = base0 = (depT, arrT, depDate, arrDate);
        _prevTimes[key] = (depT, arrT, depDate, arrDate);   // keep baseline fresh for order-only fallback

        var dep = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left };
        // departure: display time = estimated (if changed) else scheduled; strike scheduled when strikeoutFlag
        string depDisp = fsd != null ? HHmm(fsd.ActualTime ?? fsd.EstimatedTime ?? fsd.ScheduledTime) : HHmm(depT);
        bool depStrike = fsd?.StrikeoutFlag == true;
        string depStrikeTxt = fsd != null ? HHmm(fsd.ScheduledTime ?? "") : "";
        if (fsd == null) { depStrike = HHmm(base0.depT) != HHmm(depT); depStrikeTxt = HHmm(base0.depT); }
        Brush depBrush = depStrike ? (fsd?.UpdatedTimestampColor == "red" ? Theme.Red : fsd?.UpdatedTimestampColor == "black" ? Theme.White : Theme.Orange) : Theme.White;
        var depTb = new TextBlock { FontSize = 14, FontWeight = FontWeights.Bold, Foreground = depBrush };
        depTb.Inlines.Add(new Run(depDisp));
        dep.Children.Add(depTb);
        if (depStrike)
            dep.Children.Add(new TextBlock { Text = depStrikeTxt, FontSize = 9, Foreground = Theme.Muted, TextDecorations = System.Windows.TextDecorations.Strikethrough });
        bool depDateStrike = fsd?.StrikeoutDateFlag == true;
        dep.Children.Add(new TextBlock { Text = ShortDate(depDate), FontSize = 9, Foreground = depDateStrike ? Theme.Orange : Theme.White });
        if (depDateStrike && fsd != null)
            dep.Children.Add(new TextBlock { Text = ShortDate(fsd.ScheduledDate ?? ""), FontSize = 9, Foreground = Theme.Muted, TextDecorations = System.Windows.TextDecorations.Strikethrough });
        dep.Children.Add(new TextBlock { Text = seg?.Origin ?? leg?.OriginAirportCode ?? "", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Theme.White });
        dep.Children.Add(new TextBlock { Text = leg?.OriginCityName ?? "", FontSize = 7, Foreground = Theme.White });
        var depTerm = new List<string>();
        var tDep = fsd?.Terminal ?? leg?.DepartureTerminal; if (!string.IsNullOrEmpty(tDep)) depTerm.Add($"Terminal {tDep}");
        if (depTerm.Count > 0)
            dep.Children.Add(new TextBlock { Text = string.Join(" \u00B7 ", depTerm), FontSize = 7, Foreground = Theme.White });
        // gate on its own line (terminal+gate together clips in the narrow departure column)
        if (!string.IsNullOrEmpty(fsd?.Gate))
            dep.Children.Add(new TextBlock { Text = $"Gate {fsd!.Gate}", FontSize = 7, Foreground = Theme.White });
        Grid.SetColumn(dep, 0); g.Children.Add(dep);

        // ── Centre: airline badge, flight no, plane line, non-stop/duration, aircraft link ──
        var mid = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        mid.Children.Add(new Border
        {
            Width = 22, Height = 15, CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Center,
            Background = op == "EY" ? new SolidColorBrush(Theme.Hex("#c8a951")) : Theme.Blue,
            Child = new TextBlock { Text = op, FontSize = 8, FontWeight = FontWeights.Bold, Foreground = op == "EY" ? Brushes.Black : Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
        });
        var fnRun = new Run(fn) { Foreground = Theme.Orange };
        var fnLink = new System.Windows.Documents.Hyperlink(fnRun) { Foreground = Theme.Orange, TextDecorations = null, ToolTip = "Manage booking on etihad.com", NavigateUri = new Uri("https://www.etihad.com/en-ae/manage") };
        fnLink.RequestNavigate += (_, ev) => { OpenUrl(ev.Uri.ToString()); ev.Handled = true; };
        var fnTb = new TextBlock { FontSize = 8, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 1) };
        fnTb.Inlines.Add(fnLink);
        mid.Children.Add(fnTb);
        mid.Children.Add(new TextBlock { Text = "\u2500\u2500\u2500\u2708\u2500\u2500\u2500", FontSize = 7, Foreground = Theme.Muted, HorizontalAlignment = HorizontalAlignment.Center });
        var stopsLbl = stops <= 0 ? "Non-stop" : $"{stops} stop{(stops > 1 ? "s" : "")}";
        mid.Children.Add(new TextBlock { Text = stopsLbl, FontSize = 8, Foreground = Theme.White, HorizontalAlignment = HorizontalAlignment.Center });
        if (!string.IsNullOrEmpty(dur))
            mid.Children.Add(new TextBlock { Text = dur, FontSize = 7, Foreground = Theme.White, HorizontalAlignment = HorizontalAlignment.Center });
        var aircraft = new Run(string.IsNullOrEmpty(model) ? "" : model) { Foreground = Theme.Orange };
        var link = new System.Windows.Documents.Hyperlink(aircraft) { Foreground = Theme.Orange, TextDecorations = null, ToolTip = "View aircraft on etihad.com", NavigateUri = new Uri("https://www.etihad.com/en-ae/plan/fly-with-etihad/our-fleet") };
        link.RequestNavigate += (_, ev) => { OpenUrl(ev.Uri.ToString()); ev.Handled = true; };
        var al = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 1, 0, 0), FontSize = 8, TextAlignment = TextAlignment.Center };
        al.Inlines.Add(link);
        Grid.SetColumn(mid, 1); g.Children.Add(mid);
        // aircraft model link spans the full card width on its own row, centred (so the name is never clipped)
        Grid.SetRow(al, 1); Grid.SetColumnSpan(al, 3); g.Children.Add(al);

        // check-in status — right under the aircraft link, always visible; hidden once checked in.
        // Driven by the order's per-segment mybCheckInTimer (same source as the site's manage-trip line):
        //   checkin-closed-label → "Online check-in is now closed" (muted)
        //   within-window-label  → "Check-in is open · closes HH:mm" (orange link, flashes until acknowledged)
        //   timer-label          → "Check-in opens 27 Dec 07:00" (blue)
        // The absolute time is the fetch-time anchor (view.CheckinAt = fetchTime + countdown) — stable
        // across refreshes and seeded across cycles (T73). Recomputing now+countdown at EVERY render
        // was the drift bug (fixed 2026-12-25); a missing anchor was the stale-countdown bug (fixed
        // 2026-12-26). Countdown text remains only as a last-resort fallback (no anchor at all).
        if (!checkedIn && timer != null)
        {
            // Stale-seed guard (T76): the timer-label anchor is the OPEN moment (fetch-time +
            // countdown). If it has PASSED, the window IS open — the site's labelKey flip to
            // within-window only arrives with the next successful order fetch; until then the
            // seed would render "Check-in opens <past time>" for hours. The close time is unknown
            // from a timer-label seed — it lands with the fresh order (then "closes HH:mm").
            bool staleOpen = string.Equals(timer.LabelKey, "timer-label", StringComparison.OrdinalIgnoreCase)
                && checkinAt.HasValue && checkinAt.Value <= DateTime.Now;
            bool open = string.Equals(timer.LabelKey, "within-window-label", StringComparison.OrdinalIgnoreCase)
                || staleOpen;
            var ci = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            string? label = timer.LabelKey switch
            {
                "checkin-closed-label" => "Online check-in is now closed",
                "within-window-label" => checkinAt.HasValue
                    ? $"Check-in is open \u00B7 closes {checkinAt.Value:HH:mm}"
                    : $"Check-in is open \u00B7 closes in {Countdown(timer)}",
                "timer-label" => staleOpen
                    ? "Check-in is open"
                    : checkinAt.HasValue
                        ? $"Check-in opens {checkinAt.Value.ToString("d MMM HH:mm", ci)}"
                        : $"Check-in opens in {Countdown(timer)}",
                _ => null,
            };
            if (label != null)
            {
                var chkTb = new TextBlock { FontSize = 8, HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 1, 0, 0), TextWrapping = TextWrapping.Wrap };
                if (open)
                {
                    var r = new Run(label) { Foreground = Theme.Orange };
                    var lk = new System.Windows.Documents.Hyperlink(r) { Foreground = Theme.Orange, TextDecorations = null, ToolTip = "Check in on etihad.com", NavigateUri = new Uri("https://www.etihad.com/en-ae/manage/check-in") };
                    lk.RequestNavigate += (_, ev) => { OpenUrl(ev.Uri.ToString()); ev.Handled = true; };
                    chkTb.Inlines.Add(lk);
                }
                else
                    chkTb.Text = label;
                chkTb.Foreground = open ? Theme.Orange : timer.LabelKey == "checkin-closed-label" ? Theme.Muted : Theme.Blue;
                Grid.SetRow(chkTb, 2); Grid.SetColumnSpan(chkTb, 3); g.Children.Add(chkTb);
                FlashIfChanged($"chk:{key}", chkTb, label, persistent: open);   // open → keeps flashing (click-proof) until the status changes
            }
        }

        // ── Arrival (right) ──
        var arr = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right };
        string arrDisp = fsa != null ? HHmm(fsa.ActualTime ?? fsa.EstimatedTime ?? fsa.ScheduledTime) : HHmm(arrT);
        bool arrStrike = fsa?.StrikeoutFlag == true;
        string arrStrikeTxt = fsa != null ? HHmm(fsa.ScheduledTime ?? "") : "";
        if (fsa == null) { arrStrike = HHmm(base0.arrT) != HHmm(arrT); arrStrikeTxt = HHmm(base0.arrT); }
        Brush arrBrush = arrStrike ? (fsa?.UpdatedTimestampColor == "red" ? Theme.Red : fsa?.UpdatedTimestampColor == "black" ? Theme.White : Theme.Orange) : Theme.White;
        var arrTime = new TextBlock { FontSize = 14, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right };
        arrTime.Inlines.Add(new Run(arrDisp) { Foreground = arrBrush });
        arrTime.Inlines.Add(new Run(nextDay ? " +1" : "") { Foreground = Theme.Orange, FontSize = 10 });
        arr.Children.Add(arrTime);
        if (arrStrike)
            arr.Children.Add(new TextBlock { Text = arrStrikeTxt, FontSize = 9, Foreground = Theme.Muted, TextDecorations = System.Windows.TextDecorations.Strikethrough, TextAlignment = TextAlignment.Right });
        bool arrDateStrike = fsa?.StrikeoutDateFlag == true;
        arr.Children.Add(new TextBlock { Text = ShortDate(arrDate.Length > 0 ? arrDate : depDate), FontSize = 9, Foreground = arrDateStrike ? Theme.Orange : Theme.White, TextAlignment = TextAlignment.Right });
        if (arrDateStrike && fsa != null)
            arr.Children.Add(new TextBlock { Text = ShortDate(fsa.ScheduledDate ?? ""), FontSize = 9, Foreground = Theme.Muted, TextDecorations = System.Windows.TextDecorations.Strikethrough, TextAlignment = TextAlignment.Right });
        arr.Children.Add(new TextBlock { Text = seg?.Destination ?? leg?.DestinationAirportCode ?? "", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Theme.White, TextAlignment = TextAlignment.Right });
        arr.Children.Add(new TextBlock { Text = leg?.DestinationCityName ?? "", FontSize = 7, Foreground = Theme.White, TextAlignment = TextAlignment.Right });
        var arrTerm = fsa?.Terminal ?? leg?.ArrivalTerminal;
        if (!string.IsNullOrEmpty(arrTerm))
            arr.Children.Add(new TextBlock { Text = $"Terminal {arrTerm}", FontSize = 7, Foreground = Theme.White, TextAlignment = TextAlignment.Right });
        Grid.SetColumn(arr, 2); g.Children.Add(arr);

        FlashIfChanged($"route:{key}", g, $"{fn}|{model}|{depDate}|{arrDate}|{depDisp}|{arrDisp}|{depStrikeTxt}|{arrStrikeTxt}|{fsd?.Terminal}|{arrTerm}|{fsd?.Gate}|{dur}|{stops}|{checkedIn}|{timer?.LabelKey}");
        return g;
    }

    /// <summary>"Baggage &amp; meal" panel from the order traveller (30kg checked / 7kg cabin) + meal derived from cabin class,
    /// rendered like "Available onboard" (glyph + label, one per line, left-aligned).</summary>
    private UIElement? PaxPanel(string key, OrderLeg? leg)
    {
        var tr = leg?.Travelers?.FirstOrDefault();
        if (tr == null) return null;
        var items = new List<(string glyph, string label)>();
        var ck = tr.FreeCheckedBaggageAllowance;
        var cb = tr.FreeCabinBaggageAllowance;
        string? checkedTxt = ck == null ? null
            : ck.Type == "pieces" ? $"{ck.Pieces} pc Checked"
            : $"{ck.Quantity}{(ck.WeightUnit == "kilogram" ? "kg" : ck.WeightUnit)} Checked";
        string? cabinTxt = cb == null ? null : $"{cb.Weight}kg Cabin";
        string? baggage = checkedTxt != null && cabinTxt != null ? $"{checkedTxt}, {cabinTxt}" : checkedTxt ?? cabinTxt;
        if (baggage != null) items.Add(("\U0001F9F3", baggage));
        string meal = leg?.CabinClassName switch
        {
            "Business" => "Premium", "First" => "First", "Economy" => "Standard", _ => null!,
        };
        if (!string.IsNullOrEmpty(meal)) items.Add(("\U0001F37D\uFE0F", meal));
        if (items.Count == 0) return null;

        var ob = new StackPanel { Margin = new Thickness(0, 3, 0, 1) };
        // r57: NO internal Hdr here — the CollapsibleSub wrapper already renders the
        // "Baggage & meal" title; this header used to duplicate it when expanded.
        foreach (var (glyph, label) in items)
        {
            var ln = new TextBlock { FontSize = 8, Foreground = Theme.Blue, Margin = new Thickness(0, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
            ln.Inlines.Add(new Run($"{glyph} ") { Foreground = Theme.Blue, FontFamily = new FontFamily("Segoe UI Emoji, Segoe UI Symbol") });
            ln.Inlines.Add(new Run(label) { Foreground = Theme.Blue });
            ob.Children.Add(ln);
            FlashIfChanged($"pax:{key}:{label}", ln, label);   // flash the value, never the "Baggage & meal" label
        }
        return ob;
    }


    /// <summary>Load table: label column (Capacity/Booked/Checked in/Listed/Open) + Economy + Business value columns.</summary>
    private UIElement LoadTable(string booking, List<CabinCounters> cabs)
    {
        CabinCounters? Cab(string n) => cabs.FirstOrDefault(c => c.CabinName == n);
        var eco = Cab("economy"); var biz = Cab("business");
        int P2(CabinCounters? c, Func<Counters, string?> f) => c == null ? 0 : P(f(c.Counters));
        var eCap = P2(eco, x => x.Capacity); var bCap = P2(biz, x => x.Capacity);
        var (eBkd, bBkd) = (P2(eco, x => x.Booked), P2(biz, x => x.Booked));
        var (eCk, bCk) = (P2(eco, x => x.Accepted), P2(biz, x => x.Accepted));
        var (eLs, bLs) = (P2(eco, x => x.Listed), P2(biz, x => x.Listed));
        var (eOp, bOp) = (P2(eco, x => x.Availability), P2(biz, x => x.Availability));

        var g = new Grid { Margin = new Thickness(0, 2, 0, 2) };
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (int i = 0; i < 6; i++) g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        TextBlock Cell(int col, int row, string text, System.Windows.Media.Brush b, bool bold = false, TextAlignment align = TextAlignment.Center, bool mono = true)
        {
            var t = new TextBlock { Text = text, FontSize = 8, Foreground = b, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal, TextAlignment = align, Margin = new Thickness(0, 0, 0, 1) };
            if (mono) t.FontFamily = new FontFamily("Consolas");   // values monospace for alignment; labels use the app font
            Grid.SetColumn(t, col); Grid.SetRow(t, row); g.Children.Add(t);
            return t;
        }
        Cell(1, 0, "Economy", Theme.White, true, mono: false); Cell(2, 0, "Business", Theme.White, true, mono: false);
        Cell(0, 1, "Capacity", Theme.White, align: TextAlignment.Left, mono: false);
        Cell(0, 2, "Booked", Theme.White, align: TextAlignment.Left, mono: false);
        Cell(0, 3, "Checked in", Theme.White, align: TextAlignment.Left, mono: false);
        Cell(0, 4, "Listed", Theme.White, align: TextAlignment.Left, mono: false);
        Cell(0, 5, "Open", Theme.White, align: TextAlignment.Left, mono: false);
        // flash only the value cells (never labels/headers): one key per value
        FlashIfChanged($"load:{booking}:eco:cap", Cell(1, 1, eCap.ToString(), Theme.Blue), eCap.ToString());
        FlashIfChanged($"load:{booking}:eco:bkd", Cell(1, 2, eBkd.ToString(), eBkd > eCap ? Theme.Red : Theme.Blue), eBkd.ToString());
        FlashIfChanged($"load:{booking}:eco:ck", Cell(1, 3, eCk.ToString(), Theme.Green), eCk.ToString());
        FlashIfChanged($"load:{booking}:eco:ls", Cell(1, 4, eLs.ToString(), Theme.Blue), eLs.ToString());
        FlashIfChanged($"load:{booking}:eco:op", Cell(1, 5, eOp.ToString(), eOp > 0 ? Theme.Green : Theme.Red), eOp.ToString());
        FlashIfChanged($"load:{booking}:biz:cap", Cell(2, 1, bCap.ToString(), Theme.Blue), bCap.ToString());
        FlashIfChanged($"load:{booking}:biz:bkd", Cell(2, 2, bBkd.ToString(), bBkd > bCap ? Theme.Red : Theme.Blue), bBkd.ToString());
        FlashIfChanged($"load:{booking}:biz:ck", Cell(2, 3, bCk.ToString(), Theme.Green), bCk.ToString());
        FlashIfChanged($"load:{booking}:biz:ls", Cell(2, 4, bLs.ToString(), Theme.Blue), bLs.ToString());
        FlashIfChanged($"load:{booking}:biz:op", Cell(2, 5, bOp.ToString(), bOp > 0 ? Theme.Green : Theme.Red), bOp.ToString());
        return g;
    }



    private static string HHmm(string? iso) =>
        TimeSpan.TryParse(iso, out var t) ? t.ToString(@"hh\:mm") : (iso?.Length >= 5 ? iso![..5] : "\u2013");

    private static void OpenUrl(string url)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true }); }
        catch { }
    }
}

