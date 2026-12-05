using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.DrivesMeter;

public record DriveSample(
    string Letter,          // "C:"
    string Label,           // volume label or ""
    ulong Total, ulong Free,
    double ReadBps, double WriteBps);

/// <summary>
/// Per-drive space (DriveInfo) + read/write rates. Rates use IOCTL_DISK_PERFORMANCE on the
/// volume handle (\\.\C:) — works for standard users; falls back to PhysicalDrive counters,
/// then to the "LogicalDisk" perf counters if both are unavailable. Each drive keeps its own
/// history ring (#D2/#D3), plus aggregate read/write rings.
/// </summary>
public sealed class Sampler
{
    [StructLayout(LayoutKind.Sequential)]
    private struct DISK_PERFORMANCE
    {
        public long QueueTime;
        public long StartTime;
        public ulong ReadBytes;
        public ulong WriteBytes;
        public ulong ReadTime;
        public ulong WriteTime;
        public ulong IdleTime;
        public uint ReadCount;
        public uint WriteCount;
        public uint FlushCount;
        public uint Pad1;
    }

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFileW(
        string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes,
        uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(
        IntPtr hDevice, uint dwIoControlCode, IntPtr lpInBuffer, uint nInBufferSize,
        IntPtr lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr hObject);

    private const uint IOCTL_DISK_PERFORMANCE = 0x00070020;
    private const uint FILE_SHARE_READ_WRITE_DELETE = 0x00000007;
    private const uint OPEN_EXISTING = 3;

    private readonly Dictionary<string, (ulong read, ulong write, DateTime at)> _prev = new();

    public const int GraphLen = 600;

    /// <summary>Per-drive history rings (read/write bytes/s), newest-last.</summary>
    private readonly Dictionary<string, (Ring read, Ring write)> _hist = new();

    /// <summary>Aggregate rings over all selected drives (#D3).</summary>
    public HectorBravo.Gadgets.Core.Ring AggrReadHist { get; } = new(GraphLen);
    public HectorBravo.Gadgets.Core.Ring AggrWriteHist { get; } = new(GraphLen);

    public (HectorBravo.Gadgets.Core.Ring read, HectorBravo.Gadgets.Core.Ring write) HistFor(string letter)
    {
        if (!_hist.TryGetValue(letter, out var h))
        {
            h = (new HectorBravo.Gadgets.Core.Ring(GraphLen), new HectorBravo.Gadgets.Core.Ring(GraphLen));
            _hist[letter] = h;
        }
        return h;
    }

    /// <summary>Low-traffic filter (r17 drives-b — same rule as the network meter): a drive
    /// counts as active when its max read/write rate exceeded the threshold for at least
    /// <see cref="LowMinSeconds"/> DIFFERENT seconds inside the observed window — any two of
    /// them, whenever they fall. No history (gadget start) ⇒ nothing passes ⇒ hidden.</summary>
    public const double LowThreshold = 2048.0;   // 2 KB/s
    public const int LowMinSeconds = 2;

    public bool MeetsTrafficThreshold(string letter, int windowSecs)
    {
        if (!_hist.TryGetValue(letter, out var h)) return false;
        var rd = h.read.Snapshot();
        var wr = h.write.Snapshot();
        int n = Math.Min(windowSecs, Math.Min(rd.Length, wr.Length));
        int hits = 0;
        for (int i = rd.Length - n; i < rd.Length; i++)
        {
            if (Math.Max(rd[i], wr[i]) > LowThreshold && ++hits >= LowMinSeconds) return true;
        }
        return false;
    }

    public List<DriveSample> Sample(IReadOnlyList<string> letters)
    {
        var result = new List<DriveSample>();
        var now = DateTime.Now;
        double totalRead = 0, totalWrite = 0;

        foreach (var letter in letters)
        {
            try
            {
                var root = letter.TrimEnd('\\') + "\\"; // "C:\"
                var di = new DriveInfo(root);
                if (!di.IsReady) continue;

                // DriveInfo.Name is "C:\" — normalize to "C:" everywhere so the history
                // rings, the samples and the cleanup key always agree.
                string name = di.Name.TrimEnd('\\');

                ulong total = (ulong)di.TotalSize;
                ulong free = (ulong)di.TotalFreeSpace;

                var (rBps, wBps) = Counters(name, now); // "C:"
                totalRead += rBps;
                totalWrite += wBps;

                string label = "";
                try { label = di.VolumeLabel ?? ""; } catch { }

                var h = HistFor(name);
                h.read.Add(rBps);
                h.write.Add(wBps);

                result.Add(new DriveSample(name, label, total, free, rBps, wBps));
            }
            catch { /* drive gone / not ready */ }
        }

        AggrReadHist.Add(totalRead);
        AggrWriteHist.Add(totalWrite);

        // drop histories of drives that are no longer selected (memory bounded — #18/#21).
        // Normalize both sides ("C", "C:", "C:\" are all the same drive).
        var wanted = new HashSet<string>(
            letters.Select(l => (l ?? "").Trim().TrimEnd('\\').ToUpperInvariant()),
            StringComparer.Ordinal);
        foreach (var key in _hist.Keys.Where(k =>
                     !wanted.Contains(k.TrimEnd('\\').ToUpperInvariant())).ToList())
            _hist.Remove(key);

        return result;
    }

    /// <summary>
    /// Read/write bytes/s for a drive. PRIMARY = the "LogicalDisk" performance counters
    /// (Disk Read/Write Bytes/sec) — the SAME source Explorer and Task Manager use, and the
    /// only one that reflects cached transfers. PROVEN by probe (copying a real 1.3 GB/s file
    /// to C:\): LogicalDisk showed read ~1.6-2.4 GB/s / write ~1.6-1.9 GB/s, while the volume
    /// IOCTL reported only ~12-534 MB/s read and ~0 write (it counts cache misses, not the
    /// copy). IOCTL volume → physical → then kept ONLY as fallbacks if the counter category
    /// is unavailable. (Drives b, r8.)
    /// </summary>
    private (double read, double write) Counters(string driveColon, DateTime now)
    {
        var (lOk, lr, lw) = LogicalRate(driveColon);
        if (lOk) return (lr, lw);

        // fallback: volume IOCTL, then physical IOCTL (both under-report cached copies)
        var (ok, r, w) = VolumeCounters(driveColon);
        if (!ok) (ok, r, w) = PhysicalCounters(driveColon);

        if (ok)
        {
            if (_prev.TryGetValue(driveColon, out var p) && now > p.at)
            {
                double secs = (now - p.at).TotalSeconds;
                if (secs > 0.1)
                {
                    double rBps = Math.Max(0, (long)(r - p.read)) / secs;
                    double wBps = Math.Max(0, (long)(w - p.write)) / secs;
                    _prev[driveColon] = (r, w, now);
                    return (rBps, wBps);
                }
            }
            _prev[driveColon] = (r, w, now);
            return (0, 0);
        }

        return (0, 0);
    }

    // ── PRIMARY rate source: LogicalDisk perf counters (Task Manager's numbers) ──
    private readonly Dictionary<string, (PerformanceCounter read, PerformanceCounter write, bool primed)> _perf = new();

    private (bool ok, double read, double write) LogicalRate(string driveColon)
    {
        try
        {
            if (!_perf.TryGetValue(driveColon, out var e))
            {
                string inst = driveColon.TrimEnd('\\').ToUpperInvariant();   // "C:"
                var names = new PerformanceCounterCategory("LogicalDisk").GetInstanceNames();
                string? m = names.FirstOrDefault(n => n.Equals(inst, StringComparison.OrdinalIgnoreCase))
                         ?? names.FirstOrDefault(n => n.TrimEnd('\\').Equals(inst, StringComparison.OrdinalIgnoreCase));
                if (m == null) return (false, 0, 0);

                e = (
                    new PerformanceCounter("LogicalDisk", "Disk Read Bytes/sec", m, readOnly: true),
                    new PerformanceCounter("LogicalDisk", "Disk Write Bytes/sec", m, readOnly: true),
                    primed: false);
                _perf[driveColon] = e;
            }

            if (!e.primed)
            {
                e.read.NextValue(); e.write.NextValue();   // first read primes the sample base
                _perf[driveColon] = (e.read, e.write, true);
                return (true, 0, 0);
            }

            double r = Math.Max(0, e.read.NextValue());
            double w = Math.Max(0, e.write.NextValue());
            return (true, r, w);
        }
        catch { return (false, 0, 0); }
    }

    /// <summary>
    /// IOCTL_DISK_PERFORMANCE on \\.\C: — the reliable per-volume counter.
    /// NB: the kernel demands an EXACT-size buffer (88 bytes since Win10 1607 — old headers
    /// say 80); any other size fails with ERROR_INVALID_PARAMETER(87). DISK_PERFORMANCE
    /// puts the BYTE totals at offsets 16 (ReadTransferCount) and 24 (WriteTransferCount) —
    /// r6a's 56/64 were ReadTime/WriteTime (durations), which is why the rates looked ~100×
    /// wrong; the byte fields are back at 16/24 (r7 drives-b fix).
    /// </summary>
    private static (bool ok, ulong read, ulong write) VolumeCounters(string driveColon)
    {
        IntPtr h = CreateFileW($"\\\\.\\{driveColon}", 0, FILE_SHARE_READ_WRITE_DELETE,
            IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
        if (h == IntPtr.Zero || h == new IntPtr(-1)) return (false, 0, 0);
        try
        {
            IntPtr buf = Marshal.AllocHGlobal(128);
            try
            {
                if (!DeviceIoControl(h, IOCTL_DISK_PERFORMANCE, IntPtr.Zero, 0, buf, 128, out uint ret, IntPtr.Zero)
                    || ret < 32)
                    return (false, 0, 0);
                byte[] bytes = new byte[ret];
                Marshal.Copy(buf, bytes, 0, (int)ret);
                return (true, BitConverter.ToUInt64(bytes, 16), BitConverter.ToUInt64(bytes, 24));
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        finally { CloseHandle(h); }
    }

    /// <summary>IOCTL_DISK_PERFORMANCE on \\.\PhysicalDriveN (matches Task Manager's disk
    /// activity). Byte counters at 16/24 — see VolumeCounters (r7 drives-b fix). Used as the
    /// fallback for volumes whose per-volume perf is blocked.</summary>
    private (bool ok, ulong read, ulong write) PhysicalCounters(string driveColon)
    {
        int disk = PhysicalDiskFor(driveColon[0]);
        if (disk < 0) return (false, 0, 0);

        IntPtr h = CreateFileW($"\\\\.\\PhysicalDrive{disk}", 0, FILE_SHARE_READ_WRITE_DELETE,
            IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
        if (h == IntPtr.Zero || h == new IntPtr(-1)) return (false, 0, 0);
        try
        {
            IntPtr buf = Marshal.AllocHGlobal(128);
            try
            {
                if (!DeviceIoControl(h, IOCTL_DISK_PERFORMANCE, IntPtr.Zero, 0, buf, 128, out uint ret, IntPtr.Zero)
                    || ret < 32)
                    return (false, 0, 0);
                byte[] bytes = new byte[ret];
                Marshal.Copy(buf, bytes, 0, (int)ret);
                return (true, BitConverter.ToUInt64(bytes, 16), BitConverter.ToUInt64(bytes, 24));
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        finally { CloseHandle(h); }
    }

    // ── volume → physical disk mapping via storage enums ──────────────────────
    [StructLayout(LayoutKind.Sequential)]
    private struct STORAGE_DEVICE_NUMBER { public uint DeviceType; public uint DeviceNumber; public uint PartitionNumber; }

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr FindFirstVolumeW(StringBuilder lpszVolumeName, int cchBufferLength);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool FindNextVolumeW(IntPtr hFindVolume, StringBuilder lpszVolumeName, int cchBufferLength);

    [DllImport("kernel32.dll")]
    private static extern bool FindVolumeClose(IntPtr hFindVolume);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool GetVolumePathNamesForVolumeNameW(
        string lpszVolumeName, char[] lpszVolumePathNames, uint cchBufferLength, out uint lpcchReturnLength);

    /// <summary>Cache so the (slow) volume walk runs once per letter unless it failed.</summary>
    private readonly Dictionary<char, int> _diskMap = new();

    private int PhysicalDiskFor(char letter)
    {
        if (_diskMap.TryGetValue(char.ToUpperInvariant(letter), out var cached) && cached >= 0) return cached;
        int disk = MapVolumeToDisk(letter);
        if (disk >= 0) _diskMap[char.ToUpperInvariant(letter)] = disk;
        return disk;
    }

    private static int MapVolumeToDisk(char letter)
    {
        var sb = new StringBuilder(64);
        IntPtr hFind = FindFirstVolumeW(sb, sb.Capacity);
        if (hFind == IntPtr.Zero || hFind == new IntPtr(-1)) return -1;

        try
        {
            do
            {
                string vol = sb.ToString();
                var paths = new char[260];
                if (!GetVolumePathNamesForVolumeNameW(vol, paths, (uint)paths.Length, out uint len)) continue;
                string path = new string(paths, 0, (int)Math.Max(0, len - 1)); // e.g. "C:\..."
                if (path.Length == 0 || char.ToUpperInvariant(path[0]) != char.ToUpperInvariant(letter)) continue;

                IntPtr hv = CreateFileW(vol, 0, FILE_SHARE_READ_WRITE_DELETE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
                if (hv == IntPtr.Zero || hv == new IntPtr(-1)) continue;
                try
                {
                    const uint IOCTL_STORAGE_GET_DEVICE_NUMBER = 0x002D1080;
                    int size = Marshal.SizeOf<STORAGE_DEVICE_NUMBER>();
                    IntPtr buf = Marshal.AllocHGlobal(size);
                    try
                    {
                        if (DeviceIoControl(hv, IOCTL_STORAGE_GET_DEVICE_NUMBER, IntPtr.Zero, 0, buf, (uint)size, out _, IntPtr.Zero))
                        {
                            var sdn = Marshal.PtrToStructure<STORAGE_DEVICE_NUMBER>(buf);
                            if (sdn.DeviceType == 7) return (int)sdn.DeviceNumber; // FILE_DEVICE_DISK
                        }
                    }
                    finally { Marshal.FreeHGlobal(buf); }
                }
                finally { CloseHandle(hv); }
            } while (FindNextVolumeW(hFind, sb, sb.Capacity));
        }
        finally { FindVolumeClose(hFind); }

        return -1;
    }
}

