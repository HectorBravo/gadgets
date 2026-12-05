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
    private readonly StackPanel _procHost = new();           // per-processor info blocks (r13)
    private readonly StackPanel _barsHost = new();           // all core bars, grouped per processor (r13)
    private readonly StackPanel _memSection = new();         // separate memory section (r12 cpu-b)
    private readonly StackPanel _memRows = new();            // RAM/Commit/Swap rows inside the memory section
    private readonly TextBlock _memSpeed = new();            // MEM MHz, belongs to memory (not a CPU) (r12 cpu-b)
    private readonly LineGraph _graph = new();

    // ── GadgetPerf driver guidance (r21) ──
    // A blinking orange line under the model name, shown ONLY while the true-clock
    // driver is not live: it tells the user what is missing and, on click, runs the
    // fix elevated (installer script / `bcdedit testsigning on`). Re-checked every
    // 30 s so a reboot or manual install clears it without restarting the gadget.
    private readonly TextBlock _driverLine = new();
    private DriverStatus _lastDriverStatus = (DriverStatus)(-1);
    private DateTime _driverCheckAt = DateTime.MinValue;

    /// <summary>One processor's visual section: header (name + counts), a clock+cache stats line,
    /// then that processor's core rows (numbered within the socket). Rebuilt only when the topology changes.</summary>
    private sealed class Section
    {
        public TextBlock Header = new();
        public TextBlock BaseTurbo = new();     // per-class base + turbo (r14 cpu-c)
        public TextBlock PClock = new();        // "P CLK High: … Avg: …" (blue)
        public TextBlock EClock = new();        // "E CLK High: … Avg: …" (green)
        public TextBlock Cache = new();
        // each core row: index chip, load bar (thinner), clock bar (base→turbo), MHz text, %
        public readonly List<(TextBlock idx, UsageBar load, UsageBar clock, TextBlock mhz, TextBlock pct)> Rows = new();
    }
    private readonly List<Section> _sections = new();
    private string _sectionsSig = "";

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

        // ── driver guidance line (r21): hidden while the true-clock driver is live ──
        _driverLine.FontSize = 11;
        _driverLine.TextWrapping = TextWrapping.Wrap;
        _driverLine.Margin = new Thickness(0, 2, 0, 0);
        _driverLine.Cursor = System.Windows.Input.Cursors.Hand;
        _driverLine.MouseLeftButtonUp += (_, _) => DriverLineClicked();
        _driverLine.Visibility = Visibility.Collapsed;
        root.Children.Add(_driverLine);

        // ── per-processor info blocks (r13): name+counts, base/turbo, clock highest/avg, caches ──
        _procHost.Margin = new Thickness(0, 2, 0, 2);
        root.Children.Add(_procHost);

        // ── separate memory section (r13 cpu-b): its own group, sitting just ABOVE the core bars ──
        var memHdr = new TextBlock { Text = "Memory", Foreground = Theme.White, FontSize = Theme.Body, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 2, 0, 0) };
        _memSection.Children.Add(memHdr);
        _memSpeed.FontSize = Theme.Body;
        _memSpeed.Margin = new Thickness(0, 1, 0, 0);
        _memSection.Children.Add(_memSpeed);
        _memSection.Children.Add(_memRows);            // RAM/Commit/Swap rows live under the memory header
        _memSection.Margin = new Thickness(0, 2, 0, 4);
        root.Children.Add(_memSection);

        // ── all core bars, grouped per processor, BELOW memory and ABOVE the graph ──
        _barsHost.Margin = new Thickness(0, 2, 0, 2);
        root.Children.Add(_barsHost);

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

    /// <summary>Model-name line only (r6d) — per-processor sections handle counts/clock/caches.</summary>
    private void UpdateProcLines(Snapshot s)
    {
        // processor model line (appears once WMI has answered — usually the 1st tick)
        string names = _sampler.ProcessorNames;
        if (names.Length > 0 && _cpuName.Text != names) _cpuName.Text = names;
    }

    private void Refresh()
    {
        var s = _sampler.Sample();

        // driver guidance (r21): re-check every 30 s; blink + notify on state change
        CheckDriverStatus(force: false);

        // header: total % keeps the green/yellow/red ramp (user clarification)
        _totalPct.Text = $"{s.TotalPct:0}%";
        _totalPct.Foreground = Theme.Usage(s.TotalPct / 100);
        UpdateProcLines(s);

        // per-processor sections (name/counts/clock/caches + that processor's core rows)
        BuildOrUpdateSections(s);

        // memory section speed line (MEM MHz now lives under Memory, not a CPU — r12 cpu-b)
        _memSpeed.Inlines.Clear();
        if (s.MemMhz > 0)
        {
            _memSpeed.Inlines.Add(new Run("Speed ") { Foreground = Theme.White });
            _memSpeed.Inlines.Add(new Run($"{s.MemMhz} MHz") { Foreground = Theme.Blue });
            _memSpeed.Visibility = Visibility.Visible;
        }
        else _memSpeed.Visibility = Visibility.Collapsed;

        // RAM/swap rows are rebuilt only when their visibility toggles (cheap otherwise)
        RebuildMemRows(s);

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

    /// <summary>Human cache size (KB → "1 MB" when whole MB, else "512 KB").</summary>
    private static string CacheKb(int kb)
    {
        if (kb <= 0) return null;
        if (kb % 1024 == 0) return (kb / 1024) + " MB";
        if (kb >= 1024) return (kb / 1024.0).ToString("0.#") + " MB";
        return kb + " KB";
    }

    /// <summary>Structure signature: per-processor counts + cache sizes + core socket/kind
    /// sequence (NOT clocks — those are live and must not force a rebuild).</summary>
    private static string StructureSig(Snapshot s)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var p in s.Procs)
            sb.Append(p.Name).Append(',').Append(p.PCores).Append(',').Append(p.ECores).Append(',')
              .Append(p.Threads).Append(',').Append(p.L1Kb).Append(',').Append(p.L2Kb).Append(',').Append(p.L3Kb).Append('|');
        foreach (var c in s.Cores)
            sb.Append(c.Socket).Append(':').Append((int)c.Kind).Append(';');
        return sb.ToString();
    }

    /// <summary>Rebuild only when the topology is (re)learned; then always refresh the live parts.</summary>
    private void BuildOrUpdateSections(Snapshot s)
    {
        string sig = StructureSig(s);
        if (sig != _sectionsSig) { _sectionsSig = sig; RebuildSections(s); }
        UpdateSections(s);
    }

    private void RebuildSections(Snapshot s)
    {
        _procHost.Children.Clear();
        _barsHost.Children.Clear();
        _sections.Clear();
        int globalBar = 0;

        // group the socket-contiguous core list into runs (one per processor)
        var groups = new List<(int socket, List<CoreStat> cores)>();
        foreach (var c in s.Cores)
        {
            if (groups.Count > 0 && groups[^1].socket == c.Socket) groups[^1].cores.Add(c);
            else groups.Add((c.Socket, new List<CoreStat> { c }));
        }

        foreach (var grp in groups)
        {
            var sec = new Section();

            // ── info block: name+counts, per-class base/turbo, P/E clock lines, caches ──
            sec.Header.FontSize = Theme.Body;
            sec.BaseTurbo.FontSize = Theme.Body;
            sec.PClock.FontSize = Theme.Body;
            sec.EClock.FontSize = Theme.Body;
            sec.Cache.FontSize = Theme.Body;
            // the clock lines carry their class colour and MUST stay on one line (r14 cpu-a):
            // colons removed and short numbers → they fit the fixed gadget width, so NoWrap.
            sec.Header.TextWrapping = TextWrapping.Wrap;
            sec.BaseTurbo.TextWrapping = TextWrapping.Wrap;
            sec.PClock.TextWrapping = TextWrapping.NoWrap;
            sec.EClock.TextWrapping = TextWrapping.NoWrap;
            sec.Cache.TextWrapping = TextWrapping.Wrap;
            var info = new StackPanel { Margin = new Thickness(0, 3, 0, 0) };
            info.Children.Add(sec.Header);
            info.Children.Add(sec.BaseTurbo);
            info.Children.Add(sec.PClock);
            info.Children.Add(sec.EClock);
            info.Children.Add(sec.Cache);
            _procHost.Children.Add(info);

            // ── that processor's core bars (grouped together, kept below the memory block) ──
            // columns: index chip | load bar (thinner, 3/4) | clock bar (base→turbo) | MHz | %
            var barsPanel = new StackPanel();
            var rowsHost = new Grid();
            foreach (var c in grp.cores)
            {
                // columns (r18 cpu-c): idx | load bar (2/3 of the bar space) | clock bar
                // (1/3) | MHz | %. A small gap separates the two bars; the number columns
                // stay slim so the MHz value sits tight against the usage percentage.
                var rowGrid = new Grid { Margin = new Thickness(0) };
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });

                var idx = new TextBlock { Foreground = Theme.White, FontSize = 11, FontFamily = Theme.Mono, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(idx, 0); rowGrid.Children.Add(idx);

                // load bar — 2/3 of the bar space (r18 cpu-c), 3/4 of the r13 7px height
                var load = new UsageBar { Height = 5, Margin = new Thickness(2, 2, 2, 2), Color = Theme.CoreColors[globalBar % Theme.CoreColors.Length] };
                globalBar++;
                Grid.SetColumn(load, 1); rowGrid.Children.Add(load);

                // clock bar — 1/3 of the bar space (r18 cpu-c)
                var clock = new UsageBar { Height = 5, Margin = new Thickness(2, 2, 2, 2), Color = Theme.Hex("#3a6ea5") };
                Grid.SetColumn(clock, 2); rowGrid.Children.Add(clock);

                var mhz = new TextBlock { FontSize = 11, Foreground = Theme.White, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 2, 0), VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(mhz, 3); rowGrid.Children.Add(mhz);

                var pct = new TextBlock { FontSize = 11, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(pct, 4); rowGrid.Children.Add(pct);

                rowsHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid.SetRow(rowGrid, sec.Rows.Count);
                rowsHost.Children.Add(rowGrid);
                sec.Rows.Add((idx, load, clock, mhz, pct));
            }
            barsPanel.Children.Add(rowsHost);
            _barsHost.Children.Add(barsPanel);

            _sections.Add(sec);
        }
    }

    /// <summary>Live update: each processor's header (name + P/E/threads), clock + cache stats,
    /// and its core rows (P light-blue / H white / E green, numbered within the socket).</summary>
    private void UpdateSections(Snapshot s)
    {
        for (int i = 0; i < _sections.Count; i++)
        {
            var sec = _sections[i];
            if (i >= s.Procs.Count) continue;
            var p = s.Procs[i];

            // r16 cpu-a: each processor gets its OWN header colour (never white) so
            // multi-socket gadgets are distinguishable at a glance
            var headerColor = SocketColor(i);
            sec.Header.Inlines.Clear();
            sec.Header.Inlines.Add(new Run(p.Name + "  ") { Foreground = headerColor, FontWeight = FontWeights.Bold });
            // header order (r14 cpu-d): P-cores, then threads, then E-cores
            sec.Header.Inlines.Add(new Run($"{p.PCores} P-cores") { Foreground = Theme.Blue });
            if (p.Threads > 0)
            {
                sec.Header.Inlines.Add(new Run(", ") { Foreground = Theme.White });
                sec.Header.Inlines.Add(new Run($"{p.Threads} threads") { Foreground = Theme.White });
            }
            if (p.ECores > 0)
            {
                sec.Header.Inlines.Add(new Run(", ") { Foreground = Theme.White });
                sec.Header.Inlines.Add(new Run($"{p.ECores} E-cores") { Foreground = Theme.Green });
            }

            // per-class base + max turbo (r14 cpu-b/c): P line then E line (E only if present).
            // NOTE: Windows reports ONE base clock (registry ~MHz is uniform on hybrid chips, and
            // Win32_Processor has a single MaxClockSpeed), so the E-core base/turbo cannot be read
            // from user mode without a kernel driver. When the E side is indistinguishable from the
            // P side we show "—" rather than repeat a wrong number (see pending question in the log).
            sec.BaseTurbo.Inlines.Clear();
            sec.BaseTurbo.Inlines.Add(new Run("P Base ") { Foreground = Theme.White });
            sec.BaseTurbo.Inlines.Add(new Run(Ghz(p.PBaseMhz)) { Foreground = Theme.Blue });
            sec.BaseTurbo.Inlines.Add(new Run("  P Turbo ") { Foreground = Theme.White });
            sec.BaseTurbo.Inlines.Add(new Run(Ghz(p.PTurboMhz)) { Foreground = Theme.Blue });
            if (p.ECores > 0)
            {
                bool eKnown = p.EBaseMhz > 0 && p.EBaseMhz != p.PBaseMhz;
                sec.BaseTurbo.Inlines.Add(new LineBreak());
                sec.BaseTurbo.Inlines.Add(new Run("E Base ") { Foreground = Theme.White });
                sec.BaseTurbo.Inlines.Add(new Run(eKnown ? Ghz(p.EBaseMhz) : "\u2014") { Foreground = Theme.Green });
                sec.BaseTurbo.Inlines.Add(new Run("  E Turbo ") { Foreground = Theme.White });
                sec.BaseTurbo.Inlines.Add(new Run(eKnown ? Ghz(p.ETurboMhz) : "\u2014") { Foreground = Theme.Green });
            }

            // live highest / average effective clock per class on their own lines (r14 cpu-c).
            // "P CLK"/"E CLK" carry the class colour, exactly like the matching core rows below.
            sec.PClock.Inlines.Clear();
            sec.PClock.Inlines.Add(new Run("P CLK ") { Foreground = Theme.Blue });
            sec.PClock.Inlines.Add(new Run("High ") { Foreground = Theme.White });
            sec.PClock.Inlines.Add(new Run(p.PHighestMhz > 0 ? $"{p.PHighestMhz}" : "\u2014") { Foreground = Theme.Blue });
            sec.PClock.Inlines.Add(new Run("  Avg ") { Foreground = Theme.White });
            sec.PClock.Inlines.Add(new Run(p.PAvgMhz > 0 ? $"{p.PAvgMhz}" : "\u2014") { Foreground = Theme.Blue });
            sec.PClock.Visibility = Visibility.Visible;

            if (p.ECores > 0)
            {
                sec.EClock.Inlines.Clear();
                sec.EClock.Inlines.Add(new Run("E CLK ") { Foreground = Theme.Green });
                sec.EClock.Inlines.Add(new Run("High ") { Foreground = Theme.White });
                sec.EClock.Inlines.Add(new Run(p.EHighestMhz > 0 ? $"{p.EHighestMhz}" : "\u2014") { Foreground = Theme.Green });
                sec.EClock.Inlines.Add(new Run("  Avg ") { Foreground = Theme.White });
                sec.EClock.Inlines.Add(new Run(p.EAvgMhz > 0 ? $"{p.EAvgMhz}" : "\u2014") { Foreground = Theme.Green });
                sec.EClock.Visibility = Visibility.Visible;
            }
            else sec.EClock.Visibility = Visibility.Collapsed;

            sec.Cache.Inlines.Clear();
            AppendCache(sec.Cache, "L1", p.L1Kb);
            AppendCache(sec.Cache, "L2", p.L2Kb);
            AppendCache(sec.Cache, "L3", p.L3Kb);
            sec.Cache.Visibility = sec.Cache.Inlines.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        // core rows: the flat socket-grouped core list maps onto the sections in order
        int si = 0, ri = 0;
        for (int ci = 0; ci < s.Cores.Count && si < _sections.Count; ci++)
        {
            var c = s.Cores[ci];
            var sec = _sections[si];
            while (si < _sections.Count - 1 && ri >= sec.Rows.Count) { si++; ri = 0; sec = _sections[si]; }
            if (ri >= sec.Rows.Count) break;
            var row = sec.Rows[ri++];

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
            row.idx.Inlines.Add(new Run($"{c.Number}") { Foreground = kindBrush });   // number within the processor (r12 cpu-b)

            row.load.Fraction = c.Pct / 100.0;

            // Clock bar (r16 cpu-d, restyled r18): scale 0 → max turbo, because a core can
            // sit BELOW its base frequency (deep idle / heavy AVX), which a base→turbo scale
            // cannot show. Coloured in steps: dim (idle) → medium (base) → bright (turbo).
            // SMT threads get NO clock at all (r18 cpu-a): a thread is not a physical core —
            // CoreTemp and the silicon only report the clock once per physical core, and
            // showing the sibling's value on both rows was misleading.
            bool isThread = c.Kind == CoreKind.Thread;
            double cfrac = 0;
            if (!isThread && c.TurboMhz > 0) cfrac = Math.Clamp(c.ClockMhz / (double)c.TurboMhz, 0, 1);
            row.clock.Fraction = cfrac;
            row.clock.Color = cfrac < 0.34 ? Theme.Hex("#2f5a86")
                              : cfrac < 0.67 ? Theme.Hex("#3f92d6")
                              : Theme.Hex("#87cefa");

            row.mhz.Text = isThread || c.ClockMhz <= 0 ? "" : $"{c.ClockMhz}";
            row.pct.Text = $"{c.Pct:0}%";
            row.pct.Foreground = Theme.Usage(c.Pct / 100);
        }
    }

    private static string Ghz(uint mhz) => mhz > 0 ? $"{mhz / 1000.0:0.00} GHz" : "\u2014";

    // ── GadgetPerf driver guidance (r21) ──────────────────────────────────────

    /// <summary>Re-checks the driver state at most every 30 s (or immediately when
    /// <paramref name="force"/>). On a state change: blink the guidance line and, the
    /// FIRST time a problem is seen in this session, pop a one-time notification.</summary>
    private void CheckDriverStatus(bool force)
    {
        if (!force && DateTime.Now - _driverCheckAt < TimeSpan.FromSeconds(30)) return;
        _driverCheckAt = DateTime.Now;

        DriverStatus st = DriverStatusChecker.Check();
        if (st == _lastDriverStatus) { ApplyDriverLine(st); return; }

        bool firstProblem = st != DriverStatus.Ok && _lastDriverStatus != DriverStatus.Ok && _lastDriverStatus != (DriverStatus)(-1);
        _lastDriverStatus = st;
        ApplyDriverLine(st);
        if (st != DriverStatus.Ok && !firstProblem)
            DriverNotification.Show(this, st, DriverStatusChecker.TestSigningEnabled(), DriverStatusChecker.FindInstaller());
    }

    /// <summary>Paints the guidance line for the current state (collapsed when Ok).</summary>
    private void ApplyDriverLine(DriverStatus st)
    {
        if (st == DriverStatus.Ok)
        {
            _driverLine.Visibility = Visibility.Collapsed;
            return;
        }
        _driverLine.Inlines.Clear();
        string text = st switch
        {
            DriverStatus.NotInstalled =>
                "True per-core clocks need the GadgetPerf driver — click to install (admin required, reboot after)",
            _ => DriverStatusChecker.TestSigningEnabled()
                ? "GadgetPerf installed — a REBOOT is required to activate true per-core clocks (click for details)"
                : "GadgetPerf installed but test signing is off — click to enable it (admin, reboot after)",
        };
        _driverLine.Inlines.Add(new Run(text) { Foreground = Theme.Orange });
        _driverLine.Visibility = Visibility.Visible;
        Blinker.Flash(_driverLine);
    }

    /// <summary>Click on the guidance line: run the matching fix elevated.</summary>
    private void DriverLineClicked()
    {
        DriverStatus st = DriverStatusChecker.Check();
        if (st == DriverStatus.Ok) return;

        if (st == DriverStatus.NotInstalled)
        {
            string? script = DriverStatusChecker.FindInstaller();
            if (script == null)
            {
                MessageBox.Show(this,
                    "Install-GadgetPerf.ps1 was not found next to the gadget or in the repo.\n" +
                    "Copy driver\\Install-GadgetPerf.ps1 + driver\\GadgetPerf.c from the repository " +
                    "next to CpuMeter.exe and click again.",
                    "GadgetPerf driver", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DriverStatusChecker.RunElevated("powershell.exe",
                $"-NoProfile -ExecutionPolicy Bypass -File \"{script}\"");
            return;
        }

        // installed but inactive
        if (!DriverStatusChecker.TestSigningEnabled())
        {
            DriverStatusChecker.RunElevated("bcdedit.exe", "/set testsigning on");
            MessageBox.Show(this,
                "Test signing enabled.\n\nREBOOT now to load the GadgetPerf driver — " +
                "true per-core clocks activate automatically after the reboot.",
                "GadgetPerf driver", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            MessageBox.Show(this,
                "The GadgetPerf service is registered and test signing is ON, but the driver " +
                "has not loaded yet.\n\nReboot the computer; the service starts automatically " +
                "(sc.exe query GadgetPerf should then show RUNNING).",
                "GadgetPerf driver", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    /// <summary>r16 cpu-a: one distinct header colour per processor socket (never white).</summary>
    private static readonly Brush[] SocketPalette =
    {
        Theme.FrozenBrush("#e0a030"),   // CPU0 — orange
        Theme.FrozenBrush("#c586c0"),   // CPU1 — purple
        Theme.FrozenBrush("#4ec9b0"),   // CPU2 — teal
        Theme.FrozenBrush("#dcdcaa"),   // CPU3 — pale yellow
        Theme.FrozenBrush("#ff9e64"),   // CPU4 — peach
        Theme.FrozenBrush("#82aaff"),   // CPU5 — periwinkle
    };
    private static Brush SocketColor(int i) => SocketPalette[i % SocketPalette.Length];

    private static void AppendCache(TextBlock tb, string label, int kb)
    {
        string txt = CacheKb(kb);
        if (txt == null) return;
        tb.Inlines.Add(new Run(label + " ") { Foreground = Theme.White });
        tb.Inlines.Add(new Run(txt) { Foreground = Theme.Blue });
        tb.Inlines.Add(new Run("   ") { Foreground = Theme.White });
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
                _swap.Value.left.Inlines.Add(new Run("Swap ") { Foreground = Theme.White });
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

