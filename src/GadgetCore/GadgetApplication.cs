using System.Windows;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Application subclass every gadget entry point uses: installs the light menu /
/// options styling app-wide before any window is created. Must run from an instance
/// (static ctor runs before `Current` exists), so it hooks its own constructor.
/// It also opts the process into the Windows Restart Manager so the gadget
/// auto-relaunches after a reboot / Windows Update (see <see cref="ApplicationRestart"/>).
/// </summary>
public class GadgetApplication : Application
{
    public GadgetApplication()
    {
        MenuStyle.Apply(this);
        ApplicationRestart.Register();

        // Safety net: a UI-thread exception (footer timer, blink, menu…) must never take a
        // gadget down — the empty-path crash on single-file builds (r9) is the cautionary
        // tale. Keep running; the offending feature just degrades for this tick.
        DispatcherUnhandledException += (_, e) =>
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("UI exception: " + e.Exception);
            }
            catch { }
            e.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            System.Diagnostics.Debug.WriteLine("Domain exception: " + e.ExceptionObject);
    }
}
