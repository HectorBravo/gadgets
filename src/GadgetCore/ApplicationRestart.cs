using System.Runtime.InteropServices;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Flags for <see cref="RegisterApplicationRestart"/> (the RESTART_NO_* set from
/// winuser.h). Chosen so a gadget comes back on a real reboot / shutdown / Windows
/// Update restart (and after an unexpected crash/hang), while a quiet sign-out or
/// hibernate does NOT relaunch it.
/// </summary>
[Flags]
public enum RestartFlags
{
    None = 0x00000000,
    NoCrash = 0x00000001,
    NoReboot = 0x00000002,
    NoHibernate = 0x00000004,
    NoShutdown = 0x00000008,
    NoLogoff = 0x00000010,
    NoHang = 0x00000040,
}

/// <summary>
/// Opts the current gadget process into the Windows Restart Manager's
/// application-restart feature, so it is automatically relaunched at the next sign-in
/// after a reboot / Windows Update restart — provided the user has the "Automatically
/// save my restartable apps and restart them when I sign back in" sign-in option
/// enabled. Every gadget entry point creates one <see cref="GadgetApplication"/>, whose
/// constructor calls <see cref="Register"/> exactly once per process. Best-effort:
/// every failure (already registered, the session is ending, unsupported launch
/// context) is swallowed — restart registration must never affect startup.
/// </summary>
public static class ApplicationRestart
{
    /// <summary>
    /// kernel32!RegisterApplicationRestart — opts the calling process in. Returns an
    /// HRESULT (S_OK = 0); the default PreserveSig marshalling returns it raw (no throw).
    /// </summary>
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegisterApplicationRestart(string? pwzCommandLine, RestartFlags dwFlags);

    public static void Register()
    {
        try
        {
            // A NULL command line makes Windows relaunch the gadget with a trailing
            // "/Restart"; the gadgets ignore it and simply open normally.
            const RestartFlags flags = RestartFlags.NoLogoff | RestartFlags.NoHibernate;
            RegisterApplicationRestart(null, flags);
        }
        catch
        {
            // Best effort — never let Restart Manager registration break a gadget.
        }
    }
}
