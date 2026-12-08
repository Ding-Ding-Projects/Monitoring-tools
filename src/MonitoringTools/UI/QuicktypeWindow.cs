using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using MonitoringTools.Core;
using MonitoringTools.UI.Dialogs;
using L = MonitoringTools.Core.Language;

namespace MonitoringTools.UI
{
    /// <summary>
    /// quicktype Studio in its own window (design/quicktype): the reference studio's browser edition served from the
    /// app's own files under a private host name. Every other request is answered with a refusal and outside links open
    /// in the default browser, so pasted data never leaves this computer. No WebView2 runtime, or a build without the
    /// studio, says exactly why.
    /// </summary>
    public sealed class QuicktypeWindow : Window
    {
        public const string Host = "studio.monitoring-tools.invalid";
        public static string Home => "https://" + Host + "/index.html";
        private static QuicktypeWindow _open;

        private readonly Grid _body = new Grid();
        private WebView2 _web;
        /// <summary>For the self-test: set once the studio page finished loading, true when it loaded.</summary>
        internal TaskCompletionSource<bool> Loaded2 { get; } = new TaskCompletionSource<bool>();
        internal WebView2 Web => _web;
        /// <summary>For the self-test: how many requests to other places were refused.</summary>
        internal int Refused { get; private set; }

        public static QuicktypeWindow Open(Window owner = null)
        {
            if (_open != null) { _open.Activate(); return _open; }
            _open = new QuicktypeWindow { Owner = owner };
            _open.Closed += (s, e) => _open = null;
            _open.Show();
            return _open;
        }

        public QuicktypeWindow()
        {
            Title = "quicktype Studio";
            Width = Math.Min(1320, Ui.WorkArea.Width - 40); Height = Math.Min(860, Ui.WorkArea.Height - 40);
            MinWidth = 640; MinHeight = 420;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, "quicktype Studio");
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            var root = new DockPanel();
            root.Children.Add(Bar());
            root.Children.Add(_body);
            Content = root;
            Loaded += async (s, e) => await Start();
            Closed += (s, e) => { try { _web?.Dispose(); } catch { } };
        }

        private FrameworkElement Bar()
        {
            var bar = new Border { Padding = new Thickness(16, 10, 12, 10), BorderThickness = new Thickness(0, 0, 0, 1) };
            bar.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            bar.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            DockPanel.SetDock(bar, Dock.Top);
            var row = new WrapPanel();
            var name = new TextBlock { Text = "quicktype Studio", FontSize = 15, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            name.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            L.SetLiteral(name, true);
            row.Children.Add(name);
            var v = QuicktypeBundle.Version;
            if (v != null) { var vp = DialogParts.Pill(v, "plain"); vp.Margin = new Thickness(0, 0, 8, 0); L.SetLiteral(vp, true); row.Children.Add(vp); }
            var off = DialogParts.Pill(L.T("Offline · nothing leaves this computer"), "mint");
            L.SetLiteral(off, true);
            row.Children.Add(off);
            bar.Child = row;
            return bar;
        }

        private void Reason(string title, string text, string link = null, string linkText = null)
        {
            _body.Children.Clear();
            var sp = new StackPanel { Margin = new Thickness(32), MaxWidth = 640, HorizontalAlignment = HorizontalAlignment.Left };
            var t = new TextBlock { Text = title, FontSize = 20, TextWrapping = TextWrapping.Wrap };
            t.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            sp.Children.Add(t);
            var d = new TextBlock { Text = text, FontSize = 13.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
            d.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            sp.Children.Add(d);
            if (link != null)
            {
                var b = Ui.Button(linkText, () => { try { Process.Start(new ProcessStartInfo(link) { UseShellExecute = true }); } catch { } }, "Btn.Accent", Icons.Globe);
                b.Margin = new Thickness(0, 16, 0, 0); b.HorizontalAlignment = HorizontalAlignment.Left;
                sp.Children.Add(b);
            }
            _body.Children.Add(sp);
            Loaded2.TrySetResult(false);
        }

        /// <summary>The installed WebView2 runtime's version, or null when there is none.</summary>
        public static string RuntimeVersion()
        {
            try { return CoreWebView2Environment.GetAvailableBrowserVersionString(); } catch { return null; }
        }

        private async Task Start()
        {
            if (!QuicktypeBundle.HasBundle)
            {
                Reason(L.T("This build has no studio inside"), L.T("Builds made on a computer without the studio step leave it out. Release builds always include it."));
                return;
            }
            if (RuntimeVersion() == null)
            {
                Reason(L.T("WebView2 is not installed"), L.T("The studio runs in Microsoft's WebView2, which comes with Windows 11 and most Windows 10 updates. Install the WebView2 Runtime from Microsoft, then open it again."),
                    "https://go.microsoft.com/fwlink/p/?LinkId=2124703", L.T("Get WebView2"));
                return;
            }
            string folder;
            try { folder = await Task.Run(QuicktypeBundle.Extract); }
            catch (Exception ex) { Reason(L.T("The studio could not be prepared"), ex.Message); return; }
            try
            {
                var env = await CoreWebView2Environment.CreateAsync(null, QuicktypeBundle.ProfileFolder);
                _web = new WebView2();
                AutomationProperties.SetName(_web, "quicktype Studio");
                _body.Children.Add(_web);
                await _web.EnsureCoreWebView2Async(env);
                var core = _web.CoreWebView2;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                core.Settings.AreHostObjectsAllowed = false;
                core.Settings.IsWebMessageEnabled = false;
                core.SetVirtualHostNameToFolderMapping(Host, folder, CoreWebView2HostResourceAccessKind.Deny);
                // Every request that is not one of the studio's own files is refused, so nothing is fetched from or sent to
                // anywhere else, whatever a page or a pasted sample asks for.
                core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                core.WebResourceRequested += (s, e) =>
                {
                    if (IsOwn(e.Request.Uri)) return;
                    Refused++;
                    e.Response = env.CreateWebResourceResponse(null, 403, "Refused: quicktype Studio works offline", "");
                };
                core.NavigationStarting += (s, e) =>
                {
                    if (IsOwn(e.Uri)) return;
                    e.Cancel = true;
                    OpenOutside(e.Uri);
                };
                core.NewWindowRequested += (s, e) => { e.Handled = true; OpenOutside(e.Uri); };
                core.NavigationCompleted += (s, e) => Loaded2.TrySetResult(e.IsSuccess);
                core.Navigate(Home);
            }
            catch (Exception ex)
            {
                Reason(L.T("The studio could not start"), ex.Message);
            }
        }

        /// <summary>The studio's own files, and the page's own data and blob addresses.</summary>
        internal static bool IsOwn(string uri) =>
            uri != null && (uri.StartsWith("https://" + Host + "/", StringComparison.OrdinalIgnoreCase) || uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || uri.StartsWith("blob:https://" + Host + "/", StringComparison.OrdinalIgnoreCase) || uri == "about:blank");

        /// <summary>Opens a web link the studio offers in the default browser; nothing else is opened.</summary>
        private static void OpenOutside(string uri)
        {
            if (uri == null || !(uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase))) return;
            try { Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true }); } catch { }
        }
    }
}
