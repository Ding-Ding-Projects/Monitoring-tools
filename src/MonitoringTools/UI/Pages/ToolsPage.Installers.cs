using System.Windows;
using System.Windows.Controls;
using MonitoringTools.UI.Installers;
using MonitoringTools.UI.Search;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        /// <summary>The Tools page card that opens the installer builder (design/installer-builder, board 1).</summary>
        private FrameworkElement ToolsInstallerCard()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Installer builder",
                "Build real installers from one project: Inno Setup, NSIS, WiX MSI, Squirrel.Windows, a 7-Zip self-extractor and a portable zip. Convert an installer you already have, and prove each one by installing it."));
            var chips = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            foreach (var (text, tone) in new[] { ("6 installer formats", "plain"), ("Install test", "plain"), ("Unsigned or signed", "plain"), ("No administrator rights", "mint") })
            { var p = Dialogs.DialogParts.Pill(text, tone); p.Margin = new Thickness(0, 0, 6, 6); chips.Children.Add(p); }
            sp.Children.Add(chips);
            var row = new WrapPanel();
            row.Children.Add(Ui.Button("Open the installer builder", () => InstallerBuilderWindow.Open(this), "Btn.Accent", Icons.Box));
            sp.Children.Add(row);
            sp.Children.Add(ToolsNote("Uses the Installer Studio installed on this computer, and says so plainly when it is not there. Monitoring Tools never downloads it or carries a copy."));
            return SearchScope.SetItem(Card(sp), "installer builder setup exe msi inno nsis wix squirrel 7-zip self-extractor portable zip convert installer install test package");
        }
    }
}
