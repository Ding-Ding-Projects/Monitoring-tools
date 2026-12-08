using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MonitoringTools.Core
{
    public enum QuickKind { Text, File }

    /// <summary>
    /// One stored value that both its Settings row and every quick add beside a pointer write through, so the two can
    /// never drift apart: the same property, the same check and the same follow-up after saving.
    /// </summary>
    public sealed class QuickKey
    {
        public string Id { get; init; }
        /// <summary>The name of the <see cref="Settings"/> property this value lives in.</summary>
        public string Property { get; init; }
        public string Label { get; init; }
        /// <summary>The control centre page that is the full home of this value.</summary>
        public string Page { get; init; }
        public QuickKind Kind { get; init; }
        public string[] Extensions { get; init; } = Array.Empty<string>();
        public string Placeholder { get; init; } = "";
        /// <summary>Returns the reason a value is refused, or null when it is fine.</summary>
        public Func<string, string> Check { get; init; } = _ => null;
        /// <summary>Runs after a successful save (history, follow-up actions).</summary>
        public Action<string> AfterSave { get; init; }

        private PropertyInfo Prop => typeof(Settings).GetProperty(Property);

        public string Read() => Prop?.GetValue(Settings.Current) as string ?? "";

        /// <summary>Checks and stores <paramref name="value"/>. Returns null on success or the refusal reason, leaving the old value.</summary>
        public string Write(string value)
        {
            value = (value ?? "").Trim();
            if (Kind == QuickKind.File) value = value.Trim('"');
            var why = Check(value);
            if (why != null) return why;
            Prop.SetValue(Settings.Current, value);
            Settings.Save();
            try { AfterSave?.Invoke(value); } catch (Exception ex) { Log.Warn("After saving " + Id + ": " + ex.Message); }
            return null;
        }
    }

    public static class QuickKeys
    {
        public const string CommitTemplate = "commit-template";
        public const string CustomEditor = "custom-editor";
        public const string Ffmpeg = "ffmpeg-path";

        private static string NeedsFile(string v, params string[] ext)
        {
            if (v.Length == 0) return "Enter the full path of the program first. The old value is kept.";
            if (!File.Exists(v)) return "That file does not exist. The old value is kept.";
            if (ext.Length > 0 && !ext.Any(x => string.Equals(Path.GetExtension(v), x, StringComparison.OrdinalIgnoreCase)))
                return "This takes " + string.Join(", ", ext) + " files. The old value is kept.";
            return null;
        }

        public static readonly IReadOnlyList<QuickKey> All = new List<QuickKey>
        {
            new QuickKey
            {
                Id = CommitTemplate, Property = nameof(Settings.CommitTemplate), Label = ":push message", Page = "shortcuts", Kind = QuickKind.Text,
                Placeholder = GitPush.SuggestedTemplate,
                Check = v => v.Length == 0 ? "Type a message first. The old value is kept." : v.Length > 500 ? "Keep it under 500 characters. The old value is kept." : null,
                AfterSave = v => ScriptHistory.Save(ScriptHistory.CommitTemplateKey, v),
            },
            new QuickKey
            {
                Id = CustomEditor, Property = nameof(Settings.CustomEditorPath), Label = "Custom editor program", Page = "tools", Kind = QuickKind.File,
                Extensions = new[] { ".exe", ".cmd", ".bat" }, Placeholder = "Full path of Code.exe or another editor",
                Check = v => NeedsFile(v, ".exe", ".cmd", ".bat"),
            },
            new QuickKey
            {
                Id = Ffmpeg, Property = nameof(Settings.FfmpegPath), Label = "ffmpeg.exe", Page = "conversion", Kind = QuickKind.File,
                Extensions = new[] { ".exe" }, Placeholder = "Full path of ffmpeg.exe",
                Check = v => NeedsFile(v, ".exe") ?? (string.Equals(Path.GetFileName(v), "ffmpeg.exe", StringComparison.OrdinalIgnoreCase) ? null : "Choose ffmpeg.exe itself. The old value is kept."),
            },
        };

        public static QuickKey Get(string id) => All.First(k => k.Id == id);
    }
}
