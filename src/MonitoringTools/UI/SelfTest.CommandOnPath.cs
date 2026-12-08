using System;
using System.Diagnostics;
using System.Linq;
using System.IO;
using Microsoft.Win32;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>The installer's PATH work, against a scratch registry key and scratch folders, never the real PATH.</summary>
        private static void CommandOnPathChecks(string dir)
        {
            const string Scratch = @"Software\MonitoringTools-SelfTest\Environment";
            var savedKey = CommandOnPath.KeyPath; var savedBin = CommandOnPath.BinDirFor; var savedTarget = CommandOnPath.TargetRelative; var savedCast = CommandOnPath.Broadcast;
            var root = Path.Combine(Path.GetTempPath(), "mt path check 測試 " + Environment.ProcessId);
            var bin = Path.Combine(root, "bin");
            CommandOnPath.KeyPath = Scratch; CommandOnPath.BinDirFor = () => bin; CommandOnPath.Broadcast = false;
            void Fresh(object value, RegistryValueKind kind)
            {
                Registry.CurrentUser.DeleteSubKeyTree(Scratch, false);
                using var k = Registry.CurrentUser.CreateSubKey(Scratch, true);
                if (value != null) k.SetValue("Path", value, kind);
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
            (object v, RegistryValueKind k) Get()
            {
                using var key = Registry.CurrentUser.OpenSubKey(Scratch);
                var v = key?.GetValue("Path", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                return (v, v == null ? RegistryValueKind.None : key.GetValueKind("Path"));
            }
            try
            {
                Check("path command: a long PATH keeps every entry, its variables unexpanded and its type, and gains the folder once", () =>
                {
                    var longPath = @"%SystemRoot%\system32;%USERPROFILE%\tools;" + string.Join(";", System.Linq.Enumerable.Range(0, 120).Select(i => @"C:\some\long\folder" + i));
                    Fresh(longPath, RegistryValueKind.ExpandString);
                    if (!CommandOnPath.Ensure()) return "ensure failed: " + CommandOnPath.LastResult;
                    var (v, k) = Get();
                    if (k != RegistryValueKind.ExpandString) return "type became " + k;
                    if ((string)v != longPath + ";" + bin) return "PATH was not kept exactly with the folder added at the end";
                    CommandOnPath.Ensure();
                    if ((string)Get().v != longPath + ";" + bin) return "a second install added the folder again";
                    return null;
                });

                Check("path command: a plain-text PATH stays plain text, and a missing PATH is created", () =>
                {
                    Fresh(@"C:\a;C:\b", RegistryValueKind.String);
                    CommandOnPath.Ensure();
                    if (Get().k != RegistryValueKind.String) return "a plain PATH changed type to " + Get().k;
                    Fresh(null, RegistryValueKind.None);
                    if (!CommandOnPath.Ensure()) return "missing PATH: " + CommandOnPath.LastResult;
                    var (v, k) = Get();
                    if ((string)v != bin || k != RegistryValueKind.ExpandString) return $"missing PATH became '{v}' ({k})";
                    return null;
                });

                Check("path command: a PATH of an unexpected type is left untouched and the reason is recorded", () =>
                {
                    Fresh(42, RegistryValueKind.DWord);
                    if (CommandOnPath.Ensure()) return "ensure claimed success on a number";
                    var (v, k) = Get();
                    if (k != RegistryValueKind.DWord || (int)v != 42) return "the odd value was changed";
                    if (!CommandOnPath.LastResult.Contains("unexpected type")) return "reason: " + CommandOnPath.LastResult;
                    return null;
                });

                Check("path command: uninstall gives back exactly the old PATH and removes only its own launcher", () =>
                {
                    var before = @"C:\a;;C:\b;";
                    Fresh(before, RegistryValueKind.ExpandString);
                    CommandOnPath.Ensure();
                    if (!File.Exists(CommandOnPath.LauncherPath)) return "no launcher written";
                    CommandOnPath.Remove();
                    if ((string)Get().v != before) return $"PATH after uninstall was '{Get().v}', not '{before}'";
                    if (File.Exists(CommandOnPath.LauncherPath)) return "its launcher was left behind";
                    return null;
                });

                Check("path command: a launcher somebody else put there is kept, and the PATH is not touched", () =>
                {
                    Fresh(@"C:\a", RegistryValueKind.ExpandString);
                    Directory.CreateDirectory(bin);
                    File.WriteAllText(CommandOnPath.LauncherPath, "@echo someone else\r\n");
                    if (CommandOnPath.Ensure()) return "ensure overwrote or claimed a foreign launcher";
                    if (File.ReadAllText(CommandOnPath.LauncherPath) != "@echo someone else\r\n") return "the foreign launcher was changed";
                    if ((string)Get().v != @"C:\a") return "PATH changed with a foreign launcher present";
                    CommandOnPath.Remove();
                    if (!File.Exists(CommandOnPath.LauncherPath)) return "uninstall deleted a launcher it did not write";
                    return null;
                });

                Check("path command: the launcher passes every argument and the exit code through, in a folder with spaces and non-English letters", () =>
                {
                    Fresh(@"C:\a", RegistryValueKind.ExpandString);
                    CommandOnPath.TargetRelative = @"..\fake target.cmd";
                    CommandOnPath.Ensure();
                    var outFile = Path.Combine(Path.GetTempPath(), "mt-path-args-" + Environment.ProcessId + ".txt");   // a plain path: the fake script is read in the console code page
                    File.WriteAllText(Path.Combine(root, "fake target.cmd"), $"@echo off\r\nchcp 65001 >nul\r\n>\"{outFile}\" echo [%1] [%2] [%3]\r\nexit /b 7\r\n");
                    var psi = new ProcessStartInfo("cmd.exe", $"/c \"\"{CommandOnPath.LauncherPath}\" one \"two words\" 三\"") { UseShellExecute = false, CreateNoWindow = true };
                    using var p = Process.Start(psi);
                    if (!p.WaitForExit(15000)) { p.Kill(); return "the launcher did not return"; }
                    if (p.ExitCode != 7) return "exit code came back as " + p.ExitCode;
                    var got = File.Exists(outFile) ? File.ReadAllText(outFile).Trim() : "(nothing)";
                    try { File.Delete(outFile); } catch { }
                    if (got != "[one] [\"two words\"] [三]") return "arguments arrived as " + got;
                    return null;
                });
            }
            finally
            {
                CommandOnPath.KeyPath = savedKey; CommandOnPath.BinDirFor = savedBin; CommandOnPath.TargetRelative = savedTarget; CommandOnPath.Broadcast = savedCast;
                try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\MonitoringTools-SelfTest", false); } catch { }
                try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { }
            }
        }
    }
}
