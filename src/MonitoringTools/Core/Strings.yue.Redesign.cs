using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the grouped navigation rail, the page breadcrumb and Home.</summary>
    internal static partial class Strings
    {
        private static void AddRedesign(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            // groups and sub-pages
            Add("Home", "主頁"); Add("Files and media", "檔案同媒體"); Add("Network and system", "網絡同系統");
            Add("Servers and AI", "伺服器同 AI"); Add("Automation", "自動化"); Add("Settings and help", "設定同說明");
            Add("History", "記錄"); Add("Toasts and behaviour", "通知同行為"); Add("Sounds and media", "聲音同媒體");
            Add("Convert", "轉檔"); Add("Draw", "繪圖"); Add("Base64", "Base64"); Add("Virtual disks", "虛擬磁碟");
            Add("Internet", "互聯網"); Add("DNS", "DNS"); Add("Health", "健康"); Add("Drives", "磁碟");
            Add("Minecraft", "Minecraft"); Add("Local AI", "本機 AI"); Add("Code and GitHub", "程式碼同 GitHub");
            Add("Schedules", "排程"); Add("Help", "說明");
            Add("Pages", "頁面"); Add("Expanded", "已展開"); Add("Collapsed", "已收埋"); Add("Current page", "目前頁面");
            // home
            Add("One thing needs a look", "有一樣嘢要睇下"); Add("things need a look", "樣嘢要睇下"); Add("Needs a look", "要睇下");
            Add("No internet connection", "冇互聯網連線");
            Add("The offline details and the line checks are on the Internet page.", "離線詳情同線路檢查喺「互聯網」頁。");
            Add("Open Internet", "打開互聯網"); Add("Clean up", "清理"); Add("Troubleshoot", "疑難排解");
            Add("Ollama stopped answering", "Ollama 冇再回應");
            Add("It answered earlier in this session. The troubleshooter works offline.", "今次執行期間佢回應過，之後停咗。疑難排解工具毋須上網。");
            Add("No answer from the line", "線路冇回應"); Add("System default", "系統預設");
            Add("1 saved profile", "1 個已儲存設定檔"); Add("Not reading yet", "未開始讀取");
            Add("Readings start when the background app runs.", "背景程式行緊先會開始讀取。");
            Add("No servers yet", "未有伺服器"); Add("None yet", "未有"); Add("Waiting", "等緊");
            Add("Checking the gateway and DNS", "檢查緊閘道同 DNS"); Add("Installed version", "已安裝版本"); Add("Create one from Minecraft", "喺 Minecraft 頁建立一個");
            Add("Not answering", "冇回應"); Add("Not running", "未運行"); Add("Ollama is answering", "Ollama 回應緊");
            Add("Start it from Local AI", "喺「本機 AI」啟動"); Add("Check failed", "檢查失敗"); Add("Downloading", "下載緊");
            Add("Up to date", "已是最新"); Add("Opens", "打開");
            Add("Nothing yet. Copy something and it shows up here.", "暫時未有。複製啲嘢就會喺呢度出現。");
            Add("All copies", "所有複製"); Add("Quick actions", "快速操作"); Add("Edit", "編輯"); Add("Done", "完成");
            Add("Choose quick actions", "揀選快速操作"); Add("Done choosing quick actions", "完成揀選快速操作");
            Add("Tick the actions to show on Home.", "剔選要喺主頁顯示嘅操作。"); Add("Reset to the defaults", "重設為預設");
            Add("No quick actions chosen. Press Edit to pick some.", "未揀任何快速操作。㩒「編輯」揀幾個。");
            Add("Test connection", "測試連線"); Add("New blank board", "新空白畫板"); Add("Convert a file", "轉換檔案");
            Add("New shortcut", "新捷徑"); Add("Open clipboard history", "打開剪貼簿記錄"); Add("Clean up a drive", "清理磁碟");
            Add("Minecraft servers", "Minecraft 伺服器"); Add("Local AI models", "本機 AI 模型");
            Add("Latest activity", "最新活動"); Add("Recently copied", "最近複製");
        }
    }
}
