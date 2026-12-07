using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>Every local folder or file path box in the app, by its accessible name. Each must carry a drop helper.</summary>
        internal static readonly string[] PathBoxes =
        {
            "Folder to publish", "Custom editor program", "Settings file path", "Output location",
            "Folder to search", "Save in", "Empty NTFS folder to mount into",
        };

        /// <summary>The clean-up reminder clock and its toast, and the path drop helper on every path box.</summary>
        private static async Task CleanDropChecksAsync(string dir)
        {
            var s = Settings.Current;
            var saved = (s.CleanMessEnabled, s.CleanMessHours, s.CleanMessLastUtc, s.CleanMessStartUtc);
            var realClock = CleanMess.UtcNow;
            var t = new DateTime(2026, 12, 7, 9, 0, 0, DateTimeKind.Utc);
            CleanMess.UtcNow = () => t;
            try
            {
                Check("clean-up reminder: exactly one in three hours across a restart, two windows and a long sleep", () =>
                {
                    s.CleanMessEnabled = true; s.CleanMessHours = 3; s.CleanMessLastUtc = null; s.CleanMessStartUtc = null;
                    int shown = 0;
                    void Tick(bool quiet = false, bool busy = false) { if (CleanMess.Tick(s, quiet, busy) == CleanMess.Decision.Show) shown++; }
                    Tick();                                   // first use: records the start, shows nothing
                    if (shown != 0) return "showed on first use";
                    var start = t;
                    while (t < start.AddMinutes(173)) { t = t.AddMinutes(7); Tick(); }
                    if (shown != 0) return "showed before three hours";
                    t = new DateTime(2026, 12, 7, 12, 0, 1, DateTimeKind.Utc); Tick(); Tick();   // two windows tick at once
                    if (shown != 1) return "two windows gave " + shown + " reminders";
                    Settings.Save(); Settings.Load(); s = Settings.Current;   // restart
                    t = t.AddMinutes(90); Tick();
                    if (shown != 1) return "a restart brought a reminder early";
                    t = t.AddHours(30); Tick(); Tick(); Tick();   // a long sleep
                    if (shown != 2) return "a long sleep gave " + (shown - 1) + " reminders, not one";
                    return null;
                });

                Check("clean-up reminder: quiet hours skip it (not saved up), a warning or game makes it wait, off means off", () =>
                {
                    s.CleanMessEnabled = true; s.CleanMessHours = 3; s.CleanMessStartUtc = t; s.CleanMessLastUtc = null;
                    t = t.AddHours(3).AddMinutes(1);
                    if (CleanMess.Tick(s, false, true) != CleanMess.Decision.Wait) return "did not wait while busy";
                    if (CleanMess.Tick(s, true, false) != CleanMess.Decision.Skip) return "did not skip in quiet hours";
                    t = t.AddMinutes(30);
                    if (CleanMess.Tick(s, false, false) != CleanMess.Decision.NotDue) return "a skipped reminder was saved up";
                    s.CleanMessEnabled = false; t = t.AddHours(10);
                    if (CleanMess.Tick(s, false, false) != CleanMess.Decision.Off) return "showed while off";
                    return null;
                });

                Check("clean-up reminder: the switch and a longer interval survive a restart, and shorter than three hours is refused", () =>
                {
                    s.CleanMessEnabled = false; s.CleanMessHours = 6; Settings.Save(); Settings.Load(); s = Settings.Current;
                    if (s.CleanMessEnabled || s.CleanMessHours != 6) return $"after restart: on={s.CleanMessEnabled}, hours={s.CleanMessHours}";
                    s.CleanMessHours = 1;
                    if (CleanMess.Hours(s) != 3) return "an interval of 1 hour was used";
                    return null;
                });

                await CheckAsync("clean-up reminder: the toast never takes the keyboard or opens a dialog, and shows the whole reason in English, Cantonese and bilingual", async () =>
                {
                    var mode = s.LanguageMode;
                    var probe = new Window { Width = 300, Height = 200, Left = -2000, Top = -2000, ShowInTaskbar = false, Content = new TextBox { Name = "Probe" } };
                    probe.Show(); probe.Activate(); var tb = (TextBox)probe.Content; tb.Focus();
                    try
                    {
                        foreach (var (m, title, reason) in new[]
                        {
                            (LanguageMode.English, "Did you clean the mess yet?", CleanMess.Reason),
                            (LanguageMode.Cantonese, "執咗啲嘢未？", "你兄弟要求高到上天，連一粒原子生錯咗都會開戰！"),
                            (LanguageMode.Bilingual, "執咗啲嘢未？", "你兄弟要求高到上天，連一粒原子生錯咗都會開戰！"),
                        })
                        {
                            s.LanguageMode = m; Language.Refresh();
                            var w = App.Toasts.ShowCleanMess();
                            await Task.Delay(600); Language.Refresh(); await Task.Delay(300);
                            if (w.ShowActivated || w.IsActive) return "the toast was activated (" + m + ")";
                            if (!tb.IsKeyboardFocused && !tb.IsFocused) return "the toast took the keyboard (" + m + ")";
                            if (Application.Current.Windows.OfType<Window>().Any(x => x is ToolDialogWindow && x.IsVisible)) return "a dialog opened (" + m + ")";
                            var text = string.Join(" ", Drive.All<TextBlock>(w).Select(x => x.Text));
                            if (!text.Contains(reason)) return "the reason is missing in " + m + ": " + text[..Math.Min(240, text.Length)];
                            if (text.IndexOf(title.TrimEnd('？', '?'), StringComparison.OrdinalIgnoreCase) < 0) return "the title is missing in " + m + ": " + text[..Math.Min(240, text.Length)];
                            if (m == LanguageMode.Bilingual && !text.Contains("sky high")) return "bilingual lost the English reason";
                            if (!Drive.All<Button>(w).Any(b => (AutomationProperties.GetName(b) ?? b.Content?.ToString() ?? "").Length > 0)) return "no buttons";
                            w.Close();
                        }
                        return null;
                    }
                    finally { s.LanguageMode = mode; Language.Refresh(); probe.Close(); }
                });

                Check("drop helper: a wrong-kind drop is refused with the box unchanged; the right kind sets the path", () =>
                {
                    var work = Path.Combine(dir, "drop-helper"); Directory.CreateDirectory(work);
                    var json = Path.Combine(work, "rules.json"); File.WriteAllText(json, "{}");
                    var txt = Path.Combine(work, "notes.txt"); File.WriteAllText(txt, "x");
                    var folderBox = new TextBox { Text = "C:\\old" }; var folder = PathDropHelper.For(folderBox, PathKind.Folder);
                    if (folder.Take(new[] { json }) || folderBox.Text != "C:\\old" || folder.State != PathDropHelper.DropState.Refused || !folder.Message.Contains("not a folder")) return "folder box took a file: " + folder.Message;
                    if (folder.Take(new[] { work, work }) || folderBox.Text != "C:\\old") return "folder box took two items";
                    if (folder.Take(new[] { Path.Combine(work, "missing") }) || !folder.Message.Contains("does not exist")) return "a missing path: " + folder.Message;
                    if (!folder.Take(new[] { work }) || folderBox.Text != work || folder.State != PathDropHelper.DropState.Accepted) return "folder box refused a folder: " + folder.Message;
                    var fileBox = new TextBox { Text = "old.json" }; var file = PathDropHelper.For(fileBox, PathKind.File, ".json");
                    if (file.Take(new[] { work }) || fileBox.Text != "old.json" || !file.Message.Contains("not a file")) return "file box took a folder: " + file.Message;
                    if (file.Take(new[] { txt }) || fileBox.Text != "old.json" || !file.Message.Contains(".json")) return "file box took the wrong extension: " + file.Message;
                    if (!file.Take(new[] { json }) || fileBox.Text != json) return "file box refused a json file: " + file.Message;
                    if (!PathDropHelper.IsInside(((Panel)((Grid)file.Child).Children[1]).Children[1])) return "the window-wide drop would not step aside over the helper";
                    if (PathDropHelper.IsInside(fileBox)) return "the box itself was treated as the helper";
                    return null;
                });

                await CheckAsync("drop helper: every folder and file path box on the Tools and Modes pages and in the archive and disk windows carries its helper", async () =>
                {
                    var found = new HashSet<string>(); var missing = new List<string>();
                    void Scan(DependencyObject root)
                    {
                        foreach (var box in Drive.All<TextBox>(root))
                        {
                            var name = AutomationProperties.GetName(box) ?? "";
                            bool listed = PathBoxes.Contains(name);
                            // a Browse button that is a sibling of the box, or the only child of a sibling border (the dialogs' in-box button)
                            bool nearBrowse = box.Parent is Panel p && p.Children.OfType<FrameworkElement>()
                                .Select(c => c is Border bd ? bd.Child as FrameworkElement : c).OfType<Button>()
                                .Any(b => (AutomationProperties.GetName(b) ?? b.Content?.ToString() ?? "").StartsWith("Browse", StringComparison.Ordinal)
                                          && !(AutomationProperties.GetName(b) ?? "").Contains("without mounting"));
                            if (!listed && !nearBrowse) continue;
                            if (PathDropHelper.GetHelper(box) == null) missing.Add(name.Length > 0 ? name : "(unnamed box)"); else found.Add(name);
                        }
                    }
                    var cc = new ControlCentreWindow { Width = 1180, Height = 820 };
                    var work = Path.Combine(dir, "drop-scan"); Directory.CreateDirectory(work); var item = Path.Combine(work, "a.txt"); File.WriteAllText(item, "a");
                    try
                    {
                        cc.Show(); await Wave6Flows.Settle(cc, 600);
                        foreach (var page in new[] { "tools", "modes" }) { cc.Navigate(page, animate: false); await Wave6Flows.Settle(cc, 500); Scan(cc); }
                        ArchiveDialog.Open(new[] { item }); await Task.Delay(500); if (ArchiveDialog.Current != null) { Scan(ArchiveDialog.Current); ArchiveDialog.Current.Close(); }
                        DiskDialog.Open(new[] { item }); await Task.Delay(500); if (DiskDialog.Current != null) { Scan(DiskDialog.Current); DiskDialog.Current.Close(); }
                    }
                    finally { cc.Close(); }
                    if (missing.Count > 0) return "path boxes with no helper: " + string.Join(", ", missing);
                    foreach (var need in new[] { "Folder to publish", "Custom editor program", "Settings file path", "Save in", "Empty NTFS folder to mount into" })
                        if (!found.Contains(need)) return "did not find the path box '" + need + "' to check";
                    return null;
                });

                Check("drop helper: in the source, every text box filled from a folder or file dialog has a drop helper (or a recorded reason)", () =>
                {
                    var src = FindSource(); if (src == null) return null;   // not run from a checkout: the live check above still runs
                    var bad = new List<string>();
                    var fill = new Regex(@"(\w+)\.Text\s*=\s*(?:dlg|d|dialog|pick)\.(?:FolderName|FileName)\b");
                    foreach (var f in Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories))
                    {
                        if (f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) || f.Contains("SelfTest") || f.Contains("ScreenshotRunner")) continue;
                        var code = File.ReadAllText(f);
                        foreach (Match m in fill.Matches(code))
                        {
                            var box = m.Groups[1].Value;
                            if (Regex.IsMatch(code, @"\(TextBox " + box + @"\)")) continue;   // a shared picker whose callers pass boxes that each carry a helper
                            if (!code.Contains("PathDropHelper.For(" + box)) bad.Add(Path.GetFileName(f) + ": " + box);
                        }
                    }
                    return bad.Count == 0 ? null : "boxes filled from a dialog with no drop helper: " + string.Join(", ", bad.Distinct());
                });
            }
            finally
            {
                CleanMess.UtcNow = realClock;
                s = Settings.Current;
                (s.CleanMessEnabled, s.CleanMessHours, s.CleanMessLastUtc, s.CleanMessStartUtc) = saved;
                Settings.Save();
            }
        }

        private static string FindSource()
        {
            for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            {
                var p = Path.Combine(d.FullName, "src", "MonitoringTools");
                if (Directory.Exists(p)) return p;
            }
            return null;
        }
    }
}
