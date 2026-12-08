using System;
using System.IO;
using System.Linq;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// The appliance image target without Docker: the kit is inside the app, the Compose file it boots holds no secret
        /// and never joins a network by itself, unsafe settings are refused, the scripts are written with the line endings
        /// Linux needs, and the image sums are read back. The real build and test boot run in the Appliance image workflow.
        /// </summary>
        private static void WebApplianceChecks(string dir)
        {
            Check("appliance: the kit is inside the app, with the assembler, the test boot and the sign-in page", () =>
            {
                var kit = SiteAppliance.KitFiles();
                foreach (var need in new[] { "kit/Dockerfile", "kit/assemble.sh", "kit/boot-test.sh", "kit/compose.template.yaml", "kit/tailscale-login/main.go", "kit/tailscale-login/page.html", "kit/tailscale-login/app.js", "kit/tailscale-login/go.mod", "kit/tailscale-login/Dockerfile" })
                    if (!kit.ContainsKey(need)) return "missing " + need + "; have " + string.Join(", ", kit.Keys.Take(12));
                if (SiteAppliance.KitTag() != SiteAppliance.KitTag() || SiteAppliance.KitTag().Length != 12) return "the kit fingerprint is not stable";
                return null;
            });

            Check("appliance: the Compose file it boots is filled in, holds no secret and never joins a network by itself", () =>
            {
                var p = SiteStore.Blank("selftest-appliance");
                p.Title = "Harbour \"Café\"";
                var y = SiteAppliance.Compose(p, "abc123def456");
                if (y.Contains("{{")) return "a placeholder was left";
                foreach (var need in new[] { "image: " + SiteAppliance.SiteImage(p), "image: " + SiteAppliance.TailscaleImage, "image: monitoring-tools-sign-in:abc123def456", "\"" + p.Port + ":80\"", "LOGIN_PORT: \"8099\"", "TS_HOSTNAME: \"selftest-appliance\"", "APP_NAME: \"Harbour \\\"Café\\\"\"", "tailscale-state:/var/lib/tailscale" })
                    if (!y.Contains(need)) return "missing " + need;
                var low = y.ToLowerInvariant();
                foreach (var never in new[] { "authkey", "auth_key", "ts_authkey", "tailscale up", "funnel", "serve" })
                    if (low.Contains(never)) return "the Compose file mentions " + never;
                if (!y.Contains("entrypoint: [\"tailscaled\"")) return "Tailscale does not run tailscaled alone";
                return null;
            });

            Check("appliance: unsafe or impossible settings are refused before anything is built", () =>
            {
                var p = SiteStore.Blank("selftest-appliance");
                if (SiteAppliance.Validate(p) is string ok) return "the defaults were refused: " + ok;
                foreach (var (name, change) in new (string, Action)[]
                {
                    ("the site's own port", () => p.Appliance.LoginPort = p.Port),
                    ("port 0", () => p.Appliance.LoginPort = 0),
                    ("a device name with a space", () => p.Appliance.Device = "my site"),
                    ("a device name with a semicolon", () => p.Appliance.Device = "a;reboot"),
                    ("a device name starting with a dash", () => p.Appliance.Device = "-x"),
                    ("a 1 GB disk", () => p.Appliance.SizeMb = 1024),
                    ("no format", () => { p.Appliance.Raw = p.Appliance.Vhdx = p.Appliance.Qcow2 = false; }),
                })
                {
                    p.Appliance = new ApplianceSettings();
                    change();
                    if (SiteAppliance.Validate(p) == null) return "accepted " + name;
                }
                p.Appliance = new ApplianceSettings { Raw = false, Vhdx = true, Qcow2 = false };
                if (SiteAppliance.FormatsOf(p.Appliance) != "vhdx") return "formats: " + SiteAppliance.FormatsOf(p.Appliance);
                return null;
            });

            Check("appliance: the kit is written with Linux line endings, and image sums are read back", () =>
            {
                var folder = Path.Combine(dir, "appliance-kit");
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
                SiteAppliance.WriteKit(folder);
                var sh = File.ReadAllText(Path.Combine(folder, "kit", "assemble.sh"));
                if (sh.Contains('\r')) return "assemble.sh has Windows line endings, which bash refuses";
                if (!sh.StartsWith("#!/bin/bash")) return "assemble.sh lost its first line";
                var outDir = Path.Combine(dir, "appliance-out");
                Directory.CreateDirectory(outDir);
                File.WriteAllText(Path.Combine(outDir, "site-3.vhdx"), "x");
                File.WriteAllText(Path.Combine(outDir, "SHA256SUMS"), new string('a', 64) + "  site-3.vhdx\n" + new string('b', 64) + "  site-3.qcow2\nnot a sum line\n");
                var sums = SiteAppliance.ReadSums(outDir);
                if (sums.Count != 1 || sums[0].Sha256 != new string('a', 64) || !sums[0].Path.EndsWith("site-3.vhdx")) return "read " + sums.Count + " sums";
                return null;
            });

            Check("appliance: the target needs Docker, then plans the chosen formats and the test boot", () =>
            {
                var p = SiteStore.Blank("selftest-appliance");
                var off = SiteDeploy.Targets(p, dockerReady: false).First(t => t.Id == SiteDeploy.Appliance);
                if (string.IsNullOrWhiteSpace(off.Blocked)) return "offered without Docker";
                p.Appliance = new ApplianceSettings { Raw = true, Vhdx = false, Qcow2 = true, LoginPort = 8111 };
                var on = SiteDeploy.Targets(p, dockerReady: true).First(t => t.Id == SiteDeploy.Appliance);
                if (on.Blocked != null) return "refused with Docker: " + on.Blocked;
                var plan = string.Join("\n", on.Plan);
                if (!plan.Contains("raw, QCOW2") || plan.Contains("VHDX")) return "the plan does not follow the formats: " + plan;
                if (!plan.Contains("8111") || !plan.Contains("Boot it in a test machine")) return "the plan does not name the test boot and its port";
                if (SiteDeploy.StagesFor(SiteDeploy.Appliance).Length != 6) return "stage list";
                return null;
            });
        }
    }
}
