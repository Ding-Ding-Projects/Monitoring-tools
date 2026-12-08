using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    /// <summary>The facts of one finished installation, shown by <see cref="InstallStage"/>. Real values only.</summary>
    public sealed class InstallOutcome
    {
        public bool Ok;
        public string What = "";          // "FFmpeg 7.1" or "Monitoring Tools 1.0.80"
        public string Where = "";         // install folder or package manager
        public string Command = "";       // the exact command; secrets are masked before display
        public int? ExitCode;            // null when no exit code is known; never invented
        public TimeSpan Took;
        public string OutputTail = "";    // last lines of real output, for a failure
        public string Source = "";        // "Install from the clipboard", "FFmpeg", "Update"
        public List<(string Label, Action Run)> Recovery = new List<(string, Action)>();
    }

    /// <summary>
    /// A full-window takeover for every installation result. Success is a short celebration that leaves on a click,
    /// on Escape or by itself after a few seconds. A failure is an alarm that stays until it is dismissed. Reduced
    /// motion keeps every fact and drops the movement. Off in Settings, in low stimulation or while a game runs, the
    /// caller's ordinary notification is used instead.
    /// </summary>
    public sealed class InstallStage : Window
    {
        public static InstallStage Current { get; private set; }
        /// <summary>Test hook: replaces the auto-close delay for a success.</summary>
        internal static TimeSpan SuccessStay = TimeSpan.FromSeconds(7);

        private readonly InstallOutcome _o;
        private readonly IInputElement _returnFocus;
        private readonly Window _returnWindow;
        private DispatcherTimer _leave;
        private static bool Still => Modes.ReduceMotion || Appearance.ReduceMotion;

        /// <summary>Whether a takeover would show now; when false the caller keeps its notification.</summary>
        public static bool Enabled => Settings.Current.InstallTakeover && !Settings.Current.AdhdLowStimulation && !(App.Games?.IsGaming ?? false);

        /// <summary>Shows the takeover for this result. Returns false when it is turned off, so the caller notifies instead.</summary>
        public static bool Show(InstallOutcome o)
        {
            if (!Enabled || Application.Current == null) return false;
            Current?.Close();
            var w = new InstallStage(o);
            w.Show();
            return true;
        }

        /// <summary>Hides passwords, tokens and keys in a command before it is shown.</summary>
        public static string Mask(string command)
        {
            if (string.IsNullOrEmpty(command)) return command ?? "";
            var s = Regex.Replace(command, @"(?i)(--?(?:password|passwd|pwd|token|secret|api-?key|key|auth)[=\s]+)(""[^""]*""|\S+)", "$1••••");
            s = Regex.Replace(s, @"(?i)\b((?:password|token|secret|api_?key|access_?key)=)([^&\s;]+)", "$1••••");
            s = Regex.Replace(s, @"(?i)(https?://[^:/\s]+:)([^@\s]+)(@)", "$1••••$3");
            return Regex.Replace(s, @"\b(gh[pousr]_[A-Za-z0-9]{20,}|sk-[A-Za-z0-9]{20,})\b", "••••");
        }

        private InstallStage(InstallOutcome o)
        {
            _o = o;
            _returnFocus = Keyboard.FocusedElement;
            _returnWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.IsActive && x is not InstallStage);
            Current = this;
            WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true;
            var wa = SystemParameters.WorkArea;
            Left = wa.Left; Top = wa.Top; Width = wa.Width; Height = wa.Height;
            Title = o.Ok ? "Installed" : "Installation failed";
            AutomationProperties.SetName(this, o.Ok ? "Installed: " + o.What : "Installation failed: " + o.What);
            Content = Build();
            PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) { e.Handled = true; Dismiss(); } };
            Loaded += (s, e) => { Animate(); if (o.Ok) StartLeave(); FocusFirst(); };
            Closed += (s, e) => { if (Current == this) Current = null; _leave?.Stop(); ReturnFocus(); };
        }

        private Grid _root; private Border _card; private Canvas _burst; private Border _badge; private Ellipse _ring;

        private FrameworkElement Build()
        {
            _root = new Grid();
            var scrim = new Border { Background = new SolidColorBrush(Color.FromArgb(_o.Ok ? (byte)0xB0 : (byte)0xD0, 0x08, 0x0C, 0x0A)) };
            if (_o.Ok) scrim.MouseLeftButtonDown += (s, e) => Dismiss();
            _root.Children.Add(scrim);
            _burst = new Canvas { IsHitTestVisible = false };
            _root.Children.Add(_burst);

            var tone = _o.Ok ? "B.Mint" : "B.Danger";
            var wash = _o.Ok ? "B.MintWash" : "B.DangerWash";
            var col = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

            var badgeHost = new Grid { Width = 112, Height = 112, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 18) };
            _ring = new Ellipse { Stroke = Ui.Res(tone), StrokeThickness = 3, Opacity = 0.6 };
            badgeHost.Children.Add(_ring);
            _badge = new Border { Width = 88, Height = 88, CornerRadius = new CornerRadius(44), Background = Ui.Res(wash), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, RenderTransformOrigin = new Point(0.5, 0.5), RenderTransform = new ScaleTransform(1, 1) };
            _badge.Child = new ContentControl { Content = Ui.Icon(_o.Ok ? Icons.Check : Icons.Close, Ui.Res(tone), 44, 3.2), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Focusable = false };
            badgeHost.Children.Add(_badge);
            col.Children.Add(badgeHost);

            var head = new TextBlock { Text = _o.Ok ? "Installed" : "Installation failed", FontSize = 36, FontWeight = FontWeights.Medium, Foreground = Ui.Res(_o.Ok ? "B.Text" : "B.Danger"), FontFamily = Ui.Font("F.Display"), HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center };
            AutomationProperties.SetLiveSetting(head, AutomationLiveSetting.Assertive);
            col.Children.Add(head);
            var what = new TextBlock { Text = _o.What, FontSize = 20, Foreground = Ui.Res("B.Text"), FontFamily = Ui.Font("F.Body"), HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 18) };
            Core.Language.SetLiteral(what, true);
            col.Children.Add(what);

            var facts = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            facts.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            facts.ColumnDefinitions.Add(new ColumnDefinition());
            void Fact(string label, string value, bool literal, bool mono = false)
            {
                if (string.IsNullOrEmpty(value)) return;
                facts.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var r = facts.RowDefinitions.Count - 1;
                var l = new TextBlock { Text = label, FontSize = 13, Foreground = Ui.Res("B.TextMute"), FontFamily = Ui.Font("F.Body"), Margin = new Thickness(0, 3, 16, 3) };
                Grid.SetRow(l, r); facts.Children.Add(l);
                var v = new TextBlock { Text = value, FontSize = 13, Foreground = Ui.Res("B.Text"), FontFamily = Ui.Font(mono ? "F.Mono" : "F.Body"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 3) };
                if (literal) Core.Language.SetLiteral(v, true);
                Grid.SetRow(v, r); Grid.SetColumn(v, 1); facts.Children.Add(v);
            }
            Fact("Where", _o.Where, true);
            Fact("Command", Mask(_o.Command), true, mono: true);
            Fact("Exit code", _o.ExitCode?.ToString(), true, mono: true);
            Fact("Took", Span(_o.Took), false);
            Fact("From", _o.Source, false);
            col.Children.Add(facts);

            if (!_o.Ok && !string.IsNullOrWhiteSpace(_o.OutputTail))
            {
                var tail = new TextBlock { Text = Mask(_o.OutputTail.TrimEnd()), FontFamily = Ui.Font("F.Mono"), FontSize = 12, Foreground = Ui.Res("B.TextSoft"), TextWrapping = TextWrapping.Wrap };
                Core.Language.SetLiteral(tail, true);
                AutomationProperties.SetName(tail, "Last lines of output");
                col.Children.Add(new Border { Background = Ui.Res("B.Ground"), BorderBrush = Ui.Res("B.Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 14), MaxHeight = 180, Child = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = tail } });
            }

            var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) };
            foreach (var (label, run) in _o.Recovery)
            {
                var act = run;
                var b = Ui.Button(label, () => { act(); if (_o.Ok) Dismiss(); }, actions.Children.Count == 0 && !_o.Ok ? "Btn.Accent" : "Btn.Ghost");
                b.Margin = new Thickness(4);
                actions.Children.Add(b);
            }
            var close = Ui.Button(_o.Ok ? "Close" : "Dismiss", Dismiss, _o.Ok && _o.Recovery.Count == 0 ? "Btn.Accent" : "Btn.Ghost", Icons.Close);
            close.Margin = new Thickness(4);
            AutomationProperties.SetName(close, _o.Ok ? "Close" : "Dismiss the failure");
            actions.Children.Add(close);
            col.Children.Add(actions);
            col.Children.Add(new TextBlock { Text = _o.Ok ? "Leaves by itself in a few seconds. Esc closes it now." : "Stays until you dismiss it. Esc dismisses it.", FontSize = 11.5, Foreground = Ui.Res("B.TextMute"), FontFamily = Ui.Font("F.Body"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) });

            _card = new Border
            {
                Background = Ui.Res("B.Raised"), BorderBrush = Ui.Res(_o.Ok ? "B.CardEdge" : "B.Danger"), BorderThickness = new Thickness(_o.Ok ? 1 : 2),
                CornerRadius = new CornerRadius(28), Padding = new Thickness(40, 32, 40, 28), MaxWidth = 640, Margin = new Thickness(24),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                RenderTransformOrigin = new Point(0.5, 0.5), RenderTransform = new TranslateTransform(), Child = col,
            };
            _root.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = _card, Focusable = false });
            return _root;
        }

        private static string Span(TimeSpan t) => t <= TimeSpan.Zero ? "" : t.TotalMinutes >= 1 ? $"{(int)t.TotalMinutes} min {t.Seconds} s" : $"{Math.Max(1, (int)Math.Round(t.TotalSeconds))} s";

        private void Animate()
        {
            if (Still) return;
            var ease = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.5 };
            var st = (ScaleTransform)_badge.RenderTransform;
            var grow = new DoubleAnimation(0.2, 1, TimeSpan.FromMilliseconds(520)) { EasingFunction = ease };
            st.BeginAnimation(ScaleTransform.ScaleXProperty, grow); st.BeginAnimation(ScaleTransform.ScaleYProperty, grow);
            _card.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(260)));
            if (_o.Ok)
            {
                var tt = (TranslateTransform)_card.RenderTransform;
                tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(40, 0, TimeSpan.FromMilliseconds(480)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                Burst();
            }
            else
            {
                var tt = (TranslateTransform)_card.RenderTransform;
                var shake = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(520) };
                foreach (var (ms, x) in new[] { (0, 0.0), (80, -14.0), (160, 12.0), (240, -9.0), (320, 6.0), (400, -3.0), (520, 0.0) })
                    shake.KeyFrames.Add(new LinearDoubleKeyFrame(x, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(ms))));
                tt.BeginAnimation(TranslateTransform.XProperty, shake);
                var pulse = new DoubleAnimation(0.9, 0.15, TimeSpan.FromMilliseconds(1100)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever };
                _ring.BeginAnimation(OpacityProperty, pulse);
            }
        }

        /// <summary>A short burst of confetti from behind the card. Decoration only; never carries a fact.</summary>
        private void Burst()
        {
            var rnd = new Random(7);
            var cx = Width / 2; var cy = Height / 2 - 120;
            var colours = new[] { "B.Mint", "B.Amber", "B.Danger", "B.Violet", "B.Text" };
            for (int i = 0; i < 70; i++)
            {
                var piece = new Rectangle { Width = 6 + rnd.Next(6), Height = 10 + rnd.Next(8), RadiusX = 2, RadiusY = 2, Fill = Ui.Res(colours[i % colours.Length]) ?? Brushes.White, RenderTransformOrigin = new Point(0.5, 0.5) };
                var tg = new TransformGroup(); var rot = new RotateTransform(rnd.Next(360)); var mv = new TranslateTransform(); tg.Children.Add(rot); tg.Children.Add(mv);
                piece.RenderTransform = tg;
                Canvas.SetLeft(piece, cx); Canvas.SetTop(piece, cy);
                _burst.Children.Add(piece);
                var angle = rnd.NextDouble() * Math.PI * 2; var dist = 180 + rnd.NextDouble() * 360;
                var dur = TimeSpan.FromMilliseconds(1300 + rnd.Next(900));
                var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                mv.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0, Math.Cos(angle) * dist, dur) { EasingFunction = ease });
                mv.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, Math.Sin(angle) * dist + 260, dur) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } });
                rot.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(rot.Angle, rot.Angle + 360 + rnd.Next(540), dur));
                piece.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, dur) { BeginTime = TimeSpan.FromMilliseconds(500) });
            }
        }

        private void StartLeave()
        {
            _leave = new DispatcherTimer { Interval = SuccessStay };
            _leave.Tick += (s, e) => { _leave.Stop(); Dismiss(); };
            _leave.Start();
        }

        private void FocusFirst()
        {
            Activate();
            var first = SelfTest.Descend<Button>(_card).FirstOrDefault();
            first?.Focus();
        }

        private void ReturnFocus()
        {
            try { _returnWindow?.Activate(); if (_returnFocus is UIElement u && u.IsVisible) u.Focus(); } catch { }
        }

        public void Dismiss()
        {
            if (!IsLoaded) { Close(); return; }
            if (Still) { Close(); return; }
            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(180));
            fade.Completed += (s, e) => Close();
            _root.BeginAnimation(OpacityProperty, fade);
        }
    }
}
