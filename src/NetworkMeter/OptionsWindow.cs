using System.Windows;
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

        var entries = new List<TickEntry>();
        AdapterInfo.RefreshDescriptionsAsync();

        // Merge live adapters with the SAVED selection so that (r10c):
        //  • the list opens in the saved order (matches the gadget),
        //  • adapters that are transient (WireGuard/TUN…) and absent right now stay in the
        //    list, checked but GRAYED — so they are still "selected" and reappear on the
        //    gadget automatically when they come back,
        //  • newly-seen adapters are appended unchecked (when a saved selection exists).
        var live = new List<System.Net.NetworkInformation.NetworkInterface>();
        foreach (var ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Loopback) continue;
            live.Add(ni);
        }
        var consumed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        static TickEntry MakeLiveEntry(System.Net.NetworkInformation.NetworkInterface ni2, bool selected)
        {
            string speed = ni2.Speed <= 0 ? "no link" : Fmt.LinkSpeedLong(ni2.Speed);
            // second line with the adapter description (r6c), e.g. "Realtek Gaming 2.5GbE…"
            string? desc = AdapterInfo.DescriptionFor(ni2.Name);
            return new TickEntry(ni2.Id, $"{ni2.Name}  ({ni2.OperationalStatus}, {speed})", selected, ni2.Name, desc);
        }

        var saved = cfg.Data.Interfaces;
        var savedNames = cfg.Data.InterfaceNames ?? new List<string>();
        if (saved != null)
        {
            for (int i = 0; i < saved.Count; i++)
            {
                string id = saved[i];
                string name = i < savedNames.Count ? savedNames[i] : "";

                // same logical adapter may return with a new id — re-map by saved name
                var ni = live.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase) && !consumed.Contains(x.Id))
                      ?? live.FirstOrDefault(x => !consumed.Contains(x.Id) &&
                                                  string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (ni != null)
                {
                    consumed.Add(ni.Id);
                    entries.Add(MakeLiveEntry(ni, true));
                }
                else if (!string.IsNullOrEmpty(name))
                {
                    // selected but not present right now: gray + checked, keeps its place (r10c)
                    entries.Add(new TickEntry(id, $"{name}  (absent)", true, name, null) { Dimmed = true });
                }
            }
            // live adapters never seen before → append unchecked
            foreach (var ni in live)
                if (!consumed.Contains(ni.Id))
                    entries.Add(MakeLiveEntry(ni, false));
        }
        else
        {
            // null = never configured → default all checked (r5a)
            foreach (var ni in live) entries.Add(MakeLiveEntry(ni, true));
        }
        _tick.SetItems(entries);
        _tick.OnChanged = SaveSelection;
        ip.Children.Add(_tick);

        // adapter descriptions arrive asynchronously (WMI) — rebuild the list once when
        // they do, preserving the user's current checks/order, so the 2nd lines appear
        var rebuild = new System.Windows.Threading.DispatcherTimer
        {
            Interval = System.TimeSpan.FromMilliseconds(1500),
        };
        rebuild.Tick += (_, _) =>
        {
            if (AdapterInfo.Pending) return;                    // WMI still running — wait
            rebuild.Stop();
            if (entries.Exists(e2 => string.IsNullOrEmpty(e2.Label2) &&
                                     AdapterInfo.DescriptionFor(e2.Extra ?? "") != null))
            {
                var cur = _tick.Entries;
                var again = new List<TickEntry>();
                foreach (var e2 in cur)
                    again.Add(new TickEntry(e2.Key, e2.Label, e2.Checked, e2.Extra,
                                            AdapterInfo.DescriptionFor(e2.Extra ?? "")));
                _tick.SetItems(again);
            }
        };
        this.Loaded += (_, _) => rebuild.Start();

        AddTab("Interfaces", ip);

        // Graphs tab
        var gp = new StackPanel { Margin = new Thickness(12) };
        gp.Children.Add(new LabeledSlider("Graph height (px):", 30, 240, 5, cfg.Data.GraphHeight, v =>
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