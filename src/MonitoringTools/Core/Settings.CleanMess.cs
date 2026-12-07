using System;

namespace MonitoringTools.Core
{
    /// <summary>Settings owned by the clean-up reminder ("Did you clean the mess yet?").</summary>
    public sealed partial class Settings
    {
        /// <summary>Show the clean-up reminder. On by default.</summary>
        public bool CleanMessEnabled { get; set; } = true;

        /// <summary>Hours between reminders. Three is the shortest allowed; a longer interval may be chosen.</summary>
        public int CleanMessHours { get; set; } = CleanMess.ShortestHours;

        /// <summary>When the last reminder showed or was skipped (UTC). Null until the first one.</summary>
        public DateTime? CleanMessLastUtc { get; set; }

        /// <summary>When the app was first used with the reminder on (UTC); the first reminder comes one interval later.</summary>
        public DateTime? CleanMessStartUtc { get; set; }
    }
}
