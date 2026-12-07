using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MonitoringTools.Core.Health;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI
{
    // Captures for the Storage and health page and its four warnings. The page shows this machine's real readings and
    // drives. The warnings are opened with sample readings (no capture machine is overheating on cue), so their captions
    // say "sample readings".
    public static partial class ScreenshotRunner
    {
        private static readonly System.Collections.Generic.List<ProcessUse> SampleProcesses = new System.Collections.Generic.List<ProcessUse>
        {
            new ProcessUse { Name = "blender", CpuPercent = 41.2, MemoryBytes = 3_300_000_000 },
            new ProcessUse { Name = "chrome", CpuPercent = 18.6, MemoryBytes = 2_550_000_000 },
            new ProcessUse { Name = "ffmpeg", CpuPercent = 12.9, MemoryBytes = 432_000_000 },
            new ProcessUse { Name = "MsMpEng", CpuPercent = 6.3, MemoryBytes = 333_000_000 },
            new ProcessUse { Name = "Code", CpuPercent = 4.8, MemoryBytes = 1_700_000_000 },
            new ProcessUse { Name = "dwm", CpuPercent = 2.1, MemoryBytes = 224_000_000 },
        };

        private static async Task HealthScenes(ControlCentreWindow cc)
        {
            App.Health?.ReadNow();
            await Task.Delay(1200);
            App.Health?.ReadNow();   // the processor load needs two readings
            await Task.Delay(600);

            void ScrollTo(string text)
            {
                cc.UpdateLayout();
                var target = SelfTest.Descend<TextBlock>(cc).FirstOrDefault(t => t.Text == text || (t.Text ?? "").StartsWith(text));
                if (target == null) { cc.Scroller.ScrollToTop(); return; }
                var top = target.TranslatePoint(new Point(0, 0), cc.Scroller);
                cc.Scroller.ScrollToVerticalOffset(Math.Max(0, cc.Scroller.VerticalOffset + top.Y - 24));
            }

            const long Gb = 1024L * 1024 * 1024;
            ControlCentreWindow.DrivesForCapture = new System.Collections.Generic.List<DriveReport>
            {
                new DriveReport { Root = "C:\\", Label = "Windows", Format = "NTFS", Type = System.IO.DriveType.Fixed, TotalBytes = 476 * Gb, FreeBytes = 110 * Gb, IsSystem = true },
                new DriveReport { Root = "D:\\", Label = "Data", Format = "NTFS", Type = System.IO.DriveType.Fixed, TotalBytes = 1823 * Gb, FreeBytes = 1208 * Gb },
                new DriveReport { Root = "E:\\", Label = "Games", Format = "NTFS", Type = System.IO.DriveType.Fixed, TotalBytes = 931 * Gb, FreeBytes = 9 * Gb },
                new DriveReport { Root = "F:\\", Label = "USB", Format = "exFAT", Type = System.IO.DriveType.Removable, TotalBytes = 58 * Gb, FreeBytes = 22 * Gb },
            };
            cc.Navigate("health");
            await Shot(cc, "health-live", "Storage and health: live processor, memory and temperature readings from this machine", 900);
            ScrollTo("Warnings");
            await Shot(cc, "health-warnings", "Storage and health: the four warnings, their limits and the preview buttons", 600);
            ScrollTo("Drives");
            await Shot(cc, "health-drives", "Storage and health: every drive with its free space (sample drives), and the clean-up list for the chosen one", 600);

            var drive = ControlCentreWindow.DrivesForCapture[2];   // the sample drive that is low
            var sampleDrive = new DriveReport { Root = drive.Root, Label = drive.Label, Format = drive.Format, TotalBytes = drive.TotalBytes, FreeBytes = Math.Min(drive.FreeBytes, drive.TotalBytes / 14), IsSystem = drive.IsSystem };
            var sample = new HealthSample { CpuPercent = 97, RamPercent = 94, RamTotalBytes = 16UL << 30, RamFreeBytes = 1UL << 30, CpuTempC = 94, TempSource = "sample" };
            var scenes = new (HealthKind Kind, string Name, string Caption, double Value)[]
            {
                (HealthKind.CpuHot, "health-warn-hot", "Processor too hot warning, opened with sample readings", 94),
                (HealthKind.CpuOverload, "health-warn-cpu", "Processor overloaded warning with the busiest programs, opened with sample readings", 97),
                (HealthKind.RamOverload, "health-warn-ram", "Memory overloaded warning with the programs using the most memory, opened with sample readings", 94),
                (HealthKind.LowDisk, "health-warn-disk", "Low disk space warning with Clean up, opened with a sample free space figure", sampleDrive.FreePercent),
            };
            foreach (var s in scenes)
            {
                var a = new HealthAlert { Kind = s.Kind, Key = "capture:" + s.Kind, Value = s.Value, Limit = s.Kind == HealthKind.LowDisk ? 10 : 90, Sample = sample, Drive = s.Kind == HealthKind.LowDisk ? sampleDrive : null, Since = DateTime.Now.AddSeconds(-75) };
                var d = new HealthAlertDialog(a, () => sample, byCpu => SampleProcesses, _ => { });   // sample programs: a public capture never lists this machine's own
                d.Show();
                await Shot(d, s.Name, s.Caption, s.Kind == HealthKind.LowDisk ? 900 : 2600);
                d.Close();
            }
            ControlCentreWindow.DrivesForCapture = null;
        }
    }
}
