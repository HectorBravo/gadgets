using System.Windows;
using System.Windows.Media;

namespace HectorBravo.Gadgets.Core;

/// <summary>Simple horizontal usage bar drawn in OnRender (dark track + colored fill).</summary>
public class UsageBar : FrameworkElement
{
    private double _fraction;

    /// <summary>Fraction 0..1 — setting it repaints immediately (plain fields never invalidated).</summary>
    public double Fraction
    {
        get => _fraction;
        set
        {
            if (Math.Abs(_fraction - value) < 1e-9) return;
            _fraction = value;
            InvalidateVisual();
        }
    }

    public Color Color { get; set; } = Theme.Hex("#158000");

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        if (w <= 1 || h <= 1) return;
        dc.DrawRectangle(new SolidColorBrush(Theme.Hex("#20242e")), null, new Rect(0, 0, w, h));
        double fw = Math.Clamp(Fraction, 0, 1) * w;
        if (fw > 0.5) dc.DrawRectangle(new SolidColorBrush(Color), null, new Rect(0, 0, fw, h));
    }
}
