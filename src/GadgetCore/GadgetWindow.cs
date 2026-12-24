using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Base window for every gadget: borderless dark panel (opaque; translucency only
/// through Window.Opacity), never user-resizable — it consumes exactly the width and
/// height its content needs (fixed gadget width, auto height). Scale is a
/// LayoutTransform so changing it resizes the window. Drag anywhere with live magnet
/// snapping; the right-click menu opens instantly and every menu/submenu is light
/// (white background, black text) via MenuStyle. A flashing "update available" line
/// sits at the BOTTOM of the gadget body and applies the update on click.
/// </summary>
public class GadgetWindow<T> : Window where T : BaseSettings, new()
{
    /// <summary>Gadget width at 100% scale (DIP) — the Drives Meter reference width.</summary>
    public const double GadgetWidth = 135;   // r32: one desktop icon column (was 128 in r31, 236 before)

    protected readonly ConfigStore<T> Cfg;
    /// <summary>The shared config store (read by UpdateNotifier for the AutoUpdate flag).</summary>
    public ConfigStore<T> Config => Cfg;
    private readonly string _snapName;
    private readonly ScaleTransform _scale = new(1, 1);
    private readonly Border _panel;
    private readonly Grid _layout;
    private readonly TextBlock _updateLine;
    private readonly TextBlock _noAutoUpdateLine;   // r65d: "Auto update disabled" below build stamp
    private TextBlock _checkBtn = null!;
    private readonly UpdateFlasher _flasher;

    // footer-line state (r6d): build stamp ↔ flashing update notice ↔ transient status
    private enum UpdateMode { Build, Update, Status }
    private UpdateMode _mode = UpdateMode.Build;
    private string? _statusMsg;
    private DateTime _statusUntil;
    private bool _checking;

    /// <summary>Manual "check now" callback (wired by UpdateNotifier).</summary>
    public Func<Task>? OnManualCheck { get; set; }

    private DispatcherTimer? _statusExpiry;

    /// <summary>Shows a transient (8 s) muted message on the footer line (r6d).</summary>
    public void SetUpdateStatus(string msg)
    {
        _statusMsg = msg;
        _statusUntil = DateTime.Now.AddSeconds(8);
        RefreshUpdateLineVisibility();
        // r29 CPU: one-shot expiry instead of a 1 s polling timer — refresh once when the
        // message expires, then stop.
        _statusExpiry?.Stop();
        _statusExpiry = new DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
        _statusExpiry.Tick += (_, _) =>
        {
            _statusExpiry?.Stop();
            _statusExpiry = null;
            RefreshUpdateLineVisibility();
        };
        _statusExpiry.Start();
    }

    /// <summary>Set by the gadget to open its Options window from the menu.</summary>
    public Action? OpenOptions { get; set; }

    private Window? _optionsWin;

    /// <summary>
    /// Single-instance helper for a gadget's Options window (r41 global): while one is open,
    /// further clicks on the menu/right-click entry simply raise it instead of stacking a
    /// new window on top.
    /// </summary>
    protected void ShowOptionsOnce(Func<Window> factory)
    {
        if (_optionsWin != null)
        {
            try { _optionsWin.Activate(); } catch { /* window vanished mid-click */ }
            return;
        }
        var w = factory();
        _optionsWin = w;
        w.Closed += (_, _) => _optionsWin = null;
        w.Show();
    }

    /// <summary>Optional update-line text (null/empty hides the bottom line).</summary>
    public Func<string?> UpdateLineProvider { get; set; } = () => null;

    /// <summary>Invoked when the user clicks the flashing update line.</summary>
    public Action? OnUpdateClick { get; set; }

    // ── r57: system tray (replaces the taskbar button for every gadget) ──
    // Raw Shell_NotifyIconW instead of WinForms NotifyIcon: the WinForms one silently
    // failed to register inside this app (it ignores the Shell return value), while Shell
    // returns BOOL here and the callback lands on the gadget window's own WndProc, so no
    // hidden helper window is needed. Double-click toggles show/hide; right-click shows a
    // small menu (Show/Hide, Close). Icon = the gadget's own Window.Icon; tooltip = Title.
    // P/Invoke lives in TrayShell (this class is generic; DllImport can't be generic).
    private bool _trayAdded;
    private TrayShell.NID _nid;             // kept for NIM_DELETE
    private IntPtr _trayHicon;

    /// <summary>Register the tray icon once the HWND exists (Loaded). Falls back to the
    /// app icon when Window.Icon cannot be rasterized. On failure appends one line to
    /// %TEMP%\gadget_tray_debug.log (silent otherwise).</summary>
    private void InitTray()
    {
        System.IO.File.AppendAllText(
            System.IO.Path.Combine(System.IO.Path.GetTempPath(), "gadget_tray_debug.log"),
            $"TRAY-ENTER {GetType().Name} {DateTime.Now:HH:mm:ss}\n");
        if (_trayAdded) return;
        try
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;
            HwndSource.FromHwnd(hwnd)?.AddHook(TrayWndProc);
            _trayHicon = ToTrayHicon(Icon);
            // Windows 11's tray manager keys every icon by GUID (WinForms' working NotifyIcon
            // always fills guidItem). Deterministic from the gadget name so the user's
            // show/hide preference in Settings persists across launches.
            _nid = new TrayShell.NID
            {
                cbSize = (uint)Marshal.SizeOf<TrayShell.NID>(),
                hWnd = hwnd,
                uID = 1,
                uFlags = TrayShell.NIF_MESSAGE | TrayShell.NIF_ICON | TrayShell.NIF_TIP,
                uCallbackMessage = TrayShell.WM_TRAYICON,
                hIcon = _trayHicon,
                szTip = string.IsNullOrEmpty(Title) ? GetType().Name : Title,
                // r58: classic v0 form — probe-proved that uVersion=4 + guidItem + hIconV2
                // is SILENTLY DROPPED on this Win11 build (Shell_NotifyIconW returns TRUE,
                // no NotifyIconSettings entry, no icon). v0 registers reliably; the only
                // loss is the per-GUID persistence key (the tray keys by exe path instead).
            };
            _trayAdded = TrayShell.Shell_NotifyIconW(TrayShell.NIM_ADD, ref _nid);
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "gadget_tray_debug.log"),
                $"TRAY-RESULT {GetType().Name} added={_trayAdded} hwnd={hwnd} icon={_trayHicon} gle={System.Runtime.InteropServices.Marshal.GetLastWin32Error()} {DateTime.Now:HH:mm:ss}\n");
            if (!_trayAdded)
                System.IO.File.AppendAllText(
                    System.IO.Path.Combine(System.IO.Path.GetTempPath(), "gadget_tray_debug.log"),
                    $"TRAY-ADD-FAIL {GetType().Name} gle={System.Runtime.InteropServices.Marshal.GetLastWin32Error()} cb={_nid.cbSize} icon={_trayHicon} {DateTime.Now:HH:mm:ss}\n");
        }
        catch (Exception ex) { System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "gadget_tray_debug.log"),
                $"TRAY-EX {GetType().Name} {ex.GetType().Name}: {ex.Message} {DateTime.Now:HH:mm:ss}\n"); /* tray is an affordance; never take the gadget down */ }
    }

    /// <summary>Stable tray-icon GUID derived from the gadget's snap name (MD5 → Guid), so
    /// Windows' per-icon "show in tray" setting follows the same gadget across launches.</summary>
    private Guid GadgetGuid()
    {
        var hash = System.Security.Cryptography.MD5.HashData(
            System.Text.Encoding.UTF8.GetBytes("hector-gadgets:" + _snapName));
        return new Guid(hash);
    }
    private IntPtr TrayWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == TrayShell.WM_TRAYICON && wParam.ToInt32() == 1)
        {
            int ev = lParam.ToInt32() & 0xFFFF;   // low word = mouse event; high word carries shell flags
            if (ev == TrayShell.WM_LBUTTONDBLCLK) ToggleVisible();
            else if (ev == TrayShell.WM_RBUTTONUP) ShowTrayMenu();
            handled = true;
        }
        return IntPtr.Zero;
    }

    private void ToggleVisible()
    {
        if (IsVisible) Hide();
        else { Show(); Activate(); }
    }

    private void ShowTrayMenu()
    {
        var cm = new ContextMenu();
        var miClose = new MenuItem { Header = "Close" };
        miClose.Click += (_, _) => Close();
        cm.Items.Add(miClose);

        // r65e: WPF's StaysOpen=false relies on Mouse.Capture(popupRoot, SubTree) to detect
        // outside clicks, but capture only works when the popup's HWND is activated. Our
        // gadget window is hidden (tray mode), so the popup never activates and outside
        // clicks are invisible. Fix: temporarily show the window off-screen so it has a
        // valid, activatable HWND, then hide it when the menu closes.
        bool wasVisible = IsVisible;
        if (!wasVisible)
        {
            // Move off-screen, show without taskbar presence, then bring to foreground
            // so the popup can capture mouse events.
            var savedLeft = Left; var savedTop = Top;
            Left = -32000; Top = -32000;
            Show();
            Activate();   // ensures the HWND is activated → popup capture works
            Closed += (_, _) => { };  // no-op guard

            cm.Closed += (_, _) =>
            {
                Hide();
                Left = savedLeft; Top = savedTop;
            };
        }
        else
        {
            Activate();
        }

        cm.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
        cm.IsOpen = true;
    }

    /// <summary>Window.Icon (BitmapSource) → PNG → GDI HICON (kept until OnClosed; the
    /// SystemIcons.Application fallback handle is shell-owned and must not be destroyed).</summary>
    private static IntPtr ToTrayHicon(ImageSource? src)
    {
        if (src is System.Windows.Media.Imaging.BitmapSource bs)
        {
            try
            {
                var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
                enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bs));
                using var ms = new System.IO.MemoryStream();
                enc.Save(ms);
                ms.Position = 0;
                using var bmp = new System.Drawing.Bitmap(ms);
                return bmp.GetHicon();
            }
            catch { /* fall through */ }
        }
        return System.Drawing.SystemIcons.Application.Handle;
    }

    protected override void OnClosed(EventArgs e)
    {
        if (_trayAdded) { try { TrayShell.Shell_NotifyIconW(TrayShell.NIM_DELETE, ref _nid); } catch { } _trayAdded = false; }
        base.OnClosed(e);
    }


    protected GadgetWindow(string snapName, ConfigStore<T> cfg)
    {
        Cfg = cfg;
        _snapName = snapName;
        var s = cfg.Data;

        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;                 // gadgets are never user-resizable
        // r29 CPU: NO AllowsTransparency — per-pixel transparency forces WPF into
        // SOFTWARE rendering (every tick re-rasterizes the whole window on the CPU).
        // Windows 11 DWM rounds top-level window corners on its own, and Window.Opacity
        // still fades the window via layered alpha (GPU-composited).
        ShowInTaskbar = false;                            // r57: systray icon instead of a taskbar button (InitTray)
        Background = Theme.PanelBg;                      // opaque panel color (was Transparent for per-pixel alpha)
        SizeToContent = SizeToContent.WidthAndHeight;     // exactly the space content needs
        Topmost = s.AlwaysOnTop;
        Opacity = Math.Clamp(s.Opacity, 0.2, 1.0);
        Loaded += (_, _) => InitTray();                   // r57: tray icon once Title/Icon are set by the gadget

        _panel = new Border
        {
            Background = Theme.PanelBg,                   // fully opaque (#0d1117)
            BorderBrush = Theme.Border,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            SnapsToDevicePixels = true,
        };

        _layout = new Grid { LayoutTransform = _scale, Width = GadgetWidth };
        _panel.Child = _layout;
        Content = _panel;

        // ── footer (r6d + r65d): build stamp line + optional "Auto update disabled" line below.
        //    ⟳ re-checks manually on demand. ──
        var footer = new Grid { Margin = new Thickness(3, 0, 3, 0) };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // ⟳ on the LEFT
        footer.ColumnDefinitions.Add(new ColumnDefinition());                              // text column
        footer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });         // build/update line
        footer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });         // no-auto-update line (r65d)

        _updateLine = new TextBlock
        {
            Foreground = Theme.Muted,
            FontSize = 9,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            Tag = "clickable",
        };
        _updateLine.MouseLeftButtonUp += (_, e) =>
        {
            e.Handled = true;
            if (_mode == UpdateMode.Update) OnUpdateClick?.Invoke();
        };
        Grid.SetColumn(_updateLine, 1); Grid.SetRow(_updateLine, 0); footer.Children.Add(_updateLine);

        // r65d: "Auto update disabled" — separate line BELOW the build stamp, blue + flashing.
        _noAutoUpdateLine = new TextBlock
        {
            Foreground = Theme.Blue,
            FontSize = 9,
            FontWeight = FontWeights.Bold,
            VerticalAlignment = VerticalAlignment.Center,
            Text = "Auto update disabled",
            Visibility = Visibility.Collapsed,   // shown only when --no-auto-update is active
        };
        Grid.SetColumn(_noAutoUpdateLine, 1); Grid.SetRow(_noAutoUpdateLine, 1); footer.Children.Add(_noAutoUpdateLine);

        _checkBtn = new TextBlock
        {
            Text = "\u27F3",
            Foreground = Theme.Orange,
            FontSize = 10,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 6, 0),
            Cursor = Cursors.Hand,
            ToolTip = "Check for updates now",
            Tag = "clickable",
        };
        _checkBtn.MouseLeftButtonUp += async (_, e) =>
        {
            e.Handled = true;
            if (_checking || OnManualCheck == null) return;
            _checking = true; _checkBtn.Text = "\u2026";
            try { await OnManualCheck(); } catch { /* offline etc. */ }
            finally { _checking = false; _checkBtn.Text = "\u27F3"; RefreshUpdateLineVisibility(); }
        };
        Grid.SetColumn(_checkBtn, 0); Grid.SetRow(_checkBtn, 0); footer.Children.Add(_checkBtn);

        _layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });                 // gadget content
        _layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });                 // footer
        Grid.SetRow(footer, 1);
        _layout.Children.Add(footer);

        _flasher = new UpdateFlasher(_updateLine);

        if (s.X is double x && s.Y is double y)
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = x; Top = y;
            Loaded += (_, _) => EnsureOnScreen();
        }
        else
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        // verification/testing hook: GADGET_TEST_XY="x,y" (DIP) overrides the startup position
        var testXy = Environment.GetEnvironmentVariable("GADGET_TEST_XY");
        if (!string.IsNullOrWhiteSpace(testXy))
        {
            var parts = testXy.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && double.TryParse(parts[0], out double tx) && double.TryParse(parts[1], out double ty))
            {
                WindowStartupLocation = WindowStartupLocation.Manual;
                Left = tx; Top = ty;
            }
        }

        _scale.ScaleX = _scale.ScaleY = ScaleValue(s.Scale);

        MouseLeftButtonDown += OnMouseDown;
        ContextMenuOpening += OnContextMenuOpening;       // keyboard Menu key (mouse path = WndProc hook)
        LocationChanged += (_, _) => Snap.Publish(_snapName, new WindowInteropHelper(this).Handle);
        StateChanged += (_, _) => SetTimersPaused(WindowState == WindowState.Minimized);   // r29 CPU
        Closing += (_, _) => { SaveGeometry(); Application.Current.Shutdown(); };

        // r29 CPU: the footer used to be re-evaluated by a 1 s polling timer; it is now
        // event-driven — UpdateNotifier calls InvalidateUpdateLine() when an update appears,
        // SetUpdateStatus() schedules its own one-shot expiry, and we paint once here.
        RefreshUpdateLineVisibility();

        // republish our rect periodically so OTHER gadgets always see a fresh rect while we
        // sit still — without this their .rect goes stale (>10 s) and magnetism only starts
        // working again after this window moves (r7b). r29 CPU: 2 s -> 9 s (the staleness
        // cutoff in Snap.OtherRects is 10 s) — 4x fewer wake-ups + file writes per gadget.
        var pt = new DispatcherTimer { Interval = TimeSpan.FromSeconds(9) };
        pt.Tick += (_, _) => Snap.Publish(_snapName, new WindowInteropHelper(this).Handle);
        RegisterPausableTimer(pt);
        pt.Start();
    }

    // ── r29 CPU: pause gadget timers while the window is minimized ─────────────────
    private readonly List<DispatcherTimer> _pausableTimers = new();
    private bool _timersPaused;

    /// <summary>Register a timer that stops while the window is minimized (gadgets use this
    /// for their data timer). Paused timers restart automatically on restore.</summary>
    protected void RegisterPausableTimer(DispatcherTimer timer) => _pausableTimers.Add(timer);

    private void SetTimersPaused(bool paused)
    {
        if (_timersPaused == paused) return;
        _timersPaused = paused;
        foreach (var t in _pausableTimers)
        {
            if (paused) t.Stop(); else t.Start();
        }
    }

    /// <summary>Content host inside the scaled panel (gadgets add their root here).</summary>
    public Grid ContentHost => _layout;

    /// <summary>
    /// Override the shared <see cref="GadgetWidth"/> for ONE gadget (r31 — narrowing the
    /// layouts to match the originals, starting with CPU Usage). The default stays 236, so
    /// gadgets that never call this are unaffected. Must be called from the gadget ctor.
    /// </summary>
    protected void SetContentWidth(double w) => _layout.Width = w;

    /// <summary>The bottom update-line TextBlock (flashing) — managed by UpdateNotifier.</summary>
    public TextBlock UpdateLineText => _updateLine;

    private static double ScaleValue(double s) => s switch
    {
        >= 1.875 => 2.0,
        >= 1.375 => 1.5,
        >= 1.125 => 1.25,
        _ => 1.0,
    };

    /// <summary>Call after UpdateLineProvider may have changed (UpdateNotifier does).</summary>
    public void InvalidateUpdateLine() => RefreshUpdateLineVisibility();

    private void RefreshUpdateLineVisibility()
    {
        // r65d: show/hide the separate "Auto update disabled" line below the build stamp.
        _noAutoUpdateLine.Visibility = UpdateService.NoAutoUpdate ? Visibility.Visible : Visibility.Collapsed;

        string? txt = null;
        try { txt = UpdateLineProvider(); } catch { /* provider not ready */ }

        if (!string.IsNullOrEmpty(txt))
        {
            // update available → flashing light-blue, clickable (the current procedure).
            // Use the flasher's OWN brush: overwriting Foreground with Theme.Blue here on
            // every footer tick silently cancelled the animation (r10a — no blink seen).
            _mode = UpdateMode.Update;
            _updateLine.Text = txt;
            _updateLine.Foreground = _flasher.Brush;
            _updateLine.FontWeight = FontWeights.Bold;
            _updateLine.Cursor = Cursors.Hand;
            _updateLine.ToolTip = "Click to update";   // r37: hint moved from the banner text to a hover
            _flasher.Start();
        }
        else if (_statusMsg != null && DateTime.Now < _statusUntil)
        {
            // transient result of a manual check
            _mode = UpdateMode.Status;
            _updateLine.Text = _statusMsg;
            _updateLine.Foreground = Theme.Muted;
            _updateLine.FontWeight = FontWeights.Normal;
            _updateLine.Cursor = Cursors.Arrow;
            _updateLine.ToolTip = null;
            _flasher.Stop();
        }
        else
        {
            // idle: the build stamp
            _mode = UpdateMode.Build;
            _updateLine.Text = UpdateService.BuildStamp == DateTime.MinValue
            ? "build ?"                                  // stamp unavailable (never crash the UI)
            : $"build {UpdateService.BuildStamp:yyyyMMdd HH:mm}";
            _updateLine.Foreground = Theme.Muted;
            _updateLine.FontWeight = FontWeights.Normal;
            _updateLine.Cursor = Cursors.Arrow;
            _updateLine.ToolTip = null;
            _flasher.Stop();
        }
    }

    // ── drag anywhere with LIVE magnet snapping (WPF mouse capture) ───────────
    private bool _dragActive;
    private int _grabX, _grabY;      // cursor offset inside the window (device px)

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState != MouseButtonState.Pressed) return;
        if (IsClickable(e.OriginalSource as DependencyObject)) return;   // links/buttons get the press, not the drag (r6)

        var hwnd = new WindowInteropHelper(this).Handle;
        Win32Drag.GetCursorPos(out var pt);
        Win32Drag.GetWindowRect(hwnd, out var r);
        _grabX = pt.X - r.Left;
        _grabY = pt.Y - r.Top;

        _dragActive = true;
        Mouse.Capture(this, CaptureMode.SubTree);
    }

    /// <summary>True when the press originated on an element tagged "clickable"
    /// (Hyperlink runs included — they bubble as their parent TextBlock source).</summary>
    private static bool IsClickable(DependencyObject? d)
    {
        while (d != null)
        {
            if (d is FrameworkElement fe && (fe.Tag as string) == "clickable") return true;
            if (d is System.Windows.Documents.TextElement te) { d = te.Parent as DependencyObject; continue; }
            try { d = VisualTreeHelper.GetParent(d); } catch { d = null; }
        }
        return false;
    }

    /// <summary>While captured, mouse-move reaches us even outside the window.</summary>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_dragActive) return;
        if (e.LeftButton != MouseButtonState.Pressed) { FinishDrag(); return; }

        Win32Drag.GetCursorPos(out var pt);
        MoveDevice(pt.X - _grabX, pt.Y - _grabY);
    }



    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        if (_dragActive) FinishDrag();
    }

    private void FinishDrag()
    {
        if (!_dragActive) return;
        _dragActive = false;
        Mouse.Capture(null);

        var hwnd = new WindowInteropHelper(this).Handle;
        // settle: final snap + publish + persist position
        var px = PhysicalLeftTop(out _, out _);
        var (sx, sy) = Snap.Apply(hwnd, px.x, px.y, _snapName);
        if (sx != px.x || sy != px.y)
        {
            var (dx, dy) = DeviceToDip(sx - px.x, sy - px.y);
            Left += dx; Top += dy;
        }
        SaveGeometry();
        Snap.Publish(_snapName, hwnd);
    }

    /// <summary>Move the window so its top-left is at device-px (x,y), snapped live.</summary>
    private void MoveDevice(int xPx, int yPx)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var (sx, sy) = Snap.Apply(hwnd, xPx, yPx, _snapName);
        Win32Drag.SetWindowPos(hwnd, IntPtr.Zero, sx, sy, 0, 0,
            Win32Drag.SWP_NOSIZE | Win32Drag.SWP_NOZORDER | Win32Drag.SWP_NOACTIVATE);
    }

    // ── right-click common menu: opens straight from WM_RBUTTONDOWN — the WPF routed
    //    event may not fire until the mouse MOVES after the click (r5d) ─────────────
    private ContextMenu? _openMenu;

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        (PresentationSource.FromVisual(this) as HwndSource)?.AddHook(MenuHook);
    }

    private IntPtr MenuHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int WM_RBUTTONDOWN = 0x0204;
        if (msg == WM_RBUTTONDOWN && _openMenu?.IsOpen != true)
            Dispatcher.BeginInvoke(new Action(OpenMenu));
        return IntPtr.Zero;
    }

    private void OnContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        // the right-button hook already opened the menu (it also captured the mouse);
        // this handler only covers the keyboard Menu key
        if (_openMenu?.IsOpen != true) OpenMenu();
        e.Handled = true;
    }

    private void OpenMenu()
    {
        var menu = BuildMenu();
        // the instant-show fix (r7a) lives in MenuStyle.ContextMenuTemplate: the PART_Popup
        // of the ContextMenu template is created with PopupAnimation=None, so the default
        // Slide fade that the WS_EX_LAYERED gadget window fails to composite until the next
        // mouse pass is gone.
        menu.PlacementTarget = this;

        // exact cursor position (device px → screen DIP): PlacementMode.MousePoint would
        // use the last WPF-known mouse point, which can be stale on a stationary click
        Win32Drag.GetCursorPos(out var pt);
        var dip = PointFromScreen(new Point(pt.X, pt.Y));
        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.AbsolutePoint;
        menu.HorizontalOffset = Left + dip.X;
        menu.VerticalOffset = Top + dip.Y;

        _openMenu = menu;
        menu.Opened += (_, _) =>
        {
            // keep the menu INSIDE the nearest monitor (submenus near the right edge used
            // to flip to the left and vanish — r2#12): shift the whole popup if needed
            if (_openMenu == null) return;
            var src = PresentationSource.FromVisual(_openMenu) as HwndSource;
            if (src?.CompositionTarget == null) return;
            var rect = new System.Windows.Int32Rect(
                (int)_openMenu.HorizontalOffset, (int)_openMenu.VerticalOffset,
                (int)_openMenu.ActualWidth, (int)_openMenu.ActualHeight);
            var sw = System.Windows.SystemParameters.VirtualScreenLeft;
            var sh = System.Windows.SystemParameters.VirtualScreenTop;
            var fixX = 0.0; var fixY = 0.0;
            if (rect.X + rect.Width > sw + System.Windows.SystemParameters.VirtualScreenWidth)
                fixX = sw + System.Windows.SystemParameters.VirtualScreenWidth - (rect.X + rect.Width) - 4;
            if (rect.Y + rect.Height > sh + System.Windows.SystemParameters.VirtualScreenHeight)
                fixY = sh + System.Windows.SystemParameters.VirtualScreenHeight - (rect.Y + rect.Height) - 4;
            if (fixX != 0 || fixY != 0)
            {
                _openMenu.HorizontalOffset += fixX;
                _openMenu.VerticalOffset += fixY;
            }
        };
        menu.Closed += (_, _) => { if (_openMenu == menu) _openMenu = null; };

        // THE fix for "menu only appears after I jiggle the mouse": this window is
        // WS_EX_LAYERED (AllowsTransparency) and WPF popups with an animation are not
        // shown by the layered-window compositor until the next mouse pass (r6a).
        // ContextMenu has no PopupAnimation property — the app-wide implicit Popup style
        // in MenuStyle.Apply sets PopupAnimation=None on the template's PART_Popup.

        menu.IsOpen = true;                           // shown on this very event — no delay
    }

    private ContextMenu BuildMenu()
    {
        var s = Cfg.Data;
        // light styling comes from the app-wide MenuStyle resources (white bg, black text)
        var menu = new ContextMenu();

        var top = CheckItem("Always on top", s.AlwaysOnTop);
        top.Click += (_, _) =>
        {
            s.AlwaysOnTop = !s.AlwaysOnTop;
            Topmost = s.AlwaysOnTop;
            Cfg.Save();                               // saved immediately
        };
        menu.Items.Add(top);

        var autoUpd = CheckItem("Auto-update", s.AutoUpdate);
        autoUpd.Click += (_, _) =>
        {
            s.AutoUpdate = !s.AutoUpdate;
            Cfg.Save();
        };
        menu.Items.Add(autoUpd);

        var scale = SubMenu("Scale");
        foreach (var sc in new[] { 1.0, 1.25, 1.5, 2.0 })
        {
            double captured = sc;
            var mi = CheckItem($"{(int)(captured * 100)}%", Math.Abs(s.Scale - captured) < 0.01);
            mi.Click += (_, _) =>
            {
                s.Scale = captured;
                _scale.ScaleX = _scale.ScaleY = captured;   // LayoutTransform → window resizes
                Cfg.Save();
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    EnsureOnScreen();
                    var px = PhysicalLeftTop(out _, out _);
                    var (sx, sy) = Snap.Apply(new WindowInteropHelper(this).Handle, px.x, px.y, _snapName);
                    if (sx != px.x || sy != px.y)
                    {
                        var (dx, dy) = DeviceToDip(sx - px.x, sy - px.y);
                        Left += dx; Top += dy;
                    }
                    SaveGeometry();
                }), DispatcherPriority.Loaded);
            };
            scale.Items.Add(mi);
        }
        menu.Items.Add(scale);

        var opac = SubMenu("Opacity");
        foreach (var op in new[] { 0.2, 0.4, 0.6, 0.8, 1.0 })
        {
            double captured = op;
            var mi = CheckItem($"{(int)(captured * 100)}%", Math.Abs(s.Opacity - op) < 0.01);
            mi.Click += (_, _) =>
            {
                s.Opacity = captured;
                Opacity = captured;                   // panel is opaque → true 100% at 1.0
                Cfg.Save();

                // re-arm snapping after the opacity change (#4c): republish our rect and
                // settle against neighbours once the new layered window is composited.
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    var hwnd = new WindowInteropHelper(this).Handle;
                    var px = PhysicalLeftTop(out _, out _);
                    var (sx, sy) = Snap.Apply(hwnd, px.x, px.y, _snapName);
                    if (sx != px.x || sy != px.y)
                    {
                        var (dx, dy) = DeviceToDip(sx - px.x, sy - px.y);
                        Left += dx; Top += dy;
                    }
                    Snap.Publish(_snapName, hwnd);
                    SaveGeometry();
                }), DispatcherPriority.Background);
            };
            opac.Items.Add(mi);
        }
        menu.Items.Add(opac);

        menu.Items.Add(new Separator());

        var opts = Item("Options…");
        opts.IsEnabled = OpenOptions != null;   // grayed out when the gadget has no options window (e.g. Etihad)
        opts.Click += (_, _) => { OpenOptions?.Invoke(); };
        menu.Items.Add(opts);

        var exit = Item("Exit");
        exit.Click += (_, _) => { SaveGeometry(); Close(); };
        menu.Items.Add(exit);

        return menu;
    }

    private static MenuItem Item(string text) => new() { Header = text };

    private static MenuItem CheckItem(string text, bool isChecked) => new()
    {
        Header = text,
        IsCheckable = true,
        IsChecked = isChecked,
    };

    private static MenuItem SubMenu(string text) => new() { Header = text };

    // ── geometry helpers (device px vs DIP) ───────────────────────────────────
    private (int x, int y, int w, int h) PhysicalLeftTop(out int wPx, out int hPx)
    {
        var src = PresentationSource.FromVisual(this);
        double sx = 1, sy = 1;
        if (src?.CompositionTarget != null)
        {
            sx = src.CompositionTarget.TransformToDevice.M11;
            sy = src.CompositionTarget.TransformToDevice.M22;
        }
        wPx = (int)(ActualWidth * sx); hPx = (int)(ActualHeight * sy);
        return ((int)(Left * sx), (int)(Top * sy), wPx, hPx);
    }

    private (double dx, double dy) DeviceToDip(int dxPx, int dyPx)
    {
        var src = PresentationSource.FromVisual(this);
        if (src?.CompositionTarget == null) return (dxPx, dyPx);
        var m = src.CompositionTarget.TransformFromDevice;
        return (dxPx * m.M11, dyPx * m.M22);
    }

    private void EnsureOnScreen()
    {
        var area = SystemParameters.WorkArea;
        if (Left < area.Left - ActualWidth / 2 || Left > area.Right - ActualWidth / 2 ||
            Top < area.Top - ActualHeight / 2 || Top > area.Bottom - ActualHeight / 2)
        {
            Left = Math.Clamp(Left, area.Left, Math.Max(area.Left, area.Right - ActualWidth));
            Top = Math.Clamp(Top, area.Top, Math.Max(area.Top, area.Bottom - ActualHeight));
        }
    }

    /// <summary>Persist the window position (size is derived from content — never stored).</summary>
    public void SaveGeometry()
    {
        var s = Cfg.Data;
        if (WindowState == WindowState.Normal && ActualWidth > 0)
        {
            s.X = Left; s.Y = Top;
        }
        Cfg.Save();
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        Snap.Publish(_snapName, new WindowInteropHelper(this).Handle);
    }
}

