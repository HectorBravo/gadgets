using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DrivesMeter;

/// <summary>Drives gadget settings — drive slots like the original (Drive 1..N, "off" ends the list).</summary>
public class DrivesSettings : BaseSettings
{
    /// <summary>"C:", "D:", ... or "off". Index 0 = Drive 1.</summary>
    public List<string> Slots { get; set; } = new() { "C:", "D:", "E:", "F:", "G:" };

    /// <summary>Aggregated reads+writes graph at the bottom (#D3).</summary>
    public bool ShowGraph { get; set; } = true;

    /// <summary>Per-drive read/write graph under each drive block (#D2, default on).</summary>
    public bool ShowPerDriveGraph { get; set; } = true;

    /// <summary>Unit for both reads and writes (#D5).</summary>
    public RateUnit ReadWriteUnit { get; set; } = RateUnit.Auto;

    /// <summary>Hide drives without activity (r17 drives-b, same rule as the network meter):
    /// a drive is shown only when its max read/write exceeded 2 KB/s in at least 2 different
    /// seconds inside the history window; with no history yet it stays hidden (default on).</summary>
    public bool FilterLowTraffic { get; set; } = true;

    /// <summary>Graph history length in seconds (#g round 4 — default 2 min, max 10).</summary>
    public double HistorySeconds { get; set; } = 120;
}

