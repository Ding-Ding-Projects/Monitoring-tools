using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace MonitoringTools.Core.Health
{
    /// <summary>
    /// Reads the computer's health every five seconds and the drives every minute on a background thread, keeps the
    /// latest reading for the Storage and health page, and raises <see cref="Alert"/> on the UI thread when one of the four
    /// warnings (processor too hot, processor overloaded, memory overloaded, low drive space) should open.
    /// </summary>
    public sealed class HealthWatch : IDisposable
    {
        public const string KeyCpuHot = "cpu-hot", KeyCpuLoad = "cpu-load", KeyRam = "ram", KeyDiskPrefix = "disk:";

        private readonly HealthSampler _sampler = new HealthSampler();
        private readonly HealthRules _rules = new HealthRules();
        private Timer _timer;
        private int _tick;
        private int _busy;

        public HealthSample Latest { get; private set; }
        public List<DriveReport> Drives { get; private set; } = new List<DriveReport>();
        /// <summary>The last few minutes of readings, oldest first, for the page's small charts.</summary>
        public List<HealthSample> Recent { get; } = new List<HealthSample>();

        /// <summary>Raised on the UI thread after each reading.</summary>
        public event Action Sampled;
        /// <summary>Raised on the UI thread when a warning should open.</summary>
        public event Action<HealthAlert> Alert;
        /// <summary>Raised on the UI thread when an alert's reading returns to normal.</summary>
        public event Action<string> Recovered;

        public void Start()
        {
            _timer = new Timer(_ => Tick(), null, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5));
        }

        /// <summary>The processes using the most, read now (it takes a moment, so call it off the UI thread).</summary>
        public List<ProcessUse> TopProcesses(bool byCpu) { lock (_sampler) return _sampler.TopProcesses(6, byCpu); }

        /// <summary>Lets a dismissed or snoozed warning open again as soon as its reading is over the limit for the sustain time.</summary>
        public void Forget(string key) { lock (_rules) _rules.Reset(key); }

        public void RefreshDrivesNow()
        {
            try { Drives = StorageCleanup.Drives(); } catch (Exception ex) { Log.Warn("Drives not read: " + ex.Message); }
        }

        /// <summary>Takes one reading now (captures and checks, which never start the timer).</summary>
        internal void ReadNow() => Tick();

        private void Tick()
        {
            if (Interlocked.Exchange(ref _busy, 1) == 1) return;
            try
            {
                HealthSample s;
                lock (_sampler) s = _sampler.Read();
                Latest = s;
                lock (Recent) { Recent.Add(s); if (Recent.Count > 72) Recent.RemoveAt(0); }   // six minutes
                if (_tick++ % 12 == 0) RefreshDrivesNow();

                var alerts = new List<HealthAlert>();
                var recoveries = new List<string>();
                var set = Settings.Current;
                if (set.HealthWatchEnabled)
                {
                    var now = DateTime.Now;
                    var sustain = TimeSpan.FromSeconds(Math.Max(5, set.HealthSustainSeconds));
                    DateTime? Snooze(string key) => set.HealthSnoozed != null && set.HealthSnoozed.TryGetValue(key, out var d) ? d : (DateTime?)null;
                    void Check(bool on, string key, HealthKind kind, double? value, double limit, TimeSpan hold)
                    {
                        if (!on || value == null) return;
                        bool open;
                        bool recovered;
                        DateTime since;
                        lock (_rules)
                        {
                            open = _rules.Feed(key, value.Value, limit, now, hold, Snooze(key), out recovered);
                            since = _rules.OverSince(key, now);
                        }
                        if (recovered) recoveries.Add(key);
                        if (open) alerts.Add(new HealthAlert { Kind = kind, Key = key, Value = value.Value, Limit = limit, Sample = s, Since = since });
                    }
                    Check(set.CpuHotEnabled, KeyCpuHot, HealthKind.CpuHot, s.CpuTempC, set.CpuHotC, TimeSpan.FromSeconds(Math.Min(30, sustain.TotalSeconds)));
                    Check(set.CpuOverloadEnabled, KeyCpuLoad, HealthKind.CpuOverload, s.CpuPercent, set.CpuOverloadPercent, sustain);
                    Check(set.RamOverloadEnabled, KeyRam, HealthKind.RamOverload, s.RamPercent, set.RamOverloadPercent, sustain);
                    if (set.LowDiskEnabled)
                    {
                        foreach (var d in Drives)
                        {
                            if (set.LowDiskIgnored != null && set.LowDiskIgnored.Contains(d.Root, StringComparer.OrdinalIgnoreCase)) continue;
                            string key = KeyDiskPrefix + d.Root;
                            bool low = HealthRules.IsLow(d.FreeBytes, d.TotalBytes, set.LowDiskPercent, set.LowDiskGb);
                            // A healthy drive clears the latch as soon as either free-space limit is met.
                            bool open;
                            bool recovered;
                            lock (_rules) open = _rules.Feed(key, low ? 1 : 1 - HealthRules.Hysteresis, 1, now, TimeSpan.Zero, Snooze(key), out recovered);
                            if (recovered) recoveries.Add(key);
                            if (open) alerts.Add(new HealthAlert { Kind = HealthKind.LowDisk, Key = key, Value = d.FreePercent, Limit = set.LowDiskPercent, Drive = d, Sample = s, Since = now });
                        }
                    }
                }
                var app = System.Windows.Application.Current;
                app?.Dispatcher.BeginInvoke(new Action(() =>
                {
                    foreach (var key in recoveries) Recovered?.Invoke(key);
                    Sampled?.Invoke();
                    foreach (var a in alerts) Alert?.Invoke(a);
                }));
            }
            catch (Exception ex) { Log.Warn("Health reading failed: " + ex.Message); }
            finally { Interlocked.Exchange(ref _busy, 0); }
        }

        public void Dispose()
        {
            _timer?.Dispose();
            _sampler.Dispose();
        }
    }
}
