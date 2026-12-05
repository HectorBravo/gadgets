using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.CpuMeter;

/// <summary>
/// Explanation popup for the GadgetPerf true-clock driver (r22 cpu-d — reworked from
/// the old auto-popup notification, which the user removed: the flashing guidance
/// line in the gadget is now the ONLY automatic affordance). This window opens ONLY
/// when the user clicks that line, explains what is missing, and offers ONE button
/// that performs the whole setup in a single elevated click (INSTALL), or REBOOT once
/// test signing is already on. Until the driver is live the gadget keeps its fallback
/// clock estimate and the guidance line keeps flashing (Blinker.FlashForever).
/// </summary>
internal static class DriverNotification
{
    private static Window? _open;

    public static void Show(Window owner, DriverStatus status, bool testSigning, string? installer)
    {
        if (_open != null) return;   // one at a time

        string title = status == DriverStatus.NotInstalled
            ? "Activate real clock metering"
            : testSigning
                ? "Real clock metering — reboot required"
                : "Activate real clock metering";

        string body = status == DriverStatus.NotInstalled
            ? "True per-core clocks come from the GadgetPerf kernel driver, which reads the " +
              "APERF/MPERF processor counters — the same method CoreTemp uses.\n\n" +
              "It is NOT installed on this computer. Click INSTALL to run the one-click setup " +
              "(admin): it builds and signs the driver, enables Windows test-signing mode and " +
              "registers it as an automatic service. A REBOOT is required afterwards.\n\n" +
              "Until then the gadget reports estimated clocks (PDH / load curve)."
            : testSigning
                ? "The GadgetPerf driver is registered and test signing is ON, but the driver " +
                  "only loads at boot — it has not loaded yet.\n\n" +
                  "Reboot the computer: the service starts automatically and the gadget switches " +
                  "to true per-core clocks on its own (the flashing line disappears)."
                : "The driver is installed but Windows test signing is OFF, so it cannot load.\n\n" +
                  "Click INSTALL to enable test signing (admin) and complete the setup in one " +
              "step, then reboot. Until then the gadget reports estimated clocks.";

        Window? win = null;


        void Close()
        {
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
            MaxWidth = 360,
        });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        if (status == DriverStatus.NotInstalled && installer != null)
        {
            // ONE button, the whole process (r22 cpu-d): the installer script already
            // builds + signs + trusts the cert + enables test signing + registers the service.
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
        else if (status == DriverStatus.InstalledInactive && testSigning)
        {
            // installed + test signing on → the only step left is the reboot
            var reboot = new Button
            {
                Content = "REBOOT",
                Padding = new Thickness(12, 4, 12, 4),
                Margin = new Thickness(0, 0, 8, 0),
            };
            reboot.Click += (_, _) =>
            {
                try { System.Diagnostics.Process.Start("shutdown", "/r /t 5"); } catch { }
                Close();
            };
            buttons.Children.Add(reboot);
        }
        else if (status == DriverStatus.InstalledInactive && !testSigning && installer != null)
        {
            // installed, test signing off → INSTALL turns it on (the script also
            // re-verifies/registers the driver, so it is still the one-click fix)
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
            Width = 400,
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

        _open = win;
        win.Show();
        // NOTE: no auto-dismiss timer (r22 cpu-b) — the user opened this on purpose;
        // Dismiss is the way out.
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
