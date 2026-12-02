using System.Windows;
using System.Windows.Media;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Crisp vector icons drawn in code (no font emojis — those rendered near-black on the
/// dark panel). Used BOTH as the gadget header icon (top-left) and as Window.Icon, so the
/// same glyph shows on the taskbar button. 128-unit base geometry, scales without blur.
/// </summary>
public static class Icons
{
    private static SolidColorBrush B(string hex)
    {
        var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        b.Freeze();
        return b;
    }

    private static Pen P(string hex, double thickness)
    {
        var p = new Pen(B(hex), thickness);
        p.Freeze();
        return p;
    }

    private static Geometry G(string path)
    {
        var g = Geometry.Parse(path);
        g.Freeze();
        return g;
    }

    private static DrawingImage Make(params Drawing[] drawings)
    {
        var dg = new DrawingGroup();
        foreach (var d in drawings) dg.Children.Add(d);
        dg.Freeze();
        var img = new DrawingImage(dg);
        img.Freeze();
        return img;
    }

    // ── CPU: teal chip with pins + lighter die ────────────────────────────────
    public static readonly ImageSource Cpu = Make(
        new GeometryDrawing(B("#2ea043"), P("#1a7f37", 2),
            G("M34,34 H94 V94 H34 Z")),                                    // body
        new GeometryDrawing(B("#0d2818"), null,
            G("M46,46 H82 V82 H46 Z")),                                    // inner die
        new GeometryDrawing(null, P("#7ee787", 6),
            G("M46,20 V34 M64,20 V34 M82,20 V34 M46,94 V108 M64,94 V108 M82,94 V108" +
              " M20,46 H34 M20,64 H34 M20,82 H34 M94,46 H108 M94,64 H108 M94,82 H108")));

    // ── Drives: silver disk platter + green activity LED ─────────────────────
    public static readonly ImageSource Drive = Make(
        new GeometryDrawing(B("#6e7681"), P("#adbac7", 3),
            G("M22,38 H106 V90 H22 Z")),                                   // enclosure
        new GeometryDrawing(B("#cdd9e5"), null,
            new EllipseGeometry(new Point(64, 64), 20, 20)),               // platter
        new GeometryDrawing(B("#545d68"), null,
            new EllipseGeometry(new Point(64, 64), 7, 7)),                 // hub
        new GeometryDrawing(B("#3fb950"), null,
            new EllipseGeometry(new Point(96, 80), 6, 6)));                // LED

    // ── Network: blue globe with meridians + up/down arrows ─────────────────
    public static readonly ImageSource Network = Make(
        new GeometryDrawing(B("#1f6feb"), P("#79c0ff", 3),
            new EllipseGeometry(new Point(58, 64), 36, 36)),               // globe
        new GeometryDrawing(null, P("#cce4ff", 3),
            G("M22,64 H94 M58,28 C40,44 40,84 58,100 M58,28 C76,44 76,84 58,100")),
        new GeometryDrawing(B("#3fb950"), null, G("M104,40 L118,58 L90,58 Z")),   // up
        new GeometryDrawing(B("#e3b341"), null, G("M104,88 L118,70 L90,70 Z")));  // down

    // ── Clock: white face, dark rim, blue hands ──────────────────────────────
    public static readonly ImageSource Clock = Make(
        new GeometryDrawing(B("#f0f6fc"), P("#adbac7", 5),
            new EllipseGeometry(new Point(64, 64), 40, 40)),
        new GeometryDrawing(null, P("#1f6feb", 6), G("M64,64 V38")),
        new GeometryDrawing(null, P("#1f6feb", 6), G("M64,64 H84")),
        new GeometryDrawing(B("#1f6feb"), null,
            new EllipseGeometry(new Point(64, 64), 5, 5)));
}
