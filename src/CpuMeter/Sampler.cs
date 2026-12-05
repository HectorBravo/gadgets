using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;

namespace HectorBravo.Gadgets.CpuMeter;

/// <summary>What a logical processor is: normal/P core, efficient core, or a thread (SMT sibling).</summary>
public enum CoreKind { NormalCore, EfficientCore, Thread }

/// <summary>One core row: live % usage, effective clock (MHz), its class, the socket it
/// belongs to and its 1-based number WITHIN that socket (r12 cpu-b), plus the base clock and
/// the class turbo used to draw the per-core clock bar (base→turbo, r14 cpu-a) and which side
/// of the hybrid pair the logical processor is on (P-side incl. its threads vs E-side).</summary>
public record CoreStat(double Pct, uint ClockMhz, CoreKind Kind, int Socket, int Number,
    uint BaseMhz, uint TurboMhz, bool ESide);

/// <summary>Per-processor (socket) summary for the header lines (r5f/r13/r14): counts, live
/// highest/average effective clock, spec base clock and an observed turbo/boost peak, its cache
/// sizes in KB (r12 cpu-a), and — split by class so P- and E-cores are never mixed (r14 cpu-b/c)
/// — each side's base, observed turbo, live highest and average effective clock.</summary>
public record ProcInfo(string Name, int PCores, int ECores, int Threads,
    uint HighestMhz, uint AvgMhz, uint BaseMhz, uint TurboMhz, int L1Kb, int L2Kb, int L3Kb,
    int PCount, uint PBaseMhz, uint PTurboMhz, uint PHighestMhz, uint PAvgMhz,
    int ECount, uint EBaseMhz, uint ETurboMhz, uint EHighestMhz, uint EAvgMhz);

public record Snapshot(
    double TotalPct,
    uint ClockMhz,
    ulong RamUsed, ulong RamFree, ulong RamTotal,
    ulong SwapUsed, ulong SwapFree, ulong SwapTotal,
    ulong CommitUsed, ulong CommitTotal,
    uint MemMhz,
    IReadOnlyList<ProcInfo> Procs,
    IReadOnlyList<CoreStat> Cores);

