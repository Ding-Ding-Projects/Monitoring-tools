using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

namespace MonitoringTools.Core.Health
{
    /// <summary>One reading of the computer's health. A value Windows did not give is null, never a guess.</summary>
    public sealed class HealthSample
    {
        public DateTime At { get; set; } = DateTime.Now;
        /// <summary>Processor load across every core, 0 to 100.</summary>
        public double? CpuPercent { get; set; }
        /// <summary>Physical memory in use, 0 to 100.</summary>
        public double? RamPercent { get; set; }
        public ulong RamTotalBytes { get; set; }
        public ulong RamFreeBytes { get; set; }
        /// <summary>The hottest thermal zone Windows reports, in degrees Celsius. Null when this computer reports none.</summary>
        public double? CpuTempC { get; set; }
        /// <summary>Which thermal zone gave the temperature, for the details line.</summary>
        public string TempSource { get; set; }
    }

    /// <summary>A process and what it uses, for the lists inside the warnings.</summary>
    public sealed class ProcessUse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public long MemoryBytes { get; set; }
        /// <summary>Share of the whole processor since the last reading, 0 to 100. Null on the first reading.</summary>
        public double? CpuPercent { get; set; }
    }

    /// <summary>
    /// Reads processor load, memory, temperature and the busiest processes through Windows itself (kernel32 and the
    /// performance data helper), with no extra package and no administrator rights. Temperature comes from the ACPI
    /// thermal zones Windows publishes; many desktops publish none or a fixed value, and the reading says so.
    /// </summary>
    public sealed class HealthSampler : IDisposable
    {
        private ulong _lastIdle, _lastKernel, _lastUser;
        private bool _haveTimes;
        private IntPtr _pdhQuery = IntPtr.Zero, _pdhCounter = IntPtr.Zero;
        private bool _pdhTried, _pdhHighPrecision;
        private readonly Dictionary<int, TimeSpan> _lastProcCpu = new Dictionary<int, TimeSpan>();
        private DateTime _lastProcAt = DateTime.MinValue;

        public HealthSample Read()
        {
            var s = new HealthSample();
            s.CpuPercent = ReadCpu();
            var mem = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
            if (GlobalMemoryStatusEx(ref mem) && mem.ullTotalPhys > 0)
            {
                s.RamTotalBytes = mem.ullTotalPhys;
                s.RamFreeBytes = mem.ullAvailPhys;
                s.RamPercent = Math.Round(100.0 * (mem.ullTotalPhys - mem.ullAvailPhys) / mem.ullTotalPhys, 1);
            }
            var (t, src) = ReadTemperature();
            s.CpuTempC = t; s.TempSource = src;
            return s;
        }

        private double? ReadCpu()
        {
            if (!GetSystemTimes(out var idleFt, out var kernelFt, out var userFt)) return null;
            ulong idle = ToULong(idleFt), kernel = ToULong(kernelFt), user = ToULong(userFt);
            double? result = null;
            if (_haveTimes)
            {
                ulong dIdle = idle - _lastIdle, dKernel = kernel - _lastKernel, dUser = user - _lastUser;
                ulong total = dKernel + dUser;   // kernel time includes idle time
                if (total > 0) result = Math.Round(Math.Clamp(100.0 * (total - dIdle) / total, 0, 100), 1);
            }
            _lastIdle = idle; _lastKernel = kernel; _lastUser = user; _haveTimes = true;
            return result;
        }

        private (double?, string) ReadTemperature()
        {
            try
            {
                if (!_pdhTried)
                {
                    _pdhTried = true;
                    if (PdhOpenQuery(null, IntPtr.Zero, out _pdhQuery) != 0) { _pdhQuery = IntPtr.Zero; return (null, null); }
                    // High Precision Temperature is in tenths of a kelvin; older Windows only has Temperature, in kelvin.
                    _pdhHighPrecision = PdhAddEnglishCounter(_pdhQuery, @"\Thermal Zone Information(*)\High Precision Temperature", IntPtr.Zero, out _pdhCounter) == 0;
                    if (!_pdhHighPrecision && PdhAddEnglishCounter(_pdhQuery, @"\Thermal Zone Information(*)\Temperature", IntPtr.Zero, out _pdhCounter) != 0)
                    { PdhCloseQuery(_pdhQuery); _pdhQuery = IntPtr.Zero; return (null, null); }
                }
                if (_pdhQuery == IntPtr.Zero) return (null, null);
                if (PdhCollectQueryData(_pdhQuery) != 0) return (null, null);
                uint size = 0, count = 0;
                const uint PDH_FMT_DOUBLE = 0x00000200, PDH_MORE_DATA = 0x800007D2;
                uint rc = PdhGetFormattedCounterArray(_pdhCounter, PDH_FMT_DOUBLE, ref size, ref count, IntPtr.Zero);
                if (rc != PDH_MORE_DATA || size == 0) return (null, null);
                var buf = Marshal.AllocHGlobal((int)size);
                try
                {
                    if (PdhGetFormattedCounterArray(_pdhCounter, PDH_FMT_DOUBLE, ref size, ref count, buf) != 0) return (null, null);
                    double best = double.MinValue; string bestName = null;
                    int item = Marshal.SizeOf<PDH_FMT_COUNTERVALUE_ITEM_DOUBLE>();
                    for (int i = 0; i < count; i++)
                    {
                        var v = Marshal.PtrToStructure<PDH_FMT_COUNTERVALUE_ITEM_DOUBLE>(buf + i * item);
                        if (v.CStatus != 0) continue;
                        double kelvin = _pdhHighPrecision ? v.DoubleValue / 10.0 : v.DoubleValue;
                        double c = kelvin - 273.15;
                        if (c < -20 || c > 150) continue;   // a zone that reports nothing sensible is skipped
                        if (c > best) { best = c; bestName = Marshal.PtrToStringUni(v.szName); }
                    }
                    return best == double.MinValue ? (null, null) : (Math.Round(best, 1), bestName);
                }
                finally { Marshal.FreeHGlobal(buf); }
            }
            catch (Exception ex) { Log.Warn("Temperature not read: " + ex.Message); return (null, null); }
        }

        /// <summary>The processes using the most memory, with their processor share since the last call.</summary>
        public List<ProcessUse> TopProcesses(int take = 6, bool byCpu = false)
        {
            var now = DateTime.Now;
            double wall = _lastProcAt == DateTime.MinValue ? 0 : (now - _lastProcAt).TotalMilliseconds * Environment.ProcessorCount;
            var list = new List<ProcessUse>();
            var seen = new Dictionary<int, TimeSpan>();
            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    var u = new ProcessUse { Id = p.Id, Name = p.ProcessName, MemoryBytes = p.WorkingSet64 };
                    try
                    {
                        var cpu = p.TotalProcessorTime;
                        seen[p.Id] = cpu;
                        if (wall > 0 && _lastProcCpu.TryGetValue(p.Id, out var before))
                            u.CpuPercent = Math.Round(Math.Clamp(100.0 * (cpu - before).TotalMilliseconds / wall, 0, 100), 1);
                    }
                    catch { }   // a protected process does not give its processor time; its memory still counts
                    if (p.Id != 0) list.Add(u);
                }
                catch { }
                finally { p.Dispose(); }
            }
            _lastProcCpu.Clear();
            foreach (var kv in seen) _lastProcCpu[kv.Key] = kv.Value;
            _lastProcAt = now;
            var ordered = byCpu ? list.OrderByDescending(x => x.CpuPercent ?? -1).ThenByDescending(x => x.MemoryBytes) : list.OrderByDescending(x => x.MemoryBytes);
            return ordered.Take(take).ToList();
        }

        public void Dispose()
        {
            if (_pdhQuery != IntPtr.Zero) { PdhCloseQuery(_pdhQuery); _pdhQuery = IntPtr.Zero; }
        }

        private static ulong ToULong(FILETIME ft) => ((ulong)(uint)ft.dwHighDateTime << 32) | (uint)ft.dwLowDateTime;

        [StructLayout(LayoutKind.Sequential)] private struct FILETIME { public int dwLowDateTime; public int dwHighDateTime; }
        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
        {
            public uint dwLength, dwMemoryLoad;
            public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct PDH_FMT_COUNTERVALUE_ITEM_DOUBLE { public IntPtr szName; public uint CStatus; public double DoubleValue; }

        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GetSystemTimes(out FILETIME idle, out FILETIME kernel, out FILETIME user);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] private static extern uint PdhOpenQuery(string source, IntPtr user, out IntPtr query);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] private static extern uint PdhAddEnglishCounter(IntPtr query, string path, IntPtr user, out IntPtr counter);
        [DllImport("pdh.dll")] private static extern uint PdhCollectQueryData(IntPtr query);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] private static extern uint PdhGetFormattedCounterArray(IntPtr counter, uint format, ref uint size, ref uint count, IntPtr buffer);
        [DllImport("pdh.dll")] private static extern uint PdhCloseQuery(IntPtr query);
    }
}
