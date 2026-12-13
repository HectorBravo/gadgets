using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace HectorBravo.Gadgets.DrivesMeter;

/// <summary>Outcome of one per-drive sequential benchmark run.</summary>
internal sealed class DriveSpeedResult
{
    public bool Ok;
    public bool Cancelled;
    public string? Error;
    public long FileBytes;
    public double ReadAvg, WriteAvg;

    /// <summary>Instantaneous MB/s, one entry per second of the READ phase. Populated
    /// while the test runs so the block can paint a live graph (the point of the
    /// feature: a drive that starts fast and throttles is visible at a glance).</summary>
    public List<double> ReadPerSec = new();

    /// <summary>Instantaneous MB/s, one entry per second of the WRITE phase.</summary>
    public List<double> WritePerSec = new();
}

/// <summary>
/// Sequential read/write disk benchmark for one volume — the CrystalDiskMark method,
/// reduced to SEQ only (the user's request: no 4 K random workloads).
///
/// Why a small file still measures a 7 GB/s drive honestly: the file is opened with
/// FILE_FLAG_NO_BUFFERING, which bypasses the Windows System Cache Manager, so every
/// read really reaches the device and the SAME file is looped over and over (a 1 GiB
/// file looped for 30 s at 7 GB/s moves ~210 GB). Without that flag, a file smaller
/// than RAM would be served from cache and report flattering nonsense.
///
/// FILE_FLAG_WRITE_THROUGH makes a completed write mean "committed to the device", and
/// the payload is pseudo-random so a drive cannot inflate numbers via compression.
/// Neither flag needs administrator rights — only sector alignment (buffer address,
/// file offset and transfer size all multiples of the sector size), which the 1 MiB
/// blocks and 4 KiB-aligned buffers satisfy.
///
/// A single synchronous thread of 1 MiB sequential reads tops out below Gen4 NVMe
/// speed, so each phase is split into a few parallel streams over disjoint file
/// regions — still strictly sequential per stream, just enough concurrency to keep the
/// device's own queue busy (CrystalDiskMark's T factor).
/// </summary>
internal static class DriveSpeedTest
{
    // ── Win32 ──────────────────────────────────────────────────────────────────
    private const uint GENERIC_READ = 0x80000000, GENERIC_WRITE = 0x40000000;
    private const uint FILE_SHARE_READ = 0x00000001, FILE_SHARE_WRITE = 0x00000002;
    private const uint CREATE_ALWAYS = 2, OPEN_EXISTING = 3;
    private const uint FILE_ATTRIBUTE_NORMAL = 0x80;
    private const uint FILE_FLAG_WRITE_THROUGH = 0x80000000;
    private const uint FILE_FLAG_NO_BUFFERING = 0x20000000;
    private const uint FILE_FLAG_SEQUENTIAL_SCAN = 0x08000000;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateFileW(string name, uint access, uint share,
        IntPtr secAttrs, uint disp, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadFile(IntPtr h, IntPtr buf, uint toRead, out uint read, IntPtr overlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteFile(IntPtr h, IntPtr buf, uint toWrite, out uint written, IntPtr overlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr h);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetEndOfFile(IntPtr h);

    // ── tuning ─────────────────────────────────────────────────────────────────
    public const int SecondsPerPhase = 30;      // user request: 30 s read + 30 s write
    public const int BlockSize = 1 << 20;       // 1 MiB sequential blocks (4 KiB aligned)
    private const int Streams = 4;              // parallel sequential streams
    private const int Align = 4096;             // >= any real sector size (512 B or 4 KiB)

    /// <summary>Temp-file size. Throughput does not depend on it (the file is looped), so
    /// it is chosen purely to respect free space: a 32 GB stick and a 2 TB NVMe both work.
    /// <paramref name="mbOverride"/> comes from Options (0 = automatic).</summary>
    internal static long ChooseSizeMb(string letter, int mbOverride)
    {
        long free;
        try { free = new DriveInfo(letter).AvailableFreeSpace; } catch { free = 0; }

        long want = mbOverride > 0 ? (long)mbOverride * 1024 * 1024
                                   : Math.Min(1024L * 1024 * 1024, Math.Max(free / 8, 128L * 1024 * 1024));
        // keep the volume usable: never take more than a quarter of what is free
        long ceiling = free > 0 ? Math.Max(128L * 1024 * 1024, free / 4) : 1024L * 1024 * 1024;
        long size = Math.Clamp(want, 128L * 1024 * 1024, ceiling);
        return size - size % BlockSize;         // exact multiple of the block
    }

    /// <summary>Runs the whole benchmark on <paramref name="letter"/>: create + pre-fill the
    /// temp file, then a 30 s sequential READ phase and a 30 s sequential WRITE phase.
    /// <paramref name="onSample"/> fires once per second per phase (isRead, MB/s) from a
    /// worker thread — the caller marshals it to the UI. The temp file is always deleted.</summary>
    public static Task<DriveSpeedResult> RunAsync(string letter, int sizeMbOverride,
        Action<bool, double>? onSample, CancellationToken token) => Task.Run(() =>
    {
        var r = new DriveSpeedResult();
        string? path = null;
        try
        {
            long size = ChooseSizeMb(letter, sizeMbOverride);
            r.FileBytes = size;

            // The root of most volumes (notably C:\) is not writable for standard users,
            // so writable candidates are probed in order.
            string[] cands =
            {
                Path.Combine(letter + "\\", "Temp"),
                Path.Combine(letter + "\\", "Users", "Public"),
                letter + "\\",
            };
            // Unique per run: a NO_BUFFERING handle still being released by a just-cancelled
            // run could otherwise collide (sharing violation → zero samples → blank graph).
            // Any leftover files from a previously killed run are swept first so they never
            // accumulate on the volume.
            string fname = "__gadgets_speedtest_" + Guid.NewGuid().ToString("N") + ".tmp";
            foreach (var dir in cands)
            {
                try
                {
                    // deliberately NOT Directory.CreateDirectory — the gadget must not
                    // litter a user's volume with folders it invented
                    SweepOrphans(dir);
                    string p = Path.Combine(dir, fname);
                    IntPtr h = CreateFileW(p, GENERIC_WRITE, FILE_SHARE_READ, IntPtr.Zero,
                                           CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, IntPtr.Zero);
                    if (h != IntPtr.Zero && h != new IntPtr(-1)) { CloseHandle(h); path = p; break; }
                }
                catch { /* next candidate */ }
            }
            if (path == null) { r.Error = "no writable folder here"; return r; }

            // ── phase 0: create + pre-fill (untimed) so the read phase has real data ──
            IntPtr hc = OpenHandle(path, read: false, CREATE_ALWAYS, writeThrough: true);
            if (hc == IntPtr.Zero) { r.Error = WinErr(); return r; }
            try
            {
                using var ab = new AlignedBuf(BlockSize);
                {
                    long done = 0;
                    while (done < size && !token.IsCancellationRequested)
                    {
                        FillPattern(ab.Ptr, BlockSize);
                        if (!WriteFile(hc, ab.Ptr, (uint)BlockSize, out uint n, IntPtr.Zero) || n == 0)
                        { r.Error = WinErr(); return r; }
                        done += n;
                    }
                    if (token.IsCancellationRequested) { r.Cancelled = true; return r; }
                    SetEndOfFile(hc);
                }
            }
            finally { CloseHandle(hc); }

            // ── phase 1: READ 30 s, then phase 2: WRITE 30 s ──
            r.ReadAvg = Phase(path, read: true, r.ReadPerSec, token, out bool c1,
                              mbps => onSample?.Invoke(true, mbps));
            if (c1) { r.Cancelled = true; return r; }

            r.WriteAvg = Phase(path, read: false, r.WritePerSec, token, out bool c2,
                               mbps => onSample?.Invoke(false, mbps));
            r.Cancelled = c2;

            r.Ok = r.ReadPerSec.Count > 0 || r.WritePerSec.Count > 0;
            if (!r.Ok && r.Error == null) r.Error = "no samples";
            return r;
        }
        catch (Exception ex) { r.Error = ex.Message; return r; }
        finally
        {
            if (path != null) { try { File.Delete(path); } catch { } }
        }
    }, token);

    /// <summary>Best-effort delete of any leftover benchmark temp files in a directory
    /// (a previous run killed by the OS could leave one behind). Never throws.</summary>
    private static void SweepOrphans(string dir)
    {
        try { foreach (var f in Directory.GetFiles(dir, "__gadgets_speedtest*.tmp")) { try { File.Delete(f); } catch { } } }
        catch { /* dir missing / not readable — nothing to sweep */ }
    }

    /// <summary>Shared mutable state for one phase (avoids ref/out inside the workers).</summary>
    private sealed class PhaseState
    {
        public long Total;                       // bytes moved across all streams
        public string? Error;                    // first worker failure
        public readonly CancellationTokenSource Stop = new();
    }

    /// <summary>Runs one 30 s phase (read or write) over the whole file using
    /// <see cref="Streams"/> sequential streams, appending one MB/s sample per elapsed
    /// second to <paramref name="perSec"/> so the caller can paint a live graph. Returns
    /// the phase average in bytes/second.</summary>
    private static double Phase(string path, bool read, List<double> perSec,
                                CancellationToken token, out bool cancelled,
                                Action<double>? onSample = null)
    {
        cancelled = false;
        perSec.Clear();

        long size = new FileInfo(path).Length;
        long region = size / Streams - (size / Streams) % BlockSize;
        if (region <= 0) region = size;

        var st = new PhaseState();
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, st.Stop.Token);
        CancellationToken ct = linked.Token;

        var workers = new List<Thread>(Streams);
        for (int s = 0; s < Streams; s++)
        {
            long start = s * region;
            long len = (s == Streams - 1) ? size - start : region;
            if (len <= 0) continue;
            var t = new Thread(() => StreamLoop(path, read, start, len, ct, st))
            { IsBackground = true, Priority = ThreadPriority.AboveNormal };
            workers.Add(t);
            t.Start();
        }

        // ── sampler: exactly one point per elapsed second, straight off the counter ──
        var sw = Stopwatch.StartNew();
        long lastBytes = 0;
        Stopwatch tick = Stopwatch.StartNew();
        while (!ct.IsCancellationRequested && perSec.Count < SecondsPerPhase)
        {
            if (ct.WaitHandle.WaitOne(1000)) break;
            double secs = tick.Elapsed.TotalSeconds;
            long now = Interlocked.Read(ref st.Total);
            perSec.Add(Math.Round((now - lastBytes) / 1024.0 / 1024.0 / Math.Max(secs, 0.25), 1));
            onSample?.Invoke(perSec[perSec.Count - 1]);   // drive the live graph
            lastBytes = now;
            tick.Restart();
            if (st.Error != null) break;         // a stream failed — stop measuring
        }
        sw.Stop();

        st.Stop.Cancel();
        foreach (var t in workers) { try { t.Join(3000); } catch { } }

        cancelled = token.IsCancellationRequested;
        if (st.Error != null && perSec.Count == 0) throw new IOException(st.Error);

        double elapsed = Math.Max(0.25, sw.Elapsed.TotalSeconds);
        return Interlocked.Read(ref st.Total) / elapsed;
    }

    /// <summary>One stream: sequential blocks across its own region of the file, wrapping to
    /// the region start until the phase is told to stop. Each stream holds its own handle, so
    /// each has an independent file pointer (no positional I/O needed).</summary>
    private static void StreamLoop(string path, bool read, long start, long len,
                                   CancellationToken ct, PhaseState st)
    {
        IntPtr h = OpenHandle(path, read, OPEN_EXISTING, writeThrough: !read);
        if (h == IntPtr.Zero) { Interlocked.CompareExchange(ref st.Error, WinErr(), null); return; }

        using var ab = new AlignedBuf(BlockSize);
        IntPtr buf = ab.Ptr;
        try
        {
            if (!SetFilePointerEx(h, start, out _, 0))          // FILE_BEGIN
            { Interlocked.CompareExchange(ref st.Error, WinErr(), null); return; }

            long inRegion = 0;
            while (!ct.IsCancellationRequested)
            {
                if (read)
                {
                    if (!ReadFile(h, buf, (uint)BlockSize, out uint n, IntPtr.Zero) || n == 0)
                    {
                        if (!SetFilePointerEx(h, start, out _, 0)) { Interlocked.CompareExchange(ref st.Error, WinErr(), null); return; }
                        inRegion = 0;
                        continue;
                    }
                    Interlocked.Add(ref st.Total, n);
                }
                else
                {
                    FillPattern(buf, BlockSize);
                    if (!WriteFile(h, buf, (uint)BlockSize, out uint n, IntPtr.Zero) || n == 0)
                    {
                        if (!SetFilePointerEx(h, start, out _, 0)) { Interlocked.CompareExchange(ref st.Error, WinErr(), null); return; }
                        inRegion = 0;
                        continue;
                    }
                    Interlocked.Add(ref st.Total, n);
                }

                inRegion += BlockSize;
                if (inRegion >= len)                            // region done → loop it
                {
                    if (!SetFilePointerEx(h, start, out _, 0)) { Interlocked.CompareExchange(ref st.Error, WinErr(), null); return; }
                    inRegion = 0;
                }
            }
        }
        finally
        {
            CloseHandle(h);
        }
    }

    // ── helpers ────────────────────────────────────────────────────────────────
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetFilePointerEx(IntPtr h, long offset, out long newPos, uint origin);

    private static IntPtr OpenHandle(string path, bool read, uint disp, bool writeThrough)
    {
        uint access = read ? GENERIC_READ : GENERIC_WRITE;
        uint flags = FILE_ATTRIBUTE_NORMAL | FILE_FLAG_NO_BUFFERING | FILE_FLAG_SEQUENTIAL_SCAN;
        if (writeThrough) flags |= FILE_FLAG_WRITE_THROUGH;     // writes must reach the device
        var h = CreateFileW(path, access, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, disp, flags, IntPtr.Zero);
        return h == new IntPtr(-1) ? IntPtr.Zero : h;
    }

    private static readonly byte[] Scratch = MakeRandom();

    private static byte[] MakeRandom()
    {
        var b = new byte[256 * 1024];
        Random.Shared.NextBytes(b);
        return b;
    }

    /// <summary>A 4 KiB-aligned, pinned block for direct (NO_BUFFERING) I/O. The OS requires
    /// the BUFFER ADDRESS itself to be sector-aligned, which a plain managed array is not — so
    /// the array is over-allocated by one alignment unit and pinned, and the first aligned
    /// address inside it is used. Managed + pinned also means the GC cannot move it while the
    /// kernel is reading/writing it. No unsafe context needed.</summary>
    private sealed class AlignedBuf : IDisposable
    {
        private readonly byte[] _backing;
        private readonly GCHandle _h;
        public readonly IntPtr Ptr;

        public AlignedBuf(int size)
        {
            _backing = new byte[size + Align];
            _h = GCHandle.Alloc(_backing, GCHandleType.Pinned);
            long raw = (long)_h.AddrOfPinnedObject();
            Ptr = new IntPtr((raw + Align - 1) & ~(long)(Align - 1));
        }

        public void Dispose() { if (_h.IsAllocated) _h.Free(); }
    }

    /// <summary>Re-fill the aligned buffer with pseudo-random bytes so neither the OS nor a
    /// drive's data compression can turn the payload into an inflated number.</summary>
    private static void FillPattern(IntPtr dst, int n)
    {
        for (int off = 0; off < n; off += Scratch.Length)
        {
            int take = Math.Min(Scratch.Length, n - off);
            Random.Shared.NextBytes(Scratch.AsSpan(0, take));   // vary each pass
            Marshal.Copy(Scratch, 0, new IntPtr((long)dst + off), take);
        }
    }

    private static string WinErr()
    {
        int e = Marshal.GetLastWin32Error();
        return e switch
        {
            5 => "access denied",
            87 => "unaligned I/O",
            112 => "drive full",
            _ => "error " + e,
        };
    }
}


