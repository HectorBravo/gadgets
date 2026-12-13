using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DrivesMeter;

/// <summary>Drives gadget settings — drive slots like the original (Drive 1..N, "off" ends the list).</summary>
public class DrivesSettings : BaseSettings
{
    /// <summary>"C:", "D:", ... or "off". Index 0 = Drive 1.</summary>
    public List<string> Slots { get; set; } = new() { "C:", "D:", "E:", "F:", "G:" };

    /// <summary>Aggregated reads+writes graph at the bottom (#D3). Off by default (r50) —
    /// the r20 safety rule still keeps it visible when the per-drive graphs are hidden.</summary>
    public bool ShowGraph { get; set; } = false;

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

    /// <summary>Temp-file size for the per-drive speed test in MiB (T40). 0 = automatic:
    /// throughput does not depend on it (the file is looped), so it is sized to respect
    /// free space; this override exists for drives with unusual caches or little space.</summary>
    public int SpeedTestSizeMb { get; set; } = 0;
}

