using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DrivesMeter;

/// <summary>Drives Meter gadget: per-drive space + read/write rates (+ per-drive graphs) and an aggregate graph.</summary>
public class MainWindow : GadgetWindow<DrivesSettings>
{
    private readonly Sampler _sampler = new();
    private readonly DispatcherTimer _timer;

    private readonly StackPanel _driveRows = new();
    private readonly Grid _aggrRow = new();
    private readonly TextBlock _aggrReadVal = new();
    private readonly TextBlock _aggrWriteVal = new();
    private readonly LineGraph _graph = new();

    // show/hide individual per-drive graphs toggle (r12b)
    private readonly TextBlock _graphsToggle = new();

    // "Filter low traffic" toggle on its OWN line right below the graphs toggle (r17 drives-a)
    private readonly TextBlock _filterToggle = new();

    // per-drive blocks cached by letter — updated in place, rebuilt only when the set changes (#21)
    private readonly Dictionary<string, DriveBlock> _blocks = new();
    private string _blockKey = "";

    public MainWindow() : base("DrivesMeter", new ConfigStore<DrivesSettings>("DrivesMeter"))
    {
        Title = "Drives";

        var root = new StackPanel { Margin = new Thickness(8, 6, 8, 4) };
        ContentHost.Children.Add(root);

        // ── header: [icon] Drives Meter ──
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition());

        var icon = new Image { Source = Icons.Drive, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };   // crisp vector icon (header)
        Grid.SetColumn(icon, 0); header.Children.Add(icon);
        Icon = Icons.Raster(Icons.Drive);             // rasterized: the taskbar HICON conversion needs a BitmapSource

        var title = new TextBlock
        {
            Text = "Drives Meter",
            Foreground = Theme.TitleFg,          // white + bold (#13)
            FontSize = Theme.Title,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(title, 1); header.Children.Add(title);

        root.Children.Add(header);

        // ── show/hide individual per-drive graphs toggle (r12b) — above the first drive ──
        _graphsToggle.FontSize = Theme.Body;
        _graphsToggle.Foreground = Theme.Orange;      // clickable affordance (r16 global-c)
        _graphsToggle.Cursor = System.Windows.Input.Cursors.Hand;
        _graphsToggle.Margin = new Thickness(0, 3, 0, 1);
        _graphsToggle.Tag = "clickable";
        _graphsToggle.Text = Cfg.Data.ShowPerDriveGraph ? "Hide individual graphs" : "Show individual graphs";
        _graphsToggle.MouseLeftButtonUp += (_, ev) =>
        {
            Cfg.Data.ShowPerDriveGraph = !Cfg.Data.ShowPerDriveGraph;
            Cfg.Save();
            _graphsToggle.Text = Cfg.Data.ShowPerDriveGraph ? "Hide individual graphs" : "Show individual graphs";
            _blockKey = "";               // force a rebuild so the graphs show/hide now
            Refresh();                    // apply this tick, not the next (r14 drives-a)
            ev.Handled = true;
        };
        root.Children.Add(_graphsToggle);

        // ── "Filter low traffic" toggle — second line, right below the graphs toggle (r17 drives-a) ──
        _filterToggle.FontSize = Theme.Body;
        _filterToggle.Foreground = Theme.Orange;      // clickable affordance (r16 global-c)
        _filterToggle.Cursor = System.Windows.Input.Cursors.Hand;
        _filterToggle.Margin = new Thickness(0, 1, 0, 1);
        _filterToggle.Tag = "clickable";
        _filterToggle.ToolTip = "Hide drives without activity: shown only when at least 2 seconds inside the history window exceed 2 KB/s";
        // r19 drives-a: same state-label convention as the network meter — "Filter low
        // traffic" while the filter is OFF (everything shown), "No low-traffic filter"
        // once it is ON.
        string FilterTxt() => Cfg.Data.FilterLowTraffic ? "No low-traffic filter" : "Filter low traffic";
        _filterToggle.Text = FilterTxt();
        _filterToggle.MouseLeftButtonUp += (_, ev) =>
        {
            Cfg.Data.FilterLowTraffic = !Cfg.Data.FilterLowTraffic;
            Cfg.Save();
            _filterToggle.Text = FilterTxt();
            _blockKey = "";               // force a rebuild so the hiding applies now
            Refresh();
            ev.Handled = true;
        };
        root.Children.Add(_filterToggle);

        // ── per-drive blocks ──
        _driveRows.Margin = new Thickness(0, 4, 0, 2);
        root.Children.Add(_driveRows);

        // ── aggregate reads/writes values (#D3 + r5d + r6b): an "Aggregated" header and
        //    ▲ read + ▼ write on ONE line, clustered at the right edge like the network
        //    rates row (drives-a r12) ──
        _aggrRow.RowDefinitions.Add(new RowDefinition());
        _aggrRow.RowDefinitions.Add(new RowDefinition());
        var aggrHdr = new TextBlock { Text = "Aggregated", Foreground = Theme.White, FontSize = Theme.Body, FontWeight = FontWeights.Bold };
        Grid.SetRow(aggrHdr, 0); _aggrRow.Children.Add(aggrHdr);
        var aggrVals = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        _aggrReadVal.Foreground = Theme.Green;     // read → green (#D7)
        _aggrWriteVal.Foreground = Theme.Yellow;   // write → yellow (#D7)
        aggrVals.Children.Add(MakeRateCell("\u25B2", _aggrReadVal));
        aggrVals.Children.Add(MakeRateCell("\u25BC", _aggrWriteVal));
        Grid.SetRow(aggrVals, 1); _aggrRow.Children.Add(aggrVals);
        _aggrRow.Margin = new Thickness(0, 2, 0, 1);
        root.Children.Add(_aggrRow);

        // ── aggregated activity graph (reads + writes) ──
        _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 30, 240);
        _graph.Capacity = HistCap();
        _graph.LegendFormat = v => Fmt.Rate(v);
        root.Children.Add(_graph);

