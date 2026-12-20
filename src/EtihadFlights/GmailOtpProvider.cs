using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace HectorBravo.Gadgets.EtihadFlights;

/// <summary>
/// Reads the Etihad one-time password straight from Gmail, locally (no SSH):
/// refreshes an OAuth access token with the stored refresh_token (same Google
/// OAuth client padel-bot uses), searches the inbox for the newest
/// identity.etihad.com "one time password" email and extracts its 6-digit code.
///
/// Stale-code protection: every OTP message id ever seen is recorded in a local
/// seen-file and never returned again (the effect of trashing the emails, with
/// read-only scope). Only the NEWEST unconsumed email at/after `sinceEpoch` is
/// returned; older leftovers are marked consumed without being returned.
///
/// Credentials live in %LOCALAPPDATA%\EtihadFlights\google-credentials.json
/// ({"google_calendar":{"client_id","client_secret","refresh_token"}}), copied
/// from the padel-bot config on the helper host. If the token is ever revoked,
/// re-copy the config after re-running google-auth there.
/// </summary>
public sealed class GmailOtpProvider
{
    private readonly EtihadSettings _s;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
    private const string TokenUrl = "https://oauth2.googleapis.com/token";
    private const string Gmail = "https://gmail.googleapis.com/gmail/v1/users/me";
    private const string Scope = "https://www.googleapis.com/auth/gmail.readonly";
    private const string Query = "from:identity.etihad.com in:anywhere";
    private const string Sender = "identity.etihad.com";

    public GmailOtpProvider(EtihadSettings s) => _s = s;

    public bool Enabled => _s.GmailOtpEnabled;

    private static string CredDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EtihadFlights");
    private string CredPath => string.IsNullOrWhiteSpace(_s.GmailCredPath)
        ? Path.Combine(CredDir, "google-credentials.json")
        : _s.GmailCredPath;
    private static string SeenPath => Path.Combine(CredDir, "otp-seen.json");

    /// <summary>
    /// Poll for the Etihad OTP that arrived at/after <paramref name="sinceEpoch"/>
    /// (epoch seconds). Returns (code, "") on success, or ("", reason) when none
    /// was found within <paramref name="pollSeconds"/>. Never throws.
    /// </summary>
    public async Task<(string code, string error)> FetchAsync(long sinceEpoch, int pollSeconds = 60)
    {
        var deadline = DateTime.Now.AddSeconds(pollSeconds);
        string lastErr = "";
        while (true)
        {
            var (code, err) = await RunOnceAsync(sinceEpoch);
            if (!string.IsNullOrEmpty(code)) return (code, "");
            lastErr = err;
            if (DateTime.Now >= deadline) break;
            await Task.Delay(5000);
        }
        return ("", string.IsNullOrEmpty(lastErr) ? "no OTP found in Gmail yet" : lastErr);
    }

    private sealed record GCal(string client_id, string client_secret, string refresh_token);
    private sealed record Cred(GCal google_calendar);

