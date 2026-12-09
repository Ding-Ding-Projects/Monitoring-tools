using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MonitoringTools.Core;
using static MonitoringTools.UI.Tabs.TabText;

namespace MonitoringTools.UI
{
    /// <summary>Section tabs inside a sub-page, and the empty and error states the redesigned pages share (design/redesign-pages-a).</summary>
    public partial class ControlCentreWindow
    {
        /// <summary>Tag on the section tab bar, so the page search can sit after it and tests can find it.</summary>
        internal const string SectionTabsTag = "section-tabs";

        private readonly Dictionary<string, string> _subSection = new Dictionary<string, string>();

        /// <summary>The section that is open on a sub-page, or null when none was chosen yet.</summary>
        internal string SectionOf(string subKey) => _subSection.TryGetValue(subKey, out var v) ? v : null;

        /// <summary>Chooses the section a sub-page opens on, without navigating.</summary>
        internal void ChooseSection(string subKey, string id) => _subSection[subKey] = id;

        /// <summary>The ids of the section tabs on the page that is showing, in order. Empty when the page has no section tabs.</summary>
        internal IReadOnlyList<string> SectionTabIdsForTest()
        {
            var bar = SelfTest.Descend<StackPanel>(Page.Content as DependencyObject).FirstOrDefault(p => (p.Tag as string) == SectionTabsTag);
            if (bar == null) return Array.Empty<string>();
            return bar.Children.OfType<Button>().Select(b => b.Tag as string).ToList();
        }

        /// <summary>Opens a section of a sub-page, navigating there first when the sub-page is not showing.</summary>
        internal void NavigateSection(string subKey, string sectionId)
        {
            ChooseSection(subKey, sectionId);
            if (_subKey == subKey && _current == Rail.NavMap.Find(subKey)?.PageId) Navigate(_current, animate: false);
            else NavigateSub(subKey);
        }

