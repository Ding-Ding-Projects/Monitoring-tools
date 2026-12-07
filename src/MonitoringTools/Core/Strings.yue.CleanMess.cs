using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the clean-up reminder and the path drop helper.</summary>
    internal static partial class Strings
    {
        private static void AddCleanMess(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            Add("Did you clean the mess yet?", "執咗啲嘢未？");
            Add("Your brother's expectations are sky high. Even an atom growing wrong will start a war!", "你兄弟要求高到上天，連一粒原子生錯咗都會開戰！");
            Add("Cleaned it", "執好咗");
            Add("Turn off", "關閉");
            Add("Turns the clean-up reminder off. Turn it back on from Modes.", "關閉執屋提醒。可以喺「模式」再開返。");
            Add("Closes the reminder until the next interval.", "關閉提醒，等到下一次先再提。");
            Add("Clean-up reminder", "執屋提醒");
            Add("Asks \"Did you clean the mess yet?\" as a small notification that never opens a dialog or takes the keyboard, and leaves by itself.",
                "用一個細通知問「執咗啲嘢未？」，唔會開對話框，唔會搶鍵盤，自己會消失。");
            Add("On by default.", "預設開啟。");
            Add("How often", "幾耐一次");
            Add("3 hours (shortest)", "3 個鐘（最短）");
            Add("4 hours", "4 個鐘"); Add("6 hours", "6 個鐘"); Add("12 hours", "12 個鐘");
            Add("Every 3 hours by default; it can be longer, never shorter.", "預設每 3 個鐘一次；可以更長，唔可以更短。");
            Add("Off.", "已關閉。");
            Add("Show a reminder now", "即刻提一次");
            Add("Reset", "重設");

            // path drop helper
            Add("Drop a folder", "拖個資料夾落嚟");
            Add("Drop a file", "拖個檔案落嚟");
            Add("Release to set the path", "放手就設定路徑");
            Add("Drop one item at a time. The box keeps its old value.", "一次拖一樣嘢。個格保持原本嘅值。");
            Add("Refused: that is a file, not a folder. The box keeps its old value.", "拒絕：嗰個係檔案，唔係資料夾。個格保持原本嘅值。");
            Add("Refused: that is a folder, not a file. The box keeps its old value.", "拒絕：嗰個係資料夾，唔係檔案。個格保持原本嘅值。");
            Add("Refused: that path does not exist. The box keeps its old value.", "拒絕：嗰個路徑唔存在。個格保持原本嘅值。");
            Add("Refused: only files and folders can be dropped here. The box keeps its old value.", "拒絕：呢度只可以拖檔案同資料夾。個格保持原本嘅值。");
        }

        private static void AddCleanMessPatterns(List<(Regex, Func<Match, string>)> p)
        {
            const RegexOptions Opt = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.Singleline;
            void Add(string rx, string yue) => p.Add((new Regex(rx, Opt), m => m.Result(yue)));
            Add(@"^Remind me in (\d+) hours$", "$1 個鐘後再提我");
            Add(@"^Next one no sooner than (\d\d:\d\d)$", "最快 $1 先再提");
            Add(@"^Next one no sooner than (\d\d:\d\d)\. Skipped during quiet hours; waits while a warning, full-screen app or game is showing\.$",
                "最快 $1 先再提。安靜時間會跳過；有警告、全螢幕程式或者遊戲嗰陣會等。");
            Add(@"^Closes the reminder\. The next one comes no sooner than (\d+) hours from now\.$", "關閉提醒。下一次最快 $1 個鐘後。");
            Add(@"^Drop a (\S+) file$", "拖個 $1 檔案落嚟");
            Add(@"^Refused: this box takes (.+) files\. The box keeps its old value\.$", "拒絕：呢個格只收 $1 檔案。個格保持原本嘅值。");
            Add(@"^Set to (.+)$", "已設定為 $1");
        }
    }
}
