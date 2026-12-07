using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public enum PathKind { Folder, File }

    /// <summary>
    /// A drop zone that sits right beside a folder or file path box. Dropping exactly one item of the right kind fills
    /// the box; anything else is refused with the reason and the box keeps its old value. The box stays typeable and
    /// its Browse button stays the keyboard and screen-reader route. A window-wide drop (the personal wording file)
    /// steps aside while the pointer is over a helper.
    /// </summary>
    public sealed class PathDropHelper : Border
    {
        public enum DropState { Idle, Over, Accepted, Refused }

        /// <summary>Marks a path box as carrying its helper, for the self-test's every-box check.</summary>
        public static readonly DependencyProperty HelperProperty = DependencyProperty.RegisterAttached("Helper", typeof(PathDropHelper), typeof(PathDropHelper));
        public static PathDropHelper GetHelper(DependencyObject d) => (PathDropHelper)d.GetValue(HelperProperty);

        public TextBox Box { get; }
        public PathKind Kind { get; }
        public string[] Extensions { get; }
        public DropState State { get; private set; }
        public string Message => _label.Text;
        /// <summary>Raised after a drop sets the box, with the new path.</summary>
        public event Action<string> Accepted;

        private readonly TextBlock _label;
        private readonly TextBlock _glyph;
        private readonly ScaleTransform _scale = new ScaleTransform(1, 1);
        private readonly TranslateTransform _shift = new TranslateTransform();
        private readonly System.Windows.Threading.DispatcherTimer _settle;

        private PathDropHelper(TextBox box, PathKind kind, string[] extensions)
        {
            Box = box; Kind = kind; Extensions = extensions ?? Array.Empty<string>();
            AllowDrop = true;
            MinHeight = 44; MinWidth = 150;
            Padding = new Thickness(12, 6, 14, 6);
            Margin = new Thickness(8, 0, 0, 8);
            CornerRadius = new CornerRadius(12);
            BorderThickness = new Thickness(1.5);
            VerticalAlignment = VerticalAlignment.Center;
            HorizontalAlignment = HorizontalAlignment.Left;
            RenderTransformOrigin = new Point(0.5, 0.5);
            RenderTransform = new TransformGroup { Children = { _scale, _shift } };
            _glyph = new TextBlock { FontSize = 16, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            _label = new TextBlock { Style = Ui.Style("T.Body"), FontSize = 12, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 320 };
            Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { _glyph, _label } };
            ToolTip = "Drop exactly one " + (kind == PathKind.Folder ? "folder" : "file") + " here to fill the box beside it. Browse and typing still work.";
            _settle = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(6) };
            _settle.Tick += (s, e) => { _settle.Stop(); Paint(DropState.Idle, IdleText); };

            DragEnter += (s, e) => { Paint(DropState.Over, "Release to set the path"); Lift(true); e.Handled = true; };
            DragOver += (s, e) => { e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true; };
            DragLeave += (s, e) => { if (State == DropState.Over) Paint(DropState.Idle, IdleText); Lift(false); e.Handled = true; };
            Drop += (s, e) => { Lift(false); Take(e.Data.GetData(DataFormats.FileDrop) as string[]); e.Handled = true; };
            Paint(DropState.Idle, IdleText);
        }

        /// <summary>Puts a helper beside <paramref name="box"/> and returns it to be placed in the box's row.</summary>
        public static PathDropHelper For(TextBox box, PathKind kind, params string[] extensions)
        {
            var h = new PathDropHelper(box, kind, extensions);
            box.SetValue(HelperProperty, h);
            AutomationProperties.SetName(h, h.IdleText + " for " + (AutomationProperties.GetName(box) is string n && n.Length > 0 ? n : "the box beside it"));
            return h;
        }

        /// <summary>Lays the helper out under its box at full width (dialog columns and narrow windows).</summary>
        public PathDropHelper Under() { Margin = new Thickness(0, 6, 0, 4); HorizontalAlignment = HorizontalAlignment.Stretch; _label.MaxWidth = double.PositiveInfinity; return this; }

        public string IdleText => Kind == PathKind.Folder ? "Drop a folder"
            : Extensions.Length == 1 ? "Drop a " + Extensions[0] + " file" : "Drop a file";

        /// <summary>Shows the dragging-over state without a drag, for captures.</summary>
        internal void ShowOverForCapture() { Paint(DropState.Over, "Release to set the path"); Lift(true); }

        /// <summary>Checks the dropped items and sets the box when they are right. Returns true when the box was set.</summary>
        public bool Take(string[] items)
        {
            string reason = Check(items);
            if (reason != null) { Paint(DropState.Refused, reason); Shake(); Sounds.Play(Cue.Invalid); Announce(); _settle.Start(); return false; }
            var path = items[0];
            Box.Text = path;
            Paint(DropState.Accepted, "Set to " + PathDisplay.Shown(path));
            Announce();
            _settle.Stop(); _settle.Start();
            Accepted?.Invoke(path);
            return true;
        }

        private string Check(string[] items)
        {
            const string keep = " The box keeps its old value.";
            if (items == null || items.Length == 0) return "Refused: only files and folders can be dropped here." + keep;
            if (items.Length > 1) return "Drop one item at a time." + keep;
            var p = items[0];
            bool dir = Directory.Exists(p), file = File.Exists(p);
            if (!dir && !file) return "Refused: that path does not exist." + keep;
            if (Kind == PathKind.Folder && !dir) return "Refused: that is a file, not a folder." + keep;
            if (Kind == PathKind.File && !file) return "Refused: that is a folder, not a file." + keep;
            if (Kind == PathKind.File && Extensions.Length > 0 && !Extensions.Any(x => string.Equals(Path.GetExtension(p), x, StringComparison.OrdinalIgnoreCase)))
                return "Refused: this box takes " + string.Join(", ", Extensions) + " files." + keep;
            return null;
        }

        /// <summary>True when the element is inside a drop helper, so a window-wide drop leaves it alone.</summary>
        public static bool IsInside(object source)
        {
            for (var d = source as DependencyObject; d != null; d = d is Visual || d is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
                if (d is PathDropHelper) return true;
            return false;
        }

        private void Paint(DropState state, string text)
        {
            State = state;
            _label.Text = text;
            (string edge, string wash, string ink, string glyph, DoubleCollection dash) look = state switch
            {
                DropState.Over => ("B.Mint", "B.MintWash", "B.Text", "", null),
                DropState.Accepted => ("B.Mint", "B.MintWash", "B.Text", "", null),
                DropState.Refused => ("B.Danger", "B.DangerWash", "B.Text", "", null),
                _ => ("B.LineStrong", "B.Surface", "B.TextSoft", Kind == PathKind.Folder ? "" : "", new DoubleCollection { 4, 3 }),
            };
            BorderBrush = Ui.Res(look.edge);
            Background = Ui.Res(look.wash);
            _label.Foreground = Ui.Res(look.ink);
            _glyph.Text = look.glyph; _glyph.FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"); _glyph.Foreground = Ui.Res(state == DropState.Refused ? "B.Danger" : state == DropState.Idle ? "B.TextMute" : "B.Mint");
            // WPF borders have no dashed stroke; the idle outline is drawn by a dashed rectangle behind the content.
            _dash ??= new System.Windows.Shapes.Rectangle { RadiusX = 12, RadiusY = 12, StrokeThickness = 1.5, IsHitTestVisible = false };
            if (look.dash != null) { BorderThickness = new Thickness(0); _dash.Stroke = Ui.Res(look.edge); _dash.StrokeDashArray = look.dash; EnsureDash(); }
            else { BorderThickness = new Thickness(1.5); if (_dashHost != null) _dashHost.Visibility = Visibility.Collapsed; }
        }

        private System.Windows.Shapes.Rectangle _dash;
        private Grid _dashHost;
        private void EnsureDash()
        {
            if (_dashHost == null)
            {
                var content = (UIElement)Child; Child = null;
                _dashHost = new Grid();
                _dashHost.Children.Add(_dash);
                _dash.Margin = new Thickness(-Padding.Left, -Padding.Top, -Padding.Right, -Padding.Bottom);
                var g = new Grid(); g.Children.Add(_dashHost); g.Children.Add(content);
                Child = g;
            }
            _dashHost.Visibility = Visibility.Visible;
        }

        private void Lift(bool on)
        {
            double to = on ? 1.04 : 1;
            if (Modes.ReduceMotion) { _scale.ScaleX = _scale.ScaleY = to; return; }
            var a = new DoubleAnimation(to, TimeSpan.FromMilliseconds(180)) { EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.4 } };
            _scale.BeginAnimation(ScaleTransform.ScaleXProperty, a); _scale.BeginAnimation(ScaleTransform.ScaleYProperty, a);
        }

        private void Shake()
        {
            if (Modes.ReduceMotion) return;
            var k = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(240) };
            foreach (var (t, x) in new[] { (0, 0.0), (60, -5.0), (120, 5.0), (180, -3.0), (240, 0.0) }) k.KeyFrames.Add(new LinearDoubleKeyFrame(x, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(t))));
            _shift.BeginAnimation(TranslateTransform.XProperty, k);
        }

        private void Announce()
        {
            try { UIElementAutomationPeer.FromElement(_label)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged); } catch { }
            AutomationProperties.SetLiveSetting(_label, AutomationLiveSetting.Polite);
            AutomationProperties.SetHelpText(this, _label.Text);
        }
    }
}
