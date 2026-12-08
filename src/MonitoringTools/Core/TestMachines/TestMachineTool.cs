using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.TestMachines
{
    /// <summary>One throwaway test machine, as the tooling lists it.</summary>
    public sealed record TestMachine(string Name, string Project, string Hypervisor, string Status, string Power, string Network, string Ip, string User,
        string Baseline, int Runners, string Os, string Owner, bool Tools, string SharedFolder)
    {
        public bool Running => string.Equals(Power, "running", StringComparison.OrdinalIgnoreCase);
        public bool Ready => string.Equals(Status, "ready", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The test machine tooling found on this computer: its dcc.ps1 entry point.</summary>
    public sealed record TestMachineToolInfo(string Script, string Root, string FoundBy);

    /// <summary>
    /// The test machine manager's link to the throwaway Windows 11 test machine tooling (dcc). The app never drives VMware
    /// Workstation or VirtualBox itself, and never bundles or downloads the tooling: every action runs the installed dcc
    /// with --json in Windows PowerShell and shows its answer. A typed password or registration token goes to it once on
    /// standard input and is never kept.
    /// </summary>
    public static class TestMachineTool
    {
        /// <summary>For tests: answers Find instead of the real search.</summary>
        internal static Func<TestMachineToolInfo> FindOverride;

        private static readonly Regex NameRule = new Regex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,39}$", RegexOptions.Compiled);
        private static readonly Regex RepoRule = new Regex(@"^[A-Za-z0-9][A-Za-z0-9-]{0,38}/[A-Za-z0-9._-]{1,100}$", RegexOptions.Compiled);

        /// <summary>A machine name the tooling and the hypervisors accept.</summary>
        public static bool SafeName(string s) => s != null && NameRule.IsMatch(s);
        /// <summary>An owner/name repository.</summary>
        public static bool SafeRepo(string s) => s != null && RepoRule.IsMatch(s);

        public static string Shim => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "WindowsApps", "dcc.cmd");

        /// <summary>The tooling, or null when it is not on this computer.</summary>
        public static TestMachineToolInfo Find()
        {
            if (FindOverride != null) return FindOverride();
            var chosen = Settings.Current.TestMachineToolPath;
            if (!string.IsNullOrWhiteSpace(chosen) && FromBat(chosen, "the dcc.bat you chose") is TestMachineToolInfo c) return c;
            // dcc.bat install-cli writes a one-line shim that calls dcc.bat by its full path.
            try
            {
                if (File.Exists(Shim))
                {
                    var m = Regex.Match(File.ReadAllText(Shim), "call\\s+\"([^\"]+dcc\\.bat)\"", RegexOptions.IgnoreCase);
                    if (m.Success && FromBat(m.Groups[1].Value, "its command on PATH") is TestMachineToolInfo s) return s;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return null;
        }

        /// <summary>The tooling behind a dcc.bat, or null when that is not one.</summary>
        public static TestMachineToolInfo FromBat(string bat, string foundBy)
        {
            if (string.IsNullOrWhiteSpace(bat) || !File.Exists(bat)) return null;
            var root = Path.GetDirectoryName(Path.GetFullPath(bat));
            var script = Path.Combine(root, "src", "dcc.ps1");
            return File.Exists(script) ? new TestMachineToolInfo(script, root, foundBy) : null;
        }

        /// <summary>
        /// Runs one dcc command with --json. Lines before the result (the tooling's phases) go to <paramref name="onLine"/>.
        /// Returns the result, or null when the command printed none (an empty list). An error result throws with the
        /// tooling's own words.
        /// </summary>
        public static async Task<JsonElement?> RunAsync(TestMachineToolInfo t, IEnumerable<string> args, string stdin = null, Action<string> onLine = null, CancellationToken ct = default)
        {
            if (t == null) throw new InvalidOperationException("The test machine tooling is not installed on this computer.");
            var psi = new ProcessStartInfo("powershell.exe")
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            };
            // As dcc.bat does: a module path inherited from PowerShell 7 breaks Windows PowerShell's own modules.
            psi.Environment["PSModulePath"] = "";
            foreach (var a in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", t.Script }) psi.ArgumentList.Add(a);
            foreach (var a in args) psi.ArgumentList.Add(a ?? "");
            psi.ArgumentList.Add("--json");

            using var p = new Process { StartInfo = psi };
            p.Start();
            using var reg = ct.Register(() => { try { if (!p.HasExited) p.Kill(entireProcessTree: true); } catch { } });
            if (stdin != null) await p.StandardInput.WriteLineAsync(stdin);
            p.StandardInput.Close();
            var errTask = p.StandardError.ReadToEndAsync();
            string last = null, raw;
            while ((raw = await p.StandardOutput.ReadLineAsync()) != null)
            {
                var line = raw.TrimEnd();
                if (line.Length == 0) continue;
                if (line[0] == '{' || line[0] == '[') last = line;
                else onLine?.Invoke(line);
            }
            await p.WaitForExitAsync(CancellationToken.None);
            var err = await errTask;
            ct.ThrowIfCancellationRequested();
            if (last != null)
            {
                using var doc = JsonDocument.Parse(last);
                var root = doc.RootElement.Clone();
                if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.False)
                    throw new TestMachineException(root.TryGetProperty("error", out var e) ? e.GetString() : "The tooling refused.");
                return root;
            }
            if (p.ExitCode != 0) throw new TestMachineException(LastLines(err, 6) is { Length: > 0 } s ? s : "The tooling stopped with exit code " + p.ExitCode + ".");
            return null;
        }

        private static string LastLines(string text, int n) => string.Join(Environment.NewLine, (text ?? "").Replace("\r", "").Split('\n').Where(l => l.Trim().Length > 0).TakeLast(n));

        // -------------------------------------------------------------- reading results

        /// <summary>Every machine. Windows PowerShell prints one machine as an object and several as an array; both are read.</summary>
        public static async Task<List<TestMachine>> ListAsync(TestMachineToolInfo t, CancellationToken ct = default)
        {
            var r = await RunAsync(t, new[] { "ls" }, ct: ct);
            return ReadMachines(r);
        }

        internal static List<TestMachine> ReadMachines(JsonElement? r)
        {
            var list = new List<TestMachine>();
            if (r == null) return list;
            var items = r.Value.ValueKind == JsonValueKind.Array ? r.Value.EnumerateArray().ToList() : new List<JsonElement> { r.Value };
            foreach (var m in items) if (m.ValueKind == JsonValueKind.Object) list.Add(ReadMachine(m));
            return list.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        internal static TestMachine ReadMachine(JsonElement m)
        {
            string S(string k) => m.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : "";
            int N(string k) => m.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
            bool B(string k) => m.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.True;
            return new TestMachine(S("Name"), S("Project"), S("Hypervisor"), S("Status"), S("Power"), S("Network"), S("IP"), S("User"), S("Baseline"), N("Runners"),
                S("OS").Length > 0 ? S("OS") : "windows", S("Owner"), B("Tools"), S("SharedFolder"));
        }

        public static string Text(JsonElement? r, string key) => r is JsonElement e && e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) ? (v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString()) : "";
    }

    /// <summary>The tooling refused or failed, in its own words.</summary>
    public sealed class TestMachineException : Exception
    {
        public TestMachineException(string message) : base(message) { }
    }
}
