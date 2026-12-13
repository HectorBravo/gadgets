﻿using System.Windows;
using System.Windows.Controls;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>Options window for the Network gadget (light theme, no scrollbars, saves immediately).</summary>
public class OptionsWindow : OptionsWindowBase
{
    private readonly ConfigStore<NetSettings> _cfg;
    private readonly TickList _tick = new();

    public OptionsWindow(ConfigStore<NetSettings> cfg) : base("Network Meter \u2014 Options")
    {
        _cfg = cfg;

        // Interfaces tab (#N4 + r5): tick list only — drag the item text to reorder
        var ip = new StackPanel { Margin = new Thickness(12) };
        ip.Children.Add(Hint("Check the interfaces to show. Drag an item onto another to change the order - saved immediately."));

        AdapterInfo.RefreshDescriptionsAsync();

        // Build the row list from (saved selection ∪ live adapters). Reused by the periodic
        // refresh so that WHILE the window is open (r11): an "absent" adapter that comes back
        // becomes live (un-greyed) at once, a tunnel created now (e.g. bestia_full) is offered,
        // and descriptions that arrive late are added — all preserving the user's checks + order.
        List<TickEntry> Build(List<TickEntry>? current)
        {
            var live = new List<System.Net.NetworkInformation.NetworkInterface>();
            foreach (var ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
                if (ni.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
                    live.Add(ni);

            TickEntry Live(System.Net.NetworkInformation.NetworkInterface ni2, bool selected)
            {
                string speed = ni2.Speed <= 0 ? "no link" : Fmt.LinkSpeedLong(ni2.Speed);
                // second line with the adapter description (r6c) — guid-aware so WireGuard works (r11)
                string? desc = AdapterInfo.Describe(ni2.Name, ni2.Id);
                return new TickEntry(ni2.Id, $"{ni2.Name}  ({ni2.OperationalStatus}, {speed})", selected, ni2.Name, desc);
            }

            var result = new List<TickEntry>();
            var consumed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (current != null)
            {
                // refresh: walk the CURRENT rows (order + checks preserved), re-attaching each
                // to its live adapter by id first, then by saved connection name.
                foreach (var e in current)
                {
                    var ni = live.FirstOrDefault(x => !consumed.Contains(x.Id) &&
                                 string.Equals(x.Id, e.Key, StringComparison.OrdinalIgnoreCase))
                          ?? live.FirstOrDefault(x => !consumed.Contains(x.Id) && !string.IsNullOrEmpty(e.Extra) &&
                                 string.Equals(x.Name, e.Extra, StringComparison.OrdinalIgnoreCase));
                    if (ni != null) { consumed.Add(ni.Id); result.Add(Live(ni, e.Checked)); }   // back ⇒ no longer dimmed
                    else if (!string.IsNullOrEmpty(e.Extra))
                        result.Add(new TickEntry(e.Key, $"{e.Extra}  (absent)", e.Checked, e.Extra, null) { Dimmed = true });
                    // rows with no resolvable name are dropped
                }
                // live adapters not represented (just appeared) → append unchecked
                foreach (var ni in live)
                    if (!consumed.Contains(ni.Id)) result.Add(Live(ni, false));
            }
            else
            {
                // first build: from the saved selection (null = never configured → default all checked, r5a)
                var saved = cfg.Data.Interfaces;
                var savedNames = cfg.Data.InterfaceNames ?? new List<string>();
                if (saved != null)
                {
                    for (int i = 0; i < saved.Count; i++)
                    {
                        string id = saved[i];
                        string name = i < savedNames.Count ? savedNames[i] : "";
                        var ni = live.FirstOrDefault(x => !consumed.Contains(x.Id) &&
                                     string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase))
                              ?? live.FirstOrDefault(x => !consumed.Contains(x.Id) && !string.IsNullOrEmpty(name) &&
                                     string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                        if (ni != null) { consumed.Add(ni.Id); result.Add(Live(ni, true)); }
                        else if (!string.IsNullOrEmpty(name))
                            // selected but not present right now: gray + checked, keeps its place (r10c)
                            result.Add(new TickEntry(id, $"{name}  (absent)", true, name, null) { Dimmed = true });
                    }
                    // live adapters never seen before → append unchecked
                    foreach (var ni in live)
                        if (!consumed.Contains(ni.Id)) result.Add(Live(ni, false));
                }
                else foreach (var ni in live) result.Add(Live(ni, true));
            }
            return result;
        }

        static string Sig(IEnumerable<TickEntry> es) =>
            string.Join("|", es.Select(e => $"{e.Key}~{e.Checked}~{e.Dimmed}~{e.Label2}"));
        static string SelSig(IEnumerable<TickEntry> es) =>
            string.Join(",", es.Where(e => e.Checked).Select(e => e.Key));

        _tick.SetItems(Build(null));
        _tick.OnChanged = SaveSelection;
        ip.Children.Add(_tick);

        // periodic live refresh while the options window is open (r11) — see Build above. Only
        // rebuilds when the row structure actually changed (so a mid-drag is never disturbed).
        var liveRebuild = new System.Windows.Threading.DispatcherTimer
        {
            Interval = System.TimeSpan.FromMilliseconds(1500),
        };
        liveRebuild.Tick += (_, _) =>
        {
            // Do NOT block on AdapterInfo.Pending: with the WMI timeout it now always resolves
            // within ~12 s, and the Sig() comparison below already makes the rebuild idempotent +
            // cheap, so the second line appears the instant descriptions land instead of being
            // suppressed for the whole (possibly long) query (network-a r14 regression).
            if (_tick.IsBusy) return;                            // only skip while the user is dragging
            var cur = _tick.Entries.ToList();
            var again = Build(cur);
            if (Sig(cur) == Sig(again)) return;                 // nothing changed — don't disturb
            bool selChanged = SelSig(cur) != SelSig(again);
            _tick.SetItems(again);
            if (selChanged) SaveSelection();                    // a returned adapter's new id → persist
        };
        this.Loaded += (_, _) => liveRebuild.Start();
        this.Closed += (_, _) => liveRebuild.Stop();

        AddTab("Interfaces", ip);

        // Graphs tab — the aggregate option comes FIRST (top), matching the drives meter
        var gp = new StackPanel { Margin = new Thickness(12) };
        gp.Children.Add(Check("Show aggregated traffic", cfg.Data.ShowAggregate, v => { cfg.Data.ShowAggregate = v; cfg.Save(); }));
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

        // Units tab (#N2)
        var up = new StackPanel { Margin = new Thickness(12) };
        up.Children.Add(Hint("Unit for upload and download (both use the same setting). Auto always shows 4 digits with one dot, e.g. 4.345 MB/s."));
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
                IsChecked = cfg.Data.SpeedUnit == u,
                Margin = new Thickness(0, 3, 0, 3),
            };
            rb.Checked += (_, _) => { _cfg.Data.SpeedUnit = captured; _cfg.Save(); };
            up.Children.Add(rb);
        }
        AddTab("Units", up);

        // Misc tab
        var mp = new StackPanel { Margin = new Thickness(12) };
        mp.Children.Add(Check("Show external IP line", cfg.Data.ShowExtIP, v => { cfg.Data.ShowExtIP = v; cfg.Save(); }));
        // (r14 net-f) the low-traffic filter moved out of options onto the gadget's toggle line
        AddTab("Misc", mp);

        FinalizeSize();
    }

    private Button MakeButton(string text, Action onClick)
    {
        var b = new Button
        {
            Content = text,
            Foreground = MenuStyle.Fg,
            Background = MenuStyle.BgAlt,
            BorderBrush = MenuStyle.BorderBrush,
            Padding = new Thickness(10, 4, 10, 4),
            Margin = new Thickness(0, 0, 8, 0),
        };
        b.Click += (_, _) => onClick();
        return b;
    }

    private static long LinkSpeedOf(string id)
    {
        try
        {
            var ni = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                        .FirstOrDefault(n => n.Id == id);
            return ni?.Speed ?? 0;
        }
        catch { return 0; }
    }

    /// <summary>Persist the checked interfaces in display order (ids + names for re-mapping).</summary>
    private void SaveSelection()
    {
        _cfg.Data.Interfaces = _tick.Entries.Where(r => r.Checked).Select(r => r.Key).ToList();
        _cfg.Data.InterfaceNames = _tick.Entries.Where(r => r.Checked).Select(r => r.Extra ?? r.Label).ToList();
        _cfg.Save();                       // saved immediately (#8) — empty list = user deselected all (r5a)
    }
}