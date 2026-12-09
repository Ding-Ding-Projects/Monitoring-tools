using System;
using System.IO;
using System.Linq;
using MonitoringTools.Core.Health;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>The health warnings open only after a sustained reading, stay quiet once shown, honour a snooze, and the clean-up stays inside its folders.</summary>
        private static void HealthChecks(string dir)
        {
            Check("health: a warning opens only after the reading stays over its limit for the sustain time", () =>
            {
                var r = new HealthRules();
                var t0 = new DateTime(2026, 12, 7, 12, 0, 0);
                var hold = TimeSpan.FromSeconds(60);
                if (r.Feed("cpu-load", 95, 90, t0, hold, null)) return "opened on the first reading";
                if (r.Feed("cpu-load", 95, 90, t0.AddSeconds(30), hold, null)) return "opened before the sustain time";
                if (r.Feed("cpu-load", 50, 90, t0.AddSeconds(40), hold, null)) return "a low reading opened it";
                if (r.Feed("cpu-load", 95, 90, t0.AddSeconds(70), hold, null)) return "a dip did not restart the sustain clock";
                if (!r.Feed("cpu-load", 95, 90, t0.AddSeconds(131), hold, null)) return "did not open after 61 seconds over the limit";
                return null;
            });

            Check("health: once shown it stays quiet until the reading drops under the limit by the margin, and a snooze holds it", () =>
            {
                var r = new HealthRules();
                var t0 = new DateTime(2026, 12, 7, 12, 0, 0);
                var hold = TimeSpan.Zero;
                if (!r.Feed("ram", 95, 90, t0, hold, null)) return "did not open";
                if (r.Feed("ram", 96, 90, t0.AddSeconds(5), hold, null)) return "opened twice for the same episode";
                r.Feed("ram", 88, 90, t0.AddSeconds(10), hold, null, out bool recovered);
                if (recovered) return "reported recovery inside the margin";
                if (r.Feed("ram", 95, 90, t0.AddSeconds(15), hold, null)) return "flapped back open without dropping by the margin";
                r.Feed("ram", 85, 90, t0.AddSeconds(20), hold, null, out recovered);
                if (!recovered) return "did not report recovery at the margin";
                r.Feed("ram", 80, 90, t0.AddSeconds(21), hold, null, out recovered);
                if (recovered) return "reported recovery twice";
                if (r.Feed("ram", 95, 90, t0.AddSeconds(25), hold, t0.AddHours(1))) return "opened while snoozed";
                if (!r.Feed("ram", 95, 90, t0.AddHours(1).AddSeconds(1), hold, t0.AddHours(1))) return "did not open after the snooze ended";
                return null;
            });

            Check("health: a drive is low only when it is under both the share and the gigabytes limits", () =>
            {
                long gb = 1024L * 1024 * 1024;
                if (!HealthRules.IsLow(9 * gb, 256 * gb, 10, 20)) return "9 GB free of 256 GB was not low";
                if (HealthRules.IsLow(150 * gb, 2048 * gb, 10, 20)) return "150 GB free of 2 TB was called low";
                if (HealthRules.IsLow(30 * gb, 64 * gb, 10, 20)) return "half empty was called low";
                if (HealthRules.IsLow(0, 0, 10, 20)) return "a drive with no size was called low";
                return null;
            });

            Check("health: clean-up targets only list folders on the chosen drive and the Recycle Bin is on every drive", () =>
            {
                foreach (var d in StorageCleanup.Drives())
                {
                    var targets = StorageCleanup.TargetsFor(d.Root);
                    if (!targets.Any(t => t.IsRecycleBin)) return d.Root + " has no Recycle Bin target";
                    var stray = targets.SelectMany(t => t.Folders).FirstOrDefault(f => !StorageCleanup.OnDrive(f, d.Root));
                    if (stray != null) return "a folder off " + d.Root + " was listed: " + stray;
                }
                return null;
            });

            Check("health: cleaning a temporary-style folder removes old files, keeps new ones and never leaves the folder", () =>
            {
                var cleanDir = Path.Combine(dir, "health-clean");
                var outside = Path.Combine(dir, "health-outside.txt");
                Directory.CreateDirectory(Path.Combine(cleanDir, "sub"));
                File.WriteAllText(outside, "keep me");
                var old = Path.Combine(cleanDir, "sub", "old.tmp"); File.WriteAllText(old, new string('x', 2048)); File.SetLastWriteTime(old, DateTime.Now.AddDays(-3));
                var fresh = Path.Combine(cleanDir, "fresh.tmp"); File.WriteAllText(fresh, "new");
                var target = new CleanupTarget { Id = "test", Title = "Test", Folders = { cleanDir }, KeepNewerThan = TimeSpan.FromDays(1) };
                var root = Path.GetPathRoot(cleanDir);
                StorageCleanup.ScanAsync(root, new[] { target }, default).GetAwaiter().GetResult();
                if (target.Files != 1 || target.Bytes != 2048) return $"scan found {target.Files} files, {target.Bytes} bytes";
                var r = StorageCleanup.CleanAsync(root, new[] { target }, null, default).GetAwaiter().GetResult();
                if (File.Exists(old)) return "the old file stayed";
                if (!File.Exists(fresh)) return "the new file was removed";
                if (!File.Exists(outside)) return "a file outside the folder was removed";
                if (!Directory.Exists(cleanDir)) return "the target folder itself was removed";
                if (Directory.Exists(Path.Combine(cleanDir, "sub"))) return "the emptied sub-folder stayed";
                if (r.FreedBytes != 2048 || r.Removed != 1) return $"reported {r.Removed} removed, {r.FreedBytes} bytes";
                return null;
            });

            Check("health: each warning dialog opens with its title, live value and actions, and closes on Esc as dismissed", () =>
            {
                var drive = new DriveReport { Root = "C:\\", Label = "Sample", TotalBytes = 256L << 30, FreeBytes = 9L << 30 };
                var sample = new HealthSample { CpuPercent = 97, RamPercent = 94, RamTotalBytes = 16UL << 30, RamFreeBytes = 1UL << 30, CpuTempC = 93, TempSource = "TZ00" };
                foreach (var k in new[] { HealthKind.CpuHot, HealthKind.CpuOverload, HealthKind.RamOverload, HealthKind.LowDisk })
                {
                    var a = new HealthAlert { Kind = k, Key = "test:" + k, Value = 93, Limit = 90, Sample = sample, Drive = k == HealthKind.LowDisk ? drive : null, Since = DateTime.Now.AddSeconds(-70) };
                    string how = null;
                    var d = new HealthAlertDialog(a, () => sample, _ => new System.Collections.Generic.List<ProcessUse> { new ProcessUse { Name = "sample", MemoryBytes = 1 << 30, CpuPercent = 50 } }, _ => { });
                    d.Finished += h => how = h;
                    d.Show();
                    string expect = k switch { HealthKind.CpuHot => "93 °C", HealthKind.LowDisk => "9.0 GB free", _ => k == HealthKind.CpuOverload ? "97%" : "94%" };
                    if (d.ValueText != expect) { d.Close(); return $"{k}: value showed \"{d.ValueText}\", expected \"{expect}\""; }
                    if (!d.Topmost || d.ShowActivated) { d.Close(); return k + ": not on top, or it takes the keyboard"; }
                    d.PressEscapeForTest();
                    if (how != "dismiss") { if (d.IsVisible) d.Close(); return k + ": Esc did not close it as dismissed (got " + (how ?? "nothing") + ")"; }
                }
                return null;
            });
        }
    }
}
