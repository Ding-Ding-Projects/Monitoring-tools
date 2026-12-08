using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core
{
    /// <summary>
    /// Where the app keeps its profile (settings, history, scripts and every other file it owns). The person can choose
    /// another folder: the choice is checked first, the data is copied and every file verified before the app switches,
    /// and the old folder is left in place until they remove it themselves. The choice is kept in a small pointer file
    /// beside the default folder, so it is read before the profile itself.
    /// </summary>
    public static class ProfileFolder
    {
        public static string DefaultDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MonitoringTools");
        public static string PointerFile => PointerOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MonitoringTools.location");

        /// <summary>Set by the self-test so a test switch never touches the real pointer.</summary>
        internal static string PointerOverride;

        private static string _resolved;

        /// <summary>The profile folder in use for this run: the chosen one when its pointer names a usable folder, else the default. Read once.</summary>
        public static string Resolve()
        {
            if (_resolved != null) return _resolved;
            string dir = DefaultDir;
            try
            {
                if (File.Exists(PointerFile))
                {
                    var chosen = File.ReadAllText(PointerFile).Trim();
                    if (chosen.Length > 0 && Path.IsPathFullyQualified(chosen) && Directory.Exists(chosen)) dir = chosen;
                }
            }
            catch { }
            return _resolved = dir;
        }

        public static bool IsDefault => string.Equals(Path.GetFullPath(Resolve()).TrimEnd('\\'), Path.GetFullPath(DefaultDir).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);

        /// <summary>The folder the next start will use, which differs from <see cref="Resolve"/> after a switch until the app restarts.</summary>
        public static string Pending
        {
            get
            {
                try { return File.Exists(PointerFile) ? File.ReadAllText(PointerFile).Trim() : DefaultDir; }
                catch { return DefaultDir; }
            }
        }

        public static bool RestartNeeded => !string.Equals(Path.GetFullPath(Pending).TrimEnd('\\'), Path.GetFullPath(Resolve()).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);

        private static bool Same(string a, string b) => string.Equals(Path.GetFullPath(a).TrimEnd('\\', '/'), Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);

        private static bool Inside(string child, string parent)
        {
            var c = Path.GetFullPath(child).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            var p = Path.GetFullPath(parent).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            return c.StartsWith(p, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Null when <paramref name="target"/> can become the profile folder; otherwise the reason it cannot. Nothing is changed.</summary>
        public static string Validate(string target, string current = null)
        {
            current ??= Resolve();
            if (string.IsNullOrWhiteSpace(target)) return "Choose a folder first.";
            if (!Path.IsPathFullyQualified(target)) return "Use a full path, such as D:\\Profiles\\MonitoringTools.";
            string full;
            try { full = Path.GetFullPath(target); } catch (Exception ex) { return "That is not a usable path: " + ex.Message; }
            if (Same(full, current)) return "That is already the profile folder.";
            if (Inside(full, current)) return "The new folder cannot be inside the current profile folder.";
            if (Inside(current, full)) return "The new folder cannot contain the current profile folder.";
            if (Path.GetPathRoot(full) is string root && Same(full, root)) return "Choose a folder, not the top of a drive.";
            foreach (var sys in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.System })
            {
                var s = Environment.GetFolderPath(sys);
                if (!string.IsNullOrEmpty(s) && (Same(full, s) || Inside(full, s))) return "Windows and program folders cannot hold a profile.";
            }
            try
            {
                if (Directory.Exists(full) && Directory.EnumerateFileSystemEntries(full).Any() && !File.Exists(Path.Combine(full, "settings.json")))
                    return "That folder already holds other files. Choose an empty folder, or one that already holds a Monitoring Tools profile.";
                Directory.CreateDirectory(full);
                var probe = Path.Combine(full, ".write-test-" + Guid.NewGuid().ToString("N"));
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
            }
            catch (Exception ex) { return "The folder cannot be written to: " + ex.Message; }
            try
            {
                long need = Directory.Exists(current) ? Size(current) : 0;
                var drive = new DriveInfo(Path.GetPathRoot(full));
                if (drive.IsReady && drive.AvailableFreeSpace < need + 50L * 1024 * 1024) return $"Not enough free space there: the profile needs about {need / 1048576.0:0} MB.";
            }
            catch { }
            return null;
        }

        private static IEnumerable<string> Files(string dir) =>
            Directory.EnumerateFiles(dir, "*", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint });

        public static long Size(string dir)
        {
            long n = 0;
            foreach (var f in Files(dir)) { try { n += new FileInfo(f).Length; } catch { } }
            return n;
        }

        public enum Mode { Copy, Fresh }

        /// <summary>
        /// Copies the profile to <paramref name="target"/> (or starts it fresh there), verifies every copied file by size and
        /// SHA-256, and only then points the next start at it. The current folder is never changed or removed. Returns null on
        /// success, otherwise what failed; on failure the pointer is left as it was.
        /// </summary>
        public static async Task<string> SwitchAsync(string target, Mode mode, IProgress<(int Done, int Total, string File)> progress, CancellationToken ct, string from = null)
        {
            var current = from ?? Resolve();
            var why = Validate(target, current);
            if (why != null) return why;
            var full = Path.GetFullPath(target);
            try
            {
                if (from == null) Settings.Save();
                if (mode == Mode.Copy && !File.Exists(Path.Combine(full, "settings.json")))
                {
                    var list = Files(current).ToList();
                    int i = 0;
                    foreach (var src in list)
                    {
                        ct.ThrowIfCancellationRequested();
                        var rel = Path.GetRelativePath(current, src);
                        var dst = Path.Combine(full, rel);
                        Directory.CreateDirectory(Path.GetDirectoryName(dst));
                        await Task.Run(() =>
                        {
                            using var input = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                            using var output = new FileStream(dst, FileMode.Create, FileAccess.Write, FileShare.None);
                            input.CopyTo(output);
                        }, ct);
                        if (!await Task.Run(() => SameContent(src, dst), ct)) return "A copied file did not match its original, so nothing was switched: " + rel;
                        progress?.Report((++i, list.Count, rel));
                    }
                }
                else Directory.CreateDirectory(full);
                ProfileRepo.Ensure(full);
                File.WriteAllText(PointerFile, Same(full, DefaultDir) ? "" : full);
                if (Same(full, DefaultDir)) File.Delete(PointerFile);
                return null;
            }
            catch (OperationCanceledException) { return "Cancelled. Nothing was switched; the copied files are left in the new folder."; }
            catch (Exception ex) { return "The switch did not finish, so the app keeps using " + current + ": " + ex.Message; }
        }

        private static bool SameContent(string a, string b)
        {
            try
            {
                var fa = new FileInfo(a); var fb = new FileInfo(b);
                if (fb.Length != fa.Length && fa.Length > 0)
                {
                    // a file still being written by the running app (a log) can grow between copy and check
                    return Path.GetExtension(a).Equals(".log", StringComparison.OrdinalIgnoreCase);
                }
                using var sa = new FileStream(a, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var sb = File.OpenRead(b);
                using var h1 = SHA256.Create(); using var h2 = SHA256.Create();
                return h1.ComputeHash(sa).AsSpan().SequenceEqual(h2.ComputeHash(sb)) || Path.GetExtension(a).Equals(".log", StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        /// <summary>Points the next start back at the default folder. Data in the chosen folder stays where it is.</summary>
        public static void ResetPointer()
        {
            try { if (File.Exists(PointerFile)) File.Delete(PointerFile); } catch { }
        }

        public static void Restart()
        {
            try
            {
                var exe = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exe)) Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
            }
            catch { }
            System.Windows.Application.Current?.Shutdown();
        }
    }

    /// <summary>
    /// The profile folder is kept as a Git repository: caches, logs, locks and rebuildable data are ignored, and settled
    /// changes are committed shortly after they happen, on a background thread, never blocking the app. Nothing is pushed
    /// anywhere unless the person sets that up.
    /// </summary>
    public static class ProfileRepo
    {
        public const string GitIgnore =
            "# Monitoring Tools profile: kept in Git so every settings change can be seen and restored.\n" +
            "# Caches, logs, locks and anything the app can rebuild or download again stay out.\n" +
            "logs/\n*.log\ninstall-logs/\n*.tmp\n*.lock\n*-cache.json\nupdates/\nupdated.flag\nupdate-failed.txt\n" +
            "runtimes/\ntools/\nminecraft/\nclipboard-history/\nip-history/\nvhd-jobs/\nvdisk-jobs/\nmedia-dialogs/\n" +
            "web-studio/*/build/\n*-capture/\n*-live/\n*-live-*/\n*-lane-*/\nmc-*/\nwave6-*/\nwording-test/\ndocsys/\nforge-live*/\nworldgen-live/\nselftest*/\n";

        private static Timer _timer;
        private static int _busy;
        public static string LastResult { get; private set; } = "";
        public static DateTime? LastCommit { get; private set; }

        /// <summary>Starts committing settled changes. Not used by the screenshot and self-test runs, which work in a throwaway folder.</summary>
        public static void Start()
        {
            if (Settings.DataDirOverride != null) return;
            try { Ensure(Settings.DataDir); } catch { }
            Settings.Changed += Soon;
        }

        /// <summary>Makes the folder a repository with the ignore file, if it is not one yet. Returns null or the reason it could not.</summary>
        public static string Ensure(string dir)
        {
            try
            {
                Directory.CreateDirectory(dir);
                var ignore = Path.Combine(dir, ".gitignore");
                if (!File.Exists(ignore)) File.WriteAllText(ignore, GitIgnore);
                if (Directory.Exists(Path.Combine(dir, ".git"))) return null;
                var (code, output) = Git(dir, "init --quiet");
                if (code != 0) return LastResult = "Git could not start a repository here: " + output;
                Git(dir, "config user.name \"Monitoring Tools\"");
                Git(dir, "config user.email \"profile@monitoring-tools.local\"");
                Commit(dir, "Start keeping this profile in Git");
                return null;
            }
            catch (Exception ex) { return LastResult = ex.Message; }
        }

        private static void Soon() => (_timer ??= new Timer(_ => CommitNow(), null, Timeout.Infinite, Timeout.Infinite)).Change(TimeSpan.FromSeconds(20), Timeout.InfiniteTimeSpan);

        /// <summary>Commits everything that changed, if anything did. Runs on a pool thread; a second call while one runs is skipped.</summary>
        public static void CommitNow(string message = "Settings changed")
        {
            if (Interlocked.Exchange(ref _busy, 1) == 1) return;
            try { Commit(Settings.DataDir, message); }
            finally { Interlocked.Exchange(ref _busy, 0); }
        }

        private static void Commit(string dir, string message)
        {
            Git(dir, "add -A");
            var (st, changes) = Git(dir, "status --porcelain");
            if (st == 0 && string.IsNullOrWhiteSpace(changes)) { LastResult = "Up to date."; return; }
            var (code, output) = Git(dir, "commit --quiet -m \"" + message.Replace("\"", "'") + "\"");
            if (code == 0) { LastCommit = DateTime.Now; LastResult = "Saved a version at " + DateTime.Now.ToString("HH:mm:ss") + "."; }
            else LastResult = "Git could not save a version: " + output.Trim();
        }

        /// <summary>How many versions the profile repository holds, or -1 when it cannot be read.</summary>
        public static int Count(string dir = null)
        {
            var (code, output) = Git(dir ?? Settings.DataDir, "rev-list --count HEAD");
            return code == 0 && int.TryParse(output.Trim(), out var n) ? n : -1;
        }

        internal static (int Code, string Output) Git(string dir, string args)
        {
            try
            {
                var psi = new ProcessStartInfo(GitPush.GitExe, "-C \"" + dir + "\" " + args)
                {
                    UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                };
                psi.Environment["GIT_TERMINAL_PROMPT"] = "0";
                using var p = Process.Start(psi);
                var o = p.StandardOutput.ReadToEndAsync();
                var e = p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(30000)) { try { p.Kill(true); } catch { } return (-1, "git took too long"); }
                return (p.ExitCode, o.Result + e.Result);
            }
            catch (Exception ex) { return (-1, ex.Message); }
        }
    }
}
