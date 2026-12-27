using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;
using System.Threading;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace HectorBravo.Gadgets.EtihadFlights;

/// <summary>Shared WebView2 environment (one user-data folder for the login window + the data hosts,
/// so the "Stay signed in" cookies are shared).</summary>
public static class EtihadWeb
{
    private static CoreWebView2Environment? _env;
    public static string UserDataFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EtihadFlights", "wv2");

    public static async Task<CoreWebView2Environment> EnvAsync()
    {
        if (_env != null) return _env;
        Directory.CreateDirectory(UserDataFolder);
        // The data hosts are hidden/off-screen; Chromium throttles backgrounded pages' JS timers,
        // which stalls Akamai's _abck sensor beacon → API 403. These flags keep the beacon running
        // (the effect Playwright's headed browser had when the capture first worked).
        var opts = new CoreWebView2EnvironmentOptions(
            "--disable-backgrounding-occluded-windows " +
            "--disable-renderer-backgrounding " +
            "--disable-background-timer-throttling");
        _env = await CoreWebView2Environment.CreateAsync(null, UserDataFolder, opts);
        return _env;
    }
}

/// <summary>Fetches Etihad JSON endpoints from inside live WebView2 hosts (same origin, cookies,
/// Akamai trust). A bare HttpClient is hung by Akamai (_abck/bm_sz), so the calls run as fetch().
/// Host _www serves the www.etihad.com endpoint; _dig serves the digital.etihad.com endpoints.</summary>
public class EtihadBrowser
{
    private readonly WebView2 _www = new();
    private readonly WebView2 _ss = new();
    private bool _ready;

    public WebView2 Www => _www;
    public WebView2 Ss => _ss;
    public bool Ready => _ready;

    // _www serves the www.etihad.com endpoint (trips + minting the token); _ss serves the
    // digital.etihad.com endpoints (order + load) from the tokenized booking page — the same
    // context the site uses, so both endpoints validate.
    const string Landing = "https://digital.etihad.com/selfservice/en-ae/ssg-landing-page?initiateLogin=true";

    public async Task InitAsync()
    {
        DebugDump("STAGE:init-start", new FetchResult(true, 200, ""));
        var env = await EtihadWeb.EnvAsync();
        foreach (var w in new[] { _www, _ss })
        {
            await w.EnsureCoreWebView2Async(env);
            Wire(w);
        }
        DebugDump("STAGE:ensured", new FetchResult(true, 200, ""));
        await Task.WhenAll(
            NavigateAsync(_www, "https://www.etihad.com/en-ae/manage"),
            NavigateAsync(_ss, Landing));
        DebugDump("STAGE:navigated", new FetchResult(true, 200, ""));
        await Task.Delay(4000);   // let Akamai sensor telemetry validate
        DebugDump("STAGE:warm", new FetchResult(true, 200, ""));
        _ready = true;
        StartDebugServer();
    }

