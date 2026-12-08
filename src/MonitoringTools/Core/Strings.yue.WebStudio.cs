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
            // public IP history (Network)
            Add("Every change of address is saved as a commit in this folder.", "每次地址有變都會喺呢個資料夾存做一個 commit。");
            Add("Git remote to push it to (optional)", "推送去嘅 Git 遠端（可以唔填）");
            // drawing keys (Tools)
            Add("Pens", "筆"); Add("Tools", "工具"); Add("While drawing", "畫緊嘅時候");
            Add("Pencil", "鉛筆"); Add("Pen", "鋼筆"); Add("Fineliner", "針筆"); Add("Marker", "麥克筆"); Add("Highlighter", "螢光筆"); Add("Brush", "毛筆"); Add("Fountain pen", "墨水筆");
            Add("Eraser", "擦膠"); Add("Select", "選取"); Add("Line", "直線"); Add("Arrow", "箭嘴"); Add("Rectangle", "長方形"); Add("Ellipse", "橢圓"); Add("Text", "文字");
            Add("Colour palette", "色板"); Add("Size sliders", "大小滑桿");
            Add("Undo", "復原"); Add("Redo", "重做"); Add("Save a PNG", "儲存 PNG"); Add("Minimise", "最小化"); Add("Hold to keep a stroke to eight directions", "按住就將筆劃鎖喺八個方向");
            Add("Projects are kept in the app's data folder. Preview runs on this computer only. Deploying needs Docker: here, on your own server over SSH, as a boot-tested appliance image, or on AWS with the AWS command line.",
                "專案放喺程式嘅資料夾。預覽淨係喺呢部電腦行。部署要 Docker：喺呢度、經 SSH 喺你自己嘅伺服器、做成試過開機嘅映像，或者用 AWS 指令列擺上 AWS 都得。");
            Add("Build a web app or site by dragging elements onto a page, set every element's content, layout, style and behaviour, preview it in your browser and deploy it in one click.",
                "將元件拖落頁面就砌到網站或者網頁程式，逐個元件設定內容、版面、樣式同動作，喺瀏覽器預覽，一㩒就部署。");
            Add("Build a site by drag and drop and deploy it in one click", "拖放砌網站，一㩒部署");
            Add("Draw, build and publish", "繪畫、砌嘢同發佈");
            Add("Annotate pictures, build and deploy a site, turn JSON into types, write Base64 beside a file, publish a folder to GitHub and choose which editor opens your files. Each control says what it does and what it starts as.",
                "為圖片加註解、砌網站同部署、將 JSON 變型別、喺檔案旁邊寫 Base64、將資料夾發佈到 GitHub，以及揀邊個編輯器開啟你嘅檔案。每個控制項都會講明作用同預設值。");
            Add("Open in a new tab", "喺新分頁開啟");
            // quicktype Studio
            Add("quicktype Studio", "quicktype Studio"); Add("Open quicktype Studio", "開 quicktype Studio");
            Add("quicktype Studio turns JSON, JSON Schema and GraphQL into typed models with serializers in 27 languages, live as you type, and edits JSON in tree, code, split and table views.",
                "quicktype Studio 將 JSON、JSON Schema 同 GraphQL 即打即變成 27 種語言嘅型別同序列化程式碼，仲可以用樹狀、程式碼、分割同表格檢視改 JSON。");
            Add("27 languages", "27 種語言"); Add("JSON editor", "JSON 編輯器"); Add("Nothing is sent", "乜都唔會傳出去");
            Add("The reference quicktype Studio, built from a pinned version and hosted in its own window. It is served from inside the app and every other request is refused, so pasted data never leaves this computer. Drop a JSON file on the JSON editor to open it.",
                "參考版 quicktype Studio，用固定版本建立，喺自己個視窗度行。檔案由程式入面提供，其他請求一律拒絕，所以貼入去嘅資料永遠唔會離開呢部電腦。將 JSON 檔拖落 JSON 編輯器就打得開。");
            Add("This build has no studio inside. Builds made on a computer without the studio step leave it out; release builds always include it.",
                "呢個版本冇包 studio。喺冇 studio 步驟嘅電腦整嘅版本會漏咗佢；正式發佈版一定有。");
            Add("Types from JSON, JSON Schema and GraphQL in 27 languages, and a JSON editor", "由 JSON、JSON Schema 同 GraphQL 整 27 種語言嘅型別，加一個 JSON 編輯器");
            Add("Offline · nothing leaves this computer", "離線 · 乜都唔會離開呢部電腦");
            Add("This build has no studio inside", "呢個版本冇包 studio");
            Add("Builds made on a computer without the studio step leave it out. Release builds always include it.", "喺冇 studio 步驟嘅電腦整嘅版本會漏咗佢。正式發佈版一定有。");
            Add("WebView2 is not installed", "未裝 WebView2");
            Add("The studio runs in Microsoft's WebView2, which comes with Windows 11 and most Windows 10 updates. Install the WebView2 Runtime from Microsoft, then open it again.",
                "Studio 靠 Microsoft 嘅 WebView2 行，Windows 11 同大部分 Windows 10 更新都有附。由 Microsoft 裝 WebView2 Runtime，再開過就得。");
            Add("Get WebView2", "攞 WebView2"); Add("The studio could not be prepared", "Studio 準備唔到"); Add("The studio could not start", "Studio 開唔到");
            // appliance image
            Add("Image files to write", "要寫嘅映像檔"); Add("Raw disk image (.img)", "原始磁碟映像（.img）");
            Add("Write it to a USB stick or a disk. Boots on UEFI and BIOS.", "寫入 USB 手指或者磁碟。UEFI 同 BIOS 都開到機。");
            Add("Hyper-V (.vhdx)", "Hyper-V（.vhdx）"); Add("A Generation 2 virtual machine with Secure Boot off.", "第 2 代虛擬機，熄咗安全開機。");
            Add("Proxmox and QEMU (.qcow2)", "Proxmox 同 QEMU（.qcow2）"); Add("Import it as a virtual disk.", "當虛擬磁碟匯入。");
            Add("Device name", "裝置名"); Add("On your network and in Tailscale.", "喺你嘅網絡同 Tailscale 入面用嘅名。");
            Add("Sign-in page port", "登入頁埠"); Add("Never the site's own port {0}.", "唔可以用網站自己嘅埠 {0}。");
            Add("Disk size", "磁碟大小"); Add("Room for the system, the images and the site's data.", "夠放系統、映像同網站資料。");
            Add("No password, key or token goes into the image. Tailscale joins your network only when someone signs in on the sign-in page, in Tailscale's own browser page.",
                "映像入面唔會放任何密碼、鎖匙或者權杖。要有人喺登入頁、喺 Tailscale 自己嘅瀏覽器頁面登入，Tailscale 先會加入你嘅網絡。");
            Add("Booted and answered · version {0}", "開到機兼有回應 · 第 {0} 版"); Add("Open the folder", "打開資料夾"); Add("Copy the checksums", "複製校驗碼"); Add("Checksums copied.", "校驗碼複製咗。");
            Add("How to boot it", "點樣開機");
            Add("USB stick: write the .img with balenaEtcher or Rufus, then boot the PC from it.", "USB 手指：用 balenaEtcher 或者 Rufus 寫入 .img，再由佢開機。");
            Add("Hyper-V: a Generation 2 virtual machine with the .vhdx as its disk and Secure Boot off.", "Hyper-V：開一部第 2 代虛擬機，用 .vhdx 做磁碟，熄咗安全開機。");
            Add("Proxmox: import the .qcow2 with qm importdisk and set it as the boot disk.", "Proxmox：用 qm importdisk 匯入 .qcow2，再設做開機磁碟。");
            Add("Its console shows its address. Open port {0} for the site and port {1} to join your private network.", "佢個主控台會顯示地址。開 {0} 埠睇網站，開 {1} 埠加入你嘅私人網絡。");
            Add("Build the site image", "建立網站映像"); Add("Save the three images", "儲存三個映像"); Add("Assemble the system", "組裝系統"); Add("Write the image files", "寫入映像檔"); Add("Test boot and check health", "試開機同檢查狀態");
            Add("A small bootable system that starts straight into the site, with Tailscale and its private network sign-in page on their own port. Raw, VHDX and QCOW2 images, each boot-tested before it is handed over.",
                "一個細細嘅開機系統，一開機就行網站，旁邊有 Tailscale 同佢自己埠嘅私人網絡登入頁。原始、VHDX 同 QCOW2 映像，每個交出嚟之前都試過開機。");
            Add("The device name uses lower-case letters, digits and dashes, and starts and ends with a letter or digit.", "裝置名只可以用細楷字母、數字同橫線，頭尾要係字母或者數字。");
            Add("The sign-in page port is a number from 1 to 65535.", "登入頁埠係 1 至 65535 之間嘅數字。"); Add("The disk size is from 2 GB to 64 GB.", "磁碟大小係 2 GB 至 64 GB。"); Add("Choose at least one image format.", "最少揀一種映像格式。");
            // deploy to AWS
            Add("Confirm the account", "確認帳戶"); Add("Cost and reach", "收費同對外範圍"); Add("Manage", "管理"); Add("current step", "而家呢步"); Add("done", "完成");
            Add("THE PLAN", "計劃"); Add("ALWAYS", "一定");
            Add("No key or password is typed here, logged or saved.", "呢度唔會輸入、記錄或者儲存任何鎖匙同密碼。"); Add("Internal unless you choose internet-facing.", "除非你揀對外，否則淨係內部。");
            Add("The link is shown only after it answers.", "有回應先會顯示連結。"); Add("Only resources it created, tagged and recorded.", "淨係處理自己建立、標記同記錄咗嘅資源。");
            Add("Sign in with the AWS command line", "用 AWS 指令列登入");
            Add("The AWS command line opens AWS's own sign-in page in your browser. Your password and code are typed only there.", "AWS 指令列會喺瀏覽器打開 AWS 自己嘅登入頁。密碼同驗證碼淨係喺嗰度輸入。");
            Add("Looking for the AWS command line on this computer…", "喺呢部電腦搵緊 AWS 指令列…"); Add("The AWS command line was not found. Install it, then come back to this step.", "搵唔到 AWS 指令列。裝好之後返嚟呢一步。");
            Add("Install the AWS command line", "安裝 AWS 指令列"); Add("AWS CLI {0} found on this computer.", "呢部電腦有 AWS CLI {0}。");
            Add("Finish signing in on AWS's page", "喺 AWS 頁面完成登入"); Add("If AWS asks for a code, it should match:", "如果 AWS 要驗證碼，應該同呢個一樣：");
            Add("Profiles", "設定檔"); Add("No profile yet. Set one up; the AWS command line asks for your sign-in address and opens AWS's page.", "未有設定檔。整一個；AWS 指令列會問你登入地址，再打開 AWS 頁面。");
            Add("single sign-on", "單一登入"); Add("saved credentials", "已儲存憑證"); Add("chosen", "揀咗");
            Add("Sign in in the browser", "喺瀏覽器登入"); Add("Already signed in: check", "已經登入：檢查"); Add("Set up a profile", "整一個設定檔");
            Add("The sign-in stays in the AWS command line's own cache. This app never reads, copies or logs it, and Sign out clears it.", "登入資料留喺 AWS 指令列自己嘅快取。呢個程式唔會讀、複製或者記錄，按登出就會清走。");
            Add("Sign-in did not finish:", "登入未完成：");
            Add("Is this the right account?", "係咪呢個帳戶？"); Add("Checked just now with a real identity call. Nothing has been created.", "啱啱用真嘅身分查詢檢查過。乜都未建立。");
            Add("Asking AWS who is signed in…", "問緊 AWS 邊個登入咗…"); Add("Not signed in.", "未登入。"); Add("Back to sign in", "返去登入");
            Add("Account", "帳戶"); Add("Signed in as", "登入身分"); Add("Profile", "設定檔"); Add("Region", "區域"); Add("Yes, use this account", "係，用呢個帳戶"); Add("Sign out", "登出");
            Add("What it creates and who can reach it", "會建立乜，邊個連得到");
            Add("The site's container runs on Fargate behind an Application Load Balancer in the default network of {0}.", "網站容器喺 {0} 嘅預設網絡，用 Fargate 行，前面有 Application Load Balancer。");
            Add("Billed to account {0} while it runs", "行緊嘅時候向帳戶 {0} 收費");
            Add("Application Load Balancer", "Application Load Balancer（負載平衡器）"); Add("Fargate task (0.25 vCPU, 0.5 GB)", "Fargate 工作（0.25 vCPU，0.5 GB）"); Add("Container registry storage", "容器登錄庫儲存"); Add("Log group (7 day retention)", "記錄群組（保留 7 日）");
            Add("Who can reach it", "邊個連得到"); Add("Internal only", "淨係內部"); Add("Internet-facing", "對外");
            Add("Anyone on the internet can open it. Choose this only on purpose; the site's own sign-in, if it has one, stays on.", "互聯網上邊個都打開得。要特登先揀；網站本身有登入嘅話會保留。");
            Add("Reachable inside your AWS network, through a VPN or Tailscale. The default.", "喺你嘅 AWS 網絡入面先連得到，可以經 VPN 或者 Tailscale。預設。");
            Add("I understand these resources are created in my account and cost money until I remove them.", "我明白呢啲資源會喺我嘅帳戶建立，移除之前會收費。");
            Add("Nothing is created until this is on and you press Create and deploy.", "開咗呢個再按「建立並部署」之前，乜都唔會建立。"); Add("Back", "返回");
            Add("Deploying", "部署緊"); Add("Live and answering", "上線兼有回應");
            Add("Every resource is tagged {0} = {1} and recorded, so it can be updated or removed later.", "每個資源都標記咗 {0} = {1} 同記錄低，之後可以更新或者移除。");
            Add("Push the image to the container registry", "推送映像去容器登錄庫"); Add("Create the security groups", "建立安全群組"); Add("Create the load balancer and target group", "建立負載平衡器同目標群組");
            Add("Create the Fargate service", "建立 Fargate 服務"); Add("Wait for healthy targets", "等目標變健康"); Add("The link answered", "連結有回應");
            Add("Save the build workflow…", "儲存建置流程…"); Add("Check the link again", "再檢查連結"); Add("Manage what was created", "管理已建立嘅嘢");
            Add("Save the build workflow into the site's repository", "將建置流程存入網站嘅儲存庫");
            Add("Created by this app", "呢個程式建立嘅"); Add("Only what this app created and tagged. Resources it did not create are never shown, changed or removed.", "淨係呢個程式建立同標記咗嘅。唔係佢建立嘅資源一律唔顯示、唔改、唔刪。");
            Add("Nothing created yet.", "未建立任何嘢。");
            Add("registry", "登錄庫"); Add("security group (load balancer)", "安全群組（負載平衡器）"); Add("security group (tasks)", "安全群組（工作）"); Add("load balancer", "負載平衡器"); Add("target group", "目標群組");
            Add("listener", "監聽器"); Add("log group", "記錄群組"); Add("task execution role", "工作執行角色"); Add("cluster", "叢集"); Add("Fargate service", "Fargate 服務");
            Add("Also remove the container image repository", "連容器映像儲存庫都移除"); Add("Off by default: the images stay, so a later deploy is quick.", "預設關閉：映像會留低，之後部署快啲。");
            Add("Update to version {0}", "更新到第 {0} 版"); Add("Remove all of these…", "全部移除…"); Add("Remove these AWS resources?", "移除呢啲 AWS 資源？"); Add("Remove them", "移除");
            Add("Start the AWS wizard", "開始 AWS 精靈"); Add("AWS command line not found", "搵唔到 AWS 指令列");
            Add("Pushes to a container registry, runs on Fargate behind a load balancer and hands back the link once it answers. A guided wizard signs in with the AWS command line and confirms the account first.",
                "推送去容器登錄庫，喺負載平衡器後面用 Fargate 行，有回應先交返連結。引導精靈會先用 AWS 指令列登入同確認帳戶。");
            Add("The AWS command line was not found. Install it (winget install Amazon.AWSCLI), then try again.", "搵唔到 AWS 指令列。裝好佢（winget install Amazon.AWSCLI）再試。");
            // AWS appliance image
            Add("Imports the boot-tested appliance image as a machine image and starts an instance whose security group opens only the site's port. The same guided wizard signs in and confirms the account first.",
                "將試過開機嘅開機映像匯入做機器映像，再開一部實例，安全群組淨係開網站嘅埠。同一個引導精靈會先登入同確認帳戶。");
            Add("Build the appliance image first (Appliance image, with the raw format), then come back.", "先建立開機映像（開機映像，揀原始格式），再返嚟。"); Add("Needs an appliance image", "要先有開機映像");
            Add("Upload the appliance image to temporary storage", "上載開機映像去臨時儲存"); Add("Import it as a machine image", "匯入做機器映像");
            Add("Create the security group (the site's port only)", "建立安全群組（淨係網站嘅埠）"); Add("Launch the instance", "啟動實例"); Add("Wait for boot and health", "等開機同健康檢查");
            Add("The appliance image becomes a machine image and an instance starts from it in the default network of {0}. Its security group opens only the site's port {1}.",
                "開機映像會變成機器映像，喺 {0} 嘅預設網絡由佢開一部實例。安全群組淨係開網站嘅 {1} 埠。");
            Add("Temporary storage {0} holds the image while it is imported. It is listed under Manage and removed only when you confirm.", "匯入期間映像放喺臨時儲存 {0}。佢會列喺「管理」，你確認先會移除。");
            Add("instance", "實例"); Add("machine image", "機器映像"); Add("snapshot", "快照"); Add("security group (instance)", "安全群組（實例）"); Add("image import role", "映像匯入角色"); Add("import storage", "匯入儲存");
            Add("EBS volume for the system", "系統用嘅 EBS 磁碟區"); Add("Machine image snapshot", "機器映像快照"); Add("Temporary storage while the image is imported, removed when you confirm", "匯入映像期間嘅臨時儲存，你確認先移除");
            // hosting machines over SSH
            Add("Add a hosting machine", "加一部託管機"); Add("Hosting machine", "託管機"); Add("Saved hosting machines", "儲存咗嘅託管機"); Add("The hosting machine", "託管機");
            Add("Name", "名"); Add("Address", "地址"); Add("User", "用戶"); Add("SSH port", "SSH 埠"); Add("Folder on the server", "伺服器上面嘅資料夾");
            Add("How it shows in the Deploy panel.", "喺部署面板顯示嘅名。"); Add("Host name or IP address on your network.", "喺你網絡上嘅主機名或者 IP 地址。");
            Add("Needs to run docker without a password.", "要唔使密碼都行到 docker。"); Add("Each site gets its own folder inside it; nothing else is touched.", "每個網站喺入面有自己嘅資料夾；其他嘢一律唔掂。");
            Add("Sign in with", "用乜登入"); Add("Use another key file…", "用另一個鎖匙檔…"); Add("Use the SSH agent", "用 SSH 代理");
            Add("Your SSH key and agent. No password is asked for or stored.", "用你嘅 SSH 鎖匙同代理。唔會問密碼，亦唔會儲密碼。");
            Add("The key file {0} and no other. No password is asked for or stored.", "淨係用鎖匙檔 {0}。唔會問密碼，亦唔會儲密碼。");
            Add("Choose the private key to sign in with", "揀登入用嘅私人鎖匙");
            Add("Check the connection", "檢查連線"); Add("Read-only checks. Nothing is copied or started yet.", "淨係讀嘅檢查。未會複製或者啟動任何嘢。");
            Add("Connection checks", "連線檢查");
            Add("Give the machine a name.", "幫部機改個名。"); Add("Type a host name or IP address, such as nas-01.local or 192.168.1.20.", "輸入主機名或者 IP 地址，例如 nas-01.local 或者 192.168.1.20。");
            Add("Type the user name to sign in as, such as deploy.", "輸入登入用嘅用戶名，例如 deploy。"); Add("The SSH port is a number from 1 to 65535.", "SSH 埠係 1 至 65535 之間嘅數字。");
            Add("The folder starts with ~/ or / and uses letters, digits, dots, dashes, underscores and slashes.", "資料夾要以 ~/ 或者 / 開頭，只可以用字母、數字、點、橫線、底線同斜線。");
            Add("Reach the server", "連到伺服器"); Add("Host key", "主機鎖匙"); Add("Sign in", "登入"); Add("Docker with Compose", "Docker 同 Compose"); Add("Folder is writable", "資料夾寫得入");
            Add("Reach {0} on port {1}", "經 {1} 埠連到 {0}"); Add("Sign in as {0}", "以 {0} 登入"); Add("the server", "伺服器");
            Add("A connection from this computer to the SSH port.", "由呢部電腦連去 SSH 埠。"); Add("Compared with the key you approved.", "同你批准過嘅鎖匙對比。");
            Add("With your key, in batch mode so it never prompts.", "用你嘅鎖匙，用批次模式，所以永遠唔會彈出嚟問。");
            Add("docker info and docker compose version on the server.", "喺伺服器行 docker info 同 docker compose version。"); Add("The folder is created if needed and must be writable.", "有需要就開資料夾，而且一定要寫得入。");
            Add("passed", "通過"); Add("failed", "失敗"); Add("needs your approval", "要你批准"); Add("running", "行緊"); Add("waiting", "等緊");
            Add("First contact: compare the fingerprint, then approve it.", "第一次連線：先對清楚指紋，再批准。");
            Add("The host key changed since it was approved. Nothing was sent and nothing ran.", "主機鎖匙同批准嗰陣唔同咗。乜都冇傳送，乜都冇行。");
            Add("signed in", "登入咗"); Add("Cancelled.", "取消咗。");
            Add("Fill in the address, then check the connection", "填好地址，再檢查連線");
            Add("Five read-only checks run in order. The host key is shown for approval before anything signs in.", "五項淨係讀嘅檢查會順序行。登入之前會先顯示主機鎖匙俾你批准。");
            Add("First contact with {0}: is this its key?", "第一次連去 {0}：呢條係咪佢嘅鎖匙？");
            Add("The server sent this host key. Approve it only if it matches what the server itself shows. After approval the key is remembered, and any later change stops every deploy.",
                "伺服器傳咗呢條主機鎖匙過嚟。要同伺服器自己顯示嘅一模一樣先好批准。批准之後會記住，之後一有改變，所有部署都會停。");
            Add("Sent now", "而家傳嚟");
            Add("Run it on the server, or read it from the server's own screen, and compare every character.", "喺伺服器行呢句，或者睇伺服器自己個畫面，逐個字對清楚。");
            Add("It matches: approve and remember", "一樣：批准並記住"); Add("Approved {0}.", "批准咗 {0}。"); Add("Not approved. Nothing signed in.", "冇批准。乜都冇登入。");
            Add("The host key changed since you approved it", "主機鎖匙同你批准嗰陣唔同咗");
            Add("Nothing was sent and nothing ran. This happens after a reinstall, and also when something is pretending to be the server.", "乜都冇傳送，乜都冇行。重裝之後會咁，有嘢扮緊伺服器都會咁。");
            Add("Approved {0}", "{0} 批准"); Add("Approved", "批准咗"); Add("approved", "批准咗"); Add("Forget the old key…", "忘記舊鎖匙…");
            Add("Forgetting it asks for confirmation, then the new key has to be approved like a first contact.", "忘記之前會問你確認，之後新鎖匙要好似第一次連線咁再批准。");
            Add("{0} is ready to host sites", "{0} 準備好託管網站");
            Add("Key approved, signed in as {0}, Docker {1} with Compose {2}, and {3} is writable.", "鎖匙批准咗，以 {0} 登入咗，Docker {1} 同 Compose {2}，而且 {3} 寫得入。");
            Add("Save hosting machine", "儲存託管機"); Add("Check again", "再檢查"); Add("Docker is not ready on {0}", "{0} 上面嘅 Docker 未準備好"); Add("The check stopped", "檢查停咗");
            Add("Install Docker Engine with the Compose plugin on the server and let this user run it, then check again.", "喺伺服器裝 Docker Engine 同 Compose 插件，俾呢個用戶用得，然後再檢查。");
            Add("Save without checking", "唔檢查住儲存"); Add("Copy", "複製"); Add("Copied.", "複製咗。");
            Add("Forget the approved host key?", "忘記批准咗嘅主機鎖匙？"); Add("Forget the key", "忘記鎖匙");
            Add("Deploys to {0} stop until a new key is compared and approved. Do this only if you know the server was reinstalled or its keys were replaced.",
                "部署去 {0} 會停，直至新鎖匙對過同批准咗。確定伺服器重裝過或者換過鎖匙先好咁做。");
            Add("The old key is forgotten. Check the connection to compare the new one.", "舊鎖匙忘記咗。檢查連線嚟對比新嗰條。");
            Add("Saved {0}.", "儲存咗 {0}。"); Add("None yet.", "暫時未有。"); Add("Key not approved", "鎖匙未批准"); Add("Not ready", "未準備好");
            Add("Passed all five checks last time. Check again before relying on it.", "上次五項檢查全部通過。用之前再檢查一次。");
            Add("Needs a hosting machine", "要一部託管機"); Add("Check or edit {0}", "檢查或者修改 {0}");
            Add("Copies the site to your own server and starts it there with Docker Compose. The host key is checked before anything runs.", "將網站複製去你自己嘅伺服器，喺嗰度用 Docker Compose 啟動。行任何嘢之前會先檢查主機鎖匙。");
            Add("Add a hosting machine first, then pass its five checks.", "先加一部託管機，再通過佢嘅五項檢查。"); Add("Choose a hosting machine that passed its five checks.", "揀一部通過咗五項檢查嘅託管機。");
            Add("Add a hosting machine: address, user, port and folder", "加一部託管機：地址、用戶、埠同資料夾"); Add("Approve its host key by fingerprint", "用指紋批准佢嘅主機鎖匙");
            Add("Pass five read-only checks", "通過五項淨係讀嘅檢查"); Add("Then deploy in one click", "之後一㩒就部署");
            Add("Check the server", "檢查伺服器"); Add("Copy to the server", "複製去伺服器"); Add("Build and start it", "建立並啟動");
            Add("Export the site", "匯出網站"); Add("Build the image", "建立映像"); Add("Start it", "啟動"); Add("Check health", "檢查狀態"); Add("Live", "上線");
        }
    }
}
