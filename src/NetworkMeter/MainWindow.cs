using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>Network Meter gadget: ext IP line (top), per-interface blocks, traffic graph.</summary>
public class MainWindow : GadgetWindow<NetSettings>
{
    private readonly Sampler _sampler = new();
    private readonly DispatcherTimer _timer;

    private readonly TextBlock _title = new();
    private readonly Grid _extGrid = new();             // ⟳ + Ext IP line (r5f)
    private readonly TextBlock _extIpLine = new();
    private string? _prevExtShown;                      // change-detect for the blink (r8-e)

    // "Last Change <dd MMM yyyy HH:mm:ss>" line under the External IP (r19 net-a)
    private readonly TextBlock _lastChangeLine = new();
    private readonly Run _lastChangeVal = new("---");
    private DateTime? _prevLastChange;

    // External-IP country (r12b) — a line under the IP, blinks when it changes.
    // r22 net-a: the country VALUE is an orange clickable link (flag image + name)
    // that opens a Google Maps view of the country in the default browser.
    private readonly TextBlock _countryLine = new();
    private readonly Run _countryVal = new("---");        // value part (blink flashes the line)
    private readonly System.Windows.Controls.Image _countryFlag = new()   // real flag image (r22)
    {
        Width = 10, Height = 6.5,                         // r37 net: half of the old 20×13
        VerticalAlignment = VerticalAlignment.Bottom,     // r37: sit on the line's bottom (was Center — floated high)
        Margin = new Thickness(1, 0, 3, 0),               // r38: one space between flag and value
        Visibility = Visibility.Collapsed,
    };
    private string? _prevCountry;
    private string? _prevCountryCode;                    // r22: flag/link rebuild trigger

    // Speed-test section (r12a) — below the External IP; runs speedtest.exe when on PATH
    private readonly SpeedTest _speed = new();
    private readonly StackPanel _spSection = new();
    private readonly Run _spServer = new("---");
    private readonly Run _spIsp = new("---");
    private readonly Run _spIdle = new("---");
    private readonly Run _spDown = new("---");
    private readonly Run _spDownLat = new("---");
    private readonly Run _spUp = new("---");
    private readonly Run _spUpLat = new("---");
    private readonly Run _spLoss = new("---");
    private readonly Run _spLast = new("---");
    private readonly TextBlock _spStatus = new();        // live progress while a test runs

    // show/hide individual (per-interface) graphs toggle (r12d)
    private readonly TextBlock _graphsToggle = new();
    private readonly TextBlock _filterToggle = new();   // "Filter low traffic" on the same line, right-aligned (r14 net-f)

    private readonly TextBlock _totalUpVal = new();
    private readonly TextBlock _totalDownVal = new();
    private readonly StackPanel _ifRows = new();
    private readonly LineGraph _graph = new();
    private readonly StackPanel _aggSection = new();     // aggregate header+totals+graph (r13 net-d)

    // cached per-interface visuals (#21)
    private readonly Dictionary<string, IfBlock> _blocks = new();
    private string _blockKey = "";

    // watchdog: if the sampler stops ticking (e.g. enumeration stall), force a refresh (#19)
    private long _lastTick;
    private int _stalledTicks;

    // external IP fetcher (background, cached — never blocks the UI thread)
    private readonly ExternalIp _extIp = new();

    // per-interface link-state memory (r18 net-b): a transition forces an ext-IP re-fetch.
    // r19 net-c: tracks ALL adapters (not just the selected ones) so a VPN like bestia
    // changes the external IP even when it is not part of the saved selection.
    private readonly Dictionary<string, bool> _prevLink = new();

    // r19 net-c: the external IP is also re-checked every 5 minutes, regardless of
    // link changes (a silent re-route — e.g. a tunnel exiting through another node —
    // would otherwise go unnoticed).
    private DateTime _lastExtIpPoll = DateTime.MinValue;
    private static readonly TimeSpan ExtIpPollInterval = TimeSpan.FromMinutes(2);

    // r20 net-c: delayed re-fetch schedule after a link transition (+3 s, +8 s, +20 s)
    private DateTime? _extIpRetryAt;
    private int _extIpRetryStep;
    private static readonly int[] ExtIpRetryDelaySec = { 3, 8, 20 };

    // r22 net-c: DEFAULT-ROUTE fingerprint of the whole machine (adapter, metric per up
    // adapter). Switching bestia → bestia_full does NOT change any adapter's
    // OperationalStatus (both tunnels stay Up) — it rewrites the default-route table,
    // which this fingerprint catches and turns into a forced ext-IP re-fetch.
    private string _prevDefaultRoutes = "";

    public MainWindow() : base("NetworkMeter", new ConfigStore<NetSettings>("NetworkMeter"))
    {
        Title = "Network";

        var root = new StackPanel { Margin = new Thickness(4, 6, 4, 4) };
        ContentHost.Children.Add(root);

        // ── header: [icon] Network Meter ──
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition());

        var icon = new Image { Source = Icons.Network, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };   // wifi glyph (header)
        Grid.SetColumn(icon, 0); header.Children.Add(icon);
        Icon = Icons.Raster(Icons.Network);           // rasterized: the taskbar HICON conversion needs a BitmapSource

        _title.Text = "Network Meter";
        _title.Foreground = Theme.TitleFg;       // white + bold (#13)
        _title.FontSize = Theme.Title;
        _title.FontWeight = FontWeights.Bold;
        _title.Margin = new Thickness(6, 0, 0, 0);
        _title.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(_title, 1); header.Children.Add(_title);

        root.Children.Add(header);