    private async Task<string> AccessTokenAsync()
    {
        if (!File.Exists(CredPath))
            throw new InvalidOperationException($"missing credentials file {CredPath}");
        var c = JsonSerializer.Deserialize<Cred>(File.ReadAllText(CredPath))
              ?? throw new InvalidOperationException("credentials file has no google_calendar section");
        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["refresh_token"] = c.google_calendar.refresh_token,
            ["client_id"] = c.google_calendar.client_id,
            ["client_secret"] = c.google_calendar.client_secret,
            ["grant_type"] = "refresh_token",
            ["scope"] = Scope,
        });
        var resp = await Http.PostAsync(TokenUrl, content);
        var body = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"token refresh failed {(int)resp.StatusCode}: {Trunc(body, 200)}");
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("access_token").GetString()
               ?? throw new InvalidOperationException("no access_token in response");
    }

    private async Task<string> GmailGetAsync(string token, string path)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, Gmail + "/" + path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var resp = await Http.SendAsync(req);
        var body = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"gmail {path} failed {(int)resp.StatusCode}: {Trunc(body, 200)}");
        return body;
    }

    private static string Trunc(string s, int n) => s.Length <= n ? s : s[..n];

    private static string BodyText(JsonElement payload)
    {
        var sb = new StringBuilder();
        void Walk(JsonElement p)
        {
            if (p.TryGetProperty("body", out var b) && b.TryGetProperty("data", out var d))
            {
                var s = d.GetString();
                if (!string.IsNullOrEmpty(s))
                {
                    try { sb.Append(Encoding.UTF8.GetString(Convert.FromBase64String(s.Replace('-', '+').Replace('_', '/')))); }
                    catch { }
                }
            }
            if (p.TryGetProperty("parts", out var parts) && parts.ValueKind == JsonValueKind.Array)
                foreach (var c in parts.EnumerateArray()) Walk(c);
        }
        Walk(payload);
        return sb.ToString();
    }

    private static HashSet<string> LoadSeen()
    {
        try { return JsonSerializer.Deserialize<HashSet<string>>(File.ReadAllText(SeenPath)) ?? new(); }
        catch { return new(); }
    }

    private static void SaveSeen(HashSet<string> seen)
    {
        try
        {
            Directory.CreateDirectory(CredDir);
            File.WriteAllText(SeenPath, JsonSerializer.Serialize(seen.OrderByDescending(x => x).Take(200)));
        }
        catch { }
    }

    private async Task<(string, string)> RunOnceAsync(long sinceEpoch)
    {
        try
        {
            var token = await AccessTokenAsync();
            var lst = JsonDocument.Parse(await GmailGetAsync(token,
                "messages?q=" + Uri.EscapeDataString(Query) + "&maxResults=25&fields=messages(id,internalDate)")).RootElement;
            var seen = LoadSeen();
            var msgs = lst.GetProperty("messages").EnumerateArray().ToList();
            static long DateOf(JsonElement m) => m.TryGetProperty("internalDate", out var d) ? d.GetInt64() : 0;
            msgs.Sort((a, b) => DateOf(b).CompareTo(DateOf(a)));
            long sinceMs = sinceEpoch * 1000;
            foreach (var m in msgs)
            {
                string id = m.GetProperty("id").GetString() ?? "";
                long when = m.TryGetProperty("internalDate", out var wd) ? wd.GetInt64() : 0;
                if (!seen.Add(id)) continue;                    // already consumed — never again
                if (when != 0 && when < sinceMs) continue;      // older than this login attempt
                var msg = JsonDocument.Parse(await GmailGetAsync(token, $"messages/{id}?format=full")).RootElement;
                var from = "";
                if (msg.GetProperty("payload").TryGetProperty("headers", out var headers))
                    foreach (var h in headers.EnumerateArray())
                        if (h.TryGetProperty("name", out var hn) && hn.GetString()?.Equals("from", StringComparison.OrdinalIgnoreCase) == true)
                            from = h.TryGetProperty("value", out var hv) ? hv.GetString() ?? "" : "";
                if (!from.Contains(Sender)) continue;
                var txt = BodyText(msg.GetProperty("payload"));
                if (!System.Text.RegularExpressions.Regex.IsMatch(txt, @"(?i)(one time password|password is active for)")) continue;
                var mCode = System.Text.RegularExpressions.Regex.Match(txt, @"(?m)^\s*(\d{6})\s*$");
                if (mCode.Success) { SaveSeen(seen); return (mCode.Groups[1].Value, ""); }
                mCode = System.Text.RegularExpressions.Regex.Match(txt, @"(?<!\d)\d{6}(?!\d)");
                SaveSeen(seen);
                if (mCode.Success) return (mCode.Value, "");
            }
            SaveSeen(seen);
            return ("", "no unconsumed OTP in Gmail");
        }
        catch (Exception ex) { return ("", ex.Message); }
    }
}
