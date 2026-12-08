using System;
using System.IO;
using System.Threading.Tasks;
using MonitoringTools.Core.TestMachines;
using MonitoringTools.UI.TestMachines;

namespace MonitoringTools.UI
{
    // Captures for the test machine manager: without the tooling, and with the stand-in the self-test uses (the real
    // tooling and a hypervisor are not on the build machine): the machines and the forms.
    public static partial class ScreenshotRunner
    {
        private static async Task TestMachineScenes()
        {
            var realFind = TestMachineTool.FindOverride;
            var scratch = Path.Combine(Path.GetTempPath(), "mt-testmachine-shots-" + Guid.NewGuid().ToString("N").Substring(0, 6));
            try
            {
                TestMachineTool.FindOverride = () => null;
                var missing = new TestMachinesWindow { Width = 1180, Height = 820 };
                missing.Show();
                await Task.WhenAny(missing.Ready.Task, Task.Delay(20000));
                await Shot(missing, "testmachines-missing", "Test machines without the tooling: it says so, and how to point at dcc.bat", 600);
                missing.Close();

                Directory.CreateDirectory(Path.Combine(scratch, "src"));
                File.WriteAllText(Path.Combine(scratch, "dcc.bat"), "@echo off\r\n");
                File.WriteAllText(Path.Combine(scratch, "src", "dcc.ps1"), SelfTest.StandInDcc);
                var tool = TestMachineTool.FromBat(Path.Combine(scratch, "dcc.bat"), "its command on PATH");
                await TestMachineTool.RunAsync(tool, new[] { "new", "proof-1" });
                await TestMachineTool.RunAsync(tool, new[] { "new", "tide-clock", "--net", "bridged" });
                await TestMachineTool.RunAsync(tool, new[] { "start", "proof-1" });
                TestMachineTool.FindOverride = () => tool;
                var w = new TestMachinesWindow { Width = 1180, Height = 820 };
                w.Show();
                await Task.WhenAny(w.Ready.Task, Task.Delay(60000));
                await Shot(w, "testmachines-machines", "Test machines: each machine with power, address, network and clean point, and its actions", 700);
                foreach (var (view, caption) in new[] {
                    ("new", "Test machines: a new machine, with network, guest password and setup choices"),
                    ("install", "Test machines: an install test on a machine reset to its clean point"),
                    ("build", "Test machines: a fresh build from a clean clone"),
                    ("runner", "Test machines: a build runner for a private repository, the token passed once") })
                {
                    w.ShowForCapture(view);
                    await Shot(w, "testmachines-" + view, caption, 500);
                }
                w.Close();
            }
            finally
            {
                TestMachineTool.FindOverride = realFind;
                try { Directory.Delete(scratch, true); } catch { }
            }
        }
    }
}
