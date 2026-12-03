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
    private readonly TextBlock _totalUpVal = new();
    private readonly TextBlock _totalDownVal = new();
    private readonly StackPanel _ifRows = new();
    private readonly LineGraph _graph = new();

    // cached per-interface visuals (#21)
    private readonly Dictionary<string, IfBlock> _blocks = new();
    private string _blockKey = "";

    // watchdog: if the sampler stops ticking (e.g. enumeration stall), force a refresh (#19)
    private long _lastTick;
    private int _stalledTicks;

    // external IP fetcher (background, cached — never blocks the UI thread)
    private readonly ExternalIp _extIp = new();

    public MainWindow() : base("NetworkMeter", new ConfigStore<NetSettings>("NetworkMeter"))
    {
        Title = "Network";

        var root = new StackPanel { Margin = new Thickness(8, 6, 8, 4) };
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
        _title.FontSize = 15;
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
            Foreground = Theme.Blue,
            FontSize = Theme.Body,
            Cursor = Cursors.Hand,
            Margin = new Thickness(0, 2, 6, 0),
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

        // ── per-interface blocks ──
        _ifRows.Margin = new Thickness(0, 2, 0, 2);
        root.Children.Add(_ifRows);

        // header + totals right above the aggregate graph (#c/#d r4-r5)
        root.Children.Add(aggrHdr);
        root.Children.Add(totalsRow);

        // ── traffic graph (upload green / download yellow — #N3) ──
        _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 30, 240);
        _graph.LegendFormat = v => Fmt.Rate(v);
        root.Children.Add(_graph);

        OpenOptions = () => { var w = new OptionsWindow(Cfg) { Owner = this }; w.Show(); };

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => Refresh();
        _timer.Start();

        var updater = new UpdateNotifier<NetSettings>(this, new UpdateService("network-meter", "NetworkMeter.exe"));
    }

    /// <summary>Interfaces to show: null = auto (all up); otherwise the saved selection, in saved order (#c r5).</summary>
    private List<string> ResolveSelected()
    {
        var all = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();

        if (Cfg.Data.Interfaces == null)
            return all.Where(n => n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                                   n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
                      .Select(n => n.Id).ToList();

        // re-map saved ids by id first, then by name (ids change across boots/adapters)
        var resolved = new List<string>();
        var names = Cfg.Data.InterfaceNames ?? new List<string>();
        var saved = Cfg.Data.Interfaces;
        for (int i = 0; i < saved.Count; i++)
        {
            string idx = saved[i];
            string name = i < names.Count ? names[i] : "";
            var ni = all.FirstOrDefault(n => n.Id == idx)
                  ?? all.FirstOrDefault(n => string.Equals(n.Name, name, StringComparison.OrdinalIgnoreCase));
            if (ni != null && !resolved.Contains(ni.Id)) resolved.Add(ni.Id);
        }
        return resolved;
    }

    private void Refresh()
    {
        var selected = ResolveSelected();
        var samples = _sampler.Sample(selected);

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
            _extIp.Refresh();                       // fire-and-forget; Display shows "…" until ready
            _extGrid.Visibility = Visibility.Visible;
            string shown = _extIp.Display;
            if (!string.Equals(shown, _prevExtShown, StringComparison.Ordinal))
            {
                if (_prevExtShown != null) Blinker.Flash(_extIpLine);
                _prevExtShown = shown;

                _extIpLine.Inlines.Clear();
                _extIpLine.Inlines.Add(new Run("External IP: ") { Foreground = Theme.White });
                var ipRun = new Run(shown);
                var link = new Hyperlink(ipRun)
                {
                    NavigateUri = new System.Uri("https://myip.com"),   // REQUIRED: without it
                    // RequestNavigate never fires and the link renders disabled (r6g root cause)
                    Foreground = Theme.Blue,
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

        // history window + shared y-scale (#b r4): one ceiling for the aggregate graph
        // AND every per-interface graph, so equal values sit at equal heights everywhere
        int cap = Math.Clamp((int)Cfg.Data.HistorySeconds, 30, 600);
        double gmax = 0;
        var perIf = new Dictionary<string, (double[] tx, double[] rx)>();
        foreach (var s in samples)
        {
            var (rxRing, txRing) = _sampler.HistFor(s.Id);
            var tx = Trim(txRing.Snapshot(), cap);
            var rx = Trim(rxRing.Snapshot(), cap);
            foreach (var v in tx) if (v > gmax) gmax = v;
            foreach (var v in rx) if (v > gmax) gmax = v;
            perIf[s.Id] = (tx, rx);
        }

        double graphHeight = Math.Clamp(Cfg.Data.GraphHeight, 30, 240);
        foreach (var s in samples)
            if (_blocks.TryGetValue(s.Id, out var b) && perIf.TryGetValue(s.Id, out var h))
                b.Update(s, Cfg.Data.SpeedUnit, h.tx, h.rx, cap, graphHeight, gmax > 0 ? gmax : null);

        // totals row: aggregate up/down over all shown interfaces (#new)
        _totalUpVal.Text = Fmt.RateU(Math.Max(0, _sampler.TxHist.Count > 0 ? _sampler.TxHist[_sampler.TxHist.Count - 1] : 0), Cfg.Data.SpeedUnit);
        _totalDownVal.Text = Fmt.RateU(Math.Max(0, _sampler.RxHist.Count > 0 ? _sampler.RxHist[_sampler.RxHist.Count - 1] : 0), Cfg.Data.SpeedUnit);

        // graph: upload green / download yellow (#N3), trimmed to the configured history (#18)
        var aggTx = Trim(_sampler.TxHist.Snapshot(), cap);
        var aggRx = Trim(_sampler.RxHist.Snapshot(), cap);
        foreach (var v in aggTx) if (v > gmax) gmax = v;
        foreach (var v in aggRx) if (v > gmax) gmax = v;
        _graph.Capacity = cap;
        _graph.FixedMax = gmax > 0 ? gmax : null;
        _graph.Height = graphHeight;
        _graph.SetSeries(new List<Series>
        {
            new("up", aggTx, Theme.Hex("#bfffb2")),
            new("down", aggRx, Theme.Hex("#ffe14d")),
        });
    }

    private static double[] Trim(double[] a, int cap)
    {
        if (a.Length <= cap) return a;
        var r = new double[cap];
        Array.Copy(a, a.Length - cap, r, 0, cap);
        return r;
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

        public void Update(IfSample s, RateUnit unit, double[] txSeries, double[] rxSeries, int capSeconds, double graphHeight, double? sharedMax)
        {
            // connection name (bold white) + adapter description below (muted, non bold) (#20, r6c)
            _nameLine.Text = s.Name;
            _descLine.Visibility = string.IsNullOrEmpty(s.Description) ? Visibility.Collapsed : Visibility.Visible;
            _descLine.Text = s.Description ?? "";

            // row 1 LEFT: IP ("IP:" label white + value blue); "---" when the link is down (r8 net-b)
            _ipAddr.Inlines.Clear();
            _ipAddr.Inlines.Add(new Run("IP: ") { Foreground = Theme.White });
            _ipAddr.Inlines.Add(new Run(s.Up && !string.IsNullOrEmpty(s.Ipv4) ? s.Ipv4! : "\u2014") { Foreground = Theme.Blue });

            // row 1 RIGHT: link speed — "Down" in red the moment the cable goes away (r6f);
            // full units ("100Gbps") now instead of the compact "100G" (r7 net-b)
            _linkVal.Inlines.Clear();
            _linkVal.Inlines.Add(new Run("Link: ") { Foreground = Theme.White });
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
                _wifiLine.Inlines.Add(new Run("Wi-Fi: ") { Foreground = Theme.White });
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

            // per-interface graph: same scale AND same height as the aggregate graph (#b r4)
            _graph.Capacity = Math.Max(2, capSeconds);
            _graph.Height = graphHeight;
            _graph.FixedMax = sharedMax is > 0 ? sharedMax : null;
            _graph.SetSeries(new List<Series>
            {
                new("up", txSeries, Theme.Hex("#bfffb2")),
                new("down", rxSeries, Theme.Hex("#ffe14d")),
            });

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

            _descLine.FontSize = 11;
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




