using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// Choosing the profile folder: bad choices are refused with nothing changed, a copy is checked file by file before
        /// the next start is pointed at it, the old folder is left untouched, and the new folder gets the Git ignore file.
        /// Works in scratch folders with its own pointer file, never the real profile.
        /// </summary>
        private static async Task FoldersChecksAsync(string dir)
        {
            var root = Path.Combine(dir, "profile-folders");
            if (Directory.Exists(root)) Directory.Delete(root, true);
            var from = Path.Combine(root, "current");
            Directory.CreateDirectory(Path.Combine(from, "scripts"));
            File.WriteAllText(Path.Combine(from, "settings.json"), "{\"ToastSeconds\":4}");
            File.WriteAllText(Path.Combine(from, "scripts", "hello.ps1"), "Write-Output 'hello'");
            var pointer = Path.Combine(root, "pointer.location");
            var saved = ProfileFolder.PointerOverride;
            ProfileFolder.PointerOverride = pointer;
            try
            {
                Check("profile folder: the same folder, one inside it, one around it and a non-empty foreign folder are refused", () =>
                {
                    if (ProfileFolder.Validate(from, from) == null) return "the current folder was accepted";
                    if (ProfileFolder.Validate(Path.Combine(from, "inner"), from) == null) return "a folder inside the profile was accepted";
                    if (ProfileFolder.Validate(root, from) == null) return "a folder around the profile was accepted";
                    var foreign = Path.Combine(root, "foreign"); Directory.CreateDirectory(foreign); File.WriteAllText(Path.Combine(foreign, "photo.jpg"), "x");
                    if (ProfileFolder.Validate(foreign, from) == null) return "a folder of someone else's files was accepted";
                    if (ProfileFolder.Validate("relative\\path", from) == null) return "a relative path was accepted";
                    if (ProfileFolder.Validate(Environment.GetFolderPath(Environment.SpecialFolder.Windows), from) == null) return "the Windows folder was accepted";
                    if (File.Exists(pointer)) return "a refused choice changed the pointer";
                    return null;
                });

                await CheckAsync("profile folder: a copy checks every file, points the next start there and leaves the old folder untouched", async () =>
                {
                    var to = Path.Combine(root, "moved");
                    var err = await ProfileFolder.SwitchAsync(to, ProfileFolder.Mode.Copy, null, CancellationToken.None, from);
                    if (err != null) return "the switch failed: " + err;
                    if (File.ReadAllText(Path.Combine(to, "scripts", "hello.ps1")) != "Write-Output 'hello'") return "a script did not arrive intact";
                    if (File.ReadAllText(Path.Combine(to, "settings.json")) != "{\"ToastSeconds\":4}") return "the settings did not arrive intact";
                    if (!File.Exists(Path.Combine(from, "settings.json")) || !File.Exists(Path.Combine(from, "scripts", "hello.ps1"))) return "the old folder was changed";
                    if (!File.Exists(pointer) || File.ReadAllText(pointer).Trim() != Path.GetFullPath(to)) return "the next start was not pointed at the new folder";
                    if (!File.Exists(Path.Combine(to, ".gitignore")) || !File.ReadAllText(Path.Combine(to, ".gitignore")).Contains("logs/")) return "the new folder has no Git ignore file for logs and caches";
                    return null;
                });

                await CheckAsync("profile folder: a refused switch keeps the pointer, and using the default again removes it", async () =>
                {
                    var before = File.ReadAllText(pointer);
                    var err = await ProfileFolder.SwitchAsync(Path.Combine(from, "inner"), ProfileFolder.Mode.Copy, null, CancellationToken.None, from);
                    if (err == null) return "a switch into the profile itself went ahead";
                    if (File.ReadAllText(pointer) != before) return "a refused switch changed the pointer";
                    ProfileFolder.ResetPointer();
                    if (File.Exists(pointer)) return "using the default again left the pointer";
                    return null;
                });

                Check("profile folder: the Git ignore file keeps caches, logs, downloads and other repositories out", () =>
                {
                    foreach (var need in new[] { "logs/", "*.log", "runtimes/", "updates/", "clipboard-history/", "ip-history/", "web-studio/*/build/", "minecraft/" })
                        if (!ProfileRepo.GitIgnore.Contains(need + "\n")) return "not ignored: " + need;
                    return null;
                });
            }
            finally { ProfileFolder.PointerOverride = saved; }
        }
    }
}
