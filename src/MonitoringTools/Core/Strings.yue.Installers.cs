using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the installer builder and its entry points.</summary>
    internal static partial class Strings
    {
        private static void AddInstallers(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            // entry points
            Add("Installer builder", "安裝程式建立器"); Add("Open the installer builder", "開安裝程式建立器");
            Add("Build real installers from one project: Inno Setup, NSIS, WiX MSI, Squirrel.Windows, a 7-Zip self-extractor and a portable zip. Convert an installer you already have, and prove each one by installing it.",
                "一個專案就整到真正嘅安裝程式：Inno Setup、NSIS、WiX MSI、Squirrel.Windows、7-Zip 自解壓檔同免安裝 zip。手頭有嘅安裝程式都轉換得，仲會真係裝一次證明每個都用得。");
            Add("6 installer formats", "6 種安裝格式"); Add("Install test", "安裝測試"); Add("Unsigned or signed", "簽唔簽名都得"); Add("No administrator rights", "唔使管理員權限");
            Add("Uses the Installer Studio installed on this computer, and says so plainly when it is not there. Monitoring Tools never downloads it or carries a copy.",
                "用呢部電腦裝咗嘅 Installer Studio，冇裝就講清楚。Monitoring Tools 永遠唔會自己下載或者夾帶一份。");
            Add("Inno Setup, NSIS, WiX MSI, Squirrel, self-extractor and zip from one project, with an install test", "一個專案整 Inno Setup、NSIS、WiX MSI、Squirrel、自解壓檔同 zip，仲有安裝測試");
            Add("Draw, build and publish", "繪畫、砌嘢同發佈");
            Add("Annotate pictures, build and deploy a site, build installers, run throwaway test machines, turn JSON into types, write Base64 beside a file, publish a folder to GitHub and choose which editor opens your files. Each control says what it does and what it starts as.",
                "為圖片加註解、砌網站同部署、整安裝程式、行即棄測試機、將 JSON 變型別、喺檔案旁邊寫 Base64、將資料夾發佈到 GitHub，以及揀邊個編輯器開啟你嘅檔案。每個控制項都會講明作用同預設值。");
            Add("Annotate pictures, build and deploy a site, build installers, turn JSON into types, write Base64 beside a file, publish a folder to GitHub and choose which editor opens your files. Each control says what it does and what it starts as.",
                "為圖片加註解、砌網站同部署、整安裝程式、將 JSON 變型別、喺檔案旁邊寫 Base64、將資料夾發佈到 GitHub，以及揀邊個編輯器開啟你嘅檔案。每個控制項都會講明作用同預設值。");
            // engine
            Add("Looking for Installer Studio on this computer…", "喺呢部電腦搵緊 Installer Studio…");
            Add("Installer Studio is not installed on this computer", "呢部電腦未裝 Installer Studio");
            Add("The installer builder runs Installer Studio's own engine, so the installers it builds are exactly the ones Installer Studio builds. Install Installer Studio, then check again, or point to a copy you keep somewhere else. Monitoring Tools never downloads it or carries a copy.",
                "安裝程式建立器用 Installer Studio 自己嘅引擎，整出嚟嘅安裝程式同 Installer Studio 整嘅一模一樣。裝咗 Installer Studio 再檢查多次，或者指去你擺喺第二度嗰份。Monitoring Tools 永遠唔會自己下載或者夾帶一份。");
            Add("Choose InstallerStudio.exe…", "揀 InstallerStudio.exe…"); Add("Choose InstallerStudio.exe", "揀 InstallerStudio.exe"); Add("Check again", "再檢查");
            Add("Looked in: ", "搵過：");
            Add("That program is not Installer Studio: its engine was not found beside it.", "嗰個程式唔係 Installer Studio：旁邊搵唔到佢嘅引擎。");
            Add("Installer Studio {0} is ready", "Installer Studio {0} 準備好"); Add("Found by {0}.", "經{0}搵到。");
            Add("its installer", "佢嘅安裝程式"); Add("the program you chose", "你揀嘅程式");
            Add("The engine did not answer: ", "引擎冇回應：");
            Add("Open Installer Studio", "開 Installer Studio"); Add("Choose another copy…", "揀第二份…");
            Add("Toolchains", "工具鏈");
            Add("Each download is checked against its pinned SHA-256 and installed for you only, with no administrator prompt.", "每個下載都對過固定嘅 SHA-256，淨係幫你自己裝，唔會問管理員權限。");
            Add("Get the {0} missing tool", "攞返缺少嘅 {0} 個工具"); Add("Get the {0} missing tools", "攞返缺少嘅 {0} 個工具");
            Add("Every toolchain is ready.", "所有工具鏈都準備好。"); Add("Ready", "準備好"); Add("Missing", "未有"); Add("Get", "攞");
            Add("Starting…", "開始緊…");
            // projects
            Add("New from a folder…", "由資料夾開新專案…"); Add("New from one program…", "由一個程式開新專案…"); Add("Convert an installer…", "轉換安裝程式…"); Add("Open a project…", "開專案…");
            Add("This window", "呢個視窗"); Add("Engine and toolchains", "引擎同工具鏈"); Add("Project", "專案"); Add("Build and test", "建立同測試"); Add("Recent", "最近");
            Add("Choose the app's folder", "揀程式嘅資料夾"); Add("Choose the program", "揀程式"); Add("Open an installer project", "開安裝程式專案");
            Add("Making the project…", "整緊專案…"); Add("Opened.", "開咗。"); Add("Saving…", "儲存緊…"); Add("Saved.", "存咗。");
            Add("Saved, with {0} to fix before building.", "存咗，建立之前仲有 {0} 樣要改。"); Add("{0} to fix before building", "建立之前要改 {0} 樣");
            Add("Not saved: ", "未存到："); Add("Stopped.", "停咗。");
            Add("Product", "產品"); Add("Payload", "檔案內容"); Add("Targets", "目標格式"); Add("System changes", "系統改動"); Add("Setup pages", "安裝頁面"); Add("Signing", "簽名");
            Add("Build all", "全部建立"); Add("Name", "名稱"); Add("Version", "版本"); Add("Numbers and dots, up to four parts.", "數字同點，最多四節。");
            Add("Publisher", "發行者"); Add("Main program", "主程式"); Add("An .exe inside the payload; the Payload tab lists them.", "檔案內容入面嘅 .exe；檔案內容分頁有列出。");
            Add("Description", "描述"); Add("Install folder", "安裝資料夾"); Add("Empty uses the usual folder: ", "留空就用平時嘅資料夾：");
            Add("Who it installs for", "幫邊個裝"); Add("For me", "淨係我"); Add("For everyone", "所有人");
            Add("For me needs no administrator rights. For everyone asks Windows once, while installing, and is needed for services.", "淨係我唔使管理員權限。所有人會喺安裝時問 Windows 一次，裝服務就一定要揀呢個。");
            Add("Icon", "圖示"); Add("License", "授權條款"); Add("Browse…", "瀏覽…"); Add("Browse for", "瀏覽揀");
            Add("App identity (kept between versions, so a new version upgrades the old one): ", "程式身份（每個版本都一樣，新版先會升級舊版）：");
            Add("Output name", "輸出名稱"); Add("Empty uses Name-Version.", "留空就用 名稱-版本。"); Add("Output folder", "輸出資料夾"); Add("Relative to the project; out by default.", "相對專案位置；預設係 out。");
            // payload
            Add("Drop files or folders here to add them, or use the buttons.", "將檔案或者資料夾拖落嚟就加到，或者用下面啲掣。");
            Add("Drop files or folders to add them to the payload", "拖檔案或者資料夾落嚟加入檔案內容");
            Add("Add files…", "加檔案…"); Add("Add a folder…", "加資料夾…"); Add("Add files", "加檔案"); Add("Add a folder", "加資料夾");
            Add("Open Installer Studio for a virtual disk", "開 Installer Studio 用虛擬磁碟");
            Add("Adding files through a virtual disk opened in File Explorer is done in Installer Studio, which asks Windows for each attach.", "經檔案總管開虛擬磁碟加檔案喺 Installer Studio 做，每次掛接都會問 Windows。");
            Add("Sources", "來源"); Add("Source", "來源"); Add("Folder inside the install folder", "安裝資料夾入面嘅資料夾"); Add("Remove", "移除");
            Add("Nothing yet. Add the app's folder, or its program and the files beside it.", "未有嘢。加程式嘅資料夾，或者程式同佢旁邊啲檔案。");
            Add("What gets installed", "會裝咗啲乜"); Add("Reading the payload…", "讀緊檔案內容…"); Add("{0} files, {1}", "{0} 個檔案，{1}");
            Add("Shortcuts, the finish page and file types open this program.", "捷徑、完成頁同檔案類型都會開呢個程式。"); Add("and {0} more", "仲有 {0} 個");
            // targets
            Add("The engine does not list a toolchain for it.", "引擎冇列出佢嘅工具鏈。");
            Add("Off until {0} is ready. Get it on the Engine and toolchains page.", "{0} 準備好之前會關住。去引擎同工具鏈頁攞。");
            Add("Package id", "套件 ID"); Add("Empty uses the app's name.", "留空就用程式名稱。"); Add("Channel", "頻道"); Add("Letters, digits and -; empty for none.", "字母、數字同 -；留空即冇。");
            Add("Update feed address", "更新來源網址"); Add("An https address where RELEASES and the packages are published.", "發佈 RELEASES 同套件嘅 https 網址。");
            Add("Loading picture", "載入圖片"); Add("Release notes", "版本說明"); Add("No delta package", "唔整差異套件"); Add("Build only the full package.", "淨係整完整套件。");
            // system changes
            Add("Shortcuts and start", "捷徑同啟動"); Add("Start menu shortcut", "開始功能表捷徑"); Add("Opens the main program.", "開主程式。");
            Add("Desktop shortcut", "桌面捷徑"); Add("Offered on the shortcuts page, on by default.", "喺捷徑頁提供，預設開住。");
            Add("Put the install folder on PATH", "將安裝資料夾加入 PATH");
            Add("For your user only; uninstall takes it off again and leaves the rest of PATH exactly as it was.", "淨係你自己；解除安裝會拎走，PATH 其餘部分原封不動。");
            Add("Start the app after installing", "裝完開程式"); Add("Offered on the finish page.", "喺完成頁提供。");
            Add("Environment variables", "環境變數"); Add("PATH and other list variables can only be appended or prepended, never replaced.", "PATH 同其他清單變數只可以加喺前面或者後面，唔可以成個換走。");
            Add("Value", "值"); Add("How it is written", "點樣寫入"); Add("Set", "設定"); Add("Add to the end", "加喺尾"); Add("Add to the front", "加喺頭");
            Add("Registry values", "登錄值"); Add("Removed on uninstall.", "解除安裝時移除。"); Add("Root", "根"); Add("Key", "機碼"); Add("Value name", "值名稱");
            Add("Empty for the default value.", "留空即預設值。"); Add("Data", "資料"); Add("Type", "類型"); Add("Text", "文字"); Add("Text with variables", "有變數嘅文字"); Add("Number", "數字");
            Add("File types", "檔案類型"); Add("Opens the files with the main program. Uninstall clears a file type only if it still points at this app.", "用主程式開呢啲檔案。解除安裝只會清走仲指住呢個程式嘅檔案類型。");
            Add("Extension", "副檔名"); Add("Like .myext.", "好似 .myext。");
            Add("Windows services", "Windows 服務"); Add("Services need an install for everyone.", "服務一定要裝俾所有人。"); Add("Service name", "服務名稱"); Add("Display name", "顯示名稱");
            Add("Program", "程式"); Add("An .exe inside the install folder.", "安裝資料夾入面嘅 .exe。"); Add("Arguments", "參數"); Add("Starts", "啟動方式");
            Add("With Windows", "跟 Windows 開"); Add("When asked", "有需要先開"); Add("Never", "永遠唔開");
            Add("Custom actions", "自訂動作"); Add("A program from the install folder, run after install or before uninstall.", "安裝資料夾入面嘅程式，裝完或者解除安裝之前行。");
            Add("When", "幾時"); Add("After install", "裝完之後"); Add("Before uninstall", "解除安裝之前"); Add("Wait for it to finish", "等佢做完"); Add("Setup carries on only after it ends.", "佢完咗安裝先會繼續。");
            Add("Add", "加");
            Add("Prerequisites", "先決條件"); Add("Setup checks before installing. If one is missing it names it, offers the official download page and stops without changing anything.", "安裝前會檢查。缺咗邊樣就講出嚟、提供官方下載頁，然後停低乜都唔改。");
            Add("Launch conditions", "啟動條件"); Add("Windows version", "Windows 版本"); Add("Any", "任何"); Add("Windows 10 or later", "Windows 10 或以上"); Add("Windows 11", "Windows 11");
            Add("64-bit Windows only", "淨係 64 位元 Windows"); Add("Setup stops on 32-bit Windows with that reason.", "喺 32 位元 Windows 會講明原因停低。");
            // setup pages
            Add("Pages", "頁面"); Add("Welcome", "歡迎"); Add("Name, version and publisher.", "名稱、版本同發行者。"); Add("The license file, which must be accepted.", "授權檔案，一定要同意。");
            Add("Can be changed.", "可以改。"); Add("Shortcuts", "捷徑"); Add("The desktop shortcut choice.", "揀唔揀桌面捷徑。"); Add("Finish", "完成"); Add("Offers to start the app.", "提供即刻開程式。");
            Add("Languages", "語言"); Add("Inno Setup and NSIS show a language picker; an MSI uses the first language.", "Inno Setup 同 NSIS 會俾人揀語言；MSI 用第一個語言。");
            Add("Look", "外觀"); Add("Wizard style", "精靈樣式"); Add("Modern", "現代"); Add("Classic", "經典"); Add("Light or dark", "淺色定深色"); Add("Light", "淺色"); Add("Dark", "深色"); Add("Follow Windows", "跟 Windows");
            Add("Inno Setup palette", "Inno Setup 色板"); Add("Default", "預設"); Add("Background colour", "背景顏色"); Add("Like #1f2937; text colour is chosen to stay readable.", "好似 #1f2937；字色會自動揀睇得清嘅。");
            Add("Side picture", "側邊圖片"); Add("Header picture", "頁首圖片"); Add(".bmp only.", "淨係 .bmp。");
            Add("Settings page and custom pages", "設定頁同自訂頁");
            Add("This project has {0} settings fields and {1} custom pages. They are kept and built here.", "呢個專案有 {0} 個設定欄同 {1} 個自訂頁，喺度都會保留同建立。");
            Add("Placing their controls on the page is done in Installer Studio, which opens this same project.", "喺頁面擺控制項要喺 Installer Studio 做，佢會開同一個專案。");
            Add("on", "開"); Add("off", "關"); Add("open", "開咗");
            // signing
            Add("Unsigned", "冇簽名"); Add("A certificate in my store", "我證書庫入面嘅證書"); Add("A .pfx file", ".pfx 檔案");
            Add("These installers are built unsigned. Every target builds, installs and passes the install test without a certificate; each output is marked unsigned and nothing claims a signature. Windows SmartScreen may warn people who download an unsigned installer until it is known.",
                "呢啲安裝程式唔簽名。冇證書都一樣每個格式都建立到、裝到、過到安裝測試；每個輸出都標明冇簽名，唔會扮有簽名。未出名嘅冇簽名安裝程式，Windows SmartScreen 可能會警告下載嘅人。");
            Add("Thumbprint", "指紋"); Add("40 hex characters, for a certificate in your store.", "40 個十六進位字元，用嚟揀證書庫入面嘅證書。");
            Add("Certificate file", "證書檔案"); Add("Password variable", "密碼變數");
            Add("The name of an environment variable that holds the .pfx password at build time.", "建立時裝住 .pfx 密碼嘅環境變數名稱。");
            Add("The password itself is never asked for, saved in the project or shown in the log. Set the variable in the environment you build from.", "密碼本身永遠唔會問、唔會存喺專案、唔會喺記錄顯示。喺你建立嘅環境設定嗰個變數。");
            Add("Timestamp server", "時間戳伺服器"); Add("Description shown by Windows", "Windows 顯示嘅描述");
            Add("Signing uses signtool from the Windows SDK, and each output is checked for its signature after it is built. Switch back to Unsigned at any time.", "簽名用 Windows SDK 嘅 signtool，每個輸出建立完都會檢查簽名。隨時可以轉返冇簽名。");
            Add("signed", "有簽名"); Add("unsigned", "冇簽名");
            // build and test
            Add("Build all {0}", "建立全部 {0} 個"); Add("Build", "建立"); Add("Cancel", "取消");
            Add("No target can build yet: switch one on in Targets, or get its toolchain on the Engine and toolchains page.", "未有格式建立得：去目標格式開一個，或者去引擎同工具鏈頁攞佢嘅工具鏈。");
            Add("Fix the project first: the list is at the top of the Project page.", "先改好專案：清單喺專案頁最頂。");
            Add("Outputs", "輸出"); Add("Open the out folder", "開輸出資料夾"); Add("Install test all", "全部做安裝測試"); Add("Write the generated scripts", "寫出生成嘅腳本");
            Add("The install test really installs each installer for you only, checks files, PATH, registry and the Apps list, uninstalls it and checks again, and puts your PATH back exactly as it was.",
                "安裝測試會真係幫你自己裝每個安裝程式，檢查檔案、PATH、登錄同應用程式清單，解除安裝再檢查一次，PATH 原原本本放返好。");
            Add("Passed", "通過"); Add("Failed", "失敗"); Add("Show", "顯示"); Add("Not built", "未建立");
            Add("Building {0} of {1}", "建立緊第 {0} 個，共 {1} 個"); Add("Building {0} of {1}: {2}", "建立緊第 {0} 個，共 {1} 個：{2}");
            Add("{0} installer built in {1}", "{1} 內建立咗 {0} 個安裝程式"); Add("{0} installers built in {1}", "{1} 內建立咗 {0} 個安裝程式");
            Add("{0} built, {1} did not build", "建立咗 {0} 個，{1} 個建立唔到");
            Add("The compiler's last lines are under each one that did not build, and the whole log is above.", "建立唔到嗰啲下面有編譯器最後幾行，完整記錄喺上面。");
            Add("Stopped. What was built is kept.", "停咗。已經建立嘅會保留。"); Add("The build did not start", "建立冇開始到");
            Add("{0} min {1} s", "{0} 分 {1} 秒"); Add("{0} s", "{0} 秒");
            Add("Install test these installers?", "幫呢啲安裝程式做安裝測試？");
            Add("Each installer is really installed for you only, checked (files, PATH, registry and the Apps list), uninstalled and checked again. Your PATH is put back exactly as it was. Nothing is installed for other users and Windows asks nothing.",
                "每個安裝程式都會真係幫你自己裝，檢查（檔案、PATH、登錄同應用程式清單），解除安裝再檢查。PATH 原原本本放返好。唔會幫其他用戶裝，Windows 乜都唔會問。");
            Add("Install testing…", "做緊安裝測試…"); Add("Install test passed for all {0}", "{0} 個全部通過安裝測試"); Add("Install test: {0} passed, {1} failed", "安裝測試：{0} 個通過，{1} 個失敗");
            Add("Install test stopped.", "安裝測試停咗。"); Add("Wrote {0} scripts.", "寫咗 {0} 個腳本。");
            // convert
            Add("Choose an installer to convert", "揀要轉換嘅安裝程式"); Add("Reading {0}…", "讀緊 {0}…"); Add("{0} is now a project", "{0} 變咗專案");
            Add("This installer can only be read by installing it", "呢個安裝程式要裝咗先讀得到");
            Add("Capture by installing?", "裝嚟擷取？");
            Add("The engine cannot read this installer's files directly. It can install it silently for you only into a throwaway folder, copy what it installed, and uninstall it again. Only do this with an installer you trust.",
                "引擎直接讀唔到呢個安裝程式嘅檔案。可以靜靜雞幫你自己裝去一個即棄資料夾，複製裝咗嘅嘢，再解除安裝。淨係對你信得過嘅安裝程式先好咁做。");
            Add("Capture it", "擷取");
            Add("{0} · {1} files, each checked by SHA-256 against the installer · read by {2}", "{0} · {1} 個檔案，逐個對過安裝程式嘅 SHA-256 · 用 {2} 讀");
            Add("Read", "讀到"); Add("Not carried over", "冇帶過嚟"); Add("Nothing noted.", "冇記低嘢。");
            Add("The full report, with every file and its SHA-256, is saved beside the project as conversion-report.md.", "完整報告連每個檔案同 SHA-256，存咗喺專案旁邊嘅 conversion-report.md。");
            Add("Open the project", "開專案");
        }
    }
}