        // ── totals — aggregate up/down (#c r4) under an "Aggregated" header (#d r5);
        //    both are inserted together just ABOVE the aggregate graph (below the
        //    interfaces, so the header belongs to its graph) ──
        var aggrHdr = new TextBlock { Text = "Aggregated", Foreground = Theme.White, FontSize = Theme.Body, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 4, 0, 0) };

        var totalsRow = new TextBlock
        {
            FontSize = Theme.Body,
            Margin = new Thickness(0, 1, 0, 1),
            HorizontalAlignment = HorizontalAlignment.Right,   // aggregated rates right-aligned (r8 net-c)
        };
        totalsRow.Inlines.Add(new Run("\u25B2 ") { Foreground = Theme.Green });
        _totalUpVal.Foreground = Theme.Green;
        totalsRow.Inlines.Add(_totalUpVal);
        totalsRow.Inlines.Add(new Run("   \u25BC ") { Foreground = Theme.Yellow });
        _totalDownVal.Foreground = Theme.Yellow;
        totalsRow.Inlines.Add(_totalDownVal);

        // ── external IP line — printed just before the first interface (#N5):
        //    ⟳ button on the left (re-check now, r5f) and the IP is clickable (#N5/f) ──
        var extGrid = _extGrid;
        extGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        extGrid.ColumnDefinitions.Add(new ColumnDefinition());
        var refreshBtn = new TextBlock
        {
            Text = "\u27F3",                       // ⟳
            Foreground = Theme.Orange,             // clickable affordance (r16 global-c)
            FontSize = Theme.Body,
            Cursor = Cursors.Hand,
            Margin = new Thickness(0, 2, 2, 0),
            VerticalAlignment = VerticalAlignment.Top,
            ToolTip = "Re-check the external IP",
        };
        refreshBtn.MouseLeftButtonUp += (_, ev) => { _extIp.Refresh(); ev.Handled = true; };
        refreshBtn.Tag = "clickable";
        Grid.SetColumn(refreshBtn, 0); extGrid.Children.Add(refreshBtn);

        _extIpLine.FontSize = Theme.Body;
        _extIpLine.Margin = new Thickness(0, 2, 0, 1);
        _extIpLine.Tag = "clickable";         // presses reach the Hyperlink, not the drag handler (r6g)
        Grid.SetColumn(_extIpLine, 1); extGrid.Children.Add(_extIpLine);
        root.Children.Add(extGrid);

        // ── External-IP country (r12b) — a line under the IP, blinks when it changes ──
        // r22 net-a: the value (flag image + name) is one orange Hyperlink that opens
        // https://www.google.com/maps/place/<country> in the default browser. The flag
        // is a real PNG from the embedded Flags resources (regional-indicator emoji are
        // not real icons — user correction).
        _countryLine.FontSize = Theme.Body;
        _countryLine.Margin = new Thickness(0, 0, 0, 1);
        _countryLine.Tag = "clickable";         // presses reach the Hyperlink, not the drag handler
        _countryLine.Cursor = Cursors.Hand;     // r25 net-a: hand cursor like every other link (was
                                                // missing here, so hovering gave no affordance)
        _countryFlag.Cursor = Cursors.Hand;     // the Image child must not fall back to the arrow
                                                // (_countryVal is a Run - inlines inherit the
                                                // TextBlock's Cursor, so it needs no own setting)
        _countryLine.Inlines.Add(new Run("Country ") { Foreground = Theme.White });
        _countryLine.Inlines.Add(_countryFlag);
        _countryVal.Foreground = Theme.Orange;  // clickable affordance (r17 global-a convention)
        _countryVal.TextDecorations = null;
        _countryLine.Inlines.Add(_countryVal);
        _countryLine.MouseLeftButtonUp += (_, ev) => OpenCountryMaps();
        root.Children.Add(_countryLine);

        // ── "Last Change <date>" line (r19 net-a) — under the country, shows when the
        //    external IP last changed (first fetch counts). Value in blue, label white. ──
        _lastChangeLine.FontSize = Theme.Body;
        _lastChangeLine.Margin = new Thickness(0, 0, 0, 1);
        _lastChangeLine.Inlines.Add(new Run("Last Change ") { Foreground = Theme.White });
        _lastChangeVal.Foreground = Theme.Blue;
        _lastChangeLine.Inlines.Add(_lastChangeVal);
        root.Children.Add(_lastChangeLine);

        // ── speed-test section (r12a) — below the External IP ──
        _spSection.Margin = new Thickness(0, 1, 0, 1);
        // header row (r45 net-a): "Speed test" (left) is ITSELF the link that runs the
        // internal test (no separate "Run test" + "·"); "Web test" (right) opens the browser.
        var spHdrRow = new Grid();
        spHdrRow.ColumnDefinitions.Add(new ColumnDefinition());
        spHdrRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var spHdr = new TextBlock
        {
            Text = "Speed test",
            Foreground = SpeedTest.IsAvailable ? Theme.Orange : Theme.Muted,   // orange link (greyed when CLI absent)
            FontSize = Theme.Body,
            FontWeight = FontWeights.Normal,
            Cursor = Cursors.Hand,
            Tag = "clickable",
            ToolTip = SpeedTest.IsAvailable ? "Run speedtest.exe and show the results here" : "speedtest.exe not found (PATH or gadget folder)",
        };
        spHdr.MouseLeftButtonUp += (_, ev) =>
        {
            if (!SpeedTest.IsAvailable) { _spStatus.Text = "speedtest.exe not found"; _spStatus.Visibility = Visibility.Visible; }
            else if (!_speed.Start()) _spStatus.Text = "Already running…";
            else _spStatus.Text = "Starting…";
            _spStatus.Visibility = Visibility.Visible;
            ev.Handled = true;
        };
        Grid.SetColumn(spHdr, 0); spHdrRow.Children.Add(spHdr);

        // right-aligned link: open speedtest.net in the browser. Plain TextBlocks
        // (a Hyperlink without NavigateUri renders disabled — r6g).
        var spLinks = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var webLink = new TextBlock
        {
            Text = "Web test",
            Foreground = Theme.Orange,               // clickable affordance (r16 global-c)
            FontSize = Theme.Body,
            Cursor = Cursors.Hand,
            ToolTip = "Open speedtest.net in the default browser",
            Tag = "clickable",
        };
        webLink.MouseLeftButtonUp += (_, ev) =>
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = "https://speedtest.net", UseShellExecute = true }); }
            catch { }
            ev.Handled = true;
        };
        spLinks.Children.Add(webLink);
        Grid.SetColumn(spLinks, 1); spHdrRow.Children.Add(spLinks);
        _spSection.Children.Add(spHdrRow);

        // live progress line (stage + %), shown only while a test runs
        _spStatus.Foreground = Theme.Blue;
        _spStatus.FontSize = Theme.Body;
        _spStatus.Margin = new Thickness(0, 0, 0, 1);
        _spStatus.Visibility = Visibility.Collapsed;
        _spSection.Children.Add(_spStatus);

        // result rows (values set in RefreshSpeed; no blinking by design). Server + ISP, then a
        // single up/down line with the ▲green / ▼yellow icons, a ping line, and Loss+Last (r13 net-b).
        var spServerLine = new TextBlock { FontSize = Theme.Body };
        spServerLine.Inlines.Add(new Run("Server ") { Foreground = Theme.White });
        _spServer.Foreground = Theme.Blue;
        spServerLine.Inlines.Add(_spServer);
        _spSection.Children.Add(spServerLine);

        var spIspLine = new TextBlock { FontSize = Theme.Body };
        spIspLine.Inlines.Add(new Run("ISP ") { Foreground = Theme.White });
        _spIsp.Foreground = Theme.Blue;
        spIspLine.Inlines.Add(_spIsp);
        _spSection.Children.Add(spIspLine);

        // download (▼ yellow) + upload (▲ green) on one line — icons not words; download first
        // now (r14 net-d). Only the speed-test block is re-ordered; per-interface rows keep ▲up ▼down.
        // "SPD " prefix marks the line as the speed-test rates (r17 net-a).
        _spUp.Foreground = Theme.Green;
        _spDown.Foreground = Theme.Yellow;
        // r42 net: the "SPD " word label is removed — the line is now just the ▼/▲ icons +
        // values, left-aligned.
        var spRatesLine = new TextBlock { FontSize = Theme.Body };
        spRatesLine.Inlines.Add(new Run("\u25BC ") { Foreground = Theme.Yellow });
        spRatesLine.Inlines.Add(_spDown);
        spRatesLine.Inlines.Add(new Run(" \u25B2 ") { Foreground = Theme.Green });
        spRatesLine.Inlines.Add(_spUp);
        _spSection.Children.Add(spRatesLine);

        // Ping line (r14 net-b/d): "Ping:" capitalised, values separated by spaces only (no "-")
        // so it fits one line; download latency now precedes upload latency to match the rate order.
        _spIdle.Foreground = Theme.Blue;
        _spUpLat.Foreground = Theme.Green;
        _spDownLat.Foreground = Theme.Yellow;
        // r42 net: the "Ping" word label is removed — the line is now just the ○/▼/▲ icons + values.
        var spPingLine = new TextBlock { FontSize = Theme.Body };
        spPingLine.Inlines.Add(new Run("\u25CB ") { Foreground = Theme.Blue });        // idle
        spPingLine.Inlines.Add(_spIdle);
        spPingLine.Inlines.Add(new Run(" \u25BC ") { Foreground = Theme.Yellow });    // latency during download
        spPingLine.Inlines.Add(_spDownLat);
        spPingLine.Inlines.Add(new Run(" \u25B2 ") { Foreground = Theme.Green });     // latency during upload
        spPingLine.Inlines.Add(_spUpLat);
        _spSection.Children.Add(spPingLine);

        // Loss + Last test on one line (space after each label; date "dd MMM HH:mm" in RefreshSpeed)
        _spLoss.Foreground = Theme.Blue;
        _spLast.Foreground = Theme.Blue;
        var spLossLine = new TextBlock { FontSize = Theme.Body };
        spLossLine.Inlines.Add(new Run("Loss ") { Foreground = Theme.White });
        spLossLine.Inlines.Add(_spLoss);
        spLossLine.Inlines.Add(new Run("   Last ") { Foreground = Theme.White });   // r42 net: "Last test" → "Last"
        spLossLine.Inlines.Add(_spLast);
        _spSection.Children.Add(spLossLine);
        root.Children.Add(_spSection);

        // ── show/hide individual per-interface graphs toggle (r12d) — above the first interface ──
        // ── toggle lines (r17 net-b): "Hide/Show individual graphs" and "Filter low traffic"
        //    are TWO SEPARATE lines (one toggle per line), both applying IMMEDIATELY via Refresh().
        void StyleToggle(TextBlock t) { t.FontSize = Theme.Body; t.Foreground = Theme.Orange; t.Cursor = Cursors.Hand; t.Tag = "clickable"; }   // r16 global-c
        StyleToggle(_graphsToggle);
        StyleToggle(_filterToggle);
        _graphsToggle.Margin = new Thickness(0, 1, 0, 0);
        _filterToggle.Margin = new Thickness(0, 1, 0, 1);
        _filterToggle.ToolTip = "Hide interfaces without traffic: shown only when at least 2 seconds inside the history window exceed 2 KB/s";
        string GraphsTxt() => Cfg.Data.ShowInterfaceGraphs ? "Hide individual graphs" : "Show individual graphs";
        // r19 net-d: the label describes the CURRENT state, not the action — when the
        // filter is OFF (all traffic shown) it offers "Filter low traffic"; once ON it
        // reads "No low-traffic filter" (i.e. nothing is being filtered out).
        string FilterTxt() => Cfg.Data.FilterLowTraffic ? "No low-traffic filter" : "Filter low traffic";
        _graphsToggle.Text = GraphsTxt();
        _filterToggle.Text = FilterTxt();
        _graphsToggle.MouseLeftButtonUp += (_, ev) =>
        {
            Cfg.Data.ShowInterfaceGraphs = !Cfg.Data.ShowInterfaceGraphs;
            Cfg.Save();
            _graphsToggle.Text = GraphsTxt();
            _blockKey = "";                       // force a block rebuild
            Refresh();                            // apply this tick, not the next (r14 net-d)
            ev.Handled = true;
        };
        _filterToggle.MouseLeftButtonUp += (_, ev) =>
        {
            Cfg.Data.FilterLowTraffic = !Cfg.Data.FilterLowTraffic;
            Cfg.Save();
            _filterToggle.Text = FilterTxt();
            _blockKey = "";
            Refresh();                            // hide/show now (r14 net-d)
            ev.Handled = true;
        };
        root.Children.Add(_graphsToggle);
        root.Children.Add(_filterToggle);

        // ── per-interface blocks ──
        _ifRows.Margin = new Thickness(0, 2, 0, 2);
        root.Children.Add(_ifRows);

        // aggregate group (header + totals + graph) — shown only when the user enabled it
        // (r50, off by default). r13/r20 safety rule: it ALSO stays visible when individual
        // graphs are hidden and only one interface is shown, so there is always a graph.
        _aggSection.Children.Add(aggrHdr);
        _aggSection.Children.Add(totalsRow);

        // ── traffic graph (upload green / download yellow — #N3) ──
        _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 20, 80);
        _graph.LegendFormat = v => Fmt.Rate(v);
        _aggSection.Children.Add(_graph);
        root.Children.Add(_aggSection);

        OpenOptions = () => ShowOptionsOnce(() => new OptionsWindow(Cfg) { Owner = this });

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => Refresh();
        RegisterPausableTimer(_timer);   // r29 CPU: stop sampling while minimized
        _timer.Start();

        // r35: update notifications re-enabled (banner now omits the build tag)
        _ = new UpdateNotifier<NetSettings>(this, new UpdateService("network-meter", "NetworkMeter.exe"));

        // stop any in-flight speed test when the gadget closes (no orphaned CLI process)
        Closed += (_, _) => _speed.Cancel();
    }

    /// <summary>Interfaces to show: null = auto (all up); otherwise the saved selection, in saved
    /// order (#c r5). Wi-Fi adapters are auto-managed — shown only while connected (r13 net-c).</summary>
    private List<string> ResolveSelected()
    {
        var all = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
        var baseList = new List<string>();

        if (Cfg.Data.Interfaces == null)
        {
            baseList = all
                .Where(n => n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                            n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
                .Select(n => n.Id).ToList();
        }
        else
        {
            // re-map saved ids by id first, then by name (ids change across boots/adapters)
            var names = Cfg.Data.InterfaceNames ?? new List<string>();
            var saved = Cfg.Data.Interfaces;
            for (int i = 0; i < saved.Count; i++)
            {
                string idx = saved[i];
                string name = i < names.Count ? names[i] : "";
                var ni = all.FirstOrDefault(n => n.Id == idx)
                      ?? all.FirstOrDefault(n => string.Equals(n.Name, name, StringComparison.OrdinalIgnoreCase));
                if (ni != null && !baseList.Contains(ni.Id)) baseList.Add(ni.Id);
            }
        }

        // Wi-Fi: keep saved order for adapters still connected, drop those that went away, then
        // auto-add any Wi-Fi that just joined but wasn't in the saved list (r13 net-c).
        var result = new List<string>();
        foreach (var id in baseList)
        {
            var ni = all.FirstOrDefault(n => n.Id == id);
            if (ni != null &&
                ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Wireless80211 &&
                ni.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up) continue;
            result.Add(id);
        }
        foreach (var n in all)
            if (n.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Wireless80211 &&
                n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                !result.Contains(n.Id)) result.Add(n.Id);
        return result;
    }

    private void Refresh()
    {
        var selected = ResolveSelected();
        var samples = _sampler.Sample(selected);

        // r18 net-b / r19 net-c: a link going up/down can change the external IP (a VPN
        // connecting or dropping re-routes the machine) — force an immediate re-fetch on
        // ANY transition. r19: track ALL adapters (not just the selected ones) so a VPN
        // like bestia triggers even when it is not part of the saved selection, and treat
        // an adapter that VANISHED (WireGuard-style transient) as going down.
        var allNow = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (var ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
            if (ni.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
                allNow[ni.Id] = ni.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up;
        bool linkChanged = false;
        foreach (var (id, up) in allNow)
        {
            if (_prevLink.TryGetValue(id, out bool prev) && prev != up) linkChanged = true;
            _prevLink[id] = up;
        }
        foreach (var k in _prevLink.Keys.ToList())
        {
            if (!allNow.ContainsKey(k))
            {
                if (_prevLink[k]) linkChanged = true;       // vanished while up ⇒ went down
                _prevLink.Remove(k);
            }
        }

        // r22 net-c: default-route fingerprint change (bestia → bestia_full switches the
        // exit WITHOUT any OperationalStatus transition — the route table is the signal)
        string routesNow = DefaultRouteFingerprint();
        bool routesChanged = _prevDefaultRoutes.Length > 0 && routesNow != _prevDefaultRoutes &&
                             routesNow.Length > 0;
        _prevDefaultRoutes = routesNow;
        if (routesChanged) linkChanged = true;

        if (linkChanged)
        {
            // immediate re-fetch + the delayed schedule below (restarts on every change,
            // so a bestia → bestia_full switch mid-retry still gets its full +3/+8/+20 s)
            _extIp.RefreshForced();
            _extIpRetryStep = 0;
            _extIpRetryAt = DateTime.Now.AddSeconds(ExtIpRetryDelaySec[0]);
        }

        // r19 net-c: also re-check the external IP every 2 minutes (silent re-routes; r54: 5→2 min)
        if (DateTime.Now - _lastExtIpPoll >= ExtIpPollInterval)
        {
            _lastExtIpPoll = DateTime.Now;
            _extIp.RefreshForced();
        }

        // r20 net-c: DELAYED re-fetches after a link change. A tunnel switch (bestia →
        // bestia_full) takes a couple of seconds to establish routes/DNS, so an immediate
        // fetch can still observe the OLD exit (or fail). On every transition we re-fetch
        // now and then again at +3 s, +8 s and +20 s — catching the settled exit IP.
        if (_extIpRetryAt != null && DateTime.Now >= _extIpRetryAt.Value)
        {
            _extIp.RefreshForced();
            _extIpRetryStep++;
            _extIpRetryAt = _extIpRetryStep < ExtIpRetryDelaySec.Length
                ? DateTime.Now.AddSeconds(ExtIpRetryDelaySec[_extIpRetryStep])
                : null;
        }

        // history window (samples = seconds) — needed by the low-traffic filter below
        int cap = Math.Clamp((int)Cfg.Data.HistorySeconds, 30, 600);

        // low-traffic filter (r17 net-c): an interface is SHOWN only when its max up/down
        // exceeded 2 KB/s in at least 2 different seconds inside this window — any two of
        // them, whenever they fall. No history yet (gadget start) ⇒ hidden until the rule
        // is met. The sampler keeps sampling every selected adapter either way.
        if (Cfg.Data.FilterLowTraffic)
            samples = samples.Where(x => _sampler.MeetsTrafficThreshold(x.Id, cap)).ToList();

        // the aggregate group is opt-in (r50: ShowAggregate, off by default) —
        // r13/r20: it is force-shown when the individual graphs are hidden and only one
        // interface is shown, otherwise the gadget would have no graph at all.
        bool showGraphs = Cfg.Data.ShowInterfaceGraphs;   // r12d per-interface graph toggle
        _aggSection.Visibility = (Cfg.Data.ShowAggregate || !showGraphs) ? Visibility.Visible : Visibility.Collapsed;

        // watchdog (#19): if the sampler tick did not advance, re-baseline and keep going
        if (_sampler.Tick == _lastTick)
        {
            if (++_stalledTicks >= 3) { _stalledTicks = 0; /* next Sample() call will retry enumeration */ }
        }
        else _stalledTicks = 0;
        _lastTick = _sampler.Tick;

        // external IP line before the interfaces (#N5): label white, value light blue,
        // the IP itself opens https://myip.com in the default browser (r5f);
        // blinks 5 s whenever the address changes, including "—" → address (r8-e).
        // The line is rebuilt ONLY when the displayed value changes — rebuilding every
        // second would keep the Hyperlink mid-recreate and break clicks (r7g second cause).
        if (Cfg.Data.ShowExtIP)
        {
            // r54: kick the FIRST fetch only — the periodic 5-min poll + link/route transitions +
            // delayed retries drive every later refresh. (Previously this fired every second; with
            // the WinINET cache gone a per-second hit would just hammer ipify, so gate it.)
            if (_extIp.NeedsKick) _extIp.Refresh();
            _extGrid.Visibility = Visibility.Visible;
            string shown = _extIp.Display;
            if (!string.Equals(shown, _prevExtShown, StringComparison.Ordinal))
            {
                if (_prevExtShown != null) Blinker.Flash(_extIpLine);
                _prevExtShown = shown;

                _extIpLine.Inlines.Clear();
                _extIpLine.Inlines.Add(new Run("External IP ") { Foreground = Theme.White });
                var ipRun = new Run(shown);
                var link = new Hyperlink(ipRun)
                {
                    NavigateUri = new System.Uri("https://myip.com"),   // REQUIRED: without it
                    // RequestNavigate never fires and the link renders disabled (r6g root cause)
                    Foreground = Theme.Orange,           // clickable affordance (r17 global-a)
                    TextDecorations = null,
                    ToolTip = "Click to open myip.com in the browser",   // hover hint (r7 net-c)
                };
                link.RequestNavigate += (_, ev) =>
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        { FileName = "https://myip.com", UseShellExecute = true });
                    }
                    catch { /* no browser? */ }
                    ev.Handled = true;
                };
                _extIpLine.Inlines.Add(link);
            }
        }
        else { _extGrid.Visibility = Visibility.Collapsed; _prevExtShown = null; }

        // country line (r12b): under the External IP; blinks when the country changes.
        // r22 net-a: REAL flag image (embedded PNG) before the name; the whole value is
        // an orange clickable link to Google Maps for the country.
        if (Cfg.Data.ShowExtIP)
        {
            string country = _extIp.Country;
            string? cc = _extIp.CountryCode;
            _countryLine.Visibility = Visibility.Visible;
            if (!string.Equals(country, _prevCountry, StringComparison.Ordinal) ||
                !string.Equals(cc, _prevCountryCode, StringComparison.Ordinal))
            {
                if (_prevCountry != null) Blinker.Flash(_countryLine);
                _countryVal.Text = country;
                var flag = Flags.For(cc);
                if (flag != null) { _countryFlag.Source = flag; _countryFlag.Visibility = Visibility.Visible; }
                else _countryFlag.Visibility = Visibility.Collapsed;
                _prevCountry = country;
                _prevCountryCode = cc;
                FitCountryValue();
            }

            // "Last Change" line (r19 net-a): blinks whenever the stamp updates — INCLUDING
            // the first stamp after gadget start (r21: the IP and country lines flash when
            // their first value arrives; this line must do the same, not stay silent).
            _lastChangeLine.Visibility = Visibility.Visible;
            DateTime? lc = _extIp.LastChange;
            if (lc != _prevLastChange)
            {
                if (_prevLastChange != null || lc != null) Blinker.Flash(_lastChangeLine);
                _lastChangeVal.Text = lc is DateTime t ? FmtLastChange(t) : "---";
                _prevLastChange = lc;
            }
        }
        else
        {
            _countryLine.Visibility = Visibility.Collapsed; _prevCountry = null; _prevCountryCode = null;
            _lastChangeLine.Visibility = Visibility.Collapsed; _prevLastChange = null;
        }

        // speed-test section (r12a): refresh the stored snapshot into the value Runs
        RefreshSpeed();

        // rebuild interface blocks only when the set changed (#21)
        string key = string.Join(",", samples.Select(s => s.Id));
        if (key != _blockKey)
        {
            _blockKey = key;
            _ifRows.Children.Clear();
            _blocks.Clear();
            foreach (var s in samples)
            {
                var b = new IfBlock();
                _blocks[s.Id] = b;
                _ifRows.Children.Add(b.Root);
            }
        }

        // history window per graph; r17 net-d: EVERY graph auto-scales to its OWN maximum
        // (no shared ceiling anymore — an idle interface no longer gets squashed by the
        // aggregate's peak and vice-versa)
        var perIf = new Dictionary<string, (double[] tx, double[] rx)>();
        foreach (var s in samples)
        {
            var (rxRing, txRing) = _sampler.HistFor(s.Id);
            var tx = Trim(txRing.Snapshot(), cap);
            var rx = Trim(rxRing.Snapshot(), cap);
            perIf[s.Id] = (tx, rx);
        }

        double graphHeight = Math.Clamp(Cfg.Data.GraphHeight, 20, 80);
        foreach (var s in samples)
            if (_blocks.TryGetValue(s.Id, out var b) && perIf.TryGetValue(s.Id, out var h))
                b.Update(s, Cfg.Data.SpeedUnit, h.tx, h.rx, cap, graphHeight, showGraphs);

        // totals row: aggregate up/down over all shown interfaces (#new)
        _totalUpVal.Text = Fmt.RateU(Math.Max(0, _sampler.TxHist.Count > 0 ? _sampler.TxHist[_sampler.TxHist.Count - 1] : 0), Cfg.Data.SpeedUnit);
        _totalDownVal.Text = Fmt.RateU(Math.Max(0, _sampler.RxHist.Count > 0 ? _sampler.RxHist[_sampler.RxHist.Count - 1] : 0), Cfg.Data.SpeedUnit);

        // graph: upload green / download yellow (#N3), trimmed to the configured history (#18);
        // own auto-scale (r17 net-d)
        var aggTx = Trim(_sampler.TxHist.Snapshot(), cap);
        var aggRx = Trim(_sampler.RxHist.Snapshot(), cap);
        _graph.Capacity = cap;
        _graph.FixedMax = null;
        _graph.Height = graphHeight;
        _graph.SetSeries(new List<Series>
        {
            new("up", aggTx, Theme.Hex("#bfffb2")),
            new("down", aggRx, Theme.Hex("#ffe14d")),
        });
    }

    /// <summary>Last speed-test timestamp "dd MMM HH:mm" with the month title-cased in the
    /// current culture (r14 net-e: Spanish culture renders "dic" — the user wants "Dic").</summary>
    private static string FmtLastRun(DateTime d)
    {
        // r42 net: force the English month name so the speed-test "Last" line shows
        // "Dec", never the current culture's "Dic" (Spanish). Format stays "dd MMM HH:mm".
        var en = System.Globalization.CultureInfo.GetCultureInfo("en-US");
        string month = d.ToString("MMM", en);
        if (!string.IsNullOrEmpty(month))
            month = en.TextInfo.ToTitleCase(month);
        return d.ToString("dd ", en) + month + d.ToString(" HH:mm", en);
    }

    /// <summary>r22 net-a: click on the country line → Google Maps view of the country
    /// in the default browser. Uses the current country name; "—" (lookup failed) still
    /// opens Maps so the click always does something sensible.</summary>
    private void OpenCountryMaps()
    {
        string country = _extIp.Country;
        if (string.IsNullOrEmpty(country) || country == "…" || country == "—") return;   // nothing resolved yet
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://www.google.com/maps/place/" + Uri.EscapeDataString(country),
                UseShellExecute = true,
            });
        }
        catch { /* no browser? */ }
    }

    /// <summary>Fingerprint of the machine's default-route situation (r22 net-c):
    /// "ifaceId:metric;" for every UP adapter that has a 0.0.0.0/0 route. A tunnel
    /// switch (bestia → bestia_full) rewrites this even when no adapter changes its
    /// OperationalStatus. Uses the real route table (route.exe print — no elevation
    /// needed for a read) because the BCL exposes no default-route API.</summary>
    private static string DefaultRouteFingerprint()
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("route.exe", "print")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = System.Diagnostics.Process.Start(psi);
            if (p == null) return "";
            string output = p.StandardOutput.ReadToEnd();
            if (!p.WaitForExit(5000)) { try { p.Kill(); } catch { } return ""; }
            var sb = new System.Text.StringBuilder();
            foreach (var line in output.Split('\n'))
            {
                string t = line.Trim();
                // IPv4 default route rows only ("0.0.0.0          0.0.0.0      192.168.2.58 ...")
                if (!t.StartsWith("0.0.0.0 ")) continue;
                var cols = t.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (cols.Length < 3) continue;
                sb.Append(cols[2]).Append(';');   // the interface/gateway column identifies the exit
            }
            return sb.ToString();
        }
        catch { return ""; }
    }

    /// <summary>"dd/MMM/yyyy HH:mm" with an English (en-US) month name, title-cased
    /// (r38 net: the "Last Change 13/Dec/2026 23:12" line under the external IP;
    /// r42: forced en-US so it reads "Dec", not the current culture's "Dic").</summary>
    private static string FmtLastChange(DateTime d)
    {
        var en = System.Globalization.CultureInfo.GetCultureInfo("en-US");
        string month = d.ToString("MMM", en);
        if (!string.IsNullOrEmpty(month))
            month = en.TextInfo.ToTitleCase(month);
        return d.ToString("dd/", en) + month + d.ToString("/yyyy HH:mm", en);
    }

    /// <summary>r38 net: shrink only the country VALUE so a long name fits the one line
    /// (the "Country " label and the flag keep the fixed Body size).</summary>
    private void FitCountryValue()
    {
        try
        {
            double lineW = _countryLine.ActualWidth;
            if (lineW <= 0) lineW = GadgetWidth - 8;          // root horizontal margin 4 + 4
            double ppd;
            try { ppd = System.Windows.Media.VisualTreeHelper.GetDpi(_countryLine).PixelsPerDip; } catch { ppd = 1.0; }
            var tf = new System.Windows.Media.Typeface(Theme.Ui, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            double W(string s, double sz) => new System.Windows.Media.FormattedText(
                s, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                tf, sz, System.Windows.Media.Brushes.Transparent, ppd).Width;
            double fixedPart = W("Country ", Theme.Body) + 10 + 4;   // flag width + its margins
            double avail = Math.Max(8, lineW - fixedPart);
            double size = Theme.Body;
            while (size > 5 && W(_countryVal.Text, size) > avail) size -= 0.5;
            _countryVal.FontSize = size;
        }
        catch { /* leave the default size */ }
    }

    private static double[] Trim(double[] a, int cap)
    {
        if (a.Length <= cap) return a;
        var r = new double[cap];
        Array.Copy(a, a.Length - cap, r, 0, cap);
        return r;
    }

    /// <summary>Copy the latest speed-test snapshot into the value Runs (r12a). Values that
    /// haven't arrived yet (or when no test has ever run) stay "---". No blinking here by design.</summary>
    private void RefreshSpeed()
    {
        var s = _speed.Snapshot();

        _spServer.Text = s.Server ?? "---";
        _spIsp.Text = s.Isp ?? "---";
        _spIdle.Text = s.IdleMs is double idle ? idle.ToString("0.0") + " ms" : "---";
        _spDown.Text = s.DownloadMbps is double dl ? dl.ToString("0.0") + " Mbps" : "---";
        _spDownLat.Text = s.DownloadLatMs is double dlat ? dlat.ToString("0.0") + " ms" : "---";
        _spUp.Text = s.UploadMbps is double ul ? ul.ToString("0.0") + " Mbps" : "---";
        _spUpLat.Text = s.UploadLatMs is double ulat ? ulat.ToString("0.0") + " ms" : "---";
        _spLoss.Text = s.LossPct is double loss ? loss.ToString("0.0") + "%" : "---";
        _spLast.Text = s.LastRunAt is DateTime when ? FmtLastRun(when) : "---";

        if (s.Running)
        {
            string stage = s.Stage switch
            {
                "" => "Connecting…",
                "latency" => "Latency…",
                "download" => $"Download {s.Progress}%",
                "upload" => $"Upload {s.Progress}%",
                _ => "Running…",
            };
            _spStatus.Text = stage;
            _spStatus.Visibility = Visibility.Visible;
        }
        else if (s.Error != null && !s.HasResult)
        {
            _spStatus.Text = s.Error;                 // surface a fatal CLI error (bad server, no net…)
            _spStatus.Visibility = Visibility.Visible;
        }
        else _spStatus.Visibility = Visibility.Collapsed;
    }

    /// <summary>One interface: name + adapter description, link/▲/▼ on one line with the
    /// link left and the rates right-aligned, Wi-Fi line when wireless, IPv4 + scope line,
    /// and its own traffic graph (same scale/height as the aggregate).</summary>
    private sealed class IfBlock
    {
        public StackPanel Root { get; } = new() { Margin = new Thickness(0, 2, 0, 3) };

        private readonly TextBlock _nameLine = new();       // connection name (bold white)
        private readonly Viewbox _nameBox = new()           // shrinks the name only if it can't fit (r8 net-a)
        { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly };
        private readonly TextBlock _descLine = new();       // adapter description (muted, non bold)
        private readonly TextBlock _wifiLine = new();       // Wi-Fi: SSID · Mbit/s (left)
        private readonly TextBlock _wifiBand = new();       // 2.4GHz/5GHz/6GHz (right, value only — r8-d)
        private readonly Grid _wifiGrid = new();            // left SSID part | right band
        private readonly TextBlock _ipAddr = new();         // "IP: x.x.x.x" left   (row 1)
        private readonly TextBlock _linkVal = new();        // "Link: 100Gbps" right (row 1)
        private readonly TextBlock _scope = new();          // Private/Public left   (row 2)
        private readonly TextBlock _ratesLine = new();      // ▲ up ▼ down right     (row 2)
        private readonly LineGraph _graph = new()
        {
            Height = 40,
            Margin = new Thickness(0, 3, 0, 0),
            LegendFormat = v => Fmt.Rate(v),
        };

        // change detection for the 5-second blink (r8-e)
        private bool _seen;
        private bool _prevUp;
        private long _prevSpeed;
        private string? _prevIp;
        private string? _prevWifiSsid;           // r10b: blink on SSID/channel/band changes
        private int _prevWifiCh;
        private string? _prevWifiBand;

        public void Update(IfSample s, RateUnit unit, double[] txSeries, double[] rxSeries, int capSeconds, double graphHeight, bool showGraphs)
        {
            // connection name (bold white) + adapter description below (muted, non bold) (#20, r6c)
            _nameLine.Text = s.Name;
            _descLine.Visibility = string.IsNullOrEmpty(s.Description) ? Visibility.Collapsed : Visibility.Visible;
            _descLine.Text = s.Description ?? "";

            // row 1 LEFT: IP ("IP:" label white + value blue); "---" when the link is down (r8 net-b)
            _ipAddr.Inlines.Clear();
            _ipAddr.Inlines.Add(new Run("IP ") { Foreground = Theme.White });
            _ipAddr.Inlines.Add(new Run(s.Up && !string.IsNullOrEmpty(s.Ipv4) ? s.Ipv4! : "\u2014") { Foreground = Theme.Blue });

            // row 1 RIGHT: link speed — "Down" in red the moment the cable goes away (r6f);
            // full units ("100Gbps") now instead of the compact "100G" (r7 net-b)
            _linkVal.Inlines.Clear();
            _linkVal.Inlines.Add(new Run("Link ") { Foreground = Theme.White });
            if (!s.Up)
                _linkVal.Inlines.Add(new Run("Down") { Foreground = Theme.Red, FontWeight = FontWeights.Bold });
            else
                _linkVal.Inlines.Add(new Run(s.SpeedBps <= 0 ? "\u2014" : Fmt.LinkSpeed(s.SpeedBps)) { Foreground = Theme.Blue });

            // Wi-Fi line: SSID + CHANNEL (the link speed here was redundant with Link: — r10b),
            // band right-aligned (r8-d). Blinks on SSID/channel/band changes (r10b).
            if (!string.IsNullOrEmpty(s.WifiSsid))
            {
                _wifiGrid.Visibility = Visibility.Visible;
                _wifiLine.Inlines.Clear();
                _wifiLine.Inlines.Add(new Run("Wi-Fi ") { Foreground = Theme.White });
                _wifiLine.Inlines.Add(new Run(s.WifiSsid!) { Foreground = Theme.Blue });
                if (s.WifiChannel > 0)
                {
                    _wifiLine.Inlines.Add(new Run(" \u00B7 ch ") { Foreground = Theme.White });
                    _wifiLine.Inlines.Add(new Run(s.WifiChannel.ToString()) { Foreground = Theme.Blue });
                }
                _wifiBand.Text = s.WifiBand ?? "";

                bool wifiChanged = _seen && (
                    !string.Equals(s.WifiSsid, _prevWifiSsid, StringComparison.Ordinal) ||
                    s.WifiChannel != _prevWifiCh ||
                    !string.Equals(s.WifiBand, _prevWifiBand, StringComparison.Ordinal));
                if (wifiChanged) Blinker.Flash(_wifiLine);
            }
            else _wifiGrid.Visibility = Visibility.Collapsed;

            // row 2: private/public LEFT, ▲ up (green) ▼ down (yellow) RIGHT (r7 net-b);
            // no address ⇒ neutral dash (r9: disconnected adapters must not claim a scope)
            if (string.IsNullOrEmpty(s.Ipv4)) { _scope.Text = "\u2014"; _scope.Foreground = Theme.Muted; }
            else { _scope.Text = s.Private ? "Private" : "Public"; _scope.Foreground = s.Private ? Theme.Green : Theme.Yellow; }

            _ratesLine.Inlines.Clear();
            _ratesLine.Inlines.Add(new Run("\u25B2 ") { Foreground = Theme.Green });
            _ratesLine.Inlines.Add(new Run(Fmt.RateU(s.TxRate, unit)) { Foreground = Theme.Green });
            _ratesLine.Inlines.Add(new Run("  \u25BC ") { Foreground = Theme.Yellow });
            _ratesLine.Inlines.Add(new Run(Fmt.RateU(s.RxRate, unit)) { Foreground = Theme.Yellow });

            // per-interface graph: SAME height as the aggregate but its OWN auto-scaled
            // maximum (r17 net-d — no shared ceiling between graphs)
            _graph.Capacity = Math.Max(2, capSeconds);
            _graph.Height = graphHeight;
            _graph.FixedMax = null;
            _graph.SetSeries(new List<Series>
            {
                new("up", txSeries, Theme.Hex("#bfffb2")),
                new("down", rxSeries, Theme.Hex("#ffe14d")),
            });
            // r12d: honor the in-gadget "show/hide individual graphs" toggle
            _graph.Visibility = showGraphs ? Visibility.Visible : Visibility.Collapsed;

            // blink 5 s on link up/down, link-speed change, or address appearing/changing (r8-e)
            string? ipNow = s.Up ? s.Ipv4 : null;      // "down" ⇒ treated as null ("—") so going down/up blinks
            if (_seen)
            {
                if (s.Up != _prevUp || s.SpeedBps != _prevSpeed) Blinker.Flash(_linkVal);
                if (!string.Equals(ipNow, _prevIp, StringComparison.Ordinal)) Blinker.Flash(_ipAddr);
            }
            _seen = true; _prevUp = s.Up; _prevSpeed = s.SpeedBps; _prevIp = ipNow;
            _prevWifiSsid = s.WifiSsid; _prevWifiCh = s.WifiChannel; _prevWifiBand = s.WifiBand;
        }

        public IfBlock()
        {
            // explicit Foreground: the app-wide TextBlock style is black, so an unset
            // connection name rendered black-on-dark and looked "removed" (r7 net-a)
            _nameLine.Foreground = Theme.White;
            _nameLine.FontSize = Theme.Body;
            _nameLine.TextWrapping = TextWrapping.NoWrap;
            _nameLine.HorizontalAlignment = HorizontalAlignment.Left;   // explicit — an implicit
            _nameLine.TextAlignment = TextAlignment.Left;               // style kept centering (r9)
            // keep the normal font size; shrink ONLY if the name doesn't fit the width (r8 net-a).
            // Left-aligned: the Viewbox fills the row, and its default centering looked wrong (r9)
            _nameBox.Child = _nameLine;
            _nameBox.HorizontalAlignment = HorizontalAlignment.Left;
            Root.Children.Add(_nameBox);

            _descLine.FontSize = Theme.Body;
            _descLine.Foreground = Theme.Muted;
            _descLine.TextTrimming = TextTrimming.CharacterEllipsis;
            Root.Children.Add(_descLine);

            // Wi-Fi line (r6d) with the band right-aligned, value only (r8-d) — the grid is
            // what gets added to the tree; forgetting that made the whole Wi-Fi line invisible (r8)
            _wifiLine.Foreground = Theme.White;
            _wifiLine.FontSize = Theme.Body;
            _wifiBand.FontSize = Theme.Body;
            _wifiBand.Foreground = Theme.Blue;
            _wifiBand.HorizontalAlignment = HorizontalAlignment.Right;
            _wifiGrid.ColumnDefinitions.Add(new ColumnDefinition());
            _wifiGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(_wifiLine, 0); _wifiGrid.Children.Add(_wifiLine);
            Grid.SetColumn(_wifiBand, 1); _wifiGrid.Children.Add(_wifiBand);
            _wifiGrid.Margin = new Thickness(0, 1, 0, 0);
            Root.Children.Add(_wifiGrid);

            // row 1: IP left, link right (r7 net-b)
            var row1 = new Grid { Margin = new Thickness(0, 1, 0, 0) };
            row1.ColumnDefinitions.Add(new ColumnDefinition());
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _ipAddr.FontSize = Theme.Body;
            Grid.SetColumn(_ipAddr, 0); row1.Children.Add(_ipAddr);
            _linkVal.FontSize = Theme.Body;
            _linkVal.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_linkVal, 1); row1.Children.Add(_linkVal);
            Root.Children.Add(row1);

            // row 2: private/public left, ▲/▼ rates right (r7 net-b)
            var row2 = new Grid { Margin = new Thickness(0, 1, 0, 0) };
            row2.ColumnDefinitions.Add(new ColumnDefinition());
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _scope.FontSize = Theme.Body;
            Grid.SetColumn(_scope, 0); row2.Children.Add(_scope);
            _ratesLine.FontSize = Theme.Body;
            _ratesLine.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_ratesLine, 1); row2.Children.Add(_ratesLine);
            Root.Children.Add(row2);

            Root.Children.Add(_graph);
        }
    }
}




