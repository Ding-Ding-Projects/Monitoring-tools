using System;
using System.Linq;
using System.Windows.Threading;
using MonitoringTools.Core;

namespace MonitoringTools
{
    public partial class App
    {
        private DispatcherTimer _cleanMessTimer;

        /// <summary>Checks once a minute whether the clean-up reminder is due.</summary>
        private void StartCleanMess()
        {
            _cleanMessTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
            _cleanMessTimer.Tick += (s, e) => CleanMessTick();
            _cleanMessTimer.Start();
            CleanMessTick();
        }

        /// <summary>Quiet hours or do-not-disturb: the reminder is skipped, not saved up. Overridable by the self-test.</summary>
        internal static bool? CleanMessQuietForTest;
        /// <summary>A warning, game, presentation or full-screen app on screen: the reminder waits. Overridable by the self-test.</summary>
        internal static bool? CleanMessBusyForTest;

        internal CleanMess.Decision CleanMessTick()
        {
            var s = Settings.Current;
            bool quiet = CleanMessQuietForTest ?? NotificationState(5);
            bool busy = CleanMessBusyForTest ?? (ShouldSuppress || _healthDialogs.Count > 0 || NotificationState(Native.QUNS_PRESENTATION_MODE) || NotificationState(Native.QUNS_RUNNING_D3D_FULL_SCREEN) || NotificationState(Native.QUNS_BUSY));
            var startBefore = s.CleanMessStartUtc; var lastBefore = s.CleanMessLastUtc;
            var d = CleanMess.Tick(s, quiet, busy);
            if (s.CleanMessStartUtc != startBefore || s.CleanMessLastUtc != lastBefore) Settings.Save();
            if (d == CleanMess.Decision.Show) Toasts.ShowCleanMess();
            return d;
        }

        private static bool NotificationState(int wanted)
        {
            try { return Native.SHQueryUserNotificationState(out var q) == 0 && q == wanted; }
            catch { return false; }
        }
    }
}
