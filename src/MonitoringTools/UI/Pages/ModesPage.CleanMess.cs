using System;
using System.Windows;
using System.Windows.Controls;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        /// <summary>The clean-up reminder: on or off, how often (three hours at the shortest), a preview and a reset.</summary>
        private FrameworkElement ModesCleanMessCard()
        {
            var s = Settings.Current;
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Clean-up reminder", "Asks \"" + CleanMess.Title + "\" as a small notification that never opens a dialog or takes the keyboard, and leaves by itself."));
            sp.Children.Add(ModesNote(CleanMess.Reason, "B.Text", 14));
            sp.Children.Add(Switch("Clean-up reminder", "On by default.", s.CleanMessEnabled, v => { s.CleanMessEnabled = v; if (v && s.CleanMessStartUtc == null) s.CleanMessStartUtc = CleanMess.UtcNow(); }));
            sp.Children.Add(Choice("How often", new[] { ("3 hours (shortest)", 3), ("4 hours", 4), ("6 hours", 6), ("12 hours", 12) }, CleanMess.Hours(s), v => s.CleanMessHours = Math.Max(CleanMess.ShortestHours, v),
                "Every 3 hours by default; it can be longer, never shorter."));
            var next = CleanMess.NextDueUtc(s);
            sp.Children.Add(ModesNote(next == null ? "Off." : "Next one no sooner than " + next.Value.ToLocalTime().ToString("HH:mm") + ". Skipped during quiet hours; waits while a warning, full-screen app or game is showing."));
            var row = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
            row.Children.Add(Ui.Button("Show a reminder now", () => App.Toasts.ShowCleanMess(), "Btn.Chip", Icons.Play));
            row.Children.Add(Ui.Button("Reset", () =>
            {
                s.CleanMessEnabled = true; s.CleanMessHours = CleanMess.ShortestHours; s.CleanMessLastUtc = null; s.CleanMessStartUtc = CleanMess.UtcNow();
                Settings.Save(); Navigate("modes", animate: false);
            }, "Btn.Ghost", Icons.Restart));
            sp.Children.Add(row);
            return Card(sp);
        }
    }
}
