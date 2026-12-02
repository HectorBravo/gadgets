using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.CpuMeter;

/// <summary>CPU Usage gadget: total %, clock, RAM/swap, per-core rows (1-based), history graph.</summary>
public class MainWindow : GadgetWindow<CpuSettings>
{
    private readonly Sampler _sampler = new();
    private readonly DispatcherTimer _timer;

    // history for the mini graph at the bottom (ring buffer — never grows past capacity, #18)
    private readonly Ring _totalHist = new(600);
    private int _histCap = 120;

    // dynamic UI parts
    private readonly TextBlock _totalPct = new();
    private readonly TextBlock _cpuName = new();              // processor model line (r6d)
    private readonly StackPanel _procRows = new();      // one line per processor: cores/threads (r5f)
    private readonly TextBlock _speedLine = new();      // effective clock per processor + memory speed
    private readonly StackPanel _memRows = new();
    private readonly Grid _coresHost = new();
    private readonly LineGraph _graph = new();

    // reused per-core row visuals (rebuilt only when the core count changes)
    private List<(TextBlock idx, UsageBar bar, TextBlock mhz, TextBlock pct)> _rows = new();

    public MainWindow() : base("CpuMeter", new ConfigStore<CpuSettings>("CpuMeter"))
    {
        Title = "CPU Usage";

        var root = new StackPanel { Margin = new Thickness(8, 6, 8, 4) };
        ContentHost.Children.Add(root);

        // ── header: [icon] CPU Usage   15% ──
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var icon = new Image { Source = Icons.Cpu, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };   // crisp vector icon (header)
        Grid.SetColumn(icon, 0); header.Children.Add(icon);
        Icon = Icons.Raster(Icons.Cpu);               // rasterized: the taskbar HICON conversion needs a BitmapSource

        var title = new TextBlock
        {
            Text = "CPU Usage",
            Foreground = Theme.TitleFg,          // white + bold (#13)
            FontSize = 15,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(title, 1); header.Children.Add(title);

        _totalPct.FontSize = 15;                 // percent keeps the usage ramp (#20 clarification)
        _totalPct.FontWeight = FontWeights.Bold;
        _totalPct.HorizontalAlignment = HorizontalAlignment.Right;
        Grid.SetColumn(_totalPct, 2); header.Children.Add(_totalPct);

        root.Children.Add(header);

        // ── processor model line (r6d), then per-processor lines: core/thread counts and
        //    their effective clock (+ memory speed) ──
        // the model name is variable-length (dual Xeons are long) → a Viewbox shrinks the
        // text to fit the fixed gadget width on ONE line, never growing past Body size (r7 cpu-a)
        _cpuName.Foreground = Theme.White;
        _cpuName.FontSize = Theme.Body;
        _cpuName.FontWeight = FontWeights.Bold;
        _cpuName.TextWrapping = TextWrapping.NoWrap;
        var nameBox = new Viewbox
        {
            Child = _cpuName,
            Stretch = Stretch.Uniform,
            StretchDirection = StretchDirection.DownOnly,
            Margin = new Thickness(0, 1, 0, 0),
        };
        root.Children.Add(nameBox);
        _procRows.Margin = new Thickness(0, 1, 0, 0);
        root.Children.Add(_procRows);
        _speedLine.FontSize = Theme.Body;
        _speedLine.Margin = new Thickness(0, 1, 0, 4);
        root.Children.Add(_speedLine);

        // ── RAM/swap rows ──
        _memRows.Margin = new Thickness(0, 0, 0, 4);
        root.Children.Add(_memRows);

        // ── per-core rows ──
        _coresHost.Margin = new Thickness(0, 0, 0, 2);
        root.Children.Add(_coresHost);

        // ── total history graph ──
        _graph.Height = Math.Clamp(Cfg.Data.GraphHeight, 30, 240);
        _graph.Capacity = _histCap;
        _graph.LegendFormat = v => $"{v:0}%";
        root.Children.Add(_graph);

        // keep a handle so options can toggle the graph live

        OpenOptions = () => { var w = new OptionsWindow(Cfg) { Owner = this }; w.Show(); };

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => Refresh();
        _timer.Start();

        var updater = new UpdateNotifier<CpuSettings>(this, new UpdateService("cpu-meter", "CpuMeter.exe"));
    }

    /// <summary>Options hooks: live graph visibility / height and RAM-Swap rebuild.</summary>
    public void ApplyGraphVisibility() => _graph.Visibility = Cfg.Data.ShowGraph ? Visibility.Visible : Visibility.Collapsed;

    public void ApplyGraphHeight(double h) => _graph.Height = Math.Clamp(h, 30, 240);

    public void InvalidateMemRows() => _memBuilt = false;

    private bool _procRowsBuilt;

    /// <summary>Header lines (r5f/r6d): processor model, per-processor core/thread counts,
    /// then effective clocks + MEM.</summary>
    private void UpdateProcLines(Snapshot s)
    {
        // processor model line (appears once WMI has answered — usually the 1st tick)
        string names = _sampler.ProcessorNames;
        if (names.Length > 0 && _cpuName.Text != names) _cpuName.Text = names;

        if (!_procRowsBuilt || _procRows.Children.Count != s.Procs.Count)
        {
            _procRows.Children.Clear();
            for (int i = 0; i < s.Procs.Count; i++)
                _procRows.Children.Add(new TextBlock { FontSize = Theme.Body, Margin = new Thickness(0, 1, 0, 0) });
            _procRowsBuilt = true;
        }

        for (int i = 0; i < s.Procs.Count && i < _procRows.Children.Count; i++)
        {
            var p = s.Procs[i];
            var row = (TextBlock)_procRows.Children[i];
            row.Inlines.Clear();
            row.Inlines.Add(new Run(p.Name + ": ") { Foreground = Theme.White });
            row.Inlines.Add(new Run($"{p.PCores} P-cores") { Foreground = Theme.Blue });
            if (p.ECores > 0)
            {
                row.Inlines.Add(new Run(", ") { Foreground = Theme.White });
                row.Inlines.Add(new Run($"{p.ECores} E-cores") { Foreground = Theme.Green });
            }
            if (p.Threads > 0)
            {
                row.Inlines.Add(new Run(", ") { Foreground = Theme.White });
                row.Inlines.Add(new Run($"{p.Threads} threads") { Foreground = Theme.White });
            }
        }

        _speedLine.Inlines.Clear();
        for (int i = 0; i < s.Procs.Count; i++)
        {
            var p = s.Procs[i];
            if (i > 0) _speedLine.Inlines.Add(new Run("  ") { Foreground = Theme.White });
            _speedLine.Inlines.Add(new Run(p.Name + ": ") { Foreground = Theme.White });
            _speedLine.Inlines.Add(new Run(p.EffMhz > 0 ? $"{p.EffMhz} MHz" : "—") { Foreground = Theme.Blue });
        }
        if (s.MemMhz > 0)
        {
            _speedLine.Inlines.Add(new Run("  MEM: ") { Foreground = Theme.White });
            _speedLine.Inlines.Add(new Run($"{s.MemMhz} MHz") { Foreground = Theme.Blue });
        }
    }

    private void Refresh()
    {
        var s = _sampler.Sample();

        // header: total % keeps the green/yellow/red ramp (user clarification)
        _totalPct.Text = $"{s.TotalPct:0}%";
        _totalPct.Foreground = Theme.Usage(s.TotalPct / 100);
        UpdateProcLines(s);

        // RAM/swap rows are rebuilt only when their visibility toggles (cheap otherwise)
        RebuildMemRows(s);

        // per-core rows: [P12] bar  mhz  pct% — created once, updated in place (#21)
        if (_rows.Count != s.Cores.Count) RebuildCoreRows(s.Cores.Count);
        for (int i = 0; i < s.Cores.Count; i++)
        {
            var c = s.Cores[i];
            var row = _rows[i];

            // index chip: kind letter + row number (P light blue, H white — r5a; E green).
            // ordering is P-core, its threads, next P-core… then E-cores (original gadget order) (#P3)
            char kindChar = c.Kind switch
            {
                CoreKind.EfficientCore => 'E',
                CoreKind.Thread => 'H',
                _ => 'P',
            };
            Brush kindBrush = c.Kind switch
            {
                CoreKind.EfficientCore => Theme.Green,
                CoreKind.Thread => Theme.White,
                _ => Theme.Blue,
            };
            row.idx.Inlines.Clear();
            row.idx.Inlines.Add(new Run(kindChar + " ") { Foreground = kindBrush, FontWeight = FontWeights.Bold });
            row.idx.Inlines.Add(new Run($"{i + 1}") { Foreground = kindBrush });   // the number shares the kind color (#a r4)

            row.bar.Fraction = c.Pct / 100.0;
            row.mhz.Text = c.ClockMhz > 0 ? $"{c.ClockMhz}" : "—";       // effective clock, right of the bar (#P2)
            row.pct.Text = $"{c.Pct:0}%";
            row.pct.Foreground = Theme.Usage(c.Pct / 100);               // percent keeps the ramp
        }

        // graph history (ring buffer trimmed to the configured capacity — #18)
        int cap = Math.Clamp((int)Cfg.Data.HistorySeconds, 30, _totalHist.Capacity);
        if (cap != _histCap) { _histCap = cap; _graph.Capacity = cap; }
        _totalHist.Add(s.TotalPct);
        var snap = _totalHist.Snapshot();
        if (snap.Length > _histCap)
        {
            var trimmed = new double[_histCap];
            Array.Copy(snap, snap.Length - _histCap, trimmed, 0, _histCap);
            snap = trimmed;
        }
        _graph.SetSeries(new List<Series> { new("total", snap, Theme.Hex("#bfffb2")) });
    }

    private void RebuildCoreRows(int count)
    {
        _coresHost.Children.Clear();
        _rows.Clear();
        for (int i = 0; i < count; i++)
        {
            // compact rows (r5e): small fonts, no vertical margins — many-core machines stay short
            var rowGrid = new Grid { Margin = new Thickness(0) };
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });   // P 12 / H 12 / E 12
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition());                                 // bar (widest possible)
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });       // MHz (right beside %)
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });    // pct

            var idx = new TextBlock { Foreground = Theme.White, FontSize = 11, FontFamily = Theme.Mono, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(idx, 0); rowGrid.Children.Add(idx);

            var bar = new UsageBar
            {
                Height = 7,
                Margin = new Thickness(2, 2, 5, 2),
                Color = Theme.CoreColors[i % Theme.CoreColors.Length],
            };
            Grid.SetColumn(bar, 1); rowGrid.Children.Add(bar);

            var mhz = new TextBlock { FontSize = 11, Foreground = Theme.White, Margin = new Thickness(0, 0, 3, 0), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(mhz, 2); rowGrid.Children.Add(mhz);

            var pct = new TextBlock { FontSize = 11, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(pct, 3); rowGrid.Children.Add(pct);

            _coresHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(rowGrid, i);
            _coresHost.Children.Add(rowGrid);
            _rows.Add((idx, bar, mhz, pct));
        }
    }

    private bool _memBuilt;
    private (TextBlock left, TextBlock pct)? _ram, _commit, _swap;

    private void RebuildMemRows(Snapshot s)
    {
        if (!_memBuilt)
        {
            _memRows.Children.Clear();
            _ram = AddMemRow();
            if (Cfg.Data.ShowSwap)
            {
                _commit = AddMemRow();
                _swap = AddMemRow();
            }
            else { _commit = null; _swap = null; }
            _memBuilt = true;
        }

        // labels white (#20), values light blue; percent keeps the ramp, right aligned (r6c)
        SetMemLine(_ram!.Value, "RAM", s.RamUsed, s.RamTotal);
        if (_commit != null) SetMemLine(_commit.Value, "Commit", s.CommitUsed, s.CommitTotal);
        if (_swap != null)
        {
            if (s.SwapTotal == 0)
            {
                // pagefile info (WMI) arrives on the first background refresh
                _swap.Value.left.Inlines.Clear();
                _swap.Value.left.Inlines.Add(new Run("Swap: ") { Foreground = Theme.White });
                _swap.Value.left.Inlines.Add(new Run("detecting\u2026") { Foreground = Theme.Muted });
            }
            else SetMemLine(_swap.Value, "Swap", s.SwapUsed, s.SwapTotal);
        }
    }

    private (TextBlock left, TextBlock pct) AddMemRow()
    {
        var g = new Grid { Margin = new Thickness(0, 2, 0, 0) };
        g.ColumnDefinitions.Add(new ColumnDefinition());                           // values
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // percent

        var left = new TextBlock { FontSize = Theme.Body };
        Grid.SetColumn(left, 0); g.Children.Add(left);

        var pct = new TextBlock { FontSize = Theme.Body, HorizontalAlignment = HorizontalAlignment.Right };
        Grid.SetColumn(pct, 1); g.Children.Add(pct);

        _memRows.Children.Add(g);
        return (left, pct);
    }

    private static void SetMemLine((TextBlock left, TextBlock pct) row, string label, ulong used, ulong total)
    {
        double frac = total > 0 ? (double)used / total : 0;
        row.left.Inlines.Clear();
        row.left.Inlines.Add(new Run(label + ": ") { Foreground = Theme.White });
        row.left.Inlines.Add(new Run(Fmt.Bytes(used)) { Foreground = Theme.Blue });
        row.left.Inlines.Add(new Run(" / ") { Foreground = Theme.White });
        row.left.Inlines.Add(new Run(Fmt.Bytes(total)) { Foreground = Theme.Blue });
        row.pct.Text = $"{frac * 100:0}%";
        row.pct.Foreground = Theme.Usage(frac);
    }
}

