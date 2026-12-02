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
    }
}
