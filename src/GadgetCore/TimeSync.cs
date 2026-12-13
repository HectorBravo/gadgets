using System.Diagnostics;
using System.Runtime.InteropServices;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Applies a clock offset. NEVER calls SetSystemTime with an unvalidated value:
/// a bogus NTP sample that jumps the OS clock by years destabilises kernel drivers,
/// certificate validation and scheduled tasks (this caused two hard crashes).
/// Small offsets go through w32time (/resync), which clamps huge corrections itself.
/// </summary>
public static class TimeSync
{
    /// <summary>Offsets larger than this are refused outright — the server or our sample is bogus.</summary>
    public static readonly TimeSpan MaxSafeOffset = TimeSpan.FromMinutes(15);

    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEMTIME
    {
        public ushort wYear, wMonth, wDayOfWeek, wDay;
        public ushort wHour, wMinute, wSecond, wMilliseconds;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetSystemTime(ref SYSTEMTIME st);

    /// <summary>
    /// Apply offset (server − local). Returns a human-readable outcome.
    /// </summary>
    public static string ApplyOffset(TimeSpan offset)
    {
        if (double.IsNaN(offset.TotalSeconds) || double.IsInfinity(offset.TotalSeconds))
            return "rejected: invalid offset";

        if (Math.Abs(offset.TotalSeconds) > MaxSafeOffset.TotalSeconds)
            return $"rejected: offset too large ({FmtSpan(offset)}) — refusing to jump the clock";

        // r32 FIX (revert-on-repress bug): the old code tried `w32tm /resync /force` FIRST, which
        // IGNORES the offset we measured against the user's configured NTP server and instead
        // resyncs to whatever peer the Windows Time service is configured with — a DIFFERENT
        // (and often absent/stale) source. That made the clock jump to one time on one press and
        // another on the next. We now apply ONLY the offset measured from the configured server,
        // directly, so the result is deterministic and repeatable (a second press → ~0 offset → no-op).
        try
        {
            var t = DateTime.UtcNow + offset;
            if (t.Year < 1970 || t.Year > 2106)
                return "rejected: target year out of safe range";

            var st = new SYSTEMTIME
            {
                wYear = (ushort)t.Year,
                wMonth = (ushort)t.Month,
                wDayOfWeek = (ushort)t.DayOfWeek,
                wDay = (ushort)t.Day,
                wHour = (ushort)t.Hour,
                wMinute = (ushort)t.Minute,
                wSecond = (ushort)t.Second,
                wMilliseconds = (ushort)t.Millisecond,
            };
            return SetSystemTime(ref st)
                ? $"ok ({FmtSpan(offset)})"
                : $"needs admin ({Marshal.GetLastWin32Error()}) — offset {FmtSpan(offset)}";
        }
        catch (Exception ex)
        {
            return "failed: " + ex.Message;
        }
    }

    /// <summary>Ask the Windows Time service to resync from its configured source. Null on success.</summary>
    private static string? TryResyncViaService()
    {
        try
        {
            var psi = new ProcessStartInfo("w32tm.exe", "/resync /force")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            using var p = Process.Start(psi);
            if (p == null) return "w32tm could not start";
            string outp = p.StandardOutput.ReadToEnd();
            string err = p.StandardError.ReadToEnd();
            if (!p.WaitForExit(15000)) { try { p.Kill(); } catch { } return "w32tm timed out"; }

            if (p.ExitCode == 0) return null;                       // success
            string msg = (outp + " " + err).Trim();
            // 0x80070005 / "Access is denied" → not elevated; caller shows admin hint.
            if (msg.Contains("denied", StringComparison.OrdinalIgnoreCase) ||
                msg.Contains("0x80070005", StringComparison.OrdinalIgnoreCase))
                return "needs admin";
            return "w32tm: " + (msg.Length > 80 ? msg.Substring(0, 80) : msg);
        }
        catch (Exception ex)
        {
            return "w32tm failed: " + ex.Message;
        }
    }

    private static string FmtSpan(TimeSpan t)
        => Math.Abs(t.TotalDays) >= 1 ? $"{t.TotalDays:+0.#;-0.#} days"
         : Math.Abs(t.TotalHours) >= 1 ? $"{t.TotalHours:+0.##;-0.##} h"
         : $"{t.TotalSeconds:+0.00;-0.00}s";
}
