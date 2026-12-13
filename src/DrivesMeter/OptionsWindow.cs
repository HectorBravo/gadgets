﻿using System.IO;
using System.Windows;
using System.Windows.Controls;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DrivesMeter;

/// <summary>Options window for the Drives gadget (light theme, no scrollbars, saves immediately).</summary>
public class OptionsWindow : OptionsWindowBase
{
    private readonly ConfigStore<DrivesSettings> _cfg;
    private readonly TickList _tick = new();

    public OptionsWindow(ConfigStore<DrivesSettings> cfg) : base("Drives Meter \u2014 Options")
    {
        _cfg = cfg;

        // Drives tab (r4): every fixed/removable drive with a tick; drag to reorder
        var dp = new StackPanel { Margin = new Thickness(12) };
        dp.Children.Add(Hint("Check the drives to show. Drag an item onto another to change the order - saved immediately. A drive can never appear twice."));

        var shownKeys = new HashSet<string>(cfg.Data.Slots
            .Select(NormKey)
            .Where(s => s.Length > 0 && s != "OFF"), StringComparer.OrdinalIgnoreCase);

        var entries = new List<TickEntry>();
        foreach (var d in DriveInfo.GetDrives()
                     .Where(d => d.DriveType is DriveType.Fixed or DriveType.Removable)
                     .OrderBy(d => d.Name, StringComparer.Ordinal))
        {
            string key = d.Name.TrimEnd('\\');                 // "C:"
            string vol = "";
            string size = "";
            try
            {
                if (d.IsReady)
                {
                    vol = d.VolumeLabel;
                    if (d.TotalSize > 0) size = ", " + Fmt.Bytes((ulong)d.TotalSize);
                }
            }
            catch { /* ejecting media etc. */ }
            string label = $"{key}  {(vol.Length > 0 ? vol + " " : "")}({d.DriveType}{size})";
            entries.Add(new TickEntry(key, label, shownKeys.Contains(NormKey(key))));
        }
        _tick.SetItems(entries);
        _tick.OnChanged = SaveSelection;
        dp.Children.Add(_tick);

        AddTab("Drives", dp);

        // Graphs tab
        var gp = new StackPanel { Margin = new Thickness(12) };
        gp.Children.Add(Check("Show aggregate graph (all drives) — off by default", cfg.Data.ShowGraph, v => { cfg.Data.ShowGraph = v; cfg.Save(); }));
        gp.Children.Add(Check("Show per-drive graphs", cfg.Data.ShowPerDriveGraph, v => { cfg.Data.ShowPerDriveGraph = v; cfg.Save(); }));
        gp.Children.Add(Check("Filter low traffic (hide drives under 2 KB/s in at least 2 seconds of the window)", cfg.Data.FilterLowTraffic, v => { cfg.Data.FilterLowTraffic = v; cfg.Save(); }));
        gp.Children.Add(new LabeledSlider("Graph height (px):", 20, 80, 5, cfg.Data.GraphHeight, v =>
        {
            cfg.Data.GraphHeight = Math.Round(v);
            cfg.Save();
        }, " px"));
        gp.Children.Add(new LabeledSlider("History (s):", 30, 600, 10, cfg.Data.HistorySeconds, v =>
        {
            cfg.Data.HistorySeconds = Math.Round(v);
            cfg.Save();
        }, " s"));
        AddTab("Graphs", gp);

        // Units tab (#D5)
        var up = new StackPanel { Margin = new Thickness(12) };
        up.Children.Add(Hint("Unit for reads and writes (both use the same setting). Auto always shows 4 digits with one dot, e.g. 4.345 GB/s."));
        foreach (var (u, label) in new[]
        {
            (RateUnit.Auto, "Auto"),
            (RateUnit.GBps, "GB/s"),
            (RateUnit.MBps, "MB/s"),
            (RateUnit.KBps, "KB/s"),
        })
        {
            RateUnit captured = u;
            var rb = new RadioButton
            {
                Content = label,
                Foreground = MenuStyle.Fg,
                IsChecked = cfg.Data.ReadWriteUnit == u,
                Margin = new Thickness(0, 3, 0, 3),
            };
            rb.Checked += (_, _) => { _cfg.Data.ReadWriteUnit = captured; _cfg.Save(); };
            up.Children.Add(rb);
        }
        AddTab("Units", up);

        // Speed test tab (T40)
        var stp = new StackPanel { Margin = new Thickness(12) };
        stp.Children.Add(Hint("Per-drive Speed test: 30 s sequential read then 30 s sequential write, using direct I/O that bypasses the Windows file cache, so the numbers belong to the drive and not to cached data. No administrator rights are needed."));
        stp.Children.Add(Hint("A graph point is recorded every second, so a drive that starts fast and then throttles (running out of its SLC cache) is clearly visible."));
        stp.Children.Add(Check("Automatic temp-file size (recommended)", cfg.Data.SpeedTestSizeMb == 0, v =>
        {
            cfg.Data.SpeedTestSizeMb = 0;
            cfg.Save();
        }));
        stp.Children.Add(Hint("The temp-file size does not limit throughput - the file is looped for the whole phase - so it is chosen to respect free space. Override only for an unusual drive."));
        stp.Children.Add(new LabeledSlider("Temp-file size override (MiB):", 128, 4096, 128,
            cfg.Data.SpeedTestSizeMb == 0 ? 1024 : cfg.Data.SpeedTestSizeMb, v =>
        {
            cfg.Data.SpeedTestSizeMb = (int)Math.Round(v);
            cfg.Save();
        }, " MiB"));
        AddTab("Speed test", stp);

        FinalizeSize();
    }

    /// <summary>"c", "C", "C:", "C:\path" all normalize to "C" (legacy "off" passes through uppercased).</summary>
    private static string NormKey(string? slot)
    {
        var s = (slot ?? "").Trim().TrimEnd('\\');
        if (s.EndsWith(":", StringComparison.Ordinal)) s = s[..^1];
        return s.ToUpperInvariant();
    }

    /// <summary>Store the checked drives in display order (canonical "C:" form) - saved immediately (#8).</summary>
    private void SaveSelection()
    {
        _cfg.Data.Slots = _tick.Entries.Where(e => e.Checked).Select(e => e.Key).ToList();
        _cfg.Save();
    }
}