using System.Management;
using System.Runtime.InteropServices;
using System.Net;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>
/// Adapter metadata not exposed by BCL NetworkInterface:
///  • adapter (driver) description via WMI Win32_NetworkAdapter, matched by connection
///    name — locale-safe and refreshed rarely (r6c);
///  • Wi-Fi SSID via wlanapi WlanQueryInterface(current_connection) → profileName —
///    only offsets of that struct's head are touched (r6d);
///  • private/public classification for IPv4 addresses (r6e).
/// </summary>
public static class AdapterInfo
{
    // ── adapter descriptions ──
    // Two maps, both merged across refreshes (transient WireGuard/TUN adapters enumerate
    // intermittently — a query that misses them must not drop a known description, r10c):
    //   • by connection name (BCL NetworkInterface.Name), and
    //   • by interface GUID (BCL NetworkInterface.Id) — the locale/rename-proof key.
    // Source is MSFT_NetAdapter (root\StandardCimv2), NOT Win32_NetworkAdapter: WireGuard and
    // other wintun tunnels have a NULL NetConnectionID, so the old
    // "Win32_NetworkAdapter … WHERE NetConnectionID IS NOT NULL" query never returned them and
    // their 2nd line was blank (network-a, r11 — verified on the user's box: bestia → "WireGuard Tunnel").
    private static readonly object _descLock = new();
    private static Dictionary<string, string> _descByName = new(StringComparer.OrdinalIgnoreCase);
    private static Dictionary<string, string> _descByGuid = new(StringComparer.OrdinalIgnoreCase);
    private static DateTime _descAt = DateTime.MinValue;
    private static int _descPending;

