using System;
using System.Threading.Tasks;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    // Captures for the quick add that sits beside every pointer to a value in Settings.
    public static partial class ScreenshotRunner
    {
        private static async Task QuickAddScenes(ControlCentreWindow cc)
        {
            var s = Settings.Current;
            var saved = (s.CommitTemplate, s.CustomEditorPath, s.PreferredEditor, cc.Width);
            async Task<QuickAdd> At(string page, string key)
            {
                cc.Navigate(page, animate: false); await Task.Delay(600);
                var q = QuickAdd.Find(cc, key);
                q?.BringIntoView(); cc.UpdateLayout(); await Task.Delay(200);
                return q;
            }
            try
            {
                s.CommitTemplate = ""; Settings.Save();
                var q = await At("shortcuts", QuickKeys.CommitTemplate);
                await Shot(cc, "quick-add-push-message", "Quick add: the :push message pointer carries its own box and Save, so nobody has to leave the page", 400);
                if (q != null) { q.Value = " "; q.Save(); }
                await Shot(cc, "quick-add-refused", "Quick add: an empty message is refused inline with the reason, and the old value is kept", 300);
                if (q != null) { q.Value = GitPush.SuggestedTemplate; q.Save(); }
                await Shot(cc, "quick-add-saved", "Quick add: saved inline with a check, the same value the Settings row shows", 300);

                ControlCentreWindow.VsCodeMissingForTest = true;
                await At("tools", QuickKeys.CustomEditor);
                await Shot(cc, "quick-add-editor", "Quick add: when Visual Studio Code is not found, the editor path box, Browse and a drop target sit right under the note", 400);

                s.CommitTemplate = ""; Settings.Save();
                cc.Width = 720;
                await At("shortcuts", QuickKeys.CommitTemplate);
                await Shot(cc, "quick-add-narrow", "Quick add in a narrow window: the box takes the width and the buttons wrap below it", 400);
            }
            finally
            {
                ControlCentreWindow.VsCodeMissingForTest = false;
                (s.CommitTemplate, s.CustomEditorPath, s.PreferredEditor, cc.Width) = saved; Settings.Save();
            }
        }
    }
}
