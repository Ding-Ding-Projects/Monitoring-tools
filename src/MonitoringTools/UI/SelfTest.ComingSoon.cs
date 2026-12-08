using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>Recorded release-workflow replies for one scenario, keyed by the start of the request path.</summary>
        internal static Dictionary<string, string> ComingSoonFixture(string latestTag, string runStatus, string runConclusion, string jobStatus,
            string jobConclusion, string stepStarted = "2026-12-07T10:02:00Z", bool annotation = false, bool queuedNewer = false)
        {
            string Step(int n, string name, string status, string concl, string start, string end) =>
                $"{{\"number\":{n},\"name\":\"{name}\",\"status\":\"{status}\",\"conclusion\":{(concl == null ? "null" : $"\"{concl}\"")},\"started_at\":{(start == null ? "null" : $"\"{start}\"")},\"completed_at\":{(end == null ? "null" : $"\"{end}\"")}}}";
            var failed = jobConclusion == "failure";
            var steps = string.Join(",", new[]
            {
                Step(1, "Set up job", "completed", "success", "2026-12-07T10:00:30Z", "2026-12-07T10:01:00Z"),
                Step(2, "Build and test", "completed", "success", "2026-12-07T10:01:00Z", stepStarted),
                Step(3, "Sweep every surface", failed ? "completed" : jobStatus == "completed" ? "completed" : "in_progress", failed ? "failure" : jobStatus == "completed" ? "success" : null, stepStarted, failed || jobStatus == "completed" ? "2026-12-07T10:20:00Z" : null),
                Step(4, "Build the installer", jobStatus == "completed" && !failed ? "completed" : "queued", jobStatus == "completed" && !failed ? "success" : failed ? "skipped" : null, null, null),
                Step(5, "Publish the release", jobStatus == "completed" && !failed ? "completed" : "queued", jobStatus == "completed" && !failed ? "success" : failed ? "skipped" : null, null, null),
            });
            var run = $"{{\"id\":900,\"name\":\"Build and release\",\"status\":\"{runStatus}\",\"conclusion\":{(runConclusion == null ? "null" : $"\"{runConclusion}\"")},\"head_sha\":\"abc123\",\"html_url\":\"https://github.com/x/runs/900\",\"run_started_at\":\"2026-12-07T10:00:00Z\",\"created_at\":\"2026-12-07T09:59:50Z\",\"updated_at\":\"2026-12-07T10:30:00Z\"}}";
            var past = "{\"id\":800,\"name\":\"Build and release\",\"status\":\"completed\",\"conclusion\":\"success\",\"run_started_at\":\"2026-12-06T10:00:00Z\",\"updated_at\":\"2026-12-06T10:40:00Z\"}";
            return new Dictionary<string, string>
            {
                ["/releases/latest"] = $"{{\"tag_name\":\"v{latestTag}\"}}",
                ["/actions/runs?branch=main&event=push&status=success"] = $"{{\"workflow_runs\":[{past}]}}",
                ["/actions/runs?branch=main&event=push&per_page"] = $"{{\"workflow_runs\":[{(queuedNewer ? "{\"id\":901,\"name\":\"Build and release\",\"status\":\"pending\",\"conclusion\":null,\"head_sha\":\"def456\",\"created_at\":\"2026-12-07T10:05:00Z\"}," : "")}{run},{past}]}}",
                ["/actions/runs/900/jobs"] = $"{{\"jobs\":[{{\"id\":77,\"name\":\"windows\",\"status\":\"{jobStatus}\",\"conclusion\":{(jobConclusion == null ? "null" : $"\"{jobConclusion}\"")},\"labels\":[\"windows-latest\"],\"started_at\":\"2026-12-07T10:00:30Z\",\"completed_at\":null,\"html_url\":\"https://github.com/x/job/77\",\"steps\":[{steps}]}}]}}",
                ["/check-runs/77/annotations"] = annotation
                    ? "[{\"annotation_level\":\"failure\",\"message\":\"The every-surface sweep found 2 problems\",\"start_line\":10,\"blob_href\":\"https://github.com/x/blob\"}]" : "[]",
                ["/compare/"] = "{\"commits\":[{\"commit\":{\"message\":\"Wrap the drive free-space line\\n\\nbody\"}},{\"commit\":{\"message\":\"Refresh screenshots for v1.0.76\"}},{\"commit\":{\"message\":\"Keep hand-captured screenshots\"}}]}",
            };
        }

        private static void UseFixture(Dictionary<string, string> f, DateTimeOffset now)
        {
            BuildWatch.ResetForTest();
            BuildWatch.NowForTest = () => now;
            BuildWatch.FetchForTest = path => Task.FromResult(f.FirstOrDefault(kv => path.StartsWith(kv.Key, StringComparison.Ordinal)).Value);
        }

        /// <summary>Update coming soon: every honest state from recorded workflow replies, and nothing installs.</summary>
        private static async Task ComingSoonChecksAsync(string dir)
        {
            var installed = new Version(1, 0, 76);
            var now = DateTimeOffset.Parse("2026-12-07T10:10:00Z");
            var launched = 0;
            var savedLaunch = AutoUpdater.LaunchForTest;
            AutoUpdater.LaunchForTest = _ => launched++;
            var phaseBefore = AutoUpdater.State;
            try
            {
                await CheckAsync("update coming soon: a build in flight shows the coming version, six stages and what it contains", async () =>
                {
                    UseFixture(ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now);
                    var s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.InFlight) return "state was " + s.State;
                    if (s.Coming != new Version(1, 0, 77)) return "coming version was " + s.Coming;
                    if (s.Stages.Count != 6) return "stage count " + s.Stages.Count;
                    var map = s.Stages.ToDictionary(x => x.Key, x => x.State);
                    if (map["build"] != BuildWatch.StepState.Running || map["package"] != BuildWatch.StepState.Waiting || map["feed"] != BuildWatch.StepState.Waiting)
                        return "stages: " + string.Join(", ", s.Stages.Select(x => x.Key + "=" + x.State));
                    if (s.Jobs.Single().Runner != "windows-latest") return "runner " + s.Jobs.Single().Runner;
                    if (s.Contents.Count != 2 || s.Contents[0] != "Keep hand-captured screenshots") return "contents: " + string.Join(" | ", s.Contents);
                    if (BuildWatch.Left(s, now) is not TimeSpan left || left != TimeSpan.FromMinutes(30)) return "estimate left " + BuildWatch.Left(s, now);
                    if (s.Console != BuildWatch.ConsoleState.NeedsSignIn) return "console state " + s.Console;
                    return null;
                });

                await CheckAsync("update coming soon: a failed run leads with its first problem and names the failing step", async () =>
                {
                    UseFixture(ComingSoonFixture("1.0.76", "completed", "failure", "completed", "failure", annotation: true), now);
                    var s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.Failed) return "state was " + s.State;
                    if (s.Problems.Count == 0 || s.Problems[0].Level != "failure") return "first problem was " + s.Problems.FirstOrDefault()?.Level;
                    if (s.Problems[0].Step != "Sweep every surface" || s.Problems[0].Line != 10) return $"problem step {s.Problems[0].Step} line {s.Problems[0].Line}";
                    if (s.Stages.First(x => x.Key == "build").State != BuildWatch.StepState.Failed) return "build stage not failed";
                    return null;
                });

                await CheckAsync("update coming soon: stalled, replaced, published, offline and nothing-in-flight each say their own thing", async () =>
                {
                    UseFixture(ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now.AddMinutes(30));
                    var s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.Stalled || !(s.Note ?? "").Contains("No stage has changed")) return "stalled: " + s.State + " " + s.Note;

                    UseFixture(ComingSoonFixture("1.0.76", "completed", "cancelled", "completed", "cancelled"), now);
                    s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.Replaced) return "replaced: " + s.State;

                    UseFixture(ComingSoonFixture("1.0.77", "completed", "success", "completed", "success"), now);
                    s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.Published || s.Coming != new Version(1, 0, 77)) return "published: " + s.State + " " + s.Coming;

                    UseFixture(ComingSoonFixture("1.0.76", "completed", "success", "completed", "success"), now);
                    s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.None || s.Visible) return "nothing in flight should hide the block, was " + s.State;

                    UseFixture(ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now);
                    await BuildWatch.RefreshAsync(installed);
                    BuildWatch.FetchForTest = _ => Task.FromResult<string>(null);   // the connection drops
                    s = await BuildWatch.RefreshAsync(installed);
                    if (s.State != BuildWatch.Overall.Offline || s.Stages.Count != 6) return "offline should keep the last stages, was " + s.State + " with " + s.Stages.Count;
                    return null;
                });

                await CheckAsync("update coming soon: with a newer build queued, it follows the one that publishes next and says one is queued", async () =>
                {
                    UseFixture(ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null, queuedNewer: true), now);
                    var s = await BuildWatch.RefreshAsync(installed);
                    if (s.RunId != 900) return "followed run " + s.RunId;
                    if (s.Coming != new Version(1, 0, 77)) return "coming version " + s.Coming;
                    if (!(s.Note ?? "").Contains("1 more build is queued")) return "note: " + s.Note;
                    return null;
                });

                await CheckAsync("update coming soon: each stage carries the real times of its steps", async () =>
                {
                    UseFixture(ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now);
                    var s = await BuildWatch.RefreshAsync(installed);
                    var build = s.Stages.First(x => x.Key == "build");
                    if (build.Started != DateTimeOffset.Parse("2026-12-07T10:00:30Z") || build.Ended != null) return $"build stage times {build.Started} to {build.Ended}";
                    if (s.Stages.First(x => x.Key == "package").Started != null) return "a waiting stage had a start time";
                    var line = ControlCentreWindow.StageTime(build, now);
                    if (line == null || !line.EndsWith("running 9 min", StringComparison.Ordinal)) return "stage line: " + line;
                    UseFixture(ComingSoonFixture("1.0.76", "completed", "failure", "completed", "failure"), now);
                    s = await BuildWatch.RefreshAsync(installed);
                    var done = s.Stages.FirstOrDefault(x => x.Key == "build");
                    if (done == null) return "no build stage on a finished run";
                    if (done.Ended == null || !(ControlCentreWindow.StageTime(done, now) ?? "").Contains(", took ")) return "a finished stage did not say how long it took";
                    return null;
                });

                await CheckAsync("update coming soon: problem filter chips narrow the list, and a narrow window stacks the stages", async () =>
                {
                    UseFixture(ComingSoonFixture("1.0.76", "completed", "failure", "completed", "failure", annotation: true), now);
                    await BuildWatch.RefreshAsync(installed);
                    var cc = new ControlCentreWindow { Width = 1180, Height = 820 };
                    Window narrow = null;
                    try
                    {
                        cc._comingProblemsOpen = true; cc._comingProblemFilter = "warning";
                        var block = cc.ComingSoonBlock();
                        if (block == null) return "no block for a failed build";
                        narrow = new Window { Width = 380, Height = 900, Content = new ScrollViewer { Content = block }, ShowActivated = false, WindowStyle = WindowStyle.None, Left = -4000, Top = 0 };
                        narrow.Show(); await Wave6Flows.Settle(narrow, 500);
                        var texts = Descend<TextBlock>(block).Select(t => t.Text).ToList();
                        if (!texts.Contains("No problems of this kind.")) return "the warning filter did not empty the list";
                        if (texts.Contains("The every-surface sweep found 2 problems")) return "the error still showed under the warning filter";
                        var grid = Descend<UniformGrid>(block).FirstOrDefault(g => g.Rows == 0 && g.Children.Count == 6);
                        if (grid == null) return "stage grid not found";
                        if (grid.Columns != 1) return "a 380 px window kept " + grid.Columns + " stage columns";
                        narrow.Width = 1000; await Wave6Flows.Settle(narrow, 400);
                        if (grid.Columns != 2) return "a wide window had " + grid.Columns + " stage columns";
                        return null;
                    }
                    finally { narrow?.Close(); cc.Close(); }
                });

                Check("update coming soon: following a build never downloads, installs or changes the updater", () =>
                {
                    if (launched != 0) return $"the installer was launched {launched} times";
                    if (AutoUpdater.State != phaseBefore) return "the updater phase changed to " + AutoUpdater.State;
                    return null;
                });
            }
            finally
            {
                AutoUpdater.LaunchForTest = savedLaunch;
                BuildWatch.ResetForTest();
            }
        }
    }
}
