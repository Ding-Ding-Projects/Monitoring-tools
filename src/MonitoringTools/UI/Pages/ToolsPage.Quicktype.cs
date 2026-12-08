using System.Windows;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.UI.Search;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        /// <summary>The Tools page card that opens quicktype Studio (design/quicktype, board 1).</summary>
        private FrameworkElement ToolsQuicktypeCard()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("quicktype Studio",
                "quicktype Studio turns JSON, JSON Schema and GraphQL into typed models with serializers in 27 languages, live as you type, and edits JSON in tree, code, split and table views."));
            var chips = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            foreach (var (text, tone) in new[] { ("27 languages", "plain"), ("JSON editor", "plain"), ("Nothing is sent", "mint") })
            { var p = Dialogs.DialogParts.Pill(text, tone); p.Margin = new Thickness(0, 0, 6, 6); chips.Children.Add(p); }
            sp.Children.Add(chips);
            var row = new WrapPanel();
            var open = Ui.Button("Open quicktype Studio", () => QuicktypeWindow.Open(this), "Btn.Accent", Icons.Code);
            open.IsEnabled = QuicktypeBundle.HasBundle;
            row.Children.Add(open);
            sp.Children.Add(row);
            sp.Children.Add(ToolsNote(QuicktypeBundle.HasBundle
                ? "The reference quicktype Studio, built from a pinned version and hosted in its own window. It is served from inside the app and every other request is refused, so pasted data never leaves this computer. Drop a JSON file on the JSON editor to open it."
                : "This build has no studio inside. Builds made on a computer without the studio step leave it out; release builds always include it."));
            return SearchScope.SetItem(Card(sp), "quicktype type generator json schema graphql typescript types models serializers json editor tree code table");
        }
    }
}