    // ── Debug command session ────────────────────────────────────────────────
    // A localhost-only HTTP endpoint (active only when ETIHAD_DEBUG=1) so the agent can
    // drive the live WebView2 without rebuild/relaunch cycles:
    //   GET /js?q=<js>&h=www|ss      → ExecuteScriptAsync, returns the raw result
    //   GET /nav?url=<url>&h=www|ss  → navigate that host, returns the new Source
    //   GET /log[?n=<lines>]         → tail of fetch.log
    //   GET /eval?name=<n>&q=<js>    → named-eval scratchpad on host www (state persists in window.__x)
    private System.Net.HttpListener? _dbg;
    private void StartDebugServer()
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            _dbg = new System.Net.HttpListener();
            _dbg.Prefixes.Add("http://127.0.0.1:47831/");
            _dbg.Start();
            _ = Task.Run(async () =>
            {
                while (_dbg.IsListening)
                {
                    System.Net.HttpListenerContext ctx;
                    try { ctx = await _dbg.GetContextAsync(); } catch { break; }
                    string path = ctx.Request.Url?.AbsolutePath ?? "";
                    var q = ctx.Request.QueryString;
                    var ui = System.Windows.Application.Current?.Dispatcher
                             ?? System.Windows.Threading.Dispatcher.CurrentDispatcher;
                    async Task<string> OnUi(Func<Task<string>> f)
                    {
                        // WebView2 objects are UI-thread bound; marshal the call and await the result
                        var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
                        ui.BeginInvoke(async () => { try { tcs.TrySetResult(await f()); } catch (Exception ex) { tcs.TrySetException(ex); } });
                        return await tcs.Task;
                    }
                    string resp;
                    try
                    {
                        resp = path switch
                        {
                            "/js" => await OnUi(() => Exec(q["h"] == "ss" ? _ss : _www, q["q"] ?? "")),
                            "/nav" => await OnUi(async () =>
                            {
                                var h = q["h"] == "ss" ? _ss : _www;
                                await NavigateAsync(h, q["url"] ?? "about:blank", 20000);
                                return h.CoreWebView2?.Source ?? "";
                            }),
                            "/log" => TailLog(int.TryParse(q["n"], out var n) ? n : 40),
                            _ => "etihad-debug: /js?q=&h=www|ss /nav?url=&h= /log?n=",
                        };
                    }
                    catch (Exception ex) { resp = "ERR:" + ex.Message; }
                    var bytes = System.Text.Encoding.UTF8.GetBytes(resp);
                    ctx.Response.ContentType = "text/plain; charset=utf-8";
                    ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
                    ctx.Response.Close();
                }
            });
        }
        catch { /* debug port busy — fine */ }
    }

    private static string TailLog(int lines)
    {
        try
        {
            var f = Path.Combine(Path.GetTempPath(), "etihad_debug", "fetch.log");
            if (!File.Exists(f)) return "(no log)";
            return string.Join("\n", File.ReadLines(f).TakeLast(lines));
        }
        catch (Exception ex) { return "ERR:" + ex.Message; }
    }


    /// <summary>Per-booking cache of the selfservice token (stable for the PNR's lifetime).</summary>
    private readonly Dictionary<string, string> _tokens = new();
    public async Task<string?> GetTokenAsync(string bookingId, bool forceFresh = false)
    {
        if (!forceFresh && _tokens.TryGetValue(bookingId, out var cached)) return cached;
        var token = await CaptureTokenAsync(_www, bookingId);
        if (token != null) _tokens[bookingId] = token;
        return token;
    }

    /// <summary>Mint the selfservice encryptedParameters token by clicking the booking's Manage
    /// control on the manage page and capturing the SPA's navigation URL (#encryptedParameters=…).</summary>
    public async Task<string?> CaptureTokenAsync(WebView2 host, string recordLocator)
    {
        var tcs = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        void TryUrl(string u) { if (u.Contains("encryptedParameters")) tcs.TrySetResult(u); }
        void OnNav(object? s, CoreWebView2NavigationCompletedEventArgs e) => TryUrl(host.CoreWebView2?.Source ?? "");
        void OnSrc(object? s, CoreWebView2SourceChangedEventArgs e) => TryUrl(host.CoreWebView2?.Source ?? "");
        void OnNew(object? s, CoreWebView2NewWindowRequestedEventArgs e) { TryUrl(e.Uri); e.Handled = true; }  // never really open a tab
        host.CoreWebView2.NavigationCompleted += OnNav;
        host.CoreWebView2.SourceChanged += OnSrc;
        host.CoreWebView2.NewWindowRequested += OnNew;

        // click the Manage control of this booking's card (the SPA mints the token and navigates)
        string js = "(function(rl){" +
            "function inCard(el){var p=el;for(var d=0;d<15&&p;d++){if((p.textContent||'').indexOf(rl)>=0)return true;p=p.parentElement;}return false;}" +
            "var ms=[].slice.call(document.querySelectorAll('a,button,[role=button]')).filter(function(e){" +
            "var t=(e.textContent||'').trim();return /manage/i.test(t)&&t.length<12&&e.offsetParent!==null;});" +
            "if(!ms.length)return 'NO_CONTROL';" +
            "var el=ms.filter(inCard)[0]||ms[0];el.click();return 'CLICKED';" +
            "})(" + JsonSerializer.Serialize(recordLocator) + ")";
        string clicked;
        try { clicked = await host.CoreWebView2.ExecuteScriptAsync(js); }
        catch (Exception ex) { clicked = "ERR:" + ex.Message; }
        DebugDump("PROBE:token-click", new FetchResult(true, 200, clicked));

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        cts.Token.Register(() => tcs.TrySetResult(null));
        var url = await tcs.Task;
        host.CoreWebView2.NavigationCompleted -= OnNav;
        host.CoreWebView2.SourceChanged -= OnSrc;
        host.CoreWebView2.NewWindowRequested -= OnNew;

        // if the host itself navigated to the selfservice page, bring it back to /manage (trips fetch needs it)
        var cur = host.CoreWebView2?.Source ?? "";
        if (cur.StartsWith("https://digital.etihad.com"))
            await NavigateAsync(host, "https://www.etihad.com/en-ae/manage");
        if (url == null) return null;
        int i = url.IndexOf("encryptedParameters=");
        if (i < 0) return null;
        var v = url[(i + "encryptedParameters=".Length)..];
        int amp = v.IndexOf('&');
        return amp >= 0 ? v[..amp] : v;
    }

    public async Task ReloadAsync()
    {
        if (!_ready) return;
        await Task.WhenAll(
            NavigateAsync(_www, "https://www.etihad.com/en-ae/manage"),
            NavigateAsync(_ss, Landing));
        await Task.Delay(4000);
    }

    /// <summary>Wipe every Etihad cookie on both hosts + the cached tokens. Used when Akamai has
    /// flagged the session (trips capture keeps failing while logged in): after the nuke, the next
    /// AutoLoginAsync run re-validates the sensor organically during the fresh sign-in flow.</summary>
    public async Task NukeSessionAsync()
    {
        foreach (var w in new[] { _www, _ss })
        {
            try
            {
                var mgr = w.CoreWebView2.CookieManager;
                foreach (var u in new[] { "https://www.etihad.com/", "https://digital.etihad.com/", "https://.etihad.com/" })
                {
                    foreach (var c in await mgr.GetCookiesAsync(u)) mgr.DeleteCookie(c);
                }
            }
            catch { }
        }
        _tokens.Clear();
    }


    private static async Task<string> Exec(WebView2 w, string js)
    {
        try { return await w.CoreWebView2.ExecuteScriptAsync(js); }
        catch (Exception ex) { return "ERR:" + ex.Message; }
    }

    const string SetValueJs =
        "function __set(el,val){var d=Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype,'value').set;" +
        "d.call(el,val);el.dispatchEvent(new Event('input',{bubbles:true}));el.dispatchEvent(new Event('change',{bubbles:true}));}" +
        "function __submit(){var b=[].slice.call(document.querySelectorAll('button,[role=button],input[type=submit]'))" +
        ".filter(function(e){return e.offsetParent!==null&&/^(next|continue|sign in|log ?in|submit|verify|confirm)$/i.test((e.textContent||e.value||'').trim());});" +
        "if(b.length){b[0].click();return 'SUBMIT_BTN';}var f=document.querySelector('form');if(f&&f.requestSubmit){f.requestSubmit();return 'SUBMIT_FORM';}return 'NO_SUBMIT';}";

    /// <summary>Automated sign-in in the login host (_www): email → password → OTP (from
    /// <paramref name="otpProvider"/>). On a FRESH (just-nuked) profile the Akamai sensor validates
    /// organically during this organic flow, so the session is trusted. Best-effort; logs each step.</summary>
    public async Task<bool> AutoLoginAsync(string email, string password, Func<Task<string>> otpProvider, Action<string> log)
    {
        // Swallow any popup window the site requests (never open real tabs)
        void OnNew(object? s, CoreWebView2NewWindowRequestedEventArgs e) { e.Handled = true; }
        _www.CoreWebView2.NewWindowRequested += OnNew;

        // The account sign-in page (verified live): etihadguest/login has input[name=identifier]
        // + input[name='credentials.passcode']; after submit, six input[name=otp] boxes appear.
        await NavigateAsync(_www, "https://www.etihad.com/en-ae/etihadguest/login", 20000);
        await Task.Delay(4000);
        string st = await Exec(_www, "location.href");
        log($"autologin: login page -> {st[..Math.Min(st.Length, 80)]}");

        await Exec(_www, SetValueJs + "(function(e,p){" +
            "var id=document.querySelector('input[name=identifier]');" +
            "var pw=document.querySelector(\"input[name='credentials.passcode']\")||document.querySelector('input[type=password]');" +
            "if(!id||!pw)return 'MISSING';" +
            "__set(id,e);__set(pw,p);" +
            "var b=document.querySelector('button[type=submit]')||document.querySelector('input[type=submit]');" +
            "if(b){b.click();return 'SUBMITTED';}" +
            "var f=id.closest('form');if(f){f.requestSubmit();return 'FORM_SUBMITTED';}" +
            "return 'NO_SUBMIT';})(" + JsonSerializer.Serialize(email) + "," + JsonSerializer.Serialize(password) + ")");
        await Task.Delay(5000);

        bool loggedIn = false;
        for (int step = 0; step < 15; step++)
        {
            string src = _www.CoreWebView2?.Source ?? "";
            // OTP stage: six boxes input[name=otp] (Exec returns JSON-quoted values — strip quotes)
            string bcRaw = (await Exec(_www,
                "String([].slice.call(document.querySelectorAll(\"input[name=otp]\")).filter(function(e){return e.offsetParent!==null;}).length)")).Trim('"');
            int boxes = int.TryParse(bcRaw, out var bcount) ? bcount : 0;
            if (boxes >= 6)
            {
                string code = await otpProvider();
                if (string.IsNullOrEmpty(code)) { log($"login: OTP stage, waiting for code (step {step})"); await Task.Delay(5000); continue; }
                log($"login: fill OTP {code}");
                await Exec(_www, SetValueJs + "(function(c){" +
                    "var boxes=[].slice.call(document.querySelectorAll(\"input[name=otp]\")).filter(function(e){return e.offsetParent!==null;});" +
                    "for(var i=0;i<boxes.length&&i<c.length;i++)__set(boxes[i],c[i]);" +
                    "if(boxes.length)boxes[boxes.length-1].focus();" +
                    "var b=document.querySelector('button[type=submit]')||document.querySelector('input[type=submit]');" +
                    "if(b){b.click();return;}" +
                    "var f=boxes[0]&&boxes[0].closest('form');if(f)f.requestSubmit();})(" + JsonSerializer.Serialize(code) + ")");
                await Task.Delay(6000);
                continue;
            }
            // Done: back on etihad.com outside the real auth pages
            // (note: "?initiateLogin=true" is the post-login landing, not the login page)
            if (src.Contains("etihad.com")
                && !Regex.IsMatch(src, "(?i)/login|etihadguest|okta|oauth|/auth|signin"))
            {
                log($"login: success, on {src[..Math.Min(src.Length, 80)]} @ step {step}");
                loggedIn = true;
                break;
            }
            log($"login: step {step} waiting (src={src[..Math.Min(src.Length, 70)]}, otpBoxes={boxes})");
            await Task.Delay(3000);
        }
        _www.CoreWebView2.NewWindowRequested -= OnNew;

        await ReloadAsync();
        return loggedIn;
    }




    private static Task NavigateAsync(WebView2 wv, string url, int timeoutMs = 12000)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Done(object? s, CoreWebView2NavigationCompletedEventArgs e)
        {
            wv.CoreWebView2.NavigationCompleted -= Done;
            tcs.TrySetResult(e.IsSuccess);
        }
        wv.CoreWebView2.NavigationCompleted += Done;
        // a hung/blocked navigation must not stall init forever
        var timer = new System.Threading.Timer(_ => tcs.TrySetResult(false), null, timeoutMs, System.Threading.Timeout.Infinite);
        wv.CoreWebView2.Navigate(url);
        return tcs.Task.ContinueWith(t => { timer.Dispose(); return t.Result; }, TaskScheduler.Default);
    }

    // returns {ok,status,text} via the postMessage channel (ExecuteScriptAsync won't await async IIFEs)
    // The SPA on /manage issues its OWN upcoming-trips XHR, and the tokenized booking page issues
    // its OWN order XHR — both carry a valid Akamai sensor, so they return real JSON even when a
    // self-issued fetch() is 403'd. We read those SPA-issued bodies instead of self-fetching.
    private readonly Dictionary<string, (string text, long seq)> _cap = new();
    private long _capSeq;
    private readonly Dictionary<string, TaskCompletionSource<FetchResult>> _pending = new();

    private static bool LooksReal(string name, string text)
    {
        text = text.TrimStart();
        if (!text.StartsWith("{")) return false;   // challenge pages start with <!DOCTYPE
        return name switch
        {
            "trips" => text.Contains("\"tripList\""),
            "order" => text.Contains("\"segments\""),
            "flightstatus" => text.Contains("estimatedTime") || text.Contains("\"onds\""),
            "flightload" => text.Contains("abinCounters") || text.Contains("Boarding") || text.Contains("boarding"),
            _ => true,
        };
    }

    private void NoteCapture(string name, string text)
    {
        if (!LooksReal(name, text)) return;
        _cap[name] = (text, ++_capSeq);
    }

    private async Task<FetchResult> AwaitCapture(string name, long sinceSeq, int timeoutMs)
    {
        var deadline = DateTime.Now.AddMilliseconds(timeoutMs);
        while (DateTime.Now < deadline)
        {
            if (_cap.TryGetValue(name, out var c) && c.seq > sinceSeq)
                return new FetchResult(true, 200, c.text);
            await Task.Delay(600);
        }
        return new FetchResult(false, 0, "no SPA " + name + " capture");
    }

    private void Wire(WebView2 host)
    {
        host.CoreWebView2.WebMessageReceived += (_, e) =>
        {
            BrowserMsg? m = null;
            try { m = JsonSerializer.Deserialize(e.WebMessageAsJson, BrowserJsonContext.Default.BrowserMsg); }
            catch { }
            if (m != null && _pending.TryGetValue(m.Id, out var tcs))
                tcs.TrySetResult(new FetchResult(m.Ok, m.Status, m.Text));
        };
        // Passive capture: save the SPA's OWN trusted XHR bodies (order + flight-load + trips) so we
        // learn the real schedule-change field names without self-issuing extra fetches (which Akamai 403s).
        host.CoreWebView2.WebResourceResponseReceived += async (_, e) =>
        {
            try
            {
                var uri = e.Request.Uri;
                LogUrl(uri);                                   // every API-ish URL, even non-ada-services
                if (!uri.Contains("ada-services")) return;     // ignore static assets; keep only API calls
                using var stream = await e.Response.GetContentAsync();
                using var sr = new StreamReader(stream);
                string text = await sr.ReadToEndAsync();
                LogEndpoint(uri, text);
                // flight-status is the operational/estimated-time source (scheduled vs estimated,
                // strikeoutFlag, colour, gate, recomputed duration) — dump it + its request body.
                if (uri.Contains("fetch-flight-status"))
                {
                    CaptureNamed("flightstatus", text);
                    try
                    {
                        using var rq = e.Request.Content;
                        if (rq != null)
                        {
                            using var rsr = new StreamReader(rq);
                            File.AppendAllText(Path.Combine(Path.GetTempPath(), "etihad_debug", "flightstatus_req.txt"),
                                rsr.ReadToEnd() + "\n");
                        }
                    }
                    catch { }
                }
                if (Regex.IsMatch(text, "(?i)07:5|7:50|estimat|operational|schedulechange|delayed|actualarrival|estimatedarrival|newarrival|reaccommodat"))
                    ProbeDelay(uri, text);
                // flight-load: dump the SPA's REQUEST body + key headers so we can see why it answers
                // "Invalid Request" (the response is fine; the request context/params must match).
                if (uri.Contains("flightLoadAndPriority"))
                    DumpLoadRequest(e.Request, text);
                string kind = uri.Contains("/v2/order") ? "order"
                    : uri.Contains("flightLoadAndPriority") ? "flightload"
                    : uri.Contains("fetch-flight-status") ? "flightstatus"
                    : uri.Contains("upcoming-trips") ? "trips" : "";
                if (kind.Length > 0 && LooksReal(kind, text))
                {
                    CaptureDump(uri, text);
                    NoteCapture(kind, text);
                }
                DebugDump("CAPTURED " + uri, new FetchResult(true, 200, text));
            }
            catch { }
        };
    }

    private async Task<FetchResult> FetchAsync(WebView2 host, string url, string bodyJson)
    {
        string id = Guid.NewGuid().ToString("N");
        var tcs = new TaskCompletionSource<FetchResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        string script =
            "var __id=" + JsonSerializer.Serialize(id) + ";(async()=>{try{" +
            "const r=await fetch(" + JsonSerializer.Serialize(url) +
            ",{method:'POST',headers:{'content-type':'application/json','x-client-application':'EYCOM','x-client-channel':'WEB'}," +
            "body:" + JsonSerializer.Serialize(bodyJson) + ",credentials:'include'});" +
            "window.chrome.webview.postMessage({id:__id,ok:r.ok,status:r.status,text:await r.text()});}" +
            "catch(e){window.chrome.webview.postMessage({id:__id,ok:false,status:0,text:String(e)});}})()";
        try { await host.CoreWebView2.ExecuteScriptAsync(script); }
        catch (Exception ex) { _pending.Remove(id); return new FetchResult(false, -1, ex.Message); }
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(25));
        cts.Token.Register(() => tcs.TrySetResult(new FetchResult(false, -1, "fetch timeout")));
        var res = await tcs.Task;
        _pending.Remove(id);
        DebugDump(url, res);
        return res;
    }

    private static void DebugDump(string url, FetchResult r)
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            var line = $"\n===== {DateTime.Now:HH:mm:ss} {url} ok={r.Ok} status={r.Status} =====\n{(r.Text.Length > 6000 ? r.Text[..6000] : r.Text)}\n";
            File.AppendAllText(Path.Combine(dir, "fetch.log"), line);
        }
        catch { }
    }

    // Diagnostic sink: records every endpoint whose body mentions a live/operational time or a
    // delay marker, so we can identify the source of the website's struck-through schedule change.
    private static void ProbeDelay(string uri, string text)
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            var line = $"\n===== {DateTime.Now:HH:mm:ss} {uri} ({text.Length}B) =====\n{(text.Length > 4000 ? text[..4000] : text)}\n";
            File.AppendAllText(Path.Combine(dir, "probe_delay.log"), line);
        }
        catch { }
    }

    // Dump the SPA's OWN flight-load request (body + headers) plus whether the response is real, so
    // we can diff against the known-good manual body and find why the server says "Invalid Request".
    private static void DumpLoadRequest(Microsoft.Web.WebView2.Core.CoreWebView2WebResourceRequest req, string respText)
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            var sb = new System.Text.StringBuilder();
            sb.Append($"\n===== {DateTime.Now:HH:mm:ss} LOAD-REQ =====\n");
            try { foreach (var kv in req.Headers) sb.Append($"{kv.Key}: {kv.Value}\n"); } catch (Exception ex) { sb.Append("HDRS-ERR " + ex.Message + "\n"); }
            try
            {
                if (req.Content != null)
                {
                    using var sr = new StreamReader(req.Content);
                    sb.Append("BODY: " + sr.ReadToEnd() + "\n");
                }
            }
            catch (Exception ex) { sb.Append("BODY-ERR " + ex.Message + "\n"); }
            sb.Append("RESP-IS-JSON: " + respText.TrimStart().StartsWith("{") + "\n");
            File.AppendAllText(Path.Combine(dir, "load_req.log"), sb.ToString());
        }
        catch { }
    }

    private static void LogUrl(string uri)
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            if (!(uri.Contains("/service/") || uri.Contains("/api/") || uri.Contains("ada-services") ||
                  Regex.IsMatch(uri, "(?i)status|flight|operat|schedul|disrupt|delay")))
                return;
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "urls.log"), $"{DateTime.Now:HH:mm:ss} {uri}\n");
        }
        catch { }
    }

    // Log every API endpoint hit (url + first HH:MM times seen) so we can find the operational source.
    private static void LogEndpoint(string uri, string text)
    {
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") == null) return;
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            var seen = new List<string>();
            foreach (Match m in Regex.Matches(text, "\\d{2}:\\d{2}"))
                if (!seen.Contains(m.Value)) { seen.Add(m.Value); if (seen.Count >= 8) break; }
            File.AppendAllText(Path.Combine(dir, "endpoints.log"),
                $"{DateTime.Now:HH:mm:ss} {uri} [{string.Join(",", seen)}]\n");
        }
        catch { }
    }

    // Always-on sink for passively captured (app-issued) endpoint bodies — full body, no truncation,
    // Save a full body under capture_<name>.json (latest wins).
    private static void CaptureNamed(string name, string text)
    {
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, $"capture_{name}.json"), text);
        }
        catch { }
    }

    private static void CaptureDump(string uri, string text)
    {
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            string name = uri.Contains("/v2/order") ? "order"
                : uri.Contains("flightLoadAndPriority") ? "flightload"
                : uri.Contains("upcoming-trips") ? "trips" : "other";
            File.WriteAllText(Path.Combine(dir, $"capture_{name}.json"), text);
        }
        catch { }
    }

    // ── SPA-driven acquisition (Akamai-robust): read the SPA's OWN trusted XHRs. ──

    /// <summary>Fast login-state probe on the already-open /manage page: logged out shows the
    /// "Join or log in" account link; logged in shows the user's trips (no such link). Avoids
    /// burning ~30 s waiting for the trips capture to fail before deciding to log in.</summary>
    public async Task<bool> NeedsLoginAsync()
    {
        for (int i = 0; i < 5; i++)
        {
            string r = await Exec(_www,
                "(function(){var e=[].slice.call(document.querySelectorAll('a,button'))" +
                ".find(function(x){return /join or log ?in/i.test((x.textContent||'').trim());});" +
                "return e?'OUT':'IN';})()");
            if (r.Contains("OUT")) return true;
            if (r.Contains("IN") && i >= 1) return false;   // one retry: the SPA may still be mounting
            await Task.Delay(1500);
        }
        return false;
    }

    /// <summary>Akamai block detector: the challenge/error page (dune background, "Reference #",
    /// "Access Denied") replaces the normal content, so the "Join or log in" probe returns IN
    /// while every API capture keeps failing. Run on the /manage host.</summary>
    public async Task<bool> IsAkamaiBlockedAsync()
    {
        string r = await Exec(_www,
            "(function(){var t=document.body?document.body.innerText:'';" +
            "return /reference #|access denied|request could not be satisfied|akamai/i.test(t)" +
            "||/\\.dune\\b/.test((document.documentElement.innerHTML||'').slice(0,20000))?'BLOCKED':'OK';})()");
        return r.Contains("BLOCKED");
    }


    public async Task<FetchResult> GetTripsViaSpa()
    {
        long before = _cap.TryGetValue("trips", out var v) ? v.seq : 0;
        await NavigateAsync(_www, "https://www.etihad.com/en-ae/manage");
        var r = await AwaitCapture("trips", before, 15000);
        if (r.Ok) { DebugDump("SPA-trips", r); return r; }
        // not captured yet (beacon still warming): re-navigate to re-fire the SPA XHR + beacon
        await Task.Delay(3000);
        await NavigateAsync(_www, "https://www.etihad.com/en-ae/manage");
        r = await AwaitCapture("trips", before, 15000);
        DebugDump("SPA-trips(retry)", r);
        return r;
    }

    public async Task<FetchResult> GetOrderViaSpa(string token, Func<Task<string?>>? refreshToken = null)
    {
        long before = _cap.TryGetValue("order", out var v) ? v.seq : 0;
        await NavigateAsync(_ss, Landing + "#encryptedParameters=" + token);
        await Task.Delay(2500);   // mount + let the SPA issue its order XHR
        if (Environment.GetEnvironmentVariable("ETIHAD_DEBUG") != null) await DumpSsgHtml();  // dev: rendered card HTML
        var r = await AwaitCapture("order", before, 15000);
        if (r.Ok) { DebugDump("SPA-order", r); return r; }
        // Pass 2 (T76): navigating to the SAME tokenized URL is a NO-OP for the SPA — it keeps
        // the previous view and never re-fires the order XHR (2026-12-27: 11 straight cycles
        // captured nothing while GetLoadViaSpa's about:blank remount kept succeeding). Force a
        // real remount, with a FRESH token when one can be fetched — same recipe as the load path.
        if (refreshToken != null)
        {
            try { var fresh = await refreshToken(); if (!string.IsNullOrEmpty(fresh)) token = fresh; } catch { }
        }
        try { await NavigateAsync(_ss, "about:blank", 5000); } catch { }
        await Task.Delay(1500);
        await NavigateAsync(_ss, Landing + "#encryptedParameters=" + token);
        await Task.Delay(2500);
        r = await AwaitCapture("order", before, 15000);
        DebugDump("SPA-order(retry)", r);
        return r;
    }

    /// <summary>The SPA also issues fetch-flight-status on the token page (scheduled vs estimated,
    /// strikeoutFlag, colour, gate, duration). Return the latest captured body if present.</summary>
    public FetchResult? LastFlightStatus()
        => _cap.TryGetValue("flightstatus", out var c) ? new FetchResult(true, 200, c.text) : null;

    /// <summary>Read the SPA's OWN flightLoadAndPriority XHR. The tokenized booking page opens on the
    /// FIRST segment of the PNR (which may be a missed/landed flight with NO load control) — the flight
    /// selector tabs show ONLY route codes ("AUH-MAD AUH-MAD MAD-AUH"), no dates, so switch to the
    /// target segment by its INDEX among the tabs, then click "Flight load and priority" and capture
    /// the trusted response (self-fetch is Akamai-403'd).</summary>
    public async Task<FetchResult> GetLoadViaSpa(string token, int segIndex, Func<Task<string?>>? refreshToken = null)
    {
        long before = _cap.TryGetValue("flightload", out var v) ? v.seq : 0;
        string clicked = "";
        // Outer retry: a cold start can mount only the booking SHELL on the tokenized page
        // (no flight tabs, no load control — seen 2026-12-20 22:35 after a gadget restart).
        // Re-navigate once with a FRESH token before giving up.
        for (int navPass = 0; navPass < 2; navPass++)
        {
            if (navPass > 0 && refreshToken != null)
            {
                try { var fresh = await refreshToken(); if (!string.IsNullOrEmpty(fresh)) token = fresh; } catch { }
            }
            // Force a REAL remount: navigating to the SAME tokenized URL (same token) is a no-op
            // for the SPA — it keeps the previous view (or the bare "Back to your booking" shell),
            // so the flight tabs never appear and the probe fails with NO_TABS. about:blank first.
            if (navPass > 0)
            {
                try { await NavigateAsync(_ss, "about:blank", 5000); } catch { }
                await Task.Delay(1500);
            }
            await NavigateAsync(_ss, Landing + "#encryptedParameters=" + token);
            await Task.Delay(5000);   // mount the booking view + let the beacon validate for staff-travel
        // 1) probe the page state WITHOUT clicking; 2) switch the flight-selector tab when the
        //    target segment isn't shown; 3) click "Flight load and priority" — retrying a few
        //    times, because the first click right after a segment switch can come back
        //    "Invalid Request" (the session needs a beat to settle on the new segment).
        string jsProbe = "(function(){" +
            "window.scrollTo(0, 0);" +
            "var lc=[].slice.call(document.querySelectorAll('a,button,[role=button],div,span')).filter(function(e){" +
            "var t=(e.textContent||'').trim();return t.length<60&&/flight load|load and priority/i.test(t)&&e.offsetParent!==null;});" +
            "if(lc.length)return 'CONTROL_VISIBLE';" +
            "var tabs=[].slice.call(document.querySelectorAll('label,a,button,[role=button],div,span,li')).filter(function(e){" +
            "var t=(e.textContent||'').trim();return t.length<=9&&/^[A-Z]{3}[^A-Z]{1,2}[A-Z]{3}$/.test(t)&&e.offsetParent!==null;});" +
            "tabs=tabs.filter(function(e){return !tabs.some(function(o){return o!==e&&o.contains(e);});});" +
            "var texts=tabs.map(function(e){return (e.textContent||'').trim();}).join('|');" +
            "var idx=" + segIndex + ";" +
            "if(!tabs.length||idx>=tabs.length){" +
            "var cand=[].slice.call(document.querySelectorAll('*')).filter(function(e){" +
            "var t=(e.textContent||'').trim();return t.length>0&&t.length<=40&&/(AUH|MAD)/.test(t)&&e.children.length===0;});" +
            "return 'NO_TABS:'+cand.slice(0,20).map(function(e){return e.tagName+':'+(e.textContent||'').trim();}).join(' ~ ');}" +
            "var el=tabs[idx],r=el.getBoundingClientRect();" +
            "var cx=r.left+r.width/2,cy=r.top+r.height/2;" +
            "['mousedown','mouseup','click'].forEach(function(n){" +
            "el.dispatchEvent(new MouseEvent(n,{bubbles:true,cancelable:true,clientX:cx,clientY:cy}));});" +
            "return 'SWITCHED:'+idx+':'+texts;})()";
        string jsClick = "(function(){" +
            "var lc=[].slice.call(document.querySelectorAll('a,button,[role=button],div,span')).filter(function(e){" +
            "var t=(e.textContent||'').trim();return t.length<60&&/flight load|load and priority/i.test(t)&&e.offsetParent!==null;});" +
            "if(!lc.length)return 'GONE';" +
            "var el=lc[lc.length-1];" +
            "var r=el.getBoundingClientRect();var cx=r.left+r.width/2,cy=r.top+r.height/2;" +
            "['mousedown','mouseup','click'].forEach(function(n){" +
            "el.dispatchEvent(new MouseEvent(n,{bubbles:true,cancelable:true,clientX:cx,clientY:cy}));});" +
            "return 'CLICKED_LOAD';})()";
        int loadClicks = 0;
        var lastLoadClick = DateTime.MinValue;
        // poll up to ~60 s; re-click the load control (max 4x, ≥6 s apart) until a REAL capture lands
        for (int attempt = 0; attempt < 20; attempt++)
        {
            if (_cap.TryGetValue("flightload", out var c0) && c0.seq > before) break;
            try { clicked = await _ss.CoreWebView2.ExecuteScriptAsync(jsProbe); } catch (Exception ex) { clicked = "ERR:" + ex.Message; }
            if (clicked.Contains("CONTROL_VISIBLE"))
            {
                if (loadClicks < 4 && (DateTime.Now - lastLoadClick).TotalSeconds >= 6)
                {
                    loadClicks++;
                    lastLoadClick = DateTime.Now;
                    try { clicked = await _ss.CoreWebView2.ExecuteScriptAsync(jsClick); } catch { }
                }
                await Task.Delay(2500);
                continue;
            }
            // SWITCHED / NO_TABS / ERR — wait for the view to settle, then probe again
            await Task.Delay(3000);
        }
        if (_cap.TryGetValue("flightload", out var cf) && cf.seq > before) { clicked = "CLICKED_LOAD+CAPTURED"; break; }
        } // navPass
        // The load view opens with CACHED counters (proven 2026-12-21 00:12: accepted stuck at
        // 305 for 20+ min while the site showed more). The site only fetches live numbers when
        // the refresh control inside the load panel is clicked — so after the first capture,
        // click it and wait for a SECOND flightload XHR; that response is the fresh one.
        string refreshNote = "";
        if (_cap.TryGetValue("flightload", out var fc1) && fc1.seq > before)
        {
            string jsRefresh = "(function(){" +
                "var cand=[].slice.call(document.querySelectorAll('button,[role=button],a,span,div,i,svg')).filter(function(e){" +
                "if(e.offsetParent===null)return false;" +
                "var s=((e.getAttribute&&(e.getAttribute('aria-label')||'')+' '+(e.getAttribute('title')||'')+' '+(e.className&&e.className.baseVal!==undefined?e.className.baseVal:e.className)||'')+' '+(e.textContent||'')).toLowerCase();" +
                "return /refresh|update|actualizar|aktualisier/.test(s)&&s.length<80;});" +
                "if(!cand.length)return 'NO_REFRESH_CONTROL';" +
                "var el=cand[cand.length-1];" +
                "var r=el.getBoundingClientRect();var cx=r.left+r.width/2,cy=r.top+r.height/2;" +
                "['mousedown','mouseup','click'].forEach(function(n){el.dispatchEvent(new MouseEvent(n,{bubbles:true,cancelable:true,clientX:cx,clientY:cy}));});" +
                "return 'CLICKED_REFRESH:'+cand.length;})()";
            try { refreshNote = await _ss.CoreWebView2.ExecuteScriptAsync(jsRefresh); } catch (Exception ex) { refreshNote = "ERR:" + ex.Message; }
            if (refreshNote.Contains("CLICKED_REFRESH"))
            {
                long firstSeq = fc1.seq;
                // wait up to ~15 s for the refresh XHR to land
                for (int i = 0; i < 15; i++)
                {
                    await Task.Delay(1000);
                    if (_cap.TryGetValue("flightload", out var fc2) && fc2.seq > firstSeq) { refreshNote += "+NEW"; break; }
                }
            }
        }
        // always record the probe outcome (not only under ETIHAD_DEBUG) so live runs are diagnosable
        try
        {
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "load_probe.log"),
                $"===== {DateTime.Now:HH:mm:ss} seg={segIndex} => {clicked} refresh={refreshNote}\n");
        }
        catch { }
        DebugDump("PROBE:load-click", new FetchResult(true, 200, clicked));
        if (!clicked.Contains("CLICKED_LOAD"))
        {
            // diagnostic: dump the page's visible text + all button-ish labels so we can see
            // what the booking view actually offered when the control was missing
            try
            {
                string txt = await _ss.CoreWebView2.ExecuteScriptAsync(
                    "(document.body.innerText||'').replace(/\\s+/g,' ').slice(0,4000)");
                string labels = await _ss.CoreWebView2.ExecuteScriptAsync(
                    "JSON.stringify([].slice.call(document.querySelectorAll('a,button,[role=button]'))" +
                    ".map(function(e){return (e.textContent||'').trim();}).filter(function(t){return t.length>0&&t.length<80;})" +
                    ".filter(function(t,i,a){return a.indexOf(t)===i;}).slice(0,80))");
                var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, "load_page_text.txt"), txt ?? "");
                File.AppendAllText(Path.Combine(dir, "load_page_text.txt"), "\n--- LABELS ---\n" + (labels ?? ""));
            }
            catch { }
        }
        var r = await AwaitCapture("flightload", before, 20000);
        DebugDump("SPA-load", r);
        return r;
    }

    // Dump the tokenized page's rendered HTML + any inline JSON state so we can locate the
    // operational (delayed) times that the booking order endpoint does not expose.
    private async Task DumpSsgHtml()
    {
        try
        {
            string html = await _ss.CoreWebView2.ExecuteScriptAsync(
                "document.documentElement.outerHTML");
            var dir = Path.Combine(Path.GetTempPath(), "etihad_debug");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "ssg_html.html"), html ?? "");
            // also dump window.__INITIAL_STATE__ / any global JSON blob the SPA may cache
            string state = await _ss.CoreWebView2.ExecuteScriptAsync(
                "JSON.stringify(Object.keys(window).filter(function(k){return /state|data|nuxt|__|preload|initial/i.test(k);}))");
            File.AppendAllText(Path.Combine(dir, "ssg_html.html"), "\n<!-- GLOBALS " + state + " -->\n");
        }
        catch { }
    }

    public Task<FetchResult> GetTrips() =>
        Throttle(Retry(_www, "https://www.etihad.com/en-ae/manage",
            "https://www.etihad.com/ada-services/trip-store/web/v2/upcoming-trips",
            JsonSerializer.Serialize(new { currentPage = 1, pageSize = 5, type = "soft", language = "en" })));

    // The staff-travel endpoint validates the booking context: the selfservice host must be on the
    // tokenized booking page AND in the flight-load view (as when the user clicks it), or it answers
    // "Invalid Request". Navigate to the token page, then click through to the flight-load view.
    public async Task PrepareSsHostAsync(string token)
    {
        await NavigateAsync(_ss, Landing + "#encryptedParameters=" + token);
        await Task.Delay(2500);   // let the tokenized booking page mount + warm its beacon
    }

    public Task<FetchResult> GetLoad(string bodyJson, string token) =>
        Throttle(Retry(_ss, Landing + "#encryptedParameters=" + token,
            "https://digital.etihad.com/ada-services/staff-travel-service/service/staff-travel/v4/flightLoadAndPriority", bodyJson));

    public Task<FetchResult> GetOrder(string bodyJson) =>
        Throttle(Retry(_ss, Landing,
            "https://digital.etihad.com/ada-services/bff-pnr-retrieval/service/gateway-orchestrator/v2/order?segmentsWithCoach=true", bodyJson));

    // Serialize every request and keep a clear gap after each COMPLETES before the next starts —
    // parallel/burst requests make Akamai withhold data for some endpoints.
    private static readonly SemaphoreSlim _gate = new(1, 1);
    private static DateTime _lastReq = DateTime.MinValue;
    private static readonly TimeSpan Spacing = TimeSpan.FromSeconds(3);
    private static async Task<FetchResult> Throttle(Task<FetchResult> task)
    {
        await _gate.WaitAsync();
        try
        {
            var since = DateTime.Now - _lastReq;
            if (since < Spacing) await Task.Delay(Spacing - since);
            var r = await task;
            _lastReq = DateTime.Now;
            return r;
        }
        finally { _gate.Release(); }
    }

    // Akamai (_abck) needs a fully-interactive page + sensor beacon; a 403 HTML challenge means it has
    // not validated. On the single retry, re-navigate the host (re-runs the beacon) then refetch.
    private async Task<FetchResult> Retry(WebView2 host, string navUrl, string url, string bodyJson)
    {
        FetchResult r = new(false, -1, "");
        for (int attempt = 0; attempt < 3; attempt++)
        {
            if (attempt > 0) { await NavigateAsync(host, navUrl); await Task.Delay(5000); }
            r = await FetchAsync(host, url, bodyJson);
            if (r.Ok) return r;
            if (r.Status is not (403 or 429 or -1)) return r;   // 401/422/etc → not transient, stop
        }
        return r;
    }
}

public record FetchResult(
    [property: JsonPropertyName("ok")] bool Ok,
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("text")] string Text);

public record BrowserMsg(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("ok")] bool Ok,
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("text")] string Text);

[JsonSerializable(typeof(FetchResult))]
[JsonSerializable(typeof(BrowserMsg))]
internal partial class BrowserJsonContext : JsonSerializerContext;
