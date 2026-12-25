using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// GitHub Releases update notifier (pattern ported from nvidia_app's
/// UpdateService). Tags look like "&lt;gadget&gt;/&lt;yyyyMMdd_HHmm&gt;"; a release
/// published after our exe was built means "update available". Applying one:
/// download zip → verify → PowerShell swap-helper waits for exit, backs up,
/// extracts over the app dir, relaunches.
/// </summary>
public sealed class UpdateService
{
    private const string RepoApi = "https://api.github.com/repos/HectorBravo/gadgets";
    private static readonly HttpClient Http = CreateHttp();

    private readonly string _gadget;   // e.g. "cpu-meter"
    private readonly string _exeName;  // e.g. "CpuMeter.exe"

    public UpdateService(string gadget, string exeName)
    {
        _gadget = gadget;
        _exeName = exeName;
    }

    public sealed record UpdateInfo(DateTime PublishedUtc, string DownloadUrl, string Tag);

    private static HttpClient CreateHttp()
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("RustGadgets-updater");
        http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        var token = GitHubToken();
        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return http;
    }

    private static string? _cachedToken;
    private static string? GitHubToken()
    {
        if (_cachedToken != null) return _cachedToken == "" ? null : _cachedToken;
        try
        {
            foreach (var name in new[] { "GITHUB_TOKEN", "GH_TOKEN" })
            {
                var t = Environment.GetEnvironmentVariable(name);
                if (!string.IsNullOrWhiteSpace(t)) { _cachedToken = t.Trim(); return _cachedToken; }
            }
            var psi = new ProcessStartInfo("gh", "auth token")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = Process.Start(psi);
            if (p != null && p.WaitForExit(3000) && p.ExitCode == 0)
            {
                var t = p.StandardOutput.ReadToEnd().Trim();
                if (!string.IsNullOrWhiteSpace(t)) { _cachedToken = t; return _cachedToken; }
            }
        }
        catch { /* stay anonymous */ }
        _cachedToken = "";
        return null;
    }

    /// <summary>
    /// Path of the running executable — single-file safe. Assembly.Location is EMPTY in
    /// single-file publishes (crashed every bin\ gadget on the 5 s footer timer, r9), so
    /// try ProcessPath first, then MainModule, and fall back to BaseDirectory (never "").
    /// </summary>
    public static string AppExePath
    {
        get
        {
            try
            {
                if (!string.IsNullOrEmpty(Environment.ProcessPath)) return Environment.ProcessPath!;
                var loc = System.Reflection.Assembly.GetExecutingAssembly().Location;
                if (!string.IsNullOrEmpty(loc)) return loc;
                using var pm = System.Diagnostics.Process.GetCurrentProcess().MainModule;
                if (pm != null && !string.IsNullOrEmpty(pm.FileName)) return pm.FileName;
            }
            catch { /* fall through */ }
            return AppContext.BaseDirectory;
        }
    }

    /// <summary>Directory that contains the running executable.</summary>
    public static string AppDir
    {
        get
        {
            var p = AppExePath;
            try { if (File.Exists(p)) return Path.GetDirectoryName(p) ?? AppContext.BaseDirectory; }
            catch { }
            return Directory.Exists(p) ? p : AppContext.BaseDirectory;
        }
    }

    /// <summary>Build stamp = LastWriteTime of the running exe (release.ps1 stamps it).
    /// NEVER throws: MinValue when the stamp cannot be read (empty/path issues).</summary>
    public static DateTime BuildStamp
    {
        get
        {
            try
            {
                var p = AppExePath;
                if (File.Exists(p)) return new FileInfo(p).LastWriteTime;
                if (Directory.Exists(p)) return new DirectoryInfo(p).LastWriteTime;
            }
            catch { }
            return DateTime.MinValue;
        }
    }

    /// <summary>Release tag EMBEDDED into the running binary at publish time (as its
    /// AssemblyInformationalVersion), e.g. "cpu-meter/20261213_1648". Null for legacy
    /// builds that were stamped only by file mtime. This is the timezone-proof build
    /// identity used by CheckAsync — it replaces the fragile mtime comparison.</summary>
    public static string? BuildTag
    {
        get
        {
            try
            {
                var iv = System.Reflection.Assembly.GetEntryAssembly()?
                    .GetCustomAttribute<System.Reflection.AssemblyInformationalVersionAttribute>()?
                    .InformationalVersion;
                if (string.IsNullOrWhiteSpace(iv)) return null;
                int plus = iv.IndexOf('+');          // strip any "+<scmsha>" suffix
                if (plus >= 0) iv = iv.Substring(0, plus);
                iv = iv.Trim();
                return iv.Length > 0 ? iv : null;
            }
            catch { return null; }
        }
    }

    /// <summary>True if the most recent CheckAsync could NOT reach GitHub (network/timeout/
    /// HTTP error). A null result AFTER a failure means "unknown", NOT "up to date". The manual
    /// ⟳ uses this to tell "couldn't check" apart from "you are up to date" (r55).</summary>
    public bool LastCheckFailed { get; private set; }

    /// <summary>Newest release for THIS gadget newer than our embedded build tag, else null.
    /// Sets LastCheckFailed=true and returns null on any network/HTTP failure, so callers must
    /// NOT treat a null-after-failure as "up to date".</summary>
    /// <summary>True when the auto-update machinery must stay OFF for this process — set via
    /// the `--no-auto-update` / `--no-update-check` command-line flag or the GADGET_NO_AUTO_UPDATE
    /// env var. Used by agents/tests: without it, launching a locally-built exe whose embedded tag
    /// differs from the newest GitHub release makes it immediately download + self-install that
    /// release, silently reverting the local build in bin\. See README "Testing a local build".
    /// The GitHub releases list is CDN-cached ~60 s after publishing: right after a publish, an
    /// unflagged launch can see the PREVIOUS release as "newer" and download it — use a flag for
    /// the first minute after publishing.</summary>
    public static bool NoAutoUpdate =>
        Environment.GetEnvironmentVariable("GADGET_NO_AUTO_UPDATE") is "1" or "true"
        || Array.Exists(Environment.GetCommandLineArgs(),
                        a => string.Equals(a, "--no-auto-update", StringComparison.OrdinalIgnoreCase)
                          || string.Equals(a, "--no-update-check", StringComparison.OrdinalIgnoreCase));

    public async Task<UpdateInfo?> CheckAsync(CancellationToken ct = default)
    {
        LastCheckFailed = false;

        // Retry once on a transient failure (a 5xx blip or momentary drop); otherwise a normal
        // connection hiccup would be misread as "no update".
        HttpResponseMessage? resp = null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                resp = await Http.GetAsync($"{RepoApi}/releases?per_page=100", ct).ConfigureAwait(false);
                if (resp.IsSuccessStatusCode) break;
            }
            catch (OperationCanceledException) { throw; }
            catch { resp = null; }
            if (attempt == 0)
            {
                resp?.Dispose(); resp = null;
                try { await Task.Delay(TimeSpan.FromSeconds(3), ct).ConfigureAwait(false); }
                catch (OperationCanceledException) { throw; }
            }
        }

        if (resp == null || !resp.IsSuccessStatusCode)
        {
            resp?.Dispose();
            LastCheckFailed = true;   // could NOT reach GitHub → unknown, not "up to date"
            return null;
        }

        using (resp)
        {
            try
            {
                await using var stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                {
                    LastCheckFailed = true;   // unexpected body after a 200 → treat as failed
                    return null;
                }

                DateTime? bestPublished = null;
                string? bestTag = null, bestUrl = null;

                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (!el.TryGetProperty("tag_name", out var tagEl)) continue;
                    var tag = tagEl.GetString();
                    if (tag == null || !tag.StartsWith(_gadget + "/", StringComparison.Ordinal)) continue;

                    DateTime published = DateTime.MinValue;
                    if (!el.TryGetProperty("published_at", out var pa) || pa.ValueKind != JsonValueKind.String)
                        el.TryGetProperty("created_at", out pa);
                    if (pa.ValueKind == JsonValueKind.String &&
                        DateTimeOffset.TryParse(pa.GetString(), out var parsed))
                        published = parsed.UtcDateTime;

                    if ((bestPublished == null || published > bestPublished) &&
                        el.TryGetProperty("assets", out var assets) &&
                        assets.ValueKind == JsonValueKind.Array && assets.GetArrayLength() > 0 &&
                        assets[0].TryGetProperty("browser_download_url", out var dl) &&
                        dl.ValueKind == JsonValueKind.String)
                    {
                        bestPublished = published;
                        bestTag = tag;
                        bestUrl = dl.GetString();
                    }
                }

                // No release for this gadget at all → nothing to compare against; genuine, NOT a failure.
                if (bestPublished == null || bestUrl == null) return null;

                // Version-string comparison (r52, timezone-proof): up to date iff the embedded tag
                // equals the newest release tag for the gadget. Legacy (untagged) builds fall back to
                // the old mtime heuristic.
                string? myTag = BuildTag;
                if (!string.IsNullOrEmpty(myTag))
                {
                    if (string.Equals(bestTag, myTag, StringComparison.Ordinal)) return null; // up to date
                }
                else
                {
                    DateTime build = BuildStamp.ToUniversalTime();
                    if (Math.Abs((bestPublished.Value - build).TotalMinutes) < 30) return null;
                }

                return new UpdateInfo(bestPublished.Value, bestUrl, bestTag!);
            }
            catch (OperationCanceledException) { throw; }
            catch
            {
                LastCheckFailed = true;   // read/parse failure → unknown, not "up to date"
                return null;
            }
        }
    }

    /// <summary>
    /// Downloads + verifies the zip, stages the swap helper and shuts the app down.
    /// Throws before shutdown on any failure.
    /// </summary>
    public async Task DownloadAndApplyAsync(UpdateInfo info, CancellationToken ct = default)
    {
        var tag = info.Tag.Replace('/', '_');
        var temp = Path.GetTempPath();
        var zipPath = Path.Combine(temp, $"{_gadget}-update-{tag}.zip");
        var scriptPath = Path.Combine(temp, $"{_gadget}-update.ps1");

        using (var resp = await Http.GetAsync(info.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
        {
            resp.EnsureSuccessStatusCode();
            await using var src = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            await using var dst = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await src.CopyToAsync(dst, ct).ConfigureAwait(false);
        }

        // verify the zip contains our exe before touching anything
        using (var zip = ZipFile.OpenRead(zipPath))
        {
            bool hasExe = false;
            foreach (var entry in zip.Entries)
            {
                var name = entry.FullName;
                if (name.Contains("..", StringComparison.Ordinal) || Path.IsPathRooted(name) || name.Contains(':'))
                    throw new InvalidDataException($"Unsafe entry in update zip: {name}");
                if (string.Equals(Path.GetFileName(name), _exeName, StringComparison.OrdinalIgnoreCase))
                    hasExe = true;
            }
            if (!hasExe) throw new InvalidDataException($"Update zip does not contain {_exeName}.");
        }

        var appDir = AppDir;   // single-file safe (Assembly.Location is empty there)
        var backupDir = Path.Combine(temp, $"{_gadget}-backup-{tag}");
        var pid = Environment.ProcessId;

        static string Esc(string s) => s.Replace("'", "''");
        var script =
            "$ErrorActionPreference='Stop'\n" +
            $"$appPid={pid}\n" +
            $"$zip='{Esc(zipPath)}'\n" +
            $"$appDir='{Esc(appDir)}'\n" +
            $"$backup='{Esc(backupDir)}'\n" +
            "$deadline=(Get-Date).AddSeconds(60)\n" +
            "while((Get-Date) -lt $deadline){ if(-not (Get-Process -Id $appPid -ErrorAction SilentlyContinue)){break}; Start-Sleep -Milliseconds 500 }\n" +
            "Start-Sleep -Milliseconds 1000\n" +
            "New-Item -ItemType Directory -Force -Path $backup | Out-Null\n" +
            "Get-ChildItem -LiteralPath $appDir -Include *.exe,*.dll,*.json -File | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $backup -Force }\n" +
            "Expand-Archive -LiteralPath $zip -DestinationPath $appDir -Force\n" +
            $"Start-Process -FilePath (Join-Path $appDir '{_exeName}') -WorkingDirectory $appDir\n" +
            $"Remove-Item -LiteralPath '{Esc(scriptPath)}' -ErrorAction SilentlyContinue\n";
        await File.WriteAllTextAsync(scriptPath, script, ct).ConfigureAwait(false);

        var psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        if (Process.Start(psi) == null)
            throw new InvalidOperationException("Could not start the update helper.");

        System.Windows.Application.Current?.Dispatcher.Invoke(
            () => System.Windows.Application.Current.Shutdown());
    }
}
