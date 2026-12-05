using System.Runtime.InteropServices;

namespace HectorBravo.Gadgets.CpuMeter;

/// <summary>Managed client for the optional <c>GadgetPerf</c> kernel driver (r20 cpu-a).
/// The driver exposes one control device (<c>\\.\GadgetPerf</c>) whose single
/// IOCTL_GADGET_PERF_CLOCKS returns, per active logical processor, the raw
/// IA32_APERF (0xE8) / IA32_MPERF (0xE7) MSR counters plus the current TSC —
/// the same source CoreTemp uses. Effective MHz = ΔAPERF/ΔMPERF × TSC_MHz, with
/// the TSC rate calibrated here from ΔTsc/Δwall-clock between calls.
///
/// Everything is best-effort: when the driver is absent (pre-test-signing reboot),
/// unsigned or inaccessible, <see cref="TryRead"/> returns false and the caller
/// falls back to PDH / the load-curve estimate. No exception escapes this class.</summary>
public sealed class GadgetPerfClient : IDisposable
{
    // CTL_CODE(FILE_DEVICE_UNKNOWN, 0x820, METHOD_BUFFERED, FILE_ANY_ACCESS)
    private const uint IOCTL_GADGET_PERF_CLOCKS = 0x222080;
    private const uint MAX_CPUS = 512;
    private const uint GENERIC_READ = 0x80000000;
    private const uint OPEN_EXISTING = 3;
    private const int HEADER = 16;                        // FIELD_OFFSET(Cpus) in the driver struct
    private const int OUT_SIZE = HEADER + (int)MAX_CPUS * 16;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateFileW(string name, uint access, uint share,
        IntPtr securityAttributes, uint creationDisposition, uint flags, IntPtr templateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(IntPtr hDevice, uint dwIoControlCode,
        IntPtr inBuf, uint inSize, IntPtr outBuf, uint outSize,
        out uint bytesReturned, IntPtr overlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    private IntPtr _handle = IntPtr.Zero;
    private IntPtr _buf = IntPtr.Zero;
    private ulong _lastTsc;
    private DateTime _tscAt = DateTime.MinValue;
    private double _tscMhz;                               // calibrated TSC rate (MHz)
    private ulong[] _lastAperf = Array.Empty<ulong>();
    private ulong[] _lastMperf = Array.Empty<ulong>();
    private DateTime _lastAt = DateTime.MinValue;
    private bool _openAttempted;
    private int _consecutiveFailures;

    /// <summary>True once the device has been opened successfully.</summary>
    public bool Available => _handle != IntPtr.Zero;

    /// <summary>Calibrated TSC rate in MHz (0 until the second successful read).</summary>
    public double TscMhz => _tscMhz;

    /// <summary>Opens <c>\\.\GadgetPerf</c> READ-ONLY (the device SD grants
    /// GENERIC_READ to Everyone; write access would be denied).</summary>
    private bool OpenDevice()
    {
        IntPtr h = CreateFileW(@"\\.\GadgetPerf", GENERIC_READ, 3,
            IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
        if (h == IntPtr.Zero || h == new IntPtr(-1)) return false;
        _handle = h;
        _buf = Marshal.AllocHGlobal(OUT_SIZE);
        _lastAperf = Array.Empty<ulong>();
        _lastMperf = Array.Empty<ulong>();
        return true;
    }

    /// <summary>One sample. On success writes per-logical effective MHz into
    /// <paramref name="mhz"/> (0 where the core is parked — ΔMPERF = 0). Returns false
    /// when the device is unavailable/unreadable or the TSC rate is not calibrated yet;
    /// the caller then uses its fallback. Opens at most every 30 s after a failure;
    /// gives up permanently after 20 consecutive failures.</summary>
    public bool TryRead(out uint[] mhz)
    {
        mhz = Array.Empty<uint>();
        DateTime now = DateTime.UtcNow;
        var span = now - _lastAt;

        if (_consecutiveFailures >= 20) return false;

        if (_handle == IntPtr.Zero)
        {
            if (_openAttempted && span < TimeSpan.FromSeconds(30)) return false;
            _openAttempted = true;
            if (!OpenDevice()) { _consecutiveFailures++; return false; }
        }

        if (!DeviceIoControl(_handle, IOCTL_GADGET_PERF_CLOCKS, IntPtr.Zero, 0,
                _buf, OUT_SIZE, out uint ret, IntPtr.Zero))
        {
            Close();
            _consecutiveFailures++;
            return false;
        }
        if (ret < HEADER) { Close(); _consecutiveFailures++; return false; }

        uint count = unchecked((uint)Marshal.ReadInt32(_buf));
        if (count == 0 || count > MAX_CPUS || HEADER + (int)count * 16 > (int)ret)
        { Close(); _consecutiveFailures++; return false; }
        ulong tsc = unchecked((ulong)Marshal.ReadInt64(_buf, 8));

        // ── calibrate the TSC rate from ΔTsc/Δwall (needs ≥ 0.5 s between calls) ──
        if (_lastTsc != 0 && _tscAt != DateTime.MinValue && span.TotalSeconds >= 0.5)
        {
            double rate = (tsc - _lastTsc) / span.TotalSeconds / 1e6;
            if (rate > 100 && rate < 20000) _tscMhz = rate;
        }
        _lastTsc = tsc;
        _tscAt = now;

        if (_tscMhz <= 0) return false;                 // still calibrating

        if (_lastAperf.Length != count || span < TimeSpan.FromMilliseconds(300))
        {
            // first reading after (re)open, or too soon for a meaningful delta
            SaveCounters(_buf, (int)count);
            _lastAt = now;
            return false;
        }

        var result = new uint[count];
        for (int i = 0; i < count; i++)
        {
            IntPtr p = _buf + HEADER + i * 16;
            ulong a = unchecked((ulong)Marshal.ReadInt64(p));
            ulong m = unchecked((ulong)Marshal.ReadInt64(p, 8));
            ulong dA = a - _lastAperf[i];
            ulong dM = m - _lastMperf[i];
            // MPERF only accrues while the core runs in a TSC-reference state; a parked
            // core has ΔMPERF = 0 → 0 MHz (CoreTemp shows the same near-zero value).
            if (dM > 0)
            {
                double eff = dA * (_tscMhz / dM);
                result[i] = (uint)Math.Round(Math.Clamp(eff, 0, 20000));
            }
        }
        SaveCounters(_buf, (int)count);
        _lastAt = now;
        _consecutiveFailures = 0;
        mhz = result;
        return true;
    }

    private void SaveCounters(IntPtr buf, int count)
    {
        if (_lastAperf.Length != count)
        {
            _lastAperf = new ulong[count];
            _lastMperf = new ulong[count];
        }
        for (int i = 0; i < count; i++)
        {
            IntPtr p = buf + HEADER + i * 16;
            _lastAperf[i] = unchecked((ulong)Marshal.ReadInt64(p));
            _lastMperf[i] = unchecked((ulong)Marshal.ReadInt64(p, 8));
        }
    }

    public void Close()
    {
        if (_handle != IntPtr.Zero) { CloseHandle(_handle); _handle = IntPtr.Zero; }
        if (_buf != IntPtr.Zero) { Marshal.FreeHGlobal(_buf); _buf = IntPtr.Zero; }
        _lastTsc = 0;
        _tscAt = DateTime.MinValue;
    }

    public void Dispose() => Close();
}