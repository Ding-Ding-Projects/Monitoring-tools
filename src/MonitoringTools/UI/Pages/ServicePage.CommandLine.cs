using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        /// <summary>Service page: whether the monitoring-tools command is on PATH, why not, and a way to put it there now.</summary>
        private FrameworkElement CommandLineCard()
        {
            var c = new StackPanel();
            c.Children.Add(CardTitle("Command line", $"Installing puts the {CommandOnPath.CommandName} command on your PATH, so it runs from any new terminal. With no arguments it opens the app; with arguments it waits and gives back the exit code."));
            string text; string brush;
            if (ServiceHost.IsPortableBuild) { text = "This copy runs in place without installing, so it does not change PATH."; brush = "B.TextMute"; }
            else
            {
                var (on, mine, note) = CommandOnPath.Check();
                text = on ? $"On PATH: {CommandOnPath.CommandName} runs from {CommandOnPath.BinDir}."
                    : note != null ? "Not on PATH: " + note
                    : !string.IsNullOrEmpty(CommandOnPath.LastResult) ? "Not on PATH: " + CommandOnPath.LastResult
                    : mine ? "Not on PATH yet: the launcher is there but its folder is not on PATH. It is added again at the next start, or press Put it on PATH."
                    : "Not on PATH yet. It is added at the next start, or press Put it on PATH.";
                brush = on ? "B.Mint" : "B.Amber";
            }
            // As on the board: the state line sits in a tinted panel with an icon; the words always carry the state.
            var t = new TextBlock { Text = text, Style = Ui.Style("T.Body"), Foreground = Ui.Res(brush), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
            AutomationProperties.SetLiveSetting(t, AutomationLiveSetting.Polite);
            var line = new Grid();
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition());
            var icon = new ContentControl { Content = Ui.Icon(brush == "B.Mint" ? Icons.Check : brush == "B.Amber" ? Icons.Shield : Icons.Help, Ui.Res(brush), 18), Margin = new Thickness(0, 1, 10, 0), Focusable = false, VerticalAlignment = VerticalAlignment.Top };
            line.Children.Add(icon);
            Grid.SetColumn(t, 1); line.Children.Add(t);
            var wash = brush == "B.Mint" ? "B.MintWash" : brush == "B.Amber" ? "B.AmberWash" : "B.Sunken";
            c.Children.Add(new Border { Background = Ui.Res(wash), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 10), Child = line });
            if (!ServiceHost.IsPortableBuild && !CommandOnPath.Check().onPath)
            {
                // a button its own size at the start of the line, not a bar across the card
                var put = Ui.Button("Put it on PATH", () => { CommandOnPath.Ensure(); Navigate("service", animate: false); }, "Btn.Accent", Icons.Bolt);
                put.HorizontalAlignment = HorizontalAlignment.Left;
                put.Margin = new Thickness(0, 2, 0, 12);
                c.Children.Add(put);
            }
            var example = Ui.Mono(CommandOnPath.CommandName + " --regex \"error|warn\" app.log", Ui.Res("B.TextMute"), 12);
            example.TextWrapping = TextWrapping.Wrap;
            c.Children.Add(example);
            return c;
        }
    }
}
