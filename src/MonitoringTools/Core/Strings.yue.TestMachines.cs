using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the test machine manager and its entry points.</summary>
    internal static partial class Strings
    {
        private static void AddTestMachines(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            Add("Test machines", "測試機"); Add("Open test machines", "開測試機");
            Add("Throwaway Windows 11 virtual machines that install themselves from Microsoft's evaluation media and keep a clean point. Test an installer on a fresh Windows, build a repository from a clean clone, or host a build runner for a private repository.",
                "即棄嘅 Windows 11 虛擬機，自己由 Microsoft 試用版媒體裝好，仲留住一個乾淨還原點。喺全新 Windows 試安裝程式、由乾淨嘅複本建立儲存庫，或者幫私人儲存庫行建置執行器。");
            Add("VMware Workstation or VirtualBox", "VMware Workstation 或者 VirtualBox"); Add("Clean point", "乾淨還原點"); Add("This computer is never touched", "呢部電腦一啲都唔會掂");
            Add("Uses the test machine tooling installed on this computer (dcc), and says so plainly when it is not there. Creating or running a test machine never signs in, restarts or prompts on this computer.",
                "用呢部電腦裝咗嘅測試機工具（dcc），冇裝就講清楚。開或者行測試機永遠唔會喺呢部電腦登入、重新開機或者彈提示。");
            Add("Throwaway Windows 11 virtual machines for install tests and fresh builds", "用嚟試安裝同全新建立嘅即棄 Windows 11 虛擬機");
            Add("Machines", "機器"); Add("New machine", "新機器"); Add("Fresh build", "全新建立"); Add("Build runner", "建置執行器"); Add("Always", "永遠");
            Add("Your computer's sign-in, restart and administrator prompts are never touched.", "你部電腦嘅登入、重新開機同管理員提示永遠唔會掂。");
            Add("A typed password or token goes to the tooling once and is never kept.", "打入去嘅密碼或者權杖只會交俾工具一次，永遠唔會留低。");
            Add("Remove takes the full confirmation.", "移除要完整確認。");
            Add("{0} machine", "{0} 部機"); Add("{0} machines", "{0} 部機");
            Add("The test machine tooling is not installed on this computer", "呢部電腦未裝測試機工具");
            Add("Test machines are created and run by the dcc tooling with VMware Workstation, or VirtualBox when VMware is not installed. Install the tooling and run dcc.bat install-cli once to put dcc on your PATH, or point to dcc.bat directly. Monitoring Tools never downloads it or carries a copy.",
                "測試機由 dcc 工具用 VMware Workstation 開同行，冇 VMware 就用 VirtualBox。裝咗工具之後行一次 dcc.bat install-cli 將 dcc 加入 PATH，或者直接指去 dcc.bat。Monitoring Tools 永遠唔會自己下載或者夾帶一份。");
            Add("Choose dcc.bat…", "揀 dcc.bat…"); Add("Choose dcc.bat", "揀 dcc.bat"); Add("Looked for: ", "搵過：");
            Add("That is not the test machine tooling: its src\\dcc.ps1 was not found beside it.", "嗰個唔係測試機工具：旁邊搵唔到 src\\dcc.ps1。");
            Add("This computer's sign-in and power are never touched", "呢部電腦嘅登入同電源一啲都唔會掂");
            Add("Refresh", "重新整理"); Add("New test machine", "新測試機"); Add("Check the evaluation media", "檢查試用版媒體");
            Add("No test machines yet. A new one installs Windows 11 by itself from Microsoft's evaluation media and takes about half an hour.", "未有測試機。新機會自己由 Microsoft 試用版媒體裝 Windows 11，大約半個鐘。");
            Add("Screenshot", "截圖"); Add("Screenshot of the test machine", "測試機截圖"); Add("What the tooling said", "工具講咗乜");
            Add("Running", "行緊"); Add("Off", "關咗"); Add("Address", "地址"); Add("none while off", "關機時冇"); Add("Network", "網絡"); Add("System", "系統");
            Add("Runner", "執行器"); Add("{0} registered", "登記咗 {0} 個");
            Add("Stop", "停"); Add("Start", "開"); Add("Reset", "還原"); Add("Connect", "連線"); Add("Shared folder", "共用資料夾");
            Add("Changed while it is off; bridged falls back to NAT when no address arrives.", "關機時先改得；橋接攞唔到地址就退返 NAT。");
            Add("Working…", "做緊…"); Add("Done.", "完成。"); Add("Screenshot saved: ", "截圖存咗：");
            Add("The screenshot tool did not write a file at the requested path.", "截圖工具冇喺指定路徑寫入檔案。");
            Add("Remove {0} and everything in it?", "移除 {0} 同入面所有嘢？");
            Add("The virtual machine, its disks, its clean point and its saved guest password are deleted. A build runner registered on it is removed from its repository first. The folder shared with this computer is kept.",
                "虛擬機、佢嘅磁碟、乾淨還原點同儲存咗嘅訪客密碼都會刪除。登記喺佢度嘅建置執行器會先由儲存庫移除。同呢部電腦共用嘅資料夾會保留。");
            Add("Remove it", "移除佢"); Add("{0} was removed.", "{0} 移除咗。");
            Add("Checking the evaluation media…", "檢查緊試用版媒體…"); Add("Media {0} from {1}, SHA-256 {2}", "媒體 {0}，來自 {1}，SHA-256 {2}"); Add("The evaluation media is verified.", "試用版媒體核實咗。");
            Add("Working… this window can stay open or be closed; the tooling keeps going.", "做緊…呢個視窗開住或者閂咗都得，工具會繼續。");
            Add("Memory in MB", "記憶體（MB）"); Add("Processors", "處理器"); Add("Disk in GB", "磁碟（GB）"); Add("Guest user", "訪客用戶");
            Add("Letters, digits, dots, dashes and underscores.", "字母、數字、點、橫線同底線。");
            Add("Bridged gets its own address on your network and falls back to NAT when none arrives.", "橋接會喺你網絡攞自己嘅地址，攞唔到就退返 NAT。");
            Add("Guest password", "訪客密碼"); Add("The default, 1234", "預設 1234"); Add("A random one", "隨機一個"); Add("Type one", "自己打一個");
            Add("A password you type goes to the tooling once, on standard input. Monitoring Tools never saves it; the tooling keeps it encrypted for this machine only.", "你打嘅密碼經標準輸入交俾工具一次。Monitoring Tools 永遠唔會存；工具只會為呢部機加密保存。");
            Add("Set up for", "設定俾邊個"); Add("Bare, for first-install tests", "乜都唔裝，試第一次安裝用"); Add("Set up for me", "幫我設定好");
            Add("Set up for me adds developer tools, opens their official sign-in pages at first logon for you to sign in yourself, and opens a shared folder here.", "幫我設定好會加開發工具，第一次登入時開佢哋官方嘅登入頁俾你自己登入，仲會喺度開共用資料夾。");
            Add("Guest tools and a shared folder", "訪客工具同共用資料夾"); Add("Copy and paste, screen size and a folder shared with this computer.", "複製貼上、螢幕大小，同埋同呢部電腦共用嘅資料夾。");
            Add("Create the test machine", "開測試機");
            Add("Use a name of letters, digits, dots, dashes and underscores, up to 40 characters.", "名稱用字母、數字、點、橫線同底線，最多 40 個字。");
            Add("A test machine with that name already exists.", "已經有部測試機叫呢個名。");
            Add("Memory needs at least 2048 MB, one processor and a 64 GB disk.", "記憶體最少 2048 MB、一個處理器同 64 GB 磁碟。");
            Add("Type the guest password, or choose the default or a random one.", "打訪客密碼，或者揀預設或者隨機。");
            Add("{0} is ready at its clean point.", "{0} 喺乾淨還原點準備好。"); Add("{0} is ready at its clean point after {1} minutes, on {2}.", "{0} 用咗 {1} 分鐘喺 {2} 準備好，停喺乾淨還原點。");
            Add("The tooling checks Microsoft's evaluation media by SHA-256, writes an answer file with no password in it, installs Windows unattended, adds the guest tools and takes the clean point. About half an hour; nothing to click.",
                "工具會用 SHA-256 檢查 Microsoft 試用版媒體、寫一個冇密碼嘅應答檔、自動裝 Windows、加訪客工具再整乾淨還原點。大約半個鐘，乜都唔使㩒。");
            Add("A throwaway Windows 11 machine that installs itself and keeps a clean point to come back to.", "一部即棄 Windows 11 機，自己裝好，留住乾淨還原點隨時返去。");
            Add("Test machine", "測試機"); Add("It is reset to its clean point first, so the test is a first install on a fresh Windows.", "會先還原到乾淨還原點，所以測試係喺全新 Windows 第一次安裝。");
            Add("Installer", "安裝程式"); Add("Choose the installer", "揀安裝程式"); Add("Browse for the installer", "瀏覽揀安裝程式");
            Add("Wait in seconds", "等幾多秒"); Add("Evidence folder", "證據資料夾"); Add("For example /VERYSILENT for Inno Setup.", "例如 Inno Setup 用 /VERYSILENT。");
            Add("Run the install test", "做安裝測試"); Add("Create a test machine first.", "先開一部測試機。"); Add("Choose an installer that exists.", "揀一個存在嘅安裝程式。"); Add("Installed.", "裝好。");
            Add("Install test on a fresh {0}: {1}. {2} new folders; the receipt and a screenshot of the guest are in the evidence folder.", "喺全新 {0} 做安裝測試：{1}。{2} 個新資料夾；收據同訪客截圖喺證據資料夾。");
            Add("Run an installer on a fresh copy of Windows and keep the receipt.", "喺一份全新 Windows 行安裝程式，留低收據。");
            Add("Repository", "儲存庫"); Add("Commit or branch", "提交或者分支"); Add("Empty builds the default branch.", "留空就建立預設分支。"); Add("Run with /s, silent.", "用 /s 靜靜雞行。");
            Add("Build on a fresh machine", "喺全新機建立"); Add("Write the repository as owner/name.", "儲存庫要寫成 owner/name。"); Add("Choose at least one entry point.", "最少揀一個入口。"); Add("Built.", "建立好。");
            Add("Fresh build of {0} at {1}: {2}, in {3} minutes. Receipts are in the evidence folder.", "{0} 喺 {1} 嘅全新建立：{2}，用咗 {3} 分鐘。收據喺證據資料夾。");
            Add("Clone a repository on a machine reset to its clean point, with no tools preinstalled, and run its build entry points.", "喺還原到乾淨還原點、冇預裝工具嘅機度複製儲存庫，再行佢嘅建立入口。");
            Add("Private repositories only. A build runner on a test machine serves private repositories, never a public one. The registration token is pasted once, handed to the tooling on standard input and never saved or shown again.",
                "淨係私人儲存庫。測試機上嘅建置執行器只服務私人儲存庫，永遠唔會服務公開嘅。登記權杖只貼一次，經標準輸入交俾工具，永遠唔會存或者再顯示。");
            Add("Labels", "標籤"); Add("Comma separated; optional.", "用逗號分隔；可以唔填。"); Add("Registration token", "登記權杖");
            Add("From the repository's settings, under Actions and Runners.", "喺儲存庫設定嘅 Actions 同 Runners 度攞。");
            Add("Register the runner", "登記執行器"); Add("Paste the registration token.", "貼上登記權杖。"); Add("The runner on {0} serves {1}.", "{0} 上嘅執行器而家服務 {1}。");
            Add("Remove the runner", "移除執行器"); Add("Choose the machine and write the repository as owner/name.", "揀部機，儲存庫寫成 owner/name。"); Add("The runner on {0} was removed from {1}.", "{0} 上嘅執行器已經由 {1} 移除。");
            Add("Register a self-hosted build runner on a test machine for one private repository.", "喺測試機幫一個私人儲存庫登記自架建置執行器。");
            Add("owner/name of a private repository", "私人儲存庫嘅 owner/name"); Add("owner/name", "owner/name");
        }
    }
}
