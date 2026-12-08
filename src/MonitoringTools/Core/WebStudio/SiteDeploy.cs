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
        public static readonly string[] HostStageNames = { "Export the site", "Check the server", "Copy to the server", "Build and start it", "Check health", "Live" };

        public static string[] StagesFor(string target) => target == Host ? HostStageNames : target == Appliance ? SiteAppliance.StageNames : target == Aws ? SiteAws.StageNames : target == AwsImage ? SiteAws.ImageStageNames : StageNames;

        public static IReadOnlyList<DeployTarget> Targets(SiteProject p, bool dockerReady, HostMachine host = null, string awsCli = null)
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
                    Description = "Copies the site to your own server and starts it there with Docker Compose. The host key is checked before anything runs.",
                    Blocked = host == null ? (SiteHosts.All.Count == 0 ? "Add a hosting machine first, then pass its five checks." : "Choose a hosting machine that passed its five checks.")
                            : !host.Ready ? "Check " + host.Name + " again: it has not passed all five checks." : null,
                    Plan = host == null
                        ? new[] { "Add a hosting machine: address, user, port and folder", "Approve its host key by fingerprint", "Pass five read-only checks", "Then deploy in one click" }
                        : new[]
                        {
                            "Export version " + p.Version + " and pack it",
                            "Check " + host.Name + ": reach it, compare the host key with the one approved, sign in with your key",
                            "Copy it to " + SiteHosts.ReleaseFolder(host, p) + " on " + host.Address + "; earlier versions stay there for roll back",
                            "Build and start it with Docker Compose on port " + p.Port + " (project mt-site-" + SiteGenerator.Slug(p.Name) + ")",
                            "Check health: GET http://" + host.Address + ":" + p.Port + "/health from this computer, up to 10 tries within 60 seconds",
                            "Show the link only after it answers",
                        }
                },
                new DeployTarget
                {
                    Id = Appliance, Name = "Appliance image",
                    Description = "A small bootable system that starts straight into the site, with Tailscale and its private network sign-in page on their own port. Raw, VHDX and QCOW2 images, each boot-tested before it is handed over.",
                    Blocked = dockerReady ? null : "Docker was not found on this computer. Install Docker Desktop, start it, then try again.",
                    Plan = new[]
                    {
                        "Build the site image of version " + p.Version + ", the sign-in page and the appliance kit with Docker",
                        "Save the site, Tailscale and the sign-in page images",
                        "Assemble a minimal Alpine system with Docker and Compose that starts them at boot; no password, key or token goes in",
                        "Write " + string.Join(", ", new[] { (p.Appliance?.Raw ?? true) ? "raw" : null, (p.Appliance?.Vhdx ?? true) ? "VHDX" : null, (p.Appliance?.Qcow2 ?? true) ? "QCOW2" : null }.Where(x => x != null)) + " to " + SiteAppliance.FolderOf(p, p.Version) + " with SHA-256 sums",
                        "Boot it in a test machine inside Docker; hand it over only after the site and the sign-in page on port " + (p.Appliance?.LoginPort ?? 8099) + " answer",
                    }
                },
                new DeployTarget
                {
                    Id = Aws, Name = "AWS container service", Billed = true,
                    Description = "Pushes to a container registry, runs on Fargate behind a load balancer and hands back the link once it answers. A guided wizard signs in with the AWS command line and confirms the account first.",
                    Blocked = !dockerReady ? "Docker was not found on this computer. Install Docker Desktop, start it, then try again."
                            : awsCli == null ? "The AWS command line was not found. Install it (winget install Amazon.AWSCLI), then try again." : null,
                    Plan = new[] { "Sign in with the AWS command line in its own browser page, and confirm the account and region", "Push the image to the container registry, immutable, by digest", "Create or update the Fargate service behind a load balancer; its tasks accept traffic only from it, internal unless you choose otherwise", "Wait for healthy targets, then hand back the link only after it answers", "Write the build workflow that updates the service on every commit" },
                    BilledResources = new[] { "Application Load Balancer", "Fargate task (0.25 vCPU, 0.5 GB)", "Container registry storage", "Log group (7 day retention)" }
                },
                new DeployTarget
                {
                    Id = AwsImage, Name = "AWS appliance image", Billed = true,
                    Description = "Imports the boot-tested appliance image as a machine image and starts an instance whose security group opens only the site's port. The same guided wizard signs in and confirms the account first.",
                    Blocked = awsCli == null ? "The AWS command line was not found. Install it (winget install Amazon.AWSCLI), then try again."
                            : SiteAws.LatestApplianceImage(p) == null ? "Build the appliance image first (Appliance image, with the raw format), then come back." : null,
                    Plan = new[] { "Sign in with the AWS command line in its own browser page, and confirm the account and region", "Upload the boot-tested appliance image to temporary storage in your account, named before it is created", "Import it as a machine image through AWS's image import, with a role of this app's own", "Launch an instance whose security group opens only port " + p.Port + ", internal unless you choose otherwise", "Wait for boot and health, then hand back the link only after it answers" },
                    BilledResources = new[] { "EC2 instance (" + SiteAws.InstanceType + ")", "EBS volume for the system", "Machine image snapshot", "Temporary storage while the image is imported, removed when you confirm" }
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

        /// <summary>
        /// Deploys the project to a hosting machine over SSH: export, check the server (the approved host key must match),
        /// copy the site into its own release folder, build and start it with Compose, then check health with real requests
        /// from this computer. The link is shown only after it answers; a failed check names the cause.
        /// </summary>
        public static async Task<SiteDeployment> DeployHostAsync(SiteProject p, HostMachine h, Action<int, string> stage, Action<string> log, CancellationToken ct)
        {
            var started = DateTime.Now;
            var rec = new SiteDeployment { Version = p.Version, Target = Host, HostId = h.Id, At = started };
            var folder = Path.Combine(SiteStore.FolderOf(p), "build");
            var project = "mt-site-" + SiteGenerator.Slug(p.Name);
            var release = SiteHosts.ReleaseFolder(h, p);
            try
            {
                stage(0, "running"); log("export  version " + p.Version + " → " + folder);
                SiteStore.SaveVersion(p);
                SiteStore.Export(p, folder);
                var packed = SiteHosts.Pack(folder);
                log("pack    " + packed.Length.ToString("N0") + " bytes");
                stage(0, "done");

                stage(1, "running");
                var check = await SiteHosts.CheckAsync(h, (i, state, note) => { if (state != HostCheckState.Running) log("check   " + SiteHosts.CheckNames[i] + ": " + (state == HostCheckState.Passed ? "passed" : state == HostCheckState.NeedsApproval ? "needs approval" : "failed") + (string.IsNullOrEmpty(note) ? "" : " · " + note)); }, ct);
                if (check.State != HostCheckState.Passed)
                {
                    h.Ready = false; h.CheckedAt = DateTime.Now; h.CheckNote = check.Note; SiteHosts.Put(h);
                    stage(1, "failed");
                    return Fail(rec, started, check.KeyChanged ? "The host key of " + h.Name + " changed since it was approved, so nothing was sent. Open the machine to compare and decide." : check.Note);
                }
                stage(1, "done");

                stage(2, "running"); log("copy    → " + h.Label + "  " + release);
                var copy = await SiteHosts.CopyAsync(h, packed, release, ct);
                foreach (var l in (copy.Out ?? "").Split('\n').Where(x => x.Trim().Length > 0)) log("        " + l.Trim());
                if (copy.Code != 0) { stage(2, "failed"); return Fail(rec, started, "The copy to " + h.Name + " did not finish (ssh exited " + copy.Code + "). The log above says why."); }
                stage(2, "done");

                stage(3, "running");
                var up = "cd " + release + " && docker compose -p " + project + " up -d --build --remove-orphans";
                log("ssh     " + up);
                var r = await Task.Run(() => SiteHosts.Ssh(h, up, 15 * 60 * 1000), ct);
                foreach (var l in (r.Out ?? "").Split('\n').Where(x => x.Trim().Length > 0)) log("        " + l.Trim());
                if (r.Code != 0) { stage(3, "failed"); return Fail(rec, started, "Docker Compose on " + h.Name + " did not start it (exit " + r.Code + "). The port may be in use there."); }
                stage(3, "done");

                stage(4, "running");
                var url = "http://" + (h.Address.Contains(':') ? "[" + h.Address + "]" : h.Address) + ":" + p.Port + "/";
                using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
                {
                    for (int i = 1; i <= 10; i++)
                    {
                        ct.ThrowIfCancellationRequested();
                        try
                        {
                            var sw = Stopwatch.StartNew();
                            var resp = await http.GetAsync(url + "health", ct);
                            log("health  GET " + url + "health  " + (int)resp.StatusCode + "  " + sw.ElapsedMilliseconds + " ms  (" + i + "/10)");
                            if (resp.IsSuccessStatusCode)
                            {
                                stage(4, "done"); stage(5, "done");
                                rec.Ok = true; rec.Url = url; rec.Seconds = (DateTime.Now - started).TotalSeconds;
                                rec.Note = h.Name + " answered " + (int)resp.StatusCode + " in " + sw.ElapsedMilliseconds + " ms";
                                log("live    " + url);
                                return rec;
                            }
                        }
                        catch (Exception ex) when (!(ex is OperationCanceledException && ct.IsCancellationRequested)) { log("health  waiting  (" + i + "/10): " + ex.Message); }
                        await Task.Delay(6000, ct);
                    }
                }
                // Tell a firewall apart from a site that never started: ask the server itself.
                var inside = await Task.Run(() => SiteHosts.Ssh(h, "wget -qO- http://127.0.0.1:" + p.Port + "/health || curl -fsS http://127.0.0.1:" + p.Port + "/health", 30000), ct);
                stage(4, "failed");
                return Fail(rec, started, inside.Code == 0
                    ? "It answers on " + h.Name + " itself, but not from this computer: a firewall on the server or the network may block port " + p.Port + "."
                    : "The site never answered GET /health within 60 seconds, from here or on " + h.Name + " itself.");
            }
            catch (OperationCanceledException) { return Fail(rec, started, "Cancelled. Anything already started on " + h.Name + " keeps running until you stop it."); }
            catch (Exception ex) { return Fail(rec, started, ex.Message); }
        }

        /// <summary>Stops and removes the containers this studio started for the project on a hosting machine; release folders stay.</summary>
        public static Task<(int Code, string Out)> StopHostAsync(SiteProject p, HostMachine h) =>
            Task.Run(() => SiteHosts.Ssh(h, "docker compose -p mt-site-" + SiteGenerator.Slug(p.Name) + " down", 120000));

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
