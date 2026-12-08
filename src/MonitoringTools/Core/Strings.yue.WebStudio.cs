using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the web studio and its entry points.</summary>
    internal static partial class Strings
    {
        private static void AddWebStudio(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            // profile and save folders (Service)
            Add("Profile and save folders", "設定檔同儲存資料夾");
            Add("Where the app keeps its settings, history and scripts, and where it saves what it makes. The profile folder is kept in Git, so every change can be seen and restored.",
                "程式將設定、紀錄同腳本放喺邊，整出嚟嘅檔案存去邊。設定檔資料夾用 Git 保存，每次改動都睇得返、還原得返。");
            Add("Profile folder", "設定檔資料夾"); Add("Next start", "下次開"); Add("New folder", "新資料夾"); Add("Save folder", "儲存資料夾");
            Add("A new profile folder is ready. It is used from the next start; the current folder stays where it is.", "新嘅設定檔資料夾準備好，下次開程式就用；而家嗰個資料夾原封不動。");
            Add("In use: the default folder.", "用緊：預設資料夾。"); Add("In use: the folder you chose.", "用緊：你揀嘅資料夾。");
            Add("Choose a profile folder…", "揀設定檔資料夾…"); Add("Choose a new profile folder", "揀一個新嘅設定檔資料夾");
            Add("Use the profile already there", "用嗰度本身嘅設定檔"); Add("Copy my profile there", "將我嘅設定檔複製過去");
            Add("Start fresh there", "喺嗰度重新開始"); Add("Start a fresh profile there?", "喺嗰度開個新設定檔？"); Add("Start fresh", "重新開始");
            Add("The next start uses default settings in the new folder. Your current profile stays where it is and can be chosen again.", "下次開程式會喺新資料夾用預設設定。而家嘅設定檔留喺原位，之後可以再揀返。");
            Add("Copying and checking every file…", "逐個檔案複製同檢查緊…"); Add("Starting a fresh profile…", "開緊新設定檔…");
            Add("Copied and checked {0} of {1} files.", "複製同檢查咗 {1} 個檔案入面嘅 {0} 個。");
            Add("Use the default folder again", "用返預設資料夾"); Add("Open the profile folder", "打開設定檔資料夾"); Add("Restart now", "即刻重新開");
            Add("Kept in Git: {0} saved versions. Caches, logs and downloads stay out.", "用 Git 保存咗 {0} 個版本。快取、記錄檔同下載唔會放入去。");
            Add("Not kept in Git yet. The first version is saved at the next settings change.", "未用 Git 保存。下次改設定就會存第一個版本。");
            Add("Save a version now", "即刻存一個版本");
            Add("Choose a save folder…", "揀儲存資料夾…"); Add("Choose where the app saves files", "揀程式將檔案存去邊");
            Add("Use the default save folder", "用返預設儲存資料夾"); Add("Open the save folder", "打開儲存資料夾");
            Add("Choose a folder first.", "請先揀一個資料夾。"); Add("That is already the profile folder.", "嗰個已經係設定檔資料夾。");
            Add("The new folder cannot be inside the current profile folder.", "新資料夾唔可以喺而家嘅設定檔資料夾入面。");
            Add("The new folder cannot contain the current profile folder.", "新資料夾唔可以包住而家嘅設定檔資料夾。");
            Add("Choose a folder, not the top of a drive.", "請揀一個資料夾，唔好揀成個磁碟最頂。");
            Add("Windows and program folders cannot hold a profile.", "Windows 同程式資料夾唔可以放設定檔。");
            Add("That folder already holds other files. Choose an empty folder, or one that already holds a Monitoring Tools profile.", "嗰個資料夾已經有其他檔案。請揀一個空資料夾，或者本身已經有 Monitoring Tools 設定檔嘅資料夾。");
            // page template
            Add("Also in {0}", "{0}仲有");
            // entry points
            Add("Web studio", "網站工作室");
            Add("Open the web studio", "開網站工作室");
            Add("Build a web app or site by dragging elements onto a page, set every element's content, layout, style and behaviour, preview it in your browser and deploy it to this computer in one click.",
                "將元件拖落頁面就砌到網站或者網頁程式，逐個元件設定內容、版面、樣式同動作，喺瀏覽器預覽，一㩒就部署到呢部電腦。");
            Add("Projects are kept in the app's data folder. Preview runs on this computer only. Deploying needs Docker; servers, appliance images and AWS are listed in the studio with what is still to come.",
                "專案放喺程式嘅資料夾。預覽只喺呢部電腦行。部署要用 Docker；伺服器、開機映像同 AWS 喺工作室入面列明，仲有乜未做都寫清楚。");
            // top bar and panels
            Add("Preview", "預覽"); Add("Export", "匯出"); Add("Deploy", "部署");
            Add("Elements", "元件"); Add("Layers", "圖層"); Add("Pages", "頁面");
            Add("Desktop 1280", "電腦 1280"); Add("Tablet 768", "平板 768"); Add("Phone 390", "手機 390");
            Add("Search elements", "搵元件");
            Add("Drag onto the page or the layers, or press Enter on a tile to add it after the selection.", "拖落頁面或者圖層，或者喺格仔㩒 Enter，就會加喺揀咗嗰樣後面。");
            Add("Layout", "版面"); Add("Basic", "基本"); Add("Navigation", "導覽"); Add("Content", "內容"); Add("Forms", "表格"); Add("Data and embeds", "資料同嵌入");
            Add("New page", "新頁面"); Add("Remove this page", "移除呢頁");
            Add("Saving…", "儲存緊…"); Add("Saved · version {0}", "已儲存 · 第 {0} 版");
            Add("{0} element on {1}", "{1} 有 {0} 個元件"); Add("{0} elements on {1}", "{1} 有 {0} 個元件");
            // inspector
            Add("Style", "樣式"); Add("States", "狀態"); Add("Responsive", "響應式"); Add("Data", "資料"); Add("Actions", "動作"); Add("Access", "無障礙"); Add("Advanced", "進階");
            Add("Show", "顯示"); Add("Hide", "隱藏"); Add("Lock", "鎖定"); Add("Unlock", "解鎖"); Add("Duplicate", "複製一個"); Add("Remove", "移除");
            Add("Default", "預設");
            Add("Editing desktop values. Switch to Tablet or Phone in the top bar to set values for that width only.", "而家改緊電腦版。喺上面揀平板或者手機，就可以淨係改嗰個闊度。");
            Add("Editing {0} values: what you set here applies at that width only and is marked with a dot.", "而家改緊{0}版：呢度設定嘅只用喺嗰個闊度，會有一點標住。");
            Add("phone", "手機"); Add("tablet", "平板");
            // deploy
            Add("Where to deploy", "部署去邊"); Add("What happens, before anything is created", "建立任何嘢之前，會發生乜");
            Add("Deployment", "部署"); Add("Deployments of this project", "呢個專案嘅部署");
            Add("This computer", "呢部電腦"); Add("A hosting machine over SSH", "用 SSH 嘅託管機"); Add("Appliance image", "開機映像");
            Add("AWS container service", "AWS 容器服務"); Add("AWS appliance image", "AWS 開機映像");
            Add("Ready", "準備好"); Add("Not available yet", "未有住"); Add("Docker not found", "搵唔到 Docker"); Add("Billed to your account", "會向你個戶口收錢");
            Add("Create and deploy", "建立並部署"); Add("Stop the running site", "停咗行緊嘅網站"); Add("Roll back", "還原");
            Add("Open", "打開"); Add("Copy link", "複製連結");
            Add("Live · version {0} · {1}", "上線咗 · 第 {0} 版 · {1}");
            Add("The deployment did not finish", "部署未做完");
            Add("Export the site", "匯出網站"); Add("Build the image", "建立映像"); Add("Start it", "啟動"); Add("Check health", "檢查狀態"); Add("Live", "上線");
        }
    }
}
