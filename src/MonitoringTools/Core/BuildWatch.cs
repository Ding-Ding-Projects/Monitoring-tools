using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core
{
    /// <summary>
    /// Watches the public release workflow record so the Updates card can say "Update coming soon" while a newer
    /// build is being made. Read only: it never downloads, installs or restarts anything, sends no account data,
    /// and uses conditional requests so an unchanged record does not use up GitHub's unsigned-in request limit.
    /// </summary>
    public static class BuildWatch
    {
        public const string Repo = "Ding-Ding-Projects/Monitoring-tools";
        public const string WorkflowName = "Build and release";
        internal const string Api = "https://api.github.com/repos/" + Repo;

        /// <summary>No stage change for this long counts as stalled.</summary>
        public static readonly TimeSpan StallAfter = TimeSpan.FromMinutes(20);

        public enum Overall { None, InFlight, Stalled, Failed, Replaced, Published, Offline, Unknown }
        public enum StepState { Waiting, Running, Done, Failed, Skipped }
        public enum ConsoleState { Streaming, NeedsSignIn, Delayed, Truncated, Unavailable }

        public sealed record Step(int Number, string Name, StepState State, DateTimeOffset? Started, DateTimeOffset? Ended);
        public sealed record Job(long Id, string Name, StepState State, string Runner, DateTimeOffset? Started, DateTimeOffset? Ended, IReadOnlyList<Step> Steps, string Url);
        public sealed record Stage(string Key, string Name, StepState State, DateTimeOffset? Started = null, DateTimeOffset? Ended = null);
        public sealed record Problem(string Level, string Job, string Step, int? Line, string Message, string Url, DateTimeOffset? At);

        public sealed class Snapshot
        {
            public Overall State { get; init; } = Overall.None;
            public Version Coming { get; init; }
            public long RunId { get; init; }
            public string RunUrl { get; init; }
            public string HeadSha { get; init; }
            public DateTimeOffset? Started { get; init; }
            public DateTimeOffset? LastChange { get; init; }
            public TimeSpan? Estimate { get; init; }
            public IReadOnlyList<Stage> Stages { get; init; } = Array.Empty<Stage>();
            public IReadOnlyList<Job> Jobs { get; init; } = Array.Empty<Job>();
            public IReadOnlyList<Problem> Problems { get; init; } = Array.Empty<Problem>();
            public IReadOnlyList<string> Contents { get; init; } = Array.Empty<string>();
            public ConsoleState Console { get; init; } = ConsoleState.NeedsSignIn;
            public string Note { get; init; }

            public int Count(StepState s) => Jobs.Count(j => j.State == s);
            /// <summary>Share of stages finished, from real stage changes only.</summary>
            public double Fraction => Stages.Count == 0 ? 0 : Stages.Count(s => s.State is StepState.Done or StepState.Skipped) / (double)Stages.Count;
            public bool Visible => State != Overall.None;
        }

        public static Snapshot Current { get; private set; } = new();
        public static event Action Changed;

        /// <summary>Tests replace the network with canned responses keyed by URL path.</summary>
        internal static Func<string, Task<string>> FetchForTest;
        internal static Func<DateTimeOffset> NowForTest;
        private static DateTimeOffset Now => NowForTest?.Invoke() ?? DateTimeOffset.UtcNow;

        private static readonly SemaphoreSlim Gate = new(1, 1);
        private static readonly Dictionary<string, (string Etag, string Body)> Cache = new();
        private static readonly Dictionary<string, IReadOnlyList<string>> ContentsCache = new();
        private static TimeSpan? _estimate;
        private static DateTimeOffset _estimateAt;

        internal static void ResetForTest()
        {
            Current = new Snapshot(); Cache.Clear(); ContentsCache.Clear(); _estimate = null; FetchForTest = null; NowForTest = null;
        }

        /// <summary>Reads the record once and raises <see cref="Changed"/> when the picture changes.</summary>
        public static async Task<Snapshot> RefreshAsync(Version installed)
        {
            if (!await Gate.WaitAsync(0)) return Current;
            try
            {
                Snapshot next;
                try { next = await BuildAsync(installed); }
                catch (HttpRequestException) { next = Keep(Overall.Offline, "No connection, so the build cannot be followed right now."); }
                catch (TaskCanceledException) { next = Keep(Overall.Offline, "The build record did not answer in time."); }
                catch (AutoUpdater.RateLimited) { next = Keep(Overall.Unknown, "GitHub's limit for unsigned-in checks is used up, so progress is unknown for now."); }
                catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
                { next = Keep(Overall.Unknown, "The build record could not be read, so progress is unknown."); }
                Current = next;
                Changed?.Invoke();
                return next;
            }
            finally { Gate.Release(); }
        }

        /// <summary>Offline and unknown keep the last known stages so nothing jumps; with nothing known the block hides.</summary>
        private static Snapshot Keep(Overall state, string note)
        {
            var c = Current;
            if (c.State is Overall.None or Overall.Published) return new Snapshot { State = Overall.None };
            return new Snapshot
            {
                State = state, Note = note, Coming = c.Coming, RunId = c.RunId, RunUrl = c.RunUrl, HeadSha = c.HeadSha, Started = c.Started,
                LastChange = c.LastChange, Estimate = c.Estimate, Stages = c.Stages, Jobs = c.Jobs, Problems = c.Problems, Contents = c.Contents,
                Console = ConsoleState.Unavailable,
            };
        }

        private static async Task<Snapshot> BuildAsync(Version installed)
        {
            var latestTag = await LatestTagAsync();
            using var runsDoc = JsonDocument.Parse(await GetAsync("/actions/runs?branch=main&event=push&per_page=6"));
            var runs = runsDoc.RootElement.GetProperty("workflow_runs").EnumerateArray()
                .Where(r => Str(r, "name") == WorkflowName).ToList();
            if (runs.Count == 0) return new Snapshot { State = Overall.None };
            // The oldest unfinished run publishes next (the workflow runs one at a time); newer ones queue behind it.
            var unfinished = runs.Where(r => Str(r, "status") != "completed").ToList();
            var newest = unfinished.Count > 0 ? unfinished[^1] : runs[0];
            var queuedBehind = Math.Max(0, unfinished.Count - 1);
            var status = Str(newest, "status");
            var conclusion = Str(newest, "conclusion");
            var coming = latestTag == null ? new Version(1, 0, 0) : new Version(latestTag.Major, latestTag.Minor, latestTag.Build + 1);

            // The newest run finished and its version is out: nothing is coming.
            if (status == "completed" && conclusion == "success")
            {
                if (latestTag != null && latestTag > installed) return new Snapshot { State = Overall.Published, Coming = latestTag, Note = $"Version {latestTag.ToString(3)} is published." };
                return new Snapshot { State = Overall.None };
            }
            if (status == "completed" && conclusion is "skipped" or "neutral") return new Snapshot { State = Overall.None };

            var runId = newest.GetProperty("id").GetInt64();
            var head = Str(newest, "head_sha");
            var started = Date(newest, "run_started_at") ?? Date(newest, "created_at");
            using var jobsDoc = JsonDocument.Parse(await GetAsync($"/actions/runs/{runId}/jobs?per_page=30"));
            var jobs = jobsDoc.RootElement.GetProperty("jobs").EnumerateArray().Select(ParseJob).ToList();
            var stages = Stages(status, jobs, published: latestTag != null && latestTag >= coming);
            var lastChange = jobs.SelectMany(j => j.Steps).SelectMany(s => new[] { s.Started, s.Ended }).Append(started)
                .Where(t => t != null).Select(t => t.Value).DefaultIfEmpty(Now).Max();

            Overall state;
            string note = null;
            if (status == "completed" && conclusion == "cancelled")
            {
                state = Overall.Replaced; note = "This build was replaced by a newer one.";
            }
            else if (status == "completed")
            {
                state = Overall.Failed; note = $"Version {coming.ToString(3)} did not finish building. The next change starts a new build.";
            }
            else if (Now - lastChange > StallAfter)
            {
                state = Overall.Stalled; note = $"No stage has changed for {(int)(Now - lastChange).TotalMinutes} minutes.";
            }
            else state = Overall.InFlight;
            if (queuedBehind > 0 && state is Overall.InFlight or Overall.Stalled)
                note = (note == null ? "" : note + " ") + (queuedBehind == 1 ? "1 more build is queued after this one." : $"{queuedBehind} more builds are queued after this one.");

            var problems = new List<Problem>();
            foreach (var j in jobs.Where(j => j.State == StepState.Failed || state == Overall.Failed))
                problems.AddRange(await ProblemsAsync(j));
            problems = problems.OrderByDescending(p => p.Level == "failure").ThenByDescending(p => p.At).ToList();

            return new Snapshot
            {
                State = state, Note = note, Coming = coming, RunId = runId, RunUrl = Str(newest, "html_url"), HeadSha = head, Started = started,
                LastChange = lastChange, Estimate = await EstimateAsync(), Stages = stages, Jobs = jobs, Problems = problems,
                Contents = await ContentsAsync(installed, head), Console = ConsoleState.NeedsSignIn,
            };
        }

        /// <summary>Groups the run into the six stages people care about. Every stage state comes from a real step state.</summary>
        /// <summary>Gives a stage the real times of its steps: the first start, and the last end once every step finished.</summary>
        private static Stage Timed(Stage stage, IReadOnlyList<Step> steps)
        {
            var starts = steps.Where(x => x.Started != null).Select(x => x.Started.Value).ToList();
            if (starts.Count == 0) return stage;
            var finished = stage.State is StepState.Done or StepState.Failed or StepState.Skipped;
            var ends = steps.Where(x => x.Ended != null).Select(x => x.Ended.Value).ToList();
            return stage with { Started = starts.Min(), Ended = finished && ends.Count > 0 ? ends.Max() : null };
        }

        internal static IReadOnlyList<Stage> Stages(string runStatus, IReadOnlyList<Job> jobs, bool published)
        {
            var steps = jobs.SelectMany(j => j.Steps).ToList();
            var packaging = steps.Where(s => IsPackaging(s.Name)).ToList();
            var publishing = steps.Where(s => IsPublishing(s.Name)).ToList();
            var building = steps.Except(packaging).Except(publishing).ToList();
            var anyStarted = jobs.Any(j => j.Started != null);
            return new[]
            {
                new Stage("received", "Source received", StepState.Done),
                new Stage("queued", "Waiting its turn", anyStarted ? StepState.Done : runStatus is "queued" or "waiting" or "pending" or "requested" ? StepState.Running : StepState.Done),
                Timed(new Stage("build", "Building and checking", Combine(building, anyStarted)), building),
                Timed(new Stage("package", "Packaging", Combine(packaging, anyStarted)), packaging),
                Timed(new Stage("publish", "Publishing", Combine(publishing, anyStarted)), publishing),
                new Stage("feed", "Update feed moved", published ? StepState.Done : runStatus == "completed" ? StepState.Skipped : StepState.Waiting),
            };
        }

        internal static bool IsPackaging(string name) => name.IndexOf("installer", StringComparison.OrdinalIgnoreCase) >= 0
            || name.IndexOf("package", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Squirrel", StringComparison.OrdinalIgnoreCase) >= 0;
        internal static bool IsPublishing(string name) => name.StartsWith("Post ", StringComparison.Ordinal) || name.IndexOf("release", StringComparison.OrdinalIgnoreCase) >= 0
            || name.IndexOf("publish", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("deploy", StringComparison.OrdinalIgnoreCase) >= 0;

        private static StepState Combine(List<Step> steps, bool anyStarted)
        {
            if (steps.Count == 0) return anyStarted ? StepState.Skipped : StepState.Waiting;
            if (steps.Any(s => s.State == StepState.Failed)) return StepState.Failed;
            if (steps.All(s => s.State is StepState.Done or StepState.Skipped)) return steps.All(s => s.State == StepState.Skipped) ? StepState.Skipped : StepState.Done;
            if (steps.Any(s => s.State is StepState.Running or StepState.Done)) return StepState.Running;
            return StepState.Waiting;
        }

        internal static Job ParseJob(JsonElement j)
        {
            var steps = j.TryGetProperty("steps", out var st) && st.ValueKind == JsonValueKind.Array
                ? st.EnumerateArray().Select(s => new Step(s.GetProperty("number").GetInt32(), Str(s, "name") ?? "", State(Str(s, "status"), Str(s, "conclusion")), Date(s, "started_at"), Date(s, "completed_at"))).ToList()
                : new List<Step>();
            var labels = j.TryGetProperty("labels", out var l) && l.ValueKind == JsonValueKind.Array ? l.EnumerateArray().Select(x => x.GetString()).ToList() : new List<string>();
            return new Job(j.GetProperty("id").GetInt64(), Str(j, "name") ?? "", State(Str(j, "status"), Str(j, "conclusion")),
                labels.FirstOrDefault() ?? Str(j, "runner_name") ?? "unknown", Date(j, "started_at"), Date(j, "completed_at"), steps, Str(j, "html_url"));
        }

        internal static StepState State(string status, string conclusion) => status switch
        {
            "completed" => conclusion switch
            {
                "success" => StepState.Done,
                "skipped" or "neutral" => StepState.Skipped,
                _ => StepState.Failed,
            },
            "in_progress" => StepState.Running,
            _ => StepState.Waiting,
        };

        private static async Task<List<Problem>> ProblemsAsync(Job job)
        {
            var list = new List<Problem>();
            using var doc = JsonDocument.Parse(await GetAsync($"/check-runs/{job.Id}/annotations?per_page=50"));
            foreach (var a in doc.RootElement.EnumerateArray())
            {
                var line = a.TryGetProperty("start_line", out var sl) && sl.ValueKind == JsonValueKind.Number ? sl.GetInt32() : (int?)null;
                var failedStep = job.Steps.FirstOrDefault(s => s.State == StepState.Failed);
                list.Add(new Problem(Str(a, "annotation_level") ?? "notice", job.Name, failedStep?.Name, line, (Str(a, "message") ?? "").Trim(),
                    job.Url ?? Str(a, "blob_href"), job.Ended ?? job.Started));
            }
            if (job.State == StepState.Failed && !list.Any(p => p.Level == "failure"))
            {
                var failedStep = job.Steps.FirstOrDefault(s => s.State == StepState.Failed);
                if (failedStep != null)
                    list.Add(new Problem("failure", job.Name, failedStep.Name, null, $"The step \"{failedStep.Name}\" failed.", job.Url, failedStep.Ended));
            }
            return list;
        }

        /// <summary>Average length of the last few successful builds, refreshed at most once an hour.</summary>
        private static async Task<TimeSpan?> EstimateAsync()
        {
            if (_estimate != null && Now - _estimateAt < TimeSpan.FromHours(1)) return _estimate;
            using var doc = JsonDocument.Parse(await GetAsync("/actions/runs?branch=main&event=push&status=success&per_page=6"));
            var lengths = doc.RootElement.GetProperty("workflow_runs").EnumerateArray()
                .Where(r => Str(r, "name") == WorkflowName)
                .Select(r => (Date(r, "updated_at") - (Date(r, "run_started_at") ?? Date(r, "created_at"))))
                .Where(t => t != null && t.Value > TimeSpan.Zero).Select(t => t.Value).ToList();
            _estimateAt = Now;
            _estimate = lengths.Count == 0 ? null : TimeSpan.FromSeconds(lengths.Average(t => t.TotalSeconds));
            return _estimate;
        }

        /// <summary>Time left from the estimate, never below zero; null when there is no history to estimate from.</summary>
        public static TimeSpan? Left(Snapshot s, DateTimeOffset now)
        {
            if (s.Estimate == null || s.Started == null) return null;
            var left = s.Estimate.Value - (now - s.Started.Value);
            return left < TimeSpan.Zero ? TimeSpan.Zero : left;
        }

        /// <summary>Commit subjects between the installed version's tag and the build's commit.</summary>
        private static async Task<IReadOnlyList<string>> ContentsAsync(Version installed, string head)
        {
            if (string.IsNullOrEmpty(head)) return Array.Empty<string>();
            var key = installed.ToString(3) + ".." + head;
            if (ContentsCache.TryGetValue(key, out var cached)) return cached;
            List<string> list;
            try
            {
                using var doc = JsonDocument.Parse(await GetAsync($"/compare/v{installed.ToString(3)}...{head}"));
                list = doc.RootElement.GetProperty("commits").EnumerateArray()
                    .Select(c => (c.GetProperty("commit").GetProperty("message").GetString() ?? "").Split('\n')[0].Trim())
                    .Where(m => m.Length > 0 && !m.StartsWith("Refresh screenshots", StringComparison.Ordinal) && !m.StartsWith("Record v", StringComparison.Ordinal))
                    .Reverse().Take(30).ToList();
            }
            catch (HttpRequestException) { list = new List<string>(); }
            ContentsCache[key] = list;
            return list;
        }

        private static async Task<Version> LatestTagAsync()
        {
            using var doc = JsonDocument.Parse(await GetAsync("/releases/latest"));
            var tag = (Str(doc.RootElement, "tag_name") ?? "").TrimStart('v');
            return Version.TryParse(tag, out var v) ? new Version(v.Major, v.Minor, Math.Max(0, v.Build)) : null;
        }

        /// <summary>Conditional GET: a 304 reuses the cached body and does not count against the limit.</summary>
        private static async Task<string> GetAsync(string path)
        {
            if (FetchForTest != null) return await FetchForTest(path) ?? throw new HttpRequestException("offline (test)");
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("MonitoringTools/" + AutoUpdater.Current.ToString(3));
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            using var req = new HttpRequestMessage(HttpMethod.Get, Api + path);
            if (Cache.TryGetValue(path, out var c) && c.Etag != null) req.Headers.TryAddWithoutValidation("If-None-Match", c.Etag);
            using var resp = await http.SendAsync(req);
            if (resp.StatusCode == HttpStatusCode.NotModified && c.Body != null) return c.Body;
            if ((int)resp.StatusCode is 403 or 429) throw AutoUpdater.RateLimited.From(resp);
            resp.EnsureSuccessStatusCode();
            var body = await resp.Content.ReadAsStringAsync();
            Cache[path] = (resp.Headers.ETag?.ToString(), body);
            return body;
        }

        private static string Str(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        private static DateTimeOffset? Date(JsonElement e, string name) => Str(e, name) is string s && DateTimeOffset.TryParse(s, out var d) ? d : null;
    }
}
