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

        var totalsRow = new TextBlock { FontSize = Theme.Body, Margin = new Thickness(0, 1, 0, 1) };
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
        // the IP itself opens https://myip.com in the default browser (r5f)
        if (Cfg.Data.ShowExtIP)
        {
            _extIp.Refresh();                       // fire-and-forget; Display shows "…" until ready
            _extGrid.Visibility = Visibility.Visible;
            _extIpLine.Inlines.Clear();
            _extIpLine.Inlines.Add(new Run("External IP: ") { Foreground = Theme.White });
            var ipRun = new Run(_extIp.Display);
            var link = new Hyperlink(ipRun)
            {
                NavigateUri = new System.Uri("https://myip.com"),   // REQUIRED: without it
                // RequestNavigate never fires and the link renders disabled (r6g root cause)
                Foreground = Theme.Blue,
                TextDecorations = null,
                ToolTip = "Open myip.com",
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
        else _extGrid.Visibility = Visibility.Collapsed;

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

        private readonly TextBlock _nameLine = new();       // connection name (bold)
        private readonly TextBlock _descLine = new();       // adapter description (muted, r6c)
        private readonly TextBlock _linkVal = new();        // "1Gbps" / "Down" (left, r6b/f)
        private readonly TextBlock _upVal = new();          // ▲ rate right-aligned (r6b)
        private readonly TextBlock _downVal = new();        // ▼ rate right-aligned (r6b)
        private readonly TextBlock _wifiLine = new();       // Wi-Fi: SSID · link Mbit/s (r6d)
        private readonly TextBlock _ipAddr = new();         // IPv4 left-aligned (r6e)
        private readonly TextBlock _ipScope = new();        // Private/Public right-aligned (r6e)
        private readonly Grid _ipGrid = new();
        private readonly LineGraph _graph = new()
        {
            Height = 40,
            Margin = new Thickness(0, 3, 0, 0),
            LegendFormat = v => Fmt.Rate(v),
        };

        /// <summary>Arrow at the left of the cell, value right-aligned inside it.</summary>
        private static FrameworkElement RateCell(string icon, TextBlock value, Brush brush)
        {
            var dp = new DockPanel { LastChildFill = true, Margin = new Thickness(8, 0, 0, 0) };
            value.FontSize = Theme.Body;
            value.Foreground = brush;
            DockPanel.SetDock(value, Dock.Right);
            dp.Children.Add(value);
            dp.Children.Add(new TextBlock { Text = icon, FontSize = Theme.Body, Foreground = brush, Margin = new Thickness(0, 0, 4, 0) });
            return dp;
        }

        public void Update(IfSample s, RateUnit unit, double[] txSeries, double[] rxSeries, int capSeconds, double graphHeight, double? sharedMax)
        {
            // connection name (bold white) + adapter description below (muted, non bold) (#20, r6c)
            _nameLine.Text = s.Name;
            _descLine.Visibility = string.IsNullOrEmpty(s.Description) ? Visibility.Collapsed : Visibility.Visible;
            _descLine.Text = s.Description ?? "";

            // link value left-aligned; "Down" in red the moment the cable goes away (r6f)
            _linkVal.Inlines.Clear();
            _linkVal.Inlines.Add(new Run("Link: ") { Foreground = Theme.White });
            if (!s.Up)
                _linkVal.Inlines.Add(new Run("Down") { Foreground = Theme.Red, FontWeight = FontWeights.Bold });
            else
                _linkVal.Inlines.Add(new Run(s.SpeedBps <= 0 ? "\u2014" : Fmt.LinkSpeed(s.SpeedBps)) { Foreground = Theme.Blue });

            // ▲ up (green) / ▼ down (yellow) right-aligned (#N3, r6b)
            _upVal.Text = Fmt.RateU(s.TxRate, unit);
            _downVal.Text = Fmt.RateU(s.RxRate, unit);

            // Wi-Fi line (r6d): SSID + negotiated link speed (adapter Speed is the Wi-Fi
            // rate; the frequency field is pending user confirmation — round-6 notes)
            if (!string.IsNullOrEmpty(s.WifiSsid))
            {
                _wifiLine.Visibility = Visibility.Visible;
                _wifiLine.Inlines.Clear();
                _wifiLine.Inlines.Add(new Run("Wi-Fi: ") { Foreground = Theme.White });
                _wifiLine.Inlines.Add(new Run(s.WifiSsid!) { Foreground = Theme.Blue });
                if (s.SpeedBps > 0)
                {
                    _wifiLine.Inlines.Add(new Run(" \u00B7 ") { Foreground = Theme.White });
                    _wifiLine.Inlines.Add(new Run($"{s.SpeedBps / 1_000_000.0:0} Mbit/s") { Foreground = Theme.Blue });
                }
            }
            else _wifiLine.Visibility = Visibility.Collapsed;

            // IPv4 left-aligned + Private/Public right-aligned (r6e)
            if (!string.IsNullOrEmpty(s.Ipv4))
            {
                _ipGrid.Visibility = Visibility.Visible;
                _ipAddr.Inlines.Clear();
                _ipAddr.Inlines.Add(new Run(s.Ipv4) { Foreground = Theme.Blue });
                _ipScope.Text = s.Private ? "Private" : "Public";
                _ipScope.Foreground = s.Private ? Theme.Green : Theme.Yellow;
            }
            else _ipGrid.Visibility = Visibility.Collapsed;

            // per-interface graph: same scale AND same height as the aggregate graph (#b r4)
            _graph.Capacity = Math.Max(2, capSeconds);
            _graph.Height = graphHeight;
            _graph.FixedMax = sharedMax is > 0 ? sharedMax : null;
            _graph.SetSeries(new List<Series>
            {
                new("up", txSeries, Theme.Hex("#bfffb2")),
                new("down", rxSeries, Theme.Hex("#ffe14d")),
            });
        }

        public IfBlock()
        {
            _nameLine.FontSize = Theme.Body;
            Root.Children.Add(_nameLine);

            _descLine.FontSize = 11;
            _descLine.Foreground = Theme.Muted;
            _descLine.TextTrimming = TextTrimming.CharacterEllipsis;
            Root.Children.Add(_descLine);

            // one line: link LEFT; ▲/▼ rates right-aligned inside their halves (r6b)
            var line = new Grid { Margin = new Thickness(0, 1, 0, 0) };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition());
            line.ColumnDefinitions.Add(new ColumnDefinition());
            _linkVal.FontSize = Theme.Body;
            Grid.SetColumn(_linkVal, 0); line.Children.Add(_linkVal);
            var upCell = RateCell("\u25B2", _upVal, Theme.Green);
            Grid.SetColumn(upCell, 1); line.Children.Add(upCell);
            var downCell = RateCell("\u25BC", _downVal, Theme.Yellow);
            Grid.SetColumn(downCell, 2); line.Children.Add(downCell);
            Root.Children.Add(line);

            _wifiLine.FontSize = Theme.Body;
            _wifiLine.Margin = new Thickness(0, 1, 0, 0);
            Root.Children.Add(_wifiLine);

            _ipGrid.ColumnDefinitions.Add(new ColumnDefinition());
            _ipGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _ipAddr.FontSize = Theme.Body;
            Grid.SetColumn(_ipAddr, 0); _ipGrid.Children.Add(_ipAddr);
            _ipScope.FontSize = Theme.Body;
            Grid.SetColumn(_ipScope, 1); _ipGrid.Children.Add(_ipScope);
            _ipGrid.Margin = new Thickness(0, 1, 0, 0);
            Root.Children.Add(_ipGrid);

            Root.Children.Add(_graph);
        }
    }
}




