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
    string? WifiSsid);                    // connected Wi-Fi SSID (r6d; rate = SpeedBps)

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

    // Wi-Fi SSID: queried every ~5 s (cheap API; the poll is also the "switched
    // networks" update path — the SSID changes with the connection, r6d)
    private string? _ssid;
    private DateTime _ssidAt = DateTime.MinValue;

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

        bool anyWifi = false;
        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (!selectedIds.Contains(ni.Id)) continue;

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

                if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) anyWifi = true;

                var h = HistFor(ni.Id);
                h.rx.Add(rxRate);
                h.tx.Add(txRate);

                list.Add(new IfSample(
                    ni.Id, ni.Name, up ? ni.Speed : 0, rxRate, txRate, up,
                    AdapterInfo.DescriptionFor(ni.Name), ip, priv,
                    ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ? _ssid : null));
            }

            // drop histories of interfaces no longer selected (bounded memory — #21)
            foreach (var key in _ifHist.Keys.Where(k => !selectedIds.Contains(k)).ToList())
                _ifHist.Remove(key);
        }
        catch
        {
            // enumeration hiccup — drop the stale prev entries so the next tick re-baselines
            _prev.Clear();
        }

        if (anyWifi && now - _ssidAt > TimeSpan.FromSeconds(5))
        {
            _ssidAt = now;
            _ssid = AdapterInfo.ConnectedSsid();
        }

        RxHist.Add(sumRx);
        TxHist.Add(sumTx);
        Tick++;
        return list;
    }
}