        OpenOptions = () => { var w = new OptionsWindow(Cfg) { Owner = this }; w.Show(); };

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => Refresh();
        RegisterPausableTimer(_timer);   // r29 CPU: stop sampling while minimized
        _timer.Start();

        // r32: update notifications disabled (user request "remove for all gadgets")
        // var updater = new UpdateNotifier<DrivesSettings>(this, new UpdateService("drives-meter", "DrivesMeter.exe"));
    }

    /// <summary>Active drive letters: slots up to the first "off", skipping blanks.</summary>
    private List<string> ActiveSlots()
    {
        var list = new List<string>();
        foreach (var raw in Cfg.Data.Slots)
        {
            var s = (raw ?? "").Trim();
            if (s.Length == 0) continue;
            if (string.Equals(s, "off", StringComparison.OrdinalIgnoreCase)) break;
            list.Add(s);
        }
        return list;
    }

    /// <summary>History window (samples = seconds) honored by every graph: 30 s … 10 min (#g r4).</summary>
    private int HistCap() => Math.Clamp((int)Cfg.Data.HistorySeconds, 30, Sampler.GraphLen);

    private static double[] Trim(double[] a, int cap)
    {
        if (a.Length <= cap) return a;
        var r = new double[cap];
        Array.Copy(a, a.Length - cap, r, 0, cap);
        return r;
    }

    private void Refresh()
    {
        var samples = _sampler.Sample(ActiveSlots());

        // low-traffic filter (r17 drives-b — same rule as the network meter): a drive is
        // shown only when its max read/write exceeded 2 KB/s in at least 2 different seconds
        // inside the history window; no history yet ⇒ hidden until the rule is met. The
        // aggregate rings keep sampling EVERY selected drive either way.
        int cap = HistCap();
        var shown = Cfg.Data.FilterLowTraffic
            ? samples.Where(s => _sampler.MeetsTrafficThreshold(s.Letter, cap)).ToList()
            : samples;

        // rebuild the drive blocks only when the selected set (or graph mode) changed
        string key = string.Join(",", shown.Select(s => s.Letter)) + "|" + Cfg.Data.ShowPerDriveGraph;
        if (key != _blockKey)
        {
            _blockKey = key;
            _driveRows.Children.Clear();
            _blocks.Clear();
            foreach (var d in shown)
            {
                var b = new DriveBlock(d.Letter);
                _blocks[d.Letter] = b;
                _driveRows.Children.Add(b.Root);
            }
        }

        // update the cached blocks in place (#21)
        foreach (var d in shown)
        {
            if (_blocks.TryGetValue(d.Letter, out var b))
                b.Update(d, _sampler.HistFor(d.Letter), Cfg.Data);
        }

        // aggregate values row + graph — hidden when only one drive is shown (r13 drives-a) —
        // r20: ALSO when the per-drive graphs are hidden and only one drive is shown,
        // otherwise the gadget would have no graph at all (same rule as the network meter).
        bool showAgg = shown.Count > 1 || !Cfg.Data.ShowPerDriveGraph;
        _aggrRow.Visibility = showAgg ? Visibility.Visible : Visibility.Collapsed;

        double ar = Math.Max(0, _sampler.AggrReadHist.Count > 0 ? _sampler.AggrReadHist[_sampler.AggrReadHist.Count - 1] : 0);
        double aw = Math.Max(0, _sampler.AggrWriteHist.Count > 0 ? _sampler.AggrWriteHist[_sampler.AggrWriteHist.Count - 1] : 0);
        _aggrReadVal.Text = Fmt.RateU(ar, Cfg.Data.ReadWriteUnit);
        _aggrWriteVal.Text = Fmt.RateU(aw, Cfg.Data.ReadWriteUnit);

        // aggregate graph: reads (green) + writes (yellow) — trimmed to the history length (#g r4/#18)
        if (Cfg.Data.ShowGraph && showAgg)
        {
            _graph.Visibility = Visibility.Visible;
            _graph.Capacity = cap;
            _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 30, 240);
            _graph.SetSeries(new List<Series>
            {
                new("reads", Trim(_sampler.AggrReadHist.Snapshot(), cap), Theme.Hex("#bfffb2")),
                new("writes", Trim(_sampler.AggrWriteHist.Snapshot(), cap), Theme.Hex("#ffe14d")),
            });
        }
        else
        {
            _graph.Visibility = Visibility.Collapsed;
        }
    }

    /// <summary>One rate cell: ▲/▼ icon immediately to the LEFT of its value, both pushed to
    /// the right edge of the cell so rates line up across rows (r6c) and the icon hugs the
    /// number as it did before (drives-a, r8). The icon takes the value's brush.</summary>
    internal static FrameworkElement MakeRateCell(string icon, TextBlock value)
    {
        var dp = new DockPanel { LastChildFill = false, HorizontalAlignment = HorizontalAlignment.Right };
        value.FontSize = Theme.Body;
        DockPanel.SetDock(value, Dock.Right);
        dp.Children.Add(value);                                   // rightmost
        var ic = new TextBlock
        {
            Text = icon,
            FontSize = Theme.Body,
            Foreground = value.Foreground,
            // left margin = the visible gap between the PREVIOUS cell's "KB/s" and this
            // icon — matches the network meter's two-space separation (r18 drives-a)
            Margin = new Thickness(8, 0, 3, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        // MUST dock the icon right too — with the default (Left) it floated to the far edge,
        // leaving a big gap between ▲/▼ and its number (drives-a, r11).
        DockPanel.SetDock(ic, Dock.Right);
        dp.Children.Add(ic);                                      // docked right → just left of value
        return dp;
    }

    /// <summary>
    /// One drive block (original layout): header (letter + %), "Used: x  Free: y" on ONE
    /// line, "Total: z" with the usage bar filling the rest of that line (ending under the
    /// % badge), then the read/write line + optional graph.
    /// </summary>
    private sealed class DriveBlock
    {
        public StackPanel Root { get; } = new() { Margin = new Thickness(0, 2, 0, 4) };

        private readonly TextBlock _name = new();
        private readonly TextBlock _pct = new();
        private readonly TextBlock _usedFreeLine = new();   // "Used: x  Free: y" on one line
        private readonly TextBlock _totalLine = new();      // "Total: z" (left of the bar)
        private readonly UsageBar _bar = new() { Height = 9 };
        private readonly TextBlock _readVal = new();        // ▲ rate right-aligned in its half (r6c)
        private readonly TextBlock _writeVal = new();       // ▼ rate right-aligned in its half (r6c)
        private readonly LineGraph _graph;

        public DriveBlock(string letter)
        {
            // drive letter + % badge on the right
            var head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition());
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _name.Foreground = Theme.White;
            _name.FontSize = Theme.Title;
            _name.FontWeight = FontWeights.Bold;
            Grid.SetColumn(_name, 0); head.Children.Add(_name);

            _pct.FontSize = Theme.Title;
            _pct.FontWeight = FontWeights.Bold;
            _pct.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_pct, 1); head.Children.Add(_pct);

            Root.Children.Add(head);

            // Used + Free on one line (layout request)
            _usedFreeLine.FontSize = Theme.Body;
            _usedFreeLine.Margin = new Thickness(0, 1, 0, 0);
            Root.Children.Add(_usedFreeLine);

            // Total + usage bar on one line — bar ends under the % badge (layout request)
            var totalRow = new Grid { Margin = new Thickness(0, 1, 0, 0) };
            totalRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            totalRow.ColumnDefinitions.Add(new ColumnDefinition());
            _totalLine.FontSize = Theme.Body;
            _totalLine.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_totalLine, 0); totalRow.Children.Add(_totalLine);
            _bar.Margin = new Thickness(6, 0, 0, 0);
            _bar.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_bar, 1); totalRow.Children.Add(_bar);
            Root.Children.Add(totalRow);

            // read/write line (green ▲ reads / yellow ▼ writes — #D7), clustered at the right
            // edge like the network per-interface rates row (drives-a r12)
            var rwLine = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 1, 0, 0) };
            _readVal.Foreground = Theme.Green;
            _writeVal.Foreground = Theme.Yellow;
            rwLine.Children.Add(MakeRateCell("\u25B2", _readVal));
            rwLine.Children.Add(MakeRateCell("\u25BC", _writeVal));
            Root.Children.Add(rwLine);

            // per-drive graph (#D2)
            _graph = new LineGraph
            {
                Height = 46,
                Margin = new Thickness(0, 3, 0, 0),
                Capacity = Sampler.GraphLen,
                LegendFormat = v => Fmt.Rate(v),
            };
            Root.Children.Add(_graph);
        }

        public void Update(DriveSample d, (HectorBravo.Gadgets.Core.Ring read, HectorBravo.Gadgets.Core.Ring write) hist, DrivesSettings cfg)
        {
            double total = d.Total > 0 ? d.Total : 1;
            double used = (double)d.Total - d.Free;
            double frac = Math.Clamp(used / total, 0, 1);

            // letter + volume label at the SAME font size as the letter (#D9)
            _name.Inlines.Clear();
            _name.Inlines.Add(new Run(d.Letter));
            if (!string.IsNullOrEmpty(d.Label))
                _name.Inlines.Add(new Run("  " + d.Label) { FontWeight = FontWeights.Normal });

            // percent keeps the usage ramp (user clarification)
            _pct.Text = $"{frac * 100:0}%";
            _pct.Foreground = Theme.Usage(frac);

            // Used + Free one line (labels white, values light blue — #20)
            _usedFreeLine.Inlines.Clear();
            _usedFreeLine.Inlines.Add(new Run("Used ") { Foreground = Theme.White });
            _usedFreeLine.Inlines.Add(new Run(Fmt.Bytes(used)) { Foreground = Theme.Blue });
            _usedFreeLine.Inlines.Add(new Run("  Free ") { Foreground = Theme.White });
            _usedFreeLine.Inlines.Add(new Run(Fmt.Bytes(d.Free)) { Foreground = Theme.Blue });

            // Total + bar
            _totalLine.Inlines.Clear();
            _totalLine.Inlines.Add(new Run("Total ") { Foreground = Theme.White });
            _totalLine.Inlines.Add(new Run(Fmt.Bytes(d.Total)) { Foreground = Theme.Blue });

            _bar.Fraction = frac;
            _bar.Color = Theme.Hex("#158000");

            // read/write values (#D4 correct values, #D5 unit setting, #D7 colors, r6c aligned)
            _readVal.Text = Fmt.RateU(d.ReadBps, cfg.ReadWriteUnit);
            _writeVal.Text = Fmt.RateU(d.WriteBps, cfg.ReadWriteUnit);

            // per-drive graph (reads green / writes yellow — same colors as the text) (#D7),
            // trimmed to the configured history (#g r4/#18) and sized by the height option (#a r5)
            _graph.Visibility = cfg.ShowPerDriveGraph ? Visibility.Visible : Visibility.Collapsed;
            _graph.Height = Math.Clamp(cfg.GraphHeight, 30, 240);
            if (cfg.ShowPerDriveGraph)
            {
                int cap = Math.Clamp((int)cfg.HistorySeconds, 30, Sampler.GraphLen);
                _graph.Capacity = cap;
                _graph.SetSeries(new List<Series>
                {
                    new("reads", Trim(hist.read.Snapshot(), cap), Theme.Hex("#bfffb2")),
                    new("writes", Trim(hist.write.Snapshot(), cap), Theme.Hex("#ffe14d")),
                });
            }
        }
    }
}
