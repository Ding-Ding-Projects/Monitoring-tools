using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.Health
{
    /// <summary>One drive as Windows reports it.</summary>
    public sealed class DriveReport
    {
        public string Root { get; set; }
        public string Label { get; set; }
        public string Format { get; set; }
        public DriveType Type { get; set; }
        public long TotalBytes { get; set; }
        public long FreeBytes { get; set; }
        public long UsedBytes => TotalBytes - FreeBytes;
        public double FreePercent => TotalBytes <= 0 ? 0 : 100.0 * FreeBytes / TotalBytes;
        public bool IsSystem { get; set; }
        /// <summary>"C:" plus the volume label when it has one.</summary>
        public string Display => Root.TrimEnd('\\') + (string.IsNullOrWhiteSpace(Label) ? "" : " (" + Label + ")");
    }

    /// <summary>A kind of leftover the manager can clear on one drive, with what a scan found.</summary>
    public sealed class CleanupTarget
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
        /// <summary>The folders it clears. Empty for the Recycle Bin, which Windows empties itself.</summary>
        public List<string> Folders { get; set; } = new List<string>();
        /// <summary>Only files whose name matches one of these are removed (for example thumbcache_*.db). Empty means every file.</summary>
        public List<string> Patterns { get; set; } = new List<string>();
        /// <summary>Files changed more recently than this are kept, so a program using its temporary files is not broken.</summary>
        public TimeSpan KeepNewerThan { get; set; } = TimeSpan.Zero;
        public bool NeedsAdmin { get; set; }
        public bool IsRecycleBin { get; set; }
        public long Bytes { get; set; }
        public int Files { get; set; }
        public bool Scanned { get; set; }
    }

    /// <summary>What a clean-up did: what it freed, what it left and why.</summary>
    public sealed class CleanupResult
    {
        public long FreedBytes { get; set; }
        public int Removed { get; set; }
        public int Skipped { get; set; }
        public List<string> Notes { get; } = new List<string>();
    }

    /// <summary>A folder and its size, for the "what is using this drive" list.</summary>
    public sealed class FolderSize
    {
        public string Path { get; set; }
        public long Bytes { get; set; }
        public int Unreadable { get; set; }
    }

    /// <summary>
    /// Drives, the clean-up targets on each one and the largest folders. It only ever clears known caches and leftovers
    /// (temporary files, crash dumps, error reports, the thumbnail cache, the Windows update download cache and the Recycle
    /// Bin). Every removal is permanent, so the page asks first; files in use or not allowed are skipped and counted, never forced.
    /// </summary>
    public static class StorageCleanup
    {
        public static List<DriveReport> Drives()
        {
            var sys = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) ?? "C:\\";
            var list = new List<DriveReport>();
            foreach (var d in DriveInfo.GetDrives())
            {
                try
                {
                    if (!d.IsReady || (d.DriveType != DriveType.Fixed && d.DriveType != DriveType.Removable)) continue;
                    list.Add(new DriveReport
                    {
                        Root = d.RootDirectory.FullName, Label = d.VolumeLabel, Format = d.DriveFormat, Type = d.DriveType,
                        TotalBytes = d.TotalSize, FreeBytes = d.AvailableFreeSpace,
                        IsSystem = string.Equals(d.RootDirectory.FullName, sys, StringComparison.OrdinalIgnoreCase),
                    });
                }
                catch { }   // a drive that goes away while it is read is simply left out
            }
            return list.OrderByDescending(x => x.IsSystem).ThenBy(x => x.Root).ToList();
        }

        /// <summary>The targets that live on <paramref name="root"/>. The Recycle Bin is on every drive.</summary>
        public static List<CleanupTarget> TargetsFor(string root)
        {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string data = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            var all = new List<CleanupTarget>
            {
                new CleanupTarget { Id = "temp-user", Title = "Your temporary files", Detail = "Files programs left in your temporary folder. Anything changed in the last day is kept, so a running program is not disturbed.",
                    Folders = { Path.GetTempPath() }, KeepNewerThan = TimeSpan.FromDays(1) },
                new CleanupTarget { Id = "temp-windows", Title = "Windows temporary files", Detail = "The shared Windows temporary folder. Some files need administrator rights and are skipped without them.",
                    Folders = { Path.Combine(win, "Temp") }, KeepNewerThan = TimeSpan.FromDays(1), NeedsAdmin = true },
                new CleanupTarget { Id = "crash-dumps", Title = "Crash dumps", Detail = "Memory dumps written when a program or Windows crashed. Only needed if someone asked you to send one.",
                    Folders = { Path.Combine(local, "CrashDumps"), Path.Combine(win, "Minidump") } },
                new CleanupTarget { Id = "error-reports", Title = "Windows error reports", Detail = "Reports Windows Error Reporting kept after they were sent or queued.",
                    Folders = { Path.Combine(data, "Microsoft", "Windows", "WER", "ReportArchive"), Path.Combine(data, "Microsoft", "Windows", "WER", "ReportQueue"),
                                Path.Combine(local, "Microsoft", "Windows", "WER", "ReportArchive"), Path.Combine(local, "Microsoft", "Windows", "WER", "ReportQueue") } },
                new CleanupTarget { Id = "thumbnails", Title = "Thumbnail cache", Detail = "Small pictures File Explorer keeps for previews. They are made again when needed; the files Explorer has open are skipped.",
                    Folders = { Path.Combine(local, "Microsoft", "Windows", "Explorer") }, Patterns = { "thumbcache_*.db", "iconcache_*.db" } },
                new CleanupTarget { Id = "update-cache", Title = "Windows Update downloads", Detail = "Update files Windows already downloaded. Windows downloads again whatever it still needs. Needs administrator rights.",
                    Folders = { Path.Combine(win, "SoftwareDistribution", "Download") }, NeedsAdmin = true, KeepNewerThan = TimeSpan.FromDays(1) },
                new CleanupTarget { Id = "recycle-bin", Title = "Recycle Bin", Detail = "Files you deleted on this drive. Emptying it removes them for good.", IsRecycleBin = true },
            };
            return all.Where(t => t.IsRecycleBin || t.Folders.Any(f => OnDrive(f, root))).Select(t =>
            {
                t.Folders = t.Folders.Where(f => OnDrive(f, root)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                return t;
            }).ToList();
        }

        public static bool OnDrive(string path, string root) =>
            !string.IsNullOrEmpty(path) && string.Equals(Path.GetPathRoot(Path.GetFullPath(path)), root, StringComparison.OrdinalIgnoreCase);

        private static IEnumerable<FileInfo> Candidates(CleanupTarget t, DateTime now)
        {
            var opts = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (var folder in t.Folders)
            {
                if (!Directory.Exists(folder)) continue;
                var patterns = t.Patterns.Count == 0 ? new List<string> { "*" } : t.Patterns;
                foreach (var pat in patterns)
                {
                    IEnumerable<string> files;
                    try { files = Directory.EnumerateFiles(folder, pat, t.Patterns.Count == 0 ? opts : new EnumerationOptions { IgnoreInaccessible = true }); }
                    catch { continue; }
                    foreach (var f in files)
                    {
                        FileInfo fi;
                        try { fi = new FileInfo(f); if (now - fi.LastWriteTime < t.KeepNewerThan) continue; }
                        catch { continue; }
                        yield return fi;
                    }
                }
            }
        }

        /// <summary>Measures what each target would free. Nothing is removed.</summary>
        public static Task ScanAsync(string root, IList<CleanupTarget> targets, CancellationToken ct) => Task.Run(() =>
        {
            var now = DateTime.Now;
            foreach (var t in targets)
            {
                ct.ThrowIfCancellationRequested();
                long bytes = 0; int files = 0;
                if (t.IsRecycleBin)
                {
                    var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
                    if (SHQueryRecycleBin(root, ref info) == 0) { bytes = info.i64Size; files = (int)Math.Min(int.MaxValue, info.i64NumItems); }
                }
                else foreach (var fi in Candidates(t, now)) { ct.ThrowIfCancellationRequested(); try { bytes += fi.Length; files++; } catch { } }
                t.Bytes = bytes; t.Files = files; t.Scanned = true;
            }
        }, ct);

        /// <summary>Removes what the chosen targets hold. Files in use or not allowed are skipped and counted.</summary>
        public static Task<CleanupResult> CleanAsync(string root, IEnumerable<CleanupTarget> targets, IProgress<string> progress, CancellationToken ct) => Task.Run(() =>
        {
            var r = new CleanupResult();
            var now = DateTime.Now;
            foreach (var t in targets)
            {
                ct.ThrowIfCancellationRequested();
                progress?.Report(t.Title);
                if (t.IsRecycleBin)
                {
                    var before = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
                    SHQueryRecycleBin(root, ref before);
                    const int SHERB_NOCONFIRMATION = 1, SHERB_NOPROGRESSUI = 2, SHERB_NOSOUND = 4;
                    int hr = before.i64NumItems == 0 ? 0 : SHEmptyRecycleBin(IntPtr.Zero, root, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                    if (hr == 0) { r.FreedBytes += before.i64Size; r.Removed += (int)Math.Min(int.MaxValue, before.i64NumItems); }
                    else r.Notes.Add($"Recycle Bin: Windows could not empty it (0x{hr:X8}).");
                    continue;
                }
                int skipped = 0;
                foreach (var fi in Candidates(t, now).ToList())
                {
                    ct.ThrowIfCancellationRequested();
                    try
                    {
                        long len = fi.Length;
                        if ((fi.Attributes & FileAttributes.ReadOnly) != 0) fi.Attributes &= ~FileAttributes.ReadOnly;
                        fi.Delete();
                        r.FreedBytes += len; r.Removed++;
                    }
                    catch { skipped++; }
                }
                // empty folders the clean-up left behind go too, never the target folder itself
                foreach (var folder in t.Folders.Where(Directory.Exists))
                {
                    try
                    {
                        foreach (var d in Directory.EnumerateDirectories(folder, "*", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint })
                                     .OrderByDescending(x => x.Length).ToList())
                            try { if (!Directory.EnumerateFileSystemEntries(d).Any()) Directory.Delete(d); } catch { }
                    }
                    catch { }
                }
                if (skipped > 0)
                {
                    r.Skipped += skipped;
                    r.Notes.Add($"{t.Title}: {skipped} {(skipped == 1 ? "file was" : "files were")} in use or not allowed and stayed" + (t.NeedsAdmin && !ServiceHost.IsElevated ? " (run as administrator to clear them)." : "."));
                }
            }
            return r;
        }, ct);

        /// <summary>The largest folders directly under <paramref name="folder"/>, measured in the background.</summary>
        public static Task<List<FolderSize>> LargestFoldersAsync(string folder, int take, IProgress<string> progress, CancellationToken ct) => Task.Run(() =>
        {
            var result = new List<FolderSize>();
            IEnumerable<string> dirs;
            try { dirs = Directory.EnumerateDirectories(folder, "*", new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint }).ToList(); }
            catch { return result; }
            var opts = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (var d in dirs)
            {
                ct.ThrowIfCancellationRequested();
                progress?.Report(d);
                long bytes = 0; int unreadable = 0;
                try
                {
                    foreach (var fi in new DirectoryInfo(d).EnumerateFiles("*", opts))
                    {
                        ct.ThrowIfCancellationRequested();
                        try { bytes += fi.Length; } catch { unreadable++; }
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch { unreadable++; }
                result.Add(new FolderSize { Path = d, Bytes = bytes, Unreadable = unreadable });
            }
            return result.OrderByDescending(x => x.Bytes).Take(take).ToList();
        }, ct);

        public static string Size(long bytes)
        {
            string[] u = { "B", "KB", "MB", "GB", "TB" };
            double v = bytes; int i = 0;
            while (v >= 1024 && i < u.Length - 1) { v /= 1024; i++; }
            return (i == 0 ? v.ToString("0") : v.ToString(v >= 100 ? "0" : "0.0")) + " " + u[i];
        }

        [StructLayout(LayoutKind.Sequential)]   // 64-bit Windows packs this on 8 bytes (24 in all)
        private struct SHQUERYRBINFO { public int cbSize; public long i64Size; public long i64NumItems; }
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] private static extern int SHQueryRecycleBin(string root, ref SHQUERYRBINFO info);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] private static extern int SHEmptyRecycleBin(IntPtr hwnd, string root, int flags);
    }
}
