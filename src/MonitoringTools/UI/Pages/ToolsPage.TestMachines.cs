using System.Windows;
using System.Windows.Controls;
using MonitoringTools.UI.Search;
using MonitoringTools.UI.TestMachines;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        /// <summary>The Tools page card that opens the test machine manager (design/test-machines, board 1).</summary>
        private FrameworkElement ToolsTestMachinesCard()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Test machines",
                "Throwaway Windows 11 virtual machines that install themselves from Microsoft's evaluation media and keep a clean point. Test an installer on a fresh Windows, build a repository from a clean clone, or host a build runner for a private repository."));
            var chips = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            foreach (var (text, tone) in new[] { ("VMware Workstation or VirtualBox", "plain"), ("Clean point", "plain"), ("This computer is never touched", "mint") })
            { var p = Dialogs.DialogParts.Pill(text, tone); p.Margin = new Thickness(0, 0, 6, 6); chips.Children.Add(p); }
            sp.Children.Add(chips);
            var row = new WrapPanel();
            row.Children.Add(Ui.Button("Open test machines", () => TestMachinesWindow.Open(this), "Btn.Accent", Icons.Monitor));
            sp.Children.Add(row);
            sp.Children.Add(ToolsNote("Uses the test machine tooling installed on this computer (dcc), and says so plainly when it is not there. Creating or running a test machine never signs in, restarts or prompts on this computer."));
            return SearchScope.SetItem(Card(sp), "test machines virtual machine vm throwaway windows 11 vmware virtualbox install test fresh build runner clean point snapshot");
        }
    }
}
