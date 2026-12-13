using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DigitalClock;

/// <summary>Where the weekday name is shown on the date line.</summary>
public enum WeekdayPos { None, Before, After }

/// <summary>Digital Clock gadget settings.</summary>
public class ClockSettings : BaseSettings
{
    public bool Use12h { get; set; } = false;
    public bool ShowSeconds { get; set; } = true;
    public bool ShowDate { get; set; } = true;
    /// <summary>Weekday position on the date line. Default Before since r17 — the user
    /// asked for the "Sun, 5 December, 2026" format.</summary>
    public WeekdayPos Weekday { get; set; } = WeekdayPos.Before;

    /// <summary>One-time r17 migration flag: a stored `Weekday=None` (the pre-r17 default)
    /// is upgraded to Before once; any explicit later choice sticks.</summary>
    public bool WeekdayMigrated { get; set; }
    public bool ShowDayOfYear { get; set; } = true;
    public bool ShowWeek { get; set; } = true;
    public bool ShowQuarter { get; set; } = true;
    public bool ShowUptime { get; set; } = true;
    /// <summary>NTP server used by the "Sync time" action.</summary>
    public string NtpServer { get; set; } = "pool.ntp.org";

    /// <summary>First day of the week for the ISO week number (r49). Monday (ISO-8601, the
    /// default) or Sunday. Applied in MainWindow.FormatInfo's week-number calculation.</summary>
    public DayOfWeek WeekStartDay { get; set; } = DayOfWeek.Monday;
}

