using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public sealed partial class ToastManager
    {
        /// <summary>The last clean-up reminder shown, for the self-test.</summary>
        internal ToastWindow LastCleanMess { get; private set; }

        /// <summary>
        /// "Did you clean the mess yet?": an ordinary toast that never takes the keyboard (toasts open without activating)
        /// and leaves by itself. The full reason is always in the body.
        /// </summary>
        public ToastWindow ShowCleanMess()
        {
            var s = Settings.Current;
            int hours = CleanMess.Hours(s);
            var body = new DockPanel { LastChildFill = true };
            var art = RiceArt();
            DockPanel.SetDock(art, Dock.Left);
            body.Children.Add(art);
            var reason = new TextBlock { Text = CleanMess.Reason, Style = Ui.Style("T.Body"), TextWrapping = TextWrapping.Wrap };
            AutomationProperties.SetName(reason, CleanMess.Reason);
            var next = new TextBlock { Text = "Next one no sooner than " + DateTime.Now.AddHours(hours).ToString("HH:mm"), Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) };
            body.Children.Add(new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { reason, next } });

            var actions = new List<ToastAction>
            {
                new ToastAction { Label = "Cleaned it", Icon = Icons.Check, Primary = true, Tip = "Closes the reminder. The next one comes no sooner than " + hours + " hours from now.", Run = () => { s.CleanMessLastUtc = CleanMess.UtcNow(); Settings.Save(); } },
                new ToastAction { Label = "Remind me in " + hours + " hours", Icon = Icons.Clock, Tip = "Closes the reminder until the next interval.", Run = () => { s.CleanMessLastUtc = CleanMess.UtcNow(); Settings.Save(); } },
                new ToastAction { Label = "Turn off", Icon = Icons.Close, Tip = "Turns the clean-up reminder off. Turn it back on from Modes.", Run = () => { s.CleanMessEnabled = false; Settings.Save(); } },
            };

            var w = new ToastWindow();
            w.SetAccent(Mint, Ui.C("C.MintWash"));
            w.SetHeader(Icons.Wand, Core.Language.NoticeTitle(CleanMess.Title), "");
            w.SetBody(body);
            w.SetActions(actions); w.ExpandNow();
            w.StartTimer(20);
            LastCleanMess = w;
            Present(w);
            return w;
        }

        /// <summary>A grain of rice that turns and a broom that sweeps under it; both stand still under reduced motion.</summary>
        private static FrameworkElement RiceArt()
        {
            var g = new Canvas { Width = 44, Height = 44, Margin = new Thickness(0, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
            var ring = new Ellipse { Width = 44, Height = 44, Fill = Ui.Res("B.MintWash") };
            g.Children.Add(ring);
            var rice = new Ellipse { Width = 8, Height = 16, Fill = Ui.Res("B.Text"), RenderTransformOrigin = new Point(0.5, 0.5) };
            var turn = new RotateTransform(30);
            rice.RenderTransform = turn;
            Canvas.SetLeft(rice, 18); Canvas.SetTop(rice, 8);
            g.Children.Add(rice);
            var broom = new Path
            {
                Data = Geometry.Parse("M8 34 L30 30 M10 38 L32 33 M12 41 L33 36"),
                Stroke = Ui.Res("B.Mint"), StrokeThickness = 2, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
                RenderTransform = new TranslateTransform(0, 0),
            };
            g.Children.Add(broom);
            if (!Modes.ReduceMotion)
            {
                turn.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(30, 210, TimeSpan.FromSeconds(1.2)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }, RepeatBehavior = new RepeatBehavior(3) });
                ((TranslateTransform)broom.RenderTransform).BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(-4, 4, TimeSpan.FromSeconds(0.6)) { AutoReverse = true, RepeatBehavior = new RepeatBehavior(4), EasingFunction = new SineEase() });
            }
            return g;
        }
    }
}
