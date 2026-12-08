using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>
    /// The web studio's project: pages made of nested elements, theme tokens, data collections and the record of every
    /// deployment. It is saved as one versioned JSON file (site.project.json) and is the single source the canvas, the
    /// layers tree, the inspector, the generator and the deploy targets all read.
    /// </summary>
    public sealed class SiteProject
    {
        public const int SchemaVersion = 1;
        public int Schema { get; set; } = SchemaVersion;
        public string Name { get; set; } = "my-site";
        public string Title { get; set; } = "My site";
        /// <summary>Goes up by one every time the project is saved with changes.</summary>
        public int Version { get; set; } = 1;
        public int Port { get; set; } = 8080;
        public Dictionary<string, string> Tokens { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);
        public List<SitePage> Pages { get; set; } = new List<SitePage>();
        public List<SiteCollection> Collections { get; set; } = new List<SiteCollection>();
        public List<SiteDeployment> Deployments { get; set; } = new List<SiteDeployment>();
        /// <summary>The appliance image's settings: device name, sign-in page port, disk size and formats.</summary>
        public ApplianceSettings Appliance { get; set; } = new ApplianceSettings();
        /// <summary>The AWS target's profile, region, reach and every resource it created.</summary>
        public AwsSettings Aws { get; set; } = new AwsSettings();

        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        public string ToJson() => JsonSerializer.Serialize(this, Json);

        public static SiteProject FromJson(string json)
        {
            var p = JsonSerializer.Deserialize<SiteProject>(json, Json) ?? new SiteProject();
            p.Tokens ??= new Dictionary<string, string>(StringComparer.Ordinal);
            p.Pages ??= new List<SitePage>();
            p.Collections ??= new List<SiteCollection>();
            p.Deployments ??= new List<SiteDeployment>();
            p.Appliance ??= new ApplianceSettings();
            p.Aws ??= new AwsSettings();
            p.Aws.Resources ??= new List<AwsResource>();
            foreach (var page in p.Pages)
            {
                page.Root ??= SiteElement.New("page");
                foreach (var e in page.Root.Walk()) e.Normalize();
            }
            if (p.Pages.Count == 0) p.Pages.Add(SitePage.Blank("Home", "/"));
            return p;
        }

        public SiteProject Clone() => FromJson(ToJson());

        /// <summary>The element with this id on any page, and the page it is on.</summary>
        public (SiteElement Element, SitePage Page) Find(string id)
        {
            foreach (var page in Pages)
                foreach (var e in page.Root.Walk())
                    if (e.Id == id) return (e, page);
            return (null, null);
        }

        public string Token(string name, string fallback) => Tokens.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v) ? v : fallback;
    }

    public sealed class SitePage
    {
        public string Name { get; set; } = "Home";
        public string Route { get; set; } = "/";
        public SiteElement Root { get; set; }

        public static SitePage Blank(string name, string route) => new SitePage { Name = name, Route = route, Root = SiteElement.New("page") };

        /// <summary>The file the generator writes for this page: index.html for "/", otherwise route/index.html.</summary>
        public string FileName
        {
            get
            {
                var r = (Route ?? "/").Trim().Trim('/');
                if (r.Length == 0) return "index.html";
                var safe = new string(r.Select(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '/' ? c : '-').ToArray());
                return safe + "/index.html";
            }
        }
    }

    /// <summary>
    /// One element on a page. Props are its content (text, link, source, items); Style holds its desktop settings as CSS
    /// property names; Overrides holds values set only for tablet or phone, by breakpoint name.
    /// </summary>
    public sealed class SiteElement
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public bool Hidden { get; set; }
        public bool Locked { get; set; }
        public Dictionary<string, string> Props { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);
        public Dictionary<string, string> Style { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);
        public Dictionary<string, Dictionary<string, string>> Overrides { get; set; } = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        public List<SiteElement> Children { get; set; } = new List<SiteElement>();

        public static string NewId() => "e" + Guid.NewGuid().ToString("N").Substring(0, 8);

        public static SiteElement New(string type)
        {
            var kind = ElementCatalog.Get(type);
            var e = new SiteElement { Id = NewId(), Type = type, Name = kind?.Label ?? type };
            if (kind != null)
            {
                foreach (var kv in kind.DefaultProps) e.Props[kv.Key] = kv.Value;
                foreach (var kv in kind.DefaultStyle) e.Style[kv.Key] = kv.Value;
            }
            return e;
        }

        internal void Normalize()
        {
            Props ??= new Dictionary<string, string>(StringComparer.Ordinal);
            Style ??= new Dictionary<string, string>(StringComparer.Ordinal);
            Overrides ??= new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
            Children ??= new List<SiteElement>();
            if (string.IsNullOrEmpty(Id)) Id = NewId();
        }

        public string Prop(string key, string fallback = "") => Props.TryGetValue(key, out var v) && v != null ? v : fallback;

        /// <summary>A style value as it applies at a breakpoint: the override when one is set there, otherwise desktop.</summary>
        public string StyleAt(string key, string breakpoint)
        {
            if (breakpoint != null && breakpoint != Breakpoints.Desktop && Overrides.TryGetValue(breakpoint, out var o) && o.TryGetValue(key, out var ov)) return ov;
            return Style.TryGetValue(key, out var v) ? v : null;
        }

        public bool IsOverridden(string key, string breakpoint) =>
            breakpoint != Breakpoints.Desktop && Overrides.TryGetValue(breakpoint ?? "", out var o) && o.ContainsKey(key);

        public void SetStyle(string key, string value, string breakpoint)
        {
            var target = Style;
            if (breakpoint != null && breakpoint != Breakpoints.Desktop)
            {
                if (!Overrides.TryGetValue(breakpoint, out target)) Overrides[breakpoint] = target = new Dictionary<string, string>(StringComparer.Ordinal);
            }
            if (string.IsNullOrWhiteSpace(value)) target.Remove(key); else target[key] = value.Trim();
            if (breakpoint != null && breakpoint != Breakpoints.Desktop && target.Count == 0) Overrides.Remove(breakpoint);
        }

        public void ResetBreakpoint(string breakpoint) => Overrides.Remove(breakpoint ?? "");

        public IEnumerable<SiteElement> Walk()
        {
            yield return this;
            foreach (var c in Children)
                foreach (var d in c.Walk()) yield return d;
        }

        public SiteElement ParentOf(string id)
        {
            foreach (var e in Walk())
                if (e.Children.Any(c => c.Id == id)) return e;
            return null;
        }

        /// <summary>A deep copy with fresh ids, for duplicate and paste.</summary>
        public SiteElement CopyWithNewIds()
        {
            var c = new SiteElement
            {
                Id = NewId(), Type = Type, Name = Name, Hidden = Hidden, Locked = false,
                Props = new Dictionary<string, string>(Props, StringComparer.Ordinal),
                Style = new Dictionary<string, string>(Style, StringComparer.Ordinal),
                Overrides = Overrides.ToDictionary(k => k.Key, k => new Dictionary<string, string>(k.Value, StringComparer.Ordinal), StringComparer.Ordinal),
            };
            foreach (var ch in Children) c.Children.Add(ch.CopyWithNewIds());
            return c;
        }

        public bool Contains(string id) => Walk().Any(e => e.Id == id);
    }

    public static class Breakpoints
    {
        public const string Desktop = "desktop", Tablet = "tablet", Phone = "phone";
        public static readonly string[] All = { Desktop, Tablet, Phone };
        public static double Width(string bp) => bp == Phone ? 390 : bp == Tablet ? 768 : 1280;
        /// <summary>The CSS media query the generator writes for a breakpoint's overrides.</summary>
        public static string Media(string bp) => bp == Phone ? "(max-width: 560px)" : "(max-width: 900px)";
    }

    public sealed class SiteCollection
    {
        public string Name { get; set; } = "Items";
        public List<string> Fields { get; set; } = new List<string>();
        public List<Dictionary<string, string>> Rows { get; set; } = new List<Dictionary<string, string>>();
    }

    public sealed class SiteDeployment
    {
        public int Version { get; set; }
        public string Target { get; set; }
        /// <summary>The hosting machine for a deploy over SSH; empty for this computer.</summary>
        public string HostId { get; set; }
        public DateTime At { get; set; }
        public string Url { get; set; }
        public bool Ok { get; set; }
        public string Note { get; set; }
        public double Seconds { get; set; }
    }
}
