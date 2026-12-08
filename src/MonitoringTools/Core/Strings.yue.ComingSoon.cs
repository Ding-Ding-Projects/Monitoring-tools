using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for "Update coming soon" on the About page.</summary>
    internal static partial class Strings
    {
        private static void AddComingSoon(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            Add("Update coming soon", "更新即將推出");
            Add("Building", "建置中");
            Add("Stalled", "卡住咗");
            Add("Build failed", "建置失敗");
            Add("Replaced by a newer build", "已被較新嘅建置取代");
            Add("Progress unknown", "進度未知");
            Add("Published", "已發佈");
            Add("Done", "完成"); Add("Running", "運行中"); Add("Waiting", "等候中"); Add("Failed", "失敗"); Add("Skipped", "略過");
            Add("Source received", "收到原始碼");
            Add("Building and checking", "建置同檢查");
            Add("Waiting its turn", "排隊等緊");
            Add("Packaging", "打包");
            Add("Publishing", "發佈");
            Add("Update feed moved", "更新來源已轉新版");
            Add("What it will contain", "今次會帶咩入去");
            Add("Open the build on GitHub", "喺 GitHub 打開呢次建置");
            Add("Refresh progress", "重新整理進度");
            Add("Following a build only reads its public record. Nothing downloads or installs until the version is published.",
                "跟進建置只係讀佢嘅公開紀錄。版本未發佈之前，乜都唔會下載或者安裝。");
            Add("Waiting to start", "等緊開始");
            Add("Open on GitHub", "喺 GitHub 打開");
            Add("Error", "錯誤"); Add("Warning", "警告"); Add("Note", "備註");
            Add("not started", "未開始");
            Add("This build was replaced by a newer one.", "呢次建置已經被較新嗰次取代。");
            Add("No connection, so the build cannot be followed right now.", "冇網絡，暫時跟唔到建置。");
            Add("The build record did not answer in time.", "建置紀錄冇及時回應。");
            Add("GitHub's limit for unsigned-in checks is used up, so progress is unknown for now.", "GitHub 俾未登入檢查嘅次數用晒，暫時唔知進度。");
            Add("The build record could not be read, so progress is unknown.", "讀唔到建置紀錄，所以唔知進度。");
            Add("$ Live log: GitHub only gives a build's log to signed-in people, and this app does not sign in, so no lines are shown here. Open the build on GitHub to read it.",
                "$ 即時記錄：GitHub 只會俾已登入嘅人睇建置記錄，呢個程式唔會登入，所以呢度一行都唔顯示。去 GitHub 打開呢次建置就睇到。");
            Add("$ Live log: delayed. The newest lines have not arrived yet.", "$ 即時記錄：延遲緊，最新嗰幾行未到。");
            Add("$ Live log: truncated. Only the latest part is shown.", "$ 即時記錄：已截短，只顯示最新嗰部分。");
            Add("No problems of this kind.", "冇呢類問題。");
            Add("Filter problems", "篩選問題");
            Add("$ Live log: unavailable right now.", "$ 即時記錄：暫時用唔到。");
        }

        /// <summary>"1 h 5 min", "10 min" or "40 s" in Cantonese.</summary>
        private static string ComingSpan(string en) => Regex.Replace(Regex.Replace(Regex.Replace(en, @"(\d+) h", "$1 個鐘"), @"(\d+) min", "$1 分鐘"), @"(\d+) s\b", "$1 秒");

        private static void AddComingSoonPatterns(List<(Regex, Func<Match, string>)> p)
        {
            const RegexOptions Opt = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.Singleline;
            void Add(string rx, string yue) => p.Add((new Regex(rx, Opt), m => m.Result(yue)));
            void Fn(string rx, Func<Match, string> f) => p.Add((new Regex(rx, Opt), f));
            Fn(@"^Started (\d\d:\d\d), running (.+?), about (.+) left \(estimate from recent builds\)$",
                m => $"{m.Groups[1].Value} 開始，行咗 {ComingSpan(m.Groups[2].Value)}，大約仲要 {ComingSpan(m.Groups[3].Value)}（根據最近幾次建置估計）");
            Fn(@"^Started (\d\d:\d\d), running (.+)$", m => $"{m.Groups[1].Value} 開始，行咗 {ComingSpan(m.Groups[2].Value)}");
            Fn(@"^Started (\d\d:\d\d), ran for (.+)$", m => $"{m.Groups[1].Value} 開始，行咗 {ComingSpan(m.Groups[2].Value)}");
            Add(@"^Jobs: (\d+) done, (\d+) running, (\d+) waiting, (\d+) failed, (\d+) skipped$", "工作：完成 $1、運行中 $2、等候 $3、失敗 $4、略過 $5");
            Add(@"^(\d+) of (\d+) stages finished$", "$2 個階段完成咗 $1 個");
            Add(@"^Show run detail \((\d+) jobs?, (\d+) steps\)$", "顯示運行詳情（$1 個工作，$2 個步驟）");
            Add(@"^Hide run detail \((\d+) jobs?, (\d+) steps\)$", "收埋運行詳情（$1 個工作，$2 個步驟）");
            Add(@"^Show problems \((\d+)\)$", "顯示問題（$1）");
            Add(@"^Hide problems \((\d+)\)$", "收埋問題（$1）");
            Add(@"^First problem: (.+)$", "第一個問題：$1");
            Add(@"^Version (\S+) did not finish building\. The next change starts a new build\.$", "版本 $1 未建置完成。下一次改動會開始新嘅建置。");
            Add(@"^No stage has changed for (\d+) minutes\.$", "已經 $1 分鐘冇階段有變化。");
            Add(@"^Version (\S+) is published\. It installs by itself at a quiet moment when automatic updates are on, or press Check now\.$",
                "版本 $1 已經發佈。開咗自動更新就會喺靜嘅時候自己安裝，或者撳「立即檢查」。");
            Add(@"^and (\d+) more$", "仲有 $1 項");
            Fn(@"^(\d\d:\d\d), took (.+)$", m => $"{m.Groups[1].Value} 開始，用咗 {ComingSpan(m.Groups[2].Value)}");
            Fn(@"^(\d\d:\d\d), running (.+)$", m => $"{m.Groups[1].Value} 開始，行咗 {ComingSpan(m.Groups[2].Value)}");
            Fn(@"^(\d\d:\d\d:\d\d), (\d.*)$", m => $"{m.Groups[1].Value}，{ComingSpan(m.Groups[2].Value)}");
            Add(@"^All \((\d+)\)$", "全部（$1）");
            Add(@"^Errors \((\d+)\)$", "錯誤（$1）");
            Add(@"^Warnings \((\d+)\)$", "警告（$1）");
            Add(@"^Notes \((\d+)\)$", "備註（$1）");
            Fn(@"^All, (\d+)(, selected)?$", m => "全部，" + m.Groups[1].Value + (m.Groups[2].Success ? "，已揀" : ""));
            Fn(@"^Errors, (\d+)(, selected)?$", m => "錯誤，" + m.Groups[1].Value + (m.Groups[2].Success ? "，已揀" : ""));
            Fn(@"^Warnings, (\d+)(, selected)?$", m => "警告，" + m.Groups[1].Value + (m.Groups[2].Success ? "，已揀" : ""));
            Fn(@"^Notes, (\d+)(, selected)?$", m => "備註，" + m.Groups[1].Value + (m.Groups[2].Success ? "，已揀" : ""));
            Add(@"^Runner (\S+)$", "執行機 $1");
            Add(@"^1 more build is queued after this one\.$", "後面仲有 1 次建置排緊隊。");
            Add(@"^(\d+) more builds are queued after this one\.$", "後面仲有 $1 次建置排緊隊。");
        }
    }
}
