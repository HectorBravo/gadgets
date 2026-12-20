using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;

namespace HectorBravo.Gadgets.EtihadFlights;

/// <summary>
/// API client for Etihad. Auth is cookie-based: login is done in a WebView2 (Okta), the
/// resulting cookies are injected here, and the 3 JSON endpoints are called with them.
/// A 401/403 sets <see cref="NeedsLogin"/>.
/// </summary>
public class EtihadApiClient
{
    private HttpClient _http = null!;

    public bool NeedsLogin { get; private set; }
    public bool IsLoggedIn { get; private set; }

    public EtihadApiClient()
    {
        Build(new CookieContainer());
    }

    /// <summary>Replace the session cookies (after a WebView2 login) and rebuild the client.</summary>
    public void SetCookies(CookieContainer cookies, bool loggedIn = true)
    {
        NeedsLogin = false;
        IsLoggedIn = loggedIn;
        Build(cookies);
    }

    public void MarkLoggedOut() { NeedsLogin = true; IsLoggedIn = false; }

    private void Build(CookieContainer cookies)
    {
        _http?.Dispose();
        var handler = new HttpClientHandler { CookieContainer = cookies, UseCookies = true };
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
        _http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        _http.DefaultRequestHeaders.Add("X-Client-Application", "EYCOM");
        _http.DefaultRequestHeaders.Add("X-Client-Channel", "WEB");
    }

    private bool Ok(HttpResponseMessage resp)
    {
        if (resp.IsSuccessStatusCode) return true;
        int code = (int)resp.StatusCode;
        if (code is 401 or 403) NeedsLogin = true;
        return false;
    }

    public async Task<TripsResponse?> GetTripsAsync()
    {
        var body = new { currentPage = 1, pageSize = 5, type = "soft", language = "en" };
        var msg = new HttpRequestMessage(HttpMethod.Post, "https://www.etihad.com/ada-services/trip-store/web/v2/upcoming-trips");
        msg.Content = JsonContent.Create(body);
        msg.Headers.Referrer = new Uri("https://www.etihad.com/en-ae/manage");
        var resp = await _http.SendAsync(msg);
        if (!Ok(resp)) return null;
        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.TripsResponse);
    }

    public async Task<FlightLoadResponse?> GetFlightLoadAsync(
        string lastName, string recordLocator, string carrier,
        string flightNumber, string departureDate, string originAirportCode)
    {
        var body = new
        {
            lastName = lastName.ToUpperInvariant(),
            recordLocator,
            source = "MYB",
            lang = "en",
            carrier,
            flightNumber,
            departureDate,
            originAirportCode,
            updatedBusinessListingFlag = true
        };
        var msg = new HttpRequestMessage(HttpMethod.Post,
            "https://digital.etihad.com/ada-services/staff-travel-service/service/staff-travel/v4/flightLoadAndPriority");
        msg.Content = JsonContent.Create(body);
        msg.Headers.Referrer = new Uri("https://digital.etihad.com/selfservice/en-ae/ssg-landing-page?initiateLogin=true");
        var resp = await _http.SendAsync(msg);
        if (!Ok(resp)) return null;
        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.FlightLoadResponse);
    }

    /// <summary>Order detail (terminal, times, aircraft, cabin). Body = encryptedData from the trips list.</summary>
    public async Task<OrderResponse?> GetOrderAsync(string encryptedParameters)
    {
        var body = new { encryptedParameters, language = "en" };
        var msg = new HttpRequestMessage(HttpMethod.Post,
            "https://digital.etihad.com/ada-services/bff-pnr-retrieval/service/gateway-orchestrator/v2/order?segmentsWithCoach=true");
        msg.Content = JsonContent.Create(body);
        msg.Headers.Referrer = new Uri("https://digital.etihad.com/selfservice/en-ae/ssg-landing-page?initiateLogin=true");
        var resp = await _http.SendAsync(msg);
        if (!Ok(resp)) return null;
        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.OrderResponse);
    }


    // ── Fixture loading (dev mode) ──

    public static TripsResponse LoadTripsFixture()
    {
        var json = ReadFixture("upcoming-trips.json");
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.TripsResponse)!;
    }

    public static FlightLoadResponse? LoadFlightLoadFixture()
    {
        try { var json = ReadFixture("flightLoadAndPriority.json");
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.FlightLoadResponse); }
        catch { return null; }   // no load fixture captured (e.g. only staff flights with open check-in have one)
    }

    public static OrderResponse LoadOrderFixture()
    {
        var json = ReadFixture("order.json");
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.OrderResponse)!;
    }

    public static FlightStatusResponse LoadFlightStatusFixture()
    {
        var json = ReadFixture("flightstatus.json");
        return JsonSerializer.Deserialize(json, ApiJsonContext.Default.FlightStatusResponse)!;
    }

    private static string ReadFixture(string name)
    {
        // dev override: a fixtures\<name> next to the exe wins, so data can be swapped live
        var local = System.IO.Path.Combine(AppContext.BaseDirectory, "fixtures", name);
        if (File.Exists(local)) return File.ReadAllText(local);
        var asm = Assembly.GetExecutingAssembly();
        var resource = asm.GetManifestResourceNames().First(n => n.EndsWith(name));
        using var stream = asm.GetManifestResourceStream(resource)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
