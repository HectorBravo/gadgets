using System.IO;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HectorBravo.Gadgets.EtihadFlights;

/// <summary>A cookie captured from the WebView2 login, persisted to disk so the session
/// survives restarts ("Stay signed in" makes these long-lived).</summary>
public record StoredCookie(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("domain")] string Domain,
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("secure")] bool Secure,
    [property: JsonPropertyName("expires")] DateTime? Expires);

[JsonSerializable(typeof(List<StoredCookie>))]
internal partial class CookieJsonContext : JsonSerializerContext;

/// <summary>Persists the login cookies to %APPDATA%\EtihadFlights\cookies.json and rebuilds a
/// CookieContainer from them for the fast HttpClient data refresh.</summary>
public static class CookieVault
{
    private static string Dir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EtihadFlights");
    private static string FilePath => Path.Combine(Dir, "cookies.json");

    public static void Save(List<StoredCookie> cookies)
    {
        Directory.CreateDirectory(Dir);
        var json = JsonSerializer.Serialize(cookies, CookieJsonContext.Default.ListStoredCookie);
        System.IO.File.WriteAllText(FilePath, json);
    }

    public static List<StoredCookie> Load()
    {
        if (!System.IO.File.Exists(FilePath)) return new();
        try
        {
            var json = System.IO.File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize(json, CookieJsonContext.Default.ListStoredCookie) ?? new();
        }
        catch { return new(); }
    }

    public static void Clear()
    {
        if (System.IO.File.Exists(FilePath)) System.IO.File.Delete(FilePath);
    }

    /// <summary>Load persisted cookies into a CookieContainer (skips expired ones).</summary>
    public static CookieContainer ToContainer(List<StoredCookie> cookies)
    {
        var container = new CookieContainer();
        var now = DateTime.Now;
        foreach (var c in cookies)
        {
            if (string.IsNullOrEmpty(c.Name)) continue;
            if (c.Expires.HasValue && c.Expires.Value < now) continue;   // expired
            var ck = new Cookie(c.Name, c.Value)
            {
                Domain = c.Domain.TrimStart('.'),   // no leading dot → domain cookie (matches subdomains)
                Path = string.IsNullOrEmpty(c.Path) ? "/" : c.Path,
                Secure = c.Secure,
                HttpOnly = false,
            };
            if (c.Expires.HasValue) ck.Expires = c.Expires.Value;
            try { container.Add(ck); } catch { /* ignore malformed */ }
        }
        return container;
    }
}
