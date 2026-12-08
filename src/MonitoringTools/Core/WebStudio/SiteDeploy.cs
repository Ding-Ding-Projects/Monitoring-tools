using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>One place a site can be deployed to, with what it does and whether it can run on this computer now.</summary>
    public sealed class DeployTarget
    {
        public string Id, Name, Description;
        public bool Billed;
        /// <summary>Null when the target can deploy now; otherwise the exact reason it cannot.</summary>
        public string Blocked;
        public string[] Plan;
        public string[] BilledResources = Array.Empty<string>();
    }

    public sealed class DeployStage
    {
        public string Name;
        public string State = "waiting";   // waiting, running, done, failed
        public TimeSpan Took;
    }

    /// <summary>
    /// One-click deployment of a web studio project. This computer is a real target: the site is exported, built into an
    /// image with Docker, started with Compose and checked with real requests before its link is shown; every deployed
    /// version is kept for roll back. Targets that cannot run here stay listed with the exact reason, never shown as done.
    /// </summary>
    public static class SiteDeploy
    {
        public const string Local = "local", Host = "host", Appliance = "appliance", Aws = "aws", AwsImage = "awsimage";
        public static readonly string[] StageNames = { "Export the site", "Build the image", "Start it", "Check health", "Live" };

        public static IReadOnlyList<DeployTarget> Targets(SiteProject p, bool dockerReady)
        {
            var later = "Not available in this version yet. It is designed and on the roadmap; nothing is created until it is built and tested.";
            return new[]
            {
                new DeployTarget
                {
                    Id = Local, Name = "This computer",
                    Description = "Builds the image and runs it with Docker Compose here. Reachable at the address shown after the health check.",
                    Blocked = dockerReady ? null : "Docker was not found on this computer. Install Docker Desktop, start it, then try again.",
                    Plan = new[]
                    {
                        "Export version " + p.Version + " to " + Path.Combine(SiteStore.FolderOf(p), "build"),
                        "Build the image monitoring-tools-site-" + SiteGenerator.Slug(p.Name) + ":" + p.Version + " with Docker",
                        "Start it with Docker Compose on port " + p.Port + " (the project name keeps it apart from your other containers)",
                        "Check health: GET /health, up to 10 tries within 60 seconds",
                        "Show the link only after it answers",
                    }
                },
                new DeployTarget
                {
                    Id = Host, Name = "A hosting machine over SSH",
                    Description = "Copies the image to your own server and starts it there. The host key is checked before anything runs.",
                    Blocked = later, Plan = new[] { "Build the image", "Approve the host key", "Copy and start it on the server", "Check health and show the link" }
                },
                new DeployTarget
                {
                    Id = Appliance, Name = "Appliance image",
                    Description = "A small bootable system that starts straight into the site, with private network sign-in on its own port.",
                    Blocked = later, Plan = new[] { "Build the image", "Assemble the appliance image with the private network sign-in page", "Write the image files with their SHA-256 sums", "Boot it in a test machine and check health" }
                },
                new DeployTarget
                {
                    Id = Aws, Name = "AWS container service", Billed = true,
                    Description = "Pushes to a container registry, runs on Fargate behind a load balancer and hands back the link once it answers.",
                    Blocked = later,
                    Plan = new[] { "Sign in with the AWS command line in its own browser page", "Push the image to the container registry", "Create or update the Fargate service behind an internal load balancer", "Wait for health, then hand back the link", "Add the build workflow to the repository" },
                    BilledResources = new[] { "Application Load Balancer", "Fargate task", "Container registry storage", "Log group" }
                },
                new DeployTarget
                {
                    Id = AwsImage, Name = "AWS appliance image", Billed = true,
                    Description = "Imports the appliance image as a machine image and starts an instance that opens only the site's port.",
                    Blocked = later,
                    Plan = new[] { "Sign in with the AWS command line", "Upload and import the appliance image", "Launch an instance that opens only the site's port", "Wait for boot and health, then hand back the link" },
                    BilledResources = new[] { "EC2 instance", "EBS volume", "Image storage" }
                },
            };
        }

        public static bool DockerReady() => DockerActions.DockerAvailable();

        /// <summary>
        /// Deploys the project to this computer. Progress goes to <paramref name="stage"/> (index, state) and every output
        /// line to <paramref name="log"/>. Returns the deployment record, successful or not; a failed health check leaves the
        /// earlier version's record untouched.
        /// </summary>
        public static async Task<SiteDeployment> DeployLocalAsync(SiteProject p, Action<int, string> stage, Action<string> log, CancellationToken ct)
        {
            var started = DateTime.Now;
            var rec = new SiteDeployment { Version = p.Version, Target = Local, At = started };
            var folder = Path.Combine(SiteStore.FolderOf(p), "build");
            var project = "mt-site-" + SiteGenerator.Slug(p.Name);
            try
            {
                stage(0, "running"); log("export  version " + p.Version + " → " + folder);
                SiteStore.SaveVersion(p);
                SiteStore.Export(p, folder);
                stage(0, "done");

                stage(1, "running");
                int code = await Run("compose -p " + project + " build", folder, log, ct);
                if (code != 0) { stage(1, "failed"); return Fail(rec, started, "The image did not build (docker exited " + code + "). The log above says why."); }
                stage(1, "done");

                stage(2, "running");
                code = await Run("compose -p " + project + " up -d", folder, log, ct);
                if (code != 0) { stage(2, "failed"); return Fail(rec, started, "The container did not start (docker exited " + code + "). The port may be in use."); }
                stage(2, "done");

                stage(3, "running");
                var url = "http://127.0.0.1:" + p.Port + "/";
                using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
                {
                    for (int i = 1; i <= 10; i++)
                    {
                        ct.ThrowIfCancellationRequested();
                        try
                        {
                            var sw = Stopwatch.StartNew();
                            var r = await http.GetAsync(url + "health", ct);
                            log("health  GET /health  " + (int)r.StatusCode + "  " + sw.ElapsedMilliseconds + " ms  (" + i + "/10)");
                            if (r.IsSuccessStatusCode)
                            {
                                stage(3, "done"); stage(4, "done");
                                rec.Ok = true; rec.Url = url; rec.Seconds = (DateTime.Now - started).TotalSeconds;
                                rec.Note = "answered " + (int)r.StatusCode + " in " + sw.ElapsedMilliseconds + " ms";
                                log("live    " + url);
                                return rec;
                            }
                        }
                        catch (Exception ex) when (!(ex is OperationCanceledException && ct.IsCancellationRequested)) { log("health  waiting  (" + i + "/10): " + ex.Message); }
                        await Task.Delay(6000, ct);
                    }
                }
                stage(3, "failed");
                return Fail(rec, started, "The site never answered GET /health within 60 seconds.");
            }
            catch (OperationCanceledException) { return Fail(rec, started, "Cancelled. Anything already started keeps running until you stop it."); }
            catch (Exception ex) { return Fail(rec, started, ex.Message); }
        }

        /// <summary>Stops and removes the containers this studio started for the project; images and other containers are left alone.</summary>
        public static Task<int> StopLocalAsync(SiteProject p, Action<string> log) =>
            Run("compose -p mt-site-" + SiteGenerator.Slug(p.Name) + " down", Path.Combine(SiteStore.FolderOf(p), "build"), log, CancellationToken.None);

        private static SiteDeployment Fail(SiteDeployment rec, DateTime started, string why)
        {
            rec.Ok = false; rec.Note = why; rec.Seconds = (DateTime.Now - started).TotalSeconds;
            return rec;
        }

        private static async Task<int> Run(string args, string dir, Action<string> log, CancellationToken ct)
        {
            log("docker  " + args);
            var psi = new ProcessStartInfo("docker", args)
            {
                WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            };
            using var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
            proc.OutputDataReceived += (s, e) => { if (e.Data != null) log("        " + e.Data); };
            proc.ErrorDataReceived += (s, e) => { if (e.Data != null) log("        " + e.Data); };
            if (!proc.Start()) return -1;
            proc.BeginOutputReadLine(); proc.BeginErrorReadLine();
            try { await proc.WaitForExitAsync(ct); }
            catch (OperationCanceledException) { try { proc.Kill(true); } catch { } throw; }
            return proc.ExitCode;
        }
    }
}
