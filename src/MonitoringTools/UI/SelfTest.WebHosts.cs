using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// Deploying to a hosting machine over SSH, without a server: fingerprints match OpenSSH's, only safe values reach the
        /// command line, a key is approved and forgotten in the studio's own known-hosts file, the site is packed the way tar
        /// on the server reads it, and an unreachable machine stops at the first check. Each would turn red if a typed value
        /// could become an option or a command, or if a key were trusted without approval.
        /// </summary>
        private static async Task WebHostChecksAsync(string dir)
        {
            var scratch = Path.Combine(dir, "web-hosts");
            Directory.CreateDirectory(scratch);
            SiteHosts.RootOverride = scratch;
            SiteHosts.ResetForTest();
            try
            {
                Check("hosting machine: fingerprints match OpenSSH's for a published key", () =>
                {
                    // GitHub's published ED25519 host key and the fingerprint it publishes beside it
                    var fp = SiteHosts.FingerprintOf("AAAAC3NzaC1lZDI1NTE5AAAAIOMqqnkVzrm0SdG6UOoqKLsabgH5C9okWi0dh2l9GKJl");
                    if (fp != "SHA256:+DiY3wvvV6TuJJhbpZisF/zLDA0zPMSvHdkr4UvCOqU") return "got " + fp;
                    if (!SiteHosts.Grouped(fp).StartsWith("+DiY 3wvv V6Tu", StringComparison.Ordinal)) return "grouping: " + SiteHosts.Grouped(fp);
                    return null;
                });

                Check("hosting machine: key lines are read from ssh-keyscan and known-hosts forms, and messages are skipped", () =>
                {
                    var text = "# nas-01.local:22 SSH-2.0-OpenSSH_9.6\n[nas-01.local]:2222 ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIOMqqnkVzrm0SdG6UOoqKLsabgH5C9okWi0dh2l9GKJl\nnas-01.local ssh-rsa not-base64!!\nConnection closed by remote host\n";
                    var keys = SiteHosts.ParseKeys(text);
                    if (keys.Count != 1) return keys.Count + " keys read, expected 1";
                    if (keys[0].Name != "[nas-01.local]:2222" || keys[0].Key.Type != "ssh-ed25519") return "read " + keys[0].Name + " " + keys[0].Key.Type;
                    return null;
                });

                Check("hosting machine: nothing typed can become an SSH option or a shell command", () =>
                {
                    HostMachine M(string addr = "nas-01.local", string user = "deploy", string folder = "~/monitoring-tools-sites", int port = 22) =>
                        new HostMachine { Name = "nas", Address = addr, User = user, Folder = folder, Port = port };
                    foreach (var ok in new[] { M(), M("192.168.1.20"), M("fe80::1"), M(folder: "/srv/sites"), M(port: 2222) })
                        if (SiteHosts.Validate(ok) is string why) return "refused a good machine " + ok.Label + ": " + why;
                    var bad = new[]
                    {
                        M("-oProxyCommand=calc"), M("nas;reboot"), M("nas 01"), M("$(id)"),
                        M(user: "root;id"), M(user: "-l"), M(user: "a b"),
                        M(folder: "~/a b"), M(folder: "~/x/../../etc"), M(folder: "sites"), M(folder: "~/$(id)"), M(folder: "~/x;id"),
                        M(port: 0), M(port: 70000),
                    };
                    foreach (var b in bad)
                        if (SiteHosts.Validate(b) == null) return "accepted " + b.Address + " / " + b.User + " / " + b.Folder + " / " + b.Port;
                    return null;
                });

                Check("hosting machine: ssh signs in with keys only, never prompts and uses the studio's own known hosts", () =>
                {
                    var h = new HostMachine { Name = "nas", Address = "nas-01.local", User = "deploy", Port = 2222 };
                    var a = SiteHosts.SshArgs(h, "docker compose version --short");
                    foreach (var need in new[] { "-p 2222 ", "-o BatchMode=yes", "-o StrictHostKeyChecking=yes", "-o UserKnownHostsFile=\"" + SiteHosts.KnownHosts + "\"", " deploy@nas-01.local ", "\"docker compose version --short\"" })
                        if (!a.Contains(need)) return "missing " + need + " in " + a;
                    if (a.Contains("IdentitiesOnly")) return "a key file was named without one being chosen";
                    var key = Path.Combine(scratch, "id_test");
                    File.WriteAllText(key, "not a real key");
                    h.KeyFile = key;
                    a = SiteHosts.SshArgs(h, "true");
                    if (!a.Contains("-i \"" + key + "\" -o IdentitiesOnly=yes")) return "the chosen key file is not the only one used: " + a;
                    if (SiteHosts.Pattern(h) != "[nas-01.local]:2222") return "known-hosts name " + SiteHosts.Pattern(h);
                    h.Port = 22;
                    if (SiteHosts.Pattern(h) != "nas-01.local") return "known-hosts name on port 22: " + SiteHosts.Pattern(h);
                    return null;
                });

                Check("hosting machine: a key is approved, matched and forgotten only in the studio's known-hosts file", () =>
                {
                    var h = new HostMachine { Name = "nas", Address = "nas-01.local", User = "deploy", Port = 2222 };
                    var other = new HostMachine { Name = "box", Address = "media-box", User = "pi", Port = 22 };
                    if (SiteHosts.Approved(h) != null) return "a key was trusted before approval";
                    var k1 = new HostKey { Type = "ssh-ed25519", Blob = "AAAAC3NzaC1lZDI1NTE5AAAAIOMqqnkVzrm0SdG6UOoqKLsabgH5C9okWi0dh2l9GKJl" };
                    SiteHosts.Approve(other, new HostKey { Type = "ssh-ed25519", Blob = Convert.ToBase64String(new byte[] { 0, 0, 0, 11, 1, 2, 3 }) });
                    SiteHosts.Approve(h, k1);
                    var got = SiteHosts.Approved(h);
                    if (got == null || got.Blob != k1.Blob) return "the approved key was not read back";
                    if (h.Fingerprint != k1.Fingerprint || h.ApprovedAt == null) return "the approval was not recorded on the machine";
                    if (!File.ReadAllText(SiteHosts.KnownHosts).Contains("[nas-01.local]:2222 ssh-ed25519 " + k1.Blob)) return "the known-hosts line is not in OpenSSH's form";
                    SiteHosts.Forget(h);
                    if (SiteHosts.Approved(h) != null) return "the key survived forgetting";
                    if (SiteHosts.Approved(other) == null) return "forgetting one machine removed another's key";
                    if (h.Ready || h.Fingerprint != null) return "a forgotten key left the machine ready";
                    var userKnown = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ssh", "known_hosts");
                    if (string.Equals(Path.GetFullPath(SiteHosts.KnownHosts), Path.GetFullPath(userKnown), StringComparison.OrdinalIgnoreCase)) return "the studio writes the user's own known_hosts";
                    return null;
                });

                Check("hosting machine: the site is packed with forward-slash names that tar on the server reads", () =>
                {
                    var src = Path.Combine(scratch, "pack-src");
                    Directory.CreateDirectory(Path.Combine(src, "public", "menu"));
                    File.WriteAllText(Path.Combine(src, "Dockerfile"), "FROM nginx\n");
                    File.WriteAllText(Path.Combine(src, "public", "menu", "index.html"), "<h1>Menu</h1>");
                    var bytes = SiteHosts.Pack(src);
                    if (bytes.Length < 2 || bytes[0] != 0x1f || bytes[1] != 0x8b) return "not gzip";
                    var names = new List<string>();
                    string menu = null;
                    using (var gz = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress))
                    using (var tar = new System.Formats.Tar.TarReader(gz))
                    {
                        System.Formats.Tar.TarEntry e;
                        while ((e = tar.GetNextEntry()) != null)
                        {
                            names.Add(e.Name);
                            // leaveOpen: the reader skips past this entry's data stream to reach the next entry, so it must stay open
                            if (e.Name == "public/menu/index.html") using (var r = new StreamReader(e.DataStream, Encoding.UTF8, false, 1024, leaveOpen: true)) menu = r.ReadToEnd();
                        }
                    }
                    if (!names.Contains("Dockerfile") || !names.Contains("public/menu/index.html")) return "entries: " + string.Join(", ", names);
                    if (names.Any(n => n.Contains('\\') || n.StartsWith("/"))) return "a name the server's tar would misread: " + string.Join(", ", names);
                    if (menu != "<h1>Menu</h1>") return "the content did not survive";
                    return null;
                });

                Check("hosting machine: the deploy target waits for a ready machine and plans every step against it", () =>
                {
                    var p = SiteStore.Blank("selftest-host");
                    var none = SiteDeploy.Targets(p, dockerReady: false).First(t => t.Id == SiteDeploy.Host);
                    if (string.IsNullOrWhiteSpace(none.Blocked)) return "the host target was offered with no machine";
                    var h = new HostMachine { Name = "nas-01", Address = "nas-01.local", User = "deploy", Port = 22, Folder = "~/monitoring-tools-sites" };
                    var notReady = SiteDeploy.Targets(p, false, h).First(t => t.Id == SiteDeploy.Host);
                    if (string.IsNullOrWhiteSpace(notReady.Blocked)) return "a machine that has not passed its checks was offered";
                    h.Ready = true;
                    var ready = SiteDeploy.Targets(p, false, h).First(t => t.Id == SiteDeploy.Host);
                    if (ready.Blocked != null) return "a ready machine was refused: " + ready.Blocked;
                    var plan = string.Join("\n", ready.Plan);
                    if (!plan.Contains("~/monitoring-tools-sites/selftest-host/v" + p.Version)) return "the plan does not name the release folder: " + plan;
                    if (!plan.Contains("http://nas-01.local:" + p.Port + "/health")) return "the plan does not name the health check";
                    if (SiteDeploy.StagesFor(SiteDeploy.Host).Length != 6 || SiteDeploy.StagesFor(SiteDeploy.Local).Length != 5) return "stage lists";
                    return null;
                });

                await CheckAsync("hosting machine: an unreachable machine stops at the first check and nothing else runs", async () =>
                {
                    var l = new TcpListener(IPAddress.Loopback, 0);
                    l.Start();
                    var port = ((IPEndPoint)l.LocalEndpoint).Port;
                    l.Stop();
                    var h = new HostMachine { Name = "gone", Address = "127.0.0.1", User = "deploy", Port = port };
                    var seen = new List<(int, HostCheckState)>();
                    var res = await SiteHosts.CheckAsync(h, (i, st, note) => { lock (seen) seen.Add((i, st)); }, CancellationToken.None);
                    if (res.State != HostCheckState.Failed) return "state " + res.State;
                    if (seen.Any(x => x.Item1 > 0)) return "a later check ran after the machine could not be reached";
                    if (string.IsNullOrWhiteSpace(res.Note) || !res.Note.Contains(port.ToString())) return "the reason does not name the port: " + res.Note;
                    return null;
                });

                Check("hosting machine: machines are saved without any secret and read back", () =>
                {
                    var h = new HostMachine { Name = "nas-01", Address = "nas-01.local", User = "deploy", Port = 22 };
                    SiteHosts.Put(h);
                    SiteHosts.ResetForTest();
                    var back = SiteHosts.Find(h.Id);
                    if (back == null || back.Address != "nas-01.local") return "not read back";
                    var json = File.ReadAllText(SiteHosts.FilePath).ToLowerInvariant();
                    if (json.Contains("password") || json.Contains("passphrase") || json.Contains("private")) return "the saved file mentions a secret";
                    SiteHosts.Remove(back);
                    if (SiteHosts.Find(h.Id) != null) return "not removed";
                    return null;
                });
            }
            finally
            {
                SiteHosts.RootOverride = null;
                SiteHosts.ResetForTest();
            }
        }
    }
}