    public static void RefreshDescriptionsAsync()
    {
        if (DateTime.Now - _descAt < TimeSpan.FromMinutes(5)) return;
        if (System.Threading.Interlocked.Exchange(ref _descPending, 1) == 1) return;

        Task.Run(() =>
        {
            var byName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var byGuid = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var scope = new ManagementScope(@"root\StandardCimv2");
                // Bound the enumeration: on some boxes the WMI repository answers the MSFT_NetAdapter
                // query very slowly (observed >30 s). Without a timeout the async task never reaches
                // its completion line, so Pending stays true forever and the options live-refresh
                // (which used to skip while Pending) never shows the second line (network-a r14).
                try { scope.Options.Timeout = TimeSpan.FromSeconds(12); } catch { }
                using var q = new ManagementObjectSearcher(scope,
                    new ObjectQuery("SELECT Name, InterfaceDescription, InterfaceGuid FROM MSFT_NetAdapter"));
                foreach (ManagementObject o in q.Get())
                {
                    try
                    {
                        string? conn = Convert.ToString(o["Name"]);
                        string? desc = Convert.ToString(o["InterfaceDescription"]);
                        string? guid = Convert.ToString(o["InterfaceGuid"]);
                        if (string.IsNullOrWhiteSpace(desc)) continue;
                        if (!string.IsNullOrWhiteSpace(conn)) byName[conn!] = desc!;
                        if (!string.IsNullOrWhiteSpace(guid)) byGuid[NormGuid(guid!)] = desc!;
                    }
                    catch { }
                }
            }
            catch { }

            bool gotData = byName.Count > 0 || byGuid.Count > 0;
            if (gotData)
            {
                lock (_descLock)
                {
                    foreach (var (k, v) in byName) _descByName[k] = v;
                    foreach (var (k, v) in byGuid) _descByGuid[k] = v;
                }
            }
            // Cache window: 5 min on success. On failure/empty (e.g. the WMI timeout fired) keep
            // only ~60 s of throttle — back-date _descAt by 4 min so the sampler retries sooner
            // instead of freezing the second line for 5 minutes after one bad query (network-a r14).
            _descAt = gotData ? DateTime.Now : DateTime.Now - TimeSpan.FromMinutes(4);
            Volatile.Write(ref _descPending, 0);
        });
    }

    private static DateTime _lastSoon = DateTime.MinValue;

    /// <summary>Requested a description for an adapter we do not have yet (transient
    /// adapter just appeared): schedule a refresh sooner, throttled to one per 20 s (r10c).</summary>
    public static void RefreshSoon()
    {
        if (DateTime.Now - _lastSoon < TimeSpan.FromSeconds(20)) return;
        _lastSoon = DateTime.Now;
        _descAt = DateTime.MinValue;         // defeat the 5-minute cache for this call
        RefreshDescriptionsAsync();
    }

    /// <summary>Adapter (driver) description for an interface: GUID map first (survives a
    /// rename / a tunnel returning with a new id), then the connection-name map.</summary>
    public static string? Describe(string connectionName, string? interfaceId)
    {
        lock (_descLock)
        {
            if (!string.IsNullOrEmpty(interfaceId) &&
                _descByGuid.TryGetValue(NormGuid(interfaceId), out var g)) return g;
            if (!string.IsNullOrEmpty(connectionName) &&
                _descByName.TryGetValue(connectionName, out var n)) return n;
        }
        return null;
    }

    /// <summary>Connection-name-only lookup (kept for callers without the interface id).</summary>
    public static string? DescriptionFor(string connectionName) => Describe(connectionName, null);

    /// <summary>Brace/space-insensitive, uppercased GUID key (BCL Id "{...}" == MSFT InterfaceGuid).</summary>
    private static string NormGuid(string g)
        => g.Replace("{", "").Replace("}", "").Replace(" ", "").Trim().ToUpperInvariant();

    /// <summary>True while the first WMI description query is still running.</summary>
    public static bool Pending => _descAt == DateTime.MinValue && Volatile.Read(ref _descPending) == 1;

    // ── Wi-Fi SSID via wlanapi ──
    [DllImport("wlanapi.dll")]
    private static extern int WlanOpenHandle(uint clientVersion, IntPtr pReserved, out uint negotiatedVersion, out IntPtr clientHandle);

    [DllImport("wlanapi.dll")]
    private static extern int WlanCloseHandle(IntPtr clientHandle, IntPtr pReserved);

    [DllImport("wlanapi.dll")]
    private static extern int WlanEnumInterfaces(IntPtr clientHandle, IntPtr pReserved, out IntPtr pInterfaceList);

    [DllImport("wlanapi.dll", CharSet = CharSet.Unicode)]
    private static extern int WlanQueryInterface(IntPtr clientHandle, ref Guid interfaceGuid,
        int opcode, IntPtr pReserved, out uint dataSize, out IntPtr ppData, IntPtr pdwReserved);

    [DllImport("wlanapi.dll")]
    private static extern void WlanFreeMemory(IntPtr pMemory);

    private const int WlanOpcodeCurrentConnection = 7;      // wlan_intf_opcode_current_connection
    private const int WlanOpcodeCurrentChannelNumber = 8;   // wlan_intf_opcode_channel_number (r9: 9 was wrong → band null)

    // WLAN_CONNECTION_ATTRIBUTES layout (r9 raw dump): the profile name is a null-terminated
    // WCHAR string at offset 8; opcode 8 carries the current channel number.
    private const int ConnAttrProfileNameOffset = 8;

    /// <summary>
    /// Wi-Fi info per wlan interface GUID (r9): only the interface ACTUALLY connected to a
    /// network carries a profile name — the previous single-value approach stamped the
    /// physical adapter's SSID onto disconnected virtual adapters too. Refreshed every ~5 s
    /// (also the "switched networks" update path). SSID null + band null = wireless but not
    /// connected (virtual/Mobile Hotspot adapters enumerate with an empty profile).
    /// </summary>
    private static Dictionary<Guid, (string? Ssid, string? Band, int Channel)> _wifiByGuid = new();
    private static DateTime _wifiAt = DateTime.MinValue;

    public static Dictionary<Guid, (string? Ssid, string? Band, int Channel)> WifiInfos()
    {
        if (DateTime.Now - _wifiAt < TimeSpan.FromSeconds(5)) return _wifiByGuid;
        _wifiAt = DateTime.Now;

        var map = new Dictionary<Guid, (string? Ssid, string? Band, int Channel)>();
        try
        {
            if (WlanOpenHandle(2, IntPtr.Zero, out _, out var h) == 0)
            {
                try
                {
                    if (WlanEnumInterfaces(h, IntPtr.Zero, out var list) == 0)
                    {
                        try
                        {
                            int count = Marshal.ReadInt32(list);
                            const int stride = 532;
                            for (int i = 0; i < count && i < 16; i++)
                            {
                                IntPtr e = list + 8 + i * stride;
                                var guid = Marshal.PtrToStructure<Guid>(e);
                                string? ssid = TryProfile(h, ref guid, out string? s) ? s : null;
                                bool chOk = TryChannel(h, ref guid, out int ch);
                                string? band = chOk ? BandFor(ch) : null;
                                map[guid] = (ssid, band, chOk ? ch : 0);
                            }
                        }
                        finally { WlanFreeMemory(list); }
                    }
                }
                finally { WlanCloseHandle(h, IntPtr.Zero); }
            }
        }
        catch { /* keep previous map */ }

        if (map.Count > 0) _wifiByGuid = map;
        return _wifiByGuid;
    }

    /// <summary>Wi-Fi band of the connected interface (legacy single-value accessor).</summary>
    public static string? ConnectedBand()
    {
        foreach (var (_, v) in WifiInfos())
            if (v.Band != null) return v.Band;
        return null;
    }

    private static bool TryChannel(IntPtr h, ref Guid guid, out int channel)
    {
        channel = 0;
        if (WlanQueryInterface(h, ref guid, WlanOpcodeCurrentChannelNumber, IntPtr.Zero,
                out uint size, out IntPtr data, IntPtr.Zero) != 0 || size < 4)
            return false;
        try
        {
            channel = Marshal.ReadInt32(data);
            return channel > 0;
        }
        finally { WlanFreeMemory(data); }
    }

    /// <summary>Channel → band. 1-14 → 2.4 GHz, 36-177 → 5 GHz, higher → 6 GHz.</summary>
    private static string? BandFor(int ch)
    {
        if (ch >= 1 && ch <= 14) return "2.4GHz";
        if (ch >= 36 && ch <= 177) return "5GHz";
        if (ch >= 178) return "6GHz";
        return null;
    }

    /// <summary>Returns the SSID of the first connected Wi-Fi interface (legacy accessor).</summary>
    public static string? ConnectedSsid()
    {
        foreach (var (_, v) in WifiInfos())
            if (!string.IsNullOrEmpty(v.Ssid)) return v.Ssid;
        return null;
    }

    /// <summary>Reads profileName from WLAN_CONNECTION_ATTRIBUTES. Empirically (Win11) the
    /// name is a plain null-terminated WCHAR string at offset 8 — the documented Length
    /// prefix is NOT present in the WlanQueryInterface payload (r9 raw dump: opcode 7 size
    /// 604, uni@8 = "destr0_5G").</summary>
    private static bool TryProfile(IntPtr h, ref Guid guid, out string? ssid)
    {
        ssid = null;
        if (WlanQueryInterface(h, ref guid, WlanOpcodeCurrentConnection, IntPtr.Zero,
                out uint size, out IntPtr data, IntPtr.Zero) != 0 || size < ConnAttrProfileNameOffset + 4)
            return false;
        try
        {
            int maxChars = (int)((size - ConnAttrProfileNameOffset) / 2);
            if (maxChars > 256) maxChars = 256;
            var chars = new char[maxChars];
            Marshal.Copy(data + ConnAttrProfileNameOffset, chars, 0, maxChars);
            int end = Array.IndexOf(chars, '\0');
            if (end < 0) end = maxChars;
            ssid = new string(chars, 0, end).Trim();
            return ssid.Length > 0;   // disconnected adapters return an empty name
        }
        finally { WlanFreeMemory(data); }
    }

    /// <summary>Private address space test (RFC1918 + CGNAT 100.64/10 + link-local).</summary>
    public static bool IsPrivateAddress(IPAddress ip)
    {
        if (ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal) return true;
        if (IPAddress.IsLoopback(ip)) return true;
        byte[] b = ip.GetAddressBytes();
        if (b.Length != 4) return false;
        if (b[0] == 10) return true;
        if (b[0] == 172 && b[1] >= 16 && b[1] <= 31) return true;
        if (b[0] == 192 && b[1] == 168) return true;
        if (b[0] == 100 && b[1] >= 64 && b[1] <= 127) return true;
        if (b[0] == 169 && b[1] == 254) return true;
        return false;
    }
}