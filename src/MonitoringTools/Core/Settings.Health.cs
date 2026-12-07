using System;
using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Settings owned by the Storage and health page: the four warnings and their limits.</summary>
    public sealed partial class Settings
    {
        /// <summary>Master switch for the health warnings. On by default.</summary>
        public bool HealthWatchEnabled { get; set; } = true;

        public bool CpuHotEnabled { get; set; } = true;
        /// <summary>Warn when the hottest thermal zone stays at or above this, in degrees Celsius.</summary>
        public int CpuHotC { get; set; } = 90;

        public bool CpuOverloadEnabled { get; set; } = true;
        public int CpuOverloadPercent { get; set; } = 90;

        public bool RamOverloadEnabled { get; set; } = true;
        public int RamOverloadPercent { get; set; } = 90;

        /// <summary>How long a reading must stay over its limit before the warning opens, in seconds.</summary>
        public int HealthSustainSeconds { get; set; } = 60;

        public bool LowDiskEnabled { get; set; } = true;
        /// <summary>A drive is low when its free space is under this share of its size…</summary>
        public int LowDiskPercent { get; set; } = 10;
        /// <summary>…and also under this many gigabytes, so a large drive with plenty of room left is never called low.</summary>
        public int LowDiskGb { get; set; } = 20;
        /// <summary>Drive roots (such as "D:\") the low space warning leaves alone.</summary>
        public List<string> LowDiskIgnored { get; set; } = new List<string>();

        /// <summary>Per warning ("cpu-hot", "cpu-load", "ram", "disk:C:\"), quiet until this local time.</summary>
        public Dictionary<string, DateTime> HealthSnoozed { get; set; } = new Dictionary<string, DateTime>();
    }
}
