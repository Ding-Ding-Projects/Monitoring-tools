using System;
using System.Collections.Generic;

namespace MonitoringTools.Core.Health
{
    public enum HealthKind { CpuHot, CpuOverload, RamOverload, LowDisk }

    /// <summary>What a warning is about: its kind, the key that snoozes it, the reading and the limit it crossed.</summary>
    public sealed class HealthAlert
    {
        public HealthKind Kind { get; set; }
        /// <summary>"cpu-hot", "cpu-load", "ram" or "disk:" with the drive root.</summary>
        public string Key { get; set; }
        public double Value { get; set; }
        public double Limit { get; set; }
        public DriveReport Drive { get; set; }
        public HealthSample Sample { get; set; }
        public DateTime Since { get; set; }
    }

    /// <summary>
    /// Decides when a warning opens. A reading must stay over its limit for the sustain time (a short spike never opens a
    /// dialog). Once open or dismissed, the same warning stays quiet until the reading falls back under the limit by a small
    /// margin, so it cannot flap; a snooze keeps it quiet for its time whatever the reading does. Pure, so it is tested
    /// without a real computer under load.
    /// </summary>
    public sealed class HealthRules
    {
        private readonly Dictionary<string, DateTime> _overSince = new Dictionary<string, DateTime>();
        private readonly HashSet<string> _latched = new HashSet<string>();

        /// <summary>The margin under the limit a reading must reach before its warning can open again.</summary>
        public const double Hysteresis = 5;

        /// <summary>Feeds one reading. Returns true when the warning for <paramref name="key"/> should open now.</summary>
        public bool Feed(string key, double value, double limit, DateTime now, TimeSpan sustain, DateTime? snoozedUntil)
            => Feed(key, value, limit, now, sustain, snoozedUntil, out _);

        internal bool Feed(string key, double value, double limit, DateTime now, TimeSpan sustain, DateTime? snoozedUntil, out bool recovered)
        {
            recovered = false;
            if (value < limit)
            {
                _overSince.Remove(key);
                if (value <= limit - Hysteresis) recovered = _latched.Remove(key);
                return false;
            }
            if (!_overSince.TryGetValue(key, out var since)) { since = now; _overSince[key] = now; }
            if (_latched.Contains(key)) return false;
            if (snoozedUntil.HasValue && now < snoozedUntil.Value) return false;
            if (now - since < sustain) return false;
            _latched.Add(key);
            return true;
        }

        public DateTime OverSince(string key, DateTime fallback) => _overSince.TryGetValue(key, out var d) ? d : fallback;

        /// <summary>Forgets a warning's state, so it can open again as soon as the reading is over its limit for the sustain time.</summary>
        public void Reset(string key) { _overSince.Remove(key); _latched.Remove(key); }

        /// <summary>A drive is low when its free space is under both the share and the gigabytes limits.</summary>
        public static bool IsLow(long freeBytes, long totalBytes, int percent, int gb)
        {
            if (totalBytes <= 0) return false;
            double share = 100.0 * freeBytes / totalBytes;
            return share < percent && freeBytes < (long)gb * 1024L * 1024 * 1024;
        }
    }
}