        /// <summary>
        /// Adds the section tab bar under the page header and returns the id of the section to draw. The section last chosen on
        /// this sub-page is remembered; a section that no longer exists falls back to the first.
        /// </summary>
        private string AddSectionTabs(StackPanel root, string subKey, params (string Id, string Label)[] sections)
        {
            var cur = _subSection.TryGetValue(subKey, out var v) && sections.Any(s => s.Id == v) ? v : sections[0].Id;
            _subSection[subKey] = cur;
            var bar = new StackPanel { Orientation = Orientation.Horizontal, Tag = SectionTabsTag };
            AutomationProperties.SetName(bar, T("Sections"));
            AutomationProperties.SetItemType(bar, "section tabs");
            var buttons = new List<Button>();
            foreach (var (id, label) in sections)
            {
                bool on = id == cur;
                var text = new TextBlock { Text = T(label), FontSize = 14, FontWeight = on ? FontWeights.Medium : FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center };
                text.SetResourceReference(TextBlock.ForegroundProperty, on ? "B.Mint" : "B.TextSoft");
                var underline = new Border { Height = 3, CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 9, 0, 0), Background = on ? Ui.Res("B.Mint") : Brushes.Transparent };
                var stack = new StackPanel();
                stack.Children.Add(text);
                stack.Children.Add(underline);
                var b = new Button { Style = Ui.Style("Btn.Row"), Content = stack, Height = double.NaN, MinHeight = 44, Padding = new Thickness(16, 10, 16, 0), Margin = new Thickness(0, 0, 2, 0), Tag = id };
                AutomationProperties.SetName(b, T(label));
                AutomationProperties.SetItemStatus(b, on ? T("Current section") : "");
                var pick = id;
                b.Click += (o, e) =>
                {
                    if (pick == _subSection[subKey]) return;
                    _subSection[subKey] = pick;
                    Navigate(_current, animate: false);
                    AnimateSection();
                };
                b.PreviewKeyDown += (o, e) =>
                {
                    int i = buttons.IndexOf(b);
                    if (e.Key == Key.Right && i < buttons.Count - 1) { buttons[i + 1].Focus(); e.Handled = true; }
                    else if (e.Key == Key.Left && i > 0) { buttons[i - 1].Focus(); e.Handled = true; }
                };
                buttons.Add(b);
                bar.Children.Add(b);
            }
            var scroll = new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, Content = bar, Tag = SectionTabsTag + "-host" };
            var host = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Margin = new Thickness(0, 0, 0, Appearance.Gap(20)), Child = scroll, Tag = SectionTabsTag + "-line" };
            host.SetResourceReference(Border.BorderBrushProperty, "B.Line");
            root.Children.Add(host);
            return cur;
        }

        /// <summary>The content below the tab bar slides in from the right when a section changes; reduced motion shows it at once.</summary>
        private void AnimateSection()
        {
            if (Ui.Reduced) return;
            var panel = (Page.Content as Grid)?.Children.OfType<StackPanel>().FirstOrDefault() ?? Page.Content as StackPanel;
            if (panel == null) return;
            int at = panel.Children.OfType<FrameworkElement>().ToList().FindIndex(c => (c.Tag as string) == SectionTabsTag + "-line");
            if (at < 0) return;
            int i = 0;
            foreach (var c in panel.Children.OfType<FrameworkElement>().Skip(at + 1)) Ui.Rise(c, Math.Min(i++, 8) * 40, 18, 320);
        }

        /// <summary>Where the page search goes: under the section tabs when the page has them, else under the header.</summary>
        private static int SearchInsertIndex(StackPanel sp)
            => sp.Children.Count > 1 && sp.Children[1] is FrameworkElement f && (f.Tag as string) == SectionTabsTag + "-line" ? 2 : 1;

        // -------------------------------------------------------------- empty and error states

        /// <summary>A banner above a section's content: a tinted card with an icon, what happened, what did not change and one action.</summary>
        private static FrameworkElement StateBanner(string icon, string title, string text, bool danger, string actionLabel = null, Action action = null)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var chip = Ui.IconChip(icon, Ui.Res(danger ? "B.Danger" : "B.Amber"), Ui.Res(danger ? "B.DangerWash" : "B.AmberWash"), 40, 20);
            chip.VerticalAlignment = VerticalAlignment.Top; chip.Margin = new Thickness(0, 0, 14, 0);
            grid.Children.Add(chip);
            var body = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var head = new TextBlock { Text = T(title), FontSize = 15, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap };
            head.SetResourceReference(TextBlock.ForegroundProperty, danger ? "B.Danger" : "B.Amber");
            body.Children.Add(head);
            var line = Ui.Text(T(text)); line.Margin = new Thickness(0, 3, 0, 0); line.TextWrapping = TextWrapping.Wrap;
            body.Children.Add(line);
            Grid.SetColumn(body, 1); grid.Children.Add(body);
            if (actionLabel != null && action != null)
            {
                var b = Ui.Button(actionLabel, action, "Btn.Ghost");
                b.VerticalAlignment = VerticalAlignment.Center; b.Margin = new Thickness(14, 0, 0, 0);
                Grid.SetColumn(b, 2); grid.Children.Add(b);
            }
            var card = Card(grid, danger ? "#FF4A2525" : "#FF4A3A22", 14);
            AutomationProperties.SetName(card, T(title));
            AutomationProperties.SetItemType(card, danger ? "error banner" : "notice banner");
            AutomationProperties.SetLiveSetting(card, AutomationLiveSetting.Polite);
            card.Tag = danger ? "state-error" : "state-notice";
            return card;
        }

        /// <summary>A section that has nothing to show yet: one centred card with an icon, one sentence and one primary action.</summary>
        private static FrameworkElement EmptyCard(string icon, string title, string text, string actionLabel = null, Action action = null)
        {
            var sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 14, 0, 10), MaxWidth = 460 };
            var chip = Ui.IconChip(icon, Ui.Res("B.TextSoft"), Ui.Res("B.Sunken"), 64, 30);
            chip.HorizontalAlignment = HorizontalAlignment.Center;
            sp.Children.Add(chip);
            var h = new TextBlock { Text = T(title), Style = Ui.Style("T.Title"), FontSize = 18, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 14, 0, 0) };
            sp.Children.Add(h);
            var line = Ui.Text(T(text)); line.TextAlignment = TextAlignment.Center; line.TextWrapping = TextWrapping.Wrap; line.Margin = new Thickness(0, 6, 0, 0);
            sp.Children.Add(line);
            if (actionLabel != null && action != null)
            {
                var b = Ui.Button(actionLabel, action, "Btn.Accent");
                b.HorizontalAlignment = HorizontalAlignment.Center; b.Margin = new Thickness(0, 16, 0, 0);
                sp.Children.Add(b);
            }
            var card = Card(sp);
            AutomationProperties.SetName(card, T(title));
            card.Tag = "state-empty";
            return card;
        }
    }
}
