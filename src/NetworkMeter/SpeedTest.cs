using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>
/// Runs the Ookla "speedtest" CLI (when on the user's PATH) and parses its live, CR-updating
/// stdout so the gadget shows each figure as the CLI prints it: idle latency, download speed +
/// latency-during-download, upload speed + latency-during-upload, server name, ISP and final
/// packet loss. Values are stored under a lock for the UI to read once per second (r12a).
/// </summary>
public sealed class SpeedTest
{
    public sealed class Snap
    {
        public bool Running;
        public bool HasResult;
        public DateTime? LastRunAt;
        public string? Error;
        public string? Server, Isp;
        public double? IdleMs, DownloadMbps, DownloadLatMs, UploadMbps, UploadLatMs, LossPct;
        public string Stage = "";          // "" | "latency" | "download" | "upload"
        public int Progress;               // 0-100 within the current stage
    }

    private readonly object _lock = new();
    private readonly Snap _s = new();
    private Process? _proc;

    private static string? _cachedCli;
    private static bool _cached;

    /// <summary>Full path to speedtest.exe on the user's PATH, or null when not installed.</summary>
    public static string? CliPath()
    {
        if (_cached) return _cachedCli;
        _cached = true;
        try
        {
            // 1) alongside the gadget exe — drop speedtest.exe next to NetworkMeter.exe (r13)
            try
            {
                var own = Path.GetDirectoryName(Environment.ProcessPath);
                if (!string.IsNullOrEmpty(own))
                {
                    var local = Path.Combine(own, "speedtest.exe");
                    if (File.Exists(local)) { _cachedCli = local; return local; }
                }
            }
            catch { /* best effort */ }

            // 2) anywhere on the user's PATH
            var path = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (var raw in path.Split(Path.PathSeparator))
            {
                var dir = raw.Trim().Trim('"');
                if (dir.Length == 0) continue;
                try { var f = Path.Combine(dir, "speedtest.exe"); if (File.Exists(f)) { _cachedCli = f; return f; } }
                catch { /* bad PATH entry */ }
            }
        }
        catch { }
        return _cachedCli;
    }

    public static bool IsAvailable => CliPath() != null;

    public Snap Snapshot() { lock (_lock) return Copy(); }

    private Snap Copy()
    {
        var c = new Snap();
        c.Running = _s.Running; c.HasResult = _s.HasResult; c.LastRunAt = _s.LastRunAt; c.Error = _s.Error;
        c.Server = _s.Server; c.Isp = _s.Isp;
        c.IdleMs = _s.IdleMs; c.DownloadMbps = _s.DownloadMbps; c.DownloadLatMs = _s.DownloadLatMs;
        c.UploadMbps = _s.UploadMbps; c.UploadLatMs = _s.UploadLatMs; c.LossPct = _s.LossPct;
        c.Stage = _s.Stage; c.Progress = _s.Progress;
        return c;
    }

