using System.Diagnostics;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>
/// Fetches the machine-wide external IPv4 (api.ipify.org) and, from it, the associated
/// country (ip-api.com) via a hidden PowerShell. Both run in the background and are cached;
/// the country is re-resolved only when the IP changes, so the UI can blink on change (r12b).
/// </summary>
public sealed class ExternalIp
{
    private readonly object _lock = new();
    private string? _value;          // null = unknown, "n/a" = failed
    private string? _country;        // null = unknown, "n/a" = failed
    private string? _countryCode;    // r21: ISO 3166-1 alpha-2 (e.g. "ES") — for the flag emoji
    private bool _fetching;
    private bool _forced;            // a RefreshForced() arrived while a fetch was in flight
    private DateTime? _lastChange;   // r19 net-a: when the external IP last changed (first fetch counts)

    /// <summary>When the external IPv4 last changed to a different valid address (or the
    /// first time one was obtained). Null until the first successful fetch (r19 net-a).</summary>
    public DateTime? LastChange { get { lock (_lock) return _lastChange; } }

    /// <summary>What the gadget prints: "…" while unknown, "No connection" when the fetch
    /// failed (no internet / VPN blackhole), else the IPv4 (r18 net-b).</summary>
    public string Display
    {
        get { lock (_lock) return _value is null ? "…" : _value == "n/a" ? "No connection" : _value; }
    }

    /// <summary>Country of the external IP ("…" pending, "—" failed, else the name).</summary>
    public string Country
    {
        get { lock (_lock) return _country is null ? "…" : _country == "n/a" ? "—" : _country; }
    }

    /// <summary>Country name + flag emoji (r21): "Spain 🇪🇸" — the flag is built from the
    /// ISO 3166-1 alpha-2 code via regional-indicator symbols; plain name when no code yet.</summary>
    public string CountryWithFlag
    {
        get
        {
            lock (_lock)
            {
                if (_country is null || _country == "n/a") return Country;
                string code = _countryCode ?? "";
                return code.Length == 2 ? _country + " " + FlagEmoji(code) : _country;
            }
        }
    }

    /// <summary>ISO 3166-1 alpha-2 → flag emoji (regional indicator symbols U+1F1E6..U+1F1FF).</summary>
    private static string FlagEmoji(string cc)
    {
        if (cc.Length != 2) return "";
        char a = char.ToUpperInvariant(cc[0]), b = char.ToUpperInvariant(cc[1]);
        if (a < 'A' || a > 'Z' || b < 'A' || b > 'Z') return "";
        return char.ConvertFromUtf32(0x1F1E6 + (a - 'A')) + char.ConvertFromUtf32(0x1F1E6 + (b - 'A'));
    }

    public bool Fetching { get { lock (_lock) return _fetching; } }

    /// <summary>Start a background fetch if none is in flight.</summary>
    public void Refresh() => Enqueue(false);

    /// <summary>Force a re-fetch even when one is in flight (a link just went up/down —
    /// e.g. a VPN connected or dropped, so the external IP may have changed — r18 net-b).
    /// The forced fetch runs right after the current one completes.</summary>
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
                    // r19 net-a: stamp the change time whenever the address becomes a
                    // DIFFERENT valid IPv4 (first successful fetch included). A failed
                    // fetch ("n/a") is not a change — the last known address stands.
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
        try
        {
            var psi = new ProcessStartInfo("powershell.exe",
                "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command " +
                "\"try{(Invoke-RestMethod -UseBasicParsing -Uri https://api.ipify.org -TimeoutSec 15)}catch{exit 1}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = Process.Start(psi);
            if (p == null) return "n/a";
            string stdout = p.StandardOutput.ReadToEnd().Trim();
            if (!p.WaitForExit(20000)) { try { p.Kill(); } catch { } return "n/a"; }
            return IsValidIpv4(stdout) ? stdout : "n/a";
        }
        catch { return "n/a"; }
    }

    /// <summary>Country name + ISO code for the given public IPv4 (ip-api.com free endpoint).
    /// r21: also requests `countryCode` so the gadget can print the flag emoji.</summary>
    private static (string name, string? code) FetchCountryBlocking(string ip)
    {
        try
        {
            var psi = new ProcessStartInfo("powershell.exe",
                "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command " +
                "\"try{$j=Invoke-RestMethod -UseBasicParsing -Uri 'http://ip-api.com/json/" + ip + "?fields=status,country,countryCode' -TimeoutSec 15; if($j.status -eq 'success'){Write-Output ($j.country + '|' + $j.countryCode)}}catch{exit 1}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = Process.Start(psi);
            if (p == null) return ("n/a", null);
            string stdout = p.StandardOutput.ReadToEnd().Trim();
            if (!p.WaitForExit(20000)) { try { p.Kill(); } catch { } return ("n/a", null); }
            if (string.IsNullOrEmpty(stdout)) return ("n/a", null);
            int bar = stdout.IndexOf('|');
            return bar > 0 ? (stdout[..bar], stdout[(bar + 1)..]) : (stdout, null);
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
