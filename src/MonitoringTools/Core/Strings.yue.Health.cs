using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the Storage and health page and the four health warnings.</summary>
    internal static partial class Strings
    {
        private static void AddHealth(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);

            // the page
            Add("Storage and health", "儲存空間同健康");
            Add("Keep the computer cool and the drives roomy", "保持部電腦唔過熱，磁碟有位");
            Add("Live processor, memory and temperature readings, the warnings that pop up when one stays too high or a drive runs low, and a manager that shows each drive and clears what it safely can.",
                "即時顯示處理器、記憶體同溫度，任何一樣長時間太高或者磁碟就快爆嗰陣會彈出警告，仲有個管理器顯示每隻磁碟，幫你清走可以安全清嘅嘢。");
            Add("Live readings", "即時讀數");
            Add("Read every five seconds from Windows. The small lines show the last six minutes.", "每五秒由 Windows 讀一次。細線顯示最近六分鐘。");
            Add("Processor", "處理器");
            Add("Memory", "記憶體");
            Add("Temperature", "溫度");
            Add("Readings start when the background app runs.", "背景程式行緊嗰陣先會開始讀數。");
            Add("Reading…", "讀緊…");
            Add("Not reported", "冇提供");
            Add("Not reported by this computer. Windows publishes no thermal zone here, so the hot warning cannot open.",
                "呢部電腦冇提供。Windows 喺度冇發佈任何溫度區，所以過熱警告開唔到。");

            // warnings and limits
            Add("Warnings", "警告");
            Add("Each opens a dialog on top of your work (it never takes the keyboard). Dismiss keeps it quiet until the reading drops; Snooze keeps it quiet for an hour. Game mode holds them until you stop playing.",
                "每個警告都會喺你做緊嘅嘢上面彈出對話框（唔會搶走鍵盤）。「略過」會靜到讀數跌返落嚟；「暫停提醒」會靜一個鐘。遊戲模式會留住佢哋，等你打完機先出。");
            Add("Health warnings", "健康警告");
            Add("Turns all four warnings on or off. On by default.", "一次過開關全部四個警告。預設開啟。");
            Add("Processor too hot", "處理器過熱");
            Add("Opens when the hottest temperature sensor stays at or above the limit for 30 seconds. On by default.", "最熱嗰個溫度感應器連續 30 秒等於或者高過上限就會彈出。預設開啟。");
            Add("Too hot at", "幾熱算過熱");
            Add("90 °C by default.", "預設 90 °C。");
            Add("Processor overloaded", "處理器超載");
            Add("Opens when the processor stays busy above the limit for the time below. On by default.", "處理器喺下面設定嘅時間內一直忙過上限就會彈出。預設開啟。");
            Add("Overloaded at", "幾忙算超載");
            Add("90% by default.", "預設 90%。");
            Add("Memory overloaded", "記憶體超載");
            Add("Opens when memory in use stays above the limit for the time below. On by default.", "用緊嘅記憶體喺下面設定嘅時間內一直高過上限就會彈出。預設開啟。");
            Add("Memory full at", "幾滿算爆");
            Add("How long before it warns", "要維持幾耐先警告");
            Add("30 seconds", "30 秒");
            Add("1 minute", "1 分鐘");
            Add("2 minutes", "2 分鐘");
            Add("A short spike never opens a dialog. 1 minute by default; the hot warning waits at most 30 seconds.", "一下子嘅高峰唔會彈對話框。預設 1 分鐘；過熱警告最多等 30 秒。");
            Add("Low disk space", "磁碟空間不足");
            Add("Opens when a drive has less free than both limits below. On by default.", "磁碟剩餘空間同時低過下面兩個上限就會彈出。預設開啟。");
            Add("Low under this share free", "剩低少過呢個比例");
            Add("10% by default.", "預設 10%。");
            Add("…and under this much free", "…而且剩低少過咁多");
            Add("20 GB by default, so a large drive with plenty of room is never called low.", "預設 20 GB，咁大磁碟仲有好多位就唔會俾人當係就快爆。");
            Add("Preview with sample readings:", "用示範讀數預覽：");
            Add("Clear snoozes", "清除暫停提醒");

            // drives
            Add("Drives", "磁碟");
            Add("Every fixed and removable drive. Choose one to clean it up and see its largest folders.", "所有固定同可移除磁碟。揀一隻嚟清理，同睇佢最大嘅資料夾。");
            Add("Refresh", "重新整理");
            Add("Windows reported no ready drives.", "Windows 話冇準備好嘅磁碟。");
            Add("Windows drive", "Windows 磁碟");
            Add("Low on space", "就快冇位");
            Add("No low space warning", "唔會警告冇位");
            Add("Warn when this drive is low", "呢隻磁碟就快冇位嗰陣警告");
            Add("Never warn about this drive", "永遠唔好警告呢隻磁碟");
            Add("Open in File Explorer", "喺檔案總管開啟");
            Add("Right-click a drive to open it or to stop the low space warning for it.", "右鍵撳磁碟可以開啟佢，或者停咗佢嘅冇位警告。");

            // clean up
            Add("Leftovers that are safe to remove. Removal is permanent, so you are asked first. Files in use are skipped, never forced.", "可以安全刪除嘅剩餘檔案。刪咗就冇得返轉頭，所以會先問你。用緊嘅檔案會跳過，唔會硬嚟。");
            Add("Scan", "掃描");
            Add("Scan again", "再掃描");
            Add("Clean selected", "清理已揀項目");
            Add("not scanned", "未掃描");
            Add("nothing to clear", "冇嘢要清");
            Add("needs administrator for some files", "部分檔案要系統管理員權限");
            Add("Your temporary files", "你嘅暫存檔案");
            Add("Files programs left in your temporary folder. Anything changed in the last day is kept, so a running program is not disturbed.", "程式留喺你暫存資料夾嘅檔案。最近一日改過嘅會保留，唔會影響行緊嘅程式。");
            Add("Windows temporary files", "Windows 暫存檔案");
            Add("The shared Windows temporary folder. Some files need administrator rights and are skipped without them.", "Windows 共用暫存資料夾。部分檔案要系統管理員權限，冇權限就會跳過。");
            Add("Crash dumps", "當機傾印");
            Add("Memory dumps written when a program or Windows crashed. Only needed if someone asked you to send one.", "程式或者 Windows 當機時寫低嘅記憶體傾印。除非有人叫你寄俾佢，否則唔使留。");
            Add("Windows error reports", "Windows 錯誤報告");
            Add("Reports Windows Error Reporting kept after they were sent or queued.", "Windows 錯誤報告寄出或者排隊之後留低嘅報告。");
            Add("Thumbnail cache", "縮圖快取");
            Add("Small pictures File Explorer keeps for previews. They are made again when needed; the files Explorer has open are skipped.", "檔案總管為預覽而留嘅細圖。需要時會再整過；檔案總管開緊嘅會跳過。");
            Add("Windows Update downloads", "Windows Update 下載");
            Add("Update files Windows already downloaded. Windows downloads again whatever it still needs. Needs administrator rights.", "Windows 已經下載咗嘅更新檔案。仲需要嘅 Windows 會再下載。要系統管理員權限。");
            Add("Recycle Bin", "資源回收筒");
            Add("Files you deleted on this drive. Emptying it removes them for good.", "你喺呢隻磁碟刪咗嘅檔案。清空之後就永遠冇咗。");
            Add("Measuring what each item would free…", "計緊每項可以騰出幾多位…");
            Add("Scan stopped.", "已停止掃描。");
            Add("Tick at least one item to clean.", "至少剔一項先可以清理。");
            Add("Cleaning…", "清理緊…");
            Add("Clean up", "清理");
            Add("Clean-up finished", "清理完成");
            Add("Clean-up stopped. What was already removed stays removed.", "已停止清理。已經刪咗嘅唔會返嚟。");

            // largest folders and Windows tools
            Add("What is using the space, measured folder by folder at the top of the drive. Nothing is changed; open a folder to decide yourself.", "邊啲嘢食緊位，由磁碟最頂層逐個資料夾計。乜都唔會改；開個資料夾自己決定。");
            Add("No folders could be read at the top of this drive.", "呢隻磁碟最頂層冇資料夾讀到。");
            Add("Some files here could not be read, so the folder is at least this big.", "呢度有啲檔案讀唔到，所以呢個資料夾最少有咁大。");
            Add("More from Windows", "Windows 自己嘅工具");
            Add("Windows' own tools for what this page does not clear, such as old Windows versions and system restore points.", "Windows 自己嘅工具，處理呢頁唔清嘅嘢，例如舊版 Windows 同系統還原點。");
            Add("Storage settings", "儲存空間設定");
            Add("Disk Cleanup", "磁碟清理");
            Add("Task Manager", "工作管理員");

            // the warning dialog
            Add("Using the most memory", "用最多記憶體");
            Add("Using the most processor", "用最多處理器");
            Add("Reading the busiest programs…", "讀緊最忙嘅程式…");
            Add("Windows did not list the programs.", "Windows 冇列出程式。");
            Add("Snooze 1 hour", "暫停提醒 1 個鐘");
            Add("Stays quiet for an hour even if the reading stays high.", "就算讀數仍然高，都會靜一個鐘。");
            Add("Dismiss", "略過");
            Add("Stays quiet until the reading goes back down, then can warn again (Esc).", "靜到讀數跌返落嚟，之後可以再警告（Esc）。");
            Add("Open the manager", "打開管理器");
            Add("The hottest sensor is over your limit", "最熱嗰個感應器超過咗你嘅上限");
            Add("Heat this high can make the computer slow itself down or switch off. Close heavy programs, check the fans and vents are clear, and keep a laptop on a hard surface.",
                "咁熱會令電腦自己降速甚至熄機。閂咗啲重嘅程式，睇吓風扇同散熱孔有冇塞住，手提電腦放喺硬嘅平面上。");
            Add("The processor has been nearly fully busy for a while, so everything feels slow. The list below shows what is using it.", "處理器一段時間差唔多滿載，所以乜都慢。下面列出邊個用緊佢。");
            Add("Memory is nearly full, so Windows is swapping to the drive and programs slow down. Closing the programs below frees it.", "記憶體就快滿，Windows 要用磁碟頂住，程式會變慢。閂咗下面啲程式就會騰返位。");
            Add("When a drive is nearly full, updates fail and programs cannot save. The manager shows what can be cleared and which folders are largest.", "磁碟就快滿嗰陣，更新會失敗，程式亦儲存唔到。管理器會顯示有咩可以清同邊啲資料夾最大。");
            Add("Health warning", "健康警告");
        }

        private static void AddHealthPatterns(List<(Regex, Func<Match, string>)> p)
        {
            const RegexOptions Opt = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.Singleline;
            void Add(string rx, string yue) => p.Add((new Regex(rx, Opt), m => m.Result(yue)));
            Add(@"^Over your limit for (\d+) seconds$", "超過你嘅上限已經 $1 秒");
            Add(@"^(.+) is nearly full$", "$1 就快滿");
            Add(@"^Clean up (.+)$", "清理 $1");
            Add(@"^Largest folders on (.+)$", "$1 最大嘅資料夾");
            Add(@"^Scan ([A-Z]:)$", "掃描 $1");
            Add(@"^Clean selected \((.+)\)$", "清理已揀項目（$1）");
            Add(@"^(.+) free$", "剩 $1");
            Add(@"^(.+) free of (.+) \((.+)% free\)$", "$2 入面剩 $1（剩 $3%）");
            Add(@"^Found (.+) that can be cleared on (.+)\.$", "喺 $2 搵到 $1 可以清。");
            Add(@"^Snoozed: (.+)$", "已暫停提醒：$1");
            Add(@"^Measuring (.+)$", "計緊 $1");
            Add(@"^Freed (.+) on ([A-Z]:)\.$", "喺 $2 騰出咗 $1。");
            Add(@"^(\d+) of (\d+) chosen$", "揀咗 $2 項之中嘅 $1 項");
            Add(@"^(\d+)% used$", "用咗 $1%");
        }
    }
}
