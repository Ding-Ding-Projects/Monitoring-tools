using System.Windows;
using System.Windows.Controls;
using MonitoringTools.UI.Search;
using MonitoringTools.UI.WebStudio;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        /// <summary>The Tools page card that opens the web studio.</summary>
        private FrameworkElement ToolsWebStudioCard()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Web studio",
                "Build a web app or site by dragging elements onto a page, set every element's content, layout, style and behaviour, preview it in your browser and deploy it to this computer in one click."));
            var row = new WrapPanel();
            row.Children.Add(Ui.Button("Open the web studio", WebStudioWindow.Open, "Btn.Accent", Icons.Globe));
            sp.Children.Add(row);
            sp.Children.Add(ToolsNote("Projects are kept in the app's data folder. Preview runs on this computer only. Deploying needs Docker, here or on your own server over SSH; appliance images and AWS are listed in the studio with what is still to come."));
            return SearchScope.SetItem(Card(sp), "web studio site builder website page drag drop deploy docker html preview");
        }
    }
}
