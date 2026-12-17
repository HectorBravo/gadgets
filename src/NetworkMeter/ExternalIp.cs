using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>
/// Fetches the machine-wide external IPv4 (api4.ipify.org) and, from it, the associated
/// country (ip-api.com) with a cache-defeating in-process HttpClient. Both run in the
/// background and are cached in-memory; the country is re-resolved only when the IP changes,
/// so the UI can blink on change (r12b).
///
/// r54: previously the fetch shelled out to Windows PowerShell 5.1 (Invoke-RestMethod), whose
/// on-disk WinINET cache (shared across processes) served the SAME address forever — api.ipify.org
/// sends no Cache-Control/no-store, and ip-api sends max-age=600 — so a genuine external-IP change
/// never reached the gadget. Now fetched in-process via SocketsHttpHandler (no WinINET disk cache)
/// with no-cache/no-store headers, Connection: close and a per-request cache-buster.
/// </summary>
public sealed class ExternalIp
{
    // Shared client. SocketsHttpHandler does NOT use the WinINET disk cache; the no-cache/
    // no-store + Connection: close headers stop any intermediate proxy reusing a previous reply,
    // and each call appends a unique ?nc=<ticks> cache-buster as belt-and-suspenders.
    private static readonly HttpClient Http = new(new SocketsHttpHandler
    {
        UseCookies = false,
        PooledConnectionLifetime = TimeSpan.FromSeconds(30),
    })
    { Timeout = TimeSpan.FromSeconds(15) };

    static ExternalIp()
    {
        Http.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = true, NoStore = true, MustRevalidate = true };
        Http.DefaultRequestHeaders.Pragma.Add(new NameValueHeaderValue("no-cache"));
        Http.DefaultRequestHeaders.UserAgent.ParseAdd("RustGadgets-netmeter");
        Http.DefaultRequestHeaders.ConnectionClose = true;
    }

    private readonly object _lock = new();
    private string? _value;          // null = unknown, "n/a" = failed
    private string? _country;        // null = unknown, "n/a" = failed
    private string? _countryCode;    // ISO 3166-1 alpha-2 (e.g. "ES") — drives the flag image + maps link
    private bool _fetching;
    private bool _forced;            // a RefreshForced() arrived while a fetch was in flight
    private DateTime? _lastChange;   // when the external IP last changed (first fetch counts)

    /// <summary>When the external IPv4 last changed to a different valid address (or the first
    /// time one was obtained). Null until the first successful fetch.</summary>
    public DateTime? LastChange { get { lock (_lock) return _lastChange; } }

    /// <summary>What the gadget prints: "…" while unknown, "No connection" when the fetch failed
    /// (no internet / VPN blackhole), else the IPv4.</summary>
    public string Display
    {
        get { lock (_lock) return _value is null ? "…" : _value == "n/a" ? "No connection" : _value; }
    }

    /// <summary>Country of the external IP ("…" pending, "—" failed, else the name).</summary>
    public string Country
    {
        get { lock (_lock) return _country is null ? "…" : _country == "n/a" ? "—" : _country; }
    }

    /// <summary>ISO 3166-1 alpha-2 country code (drives the embedded flag image + Google Maps
    /// link). Null until a fetch with a code succeeds.</summary>
    public string? CountryCode
    {
        get { lock (_lock) return _countryCode; }
    }

    public bool Fetching { get { lock (_lock) return _fetching; } }

    /// <summary>True until the very first fetch lands (success OR failure). The UI uses this to
    /// kick the initial fetch WITHOUT polling the network every second (r54).</summary>
    public bool NeedsKick { get { lock (_lock) return _value is null; } }

    /// <summary>Start a background fetch if none is in flight.</summary>
    public void Refresh() => Enqueue(false);

    /// <summary>Force a re-fetch even when one is in flight (a link/route just changed — e.g. a
    /// VPN connected or dropped, so the external IP may have changed). The forced fetch runs
    /// right after the current one completes.</summary>
    public void RefreshForced() => Enqueue(true);

    private void Enqueue(bool forced)
    {
        lock (_lock)
        {
            if (forced) _forced = true;
            if (_fetching) return;
            _fetching = true;
        }

        Task.Run(() =>
        {
            while (true)
            {
                string result = FetchBlocking();
                // country follows the IP: only query the geo service when the address changed
                string? country; string? cc;
                lock (_lock)
                {
                    bool same = IsValidIpv4(result) && result == _value;
                    country = same ? _country : null;
                    cc = same ? _countryCode : null;
                }
                if (country == null)
                {
                    if (IsValidIpv4(result)) { var t = FetchCountryBlocking(result); country = t.name; cc = t.code; }
                    else { country = "n/a"; cc = null; }
                }
                bool again;
                lock (_lock)
                {
                    // stamp the change time whenever the address becomes a DIFFERENT valid IPv4
                    // (first successful fetch included). A failed fetch ("n/a") is not a change —
                    // the last known address stands.
                    if (IsValidIpv4(result) && result != _value) _lastChange = DateTime.Now;
                    _value = result; _country = country; _countryCode = cc;
                    again = _forced; _forced = false;
                    _fetching = !again;
                }
                if (!again) break;    // no forced refresh pending → done
            }
        });
    }

    private static string FetchBlocking()
    {
        // api4.ipify.org forces an IPv4 reply. In-process client + per-request cache-buster so the
        // value is always live (the old PowerShell/WinINET path returned a cached address forever).
        try
        {
            var url = "https://api4.ipify.org/?nc=" + DateTime.UtcNow.Ticks;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            string body = Http.GetStringAsync(url, cts.Token).GetAwaiter().GetResult().Trim();
            return IsValidIpv4(body) ? body : "n/a";
        }
        catch { return "n/a"; }
    }

    /// <summary>Country name + ISO code for the given public IPv4 (ip-api.com free endpoint).
    /// The cache-buster is essential: ip-api sends Cache-Control: private, max-age=600.</summary>
    private static (string name, string? code) FetchCountryBlocking(string ip)
    {
        try
        {
            var url = $"http://ip-api.com/json/{ip}?fields=status,country,countryCode&nc={DateTime.UtcNow.Ticks}";
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            string body = Http.GetStringAsync(url, cts.Token).GetAwaiter().GetResult();
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.TryGetProperty("status", out var st) && st.GetString() == "success")
            {
                var name = root.TryGetProperty("country", out var c) ? (c.GetString() ?? "n/a") : "n/a";
                var code = root.TryGetProperty("countryCode", out var cc) ? cc.GetString() : null;
                return (name, code);
            }
            return ("n/a", null);
        }
        catch { return ("n/a", null); }
    }

    private static bool IsValidIpv4(string s)
    {
        var parts = s.Split('.');
        if (parts.Length != 4) return false;
        foreach (var part in parts)
            if (part.Length == 0 || part.Length > 3 || !byte.TryParse(part, out _)) return false;
        return true;
    }
}

