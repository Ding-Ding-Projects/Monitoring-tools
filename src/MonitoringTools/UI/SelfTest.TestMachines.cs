using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MonitoringTools.Core.TestMachines;
using MonitoringTools.UI.TestMachines;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// The test machine manager against a stand-in for the tooling: a small dcc.ps1 that answers like the real one, run by
        /// Windows PowerShell exactly as the real one is. The real tooling and a hypervisor are not on the build machine. Each
        /// check would turn red if a typed password reached the command line, one machine or none were misread, a refusal were
        /// swallowed, or the window showed actions without the tooling.
        /// </summary>
        private static async Task TestMachineChecksAsync(string dir)
        {
            var root = Path.Combine(dir, "test-machines", "dcc");
            Directory.CreateDirectory(Path.Combine(root, "src"));
            File.WriteAllText(Path.Combine(root, "dcc.bat"), "@echo off\r\npowershell.exe -NoProfile -ExecutionPolicy Bypass -File \"%~dp0src\\dcc.ps1\" %*\r\n");
            File.WriteAllText(Path.Combine(root, "src", "dcc.ps1"), StandInDcc);

            Check("test machines: finds the tooling behind its dcc.bat, refuses anything else, and accepts only plain names", () =>
            {
                var t = TestMachineTool.FromBat(Path.Combine(root, "dcc.bat"), "test");
                if (t == null || !t.Script.EndsWith("dcc.ps1")) return "the tooling was not found behind dcc.bat";
                var other = Path.Combine(dir, "test-machines", "other.bat"); File.WriteAllText(other, "@echo off");
                if (TestMachineTool.FromBat(other, "test") != null) return "accepted a batch file that is not the tooling";
                foreach (var ok in new[] { "proof-1", "tide.clock", "runner_a" }) if (!TestMachineTool.SafeName(ok)) return "refused " + ok;
                foreach (var bad in new[] { "", "-x", "a b", "a&b", "a\"b", new string('a', 41) }) if (TestMachineTool.SafeName(bad)) return "accepted " + bad;
                if (!TestMachineTool.SafeRepo("Ding-Ding-Projects/Monitoring-tools") || TestMachineTool.SafeRepo("x") || TestMachineTool.SafeRepo("a/b c")) return "repository names";
                return null;
            });

            var tool = TestMachineTool.FromBat(Path.Combine(root, "dcc.bat"), "test");
            await CheckAsync("test machines: none, one and several machines are all read, whatever shape PowerShell prints", async () =>
            {
                if ((await TestMachineTool.ListAsync(tool)).Count != 0) return "an empty list was not empty";
                await TestMachineTool.RunAsync(tool, new[] { "new", "proof-1", "--net", "nat", "--password-stdin" }, "s3cret-guest");
                var one = await TestMachineTool.ListAsync(tool);
                if (one.Count != 1 || one[0].Name != "proof-1" || one[0].Network != "nat") return "one machine read as " + one.Count;
                await TestMachineTool.RunAsync(tool, new[] { "new", "tide-clock" });
                var two = await TestMachineTool.ListAsync(tool);
                if (two.Count != 2) return "two machines read as " + two.Count;
                return null;
            });

            Check("test machines: a typed password goes on standard input, never on the command line", () =>
            {
                var seen = Path.Combine(root, "src", "args-proof-1.txt");
                var pw = Path.Combine(root, "src", "pw-proof-1.txt");
                if (!File.Exists(pw) || File.ReadAllText(pw).Trim() != "s3cret-guest") return "the password did not arrive on standard input";
                if (!File.Exists(seen) || File.ReadAllText(seen).Contains("s3cret")) return "the password reached the command line";
                return null;
            });

            await CheckAsync("test machines: a refusal comes back in the tooling's own words", async () =>
            {
                try { await TestMachineTool.RunAsync(tool, new[] { "rm", "proof-1" }); return "removing without --yes was not refused"; }
                catch (TestMachineException ex) when (ex.Message.Contains("--yes")) { }
                await TestMachineTool.RunAsync(tool, new[] { "start", "proof-1" });
                var after = (await TestMachineTool.ListAsync(tool)).First(m => m.Name == "proof-1");
                if (!after.Running || after.Ip.Length == 0) return "start did not show the machine running with its address";
                return null;
            });

            var realFind = TestMachineTool.FindOverride;
            try
            {
                await CheckAsync("test machines: the window lists each machine with its actions", async () =>
                {
                    TestMachineTool.FindOverride = () => tool;
                    var w = TestMachinesWindow.Open();
                    try
                    {
                        await Task.WhenAny(w.Ready.Task, Task.Delay(60000));
                        if (w.Tool == null) return "the window did not find the stand-in tooling";
                        if (w.Machines.Count != 2) return "the window listed " + w.Machines.Count + " machines";
                        var texts = Descend<System.Windows.Controls.TextBlock>(w).Select(t => t.Text ?? "").ToList();
                        if (!texts.Contains("proof-1") || !texts.Contains("tide-clock")) return "a machine card is missing";
                        var buttons = Descend<System.Windows.Controls.Button>(w).Select(ButtonText).ToList();
                        if (!buttons.Contains("Stop") || !buttons.Contains("Start") || !buttons.Contains("Remove")) return "machine actions are missing: " + string.Join(", ", buttons.Distinct());
                        return null;
                    }
                    finally { w.Close(); }
                });

                await CheckAsync("test machines: without the tooling the window says so and offers nothing else", async () =>
                {
                    TestMachineTool.FindOverride = () => null;
                    var w = TestMachinesWindow.Open();
                    try
                    {
                        await Task.WhenAny(w.Ready.Task, Task.Delay(30000));
                        var texts = Descend<System.Windows.Controls.TextBlock>(w).Select(t => t.Text ?? "").ToList();
                        if (!texts.Any(t => t.Contains("not installed") || t.Contains("未裝"))) return "the window did not say the tooling is not installed";
                        var enabled = Descend<System.Windows.Controls.Button>(w).Where(b => b.IsEnabled).Select(ButtonText).Where(t => t == "New machine" || t == "Install test" || t == "Fresh build" || t == "Build runner").ToList();
                        if (enabled.Count > 0) return "offered without the tooling: " + string.Join(", ", enabled);
                        return null;
                    }
                    finally { w.Close(); }
                });
            }
            finally { TestMachineTool.FindOverride = realFind; }
        }

        /// <summary>A stand-in for the tooling's dcc.ps1: the same commands, --json answers and refusals, and nothing else.</summary>
        internal const string StandInDcc = @"param([Parameter(ValueFromRemainingArguments = $true)][string[]]$Argv)
