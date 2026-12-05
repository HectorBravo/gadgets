using System.Net;
using System.Net.NetworkInformation;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.NetworkMeter;

public record IfSample(
    string Id, string Name, long SpeedBps,
    double RxRate, double TxRate,
    bool Up,                              // link state (r6f: "Down" must appear live)
    string? Description,                  // adapter driver name, 2nd line (r6c)
    string? Ipv4, bool Private,           // internal address + network scope (r6e)
    string? WifiSsid,                     // connected Wi-Fi SSID (r6d; rate = SpeedBps)
    string? WifiBand,                     // "2.4GHz"/"5GHz"/"6GHz" (r8-d)
    int WifiChannel,                      // channel number 0 = n/a (r10b)
    bool LowTraffic);                     // no burst (2s over 2 KB/s) in the last 2 min → hide (r14 net-b/e)

/// <summary>
/// Network sampler: per-interface rx/tx bytes/s (from the OS interface statistics — no
/// packet capture), plus link state, adapter description, IPv4/scope and Wi-Fi SSID.
/// A self-heal counter lets the UI recover from a stalled enumeration (#19).
/// </summary>
public sealed class Sampler
{
    private readonly Dictionary<string, (long rx, long tx, DateTime at)> _prev = new();

    /// <summary>Monotonically increasing; increments on every successful sample (UI watchdog #19).</summary>
    public long Tick { get; private set; }

    /// <summary>Rx/tx history rings (aggregate over selected interfaces), newest-last.</summary>
    public Ring RxHist { get; } = new(600);
    public Ring TxHist { get; } = new(600);

    /// <summary>Per-interface rx/tx history rings (graph per interface).</summary>
    private readonly Dictionary<string, (Ring rx, Ring tx)> _ifHist = new();

    /// <summary>Per-interface low-traffic hysteresis state (r14 net-b/net-e): the current run
    /// of consecutive seconds with traffic over the threshold, and the last time a burst
    /// (≥2 consecutive seconds over threshold) was confirmed. The interface stays shown for
    /// <see cref="LowHideAfterSecs"/> after its last burst, then hides — and only un-hides on a
    /// fresh 2-consecutive-second burst. Link state no longer exempts a link (r14 net-e).</summary>
    private readonly Dictionary<string, (int aboveRun, DateTime lastBurst)> _ifTraffic = new();
    private const double LowThreshold = 2048.0;   // 2 KB/s
    private const int LowHideAfterSecs = 120;     // keep shown 2 min past the last burst

    // Wi-Fi SSID + band are fetched per interface GUID via AdapterInfo.WifiInfos() (r9)

    public (Ring rx, Ring tx) HistFor(string id)
    {
        if (!_ifHist.TryGetValue(id, out var h))
        {
            h = (new Ring(600), new Ring(600));
            _ifHist[id] = h;
        }
        return h;
    }

