using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading;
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

        var root = new StackPanel { Margin = new Thickness(4, 6, 4, 4) };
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
        _graphsToggle.Margin = new Thickness(0, 1, 0, 0);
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
        _driveRows.Margin = new Thickness(0, 2, 0, 2);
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
        _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 20, 80);
        _graph.Capacity = HistCap();
        _graph.LegendFormat = v => Fmt.Rate(v);
        root.Children.Add(_graph);

        OpenOptions = () => ShowOptionsOnce(() => new OptionsWindow(Cfg) { Owner = this });

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => Refresh();
        RegisterPausableTimer(_timer);   // r29 CPU: stop sampling while minimized
        _timer.Start();

        // r35: update notifications re-enabled (banner now omits the build tag)
        _ = new UpdateNotifier<DrivesSettings>(this, new UpdateService("drives-meter", "DrivesMeter.exe"));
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

    /// <summary>True when the given drive currently has a speed test running or its finished
    /// result graph on screen — such a drive is kept visible so a test is never torn down by
    /// unrelated drive activity (r46 drives).</summary>
    private bool DriveHasBench(string letter) => _blocks.TryGetValue(letter, out var b) && b.HasBenchOnScreen;

    private void Refresh()
    {
        var samples = _sampler.Sample(ActiveSlots());

        // low-traffic filter (r17 drives-b — same rule as the network meter): a drive is
        // shown only when its max read/write exceeded 2 KB/s in at least 2 different seconds
        // inside the history window; no history yet ⇒ hidden until the rule is met. The
        // aggregate rings keep sampling EVERY selected drive either way.
        int cap = HistCap();
        // A drive with a running (or just-finished, graph-open) speed test is force-kept on
        // screen even if the low-traffic filter would hide it, so an unrelated drive becoming
        // active can never tear the test down (r46 drives).
        var shown = (Cfg.Data.FilterLowTraffic
            ? samples.Where(s => _sampler.MeetsTrafficThreshold(s.Letter, cap) || DriveHasBench(s.Letter)).ToList()
            : samples);

        // reconcile the drive blocks WITHOUT destroying an in-flight (or finished) speed test:
        // reuse existing DriveBlock instances, create missing ones, drop drives no longer shown,
        // then reorder to match `shown`. The old clear-and-rebuild wiped a running test's graph
        // whenever another drive's visibility changed (r46 drives).
        string key = string.Join(",", shown.Select(s => s.Letter)) + "|" + Cfg.Data.ShowPerDriveGraph;
        if (key != _blockKey)
        {
            _blockKey = key;
            var keep = shown.Select(s => s.Letter).ToHashSet();
            foreach (var letter in _blocks.Keys.ToList())
                if (!keep.Contains(letter)) { _driveRows.Children.Remove(_blocks[letter].Root); _blocks.Remove(letter); }
            foreach (var d in shown)
                if (!_blocks.ContainsKey(d.Letter)) _blocks[d.Letter] = new DriveBlock(d.Letter);
            foreach (var d in shown)
            {
                var root = _blocks[d.Letter].Root;
                _driveRows.Children.Remove(root);
                _driveRows.Children.Add(root);
            }
        }

        // update the cached blocks in place (#21)
        foreach (var d in shown)
        {
            if (_blocks.TryGetValue(d.Letter, out var b))
                b.Update(d, _sampler.HistFor(d.Letter), Cfg.Data);
        }

        // aggregate values row + graph — opt-in (r50: ShowGraph, off by default) —
        // r13/r20: force-shown when the per-drive graphs are hidden and only one drive is
        // shown, otherwise the gadget would have no graph at all (same rule as the network meter).
        bool showAgg = Cfg.Data.ShowGraph || !Cfg.Data.ShowPerDriveGraph;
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
            _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 20, 80);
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
    internal static FrameworkElement MakeRateCell(string icon, TextBlock value, double leftGap = 8)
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
            Margin = new Thickness(leftGap, 0, 3, 0),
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
        private readonly string _letter;      // target volume for the per-drive speed test


        // per-drive sequential read/write benchmark (T40) — link line + result cells
        private readonly TextBlock _spLink = new();
        private readonly TextBlock _spRead = new() { Text = "---" };
        private readonly TextBlock _spWrite = new() { Text = "---" };
        private readonly TextBlock _spVal = new();
        private readonly TextBlock _spClose = new();   // "Close graph" hides the benchmark result (visible only after a finished run)
        // r45: full-width row — "AVG" pinned LEFT, the ▲read / ▼write cells RIGHT.
        // Collapsed at idle, shown while a test runs / is finished, hidden on close.
        private readonly Grid _spVals = new() { Visibility = Visibility.Collapsed };


        public DriveBlock(string letter)
        {
            _letter = letter;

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

            // ── per-drive Speed test (T40): orange link-style label on the left, results in
            //    the same ▲/▼ rate cells as the live row above. Mirrors the network meter's
            //    "Speed test … Run test" header line, so both gadgets read alike.
            // Speed-test header line: "Speed test" (left) · live progress (fills) · a
            // right-aligned ✕ that hides the benchmark graph. The ✕ appears only once a
            // test has finished and is hidden again the instant a new test starts.
            var spRow = new Grid { Margin = new Thickness(0, 2, 0, 0) };
            spRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // link
            spRow.ColumnDefinitions.Add(new ColumnDefinition());                              // progress
            spRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });    // close ✕

            _spLink.Text = "Speed test";
            _spLink.FontSize = Theme.Body;
            _spLink.Foreground = Theme.Orange;            // clickable affordance (r16 global-c)
            _spLink.Cursor = System.Windows.Input.Cursors.Hand;
            _spLink.Tag = "clickable";
            _spLink.ToolTip = "Perform a speed test";
            _spLink.MouseLeftButtonUp += (_, ev) => { OnSpeedTest(); ev.Handled = true; };
            Grid.SetColumn(_spLink, 0); spRow.Children.Add(_spLink);

            _spVal.FontSize = Theme.Body;
            _spVal.Foreground = Theme.Muted;
            _spVal.Margin = new Thickness(6, 0, 0, 0);
            _spVal.HorizontalAlignment = HorizontalAlignment.Left;   // progress hugs the link
            _spVal.Text = "";
            Grid.SetColumn(_spVal, 1); spRow.Children.Add(_spVal);

            // r44: the close affordance is the text "Close graph" (not a ✕); clicking it
            // returns the whole benchmark sub-view to idle (graph + button hidden, status
            // word and read/write cells cleared) so nothing lingers (r44 drives-b/bugs).
            _spClose.Text = "Close graph";
            _spClose.FontSize = Theme.Body;
            _spClose.Foreground = Theme.Orange;           // clickable affordance
            _spClose.Cursor = System.Windows.Input.Cursors.Hand;
            _spClose.Tag = "clickable";
            _spClose.ToolTip = "Close the speed-test graph";
            _spClose.HorizontalAlignment = HorizontalAlignment.Right;
            _spClose.Margin = new Thickness(6, 0, 0, 0);
            _spClose.Visibility = Visibility.Collapsed;
            _spClose.MouseLeftButtonUp += (_, ev) => { ResetBenchView(); ev.Handled = true; };
            Grid.SetColumn(_spClose, 2); spRow.Children.Add(_spClose);

            Root.Children.Add(spRow);

            // results line: "AVG" pinned LEFT, ▲ read + ▼ write RIGHT-aligned (r45 drives).
            // Hidden until a test runs; values stay live during the run and are kept at the
            // end; the whole line re-hides when the graph is closed.
            _spRead.Foreground = Theme.Green;             // read → green (#D7)
            _spWrite.Foreground = Theme.Yellow;           // write → yellow (#D7)
            _spVals.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // AVG (left)
            _spVals.ColumnDefinitions.Add(new ColumnDefinition());                              // fills, pushes cells right
            var spValsAvg = new TextBlock { Text = "AVG", FontSize = Theme.Body, Foreground = Theme.White, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(spValsAvg, 0); _spVals.Children.Add(spValsAvg);
            var spValsRight = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            spValsRight.Children.Add(MakeRateCell("\u25B2", _spRead, 4));
            spValsRight.Children.Add(MakeRateCell("\u25BC", _spWrite, 4));
            Grid.SetColumn(spValsRight, 1); _spVals.Children.Add(spValsRight);
            Root.Children.Add(_spVals);

            // ── benchmark graph: live during a speed test, then kept so the shape stays
            //    inspectable (T40). Hidden until the first run. ──
            _benchGraph.Margin = new Thickness(0, 3, 0, 0);
            _benchGraph.Visibility = Visibility.Collapsed;
            Root.Children.Add(_benchGraph);

            // real-time read/write line (green ▲ / yellow ▼), placed directly ABOVE the
            // per-drive graph for consistency with the aggregated view (r47 drives). The
            // speed-test link + AVG + bench graph sit above this line.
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

        // ── benchmark state (T40) ────────────────────────────────────────────────
        // one slot per second of each phase: 30 s read then 30 s write. Gaps are NaN so a
        // series simply does not draw where it has no data yet (LineGraph breaks the line).
        private const int BenchSlots = 2 * DriveSpeedTest.SecondsPerPhase;
        private readonly LineGraph _benchGraph = new() { Height = 46 };
        private double[] _benchRead = Gaps(BenchSlots);
        private double[] _benchWrite = Gaps(BenchSlots);
        private int _benchReadN, _benchWriteN, _benchWriteOff;
        private CancellationTokenSource? _benchCts;
        private int _sizeMb;                      // latest SpeedTestSizeMb from Options

        /// <summary>True while this drive has a speed test running or its finished result graph
        /// is on screen. Used by the host to force-keep this drive visible (r46 drives).</summary>
        public bool HasBenchOnScreen => _benchCts != null || _benchGraph.Visibility == Visibility.Visible;

        private static double[] Gaps(int n)
        {
            var a = new double[n];
            for (int i = 0; i < n; i++) a[i] = double.NaN;
            return a;
        }

        // Mean of the non-NaN samples in a bench array (read lives at the low indices,
        // write at the offset high indices — NaN in the gaps is skipped). Value is MB/s.
        private static double AvgFilled(double[] a)
        {
            double s = 0; int c = 0;
            foreach (var v in a) if (!double.IsNaN(v)) { s += v; c++; }
            return c > 0 ? s / c : 0;
        }

        // Remaining seconds of the current 30 s phase (count = samples taken so far).
        private static int RemSeconds(int count)
            => Math.Max(0, DriveSpeedTest.SecondsPerPhase - Math.Min(count, DriveSpeedTest.SecondsPerPhase));

        /// <summary>Repaint the benchmark graph (read green / write yellow over the shared
        /// 60-second axis, so a drive that throttles mid-test is obvious).</summary>
        private void PushBench()
        {
            _benchGraph.Capacity = BenchSlots;
            _benchGraph.LegendFormat = v => v >= 1024 ? (v / 1024.0).ToString("0.##") + " GB/s"
                                                      : v.ToString("0") + " MB/s";
            _benchGraph.SetSeries(new List<Series>
            {
                new("read",  _benchRead,  Theme.Hex("#bfffb2")),
                new("write", _benchWrite, Theme.Hex("#ffe14d")),
            });
        }

        /// <summary>Return the benchmark sub-view to its idle state: the graph and the
        /// "Close graph" button are hidden and the progress/result word + read/write cells
        /// are cleared. Called when a test is stopped, fails, or its finished graph is
        /// closed, so nothing stale lingers (r44 drives).</summary>
        private void ResetBenchView()
        {
            _benchGraph.Visibility = Visibility.Collapsed;
            _spClose.Visibility = Visibility.Collapsed;
            _spVals.Visibility = Visibility.Collapsed;   // r44: hide the AVG line too (close / stop / fail)
            _spVal.Text = "";
            _spRead.Text = _spWrite.Text = "---";
        }

        /// <summary>Start the benchmark — or cancel it: while it runs the same link reads
        /// "Stop test", because 60 s is too long to be a hostage.</summary>
        private async void OnSpeedTest()
        {
            if (_benchCts is { } running) { running.Cancel(); return; }

            var cts = new CancellationTokenSource();
            _benchCts = cts;
            _benchRead = Gaps(BenchSlots);
            _benchWrite = Gaps(BenchSlots);
            _benchReadN = _benchWriteN = _benchWriteOff = 0;
            _spRead.Text = _spWrite.Text = "---";
            _spLink.Text = "Stop test";
            _spLink.ToolTip = "Stop the speed test";
            _spVal.Foreground = Theme.Muted;
            _spVal.Text = "preparing…";
            _benchGraph.Visibility = Visibility.Visible;
            _spVals.Visibility = Visibility.Visible;      // r44: AVG line shows while the test runs
            _spClose.Visibility = Visibility.Collapsed;   // ✕ returns only when this test ends
            PushBench();

            // samples arrive from worker threads → marshal to the UI thread
            Action<bool, double> onSample = (isRead, mbps) => System.Windows.Application
                .Current!.Dispatcher.Invoke(() =>
            {
                if (isRead)
                {
                    if (_benchReadN < BenchSlots) _benchRead[_benchReadN++] = mbps;
                    double rAvg = AvgFilled(_benchRead);
                    if (rAvg > 0) _spRead.Text = Fmt.RateU(rAvg * 1024.0 * 1024.0, RateUnit.Auto);   // live read avg (MB/s→B/s)
                    _spVal.Text = "read " + RemSeconds(_benchReadN) + " s";
                }
                else
                {
                    // the write phase continues on the same axis, immediately after the read;
                    // the offset is latched on the first write sample because the read phase
                    // may have been cut short by Stop (then write must not overlap it)
                    if (_benchWriteN == 0) _benchWriteOff = _benchReadN;
                    int slot = _benchWriteOff + _benchWriteN;
                    if (slot < BenchSlots) _benchWrite[slot] = mbps;
                    _benchWriteN++;
                    double wAvg = AvgFilled(_benchWrite);
                    if (wAvg > 0) _spWrite.Text = Fmt.RateU(wAvg * 1024.0 * 1024.0, RateUnit.Auto);   // live write avg (MB/s→B/s)
                    _spVal.Text = "write " + RemSeconds(_benchWriteN) + " s";
                }
                PushBench();
            });

            try
            {
                var r = await DriveSpeedTest.RunAsync(_letter, _sizeMb, onSample, cts.Token);
                if (r.Cancelled)
                {
                    // user pressed Stop before it finished → discard the partial run entirely:
                    // no stale graph and no misleading result (r44 drives-a).
                    ResetBenchView();
                }
                else if (r.Ok)
                {
                    _spRead.Text = Fmt.RateU(r.ReadAvg, RateUnit.Auto);
                    _spWrite.Text = Fmt.RateU(r.WriteAvg, RateUnit.Auto);
                    _spRead.Foreground = Theme.Green;
                    _spWrite.Foreground = Theme.Yellow;
                    _spVal.Foreground = Theme.Muted;
                    _spVal.Text = "done";
                    PushBench();
                    _spClose.Visibility = Visibility.Visible;   // finished graph → "Close graph"
                }
                else
                {
                    // genuine failure (not a user stop): nothing to keep, and the message is
                    // RED — never the orange link colour (r44 drives-b).
                    ResetBenchView();
                    _spVal.Foreground = Theme.Red;
                    _spVal.Text = r.Error ?? "failed";
                }
            }
            catch (Exception ex)
            {
                ResetBenchView();
                _spVal.Foreground = Theme.Red;
                _spVal.Text = ex.Message;
            }
            finally
            {
                _spLink.Text = "Speed test";
                _spLink.ToolTip = "Perform a speed test";
                cts.Dispose();
                _benchCts = null;
            }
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

            _sizeMb = cfg.SpeedTestSizeMb;          // picked up by the next speed test

            // per-drive graph (reads green / writes yellow — same colors as the text) (#D7),
            // trimmed to the configured history (#g r4/#18) and sized by the height option (#a r5)
            _graph.Visibility = cfg.ShowPerDriveGraph ? Visibility.Visible : Visibility.Collapsed;
            _graph.Height = Math.Clamp(cfg.GraphHeight, 20, 80);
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
