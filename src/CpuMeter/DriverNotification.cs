using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.CpuMeter;

/// <summary>Small one-time notification window (r21): appears the first time the
/// GadgetPerf true-clock driver is found missing/inactive, next to the CpuMeter
/// gadget, and auto-dismisses after 20 s. Offers the same elevated fix as clicking
/// the guidance line. Never shown again while the problem persists in one session,
/// and never at all once the driver is live.</summary>
internal static class DriverNotification
{
    private static Window? _open;

    public static void Show(Window owner, DriverStatus status, bool testSigning, string? installer)
    {
        if (_open != null) return;   // one at a time

        string title = status == DriverStatus.NotInstalled
            ? "True per-core clocks: driver missing"
            : testSigning
                ? "True per-core clocks: reboot required"
                : "True per-core clocks: test signing off";
        string body = status == DriverStatus.NotInstalled
            ? "The GadgetPerf kernel driver (APERF/MPERF counters — the CoreTemp method) is not installed.\n\n" +
              "Click INSTALL to run the elevated installer (builds, signs and registers the driver), " +
              "then reboot. Until then the gadget uses its clock estimate."
            : testSigning
                ? "The driver is registered and test signing is ON, but it only loads at boot.\n\n" +
                  "Reboot the computer — true per-core clocks activate automatically afterwards."
                : "The driver is installed but Windows test signing is OFF, so it cannot load.\n\n" +
                  "Click ENABLE to turn test signing on (admin), then reboot.";

        // ── mutable state declared FIRST so the button lambdas can capture it ──
        Window? win = null;
        DispatcherTimer? timer = null;

        void Close()
        {
            timer?.Stop();
            _open = null;
            win?.Close();
        }

        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 14,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White,
            TextWrapping = TextWrapping.Wrap,
        });
        panel.Children.Add(new TextBlock
        {
            Text = body,
            FontSize = 12,
            Foreground = Brushes.LightGray,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 6, 0, 10),
            MaxWidth = 340,
        });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        if (status == DriverStatus.NotInstalled && installer != null)
        {
            var install = new Button
            {
                Content = "INSTALL",
                Padding = new Thickness(12, 4, 12, 4),
                Margin = new Thickness(0, 0, 8, 0),
            };
            install.Click += (_, _) =>
            {
                DriverStatusChecker.RunElevated("powershell.exe",
                    $"-NoProfile -ExecutionPolicy Bypass -File \"{installer}\"");
                Close();
            };
            buttons.Children.Add(install);
        }
        else if (status == DriverStatus.InstalledInactive && !testSigning)
        {
            var enable = new Button
            {
                Content = "ENABLE",
                Padding = new Thickness(12, 4, 12, 4),
                Margin = new Thickness(0, 0, 8, 0),
            };
            enable.Click += (_, _) =>
            {
                DriverStatusChecker.RunElevated("bcdedit.exe", "/set testsigning on");
                Close();
            };
            buttons.Children.Add(enable);
        }
        var dismiss = new Button
        {
            Content = "Dismiss",
            Padding = new Thickness(12, 4, 12, 4),
        };
        dismiss.Click += (_, _) => Close();
        buttons.Children.Add(dismiss);
        panel.Children.Add(buttons);

        win = new Window
        {
            Title = "GadgetPerf",
            Width = 380,
            SizeToContent = SizeToContent.Height,
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = newBrush("#1e1e1e"),
            Topmost = true,
            ShowInTaskbar = false,
            Owner = owner,
            Content = panel,
        };

        // position: just below the gadget, clamped on-screen
        win.Left = Math.Clamp(owner.Left, 8, Math.Max(8, SystemParameters.VirtualScreenWidth - win.Width - 8));
        win.Top = Math.Clamp(owner.Top + owner.Height + 8, 8, Math.Max(8, SystemParameters.VirtualScreenHeight - 200));

        // auto-dismiss after 20 s
        timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(20) };
        timer.Tick += (_, _) => Close();
        timer.Start();

        _open = win;
        win.Show();
    }

    private static Brush newBrush(string hex)
    {
        var b = new SolidColorBrush(Color.FromRgb(
            Convert.ToByte(hex.Substring(1, 2), 16),
            Convert.ToByte(hex.Substring(3, 2), 16),
            Convert.ToByte(hex.Substring(5, 2), 16)));
        b.Freeze();
        return b;
    }
}