using System;

namespace MonitoringTools.Core
{
    /// <summary>
    /// The "Did you clean the mess yet?" reminder: at most one every three hours (or a longer chosen interval).
    /// The time of the last one is kept in the saved settings, so a restart or a second window never brings a second
    /// reminder early, and a long sleep brings at most one. Quiet time skips it (it is not saved up); a warning, game or
    /// full-screen app makes it wait. It never opens a dialog or takes the keyboard: it is an ordinary toast.
    /// </summary>
    public static class CleanMess
    {
        public const int ShortestHours = 3;

        public const string Title = "Did you clean the mess yet?";
        /// <summary>The reason, always shown in full with every reminder.</summary>
        public const string Reason = "Your brother's expectations are sky high. Even an atom growing wrong will start a war!";

        /// <summary>What the scheduler decided on one tick.</summary>
        public enum Decision { NotDue, Show, Skip, Wait, Off }

        /// <summary>The clock, replaceable by the self-test.</summary>
        internal static Func<DateTime> UtcNow = () => DateTime.UtcNow;

        public static int Hours(Settings s) => Math.Max(ShortestHours, s.CleanMessHours);

        /// <summary>When the next reminder may show, or null when the reminder is off.</summary>
        public static DateTime? NextDueUtc(Settings s)
        {
            if (!s.CleanMessEnabled) return null;
            var from = s.CleanMessLastUtc ?? s.CleanMessStartUtc ?? UtcNow();
            return from.AddHours(Hours(s));
        }

        /// <summary>
        /// Decide one tick. <paramref name="quiet"/> is quiet hours or do-not-disturb (skip, and start the next
        /// interval); <paramref name="busy"/> is a warning, game, recording or full-screen app on screen (wait).
        /// Records the start time on first use and the last time when it shows or skips; the caller saves.
        /// </summary>
        public static Decision Tick(Settings s, bool quiet, bool busy)
        {
            if (!s.CleanMessEnabled) return Decision.Off;
            var now = UtcNow();
            if (s.CleanMessStartUtc == null && s.CleanMessLastUtc == null) { s.CleanMessStartUtc = now; return Decision.NotDue; }
            if (now < NextDueUtc(s)) return Decision.NotDue;
            if (busy) return Decision.Wait;
            s.CleanMessLastUtc = now;   // shown or skipped, the next interval starts now, so missed ones never pile up
            return quiet ? Decision.Skip : Decision.Show;
        }
    }
}
