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

        int cap = Capacity > 0 ? Math.Max(Capacity, n) : n;
        if (cap < 2) cap = 2;
        double x0 = e.GetPosition(this).X;
        double offset = ActualWidth * (cap - n) / (cap - 1.0);
        if (offset < 0) offset = 0;
        int i = (int)Math.Round((x0 - offset) * (cap - 1) / ActualWidth);
        if (i < 0) i = 0;
        if (i >= n) i = n - 1;

        var sb = new System.Text.StringBuilder();
        var fmt = LegendFormat;
        foreach (var ser in s)
        {
            int k = Math.Min(i, ser.Samples.Count - 1);
            if (k < 0) continue;
            if (sb.Length > 0) sb.AppendLine();
            string v = fmt != null ? fmt(ser.Samples[k]) : ser.Samples[k].ToString("0.##");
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
        double min = double.MaxValue, max = double.MinValue;
        int n = 0;
        foreach (var s in _series)
        {
            if (s.Samples.Count > n) n = s.Samples.Count;
            foreach (var v in s.Samples)
            {
                if (v < min) min = v;
                if (v > max) max = v;
            }
        }
        if (min == double.MaxValue) { min = 0; max = 1; }
        if (FixedMax is double fm)
        {
            // a fixed ceiling means a SHARED scale (aggregate ↔ per-interface graphs):
            // the floor drops to 0 so identical values sit at identical heights everywhere
            max = Math.Max(fm, max);
            min = Math.Min(0, min);
        }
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

        // time-proportional horizontal mapping: capacity samples span the full width
        int cap = Capacity > 0 ? Math.Max(Capacity, n) : n;
        if (cap < 2) cap = 2;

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
            if (pts.Count < 2) continue;

            // the newest sample sits at x = w * count/cap (left-aligned while young,
            // full width once history is complete)
            double offset = w * (cap - pts.Count) / (double)(cap - 1);
            if (offset < 0) offset = 0;

            var pen = new Pen(new SolidColorBrush(s.Color), 1.2);
            pen.Freeze();
            var geo = new StreamGeometry();
            using (var gc = geo.Open())
            {
                for (int i = 0; i < pts.Count; i++)
                {
                    double x = offset + w * i / (cap - 1);
                    if (x > w) x = w;
                    double y = h - h * ((pts[i] - min) / (max - min));
                    var p = new Point(x, Math.Clamp(y, 0, h));
                    if (i == 0) gc.BeginFigure(p, false, false);
                    else gc.LineTo(p, true, true);
                }
            }
            geo.Freeze();
            dc.DrawGeometry(null, pen, geo);
        }

        // min/max legend on the right edge (like the originals' axis labels)
        var fmt = LegendFormat;
        if (fmt != null && _hasData)
        {
            DrawLabel(dc, fmt(max), w - 4, 1, HorizontalAlignment.Right);
            DrawLabel(dc, fmt(min), w - 4, h - 13, HorizontalAlignment.Right);
        }
    }

    /// <summary>Optional legend formatter (e.g. v => Fmt.Rate(v)).</summary>
    public Func<double, string>? LegendFormat { get; set; }

    private void DrawLabel(DrawingContext dc, string text, double x, double y, HorizontalAlignment align)
    {
        var ft = new FormattedText(
            text,
            System.Globalization.CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            new Typeface(Theme.Mono, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
            9, Theme.Muted, VisualTreeHelper.GetDpi(this).PixelsPerDip);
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

