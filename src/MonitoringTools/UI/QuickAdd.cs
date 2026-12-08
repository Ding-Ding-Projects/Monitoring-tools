using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    /// <summary>
    /// The quick-add strip that sits right beside anything telling the person to set a value in Settings: the matching
    /// input, Browse and a drop target for paths, Save, and a link to the value's full Settings home. It writes through
    /// <see cref="QuickKey.Write"/>, the same call the Settings row uses, and confirms inline without a dialog.
    /// </summary>
    public sealed class QuickAdd : Border
    {
        public QuickKey Key { get; }
        public TextBox Box { get; }
        public Button SaveButton { get; }
        public TextBlock Status { get; }
        /// <summary>Raised after a successful save, with the stored value.</summary>
        public event Action<string> Saved;

        private readonly System.Windows.Shapes.Path _check;
        private static bool Still => Modes.ReduceMotion || Appearance.ReduceMotion;

        public static QuickAdd For(string id, string prefill = null, bool showSettingsLink = true) => new QuickAdd(QuickKeys.Get(id), prefill, showSettingsLink);

        private QuickAdd(QuickKey key, string prefill, bool showSettingsLink)
        {
            Key = key;
            Tag = "quickadd:" + key.Id;
            Background = Brushes.Transparent;   // the field itself is sunken, so the strip stays clear for it to show
            BorderBrush = Ui.Res("B.Line");
            BorderThickness = new Thickness(1);
            CornerRadius = new CornerRadius(12);
            Padding = new Thickness(10, 8, 10, 6);
            Margin = new Thickness(0, 6, 0, 6);
            AutomationProperties.SetName(this, "Quick add: " + key.Label);

            var sp = new StackPanel();
            var row = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            string start = prefill ?? key.Read();
            {
                Box = new FieldBox { Style = Ui.Style("Input"), Text = start, PreferredWidth = 380, MinWidth = 200, Margin = new Thickness(0, 0, 8, 6), ToolTip = key.Placeholder };
                if (string.IsNullOrEmpty(start) && key.Kind == QuickKind.Text) Box.Text = key.Placeholder;
                AutomationProperties.SetName(Box, key.Label);
                Box.KeyDown += (s, e) => { if (e.Key == System.Windows.Input.Key.Enter) { Save(); e.Handled = true; } };
                row.Children.Add(Box);
            }
            if (key.Kind == QuickKind.File)
            {
                row.Children.Add(Ui.Button("Browse…", () =>
                {
                    var dlg = new Microsoft.Win32.OpenFileDialog { Title = "Choose " + key.Label, Filter = "Programs|*" + string.Join(";*", key.Extensions) + "|All files|*.*" };
                    if (dlg.ShowDialog() == true) Box.Text = dlg.FileName;
                }, "Btn.Ghost", Icons.Folder));
                var drop = PathDropHelper.For(Box, PathKind.File, key.Extensions);
                drop.Margin = new Thickness(0, 0, 8, 6);
                row.Children.Add(drop);
            }
            SaveButton = Ui.Button("Save", Save, "Btn.Accent", Icons.Check);
            SaveButton.Margin = new Thickness(0, 0, 8, 6);
            AutomationProperties.SetName(SaveButton, "Save " + key.Label);
            row.Children.Add(SaveButton);
            if (showSettingsLink)
            {
                var all = Ui.Button("All settings", () => App.Current.OpenControlCentre(key.Page), "Btn.Ghost", Icons.Gear);
                all.Margin = new Thickness(0, 0, 0, 6);
                AutomationProperties.SetName(all, "Open the full setting for " + key.Label);
                row.Children.Add(all);
            }
            sp.Children.Add(row);

            var line = new StackPanel { Orientation = Orientation.Horizontal };
            _check = Ui.Icon(Icons.Check, Ui.Res("B.Mint"), 14);
            _check.Visibility = Visibility.Collapsed;
            _check.Margin = new Thickness(0, 0, 6, 0);
            _check.RenderTransformOrigin = new Point(0.5, 0.5);
            _check.RenderTransform = new ScaleTransform(1, 1);
            line.Children.Add(_check);
            Status = new TextBlock { FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap, Text = "Saves here and in Settings. Enter also saves." };
            AutomationProperties.SetLiveSetting(Status, AutomationLiveSetting.Polite);
            line.Children.Add(Status);
            sp.Children.Add(line);
            Child = sp;
        }

        /// <summary>The value currently typed or chosen.</summary>
        public string Value
        {
            get => Box.Text;
            set => Box.Text = value;
        }

        public void Save()
        {
            var why = Key.Write(Value);
            if (why != null)
            {
                _check.Visibility = Visibility.Collapsed;
                Say(why, "B.Danger");
                BorderBrush = Ui.Res("B.Danger");
                Sounds.Play(Cue.Invalid);
                return;
            }
            Say("Saved. Settings shows the same value.", "B.Mint");
            _check.Visibility = Visibility.Visible;
            BorderBrush = Ui.Res("B.Mint");
            if (!Still)
            {
                var spring = new DoubleAnimation(0.2, 1, TimeSpan.FromMilliseconds(420)) { EasingFunction = new ElasticEase { Oscillations = 1, Springiness = 5, EasingMode = EasingMode.EaseOut } };
                ((ScaleTransform)_check.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, spring);
                ((ScaleTransform)_check.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty, spring);
            }
            var settle = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2.5) };
            settle.Tick += (s, e) => { settle.Stop(); BorderBrush = Ui.Res("B.Line"); };
            settle.Start();
            Saved?.Invoke(Key.Read());
        }

        private void Say(string text, string brush)
        {
            Status.Text = text;
            Status.Foreground = Ui.Res(brush);
            try { UIElementAutomationPeer.FromElement(Status)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged); } catch { }
        }

        /// <summary>Finds the quick add for <paramref name="id"/> inside <paramref name="root"/>, or null.</summary>
        public static QuickAdd Find(DependencyObject root, string id)
        {
            if (root == null) return null;
            if (root is QuickAdd q && q.Key.Id == id) return q;
            foreach (var child in LogicalTreeHelper.GetChildren(root))
                if (child is DependencyObject d && Find(d, id) is QuickAdd hit) return hit;
            return null;
        }
    }
}
