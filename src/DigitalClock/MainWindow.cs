﻿using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DigitalClock;

/// <summary>Digital Clock gadget: big HH:MM[:SS], date line, optional info lines + uptime.</summary>
public class MainWindow : GadgetWindow<ClockSettings>
{
    private static readonly string[] Months =
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };
    private static readonly string[] Weekdays =
    {
        "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
    };
    // short weekday names for the date line (r17 clock-b: "Sun, 5 December, 2026")
    private static readonly string[] WeekdaysShort =
    {
        "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"
    };

    private readonly DispatcherTimer _timer;

    private readonly TextBlock _time = new();
    private readonly TextBlock _suffix = new();
    private readonly TextBlock _date = new();
    private readonly TextBlock _info = new();
    private readonly TextBlock _uptime = new();
    private readonly TextBlock _syncStatus = new();

    private bool _syncing;

    // r33: passive drift monitor — checks NTP every 5 min and shows a small notice when the
    // system clock is off by more than this threshold. It NEVER auto-applies a correction.
    private const double DriftThresholdSeconds = 2.0;
    private readonly DispatcherTimer _driftTimer = new();
    private bool _driftChecking;
    private bool _driftNoticeShown;
    private DateTime _manualUntil = DateTime.MinValue;   // suppress the auto notice briefly after a manual sync

    public MainWindow() : base("DigitalClock", new ConfigStore<ClockSettings>("DigitalClock"))
    {
        Title = "Digital Clock";

        // r17 clock-b migration: the pre-r17 default HID the weekday, but the user now wants
        // "Sun, 5 December, 2026". Upgrade a stored None ONCE — an explicit later choice of
        // "Hidden" sticks because the flag is already set.
        if (!Cfg.Data.WeekdayMigrated && Cfg.Data.Weekday == WeekdayPos.None)
        {
            Cfg.Data.Weekday = WeekdayPos.Before;
            Cfg.Data.WeekdayMigrated = true;
            Cfg.Save();
        }

        var root = new StackPanel { Margin = new Thickness(3, 6, 3, 6) };
        ContentHost.Children.Add(root);

        Icon = Icons.Raster(Icons.Clock);       // rasterized: the taskbar HICON conversion needs a BitmapSource

        // ── header: [icon] Digital Clock (r17 clock-a — the gadget title is now shown) ──
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition());
        var icon = new Image { Source = Icons.Clock, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(icon, 0); header.Children.Add(icon);
        var title = new TextBlock
        {
            Text = "Digital Clock",
            Foreground = Theme.TitleFg,          // white + bold, like the other gadgets (#13)
            FontSize = Theme.Title,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(title, 1); header.Children.Add(title);
        root.Children.Add(header);

        // big time row: HH:MM + :SS — the seconds share the SAME size as HH:MM but are
        // NON-BOLD (r17 clock-c); all light blue. AM/PM (12h without seconds) shrinks.
        var timeRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 0) };
        _time.Foreground = Theme.Blue;
        _time.FontSize = Theme.Time;
        _time.FontWeight = FontWeights.Bold;
        timeRow.Children.Add(_time);

        _suffix.Foreground = Theme.Blue;      // seconds share the HH:MM light blue (#C2)
        _suffix.FontSize = Theme.Time;        // same size as HH:MM (r17 clock-c)
        _suffix.FontWeight = FontWeights.Normal;   // …but non-bold
        _suffix.VerticalAlignment = VerticalAlignment.Bottom;
        _suffix.Margin = new Thickness(2, 0, 0, 0);
        timeRow.Children.Add(_suffix);

        root.Children.Add(timeRow);

        _date.Foreground = Theme.Yellow;
        _date.FontSize = Theme.Body;
        _date.Margin = new Thickness(0, 1, 0, 0);   // r42 clock: tighter interline (2→1)
        root.Children.Add(_date);

        _info.Foreground = Theme.Green;
        _info.FontSize = Theme.Body;
        _info.Margin = new Thickness(0, 1, 0, 0);   // r42 clock: tighter interline (2→1)
        root.Children.Add(_info);

        _uptime.Foreground = Theme.Fg;
        _uptime.FontSize = Theme.Body;
        _uptime.Margin = new Thickness(0, 1, 0, 0);   // r42 clock: tighter interline (2→1)
        root.Children.Add(_uptime);

        // "Sync time" row: icon + text (clickable) + result of the last sync (#C1)
        var syncRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Left,   // r32: keep the Sync-time link flush left
            Margin = new Thickness(0, 1, 0, 0),   // r42 clock: tighter interline (2→1)
            Cursor = System.Windows.Input.Cursors.Hand,
            ToolTip = "Synchronize the system clock with the NTP server (server set in options). Applying needs administrator rights.",
        };
        // r35: the 🕙 emoji did not render (invisible glyph) yet still occupied space and pushed
        // "Sync time" right — it looked un-aligned. Removed so the link text is flush left.
        syncRow.Children.Add(new TextBlock
        {
            Text = "Sync time",
            Foreground = Theme.Orange,             // clickable affordance (r16 global-c)
            FontSize = Theme.Body,
            VerticalAlignment = VerticalAlignment.Center,
        });
        _syncStatus.Foreground = Theme.Muted;
        _syncStatus.FontSize = Theme.Body;
        _syncStatus.VerticalAlignment = VerticalAlignment.Center;
        _syncStatus.Margin = new Thickness(6, 0, 0, 0);
        syncRow.Children.Add(_syncStatus);
        syncRow.MouseLeftButtonUp += (_, e) => { e.Handled = true; _ = SyncTimeAsync(); };
        root.Children.Add(syncRow);

        OpenOptions = () => ShowOptionsOnce(() => new OptionsWindow(Cfg) { Owner = this });

        // r29 CPU: refresh just after each wall-clock second boundary — 1 wake-up per second
        // instead of 4 (the old 250 ms poll). The interval re-arms to the next boundary on
        // every tick, so the clock stays aligned without drift.
        _timer = new DispatcherTimer();
        _timer.Tick += (_, _) =>
        {
            Refresh();
            _timer.Interval = TimeSpan.FromMilliseconds(1025 - DateTime.Now.Millisecond);
        };
        _timer.Interval = TimeSpan.FromMilliseconds(1025 - DateTime.Now.Millisecond);
        Loaded += (_, _) => Refresh();
        RegisterPausableTimer(_timer);
        _timer.Start();

        // r33: passive NTP drift monitor. First check ~15 s after startup, then every 5 min.
        // Read-only: if the clock is off by > 2 s it just shows the same small status line the
        // manual Sync uses (yellow); clicking "Sync time" is what actually corrects it.
        _driftTimer.Tick += async (_, _) =>
        {
            _driftTimer.Interval = TimeSpan.FromMinutes(5);   // 15 s first tick, 5 min after
            await CheckDriftAsync();
        };
        _driftTimer.Interval = TimeSpan.FromSeconds(15);
        RegisterPausableTimer(_driftTimer);
        _driftTimer.Start();

        // r35: update notifications re-enabled (banner now omits the build tag)
        _ = new UpdateNotifier<ClockSettings>(this, new UpdateService("digital-clock", "DigitalClock.exe"));
    }

    /// <summary>Query the NTP server and (if allowed) step the system clock.</summary>
    private async Task SyncTimeAsync()
    {
        if (_syncing) return;
        _syncing = true;
        _syncStatus.Foreground = Theme.Muted;
        _syncStatus.Text = "querying…";
        try
        {
            var r = await SntpClient.QueryAsync(Cfg.Data.NtpServer);
            // The measured offset itself is reported first — applying it is the guarded step.
            string outcome = TimeSync.ApplyOffset(r.Offset);
            _syncStatus.Text = $"{r.Offset.TotalSeconds:+0.00;-0.00}s — {outcome}";
        }
        catch (Exception ex)
        {
            _syncStatus.Text = "failed: " + ex.Message;
        }
        finally
        {
            _syncing = false;
            // let the manual result stand for a minute before the passive drift monitor may replace it
            _manualUntil = DateTime.Now.AddSeconds(60);
            _driftNoticeShown = false;
        }
    }

    /// <summary>
    /// r33 passive drift check: measures the NTP offset without changing anything. If the clock
    /// is off by more than the threshold, show a small yellow notice on the Sync line; when it is
    /// back within the threshold, clear only that auto notice (never a manual result).
    /// </summary>
    private async Task CheckDriftAsync()
    {
        if (_syncing || _driftChecking) return;
        _driftChecking = true;
        try
        {
            var r = await SntpClient.QueryAsync(Cfg.Data.NtpServer);
            double off = r.Offset.TotalSeconds;

            // A fresh manual sync result takes precedence over the passive notice.
            if (DateTime.Now < _manualUntil) return;

            if (Math.Abs(off) > DriftThresholdSeconds)
            {
                _syncStatus.Text = $"clock off {off:+0.0;-0.0}s";
                _syncStatus.Foreground = Theme.Yellow;
                _driftNoticeShown = true;
            }
            else if (_driftNoticeShown)
            {
                _syncStatus.Text = "";
                _syncStatus.Foreground = Theme.Muted;
                _driftNoticeShown = false;
            }
        }
        catch
        {
            // offline / server unreachable — never nag about drift we could not actually measure
        }
        finally
        {
            _driftChecking = false;
        }
    }

    private void Refresh()
    {
        var s = Sampler.Sample();
        var opt = Cfg.Data;
        var now = s.Now;

        int h24 = now.Hour;
        if (opt.Use12h)
        {
            int h12 = h24 % 12 == 0 ? 12 : h24 % 12;
            _time.Text = $"{h12:00}:{now.Minute:00}";
            _suffix.Text = opt.ShowSeconds ? $":{now.Second:00}" : (h24 < 12 ? "AM" : "PM");
        }
        else
        {
            _time.Text = $"{h24:00}:{now.Minute:00}";
            _suffix.Text = opt.ShowSeconds ? $":{now.Second:00}" : "";
        }
        // seconds keep the HH:MM size (r17 clock-c); AM/PM stays smaller so it doesn't
        // dominate the 12-hour layout
        _suffix.FontSize = opt.ShowSeconds ? Theme.Time : 20;

        if (opt.ShowDate)
        {
            // r17 clock-b: "Sun, 5 December, 2026" — short weekday + comma, full month name
            string wd = WeekdaysShort[(int)now.DayOfWeek];
            string date = $"{now.Day} {Months[now.Month - 1]}, {now.Year}";
            _date.Text = opt.Weekday switch
            {
                WeekdayPos.Before => $"{wd}, {date}",
                WeekdayPos.After => $"{date} ({wd})",
                _ => date,
            };
            _date.Visibility = Visibility.Visible;
        }
        else _date.Visibility = Visibility.Collapsed;

        var parts = new List<string>();
        if (opt.ShowDayOfYear) parts.Add($"Day {s.DayOfYear}");
        if (opt.ShowWeek) parts.Add($"Week {s.WeekNumber(opt.WeekStartDay)}");
        if (opt.ShowQuarter) parts.Add($"Quarter {s.Quarter}");
        _info.Text = string.Join("  ", parts);
        _info.Visibility = parts.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

        if (opt.ShowUptime)
        {
            _uptime.Text = "Uptime " + Sampler.FmtUptime(s.UptimeSecs);
            _uptime.Visibility = Visibility.Visible;
        }
        else _uptime.Visibility = Visibility.Collapsed;
    }
}