$ErrorActionPreference = 'Stop'
$cmd = $Argv[0]
$name = if ($Argv.Count -gt 1 -and -not $Argv[1].StartsWith('--')) { $Argv[1] } else { $null }
$state = Join-Path $PSScriptRoot 'machines.json'
# Windows PowerShell hands back a JSON array as one object; ForEach-Object unrolls it into machines.
function Load { if (Test-Path $state) { (Get-Content $state -Raw | ConvertFrom-Json) | ForEach-Object { $_ } } }
function Save($m) { ConvertTo-Json -InputObject @($m) -Depth 5 | Set-Content -Path $state -Encoding UTF8 }
function Opt($n, $d) { $i = [Array]::IndexOf($Argv, ""--$n""); if ($i -ge 0 -and $i + 1 -lt $Argv.Count) { $Argv[$i + 1] } else { $d } }
function Fail($msg) { [Console]::Out.WriteLine((@{ ok = $false; error = $msg } | ConvertTo-Json -Compress)); exit 1 }
switch ($cmd) {
  'hv' { [Console]::Out.WriteLine('{""kind"":""vmware"",""version"":""17.6"",""reason"":""first choice""}') }
  'ls' { $m = @(Load); if ($m.Count -gt 0) { $m | ConvertTo-Json -Compress -Depth 5 | Write-Output } }
  'new' {
    Set-Content -Path (Join-Path $PSScriptRoot ""args-$name.txt"") -Value ($Argv -join ' ')
    if ($Argv -contains '--password-stdin') { $pw = [Console]::In.ReadLine(); Set-Content -Path (Join-Path $PSScriptRoot ""pw-$name.txt"") -Value $pw }
    Write-Host '12:00:00 [..] Writing the answer file (no password in it)'
    Write-Host '12:00:01 [ok] Clean point dcc-baseline taken'
    $m = @(Load) + [pscustomobject]@{ Name = $name; Project = 'general'; Hypervisor = 'vmware'; Status = 'ready'; Power = 'off'; Network = (Opt 'net' 'nat'); IP = ''; User = 'dccbuilder'; Baseline = 'dcc-baseline'; Runners = 0; Created = ''; OS = 'windows'; Owner = 'agent'; Tools = $true; SharedFolder = $null }
    Save $m
    [Console]::Out.WriteLine((@{ name = $name; hypervisor = 'vmware'; status = 'ready'; minutes = 1 } | ConvertTo-Json -Compress))
  }
  { $_ -in 'start', 'stop', 'reset' } {
    $m = @(Load)
    foreach ($x in $m) { if ($x.Name -eq $name) { $x.Power = $(if ($cmd -eq 'start') { 'running' } else { 'off' }); $x.IP = $(if ($cmd -eq 'start') { '192.168.137.41' } else { '' }) } }
    Save $m
    [Console]::Out.WriteLine(($m | Where-Object { $_.Name -eq $name } | ConvertTo-Json -Compress))
  }
  'rm' {
    if (-not ($Argv -contains '--yes')) { Fail ""Destroying '$name' needs --yes."" }
    Save @(@(Load) | Where-Object { $_.Name -ne $name })
    [Console]::Out.WriteLine((@{ name = $name; destroyed = $true } | ConvertTo-Json -Compress))
  }
  default { Fail ""Unknown command: $cmd"" }
}
exit 0
";
    }
}
