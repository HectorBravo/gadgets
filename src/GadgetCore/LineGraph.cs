using System.Windows;
using System.Windows.Media;

namespace HectorBravo.Gadgets.Core;

/// <summary>One plotted series for LineGraph.</summary>
public record Series(string Name, IReadOnlyList<double> Samples, Color Color);

/// <summary>
/// Lightweight multi-series line graph drawn in OnRender. Auto-scales vertically to
/// the data and paints a min/max legend on the right, like the original gadgets.
/// The horizontal axis is TIME-proportional: with Capacity samples filling the whole
/// width, N fresh samples occupy only the leftmost N/Capacity of it — so a graph that
/// just started does not stretch its first points across the full width (#6).
/// </summary>
public class LineGraph : FrameworkElement
{
    private List<Series> _series = new();

    // r29 CPU: pens are immutable once frozen — cache one per series color instead of
    // allocating a Pen + SolidColorBrush on every render (1 Hz per gadget).
    private readonly Dictionary<Color, Pen> _penCache = new();

    private Pen PenFor(Color color)
    {
        if (!_penCache.TryGetValue(color, out var pen))
        {
            pen = new Pen(new SolidColorBrush(color), 1.2);
            pen.Freeze();
            _penCache[color] = pen;
        }
        return pen;
    }
    private double _minY, _maxY;
    private bool _hasData;

    // hover legend (r5b): shows every series' value at the hovered time while the pointer
    // is over the graph (hidden during drags)
    private readonly System.Windows.Controls.ToolTip _tip = new()
    {
        Placement = System.Windows.Controls.Primitives.PlacementMode.Mouse,
    };

    /// <summary>Fixed axis (overrides auto-scale) when set.</summary>
    public double? FixedMax { get; set; }

    /// <summary>Number of samples that fills the full width (history length). 0 = auto (data length).</summary>
    public int Capacity { get; set; }

    public LineGraph()
    {
        IsHitTestVisible = true;    // hover legend; button events still bubble to the window (drag works)
        SnapsToDevicePixels = true;
    }

    protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) { _tip.IsOpen = false; return; }   // dragging

        var s = _series;
        int n = 0;
        foreach (var x in s) if (x.Samples.Count > n) n = x.Samples.Count;
        if (n < 2 || ActualWidth < 4) { _tip.IsOpen = false; return; }

        // same window as the scale/plot (r26): only the newest `cap` samples are visible,
        // so map the pointer into each series' visible slice, not its absolute index.
        int cap = Capacity > 0 ? Capacity : Math.Max(2, n);
        if (cap < 2) cap = 2;
        double x0 = e.GetPosition(this).X;

        var sb = new System.Text.StringBuilder();
        var fmt = LegendFormat;
        foreach (var ser in s)
        {
            var pts = ser.Samples;
            int start = Math.Max(0, pts.Count - cap);   // first visible sample
            int m = pts.Count - start;                  // visible count
            if (m < 1) continue;

            double offset = ActualWidth * (cap - m) / (cap - 1.0);
            if (offset < 0) offset = 0;
            int j = (int)Math.Round((x0 - offset) * (cap - 1) / ActualWidth);
            if (j < 0) j = 0;
            if (j >= m) j = m - 1;

            if (sb.Length > 0) sb.AppendLine();
            double v0 = pts[start + j];
            string v = fmt != null ? fmt(v0) : v0.ToString("0.##");
            sb.Append(ser.Name).Append(": ").Append(v);
        }
        if (sb.Length == 0) { _tip.IsOpen = false; return; }

        _tip.Content = sb.ToString();
        _tip.PlacementTarget = this;
        _tip.IsOpen = true;
    }

    protected override void OnMouseLeave(System.Windows.Input.MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _tip.IsOpen = false;
    }

    public void SetSeries(List<Series> series)
    {
        _series = series;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        if (w <= 2 || h <= 2) return;

        // background + border
        dc.DrawRectangle(Theme.GraphBg, Theme.BorderPen, new Rect(0.5, 0.5, w - 1, h - 1));

        _hasData = false;

        // Horizontal mapping first (capacity samples span the full width, so a young
        // graph is left-aligned and fills up as history accumulates — #6). Needed
        // before scaling because the vertical range is computed over the VISIBLE
        // samples only.
        int n = 0;
        foreach (var s in _series) if (s.Samples.Count > n) n = s.Samples.Count;
        int cap = Capacity > 0 ? Capacity : Math.Max(2, n);   // never grow past the window
        if (cap < 2) cap = 2;

        // Vertical scale (r26 global): each series is clipped to its newest `cap`
        // samples — exactly the ones that get plotted — so the top-right number can
        // never report a sample that has scrolled out of the window. The floor is
        // pinned to 0 because these graphs always start at zero (rates, %), which
        // also removes the need for a bottom label.
        double min = 0, max = double.MinValue;
        foreach (var s in _series)
        {
            var pts = s.Samples;
            int start = Math.Max(0, pts.Count - cap);
            for (int i = start; i < pts.Count; i++)
                if (double.IsFinite(pts[i]) && pts[i] > max) max = pts[i];   // gaps ignored
        }
        if (max == double.MinValue) max = 1;
        if (FixedMax is double fm) max = Math.Max(fm, max);   // optional shared ceiling
        if (max - min < 1e-9) max = min + 1;
        _minY = min; _maxY = max;
        _hasData = true;

        // horizontal gridlines at 25/50/75%
        var gridPen = Theme.GridPen;
        for (int g = 1; g <= 3; g++)
        {
            double y = h * g / 4.0;
            dc.DrawLine(gridPen, new Point(1, y), new Point(w - 1, y));
        }

        // vertical greyed-blue lines every 10 seconds of plotted time (r16 global-b):
        // 1 sample = 1 second, so slot k sits at w·k/(cap−1) for every 10th second.
        if (cap >= 20)
        {
            for (int k = 10; k < cap; k += 10)
            {
                double gx = w * k / (double)(cap - 1);
                if (gx > 1 && gx < w - 1) dc.DrawLine(Theme.TimeGridPen, new Point(gx, 1), new Point(gx, h - 1));
            }
        }

        foreach (var s in _series)
        {
            var pts = s.Samples;
            int start = Math.Max(0, pts.Count - cap);      // same clip as the scale
            int m = pts.Count - start;
            if (m < 2) continue;

            // the newest sample sits at x = w (left-aligned while young, full width
            // once history is complete)
            double offset = w * (cap - m) / (double)(cap - 1);
            if (offset < 0) offset = 0;

            var pen = PenFor(s.Color);
            var geo = new StreamGeometry();
            using (var gc = geo.Open())
            {
                bool open = false;
                for (int j = 0; j < m; j++)
                {
                    double v = pts[start + j];
                    if (!double.IsFinite(v)) { open = false; continue; }   // gap: break the line
                    double x = offset + w * j / (cap - 1);
                    if (x > w) x = w;
                    double y = h - h * ((v - min) / (max - min));
                    var p = new Point(x, Math.Clamp(y, 0, h));
                    if (!open) { gc.BeginFigure(p, false, false); open = true; }
                    else gc.LineTo(p, true, true);
                }
            }
            geo.Freeze();
            dc.DrawGeometry(null, pen, geo);
        }

        // Maximum of the VISIBLE plotted points, top-right inside the graph
        // (r26 global): white for legibility; the bottom-right min label is gone —
        // these graphs always start at 0, so the floor is already known.
        var fmt = LegendFormat;
        if (fmt != null && _hasData)
            DrawLabel(dc, fmt(max), w - 4, 1, HorizontalAlignment.Right, Theme.White);
    }

    /// <summary>Optional legend formatter (e.g. v => Fmt.Rate(v)).</summary>
    public Func<double, string>? LegendFormat { get; set; }

    /// <summary>
    /// Font size for the max-value label. Matches the gadget body text — the same
    /// Segoe UI face and Theme.Body size as the "Memory" header in CpuMeter — so the
    /// number no longer stands out in a different font/size (r37).
    /// </summary>
    public const double LabelFontSize = Theme.Body;

    private void DrawLabel(DrawingContext dc, string text, double x, double y, HorizontalAlignment align, Brush brush)
    {
        var ft = new FormattedText(
            text,
            System.Globalization.CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            new Typeface(Theme.Ui, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
            LabelFontSize, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        double tx = align == HorizontalAlignment.Right ? x - ft.Width : x;
        dc.DrawText(ft, new Point(Math.Max(1, tx), y));
    }

    /// <summary>Value at the vertical position of a point (for tooltips), or null.</summary>
    public double? ValueAt(double localY)
    {
        if (!_hasData) return null;
        double frac = 1 - localY / ActualHeight;
        return _minY + frac * (_maxY - _minY);
    }
}

