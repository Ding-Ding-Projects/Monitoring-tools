using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the section tabs, banners and empty states of the Clipboard, Files and media, and Network and system pages.</summary>
    internal static partial class Strings
    {
        private static void AddPagesA(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            // section tabs
            Add("All copies", "所有複製"); Add("In memory", "記憶體入面"); Add("Repository", "儲存庫"); Add("Toasts", "通知");
            Add("Install commands", "安裝指令"); Add("Connection", "連線"); Add("Public IP", "公開 IP"); Add("Try a command", "試下指令");
            Add("Formats", "格式"); Add("Library", "磁碟庫"); Add("Quick pack", "快速打包"); Add("New disk", "新磁碟"); Add("Setup", "設定");
            Add("Live readings", "即時讀數"); Add("Warnings", "警告"); Add("Drives", "磁碟機"); Add("Clean up", "清理"); Add("Largest folders", "最大嘅資料夾");
            // page titles
            Add("Publish and edit", "發佈同編輯");
            // history and repository
            Add("Nothing copied yet", "仲未複製過嘢");
            Add("Every copy you make is kept here with no limit. Copy something and it shows up in this list.", "你每次複製都會留喺度，冇上限。複製啲嘢就會出現喺呢個清單。");
            Add("Nothing yet. Copy something and it shows up here.", "暫時未有。複製啲嘢就會出現喺度。");
            Add("Check the toast settings", "睇下通知設定");
            Add("Open the Repository section", "打開儲存庫部分");
            Add("The history repository could not be written", "寫入唔到記錄儲存庫");
            Add("Keep every copy in a Git repository", "將每個複製都存入 Git 儲存庫");
            Add("History size", "記錄數量");
            Add("Every copy, kept in a Git repository on this computer. Each copy, edit, pin and removal is a commit, and there is no limit.", "每個複製都存入呢部電腦嘅 Git 儲存庫。每次複製、編輯、釘住同移除都係一次提交，冇上限。");
            // toasts
            Add("Clipboard toasts are off", "剪貼簿通知已經關咗");
            Add("No card shows in the corner when you copy. The other switches below keep their values.", "複製嗰陣角落唔會彈出卡片。下面其他開關保留原本嘅值。");
            Add("Turn on toasts", "開啟通知");
            Add("What shows up in the corner when the clipboard changes, and when a copied install command runs by itself.", "剪貼簿有變、同埋複製咗嘅安裝指令自動執行嗰陣，角落會顯示乜嘢。");
            // sounds and media
            Add("Sound effects are off", "音效已經關咗");
            Add("Turn on sound effects", "開啟音效");
            Add("Turn on sound effects to hear it.", "開啟音效先聽到。");
            Add("No cue plays when an action finishes, fails, or the connection changes. The volume below keeps its value.", "操作完成、失敗或者連線轉變嗰陣唔會播提示音。下面嘅音量保留原本嘅值。");
            Add("Hear a cue", "試聽提示音"); Add("Done", "完成"); Add("Failed", "失敗"); Add("Offline", "離線"); Add("Back online", "重新連線");
            Add("The media folder is not available", "用唔到媒體資料夾");
            Add("The saved files cannot be counted right now.", "而家數唔到已儲存嘅檔案。");
            Add("Short cues when an action finishes, and the folder where saved clipboard pictures, sounds and text go.", "操作完成嗰陣嘅短提示音，同埋剪貼簿圖片、聲音同文字儲存嘅資料夾。");
            // internet and DNS
            Add("No internet connection", "冇網絡連線");
            Add("The last check did not reach the internet.", "上次檢查連唔到互聯網。");
            Add("Test now", "即刻測試");
            Add("The offline dialog stays on top until the line comes back or you dismiss it.", "離線對話框會一直喺最上面，直到連線返嚟或者你關閉佢。");
            Add("Choose which DNS servers this computer uses. Switching needs administrator rights: one prompt, or none when the service runs elevated.", "揀呢部電腦用邊個 DNS 伺服器。切換需要管理員權限：會問一次，如果服務已經提升權限就唔使問。");
            // convert
            Add("FFmpeg was not found", "搵唔到 FFmpeg");
            Add("Video and audio conversion needs it. Nothing was converted or changed. Install it with winget, or point to an ffmpeg.exe you already have.", "影片同音訊轉檔需要佢。冇轉換過或者改過任何嘢。用 winget 安裝，或者指向你已有嘅 ffmpeg.exe。");
            Add("Copy a file path, add :format on the end, and the converted file appears next to it with the same name.", "複製一個檔案路徑，喺尾加上 :格式，轉換咗嘅檔案就會用同一個名出現喺旁邊。");
            // draw and base64
            Add("Annotate pictures on a native drawing board, or start with a blank one. Each control says what it does and what it starts as.", "喺原生畫板上標註圖片，或者由空白開始。每個控制項都會講明佢做乜同預設係乜。");
            Add("Write Base64 beside a file, and bring the original back from it. Every result is checked before it counts and can be undone.", "喺檔案旁邊寫出 Base64，亦可以由佢還原原檔。每個結果先檢查先算數，仲可以還原。");
            Add("Nothing converted yet. Drop a file above and its result shows here, with Show and Undo.", "仲未轉換過任何嘢。將檔案拖到上面，結果會喺度顯示，仲有「顯示」同「還原」。");
            // virtual disks
            Add("Ways this computer can work with virtual disks", "呢部電腦處理虛擬磁碟嘅方法");
            Add("Nothing here needs Hyper-V. Every action uses the Windows virtual disk service, and says which route it used.", "呢度冇嘢需要 Hyper-V。每個操作都用 Windows 虛擬磁碟服務，而且會講明用咗邊條途徑。");
            Add("Check again", "再檢查一次"); Add("Copy the check as a script", "將檢查複製成腳本");
            Add("Open in the disk library", "喺磁碟庫打開"); Add("Attach now", "即刻掛載");
            // health and drives
            Add("Readings are not running", "讀數未有運行");
            Add("The readings start when the background app runs. Nothing was changed. Your warning limits are kept.", "背景程式運行嗰陣讀數就會開始。冇改過任何嘢，你設定嘅警告上限都保留。");
            Add("Every drive with its free space, what can be cleaned up safely and which folders take the most room.", "每部磁碟機嘅可用空間、可以安全清理嘅嘢，同邊啲資料夾最佔位。");
            Add("Live processor, memory and temperature readings, and the warnings that pop up when one stays too high or a drive runs low.", "即時處理器、記憶體同溫度讀數，同埋讀數持續太高或者磁碟機空間唔夠嗰陣彈出嘅警告。");
            Add("No drive to work on", "冇磁碟機可以處理");
            Add("Windows reported no ready drives, so there is nothing to clean up or scan.", "Windows 報告冇已就緒嘅磁碟機，所以冇嘢可以清理或者掃描。");
            Add("Choose the drive", "揀磁碟機");
        }
    }
}
