using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the Service page's command line card.</summary>
    internal static partial class Strings
    {
        private static void AddCommandLine(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            Add("Command line", "命令列");
            Add("Installing puts the monitoring-tools command on your PATH, so it runs from any new terminal. With no arguments it opens the app; with arguments it waits and gives back the exit code.",
                "安裝嗰陣會將 monitoring-tools 指令放入你嘅 PATH，開新終端機就用得。唔加參數就打開程式；加咗參數就會等佢做完，再交返結束代碼。");
            Add("This copy runs in place without installing, so it does not change PATH.", "呢個版本唔使安裝、原地運行，所以唔會改 PATH。");
            Add("Put it on PATH", "放入 PATH");
            // install takeover
            Add("Installed", "已安裝");
            Add("Installation failed", "安裝失敗");
            Add("Where", "位置"); Add("Command", "指令"); Add("Exit code", "結束代碼"); Add("Took", "用時"); Add("From", "來源");
            Add("Close", "關閉"); Add("Dismiss", "收起"); Add("Dismiss the failure", "收起呢個失敗");
            Add("Leaves by itself in a few seconds. Esc closes it now.", "幾秒後會自己走。撳 Esc 即刻關。");
            Add("Stays until you dismiss it. Esc dismisses it.", "會一直留喺度，等你收起佢。撳 Esc 收起。");
            Add("Last lines of output", "最後幾行輸出");
            Add("Install from the clipboard", "由剪貼簿安裝"); Add("Conversion", "轉換"); Add("Automatic update", "自動更新");
            Add("Open Conversion", "打開轉換"); Add("Open log folder", "打開記錄資料夾"); Add("Check for updates", "檢查更新");
            Add("Update not installed", "更新未安裝");
            Add("Install results take over the screen", "安裝結果佔滿成個畫面");
            Add("Every installation that finishes or fails fills the screen: a short celebration that leaves by itself, or an alarm that stays until you dismiss it. Off, or in low stimulation or while a game runs, an ordinary notification is shown instead. On by default.",
                "每次安裝完成或者失敗都會佔滿畫面：成功就短短慶祝一下自己走，失敗就響警號，一直留到你收起佢。關咗、低刺激模式或者玩緊遊戲嗰陣，就改用普通通知。預設開啟。");

            Add("Not on PATH yet. It is added at the next start, or press Put it on PATH.", "未放入 PATH。下次啟動會加，或者撳「放入 PATH」。");
            Add("Not on PATH yet: the launcher is there but its folder is not on PATH. It is added again at the next start, or press Put it on PATH.",
                "未放入 PATH：啟動器喺度，但佢個資料夾唔喺 PATH。下次啟動會再加，或者撳「放入 PATH」。");
        }

        private static void AddCommandLinePatterns(List<(Regex, Func<Match, string>)> p)
        {
            const RegexOptions Opt = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.Singleline;
            void Add(string rx, string yue) => p.Add((new Regex(rx, Opt), m => m.Result(yue)));
            Add(@"^On PATH: (\S+) runs from (.+)\.$", "已放入 PATH：$1 由 $2 運行。");
            Add(@"^Not on PATH: (.+)$", "未放入 PATH：$1");
            Add(@"^Installed: (.+)$", "已安裝：$1");
            Add(@"^Installation failed: (.+)$", "安裝失敗：$1");
            Add(@"^(\d+) min (\d+) s$", "$1 分 $2 秒");
        }
    }
}
