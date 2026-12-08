using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// Every message or switch in the app that points the person at a value in Settings. Written by hand on purpose: a
        /// new pointer has to be added here, and the check turns red when it has no quick add beside it.
        /// </summary>
        private static readonly (string Pointer, string Key, string SettingsProperty)[] QuickAddPointers =
        {
            ("Shortcuts page, :push message not set yet", QuickKeys.CommitTemplate, nameof(Settings.CommitTemplate)),
            ("Tools page, Visual Studio Code not found", QuickKeys.CustomEditor, nameof(Settings.CustomEditorPath)),
            ("Media tool error, FFmpeg was not found", QuickKeys.Ffmpeg, nameof(Settings.FfmpegPath)),
            ("Conversion toast, FFmpeg is missing", QuickKeys.Ffmpeg, nameof(Settings.FfmpegPath)),
        };

        private static async Task QuickAddChecksAsync(string dir)
        {
            var s = Settings.Current;
            var saved = (s.CommitTemplate, s.CustomEditorPath, s.FfmpegPath, s.PreferredEditor);
            var scratch = Path.Combine(Path.GetTempPath(), "mt quick add 測試 " + Environment.ProcessId);
            Directory.CreateDirectory(scratch);
            string FakeExe(string name) { var p = Path.Combine(scratch, name); File.WriteAllText(p, "not a real program"); return p; }
            Window host = null;
            async Task<QuickAdd> Mount(FrameworkElement surface, string key)
            {
                host?.Close();
                host = new Window { Width = 900, Height = 900, Content = new ScrollViewer { Content = surface }, ShowActivated = false, WindowStyle = WindowStyle.None, Left = -4000, Top = 0 };
                host.Show(); await Wave6Flows.Settle(host, 300);
                return QuickAdd.Find(surface, key);
            }
            try
            {
                Check("quick add: every pointer's key writes the same Settings property as its Settings row", () =>
                {
                    foreach (var (pointer, key, prop) in QuickAddPointers)
                        if (QuickKeys.Get(key).Property != prop) return pointer + " writes " + QuickKeys.Get(key).Property + ", the Settings row writes " + prop;
                    var unused = QuickKeys.All.Where(k => QuickAddPointers.All(p => p.Key != k.Id)).Select(k => k.Id).ToList();
                    return unused.Count == 0 ? null : "keys with no pointer in the list: " + string.Join(", ", unused);
                });

                await CheckAsync("quick add: the :push pointer carries the box, refuses an empty message and saves a good one", async () =>
                {
                    s.CommitTemplate = ""; Settings.Save();
                    var cc = new ControlCentreWindow();
                    try
                    {
                        var q = await Mount(cc.ShortcutsPage(), QuickKeys.CommitTemplate);
                        if (q == null) return "no quick add beside \"not set yet\"";
                        q.Value = "   "; q.Save();
                        if (s.CommitTemplate != "") return "an empty message was stored";
                        if (!q.Status.Text.Contains("old value is kept")) return "the refusal did not say why: " + q.Status.Text;
                        string got = null; q.Saved += v => got = v;
                        q.Value = "Quick add {repo}"; q.Save();
                        if (s.CommitTemplate != "Quick add {repo}") return "stored " + s.CommitTemplate;
                        if (got != "Quick add {repo}") return "Saved did not report the stored value";
                        if (!q.Status.Text.StartsWith("Saved")) return "no inline confirmation: " + q.Status.Text;
                        return null;
                    }
                    finally { cc.Close(); }
                });

                await CheckAsync("quick add: with the template set, the pointer and its box are gone", async () =>
                {
                    s.CommitTemplate = "Already set"; Settings.Save();
                    var cc = new ControlCentreWindow();
                    try { return await Mount(cc.ShortcutsPage(), QuickKeys.CommitTemplate) == null ? null : "the box stayed after the value was set"; }
                    finally { cc.Close(); }
                });

                await CheckAsync("quick add: a missing VS Code note carries the editor box, refuses a missing file and switches to the custom program", async () =>
                {
                    ControlCentreWindow.VsCodeMissingForTest = true;
                    s.CustomEditorPath = ""; s.PreferredEditor = "auto"; Settings.Save();
                    var cc = new ControlCentreWindow();
                    try
                    {
                        var q = await Mount(cc.ToolsEditorCard(), QuickKeys.CustomEditor);
                        if (q == null) return "no quick add beside the VS Code note";
                        q.Value = Path.Combine(scratch, "missing.exe"); q.Save();
                        if (s.CustomEditorPath != "") return "a missing file was stored";
                        var exe = FakeExe("Code.exe");
                        q.Value = "\"" + exe + "\""; q.Save();
                        if (s.CustomEditorPath != exe) return "stored " + s.CustomEditorPath;
                        if (s.PreferredEditor != "custom") return "the preferred editor stayed " + s.PreferredEditor;
                        return null;
                    }
                    finally { ControlCentreWindow.VsCodeMissingForTest = false; cc.Close(); }
                });

                await CheckAsync("quick add: a media error about FFmpeg carries the path box and retries after saving; other errors do not", async () =>
                {
                    if (MediaToolDialog.FfmpegPointer(null, "FFmpeg reported: Invalid data found when processing input") != null) return "an ordinary FFmpeg error got the box";
                    int retried = 0;
                    var q = MediaToolDialog.FfmpegPointer(() => retried++, "FFmpeg reported: FFmpeg was not found. Install it from the control centre (Conversion).");
                    if (q == null) return "no quick add for a missing FFmpeg";
                    await Mount(q, QuickKeys.Ffmpeg);
                    q.Value = FakeExe("notffmpeg.exe"); q.Save();
                    if (retried != 0 || s.FfmpegPath == q.Value) return "a wrong program was accepted";
                    var ff = FakeExe("ffmpeg.exe");
                    q.Value = ff; q.Save();
                    if (s.FfmpegPath != ff) return "stored " + s.FfmpegPath;
                    return retried == 1 ? null : "the job was retried " + retried + " times";
                });

                await CheckAsync("quick add: the missing FFmpeg toast carries the same box and runs the job again", async () =>
                {
                    int retried = 0;
                    var q = ToastManager.FfmpegQuickAdd(() => retried++);
                    await Mount(q, QuickKeys.Ffmpeg);
                    if (q.Key.Id != QuickKeys.Ffmpeg) return "the toast box writes " + q.Key.Id;
                    q.Value = FakeExe("ffmpeg.exe"); q.Save();
                    return retried == 1 ? null : "the job was retried " + retried + " times";
                });
            }
            finally
            {
                host?.Close();
                (s.CommitTemplate, s.CustomEditorPath, s.FfmpegPath, s.PreferredEditor) = saved; Settings.Save();
                try { Directory.Delete(scratch, true); } catch { }
            }
        }
    }
}
