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
    // ── descriptions: connection name → adapter description (WMI, ~5 min refresh) ──
    private static Dictionary<string, string> _desc = new();
    private static DateTime _descAt = DateTime.MinValue;
    private static int _descPending;

    public static void RefreshDescriptionsAsync()
    {
        if (DateTime.Now - _descAt < TimeSpan.FromMinutes(5)) return;
        if (System.Threading.Interlocked.Exchange(ref _descPending, 1) == 1) return;

        Task.Run(() =>
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using var q = new ManagementObjectSearcher(
                    "SELECT Name, NetConnectionID FROM Win32_NetworkAdapter " +
                    "WHERE NetConnectionID IS NOT NULL");
                foreach (ManagementObject o in q.Get())
                {
                    try
                    {
                        string? conn = Convert.ToString(o["NetConnectionID"]);
                        string? name = Convert.ToString(o["Name"]);
                        if (!string.IsNullOrWhiteSpace(conn) && !string.IsNullOrWhiteSpace(name))
                            d[conn!] = name!;
                    }
                    catch { }
                }
            }
            catch { }

            if (d.Count > 0) _desc = d;
            _descAt = DateTime.Now;
            Volatile.Write(ref _descPending, 0);
        });
    }

    public static string? DescriptionFor(string connectionName) =>
        _desc.TryGetValue(connectionName, out var v) ? v : null;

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

    private const int WlanOpcodeCurrentConnection = 7;   // documented constant

    /// <summary>Returns the SSID (profile name) of the connected Wi-Fi interface, or null.</summary>
    public static string? ConnectedSsid()
    {
        try
        {
            if (WlanOpenHandle(2, IntPtr.Zero, out _, out var h) != 0) return null;
            try
            {
                if (WlanEnumInterfaces(h, IntPtr.Zero, out var list) != 0) return null;
                try
                {
                    int count = Marshal.ReadInt32(list);
                    // WLAN_INTERFACE_INFO: GUID(16) + WCHAR desc[256](512) + state(4) = 532, 4-byte aligned → stride 532
                    const int stride = 532;
                    for (int i = 0; i < count && i < 16; i++)
                    {
                        IntPtr e = list + 8 + i * stride;
                        var guid = Marshal.PtrToStructure<Guid>(e);
                        if (TryProfile(h, ref guid, out string? ssid) && !string.IsNullOrEmpty(ssid))
                            return ssid;
                    }
                    return null;
                }
                finally { WlanFreeMemory(list); }
            }
            finally { WlanCloseHandle(h, IntPtr.Zero); }
        }
        catch { return null; }
    }

    /// <summary>Reads profileName from WLAN_CONNECTION_ATTRIBUTES (x64: length @32, WCHARs @36).</summary>
    private static bool TryProfile(IntPtr h, ref Guid guid, out string? ssid)
    {
        ssid = null;
        if (WlanQueryInterface(h, ref guid, WlanOpcodeCurrentConnection, IntPtr.Zero,
                out uint size, out IntPtr data, IntPtr.Zero) != 0 || size < 40)
            return false;
        try
        {
            uint state = (uint)Marshal.ReadInt32(data, 0);      // wlan_connection_state: connected = 5
            uint nameLen = (uint)Marshal.ReadInt32(data, 32);   // WLAN_PROFILE_NAME.Length (chars)
            if (state != 5 || nameLen == 0 || nameLen > 255) return false;
            var chars = new char[nameLen];
            Marshal.Copy(data + 36, chars, 0, (int)nameLen);
            ssid = new string(chars).TrimEnd('\0');
            return ssid.Length > 0;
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