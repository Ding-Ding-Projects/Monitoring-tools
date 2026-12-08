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
        }
    }
}
