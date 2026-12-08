using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using MonitoringTools.Core;
using MonitoringTools.UI.Dialogs;
using Watch = MonitoringTools.Core.BuildWatch;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        private DispatcherTimer _comingTimer;
        private static DateTime _comingLastPoll = DateTime.MinValue;
        private static readonly TimeSpan ComingPollEvery = TimeSpan.FromSeconds(90);
        internal bool _comingDetailOpen, _comingProblemsOpen;
        internal string _comingProblemFilter = "all";
        /// <summary>Below this width the block stacks its stage rows and drops the step bars.</summary>
        internal const double ComingNarrowWidth = 520;

        /// <summary>Test hook: a fixed clock for the times shown in the block.</summary>
        internal static Func<DateTimeOffset> ComingNowForTest;
        private static DateTimeOffset ComingNow => ComingNowForTest?.Invoke() ?? DateTimeOffset.Now;
        private static bool StillMotion => Modes.ReduceMotion || Appearance.ReduceMotion;

        /// <summary>Starts following the release build while the About page is open. Polls at most every 90 seconds.</summary>
        private void StartComingSoonWatch()
        {
            if (_comingTimer == null)
            {
                Watch.Changed += () => Dispatcher.BeginInvoke(() => { if (_current == "about") Navigate("about", animate: false); });
                _comingTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
                _comingTimer.Tick += async (s, e) =>
                {
                    if (_current != "about" || !IsVisible || Watch.FetchForTest != null) return;
                    if (DateTime.UtcNow - _comingLastPoll < ComingPollEvery) return;
                    _comingLastPoll = DateTime.UtcNow;
                    await Watch.RefreshAsync(AutoUpdater.Current);
                };
            }
            _comingTimer.Start();
            if (Watch.FetchForTest == null && DateTime.UtcNow - _comingLastPoll >= ComingPollEvery)
            {
                _comingLastPoll = DateTime.UtcNow;
                _ = Watch.RefreshAsync(AutoUpdater.Current);
            }
        }

        private static string Word(Watch.StepState s) => s switch
        {
            Watch.StepState.Done => "Done",
            Watch.StepState.Running => "Running",
            Watch.StepState.Failed => "Failed",
            Watch.StepState.Skipped => "Skipped",
            _ => "Waiting",
        };

        private static string Tone(Watch.StepState s) => s switch
        {
            Watch.StepState.Done => "mint",
            Watch.StepState.Failed => "danger",
            Watch.StepState.Running => "amber",
            _ => "plain",
        };

        private static string StateWord(Watch.Overall o) => o switch
        {
            Watch.Overall.InFlight => "Building",
            Watch.Overall.Stalled => "Stalled",
            Watch.Overall.Failed => "Build failed",
            Watch.Overall.Replaced => "Replaced by a newer build",
            Watch.Overall.Offline => "Offline",
            Watch.Overall.Unknown => "Progress unknown",
            Watch.Overall.Published => "Published",
            _ => "",
        };

        private static string Span(TimeSpan t) => t.TotalHours >= 1 ? $"{(int)t.TotalHours} h {t.Minutes} min" : t.TotalMinutes >= 1 ? $"{(int)t.TotalMinutes} min" : $"{Math.Max(0, t.Seconds)} s";

        private static Brush StageBrush(Watch.StepState s) => s switch
        {
            Watch.StepState.Done => Ui.Res("B.Mint"),
            Watch.StepState.Running => Ui.Res("B.Amber"),
            Watch.StepState.Failed => Ui.Res("B.Danger"),
            Watch.StepState.Skipped => Ui.Res("B.TextMute"),
            _ => Ui.Res("B.LineStrong"),
        };

        /// <summary>A gentle pulse for something that is running. Still when motion is reduced.</summary>
        private static void Pulse(UIElement e)
        {
            if (StillMotion) return;
            var a = new DoubleAnimation(1, 0.45, TimeSpan.FromMilliseconds(900)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase() };
            e.BeginAnimation(UIElement.OpacityProperty, a);
        }

        private static T Literal<T>(T e) where T : DependencyObject { Core.Language.SetLiteral(e, true); return e; }

        /// <summary>A stage's real times: when it started and how long it ran or has been running.</summary>
        internal static string StageTime(Watch.Stage st, DateTimeOffset now) => st.Started is DateTimeOffset a
            ? st.Ended is DateTimeOffset b ? $"{a.ToLocalTime():HH:mm}, took {Span(b - a)}" : $"{a.ToLocalTime():HH:mm}, running {Span(now - a)}"
            : null;

        private static TextBlock Body(string text, string brush = "B.TextSoft", double size = 13) =>
            new TextBlock { Text = text, FontSize = size, Foreground = Ui.Res(brush), FontFamily = Ui.Font("F.Body"), TextWrapping = TextWrapping.Wrap };

        /// <summary>
        /// The "Update coming soon" block for the Updates card. Absent when no newer build is in flight; becomes
        /// the ordinary offer once the build is published. It only shows; it never downloads or installs.
        /// </summary>
        internal FrameworkElement ComingSoonBlock()
        {
            var s = Watch.Current;
            if (!s.Visible) return null;
            if (s.State == Watch.Overall.Published)
            {
                if (s.Coming == null || s.Coming <= AutoUpdater.Current) return null;
                var pub = Body($"Version {s.Coming.ToString(3)} is published. It installs by itself at a quiet moment when automatic updates are on, or press Check now.", "B.Text");
                AutomationProperties.SetLiveSetting(pub, AutomationLiveSetting.Polite);
                return new Border { Background = Ui.Res("B.MintWash"), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 4, 0, 12), Child = pub };
            }

            var now = ComingNow;
            var box = new StackPanel { Margin = new Thickness(0, 4, 0, 14) };
            AutomationProperties.SetName(box, "Update coming soon");

            // header
            var head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition());
            var bad = s.State is Watch.Overall.Failed or Watch.Overall.Stalled;
            var chip = Ui.IconChip(Icons.Bolt, Ui.Res(bad ? "B.Danger" : "B.Amber"), Ui.Res(bad ? "B.DangerWash" : "B.AmberWash"), 36, 18);
            chip.Margin = new Thickness(0, 0, 12, 0);
            head.Children.Add(chip);
            var titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var tl = new WrapPanel();
            tl.Children.Add(new TextBlock { Text = "Update coming soon", FontSize = 16, FontWeight = FontWeights.Medium, Foreground = Ui.Res("B.Text"), FontFamily = Ui.Font("F.Body"), Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center });
            if (s.Coming != null) { var vp = DialogParts.Pill("Version " + s.Coming.ToString(3), "plain"); vp.Margin = new Thickness(0, 0, 6, 0); tl.Children.Add(vp); }
            var sp = DialogParts.Pill(StateWord(s.State), s.State switch { Watch.Overall.InFlight => "amber", Watch.Overall.Failed or Watch.Overall.Stalled => "danger", _ => "plain" });
            AutomationProperties.SetLiveSetting(sp, AutomationLiveSetting.Polite);
            tl.Children.Add(sp);
            titles.Children.Add(tl);
            var when = s.Started is DateTimeOffset st
                ? s.State is Watch.Overall.Failed or Watch.Overall.Replaced
                    ? $"Started {st.ToLocalTime():HH:mm}, ran for {Span((s.LastChange ?? now) - st)}"
                    : $"Started {st.ToLocalTime():HH:mm}, running {Span(now - st)}" + (Watch.Left(s, now) is TimeSpan left && s.State == Watch.Overall.InFlight ? $", about {Span(left)} left (estimate from recent builds)" : "")
                : "Waiting to start";
            titles.Children.Add(Body(when, "B.TextMute", 12));
            Grid.SetColumn(titles, 1);
            head.Children.Add(titles);
            box.Children.Add(head);
            if (!string.IsNullOrEmpty(s.Note))
            {
                var note = Body(s.Note, bad ? "B.Danger" : "B.TextSoft");
                note.Margin = new Thickness(48, 6, 0, 0);
                AutomationProperties.SetLiveSetting(note, AutomationLiveSetting.Polite);
                box.Children.Add(note);
            }

            // whole-run bar: one segment per stage
            var seg = new UniformGrid { Rows = 1, Margin = new Thickness(0, 12, 0, 4), Height = 8 };
            foreach (var stage in s.Stages)
            {
                var b = new Border { Background = StageBrush(stage.State), CornerRadius = new CornerRadius(4), Margin = new Thickness(0, 0, 4, 0), ToolTip = stage.Name + ": " + Word(stage.State) };
                if (stage.State == Watch.StepState.Running && s.State == Watch.Overall.InFlight) Pulse(b);
                seg.Children.Add(b);
            }
            AutomationProperties.SetName(seg, $"{s.Stages.Count(x => x.State is Watch.StepState.Done or Watch.StepState.Skipped)} of {s.Stages.Count} stages finished");
            box.Children.Add(seg);

            // stage rows
            var stages = new UniformGrid { Columns = 2, Margin = new Thickness(0, 6, 0, 0) };
            foreach (var stage in s.Stages)
            {
                var r = new Grid { Margin = new Thickness(0, 3, 12, 3) };
                r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                r.ColumnDefinitions.Add(new ColumnDefinition());
                r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var dot = new Border { Width = 10, Height = 10, CornerRadius = new CornerRadius(5), Background = StageBrush(stage.State), Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
                if (stage.State == Watch.StepState.Running && s.State == Watch.Overall.InFlight) Pulse(dot);
                r.Children.Add(dot);
                var nm = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                nm.Children.Add(Body(stage.Name, "B.Text"));
                if (StageTime(stage, now) is string stt) nm.Children.Add(Body(stt, "B.TextMute", 11.5));
                Grid.SetColumn(nm, 1); r.Children.Add(nm);
                var c = DialogParts.Pill(Word(stage.State), Tone(stage.State)); c.Margin = new Thickness(6, 0, 0, 0); Grid.SetColumn(c, 2); r.Children.Add(c);
                AutomationProperties.SetName(r, stage.Name + ": " + Word(stage.State));
                stages.Children.Add(r);
            }
            box.Children.Add(stages);
            box.SizeChanged += (o, e) => stages.Columns = e.NewSize.Width < ComingNarrowWidth ? 1 : 2;

            // counts
            box.Children.Add(Body($"Jobs: {s.Count(Watch.StepState.Done)} done, {s.Count(Watch.StepState.Running)} running, {s.Count(Watch.StepState.Waiting)} waiting, {s.Count(Watch.StepState.Failed)} failed, {s.Count(Watch.StepState.Skipped)} skipped", "B.TextMute", 12));

            // problems lead when the run failed
            if (s.Problems.Count > 0) box.Children.Add(ProblemsSection(s));
            box.Children.Add(DetailSection(s, now));
            box.Children.Add(ConsoleSection(s));

            if (s.Contents.Count > 0)
            {
                box.Children.Add(new TextBlock { Text = "What it will contain", FontSize = 13, FontWeight = FontWeights.Medium, Foreground = Ui.Res("B.Text"), FontFamily = Ui.Font("F.Body"), Margin = new Thickness(0, 12, 0, 4) });
                foreach (var line in s.Contents.Take(8)) box.Children.Add(Literal(Body("• " + line, "B.TextSoft", 12.5)));
                if (s.Contents.Count > 8) box.Children.Add(Body($"and {s.Contents.Count - 8} more", "B.TextMute", 12));
            }

            var actions = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
            if (!string.IsNullOrEmpty(s.RunUrl)) actions.Children.Add(Ui.Button("Open the build on GitHub", () => Markdown.Open(s.RunUrl), "Btn.Ghost", Icons.Globe));
            actions.Children.Add(Ui.Button("Refresh progress", async () => { _comingLastPoll = DateTime.UtcNow; await Watch.RefreshAsync(AutoUpdater.Current); }, "Btn.Ghost", Icons.Restart));
            box.Children.Add(actions);
            box.Children.Add(Body("Following a build only reads its public record. Nothing downloads or installs until the version is published.", "B.TextMute", 11.5));

            return new Border { Background = Ui.Res("B.Raised"), BorderBrush = Ui.Res("B.CardEdge"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(16), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 4, 0, 12), Child = box };
        }

        private FrameworkElement Toggle(string label, bool open, Action<bool> set)
        {
            var b = Ui.Button((open ? "Hide " : "Show ") + label, () => { set(!open); Navigate("about", animate: false); }, "Btn.Ghost", open ? Icons.Close : Icons.Plus);
            b.Margin = new Thickness(0, 10, 0, 0);
            b.HorizontalAlignment = HorizontalAlignment.Left;
            AutomationProperties.SetName(b, (open ? "Hide " : "Show ") + label);
            return b;
        }

        private FrameworkElement DetailSection(Watch.Snapshot s, DateTimeOffset now)
        {
            var sp = new StackPanel();
            sp.Children.Add(Toggle($"run detail ({s.Jobs.Count} job{(s.Jobs.Count == 1 ? "" : "s")}, {s.Jobs.Sum(j => j.Steps.Count)} steps)", _comingDetailOpen, v => _comingDetailOpen = v));
            if (!_comingDetailOpen) return sp;
            foreach (var j in s.Jobs)
            {
                var jh = new WrapPanel { Margin = new Thickness(0, 10, 0, 4) };
                jh.Children.Add(new ContentControl { Content = Ui.Icon(Icons.Chip, Ui.Res("B.TextSoft"), 16), Margin = new Thickness(0, 0, 8, 0), Focusable = false, VerticalAlignment = VerticalAlignment.Center });
                jh.Children.Add(Literal(new TextBlock { Text = j.Name, FontSize = 14, FontWeight = FontWeights.Medium, Foreground = Ui.Res("B.Text"), FontFamily = Ui.Font("F.Body"), Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center }));
                var rp = DialogParts.Pill("Runner " + j.Runner, "plain"); rp.Margin = new Thickness(0, 0, 6, 0); jh.Children.Add(rp);
                jh.Children.Add(DialogParts.Pill(Word(j.State), Tone(j.State)));
                sp.Children.Add(jh);
                foreach (var st in j.Steps)
                {
                    var g = new Grid { Margin = new Thickness(24, 2, 0, 2) };
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(28) });
                    g.ColumnDefinitions.Add(new ColumnDefinition());
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(96) });
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    g.Children.Add(Ui.Mono(st.Number.ToString(), Ui.Res("B.TextMute")));
                    var info = new StackPanel();
                    info.Children.Add(Literal(Body(st.Name, "B.Text", 12.5)));
                    var t = st.Started is DateTimeOffset a ? $"{a.ToLocalTime():HH:mm:ss}, " + Span((st.Ended ?? now) - a) : "not started";
                    info.Children.Add(Body(t, "B.TextMute", 11.5));
                    Grid.SetColumn(info, 1); g.Children.Add(info);
                    var bar = DialogParts.Bar();
                    bar.Height = 6; bar.Margin = new Thickness(8, 0, 8, 0); bar.VerticalAlignment = VerticalAlignment.Center;
                    bar.Foreground = StageBrush(st.State);
                    // Real progress only: finished steps are full, a running step pulses because the record gives no percentage.
                    bar.Value = st.State is Watch.StepState.Done or Watch.StepState.Failed or Watch.StepState.Skipped || st.State == Watch.StepState.Running ? 1000 : 0;
                    if (st.State == Watch.StepState.Running) Pulse(bar);
                    AutomationProperties.SetName(bar, st.Name + " progress");
                    Grid.SetColumn(bar, 2); g.Children.Add(bar);
                    var barCol = g.ColumnDefinitions[2];
                    g.SizeChanged += (o, e) => { var narrow = e.NewSize.Width < ComingNarrowWidth - 60; bar.Visibility = narrow ? Visibility.Collapsed : Visibility.Visible; barCol.Width = new GridLength(narrow ? 0 : 96); };
                    var c = DialogParts.Pill(Word(st.State), Tone(st.State)); Grid.SetColumn(c, 3); g.Children.Add(c);
                    AutomationProperties.SetName(g, $"Step {st.Number}, {st.Name}: {Word(st.State)}");
                    sp.Children.Add(g);
                }
            }
            return sp;
        }

        private FrameworkElement ProblemsSection(Watch.Snapshot s)
        {
            var sp = new StackPanel();
            var first = s.Problems[0];
            if (first.Level == "failure")
            {
                var lead = new Border { Background = Ui.Res("B.DangerWash"), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 10, 0, 0) };
                var lp = new StackPanel();
                lp.Children.Add(Body("First problem: " + first.Message, "B.Danger", 13));
                lp.Children.Add(Body($"{first.Job}{(first.Step != null ? " · " + first.Step : "")}{(first.Line != null ? " · line " + first.Line : "")}", "B.TextSoft", 11.5));
                lead.Child = lp;
                AutomationProperties.SetName(lead, "First problem: " + first.Message);
                sp.Children.Add(lead);
            }
            sp.Children.Add(Toggle($"problems ({s.Problems.Count})", _comingProblemsOpen, v => _comingProblemsOpen = v));
            if (!_comingProblemsOpen) return sp;
            var chips = new WrapPanel { Margin = new Thickness(0, 8, 0, 2) };
            AutomationProperties.SetName(chips, "Filter problems");
            foreach (var (key, label) in new[] { ("all", "All"), ("failure", "Errors"), ("warning", "Warnings"), ("notice", "Notes") })
            {
                var n = key == "all" ? s.Problems.Count : s.Problems.Count(x => x.Level == key);
                var on = _comingProblemFilter == key;
                var fb = Ui.Button($"{label} ({n})", () => { _comingProblemFilter = key; Navigate("about", animate: false); }, on ? "Btn.Accent" : "Btn.Chip");
                fb.Margin = new Thickness(0, 0, 6, 4);
                AutomationProperties.SetName(fb, $"{label}, {n}{(on ? ", selected" : "")}");
                chips.Children.Add(fb);
            }
            sp.Children.Add(chips);
            var shown = s.Problems.Where(x => _comingProblemFilter == "all" || x.Level == _comingProblemFilter).ToList();
            if (shown.Count == 0) sp.Children.Add(Body("No problems of this kind.", "B.TextMute", 12));
            foreach (var p in shown)
            {
                var g = new Grid { Margin = new Thickness(0, 6, 0, 0) };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var lv = DialogParts.Pill(p.Level switch { "failure" => "Error", "warning" => "Warning", _ => "Note" }, p.Level switch { "failure" => "danger", "warning" => "amber", _ => "plain" });
                lv.Margin = new Thickness(0, 0, 10, 0); lv.VerticalAlignment = VerticalAlignment.Top;
                g.Children.Add(lv);
                var info = new StackPanel();
                info.Children.Add(Literal(Body(p.Message, "B.Text", 12.5)));
                info.Children.Add(Body($"{p.Job}{(p.Step != null ? " · " + p.Step : "")}{(p.Line != null ? " · line " + p.Line : "")}", "B.TextMute", 11.5));
                Grid.SetColumn(info, 1); g.Children.Add(info);
                if (!string.IsNullOrEmpty(p.Url))
                {
                    var open = Ui.Button("Open on GitHub", () => Markdown.Open(p.Url), "Btn.Ghost", Icons.Link);
                    open.Margin = new Thickness(8, 0, 0, 0); open.VerticalAlignment = VerticalAlignment.Top;
                    Grid.SetColumn(open, 2); g.Children.Add(open);
                }
                sp.Children.Add(g);
            }
            return sp;
        }

        private static FrameworkElement ConsoleSection(Watch.Snapshot s)
        {
            var msg = s.Console switch
            {
                Watch.ConsoleState.NeedsSignIn => "Live log: GitHub only gives a build's log to signed-in people, and this app does not sign in, so no lines are shown here. Open the build on GitHub to read it.",
                Watch.ConsoleState.Delayed => "Live log: delayed. The newest lines have not arrived yet.",
                Watch.ConsoleState.Truncated => "Live log: truncated. Only the latest part is shown.",
                Watch.ConsoleState.Unavailable => "Live log: unavailable right now.",
                _ => "",
            };
            var t = new TextBlock { Text = "$ " + msg, FontFamily = Ui.Font("F.Mono"), FontSize = 12, Foreground = Ui.Res("B.TextSoft"), TextWrapping = TextWrapping.Wrap };
            AutomationProperties.SetName(t, msg);
            return new Border { Background = Ui.Res("B.Ground"), BorderBrush = Ui.Res("B.Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 10, 0, 0), Child = t };
        }
    }
}
