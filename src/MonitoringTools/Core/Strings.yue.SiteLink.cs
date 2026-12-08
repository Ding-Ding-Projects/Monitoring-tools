using System.Collections.Generic;

namespace MonitoringTools.Core
{
    /// <summary>Hong Kong Cantonese for the project site's "Open in Monitoring Tools" hand-off to the web studio.</summary>
    internal static partial class Strings
    {
        private static void AddSiteLink(Dictionary<string, string> t)
        {
            void Add(string en, string yue) => t.TryAdd(en, yue);
            Add("The project site asked to open a project, but there is no site.project.json from the last 15 minutes in your Downloads folder. Choose Import a project file… in the Projects menu to pick it.",
                "項目網站叫個程式打開一個專案，但係你嘅下載資料夾入面冇最近 15 分鐘嘅 site.project.json。喺專案選單揀「匯入專案檔…」自己揀返佢啦。");
            Add("less than a minute ago", "唔夠一分鐘之前");
            Add("{0} minutes ago", "{0} 分鐘之前");
            Add("Import the project from the project site?", "匯入項目網站嘅專案？");
            Add("{0} was saved in your Downloads folder {1}. It opens as a new project; nothing you already have is replaced.",
                "{0} 喺 {1} 存咗入你嘅下載資料夾。佢會開做一個新專案，你原有嘅嘢一樣都唔會被取代。");
            Add("Import", "匯入");
        }
    }
}