/// <summary>Win32 tray plumbing for GadgetWindow (kept out of the generic class because
/// DllImport members cannot live in a generic type).</summary>
internal static class TrayShell
{
    public const uint WM_TRAYICON = 0x0450;                 // WM_APP + 80
    public const uint NIM_ADD = 0x00, NIM_DELETE = 0x02;
    public const uint NIF_MESSAGE = 0x01, NIF_ICON = 0x02, NIF_TIP = 0x04;
    public const uint WM_LBUTTONDBLCLK = 0x0203, WM_RBUTTONUP = 0x0204;

    // Default packing (NOT Pack=1): on x64 Windows 11 REJECTS NIM_ADD for the pack(1)
    // layout (probe-verified: pack8 => icon appears, pack1 => silent FALSE, gle=0).
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct NID
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uID;
        public uint uFlags;
        public uint uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
        public uint dwState;
        public uint dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string szInfo;
        public uint uVersion;                 // 4 → Vista+ (struct incl. guidItem + hIcon)
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string szInfoTitle;
        public uint dwInfoFlags;
        public Guid guidItem;
        public IntPtr hIconV2;                // Vista+ replacement of hIcon
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool Shell_NotifyIconW(uint msg, ref NID nid);

    [DllImport("user32.dll")]
    public static extern bool GetCursorPos(out POINT pt);

    [DllImport("user32.dll")]
    public static extern uint GetDpiForWindow(IntPtr hwnd);
}

