using System.Windows;
using System.Windows.Media.Animation;

namespace HectorBravo.Gadgets.Core;

/// <summary>Flashes an element's opacity for a few seconds — used for change notifications
/// (a network link going up/down, a link-speed change, an address appearing/changing, r8-e).</summary>
public static class Blinker
{
    /// <summary>Fade the element between dim and full for `seconds`, then settle at full.</summary>
    public static void Flash(UIElement? el, double seconds = 5)
    {
        if (el == null) return;
        const double half = 0.36;                       // one dim↔bright half-cycle
        var da = new DoubleAnimation(0.22, 1.0, TimeSpan.FromSeconds(half))
        {
            AutoReverse = true,
            RepeatBehavior = new RepeatBehavior(seconds / (2 * half)),
            FillBehavior = FillBehavior.Stop,           // after finishing, revert to base opacity (1)
        };
        el.Opacity = 1.0;
        el.BeginAnimation(UIElement.OpacityProperty, da);
    }

    /// <summary>Fade the element between dim and full forever, until Stop() is called.
    /// Used for persistent change notifications that must keep flashing until acknowledged.</summary>
    public static void FlashForever(UIElement? el)
    {
        if (el == null) return;
        const double half = 0.36;                       // one dim↔bright half-cycle
        var da = new DoubleAnimation(0.22, 1.0, TimeSpan.FromSeconds(half))
        {
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,    // flash non-stop until Stop
            FillBehavior = FillBehavior.Stop,
        };
        el.Opacity = 1.0;
        el.BeginAnimation(UIElement.OpacityProperty, da);
    }

    /// <summary>Stop any flash on the element and settle it at full opacity.</summary>
    public static void Stop(UIElement? el)
    {
        if (el == null) return;
        el.BeginAnimation(UIElement.OpacityProperty, null);
        el.Opacity = 1.0;
    }
}
