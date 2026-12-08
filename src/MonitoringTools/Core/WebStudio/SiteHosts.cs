using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using MonitoringTools.Minecraft;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>
    /// A server of the user's own that web studio sites are deployed to over SSH. Only what is needed to reach it is kept:
    /// address, user, port, folder, an optional key file path and the approved host key. Sign-in uses the system SSH
    /// client with the user's existing key or agent in batch mode, so nothing ever prompts and no password is stored.
    /// </summary>
    public sealed class HostMachine
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 10);
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string User { get; set; } = "";
        public int Port { get; set; } = 22;
        public string Folder { get; set; } = "~/monitoring-tools-sites";
        /// <summary>A private key file to use and no other; empty uses the SSH agent and the default keys.</summary>
        public string KeyFile { get; set; } = "";
        public string KeyType { get; set; }
        public string Fingerprint { get; set; }
        public DateTime? ApprovedAt { get; set; }
        /// <summary>True only after all five checks passed; the Deploy panel offers only ready machines.</summary>
        public bool Ready { get; set; }
        public DateTime? CheckedAt { get; set; }
        public string CheckNote { get; set; }

        [JsonIgnore] public string Label => User + "@" + Address + ":" + Port;
    }

    public enum HostCheckState { Waiting, Running, Passed, NeedsApproval, Failed }

    /// <summary>A host key as the server sent it, with its SHA-256 fingerprint in OpenSSH's form.</summary>
    public sealed class HostKey
    {
        public string Type, Blob;
        public string Fingerprint => SiteHosts.FingerprintOf(Blob);
    }

    /// <summary>The outcome of the five checks, and for a first contact or a changed key, the key the server sent.</summary>
    public sealed class HostCheckResult
    {
        public HostCheckState State;
        public HostKey Sent;
        public bool KeyChanged;
        public string Note;
        public string DockerVersion, ComposeVersion;
    }

    public static class SiteHosts
    {
        /// <summary>Self-test only: keeps the machines and approved keys in a scratch folder.</summary>
        internal static string RootOverride;
        private static string Root => RootOverride ?? SiteStore.Root;
        public static string FilePath => Path.Combine(Root, "hosts.json");
        /// <summary>The studio's own known-hosts file: approving a key here never changes the user's ~/.ssh/known_hosts.</summary>
        public static string KnownHosts => Path.Combine(Root, "known_hosts");

        /// <summary>The five checks, in the order they run.</summary>
        public static readonly string[] CheckNames = { "Reach the server", "Host key", "Sign in", "Docker with Compose", "Folder is writable" };

        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        private static List<HostMachine> _all;

        public static List<HostMachine> All
        {
            get
            {
                if (_all != null) return _all;
                try { _all = File.Exists(FilePath) ? JsonSerializer.Deserialize<List<HostMachine>>(File.ReadAllText(FilePath), Json) ?? new List<HostMachine>() : new List<HostMachine>(); }
                catch { _all = new List<HostMachine>(); }
                return _all;
            }
        }

        public static HostMachine Find(string id) => All.FirstOrDefault(h => h.Id == id);

        public static void Save()
        {
            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(All, Json));
            File.Move(tmp, FilePath, overwrite: true);
        }

        public static void Put(HostMachine h)
        {
            var i = All.FindIndex(x => x.Id == h.Id);
            if (i >= 0) All[i] = h; else All.Add(h);
            Save();
        }

        public static void Remove(HostMachine h)
        {
            All.RemoveAll(x => x.Id == h.Id);
            Save();
        }

        /// <summary>Self-test only: points the store at another folder's files.</summary>
        internal static void ResetForTest() => _all = null;

        // -------------------------------------------------------------- what is accepted

        private static readonly Regex AddressRx = new Regex(@"^[A-Za-z0-9](?:[A-Za-z0-9.\-:]*[A-Za-z0-9])?$");
        private static readonly Regex UserRx = new Regex(@"^[A-Za-z_][A-Za-z0-9_.\-]{0,31}$");
        private static readonly Regex FolderRx = new Regex(@"^(?:~/|/)[A-Za-z0-9._/\-]*$");

        /// <summary>
        /// Null when the machine can be checked; otherwise what to fix. Every value that reaches the SSH command line or the
        /// server's shell is limited to characters that need no quoting, so nothing typed here can become an option or a command.
        /// </summary>
        public static string Validate(HostMachine h)
        {
            if (string.IsNullOrWhiteSpace(h.Name)) return "Give the machine a name.";
            if (!AddressRx.IsMatch(h.Address ?? "")) return "Type a host name or IP address, such as nas-01.local or 192.168.1.20.";
            if (!UserRx.IsMatch(h.User ?? "")) return "Type the user name to sign in as, such as deploy.";
            if (h.Port < 1 || h.Port > 65535) return "The SSH port is a number from 1 to 65535.";
            if (!FolderRx.IsMatch(h.Folder ?? "") || h.Folder.Split('/').Any(s => s == "..")) return "The folder starts with ~/ or / and uses letters, digits, dots, dashes, underscores and slashes.";
            if (!string.IsNullOrWhiteSpace(h.KeyFile) && !File.Exists(h.KeyFile.Trim())) return "The key file was not found: " + h.KeyFile.Trim();
            return null;
        }

        // -------------------------------------------------------------- host keys

        /// <summary>The known-hosts name for the machine: the bare address on port 22, [address]:port otherwise.</summary>
        public static string Pattern(HostMachine h) => h.Port == 22 ? h.Address : "[" + h.Address + "]:" + h.Port;

        /// <summary>OpenSSH's fingerprint: SHA256: then the unpadded base64 of the SHA-256 of the key blob.</summary>
        public static string FingerprintOf(string blob)
        {
            try { return "SHA256:" + Convert.ToBase64String(SHA256.HashData(Convert.FromBase64String(blob))).TrimEnd('='); }
            catch { return "(not a valid key)"; }
        }

        /// <summary>Splits a fingerprint into groups of four for reading aloud and comparing.</summary>
        public static string Grouped(string fingerprint)
        {
            var body = fingerprint.StartsWith("SHA256:") ? fingerprint.Substring(7) : fingerprint;
            return string.Join(" ", Enumerable.Range(0, (body.Length + 3) / 4).Select(i => body.Substring(i * 4, Math.Min(4, body.Length - i * 4))));
        }

        private static readonly string[] Preference = { "ssh-ed25519", "ecdsa-sha2-nistp256", "ecdsa-sha2-nistp384", "ecdsa-sha2-nistp521", "rsa-sha2-512", "rsa-sha2-256", "ssh-rsa" };

        /// <summary>Key lines in known-hosts or ssh-keyscan form: name, type, base64 blob. Comments and messages are skipped.</summary>
        public static List<(string Name, HostKey Key)> ParseKeys(string text)
        {
            var list = new List<(string, HostKey)>();
            foreach (var raw in (text ?? "").Split('\n'))
            {
                var l = raw.Trim();
                if (l.Length == 0 || l.StartsWith("#")) continue;
                var parts = l.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3 || !(parts[1].StartsWith("ssh-") || parts[1].StartsWith("ecdsa-"))) continue;
                try { Convert.FromBase64String(parts[2]); } catch { continue; }
                list.Add((parts[0], new HostKey { Type = parts[1], Blob = parts[2] }));
            }
            return list;
        }

        private static HostKey Best(IEnumerable<HostKey> keys) =>
            keys.OrderBy(k => { var i = Array.IndexOf(Preference, k.Type); return i < 0 ? 99 : i; }).FirstOrDefault();

        /// <summary>The key approved for this machine, or null on first contact.</summary>
        public static HostKey Approved(HostMachine h)
        {
            if (!File.Exists(KnownHosts)) return null;
            var p = Pattern(h);
            return Best(ParseKeys(File.ReadAllText(KnownHosts)).Where(x => x.Name.Split(',').Contains(p)).Select(x => x.Key));
        }

        /// <summary>Remembers the key the user compared and approved. Only key lines are written, never text the server sent beside them.</summary>
        public static void Approve(HostMachine h, HostKey key)
        {
            Forget(h, keepRecord: true);
            File.AppendAllText(KnownHosts, Pattern(h) + " " + key.Type + " " + key.Blob + "\n");
            h.KeyType = key.Type; h.Fingerprint = key.Fingerprint; h.ApprovedAt = DateTime.Now;
        }

        /// <summary>Forgets the approved key on purpose (after a reinstall), so the next contact asks for approval again.</summary>
        public static void Forget(HostMachine h, bool keepRecord = false)
        {
            if (File.Exists(KnownHosts))
            {
                var p = Pattern(h);
                var keep = File.ReadAllLines(KnownHosts).Where(l => { var n = l.Trim().Split(' ').FirstOrDefault() ?? ""; return !n.Split(',').Contains(p); });
                File.WriteAllLines(KnownHosts, keep);
            }
            if (!keepRecord) { h.KeyType = null; h.Fingerprint = null; h.ApprovedAt = null; h.Ready = false; }
        }

        /// <summary>Reads the key the server sends now. Nothing signs in and nothing is approved.</summary>
        public static (HostKey Key, string Error) Scan(HostMachine h, string type = null)
        {
            var dir = Path.GetDirectoryName(ServerManager.SshExe());
            var keyscan = string.IsNullOrEmpty(dir) ? "ssh-keyscan" : Path.Combine(dir, "ssh-keyscan.exe");
            var r = ServerManager.Run(keyscan, $"-p {h.Port} -T 10 {(type != null ? "-t " + type + " " : "")}{h.Address}", 20000);
            var keys = ParseKeys(r.Out).Select(x => x.Key).Where(k => type == null || k.Type == type || (type == "ssh-rsa" && k.Type.StartsWith("rsa"))).ToList();
            if (keys.Count > 0) return (Best(keys), null);
            // Some newer servers offer only key exchanges the Windows build of ssh-keyscan lacks, while ssh itself can agree
            // one; ssh is asked to record the key into a scratch file, with no sign-in attempted.
            var scratch = Path.Combine(Path.GetTempPath(), "mt-site-hostkey-" + Guid.NewGuid().ToString("N"));
            try
            {
                ServerManager.Run(ServerManager.SshExe(), $"-p {h.Port} -o BatchMode=yes -o StrictHostKeyChecking=accept-new -o UserKnownHostsFile=\"{scratch}\" -o PreferredAuthentications=none -o ConnectTimeout=10 {h.User}@{h.Address} exit", 25000);
                keys = File.Exists(scratch) ? ParseKeys(File.ReadAllText(scratch)).Select(x => x.Key).ToList() : new List<HostKey>();
                if (keys.Count > 0) return (Best(keys), null);
            }
            finally { try { File.Delete(scratch); } catch { } }
            return (null, "The server did not send a host key: " + LastLine(r.Out));
        }

        // -------------------------------------------------------------- running commands there

        /// <summary>The arguments for ssh: key sign-in only, never a prompt, the studio's own strict known-hosts.</summary>
        public static string SshArgs(HostMachine h, string remote)
        {
            var key = string.IsNullOrWhiteSpace(h.KeyFile) ? "" : $"-i \"{h.KeyFile.Trim()}\" -o IdentitiesOnly=yes ";
            return $"-p {h.Port} {key}-o BatchMode=yes -o StrictHostKeyChecking=yes -o UserKnownHostsFile=\"{KnownHosts}\" -o ConnectTimeout=15 -o ServerAliveInterval=15 {h.User}@{h.Address} {ServerManager.WinArg(remote)}";
        }

        public static (int Code, string Out) Ssh(HostMachine h, string remote, int timeoutMs = 60000) =>
            ServerManager.Run(ServerManager.SshExe(), SshArgs(h, remote), timeoutMs);

        /// <summary>The folder for the server's shell. A leading ~/ stays unquoted so the server's shell expands it; the
        /// folder was validated to need no quoting.</summary>
        public static string RemoteFolder(HostMachine h) => h.Folder.TrimEnd('/');

        public static string ReleaseFolder(HostMachine h, SiteProject p) => RemoteFolder(h) + "/" + SiteGenerator.Slug(p.Name) + "/v" + p.Version;

        private static string LastLine(string s) =>
            (s ?? "").Split('\n').Select(l => l.Trim()).LastOrDefault(l => l.Length > 0) ?? "no answer";

        // -------------------------------------------------------------- the five checks

        /// <summary>
        /// Runs the five read-only checks in order and stops at the first that does not pass. A first contact stops at the
        /// host key with the key to show for approval; a changed key stops there too and nothing signs in.
        /// <paramref name="report"/> gets (check index, state, note) from the worker thread.
        /// </summary>
        public static async Task<HostCheckResult> CheckAsync(HostMachine h, Action<int, HostCheckState, string> report, CancellationToken ct)
        {
            var res = new HostCheckResult { State = HostCheckState.Failed };
            var bad = Validate(h);
            if (bad != null) { res.Note = bad; report(0, HostCheckState.Failed, bad); return res; }

            // 1. reach
            report(0, HostCheckState.Running, "");
            var sw = Stopwatch.StartNew();
            try
            {
                using var tcp = new TcpClient();
                using var t = CancellationTokenSource.CreateLinkedTokenSource(ct);
                t.CancelAfter(TimeSpan.FromSeconds(8));
                await tcp.ConnectAsync(h.Address, h.Port, t.Token);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                res.Note = "Could not reach " + h.Address + " on port " + h.Port + ": " + ex.Message;
                report(0, HostCheckState.Failed, res.Note);
                return res;
            }
            report(0, HostCheckState.Passed, sw.ElapsedMilliseconds + " ms");

            // 2. host key
            report(1, HostCheckState.Running, "");
            var approved = Approved(h);
            var (sent, err) = await Task.Run(() => Scan(h, approved?.Type), ct);
            if (sent == null) { res.Note = err; report(1, HostCheckState.Failed, err); return res; }
            res.Sent = sent;
            if (approved == null)
            {
                res.State = HostCheckState.NeedsApproval;
                res.Note = "First contact: compare the fingerprint, then approve it.";
                report(1, HostCheckState.NeedsApproval, res.Note);
                return res;
            }
            if (approved.Blob != sent.Blob)
            {
                res.KeyChanged = true;
                res.Note = "The host key changed since it was approved. Nothing was sent and nothing ran.";
                report(1, HostCheckState.Failed, res.Note);
                return res;
            }
            report(1, HostCheckState.Passed, sent.Type);

            // 3. sign in
            report(2, HostCheckState.Running, "");
            var r = await Task.Run(() => Ssh(h, "true", 30000), ct);
            if (r.Code != 0)
            {
                res.Note = "Could not sign in as " + h.User + " with your key: " + LastLine(r.Out);
                report(2, HostCheckState.Failed, res.Note);
                return res;
            }
            report(2, HostCheckState.Passed, "signed in");

            // 4. docker with compose, usable by this user without a password
            report(3, HostCheckState.Running, "");
            r = await Task.Run(() => Ssh(h, "docker info --format {{.ServerVersion}} && docker compose version --short", 45000), ct);
            var lines = (r.Out ?? "").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
            if (r.Code != 0 || lines.Count < 2)
            {
                res.Note = "Docker with Compose did not answer for " + h.User + ": " + LastLine(r.Out);
                report(3, HostCheckState.Failed, res.Note);
                return res;
            }
            res.DockerVersion = lines[0]; res.ComposeVersion = lines[1];
            report(3, HostCheckState.Passed, "Docker " + res.DockerVersion + " · Compose " + res.ComposeVersion);

            // 5. the folder
            report(4, HostCheckState.Running, "");
            var f = RemoteFolder(h);
            r = await Task.Run(() => Ssh(h, $"mkdir -p {f} && test -w {f} && echo writable", 30000), ct);
            if (r.Code != 0 || !(r.Out ?? "").Contains("writable"))
            {
                res.Note = "The folder " + h.Folder + " is not writable for " + h.User + ": " + LastLine(r.Out);
                report(4, HostCheckState.Failed, res.Note);
                return res;
            }
            report(4, HostCheckState.Passed, h.Folder);
            res.State = HostCheckState.Passed;
            res.Note = "Ready: Docker " + res.DockerVersion + " with Compose " + res.ComposeVersion + ", " + h.Folder + " is writable.";
            return res;
        }

        // -------------------------------------------------------------- copying the site

        /// <summary>Packs a folder as a gzip-compressed tar in memory, with forward-slash names the server's tar reads.</summary>
        public static byte[] Pack(string folder)
        {
            using var ms = new MemoryStream();
            using (var gz = new System.IO.Compression.GZipStream(ms, System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true))
            using (var tar = new System.Formats.Tar.TarWriter(gz, System.Formats.Tar.TarEntryFormat.Pax, leaveOpen: true))
            {
                foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
                {
                    var name = Path.GetRelativePath(folder, file).Replace('\\', '/');
                    tar.WriteEntry(file, name);
                }
            }
            return ms.ToArray();
        }

        /// <summary>Streams the packed site into tar on the server, into its own release folder.</summary>
        public static async Task<(int Code, string Out)> CopyAsync(HostMachine h, byte[] packed, string releaseFolder, CancellationToken ct)
        {
            var psi = new ProcessStartInfo(ServerManager.SshExe(), SshArgs(h, $"mkdir -p {releaseFolder} && tar -xzf - -C {releaseFolder} && echo copied"))
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            };
            using var p = Process.Start(psi);
            var o = p.StandardOutput.ReadToEndAsync(); var e = p.StandardError.ReadToEndAsync();
            try
            {
                await p.StandardInput.BaseStream.WriteAsync(packed, 0, packed.Length, ct);
                await p.StandardInput.BaseStream.FlushAsync(ct);
            }
            catch (IOException) { /* ssh ended early: its own message says why */ }
            finally { try { p.StandardInput.Close(); } catch { } }
            try { await p.WaitForExitAsync(ct); }
            catch (OperationCanceledException) { try { p.Kill(true); } catch { } throw; }
            return (p.ExitCode, ((await o) + "\n" + (await e)).Trim());
        }
    }
}
