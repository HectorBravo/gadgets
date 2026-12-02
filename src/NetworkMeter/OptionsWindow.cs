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

        // Interfaces tab (#N4 + r4): tick list, drag reorder, All/None + sort
        var ip = new StackPanel { Margin = new Thickness(12) };
        ip.Children.Add(Hint("Check the interfaces to show. Drag the handle onto another row to change the order - saved immediately."));

        var btnRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
        btnRow.Children.Add(MakeButton("Select all", () => _tick.SetAll(true)));
        btnRow.Children.Add(MakeButton("Select none", () => _tick.SetAll(false)));
        ip.Children.Add(btnRow);

        var sortRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
        sortRow.Children.Add(new TextBlock { Text = "Sort:", Foreground = MenuStyle.Fg, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) });
        sortRow.Children.Add(MakeButton("Name", () => _tick.SortBy(r => r.Label, StringComparer.OrdinalIgnoreCase)));
        sortRow.Children.Add(MakeButton("Link speed", () => _tick.SortBy(r => -LinkSpeedOf(r.Key))));
        ip.Children.Add(sortRow);

        var entries = new List<TickEntry>();
        foreach (var ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Loopback) continue;
            bool selected = cfg.Data.Interfaces.Count == 0 || cfg.Data.Interfaces.Contains(ni.Id);
            string speed = ni.Speed <= 0 ? "no link" : Fmt.LinkSpeed(ni.Speed);
            entries.Add(new TickEntry(ni.Id, $"{ni.Name}  ({ni.OperationalStatus}, {speed})", selected, ni.Name));
        }
        _tick.SetItems(entries);
        _tick.OnChanged = SaveSelection;
        ip.Children.Add(_tick);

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
        _cfg.Save();                       // saved immediately (#8)
    }
}