    public List<IfSample> Sample(IReadOnlyList<string> selectedIds)
    {
        var list = new List<IfSample>();
        var now = DateTime.Now;
        double sumRx = 0, sumTx = 0;

        AdapterInfo.RefreshDescriptionsAsync();

        try
        {
            // r10a: the GADGET order is the saved selection order — iterate selectedIds,
            // not the system enumeration (that is why reordering options did nothing).
            var live = new Dictionary<string, NetworkInterface>(StringComparer.OrdinalIgnoreCase);
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                if (selectedIds.Contains(ni.Id)) live[ni.Id] = ni;

            foreach (var selId in selectedIds)
            {
                // absent right now (WireGuard-style transient adapter down/removed): keep it
                // selected — it reappears automatically when the adapter is back (r10c)
                if (!live.TryGetValue(selId, out var ni)) continue;

                var st = ni.GetIPv4Statistics();
                long rx = st.BytesReceived, tx = st.BytesSent;

                double rxRate = 0, txRate = 0;
                if (_prev.TryGetValue(ni.Id, out var p) && now > p.at)
                {
                    double secs = (now - p.at).TotalSeconds;
                    if (secs > 0.1)
                    {
                        rxRate = Math.Max(0, rx - p.rx) / secs;
                        txRate = Math.Max(0, tx - p.tx) / secs;
                    }
                }
                _prev[ni.Id] = (rx, tx, now);

                bool up = ni.OperationalStatus == OperationalStatus.Up;    // live link state (r6f)
                if (up) { sumRx += rxRate; sumTx += txRate; }              // down links carry nothing

                // internal IPv4 + scope (r6e): first unicast that is not loopback
                string? ip = null; bool priv = false;
                try
                {
                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork) continue;
                        if (IPAddress.IsLoopback(ua.Address)) continue;
                        ip = ua.Address.ToString();
                        priv = AdapterInfo.IsPrivateAddress(ua.Address);
                        break;
                    }
                }
                catch { }

                bool wireless = ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211;

                // Wi-Fi SSID/band are per-interface (r9): the wlan GUID usually equals the
                // BCL adapter Id; only the interface actually connected to a network has a
                // profile — disconnected virtual adapters enumerate with none.
                string? wifiSsid = null, wifiBand = null;
                int wifiCh = 0;
                if (wireless && up)
                {
                    var infos = AdapterInfo.WifiInfos();
                    if (Guid.TryParse(ni.Id, out var g) && infos.TryGetValue(g, out var inf))
                    {
                        wifiSsid = inf.Ssid;
                        wifiBand = inf.Band;
                        wifiCh = inf.Channel;
                    }
                    else if (!infos.ContainsKey(Guid.Empty))
                    {
                        // non-GUID Id format (rare): fall back to the single connected entry
                        foreach (var (_, v) in infos)
                            if (!string.IsNullOrEmpty(v.Ssid))
                            { wifiSsid = v.Ssid; wifiBand = v.Band; wifiCh = v.Channel; break; }
                    }
                }

                var h = HistFor(ni.Id);
                h.rx.Add(rxRate);
                h.tx.Add(txRate);

                // low-traffic filter (r14 net-b/net-e). A "burst" = 2 consecutive seconds over
                // 2 KB/s (hysteresis, so a single spike never keeps an idle interface visible).
                // Shown for 2 min after the last burst, then hidden. Applied to DOWN links too:
                // one that never carried traffic hides at once, one that did (a VPN) stays visible
                // — showing its red "Down" — until the 2 min window passes (net-e).
                bool nowHigh = rxRate > LowThreshold || txRate > LowThreshold;
                if (!_ifTraffic.TryGetValue(ni.Id, out var tstate)) tstate = (0, DateTime.MinValue);
                int aboveRun = nowHigh ? tstate.aboveRun + 1 : 0;
                DateTime lastBurst = aboveRun >= 2 ? now : tstate.lastBurst;
                _ifTraffic[ni.Id] = (aboveRun, lastBurst);
                bool low = (now - lastBurst).TotalSeconds > LowHideAfterSecs;

                string? desc = AdapterInfo.Describe(ni.Name, ni.Id);
                if (desc == null) AdapterInfo.RefreshSoon();   // transient adapter (r10c)

                list.Add(new IfSample(
                    ni.Id, ni.Name, up ? ni.Speed : 0, rxRate, txRate, up,
                    desc, ip, priv,
                    wifiSsid, wifiBand, wifiCh, low));
            }

            // drop histories of interfaces no longer selected (bounded memory — #21)
            foreach (var key in _ifHist.Keys.Where(k => !selectedIds.Contains(k)).ToList())
                _ifHist.Remove(key);
            foreach (var key in _ifTraffic.Keys.Where(k => !selectedIds.Contains(k)).ToList())
                _ifTraffic.Remove(key);
        }
        catch
        {
            // enumeration hiccup — drop the stale prev entries so the next tick re-baselines
            _prev.Clear();
        }

        RxHist.Add(sumRx);
        TxHist.Add(sumTx);
        Tick++;
        return list;
    }
}