using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace HectorBravo.Gadgets.CpuMeter;

/// <summary>State of the optional GadgetPerf kernel driver (r21).</summary>
internal enum DriverStatus
{
    /// <summary>Device exists and is readable — true per-core clocks are live.</summary>
    Ok,
    /// <summary>Service registered but the device is not usable (stopped / signature
    /// rejected / reboot pending).</summary>
    InstalledInactive,
    /// <summary>No GadgetPerf service at all.</summary>
    NotInstalled,
}

/// <summary>Dependency-free driver presence checks (r21): the device is probed with a
/// plain CreateFileW (the device SD grants Everyone read), the service is looked up in
/// the registry (no System.ServiceProcess dependency) and test-signing state is read
/// from `bcdedit /enum` (read-only, works without elevation).</summary>
internal static class DriverStatusChecker
{
    private const uint GENERIC_READ = 0x80000000;
    private const uint OPEN_EXISTING = 3;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateFileW(string name, uint access, uint share,
        IntPtr securityAttributes, uint creationDisposition, uint flags, IntPtr templateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    public static DriverStatus Check()
    {
        try
        {
            IntPtr h = CreateFileW(@"\\.\GadgetPerf", GENERIC_READ, 3,
                IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
            if (h != IntPtr.Zero && h != new IntPtr(-1))
            {
                CloseHandle(h);
                return DriverStatus.Ok;
            }
        }
        catch { /* fall through to the service check */ }

        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine
                .OpenSubKey(@"SYSTEM\CurrentControlSet\Services\GadgetPerf");
            return key != null ? DriverStatus.InstalledInactive : DriverStatus.NotInstalled;
        }
        catch { return DriverStatus.NotInstalled; }
    }

    /// <summary>True when Windows test-signing mode is enabled (required for the
    /// self-signed driver to load). Read-only bcdedit query — no elevation needed.</summary>
    public static bool TestSigningEnabled()
    {
        try
        {
            var psi = new ProcessStartInfo("bcdedit.exe", "/enum")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = Process.Start(psi);
            if (p == null) return false;
            string output = p.StandardOutput.ReadToEnd();
            if (!p.WaitForExit(5000)) { try { p.Kill(); } catch { } return false; }
            foreach (var line in output.Split('\n'))
            {
                string t = line.Trim();
                if (t.StartsWith("testsigning", StringComparison.OrdinalIgnoreCase))
                    return t.EndsWith("Yes", StringComparison.OrdinalIgnoreCase);
            }
        }
        catch { /* bcdedit unavailable — assume off */ }
        return false;
    }

    /// <summary>Locates driver\Install-GadgetPerf.ps1: next to the running exe first
    /// (published copies carry it), then the repo checkout.</summary>
    public static string? FindInstaller()
    {
        string[] candidates =
        {
            Path.Combine(AppContext.BaseDirectory, "driver", "Install-GadgetPerf.ps1"),
            @"D:\Repos\gadgets\driver\Install-GadgetPerf.ps1",
        };
        foreach (var c in candidates)
            if (File.Exists(c)) return c;
        return null;
    }

    /// <summary>Runs a command elevated (UAC prompt) — used for the installer,
    /// `bcdedit /set testsigning on` and the reboot action.</summary>
    public static bool RunElevated(string file, string arguments)
    {
        try
        {
            Process.Start(new ProcessStartInfo(file, arguments)
            {
                UseShellExecute = true,
                Verb = "runas",
            });
            return true;
        }
        catch { return false; }   // user declined the UAC prompt
    }
}