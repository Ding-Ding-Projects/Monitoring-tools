using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using MonitoringTools.Core.WebStudio;
using MonitoringTools.UI.WebStudio;

namespace MonitoringTools.UI
{
    // Captures for the web studio: the canvas with an element selected, the inspector sections, the phone width with its
    // overrides, the layers tree, and the deploy, hosting machine and AWS windows.
    public static partial class ScreenshotRunner
    {
        /// <summary>A project for the deploy windows that is never saved: the sample, with AWS answers that are plainly examples.</summary>
        internal static SiteProject CaptureProject()
        {
            var p = SiteStore.Sample("harbour-cafe");
            p.Aws = new AwsSettings { Profile = "default", Region = "ca-central-1", Account = "111122223333" };
            return p;
        }

        private static async Task WebStudioScenes()
        {
            var studio = new WebStudioWindow { Width = 1320, Height = 860 };
            studio.Show(); await Task.Delay(900);
            try
            {
                var page = studio.Project.Pages[0];
                var heading = page.Root.Walk().FirstOrDefault(e => e.Type == "heading");
                var button = page.Root.Walk().FirstOrDefault(e => e.Type == "button");
                if (heading != null) studio.Select(heading.Id);
                studio.ShowForCapture("elements", "content", Breakpoints.Desktop);
                await Shot(studio, "webstudio-canvas", "Web studio: the palette, the page at desktop width with the heading selected, and its content settings", 700);
                if (button != null) studio.Select(button.Id);
                studio.ShowForCapture("layers", "style");
                await Shot(studio, "webstudio-style", "Web studio: the layers tree and a button's style settings, each value with its own reset", 600);
                studio.ShowForCapture(null, "states");
                await Shot(studio, "webstudio-states", "Web studio: hover, focus, active and disabled settings for the selected button", 500);
                if (heading != null) studio.Select(heading.Id);
                studio.ShowForCapture("pages", "responsive", Breakpoints.Phone);
                await Shot(studio, "webstudio-phone", "Web studio: the page at phone width, with the heading's phone-only size marked as an override", 700);
                studio.ShowForCapture("elements", "a11y", Breakpoints.Desktop);
                await Shot(studio, "webstudio-access", "Web studio: accessibility settings for the selected element: role, name, alt text and tab order", 500);
            }
            finally { studio.Close(); }

            var p = CaptureProject();
            var deploy = new SiteDeployWindow(null, p, _ => { }) { Width = 1180, Height = 820 };
            deploy.Show();
            await Shot(deploy, "webstudio-deploy", "Web studio deploy: every target with what it needs, this computer first, and what is billed before anything is created", 6000);
            deploy.Close();

            var host = new HostMachineWindow(null, null, _ => { });
            host.Show();
            await Shot(host, "webstudio-host-new", "Hosting machine: address, user, port and folder, key sign-in only, the host key approved by its fingerprint", 900);
            host.Close();

            var aws = new AwsWizardWindow(null, p, _ => { }) { Width = 1180, Height = 820 };
            aws.Show();
            await Shot(aws, "webstudio-aws-signin", "Deploy to AWS, step 1: sign in through the AWS command line; no key is typed into the app", 2000);
            aws.ShowStepForCapture(2);
            await Shot(aws, "webstudio-aws-cost", "Deploy to AWS, step 3: what is created and billed, internal by default, and nothing until the switch is on", 700);
            aws.Close();
        }
    }
}
