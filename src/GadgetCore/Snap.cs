using System.Runtime.InteropServices;

namespace HectorBravo.Gadgets.Core;

/// <summary>Win32 helpers shared by the (generic) GadgetWindow — DllImport is not allowed on generic types.</summary>
internal static class Win32Drag
{
    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X; public int Y; }

    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern IntPtr SetCapture(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ReleaseCapture();
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out Snap.RECT r);

    public const uint SWP_NOSIZE = 0x0001, SWP_NOZORDER = 0x0004, SWP_NOACTIVATE = 0x0010;

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
}

/// <summary>
/// Magnet snap: a dragged gadget is pulled (with a small separation Gap) to monitor
/// edges, other gadgets' rects and other top-level windows' top edges — both live
/// during the drag and when it settles. Other gadgets publish their rect (device px)
/// to %TEMP%\RustGadgets\<name>.rect.
/// </summary>
public static class Snap
{
    /// <summary>Pull radius in device px: within this distance an edge "grabs" the window.</summary>
    private const int Threshold = 18;

    /// <summary>Separation kept between two gadgets / between a gadget and the screen edge.</summary>
    public const int Gap = 6;

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }

    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr hMon, ref MONITORINFO lpmi);

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    private const uint MONITOR_DEFAULTTONEAREST = 2;

    public static string Dir => System.IO.Path.Combine(Path.GetTempPath(), "RustGadgets");

    /// <summary>Publish our rect (device px) so other gadgets snap to us.</summary>
    public static void Publish(string name, IntPtr hwnd)
    {
        try
        {
            Directory.CreateDirectory(Dir);
            if (GetWindowRect(hwnd, out var r))
                File.WriteAllText(System.IO.Path.Combine(Dir, name + ".rect"),
                    $"{r.Left},{r.Top},{r.Right - r.Left},{r.Bottom - r.Top}");
        }
        catch { /* cosmetic */ }
    }

    /// <summary>
    /// Adjust a proposed window position (device px) so it snaps — with Gap separation —
    /// to monitor edges, other gadgets and other windows. Returns the adjusted (x, y).
    /// </summary>
    public static (int x, int y) Apply(IntPtr hwnd, int x, int y, string selfName)
    {
        if (!GetWindowRect(hwnd, out var r)) return (x, y);
        int w = r.Right - r.Left, h = r.Bottom - r.Top;

        var xs = new List<int>();
        var ys = new List<int>();

        // magnets are limited to the monitor the gadget is (will be) on — other monitors'
        // edges, gadgets and windows are ignored unless they span into this one (r5a)
        var mons = Monitors().ToList();
        if (mons.Count == 0) return (x, y);
        var mine = OwnMonitor(mons, x, y, w, h);

        // monitor work area (taskbar aware) — window stays INSIDE by Gap
        AddPair(xs, mine.rcWork.Left, mine.rcWork.Right, w);
        AddPair(ys, mine.rcWork.Top, mine.rcWork.Bottom, h);

        // other gadgets' rects ON THIS MONITOR (magnet on all four sides, with separation).
        // nearby only (r6b): a magnet applies only when the rects overlap on the
        // perpendicular axis — a far window must not grab the gadget across the screen
        foreach (var (l, t, ow, oh) in OtherRects(selfName))
        {
            if (!CenterIn(mine.rcMonitor, l + ow / 2, t + oh / 2)) continue;
            int oright = l + ow, obottom = t + oh;
            bool vOver = Math.Min(obottom, y + h) - Math.Max(t, y) > 16;   // side-to-side pairing
            bool hOver = Math.Min(oright, x + w) - Math.Max(l, x) > 16;    // top/bottom pairing
            if (vOver) { AddPair(xs, l - w - Gap, oright + Gap, 0); xs.Add(l); xs.Add(oright - w); }
            if (hOver) { AddPair(ys, t - h - Gap, obottom + Gap, 0); ys.Add(t); ys.Add(obottom - h); }
        }

        // other top-level windows: snap their edges with the same Gap (best effort — see Windows());
        // only those lying on this monitor, or spanning into it — and nearby only (r6b)
        foreach (var (l, t, ww, wh) in OtherWindows(hwnd, mine.rcMonitor))
        {
            int oright = l + ww, obottom = t + wh;
            bool vOver = Math.Min(obottom, y + h) - Math.Max(t, y) > 16;
            bool hOver = Math.Min(oright, x + w) - Math.Max(l, x) > 16;
            // only pair up when we would sit fully above/below or left/right — the classic "tile" feel
            if (vOver) { AddPair(xs, l - w - Gap, oright + Gap, 0); xs.Add(l); xs.Add(oright - w); }
            if (hOver) { AddPair(ys, t - h - Gap, obottom + Gap, 0); ys.Add(t); ys.Add(obottom - h); }
        }

        return (Nearest(x, xs), Nearest(y, ys));
    }

    /// <summary>
    /// Add both snap positions of an axis: window kept Gap px INSIDE [minEdge, maxEdge].
    /// extent = our size on that axis (0 for the already-offset gadget-pair positions).
    /// </summary>
    private static void AddPair(List<int> list, int minEdge, int maxEdge, int extent)
    {
        if (extent > 0)
        {
            list.Add(minEdge + Gap);                    // our near edge Gap inside the monitor
            list.Add(maxEdge - Gap - extent);           // our far edge Gap inside the monitor
        }
        else
        {
            list.Add(minEdge);
            list.Add(maxEdge);
        }
    }

    /// <summary>The monitor whose area overlaps the proposed rect the most.</summary>
    private static MONITORINFO OwnMonitor(List<MONITORINFO> mons, int x, int y, int w, int h)
    {
        MONITORINFO best = mons[0];
        long bestA = -1;
        foreach (var m in mons)
        {
            long iw = Math.Min(x + w, m.rcMonitor.Right) - Math.Max(x, m.rcMonitor.Left);
            long ih = Math.Min(y + h, m.rcMonitor.Bottom) - Math.Max(y, m.rcMonitor.Top);
            long a = iw > 0 && ih > 0 ? iw * ih : 0;
            if (a > bestA) { bestA = a; best = m; }
        }
        return best;
    }

    private static bool CenterIn(RECT r, int cx, int cy) =>
        cx >= r.Left && cx < r.Right && cy >= r.Top && cy < r.Bottom;

    private static IEnumerable<MONITORINFO> Monitors()
    {
        var list = new List<MONITORINFO>();
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr hMon, IntPtr hdc, ref RECT rc, IntPtr data) =>
        {
            var mi = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (GetMonitorInfo(hMon, ref mi)) list.Add(mi);
            return true;
        }, IntPtr.Zero);
        return list;
    }

    private delegate bool MonitorEnumProc(IntPtr hMon, IntPtr hdc, ref RECT lprc, IntPtr data);
    [DllImport("user32.dll")] private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

    private static IEnumerable<(int l, int t, int w, int h)> OtherRects(string selfName)
    {
        var found = new List<(int, int, int, int)>();
        if (!Directory.Exists(Dir)) return found;
        foreach (var file in Directory.GetFiles(Dir, "*.rect"))
        {
            var stem = System.IO.Path.GetFileNameWithoutExtension(file);
            if (stem == selfName) continue;
            try
            {
                if (DateTime.Now - File.GetLastWriteTime(file) > TimeSpan.FromSeconds(10)) continue; // stale
                var parts = File.ReadAllText(file).Split(',');
                if (parts.Length == 4 &&
                    int.TryParse(parts[0], out var l) && int.TryParse(parts[1], out var t) &&
                    int.TryParse(parts[2], out var w) && int.TryParse(parts[3], out var h))
                    found.Add((l, t, w, h));
            }
            catch { /* transient file race */ }
        }
        return found;
    }

    // ── other windows as snap partners ─────────────────────────────────────────
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
    [DllImport("dwmapi.dll")] private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT pv, int cb);
    [DllImport("dwmapi.dll")] private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out int pv, int cb);

    private static int GWL(IntPtr hWnd, int nIndex) =>
        IntPtr.Size == 8 ? (int)GetWindowLongPtr64(hWnd, nIndex) : GetWindowLong32(hWnd, nIndex);

    private const int GWL_STYLE = -16, GWL_EXSTYLE = -20;
    private const int WS_CHILD = 0x40000000, WS_VISIBLE = 10485760;
    private const int WS_EX_TOOLWINDOW = 0x00000080, WS_EX_NOACTIVATE = 0x08000000, WS_EX_LAYERED_TRANSPARENT_HIT = 0;
    private const int DWMWA_EXTENDED_FRAME_BOUNDS = 9, DWMWA_CLOAKED = 14;

    private static readonly HashSet<string> SkipClasses = new(StringComparer.Ordinal)
    {
        "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "Windows.UI.Core.CoreWindow",
        "NotifyIconOverflowWindow", "XamlExplorerHostIslandWindow", "EdgeWindow", "Chrome_WidgetWin_2",
    };

    [ThreadStatic] private static IntPtr _selfHwnd;
    [ThreadStatic] private static List<(int l, int t, int w, int h)>? _selfWins;

    /// <summary>Visible top-level windows on (or spanning into) the given monitor, excluding
    /// our own process, tool windows, cloaked and shell windows — real DWM bounds, snap magnets.</summary>
    private static IEnumerable<(int l, int t, int w, int h)> OtherWindows(IntPtr self, RECT monRect)
    {
        var list = new List<(int, int, int, int)>();
        _selfHwnd = self; _selfWins = list;
        try
        {
            int selfPid = Environment.ProcessId;
            EnumWindows((hWnd, _) =>
            {
                try
                {
                    if (hWnd == _selfHwnd || !IsWindowVisible(hWnd)) return true;

                    int style = GWL(hWnd, GWL_STYLE), ex = GWL(hWnd, GWL_EXSTYLE);
                    if ((style & (WS_CHILD | WS_VISIBLE)) != (WS_CHILD | WS_VISIBLE) && (style & WS_CHILD) != 0) return true;
                    if ((style & WS_CHILD) != 0) return true;
                    if ((ex & (WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE)) != 0) return true;

                    // skip our own process (the other gadgets already magnet via .rect files)
                    GetWindowThreadProcessId(hWnd, out int pid);
                    if (pid == selfPid) return true;

                    if (DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out int cloaked, sizeof(int)) == 0 && cloaked != 0) return true;

                    var cls = GetClass(hWnd);
                    if (cls.Length > 0 && SkipClasses.Contains(cls)) return true;

                    // real bounds (DWM excludes the invisible resize border); fall back to GetWindowRect
                    RECT rc;
                    if (DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out rc, Marshal.SizeOf<RECT>()) != 0 &&
                        !GetWindowRect(hWnd, out rc)) return true;

                    int w = rc.Right - rc.Left, h = rc.Bottom - rc.Top;
                    if (w < 80 || h < 60 || w > 7680 || h > 4320) return true;   // ignore slivers / full-screen wallpaper layers

                    // same-monitor rule (r5a): ignore windows that do not meaningfully overlap
                    // this monitor — a window spanning two monitors overlaps both and stays
                    long iw = Math.Min(rc.Right, monRect.Right) - Math.Max(rc.Left, monRect.Left);
                    long ih = Math.Min(rc.Bottom, monRect.Bottom) - Math.Max(rc.Top, monRect.Top);
                    long area = iw > 0 && ih > 0 ? iw * ih : 0;
                    long monArea = (long)(monRect.Right - monRect.Left) * (monRect.Bottom - monRect.Top);
                    if (area < monArea / 8) return true;

                    _selfWins!.Add((rc.Left, rc.Top, w, h));
                }
                catch { /* never break the drag */ }
                return true;
            }, IntPtr.Zero);
        }
        catch { /* best effort */ }
        var res = _selfWins ?? list;
        _selfWins = null;
        return res;
    }

    [DllImport("user32.dll")] private static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);
    private static string GetClass(IntPtr hWnd)
    {
        var sb = new System.Text.StringBuilder(64);
        return GetClassName(hWnd, sb, sb.Capacity) > 0 ? sb.ToString() : "";
    }

    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

    private static int Nearest(int v, List<int> targets)
    {
        int best = v, bestD = Threshold + 1;
        foreach (var t in targets)
        {
            int d = Math.Abs(v - t);
            if (d < bestD) { bestD = d; best = t; }
        }
        return best;
    }
}
