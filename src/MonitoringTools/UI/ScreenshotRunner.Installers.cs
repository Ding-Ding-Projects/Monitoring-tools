using System;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using MonitoringTools.Core;
using MonitoringTools.Core.Installers;
using MonitoringTools.UI.Installers;

namespace MonitoringTools.UI
{
    // Captures for the installer builder: the window without the engine, and with the stand-in engine the self-test uses
    // (the real Installer Studio is not on the build machine): the toolchains, the project tabs and a build.
    public static partial class ScreenshotRunner
    {
        private static async Task InstallerScenes()
        {
            var realFind = InstallerEngine.FindOverride; var realHost = InstallerEngine.HostOverride; var realLast = Settings.Current.InstallerLastProject;
            try
            {
                InstallerEngine.FindOverride = () => null;
                var missing = new InstallerBuilderWindow { Width = 1180, Height = 820 };
                missing.Show();
                await Task.WhenAny(missing.Ready.Task, Task.Delay(20000));
                await Shot(missing, "installer-missing", "Installer builder without Installer Studio: it says so, and how to point at a copy", 600);
                missing.Close();

                var node = SelfTest.FindOnPath("node.exe");
                if (node == null) return;
                var scratch = Path.Combine(Path.GetTempPath(), "mt-installer-shots-" + Guid.NewGuid().ToString("N").Substring(0, 6));
                var root = SelfTest.WriteStandInEngine(Path.Combine(scratch, "engine"));
                var fake = new InstallerEngineInfo(Path.Combine(scratch, "InstallerStudio.exe"), root, "0.1.0", "its installer");
                InstallerEngine.FindOverride = () => fake;
                InstallerEngine.HostOverride = _ => node;
                var app = Path.Combine(scratch, "Harbour Notes"); Directory.CreateDirectory(app);
                File.WriteAllText(Path.Combine(app, "HarbourNotes.exe"), "x");
                var file = await InstallerProjects.NewFromFolderAsync(fake, app);
                var (p, _) = await InstallerProjects.LoadAsync(fake, file);
                p["name"] = "Harbour Notes"; p["version"] = "2.4.0"; p["publisher"] = "Harbour Software";
                ((JsonObject)p["targets"])["nsis"] = true;
                await InstallerProjects.SaveAsync(fake, file, p);
                Settings.Current.InstallerLastProject = file;

                var w = new InstallerBuilderWindow { Width = 1180, Height = 820 };
                w.Show();
                await Task.WhenAny(w.Ready.Task, Task.Delay(30000));
                w.ShowForCapture("engine");
                await Shot(w, "installer-engine", "Installer builder: the engine found, and each toolchain ready or missing with its pinned download", 600);
                foreach (var (tab, caption) in new[] {
                    ("product", "Installer builder: the product tab, saved through the engine's own project model"),
                    ("payload", "Installer builder: the payload, with the files that get installed and the main program"),
                    ("targets", "Installer builder: targets, with WiX off until its toolchain is ready, and the reason"),
                    ("system", "Installer builder: shortcuts, PATH, environment, registry, file types, services and prerequisites"),
                    ("setup", "Installer builder: setup pages, languages and look"),
                    ("signing", "Installer builder: signing, unsigned by default") })
                {
                    w.ShowForCapture("project", tab);
                    await Shot(w, "installer-" + tab, caption, 500);
                }
                await w.BuildTargets(null);
                await Shot(w, "installer-build", "Installer builder: a build with the compiler's log, a failed target with its own words, and outputs with SHA-256, marked unsigned", 600);
                w.Close();
                try { Directory.Delete(scratch, true); } catch { }
            }
            finally
            {
                InstallerEngine.FindOverride = realFind; InstallerEngine.HostOverride = realHost; Settings.Current.InstallerLastProject = realLast;
            }
        }
    }
}