    /// <summary>Start a test. Returns false when the CLI is missing or one is already running.</summary>
    public bool Start()
    {
        var exe = CliPath();
        if (exe == null) return false;
        lock (_lock)
        {
            if (_s.Running) return false;
            ResetLocked();
            _s.Running = true; _s.LastRunAt = null;
        }
        try
        {
            var psi = new ProcessStartInfo(exe, "--progress=yes --accept-license --accept-gdpr -f human-readable")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(exe) ?? Environment.CurrentDirectory,
            };
            var p = Process.Start(psi);
            if (p == null) { lock (_lock) _s.Running = false; return false; }
            _proc = p;
            // IMPORTANT: the Ookla CLI emits every progress refresh terminated by a lone '\r'
            // (carriage return, no '\n'). .NET's BeginOutputReadLine only surfaces lines on
            // '\n'/EOF, so live progress never arrives (verified against a real run — the
            // OutputDataReceived stream stayed empty until the end). We therefore read the raw
            // BaseStream ourselves and split on '\r' and '\n' so the UI sees each ~0.1 s update.
            var outp = Task.Run(() => PumpStream(p.StandardOutput.BaseStream, isErr: false));
            var errp = Task.Run(() => PumpStream(p.StandardError.BaseStream, isErr: true));
            Task.Run(async () =>
            {
                try { await Task.WhenAll(outp, errp); } catch { }
                try { await p.WaitForExitAsync(); } catch { }
                lock (_lock) { _s.Running = false; if (_s.Error == null) _s.LastRunAt = DateTime.Now; }
            });
            return true;
        }
        catch (Exception ex)
        {
            lock (_lock) { _s.Running = false; _s.Error = ex.Message; }
            return false;
        }
    }

    public void Cancel()
    {
        try { if (_proc is { HasExited: false }) _proc.Kill(entireProcessTree: true); }
        catch { }
    }

    private void ResetLocked()
    {
        _s.HasResult = false; _s.Error = null;
        _s.Server = null; _s.Isp = null;
        _s.IdleMs = null; _s.DownloadMbps = null; _s.DownloadLatMs = null;
        _s.UploadMbps = null; _s.UploadLatMs = null; _s.LossPct = null;
        _s.Stage = ""; _s.Progress = 0;
    }

    private static readonly Regex RxServer = new(@"^\s*Server:\s*(.+?)\s*(?:\(id:|$)", RegexOptions.Compiled);
    private static readonly Regex RxIsp = new(@"^\s*ISP:\s*(.+?)\s*$", RegexOptions.Compiled);
    private static readonly Regex RxIdle = new(@"Idle Latency:\s*([\d.,]+)\s*ms", RegexOptions.Compiled);
    private static readonly Regex RxNum = new(@"([\d.,]+)", RegexOptions.Compiled);
    private static readonly Regex RxLat = new(@"latency:\s*([\d.,]+)\s*ms", RegexOptions.Compiled);
    private static readonly Regex RxBareLat = new(@"^[\d.,]+\s+ms\s*\(", RegexOptions.Compiled);
    private static readonly Regex RxPct = new(@"(\d+)\s*%", RegexOptions.Compiled);
    private static readonly Regex RxLoss = new(@"Packet Loss:\s*([\d.,]+)\s*%", RegexOptions.Compiled);

    /// <summary>Read a redirected process stream raw and split it into logical lines on BOTH
    /// '\r' and '\n' (the Ookla CLI refreshes with lone '\r'). Decodes UTF-8 incrementally so a
    /// multi-byte character split across two reads is not mangled.</summary>
    private void PumpStream(System.IO.Stream s, bool isErr)
    {
        var dec = System.Text.Encoding.UTF8.GetDecoder();
        var bytes = new byte[4096];
        var chars = new char[8192];
        var cur = new StringBuilder();
        try
        {
            while (true)
            {
                int n = s.Read(bytes, 0, bytes.Length);
                if (n <= 0) break;
                int cn = dec.GetChars(bytes, 0, n, chars, 0);
                for (int i = 0; i < cn; i++)
                {
                    char ch = chars[i];
                    if (ch == '\r' || ch == '\n')
                    {
                        if (cur.Length > 0)
                        {
                            string line = cur.ToString();
                            cur.Clear();
                            if (isErr)
                            {
                                if (!string.IsNullOrWhiteSpace(line))
                                    lock (_lock) if (_s.Error == null) _s.Error = line.Trim();
                            }
                            else OnLine(line);
                        }
                    }
                    else cur.Append(ch);
                }
            }
            if (cur.Length > 0 && !isErr) OnLine(cur.ToString());   // trailing segment with no terminator
        }
        catch { /* process killed / pipe closed */ }
    }

    private void OnLine(string line)
    {
        var t = line.Trim();
        if (t.Length == 0) return;
        lock (_lock)
        {
            if (t.StartsWith("Server:", StringComparison.OrdinalIgnoreCase))
            {
                var m = RxServer.Match(t);
                if (m.Success) { _s.Server = m.Groups[1].Value.Trim(); _s.HasResult = true; _s.Stage = "latency"; }
            }
            else if (t.StartsWith("ISP:", StringComparison.OrdinalIgnoreCase))
            {
                var m = RxIsp.Match(t);
                if (m.Success) _s.Isp = m.Groups[1].Value.Trim();
            }
            else if (t.StartsWith("Idle Latency", StringComparison.OrdinalIgnoreCase))
            {
                var m = RxIdle.Match(t);
                if (m.Success) { _s.IdleMs = ParseD(m.Groups[1].Value); _s.HasResult = true; }
            }
            else if (t.StartsWith("Download:", StringComparison.OrdinalIgnoreCase))
            {
                var m = RxNum.Match(t, "Download:".Length);
                if (m.Success) _s.DownloadMbps = ParseD(m.Groups[1].Value);
                var lat = RxLat.Match(t);
                if (lat.Success) _s.DownloadLatMs = ParseD(lat.Groups[1].Value);
                var pc = RxPct.Match(t);
                if (pc.Success && int.TryParse(pc.Groups[1].Value, out int pp)) _s.Progress = pp;
                _s.Stage = "download"; _s.HasResult = true;
            }
            else if (t.StartsWith("Upload:", StringComparison.OrdinalIgnoreCase))
            {
                var m = RxNum.Match(t, "Upload:".Length);
                if (m.Success) _s.UploadMbps = ParseD(m.Groups[1].Value);
                var lat = RxLat.Match(t);
                if (lat.Success) _s.UploadLatMs = ParseD(lat.Groups[1].Value);
                var pc = RxPct.Match(t);
                if (pc.Success && int.TryParse(pc.Groups[1].Value, out int pp)) _s.Progress = pp;
                _s.Stage = "upload"; _s.HasResult = true;
            }
            else if (t.StartsWith("Packet Loss", StringComparison.OrdinalIgnoreCase))
            {
                var m = RxLoss.Match(t);
                if (m.Success) { _s.LossPct = ParseD(m.Groups[1].Value); _s.Stage = ""; _s.Progress = 100; }
            }
            else if (RxBareLat.IsMatch(t))
            {
                // the response-latency line printed right after a phase's final summary
                var m = RxNum.Match(t);
                if (m.Success)
                {
                    if (_s.Stage == "upload") _s.UploadLatMs = ParseD(m.Groups[1].Value);
                    else _s.DownloadLatMs = ParseD(m.Groups[1].Value);
                }
            }
        }
    }

    private static double? ParseD(string s)
    {
        s = s.Replace(',', '.').Trim();
        return double.TryParse(s, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : null;
    }
}