/// <summary>
/// CPU / clock / RAM / swap / commit sampler — kept as cheap as possible (#21):
/// one NtQuerySystemInformation call per tick for usage; topology read once via
/// GetLogicalProcessorInformationEx (handles both the classic and the Windows 11 24H2
/// LPI_PROCESSOR_CORE_RELATION layouts); commit straight from GlobalMemoryStatusEx;
/// the true pagefile (WMI) refreshed on a background task at most every 10 s.
/// </summary>
public sealed class Sampler
{
    // ── per-processor times via NtQuerySystemInformation (class 8) ────────────
    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION
    {
        public long IdleTime;
        public long KernelTime;
        public long UserTime;
        public long DpcTime;
        public long InterruptTime;
        public uint InterruptCount;
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQuerySystemInformation(
        int systemInformationClass, IntPtr systemInformation, int systemInformationLength, ref int returnLength);

    private const int SystemProcessorPerformanceInformation = 8;

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;   // commit limit (RAM + pagefiles)
        public ulong ullAvailPageFile;   // available commit
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

    private SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION[] _prev = Array.Empty<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>();
    private double[] _prevCores = Array.Empty<double>();
    private DateTime _prevAt = DateTime.MinValue;
    private uint _clockMhz;
    private readonly int _nCpu = Environment.ProcessorCount;

    // topology (built once): ordered display rows + per-logical kind and base clock
    private CoreKind[] _kinds = Array.Empty<CoreKind>();
    private uint[] _baseClock = Array.Empty<uint>();
    private uint[] _clockNow = Array.Empty<uint>();
    private DateTime _clockAt = DateTime.MinValue;
    private List<CoreEntry> _ordered = new();

    // logical processor → socket (from the NUMA-node relation; 0 for all when absent — r6b)
    private readonly Dictionary<int, int> _socketMap = new();

    // socket → (L1 KB, L2 KB, L3 KB) from GetLogicalProcessorInformationEx(RelationCache), read once (r12 cpu-a)
    private readonly Dictionary<int, (int l1, int l2, int l3)> _cacheBySocket = new();

    // per-socket base clock (MHz) from Win32_Processor.MaxClockSpeed, in socket order (r13 cpu-e)
    private List<uint> _wmiBase = new();
    // observed peak effective clock per (socket, side) — a boost/turbo proxy for each class so
    // P- and E-cores are never mixed into one number (r14 cpu-b/c). Key = socket*2 + (side?1:0).
    private readonly Dictionary<int, uint> _sidePeak = new();

    // true when rated (Ark/CPUID) base/turbo values override the registry-derived ones (r16 cpu-f)
    private bool _useRated;

    // per-logical E-side flag (r17): the idle floor and the rated-turbo target differ
    // between P and E cores; built from the topology in EnsureTopology.
    private bool[] _eSide = Array.Empty<bool>();

    // rated (Intel Ark) base/turbo for known chips (r17 cpu-f) — resolved once the model
    // name is known; used by the clock fallback target AND the Base/Turbo display lines.
    private (uint PBase, uint PTurbo, uint EBase, uint ETurbo)? _known;
    private bool _knownResolved;

    public readonly record struct CoreEntry(int Logical, CoreKind Kind, bool ESide);

    /// <summary>Live per (socket, class-side) aggregate used to build ProcInfo + the per-core
    /// clock bar: representative base (registry ~MHz), live clock sum/count/max, and the sticky
    /// observed peak that stands in for that class's max turbo (r14 cpu-a/b/c).</summary>
    private struct SideAgg
    {
        public uint BaseMhz;
        public double Sum;
        public int N;
        public uint LiveMax;
        public uint Peak;
    }

    /// <summary>Display order of cores: each P-core then its threads, P groups first, then E groups.</summary>
    public IReadOnlyList<CoreEntry> OrderedCpu => _ordered;

    /// <summary>Kind of logical processor i (topology must be built first).</summary>
    public CoreKind KindFor(int i) => _kinds.Length > i ? _kinds[i] : CoreKind.NormalCore;

    public Snapshot Sample()
    {
        // ── CPU per core + total ──
        var pcts = new double[_nCpu];
        double totalPct = 0;

        var cur = QueryProcessorTimes();
        var now = DateTime.Now;
        if (cur.Length > 0 && _prev.Length == cur.Length && now > _prevAt)
        {
            double sumPct = 0;
            for (int i = 0; i < cur.Length && i < _nCpu; i++)
            {
                long idleDelta = cur[i].IdleTime - _prev[i].IdleTime;
                long busyDelta = (cur[i].KernelTime + cur[i].UserTime) - (_prev[i].KernelTime + _prev[i].UserTime);
                if (busyDelta > 0)
                {
                    double pct = Math.Clamp(100.0 * (busyDelta - idleDelta) / busyDelta, 0, 100);
                    pcts[i] = pct;
                    sumPct += pct;
                }
                else
                {
                    // r18 cpu-b: NO time accounted for this tick = the logical processor is
                    // parked/idle (Windows stops charging it). Freezing the previous % kept
                    // parked cores looking busy — and their clock bars high — while CoreTemp
                    // (APERF/MPERF) correctly showed tens of MHz. Parked ⇒ 0%.
                    pcts[i] = 0;
                }
            }
            totalPct = cur.Length > 0 ? sumPct / cur.Length : 0;
            _prevCores = pcts;
        }

        _prev = cur;
        _prevAt = now;

        EnsureTopology();
        EnsureNameImmediate();      // registry name shows instantly at startup (r16 cpu-e)
        ResolveKnownFrequencies();  // rated Ark base/turbo when the model matches (r17 cpu-f)
        RefreshDriverClocks(now);   // r20 cpu-a: APERF/MPERF kernel driver — TRUE per-core
                                    // effective clock (the CoreTemp method). When active it
                                    // owns _clockNow; PDH/heuristic are skipped.
        if (!_driverActive)
        {
            RefreshClocks(now);         // load-curve fallback: idle ≈40 MHz → class target
            RefreshTrueClocks(now);     // true per-logical MHz via PDH — skipped when nominal (VBS)
        }
        RefreshNamesAsync();

        // Per (socket, side) aggregates — base (registry ~MHz), live highest/average effective
        // clock, and a sticky observed peak used as that class's turbo. Split by side so P-cores
        // and E-cores are never blended into one number (r14 cpu-b/c). Key = socket*2 + (side?1:0).
        var sideAgg = new Dictionary<int, SideAgg>();
        foreach (var en in _ordered)
        {
            int s = _socketMap.TryGetValue(en.Logical, out int v) ? v : 0;
            int key = s * 2 + (en.ESide ? 1 : 0);
            var a = sideAgg.TryGetValue(key, out var av) ? av : default;
            uint b = en.Logical < _baseClock.Length ? _baseClock[en.Logical] : 0;
            if (b > a.BaseMhz) a.BaseMhz = b;                       // representative base of the side
            uint clk = en.Logical < _clockNow.Length ? _clockNow[en.Logical] : 0;
            if (clk > 0) { a.Sum += clk; a.N++; if (clk > a.LiveMax) a.LiveMax = clk; }
            uint prevPeak = _sidePeak.TryGetValue(key, out uint pv) ? pv : 0;
            uint peak = Math.Max(prevPeak, clk);                    // sticky — never falls back down
            _sidePeak[key] = peak;
            a.Peak = peak;
            sideAgg[key] = a;
        }

        // Rated (Intel Ark) base+turbo override the registry-derived values when a
        // known chip matches (r17 cpu-f); unknown chips fall back to registry base
        // + observed peak as before.
        _useRated = _known != null;
        if (_known is { } kf)
        {
            foreach (int key in sideAgg.Keys.ToList())
            {
                var a = sideAgg[key];
                if ((key & 1) == 0) { a.BaseMhz = kf.PBase; a.Peak = Math.Max(a.Peak, kf.PTurbo); }
                else               { a.BaseMhz = kf.EBase; a.Peak = Math.Max(a.Peak, kf.ETurbo); }
                sideAgg[key] = a;
            }
        }

        var cores = new CoreStat[_ordered.Count];
        // group by socket: emit cores socket-by-socket (ascending), preserving the
        // P→its-threads→E order within each socket, numbered 1-based WITHIN the socket (r12 cpu-b)
        int outIdx = 0;
        var socketOrder = _ordered
            .Select(en => _socketMap.TryGetValue(en.Logical, out int v) ? v : 0)
            .Distinct().OrderBy(x => x);
        foreach (int sock in socketOrder)
        {
            int num = 0;
            foreach (var en in _ordered)
            {
                int s = _socketMap.TryGetValue(en.Logical, out int v) ? v : 0;
                if (s != sock) continue;
                int li = en.Logical;
                int key = sock * 2 + (en.ESide ? 1 : 0);
                var a = sideAgg.TryGetValue(key, out var av) ? av : default;
                // with rated frequencies in play the side aggregate base wins over the
                // per-logical registry value (the registry is uniform/wrong for E-cores)
                uint coreBase = _useRated ? a.BaseMhz
                    : li < _baseClock.Length && _baseClock[li] > 0 ? _baseClock[li] : a.BaseMhz;
                uint turbo = Math.Max(a.Peak, coreBase);
                cores[outIdx++] = new CoreStat(
                    li < pcts.Length ? pcts[li] : 0,
                    li < _clockNow.Length ? _clockNow[li] : 0,
                    en.Kind, sock, ++num, coreBase, turbo, en.ESide);
            }
        }

        // ── RAM + commit (GlobalMemoryStatusEx; commit = used/limit of the whole charge) ──
        var m = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        GlobalMemoryStatusEx(ref m);

        // ── true swap = the pagefile(s); refreshed off the UI thread every ~10 s ──
        RefreshPageFileAsync();
        ulong swapUsed = _pfUsed, swapTotal = _pfTotal;

        if (_clockMhz == 0) _clockMhz = ReadBaseClockMhz();

        RefreshMemSpeedAsync();

        return new Snapshot(
            totalPct, _clockMhz,
            m.ullTotalPhys - m.ullAvailPhys, m.ullAvailPhys, m.ullTotalPhys,
            swapUsed, swapTotal > swapUsed ? swapTotal - swapUsed : 0, swapTotal,
            m.ullTotalPageFile - m.ullAvailPageFile, m.ullTotalPageFile,
            _memMhz, BuildProcInfo(sideAgg),
            cores);
    }

    /// <summary>
    /// Per-processor summary (r5f/r6b/r14): logical processors are attributed to their socket,
    /// counts P/E/threads, and — crucially — the clock base/turbo/highest/average are split by
    /// class (P-side including its threads vs E-side including its threads) so a hybrid chip
    /// never reports a single blended turbo (the r14 cpu-b complaint: P-core turbo was wrong
    /// because P and E peaks were mixed). Turbo = that side's sticky observed peak, clamped to
    /// its base (no per-core max-turbo is readable without a kernel driver).
    /// </summary>
    private List<ProcInfo> BuildProcInfo(Dictionary<int, SideAgg> sideAgg)
    {
        var counts = new SortedDictionary<int, (int p, int e, int t, int pc, int ec)>();
        foreach (var en in _ordered)
        {
            int s = _socketMap.TryGetValue(en.Logical, out int v) ? v : 0;
            var c = counts.TryGetValue(s, out var cv) ? cv : (p: 0, e: 0, t: 0, pc: 0, ec: 0);
            switch (en.Kind)
            {
                case CoreKind.NormalCore: c.p++; break;
                case CoreKind.EfficientCore: c.e++; break;
                default: c.t++; break;
            }
            if (en.ESide) c.ec++; else c.pc++;
            counts[s] = c;
        }

        var list = new List<ProcInfo>(counts.Count);
        int idx = 0;
        foreach (var (s, cnt) in counts)
        {
            var P = sideAgg.TryGetValue(s * 2, out var pv) ? pv : default;        // P-side aggregate
            var E = sideAgg.TryGetValue(s * 2 + 1, out var ev) ? ev : default;    // E-side aggregate

            uint wmiBase = idx < _wmiBase.Count && _wmiBase[idx] > 0 ? _wmiBase[idx] : 0;
            // P base: the registry per-logical value is the true hybrid P base; fall back to the
            // WMI socket base. E base comes only from the registry (WMI reports the P base).
            uint pBase = P.BaseMhz > 0 ? P.BaseMhz : wmiBase;
            uint eBase = E.BaseMhz;
            uint pTurbo = Math.Max(P.Peak, pBase);
            uint eTurbo = Math.Max(E.Peak, eBase);
            uint pAvg = P.N > 0 ? (uint)Math.Round(P.Sum / P.N) : 0;
            uint eAvg = E.N > 0 ? (uint)Math.Round(E.Sum / E.N) : 0;

            // overall-per-socket legacy fields (highest/avg across both classes)
            uint hiMhz = Math.Max(P.LiveMax, E.LiveMax);
            double sumAll = P.Sum + E.Sum; int nAll = P.N + E.N;
            uint avgAll = nAll > 0 ? (uint)Math.Round(sumAll / nAll) : 0;
            uint overallBase = pBase > 0 ? pBase : eBase;
            uint overallTurbo = Math.Max(Math.Max(P.Peak, E.Peak), overallBase);

            var cache = _cacheBySocket.TryGetValue(s, out var cc) ? cc : (l1: 0, l2: 0, l3: 0);
            list.Add(new ProcInfo($"CPU{idx}", cnt.p, cnt.e, cnt.t, hiMhz, avgAll, overallBase, overallTurbo,
                cache.l1, cache.l2, cache.l3,
                cnt.pc, pBase, pTurbo, P.LiveMax, pAvg,
                cnt.ec, eBase, eTurbo, E.LiveMax, eAvg));
            idx++;
        }
        if (list.Count == 0)
            list.Add(new ProcInfo("CPU0", _nCpu, 0, 0, _clockMhz, _clockMhz, _clockMhz, _clockMhz, 0, 0, 0,
                _nCpu, _clockMhz, _clockMhz, _clockMhz, _clockMhz, 0, 0, 0, 0, 0));
        return list;
    }

    private SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION[] QueryProcessorTimes()
    {
        int len = 0;
        // first call with a null buffer to get the required size (STATUS_INFO_LENGTH_MISMATCH)
        NtQuerySystemInformation(SystemProcessorPerformanceInformation, IntPtr.Zero, 0, ref len);
        if (len <= 0) return Array.Empty<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>();

        IntPtr buf = Marshal.AllocHGlobal(len);
        try
        {
            int status = NtQuerySystemInformation(SystemProcessorPerformanceInformation, buf, len, ref len);
            if (status != 0) return Array.Empty<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>();

            int stride = Marshal.SizeOf<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>();
            int n = len / stride;
            var arr = new SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION[n];
            for (int i = 0; i < n; i++)
                arr[i] = Marshal.PtrToStructure<SYSTEM_PROCESSOR_PERFORMANCE_INFORMATION>(buf + i * stride);
            return arr;
        }
        finally { Marshal.FreeHGlobal(buf); }
    }

    // ── topology: P-cores / E-cores / hyperthreads + original display ordering ──
    //
    // GetLogicalProcessorInformationEx(RelationProcessorCore) has two layouts:
    //  * classic:  [count u32 @8][LPI_PROCESSOR array @16: {number u32, group u32} × count]
    //  * Win11 24H2 "LPI_PROCESSOR_CORE_RELATION": [version u8 @8][effectiveClass u8 @9]…
    //    …[group u16 @24][group-local affinity u64 @32]
    // The 24H2 layout is verified empirically on this machine (P cores {0,1}…{14,15}
    // class 1, E cores {16}…{19} class 0). Display order: every P-core immediately
    // followed by its SMT siblings, all P groups first, then the E groups.

    /// <summary>
    /// logical processor → socket via GetLogicalProcessorInformationEx(RelationNumaNode)
    /// (r6b). Entry payload (@8): NodeNumber u32, GroupCount u32, then GROUP_AFFINITY
    /// array {u64 Mask, u16 Group, pad} — identical offsets in the classic and 24H2
    /// layouts. One NUMA node per socket is the norm (dual Xeon → nodes 0/1).
    /// </summary>
    private void BuildSocketMap()
    {
        _socketMap.Clear();
        // Preferred: RelationProcessorPackage = one entry per physical socket, independent of
        // BIOS NUMA on/off. NUMA alone collapsed a dual Xeon to a single node (r13 cpu-c — only
        // CPU0 showed); the package relation is the authoritative socket discriminator.
        BuildSocketMapPackage();
        if (_socketMap.Count == 0) BuildSocketMapNuma();   // fallback for anything unusual
    }

    /// <summary>logical → socket via GetLogicalProcessorInformationEx(RelationProcessorPackage=3).
    /// Verified byte layout (local dump, Win11 24H2): the buffer is packed package entries, each
    ///   @0 Type, @4 EntryLength (=32 + 16·ActiveGroupCount), @30 ActiveGroupCount (u16),
    ///   then ActiveGroupCount × GROUP_AFFINITY { Mask u64, Group u16 } starting at @32.
    /// Entries arrive in socket order, so entry k → socket k (covers 1, 2, 3, … sockets). The
    /// group field 0xFFFF means "single group" → group 0. r13 cpu-b root cause: the affinity was
    /// being read at @8/@16 (always zero) so every logical CPU collapsed to socket 0.</summary>
    private void BuildSocketMapPackage()
    {
        try
        {
            const int RelationProcessorPackage = 3;
            int size = 0;
            GetLogicalProcessorInformationEx(RelationProcessorPackage, IntPtr.Zero, ref size);
            if (size <= 0) return;
            IntPtr buf = Marshal.AllocHGlobal(size);
            try
            {
                if (!GetLogicalProcessorInformationEx(RelationProcessorPackage, buf, ref size)) return;
                int pos = 0, pkg = 0;
                while (pos + 48 <= size)
                {
                    IntPtr e = buf + pos;
                    uint elen = (uint)Marshal.ReadInt32(e, 4);
                    if (elen < 48 || pos + elen > size) break;

                    int agc = (ushort)Marshal.ReadInt16(e, 30);
                    if (agc <= 0) agc = 1;
                    for (int j = 0; j < agc; j++)
                    {
                        int off = 32 + j * 16;
                        if (off + 10 > elen) break;
                        ulong mask = unchecked((ulong)Marshal.ReadInt64(e, off));
                        int grp = (ushort)Marshal.ReadInt16(e, off + 8);
                        if (grp == 0xFFFF) grp = 0;
                        for (int b = 0; b < 64; b++)
                            if ((mask & (1UL << b)) != 0)
                            {
                                int gi = grp * 64 + b;
                                if (gi < _nCpu) _socketMap[gi] = pkg;
                            }
                    }
                    pkg++;
                    pos += (int)elen;
                }
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        catch { _socketMap.Clear(); }
    }

    /// <summary>Fallback: logical → socket via GetLogicalProcessorInformationEx(RelationNumaNode)
    /// (r6b). Entry layout: @0 Type, @4 EntryLength, @8 NodeNumber (u32), @30 ActiveGroupCount
    /// (u16), then ActiveGroupCount × GROUP_AFFINITY { Mask u64, Group u16 } at @32. One NUMA node
    /// per socket is the norm on BIOSes where NUMA is on.</summary>
    private void BuildSocketMapNuma()
    {
        try
        {
            const int RelationNumaNode = 1;
            int size = 0;
            GetLogicalProcessorInformationEx(RelationNumaNode, IntPtr.Zero, ref size);
            if (size <= 0) return;
            IntPtr buf = Marshal.AllocHGlobal(size);
            try
            {
                if (!GetLogicalProcessorInformationEx(RelationNumaNode, buf, ref size)) return;
                int pos = 0;
                while (pos + 48 <= size)
                {
                    IntPtr e = buf + pos;
                    uint elen = (uint)Marshal.ReadInt32(e, 4);
                    if (elen < 48 || pos + elen > size) break;

                    int node = Marshal.ReadInt32(e, 8);
                    int agc = (ushort)Marshal.ReadInt16(e, 30);
                    if (agc <= 0) agc = 1;
                    for (int j = 0; j < agc; j++)
                    {
                        int off = 32 + j * 16;
                        if (off + 10 > elen) break;
                        ulong mask = unchecked((ulong)Marshal.ReadInt64(e, off));
                        int grp = (ushort)Marshal.ReadInt16(e, off + 8);
                        if (grp == 0xFFFF) grp = 0;
                        for (int b = 0; b < 64; b++)
                            if ((mask & (1UL << b)) != 0)
                            {
                                int gi = grp * 64 + b;
                                if (gi < _nCpu) _socketMap[gi] = node;
                            }
                    }
                    pos += (int)elen;
                }
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        catch { _socketMap.Clear(); }
    }

    /// <summary>
    /// Per-socket cache sizes (r12 cpu-a) via GetLogicalProcessorInformationEx(RelationCache=2).
    /// CACHE_RELATIONSHIP payload (@ entry base), verified on Windows 11 24H2 (elen=56):
    /// Level u8 @8, LineSize u16 @10, CacheSize (bytes) u32 @12, CacheType u32 @16,
    /// GROUP_AFFINITY { Mask u64 @32, Group u16 @40 }. The cache is attributed to the socket of
    /// the first logical processor in its affinity mask (group 0xFFFF means a single group → 0).
    /// </summary>
    private void BuildCacheMap()
    {
        _cacheBySocket.Clear();
        try
        {
            const int RelationCache = 2;
            int size = 0;
            GetLogicalProcessorInformationEx(RelationCache, IntPtr.Zero, ref size);
            if (size <= 0) return;
            IntPtr buf = Marshal.AllocHGlobal(size);
            try
            {
                if (!GetLogicalProcessorInformationEx(RelationCache, buf, ref size)) return;
                int pos = 0;
                while (pos + 8 <= size)
                {
                    IntPtr e = buf + pos;
                    uint elen = (uint)Marshal.ReadInt32(e, 4);
                    if (elen < 40 || pos + elen > size) break;   // need through the affinity Mask @32

                    byte level = Marshal.ReadByte(e, 8);
                    int cacheBytes = Marshal.ReadInt32(e, 12);   // CacheSize — verified @12, not @20
                    int kb = cacheBytes / 1024;

                    // socket of this cache = socket of the first logical processor in its mask.
                    // GROUP_AFFINITY in the EX form sits at entry+40: Mask (u64) @40, Group (u16)
                    // @48 — verified on Win11 24H2 i7-12700K (the per-core affinity varies 3,C,30…
                    // at @40 while @32 is a constant and therefore NOT the affinity). (r12 fix)
                    int socket = 0;
                    if (elen >= 50)
                    {
                        ulong mask = unchecked((ulong)Marshal.ReadInt64(e, 40));
                        int grp = (ushort)Marshal.ReadInt16(e, 48);
                        if (grp == 0xFFFF) grp = 0;   // single-group systems encode the group as 0xFFFF
                        for (int b = 0; b < 64; b++)
                            if ((mask & (1UL << b)) != 0)
                            {
                                int gi = grp * 64 + b;
                                if (_socketMap.TryGetValue(gi, out int sv)) socket = sv;
                                break;
                            }
                    }

                    var cur = _cacheBySocket.TryGetValue(socket, out var cv) ? cv : (l1: 0, l2: 0, l3: 0);
                    if (level == 1 && kb > cur.l1) cur.l1 = kb;
                    else if (level == 2 && kb > cur.l2) cur.l2 = kb;
                    else if (level == 3 && kb > cur.l3) cur.l3 = kb;
                    _cacheBySocket[socket] = cur;

                    pos += (int)elen;
                }
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        catch { _cacheBySocket.Clear(); }
    }

    private void EnsureTopology()
    {
        if (_kinds.Length == _nCpu && _ordered.Count == _nCpu) return;

        _kinds = new CoreKind[_nCpu];
        _baseClock = new uint[_nCpu];
        for (int i = 0; i < _nCpu; i++) { _kinds[i] = CoreKind.NormalCore; _baseClock[i] = 0; }

        BuildSocketMap();
        BuildCacheMap();

        const int RelationProcessorCore = 0;
        var groups = new List<(List<int> cpus, int eff)>();   // eff: -1 = unknown

        try
        {
            int size = 0;
            GetLogicalProcessorInformationEx(RelationProcessorCore, IntPtr.Zero, ref size);
            if (size > 0)
            {
                IntPtr buf = Marshal.AllocHGlobal(size);
                try
                {
                    if (GetLogicalProcessorInformationEx(RelationProcessorCore, buf, ref size))
                    {
                        int pos = 0;
                        while (pos + 8 <= size)
                        {
                            IntPtr e = buf + pos;
                            uint elen = (uint)Marshal.ReadInt32(e, 4);
                            if (elen < 16 || pos + elen > size) break;

                            var cpus = new List<int>();
                            int eff = -1;

                            if (UseCoreRelationV2)
                            {
                                // v2: effective class is the byte right after the version byte;
                                // the core's CPUs are the bits of the group-local u64 mask (@32).
                                // Global logical index = group × 64 + bit (multi-socket aware — r5f).
                                if (elen >= 40)
                                {
                                    ushort group = (ushort)Marshal.ReadInt16(e, 24);
                                    eff = Marshal.ReadByte(e, 9);
                                    ulong mask = unchecked((ulong)Marshal.ReadInt64(e, 32));
                                    for (int c = 0; c < 64; c++)
                                        if ((mask & (1UL << c)) != 0)
                                        {
                                            int gi = group * 64 + c;
                                            if (gi < _nCpu) cpus.Add(gi);
                                        }
                                }
                            }
                            else
                            {
                                // classic: count @8 then an array of {number u32, group u32}
                                uint count = (uint)Marshal.ReadInt32(e, 8);
                                IntPtr arr = e + 16;
                                for (uint p = 0; p < count; p++)
                                {
                                    uint grp = (uint)Marshal.ReadInt32(arr, (int)p * 8 + 4);
                                    int idx = Marshal.ReadInt32(arr, (int)p * 8);
                                    int gi = (int)grp * 64 + idx;
                                    if (gi >= 0 && gi < _nCpu) cpus.Add(gi);
                                }
                            }

                            if (cpus.Count > 0) { cpus.Sort(); groups.Add((cpus, eff)); }
                            pos += (int)elen;
                        }
                    }
                }
                finally { Marshal.FreeHGlobal(buf); }
            }
        }
        catch { groups.Clear(); }

        // P vs E: the entries with the HIGHEST effective class are the performance cores;
        // anything strictly below is an efficient core (unknown class → treat as P).
        int maxEff = 0;
        foreach (var g in groups) if (g.eff > maxEff) maxEff = g.eff;

        var pGroups = new List<(List<int> cpus, int eff)>();
        var eGroups = new List<(List<int> cpus, int eff)>();
        foreach (var g in groups)
        {
            if (maxEff > 0 && g.eff >= 0 && g.eff < maxEff) eGroups.Add(g);
            else pGroups.Add(g);
        }
        pGroups.Sort((a, b) => a.cpus[0].CompareTo(b.cpus[0]));
        eGroups.Sort((a, b) => a.cpus[0].CompareTo(b.cpus[0]));

        _ordered = new List<CoreEntry>(_nCpu);
        foreach (var g in pGroups)
            for (int p = 0; p < g.cpus.Count; p++)
                _ordered.Add(new CoreEntry(g.cpus[p], p == 0 ? CoreKind.NormalCore : CoreKind.Thread, false));
        foreach (var g in eGroups)
            for (int p = 0; p < g.cpus.Count; p++)
                _ordered.Add(new CoreEntry(g.cpus[p], p == 0 ? CoreKind.EfficientCore : CoreKind.Thread, true));

        if (_ordered.Count == 0)   // no topology info at all: plain sequential
            for (int i = 0; i < _nCpu; i++) _ordered.Add(new CoreEntry(i, CoreKind.NormalCore, false));

        foreach (var en in _ordered)
            _kinds[en.Logical] = en.Kind;

        // per-logical E-side flag (r17): the clock fallback uses a different idle floor
        // and rated-turbo target for P vs E cores
        _eSide = new bool[_nCpu];
        foreach (var en in _ordered)
            _eSide[en.Logical] = en.ESide;

        // per-logical base clock from the registry (~MHz of each logical processor)
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor");
            if (key != null)
            {
                foreach (var name in key.GetSubKeyNames())
                {
                    if (!int.TryParse(name, out int idx)) continue;
                    using var sub = key.OpenSubKey(name);
                    if (sub?.GetValue("~MHz") is int mhz && idx < _nCpu)
                        _baseClock[idx] = (uint)mhz;
                }
            }
        }
        catch { /* optional */ }

        _clockNow = new uint[_nCpu];
        for (int i = 0; i < _nCpu; i++) _clockNow[i] = _baseClock[i];
    }

    /// <summary>True on Windows 11 24H2 (build 26100+), where RelationProcessorCore entries
    /// use the LPI_PROCESSOR_CORE_RELATION layout instead of the count+array layout.</summary>
    private static bool UseCoreRelationV2
    {
        get
        {
            if (_v2.HasValue) return _v2.Value;
            try
            {
                var v = Environment.OSVersion.Version;
                _v2 = v.Major > 10 || (v.Major == 10 && v.Build >= 26100);
            }
            catch { _v2 = false; }
            return _v2.Value;
        }
    }
    private static bool? _v2;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetLogicalProcessorInformationEx(int relationship, IntPtr buffer, ref int returnLength);

    // ── pagefile (true swap) via WMI — background refresh, cached values ──────
    private DateTime _pfAt = DateTime.MinValue;
    private ulong _pfTotal, _pfUsed;
    private int _pfPending;

    private void RefreshPageFileAsync()
    {
        if (DateTime.Now - _pfAt < TimeSpan.FromSeconds(10)) return;
        if (System.Threading.Interlocked.Exchange(ref _pfPending, 1) == 1) return;

        Task.Run(() =>
        {
            ulong total = 0, used = 0; bool any = false;
            try
            {
                using var s = new ManagementObjectSearcher(
                    "SELECT AllocatedBaseSize, CurrentUsage FROM Win32_PageFileUsage");   // sizes in MB
                foreach (ManagementObject o in s.Get())
                {
                    any = true;
                    try { total += Convert.ToUInt64(o["AllocatedBaseSize"]) * 1048576UL; } catch { }
                    try { used += Convert.ToUInt64(o["CurrentUsage"]) * 1048576UL; } catch { }
                }
            }
            catch { any = false; }

            if (any) { _pfTotal = total; _pfUsed = used; }
            _pfAt = DateTime.Now;
            Volatile.Write(ref _pfPending, 0);
        });
    }

    // ── r20 cpu-a: GadgetPerf kernel driver (APERF/MPERF MSRs — the CoreTemp method) ──
    // When the signed driver is present and readable, its per-logical effective MHz
    // takes over _clockNow and the PDH/heuristic paths are skipped. Until the driver
    // answers (pre-test-signing reboot, absent driver), the existing fallbacks run.
    private readonly GadgetPerfClient _gperf = new();
    private bool _driverActive;
    private DateTime _gperfAt = DateTime.MinValue;

    private void RefreshDriverClocks(DateTime now)
    {
        if (_clockNow.Length == 0) return;
        if (now - _gperfAt < TimeSpan.FromMilliseconds(400)) return;
        _gperfAt = now;

        if (!_gperf.TryRead(out var mhz) || mhz.Length == 0)
        {
            _driverActive = false;
            return;
        }
        _driverActive = true;
        for (int i = 0; i < mhz.Length && i < _clockNow.Length; i++)
            _clockNow[i] = mhz[i];
    }

    /// <summary>Per-logical clock fallback (r17 cpu-c, r18 cpu-b): a LOAD-CURVE estimate used
    /// whenever PDH cannot provide true values (VBS/Hyper-V boxes — see RefreshTrueClocks).
    /// Real cores idle near ~40 MHz (parked — CoreTemp shows tens of MHz, even single digits
    /// on the dual Xeon) and climb fast toward their class target under load. Target = rated
    /// class turbo (known chips), else the sticky observed side peak, else the registry base.
    /// Runs on EVERY sample tick (no throttle): a skipped tick would leave a stale clock
    /// next to a fresh percentage (r18 render forensics).</summary>
    private void RefreshClocks(DateTime now)
    {
        if (_clockNow.Length == 0) return;
        _clockAt = now;

        uint sys = ReadClockMhzKey("CurrentClockSpeed");   // live-ish base reported by OS/BIOS
        for (int i = 0; i < _nCpu; i++)
        {
            uint b = _baseClock[i] > 0 ? _baseClock[i] : sys;
            if (b == 0) { _clockNow[i] = 0; continue; }

            bool es = i < _eSide.Length && _eSide[i];
            uint target = b;
            if (_known is { } k) target = Math.Max(b, es ? k.ETurbo : k.PTurbo);
            else
            {
                int sock = _socketMap.TryGetValue(i, out int sv) ? sv : 0;
                int key = sock * 2 + (es ? 1 : 0);
                if (_sidePeak.TryGetValue(key, out uint pk) && pk > target) target = pk;
            }

            double load = _prevCores.Length > i ? _prevCores[i] / 100.0 : 0;
            // r18 cpu-b: idle floor ≈ 40 MHz, NOT 800/600. CoreTemp (APERF/MPERF) shows
            // parked/idle logical processors at tens of MHz — even <100 MHz on this box and
            // single-digit MHz on the dual Xeon — because the core is simply not running.
            // A near-zero floor with a sqrt climb (fast under light load, full turbo at 100%)
            // matches that behaviour far better than the old high floor.
            double idle = 40;
            double eff = idle + (target - idle) * Math.Sqrt(load);
            _clockNow[i] = (uint)Math.Round(eff);
        }
    }

    /// <summary>HKLM\...\HardwareDescription\Processor ~MHz (base clock, always available).</summary>
    private static uint ReadBaseClockMhz() => ReadClockMhzKey("~MHz");

    // ── true per-logical-CPU effective MHz via PDH (r16 cpu-c/g, fixed r17 cpu-c) ──
    // "Processor Information\Processor Frequency" is the APERF/MPERF-derived live
    // frequency per logical processor — the same number CoreTemp shows. TWO fixes this
    // round (both found by live probe on the user's box):
    //  1. instance names arrive as "(0,16)" on most systems BUT as "0,16" (no
    //     parentheses) on the Spanish-locale box — the old parser skipped every
    //     non-"(" name, so PDH never engaged and the fallback always ran;
    //  2. under VBS/Hyper-V the counter returns the SAME nominal value for every
    //     logical CPU (probed: constant 3600 MHz) — detected here and the values are
    //     discarded so the load-curve fallback stays in charge.
    private Dictionary<int, PerformanceCounter>? _freqPdh;
    private DateTime _pdhAt = DateTime.MinValue;
    private bool _pdhApplied;         // stale PDH readings were written last tick
    private bool _pdhNominal;         // sticky: counter proven nominal (VBS) — never apply again

    private void RefreshTrueClocks(DateTime now)
    {
        if (now - _pdhAt < TimeSpan.FromMilliseconds(900)) return;
        _pdhAt = now;
        if (_pdhNominal) return;      // r18 cpu-b: known-nominal counter — heuristic only

        if (_freqPdh == null)
        {
            var map = new Dictionary<int, PerformanceCounter>();
            try
            {
                foreach (var inst in new PerformanceCounterCategory("Processor Information").GetInstanceNames())
                {
                    if (inst.EndsWith("_Total")) continue;
                    string s = inst.Trim('(', ')');                 // "(0,16)" or "0,16" (r17)
                    var parts = s.Split(',');
                    if (parts.Length != 2) continue;
                    if (!int.TryParse(parts[0], out int g) || !int.TryParse(parts[1], out int c)) continue;
                    int gi = g * 64 + c;
                    if (gi < 0 || gi >= _nCpu) continue;
                    try { map[gi] = new PerformanceCounter("Processor Information", "Processor Frequency", inst, readOnly: true); }
                    catch { /* instance gone */ }
                }
            }
            catch { /* category unavailable → keep the load-curve fallback */ }
            _freqPdh = map;
        }

        if (_freqPdh.Count == 0) return;

        // read every instance first, THEN validate (r17): all-equal readings = the
        // constant nominal value VBS/Hyper-V reports instead of the live frequency.
        var readings = new List<(int gi, double v)>();
        foreach (var kv in _freqPdh)
        {
            try
            {
                double v = kv.Value.NextValue();
                if (v > 0) readings.Add((kv.Key, v));
            }
            catch { /* counter reset with the topology — next tick re-reads */ }
        }
        if (readings.Count < 2) return;

        double first = readings[0].v;
        bool constant = true;
        foreach (var r in readings)
            if (Math.Abs(r.v - first) > 1.0) { constant = false; break; }
        if (constant)
        {
            // nominal under VBS → keep the fallback heuristic, sticky from now on.
            // ALSO wipe any stale PDH reading applied on an earlier (transiently
            // non-constant) tick — otherwise a single mixed tick would freeze a wrong
            // MHz on the row forever (r18 cpu-b).
            _pdhNominal = true;
            if (_pdhApplied) { _pdhApplied = false; RefreshClocks(now); }
            return;
        }
        _pdhApplied = true;

        foreach (var (gi, v) in readings)
            if (gi < _clockNow.Length) _clockNow[gi] = (uint)Math.Round(v);
    }

    // ── rated base/turbo frequencies (r16 cpu-f) ──────────────────────────────
    // The driver-free CPUID leaf 0x16 cannot be emitted from managed code (no
    // OpCodes.Cpuid) and Hyper-V/VBS masks it anyway, so rated values come from
    // the Intel Ark table below; everything else falls back to registry base +
    // observed peak.

    /// <summary>Intel Ark rated frequencies (r17 cpu-f). P base/turbo + E base/turbo in MHz.
    /// The 12700K entry was corrected to the Ark figures (P 3.60/4.90 — r16 had 3.70, which
    /// is NOT what Ark lists; E 2.70/3.60). Extend as verified against Ark. Direct CPU
    /// reading is not possible from user mode: CPUID leaf 0x16 is masked by Hyper-V/VBS and
    /// cannot be emitted from managed code; only a signed kernel driver (APERF/MPERF MSRs)
    /// could read it live — out of scope.</summary>
    private static readonly (string Match, uint PBase, uint PTurbo, uint EBase, uint ETurbo)[] KnownFrequencies =
    {
        ("12700K", 3600, 4900, 2700, 3600),   // i7-12700K — Ark: P 3.60/4.90, E 2.70/3.60
    };

    /// <summary>Resolve the rated (Ark) frequencies for the current model once the name is
    /// known (r17 cpu-f). Retries on later ticks while the name is still empty.</summary>
    private void ResolveKnownFrequencies()
    {
        if (_knownResolved) return;
        var model = ProcessorNames;
        if (model.Length == 0) return;             // name not ready yet — retry next tick
        _knownResolved = true;
        foreach (var k in KnownFrequencies)
            if (model.Contains(k.Match, StringComparison.OrdinalIgnoreCase))
            {
                _known = (k.PBase, k.PTurbo, k.EBase, k.ETurbo);
                break;
            }
    }

    // ── processor model name(s) via WMI — fetched once in the background (r6d) ──
    private string _procNames = "";
    private int _namesPending;

    /// <summary>e.g. "Intel(R) Core(TM) i7-12700K" or "Intel(R) Xeon(R) Gold … ×2".
    /// Falls back to the registry name so the model line shows IMMEDIATELY at startup
    /// instead of waiting for the (slow) WMI query (r16 cpu-e).</summary>
    public string ProcessorNames => _procNames.Length > 0 ? _procNames : _regName;

    private string _regName = "";

    private void EnsureNameImmediate()
    {
        if (_regName.Length > 0) return;
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            if (key?.GetValue("ProcessorNameString") is string s)
            {
                int at = s.IndexOf('@');
                if (at >= 0) s = s.Substring(0, at);
                s = s.Trim();
                if (s.Length > 0) _regName = s;
            }
        }
        catch { /* optional */ }
    }

    private void RefreshNamesAsync()
    {
        if (_procNames.Length > 0) return;
        if (System.Threading.Interlocked.Exchange(ref _namesPending, 1) == 1) return;

        Task.Run(() =>
        {
            var names = new List<string>();
            var baseClocks = new List<uint>();
            try
            {
                using var q = new ManagementObjectSearcher("SELECT Name, MaxClockSpeed FROM Win32_Processor");
                foreach (ManagementObject o in q.Get())
                {
                    try { names.Add(Convert.ToString(o["Name"])?.Trim() ?? ""); } catch { names.Add(""); }
                    uint bc = 0;
                    try { bc = Convert.ToUInt32(o["MaxClockSpeed"]); } catch { }
                    baseClocks.Add(bc);
                }
            }
            catch { /* stay nameless */ }

            // per-socket base clock (MHz) in WMI/socket order (r13 cpu-e)
            if (baseClocks.Any(b => b > 0)) _wmiBase = baseClocks;

            names.RemoveAll(n => n.Length == 0);
            if (names.Count > 0)
            {
                // strip the trailing "@ <freq>" clause (shown separately now) and drop the old
                // "×N" duplication marker the user objected to (r13 cpu-e)
                static string Clean(string n)
                {
                    int at = n.IndexOf('@');
                    if (at >= 0) n = n.Substring(0, at);
                    return n.Trim();
                }
                var distinct = names.Select(Clean).Distinct().ToList();
                _procNames = string.Join("  +  ", distinct);
            }
            Volatile.Write(ref _namesPending, 0);
        });
    }

    // ── memory speed (configured DRAM clock) via WMI — one background refresh, cached ──
    private DateTime _memAt = DateTime.MinValue;
    private uint _memMhz;
    private int _memPending;

    private void RefreshMemSpeedAsync()
    {
        if (DateTime.Now - _memAt < TimeSpan.FromMinutes(5)) return;
        if (System.Threading.Interlocked.Exchange(ref _memPending, 1) == 1) return;

        Task.Run(() =>
        {
            uint best = 0;
            try
            {
                using var s = new ManagementObjectSearcher(
                    "SELECT ConfiguredClockSpeed, Speed FROM Win32_PhysicalMemory");
                foreach (ManagementObject o in s.Get())
                {
                    uint v = 0;
                    try { v = Convert.ToUInt32(o["ConfiguredClockSpeed"]); } catch { }
                    if (v == 0) { try { v = Convert.ToUInt32(o["Speed"]); } catch { } }
                    if (v > best) best = v;
                }
            }
            catch { /* optional */ }

            if (best > 0) _memMhz = best;
            _memAt = DateTime.Now;
            Volatile.Write(ref _memPending, 0);
        });
    }

    private static uint ReadClockMhzKey(string valueName)
    {
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            if (key?.GetValue(valueName) is int mhz && mhz > 0) return (uint)mhz;
        }
        catch { /* fall through */ }
        return 0;
    }
}
