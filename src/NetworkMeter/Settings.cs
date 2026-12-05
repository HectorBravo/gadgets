using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>Network gadget settings (settings only — no runtime data).</summary>
public class NetSettings : BaseSettings
{
    /// <summary>
    /// Selected interfaces in display order. null = never configured (auto: all adapters
    /// that are up); an empty list = the user explicitly deselected everything (r5a).
    /// </summary>
    public List<string>? Interfaces { get; set; }

    /// <summary>Names of the interfaces the ids were resolved against (for re-mapping after reboots).</summary>
    public List<string>? InterfaceNames { get; set; }

    /// <summary>Show the external IP line (#N5 — printed before the first interface).</summary>
    public bool ShowExtIP { get; set; } = true;

    /// <summary>Show the per-interface graphs (in-gadget clickable toggle, r12d; default on).</summary>
    public bool ShowInterfaceGraphs { get; set; } = true;

    /// <summary>Temporarily hide an interface whose peak up/down stayed under 2 KB/s over the last
    /// 2 minutes; it returns automatically as soon as any reading exceeds it (r14 net-a; default on).</summary>
    public bool FilterLowTraffic { get; set; } = true;

    /// <summary>Unit for both upload and download (#N2).</summary>
    public RateUnit SpeedUnit { get; set; } = RateUnit.Auto;

    /// <summary>History length in seconds for the traffic graph.</summary>
    public double HistorySeconds { get; set; } = 120;
}


