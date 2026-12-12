using System.Windows;
using System.Windows.Media;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Shared "gadget" palette. Dark opaque panel, white bold titles, white labels,
/// light-blue values (Theme.Blue), green/yellow/red ramp for percent-of-load
/// values. Menus + options windows use the separate light palette (MenuStyle).
/// </summary>
public static class Theme
{
    public static Color Hex(string s) => (Color)ColorConverter.ConvertFromString(s);

    // Panel + borders
    public static readonly Brush BgBrush  = Frozen(Hex("#0d1117"));           // panel fill
    public static readonly Brush PanelBg   = Frozen(Hex("#0d1117"));          // OPAQUE — window opacity alone controls translucency
    public static readonly Brush Border    = Frozen(Hex("#46506e")); // thin blue-grey border
    public static readonly Brush TitleBar  = Frozen(Color.FromArgb(200, 20, 26, 38));

    // Text
    public static readonly Brush White     = Frozen(Hex("#ffffff"));   // titles (bold) + labels
    public static readonly Brush Fg        = Frozen(Hex("#e6e9ef"));
    public static readonly Brush Muted     = Frozen(Hex("#8a93a6"));   // de-emphasised text only
    public static readonly Brush TitleFg   = Frozen(Hex("#ffffff"));   // gadget title (white, bold)

    // Values / states
    public static readonly Brush Green     = Frozen(Hex("#bfffb2"));   // good values / reads / upload
    public static readonly Brush DeepGreen = Frozen(Hex("#158000"));   // green bars
    public static readonly Brush Yellow    = Frozen(Hex("#ffe14d"));   // writes / download / clock date line
    public static readonly Brush Amber     = Frozen(Hex("#ffb2b2"));   // (kept for compat)
    public static readonly Brush Red       = Frozen(Hex("#ff5a5a"));   // high usage % / down
    public static readonly Brush Orange    = Frozen(Hex("#e0a030"));
    public static readonly Brush Blue      = Frozen(Hex("#87cefa"));   // light blue — values (same as clock HH:MM)

    // Graph
    public static readonly Brush GraphBg   = Frozen(Color.FromArgb(255, 6, 8, 12));
    public static readonly Pen GridPen     = FrozenPen(Hex("#1c2130"));
    public static readonly Pen BorderPen   = FrozenPen(Hex("#46506e"));
    public static readonly Pen TimeGridPen = FrozenPen(Hex("#2f3e5c"));   // vertical 10-second slots (r16 global-b)

    /// <summary>Green → yellow → red ramp for a 0..1 usage fraction (percent-of-load values keep this).</summary>
    public static Brush Usage(double frac) =>
        frac < 0.6 ? Green : frac < 0.85 ? Yellow : Red;

    /// <summary>Cycled per-core bar colors (like the original CPU gadget rows).</summary>
    public static readonly Color[] CoreColors =
    {
        Hex("#46a0ff"), Hex("#158000"), Hex("#f0c846"), Hex("#e6783c"),
        Hex("#dc505a"), Hex("#b45adc"), Hex("#50c8c8"), Hex("#a0aab4"),
    };

    public static readonly FontFamily Ui = new("Segoe UI");
    public static readonly FontFamily Mono = new("Consolas, Courier New, monospace");

    /// <summary>Standard size for gadget body labels and values (#f round 4 — bigger, closer to the originals).</summary>
    public const double Body = 9;      // r31: homogeneous gadget body size for ALL gadgets (was 13)
    public const double Title = 12;    // r31: gadget header title + prominent right value (was 15 inline)
    public const double Time = 30;     // r31: clock HH:MM[:SS] digits (was 40) - sized to fit the 128 panel

    private static Brush Frozen(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }
    private static Pen FrozenPen(Color c) { var p = new Pen(new SolidColorBrush(c), 1); p.Freeze(); return p; }
    /// <summary>Frozen brush from a hex string — for palette arrays outside the theme (r16).</summary>
    public static Brush FrozenBrush(string hex) => Frozen(Hex(hex));
}

