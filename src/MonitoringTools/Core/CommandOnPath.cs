using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace MonitoringTools.Core
{
    /// <summary>
    /// Puts the app's command on the user PATH when it installs: a small launcher in one stable folder next to the
    /// installed exe, and that folder added once to the user PATH. Updates keep the same entry; uninstall removes only
    /// this entry and only a launcher this app wrote. A failure never blocks the install; it is recorded and retried
    /// at the next start.
    /// </summary>
    public static class CommandOnPath
    {
        public const string CommandName = "monitoring-tools";
        private const string Marker = "rem monitoring-tools launcher";

        /// <summary>The registry key under HKCU that holds the user PATH. Tests point it at a scratch key.</summary>
        internal static string KeyPath = "Environment";
        /// <summary>The folder put on PATH. Tests point it at a scratch folder.</summary>
        internal static Func<string> BinDirFor = () => Path.Combine(ServiceHost.InstallDir, "bin");
        /// <summary>The program the launcher runs, relative to the launcher's folder.</summary>
        internal static string TargetRelative = @"..\MonitoringTools.exe";
        /// <summary>Tests turn off the broadcast so they never disturb other programs.</summary>
        internal static bool Broadcast = true;

        public static string BinDir => BinDirFor();
        public static string LauncherPath => Path.Combine(BinDir, CommandName + ".cmd");

        /// <summary>What happened the last time: shown on the Service page.</summary>
        public static string LastResult { get; private set; } = "";
        public static bool OnPath { get; private set; }

        /// <summary>Reads the real state without changing anything: is our folder on the user PATH and our launcher in it.</summary>
        public static (bool onPath, bool launcher, string note) Check()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
                var (value, _, ok, why) = key == null ? (null, RegistryValueKind.None, true, null) : Read(key);
                if (!ok) return (false, File.Exists(LauncherPath), why);
                var listed = Contains(value, BinDir);
                var mine = File.Exists(LauncherPath) && Ours(LauncherPath);
                return (listed && mine, mine, null);
            }
            catch (Exception ex) { return (false, false, ex.Message); }
        }

        /// <summary>The launcher text. With no arguments it opens the app and returns; with arguments it waits and passes the exit code back.</summary>
        internal static string LauncherText(string targetRelative) =>
            "@echo off\r\n" + Marker + "\r\n" +
            "setlocal\r\n" +
            $"set \"MT_TARGET=%~dp0{targetRelative}\"\r\n" +
            "if \"%~1\"==\"\" (\r\n  start \"\" \"%MT_TARGET%\"\r\n  exit /b 0\r\n)\r\n" +
            "\"%MT_TARGET%\" %*\r\n" +
            "exit /b %ERRORLEVEL%\r\n";

        /// <summary>Writes the launcher and makes sure the folder is on the user PATH exactly once.</summary>
        public static bool Ensure()
        {
            try
            {
                var dir = BinDir;
                Directory.CreateDirectory(dir);
                var launcher = LauncherPath;
                if (File.Exists(launcher) && !Ours(launcher))
                {
                    OnPath = false;
                    return Record($"A file this app did not write is already at {launcher}, so it was left alone and the command is not on PATH.", false);
                }
                File.WriteAllText(launcher, LauncherText(TargetRelative), new UTF8Encoding(false));

                using var key = Registry.CurrentUser.CreateSubKey(KeyPath, true);
                if (key == null) return Record("The user PATH could not be opened, so the command is not on PATH.", false);
                var (value, kind, ok, why) = Read(key);
                if (!ok) return Record(why + " Nothing was written, so the command is not on PATH.", false);
                if (Contains(value, dir))
                {
                    OnPath = true;
                    return Record($"The command {CommandName} is on PATH ({dir}).", true);
                }
                // Always ";" + folder, even after a trailing ";", so removing the entry gives back exactly the old text.
                var updated = string.IsNullOrEmpty(value) ? dir : value + ";" + dir;
                key.SetValue("Path", updated, kind);
                Notify();
                OnPath = true;
                var other = OtherOwner();
                return Record($"The command {CommandName} was put on PATH ({dir}). It works in new terminals." +
                    (other != null ? $" Another program already has a {CommandName} command at {other}; it keeps working, and whichever folder comes first on PATH wins." : ""), true);
            }
            catch (Exception ex)
            {
                OnPath = false;
                return Record("The command could not be put on PATH: " + ex.Message + " It is tried again at the next start.", false);
            }
        }

        /// <summary>Removes this app's PATH entry and its own launcher, and nothing else.</summary>
        public static bool Remove()
        {
            try
            {
                var dir = BinDir;
                using (var key = Registry.CurrentUser.OpenSubKey(KeyPath, true))
                {
                    if (key != null)
                    {
                        var (value, kind, ok, why) = Read(key);
                        if (!ok) return Record(why + " The PATH was left as it was.", false);
                        if (value != null && Contains(value, dir))
                        {
                            var kept = value.Split(';').Where(e => !Same(e, dir)).ToList();
                            key.SetValue("Path", string.Join(";", kept), kind);
                            Notify();
                        }
                    }
                }
                if (File.Exists(LauncherPath) && Ours(LauncherPath)) File.Delete(LauncherPath);
                OnPath = false;
                return Record($"The command {CommandName} was taken off PATH.", true);
            }
            catch (Exception ex) { return Record("The command could not be taken off PATH: " + ex.Message, false); }
        }

        private static (string value, RegistryValueKind kind, bool ok, string why) Read(RegistryKey key)
        {
            var raw = key.GetValue("Path", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
            if (raw == null) return (null, RegistryValueKind.ExpandString, true, null);
            var kind = key.GetValueKind("Path");
            if (kind is not (RegistryValueKind.String or RegistryValueKind.ExpandString) || raw is not string s)
                return (null, kind, false, $"The user PATH has an unexpected type ({kind}).");
            return (s, kind, true, null);
        }

        private static string Norm(string p)
        {
            p = (p ?? "").Trim().Trim('"');
            try { p = Environment.ExpandEnvironmentVariables(p); } catch { }
            return p.TrimEnd('\\', '/');
        }

        private static bool Same(string entry, string dir) => entry.Trim().Length > 0 && string.Equals(Norm(entry), Norm(dir), StringComparison.OrdinalIgnoreCase);
        internal static bool Contains(string value, string dir) => (value ?? "").Split(';').Any(e => Same(e, dir));
        private static bool Ours(string file) { try { return File.ReadAllText(file).Contains(Marker); } catch { return false; } }

        /// <summary>Another folder on the current PATH that already has a command by this name.</summary>
        private static string OtherOwner()
        {
            foreach (var d in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';').Where(x => x.Trim().Length > 0))
            {
                if (Same(d, BinDir)) continue;
                foreach (var ext in new[] { ".exe", ".cmd", ".bat" })
                {
                    try { var f = Path.Combine(Norm(d), CommandName + ext); if (File.Exists(f)) return f; } catch { }
                }
            }
            return null;
        }

        private static bool Record(string message, bool good)
        {
            LastResult = message;
            if (good) Log.Info(message); else Log.Warn(message);
            return good;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, UIntPtr wParam, string lParam, uint flags, uint timeout, out UIntPtr result);

        /// <summary>Tells running programs (Explorer, new terminals) that the environment changed.</summary>
        private static void Notify()
        {
            if (!Broadcast) return;
            try { SendMessageTimeout((IntPtr)0xffff, 0x001A, UIntPtr.Zero, "Environment", 0x0002, 2000, out _); } catch { }
        }
    }
}
