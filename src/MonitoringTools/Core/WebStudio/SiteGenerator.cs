using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>
    /// Turns a project into a plain, readable static site plus what it needs to run as a container: one HTML file per page,
    /// one stylesheet, a Dockerfile, a Compose file and the project itself. Every element becomes real HTML; every setting
    /// in the inspector becomes CSS or an attribute, so what the inspector says is what the built site does.
    /// </summary>
    public static class SiteGenerator
    {
        public const string Image = "nginx:1.27-alpine";

        public static Dictionary<string, string> Generate(SiteProject p)
        {
            var files = new Dictionary<string, string>(StringComparer.Ordinal);
            var css = new StringBuilder();
            css.Append(BaseCss(p));
            foreach (var page in p.Pages)
            {
                var body = new StringBuilder();
                foreach (var e in page.Root.Children) Render(p, e, body, css, 2);
                files["public/" + page.FileName] = PageHtml(p, page, body.ToString(), page.FileName.Count(c => c == '/'));
                ElementCss(page.Root, css, "body");
            }
            files["public/site.css"] = css.ToString();
            files["public/site.js"] = SiteJs;
            files["public/health"] = "ok\n";
            files["Dockerfile"] = Dockerfile();
            files["compose.yaml"] = Compose(p);
            files["site.project.json"] = p.ToJson();
            files["README.md"] = "# " + p.Title + "\n\nBuilt with the Monitoring Tools web studio, version " + p.Version + ".\n\n" +
                                 "Run it with `docker compose up -d --build`, then open http://localhost:" + p.Port + "/.\n";
            return files;
        }

        public static string Dockerfile() =>
            "FROM " + Image + "\n" +
            "COPY public/ /usr/share/nginx/html/\n" +
            "HEALTHCHECK --interval=10s --timeout=3s --retries=3 CMD wget -qO- http://127.0.0.1/health || exit 1\n" +
            "EXPOSE 80\n";

        public static string Compose(SiteProject p) =>
            "services:\n" +
            "  site:\n" +
            "    build: .\n" +
            "    image: monitoring-tools-site-" + Slug(p.Name) + ":" + p.Version + "\n" +
            "    ports:\n" +
            "      - \"" + p.Port.ToString(CultureInfo.InvariantCulture) + ":80\"\n" +
            "    restart: unless-stopped\n";

        public static string Slug(string s)
        {
            var t = Regex.Replace((s ?? "site").ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
            return t.Length == 0 ? "site" : t.Length > 40 ? t.Substring(0, 40).Trim('-') : t;
        }

        private static string H(string s) => WebUtility.HtmlEncode(s ?? "");

        private static string PageHtml(SiteProject p, SitePage page, string body, int depth)
        {
            var up = string.Concat(Enumerable.Repeat("../", depth));
            return "<!doctype html>\n<html lang=\"" + H(p.Token("lang", "en")) + "\">\n<head>\n<meta charset=\"utf-8\">\n" +
                   "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n" +
                   "<title>" + H(page.Name == "Home" ? p.Title : page.Name + " · " + p.Title) + "</title>\n" +
                   "<link rel=\"stylesheet\" href=\"" + up + "site.css\">\n</head>\n<body>\n" +
                   "<a class=\"skip\" href=\"#main\">Skip to content</a>\n<main id=\"main\">\n" + body + "</main>\n" +
                   "<script src=\"" + up + "site.js\" defer></script>\n</body>\n</html>\n";
        }

        private static string BaseCss(SiteProject p) =>
            ":root{--brand:" + p.Token("brand", "#C2410C") + ";--ink:" + p.Token("ink", "#2B211A") + ";--paper:" + p.Token("paper", "#FBF8F3") +
            ";--line:" + p.Token("line", "#E3D8CB") + ";--radius:" + p.Token("radius", "12px") + ";--font:" + p.Token("font", "system-ui, 'Segoe UI', Roboto, sans-serif") + "}\n" +
            "*{box-sizing:border-box}body{margin:0;background:var(--paper);color:var(--ink);font-family:var(--font);line-height:1.5}\n" +
            "img,video{max-width:100%;display:block}a{color:var(--brand)}\n" +
            ".skip{position:absolute;left:-999px}.skip:focus{left:12px;top:12px;background:#fff;padding:8px 12px;z-index:10}\n" +
            ":focus-visible{outline:3px solid var(--brand);outline-offset:3px}\n" +
            ".nav{display:flex;align-items:center;gap:20px;flex-wrap:wrap;padding:16px 28px;border-bottom:1px solid var(--line)}.nav .brand{font-weight:700;margin-right:auto;text-decoration:none;color:inherit}\n" +
            ".nav a{text-decoration:none}.menu{display:flex;gap:16px;flex-wrap:wrap;list-style:none;margin:0;padding:0}\n" +
            ".footer{padding:20px 28px;border-top:1px solid var(--line);display:flex;gap:18px;flex-wrap:wrap;font-size:.9em}\n" +
            ".btn{display:inline-flex;align-items:center;justify-content:center;text-decoration:none;font-weight:600;border:0;cursor:pointer;font:inherit}\n" +
            ".grid{display:grid}.cols{display:grid}.stack{display:flex}\n" +
            ".tabs [role=tablist]{display:flex;gap:6px;flex-wrap:wrap}.tabs [role=tab]{padding:8px 14px;border-radius:999px;border:1px solid var(--line);background:none;font:inherit;cursor:pointer}\n" +
            ".tabs [role=tab][aria-selected=true]{background:var(--brand);color:#fff;border-color:transparent}.tabs [role=tabpanel]{padding:12px 2px}\n" +
            "details{border:1px solid var(--line);border-radius:var(--radius);padding:10px 14px;margin-bottom:8px}summary{cursor:pointer;font-weight:600}\n" +
            ".carousel{display:flex;gap:12px;overflow-x:auto;scroll-snap-type:x mandatory}.carousel>*{flex:0 0 80%;scroll-snap-align:start;border-radius:var(--radius);background:#fff;border:1px solid var(--line);padding:24px}\n" +
            ".gallery{display:grid;gap:10px}.pricing{border:1px solid var(--line);border-radius:16px;padding:20px;background:#fff}.pricing .price{font-size:2em;font-weight:800}\n" +
            "blockquote{margin:0;padding:16px 20px;border-radius:var(--radius);background:#fff;border:1px solid var(--line)}\n" +
            "label{display:flex;flex-direction:column;gap:4px;font-weight:500}input,select,textarea{font:inherit;padding:10px 12px;border-radius:10px;border:1px solid var(--line);background:#fff}\n" +
            "label.inline{flex-direction:row;align-items:center;gap:8px}table{border-collapse:collapse;width:100%}th,td{text-align:left;padding:8px 10px;border-bottom:1px solid var(--line)}\n" +
            ".chart{display:flex;align-items:flex-end;gap:8px;height:160px}.chart span{flex:1;background:var(--brand);border-radius:6px 6px 0 0;position:relative}.chart span b{position:absolute;bottom:-1.6em;left:0;right:0;text-align:center;font-weight:400;font-size:.8em}\n" +
            "@media (max-width:560px){.grid,.cols{grid-template-columns:1fr!important}.nav{padding:12px 16px}}\n" +
            "@media (prefers-reduced-motion:reduce){*{transition:none!important;animation:none!important;scroll-behavior:auto!important}}\n";

        private const string SiteJs =
            "document.querySelectorAll('.tabs').forEach(function(t){var tabs=t.querySelectorAll('[role=tab]'),panels=t.querySelectorAll('[role=tabpanel]');" +
            "tabs.forEach(function(b,i){b.addEventListener('click',function(){tabs.forEach(function(x,j){x.setAttribute('aria-selected',j===i);panels[j].hidden=j!==i;});});});});\n" +
            "document.querySelectorAll('[data-copy]').forEach(function(b){b.addEventListener('click',function(){navigator.clipboard&&navigator.clipboard.writeText(b.getAttribute('data-copy'));});});\n" +
            "document.querySelectorAll('[data-toggle-next]').forEach(function(b){b.addEventListener('click',function(){var n=b.nextElementSibling;if(n)n.hidden=!n.hidden;});});\n";

        private static readonly Regex Unsafe = new Regex(@"<\s*script[\s\S]*?<\s*/\s*script\s*>|\son\w+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)|javascript:", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>Formatted text with scripts, event attributes and javascript: links removed.</summary>
        public static string CleanHtml(string html) => Unsafe.Replace(html ?? "", "");

        private static IEnumerable<string[]> Lines(string s, int parts) =>
            (s ?? "").Replace("\r", "").Split('\n').Where(l => l.Trim().Length > 0).Select(l => { var a = l.Split('|'); return Enumerable.Range(0, parts).Select(i => i < a.Length ? a[i].Trim() : "").ToArray(); });

        private static string Attrs(SiteElement e, string cls)
        {
            var sb = new StringBuilder();
            var id = e.Prop("html-id");
            sb.Append(" id=\"").Append(H(id.Length > 0 ? id : e.Id)).Append('"');
            var classes = (cls + " el-" + e.Id + " " + e.Prop("class")).Trim();
            sb.Append(" class=\"").Append(H(classes)).Append('"');
            foreach (var key in new[] { "aria-label", "role", "tabindex", "lang" })
            {
                var v = e.Prop(key);
                if (v.Length > 0) sb.Append(' ').Append(key).Append("=\"").Append(H(v)).Append('"');
            }
            foreach (var line in e.Prop("attrs").Replace("\r", "").Split('\n'))
            {
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                var name = line.Substring(0, eq).Trim().ToLowerInvariant();
                if (!Regex.IsMatch(name, "^[a-z][a-z0-9:_-]*$") || name.StartsWith("on", StringComparison.Ordinal) || name == "id" || name == "class" || name == "style") continue;
                sb.Append(' ').Append(name).Append("=\"").Append(H(line.Substring(eq + 1).Trim().Trim('"'))).Append('"');
            }
            var act = e.Prop("on-click"); var target = e.Prop("on-click-target");
            if (act == "copy-text" && target.Length > 0) sb.Append(" data-copy=\"").Append(H(target)).Append('"');
            if (act == "toggle-next") sb.Append(" data-toggle-next");
            return sb.ToString();
        }

        private static string Href(SiteElement e, string key = "href")
        {
            var act = e.Prop("on-click");
            var href = (act == "navigate" || act == "open-link" || act == "scroll-to") && e.Prop("on-click-target").Length > 0 ? e.Prop("on-click-target") : e.Prop(key, "#");
            if (href.TrimStart().StartsWith("javascript:", StringComparison.OrdinalIgnoreCase)) href = "#";
            return " href=\"" + H(href) + "\"" + (e.Prop("newtab") == "true" || act == "open-link" ? " target=\"_blank\" rel=\"noopener\"" : "");
        }

        private static string Text(SiteProject p, SiteElement e, string key)
        {
            var bind = e.Prop("bind-text");
            if (bind.Length > 0)
            {
                var v = Resolve(p, bind);
                if (v != null) return H(v);
            }
            return H(e.Prop(key));
        }

        /// <summary>The value a binding such as settings.title or Menu.name names, for the first row of a collection.</summary>
        public static string Resolve(SiteProject p, string bind)
        {
            int dot = bind.IndexOf('.');
            if (dot <= 0) return null;
            var a = bind.Substring(0, dot); var b = bind.Substring(dot + 1);
            if (a == "settings") return p.Tokens.TryGetValue(b, out var t) ? t : null;
            var c = p.Collections.FirstOrDefault(x => string.Equals(x.Name, a, StringComparison.OrdinalIgnoreCase));
            var row = c?.Rows.FirstOrDefault();
            return row != null && row.TryGetValue(b, out var v) ? v : null;
        }

        private static void Render(SiteProject p, SiteElement e, StringBuilder o, StringBuilder css, int indent)
        {
            if (e.Hidden) return;
            ElementCss(e, css, ".el-" + e.Id);
            var pad = new string(' ', indent);
            string inner()
            {
                var sb = new StringBuilder();
                foreach (var c in e.Children) Render(p, c, sb, css, indent + 2);
                return sb.ToString();
            }
            switch (e.Type)
            {
                case "section":
                    { var anchor = e.Prop("anchor"); o.Append(pad).Append("<section").Append(Attrs(e, "section")).Append(anchor.Length > 0 ? " data-anchor=\"" + H(anchor) + "\"" : "").Append(">\n").Append(anchor.Length > 0 ? pad + "  <a id=\"" + H(anchor) + "\"></a>\n" : "").Append(inner()).Append(pad).Append("</section>\n"); break; }
                case "container": o.Append(pad).Append("<div").Append(Attrs(e, "container")).Append(">\n").Append(inner()).Append(pad).Append("</div>\n"); break;
                case "stack": o.Append(pad).Append("<div").Append(Attrs(e, "stack")).Append(">\n").Append(inner()).Append(pad).Append("</div>\n"); break;
                case "grid": o.Append(pad).Append("<div").Append(Attrs(e, "grid")).Append(">\n").Append(inner()).Append(pad).Append("</div>\n"); break;
                case "columns": o.Append(pad).Append("<div").Append(Attrs(e, "cols")).Append(">\n").Append(inner()).Append(pad).Append("</div>\n"); break;
                case "card":
                    {
                        var coll = p.Collections.FirstOrDefault(x => string.Equals(x.Name, e.Prop("collection"), StringComparison.OrdinalIgnoreCase));
                        if (coll == null) { o.Append(pad).Append("<article").Append(Attrs(e, "card")).Append(">\n").Append(inner()).Append(pad).Append("</article>\n"); break; }
                        foreach (var row in coll.Rows)
                        {
                            o.Append(pad).Append("<article").Append(Attrs(e, "card")).Append(">\n");
                            foreach (var f in coll.Fields)
                                if (row.TryGetValue(f, out var v) && !string.IsNullOrWhiteSpace(v))
                                    o.Append(pad).Append("  <p data-field=\"").Append(H(f)).Append("\">").Append(H(v)).Append("</p>\n");
                            o.Append(pad).Append("</article>\n");
                        }
                        break;
                    }
                case "form":
                    o.Append(pad).Append("<form method=\"post\" action=\"").Append(H(e.Prop("action", "/api/submit"))).Append('"').Append(Attrs(e, "form stack")).Append(">\n").Append(inner()).Append(pad).Append("</form>\n"); break;
                case "spacer": o.Append(pad).Append("<div aria-hidden=\"true\"").Append(Attrs(e, "spacer")).Append("></div>\n"); break;
                case "heading":
                    { var lv = e.Prop("level", "2"); if (!"1234".Contains(lv) || lv.Length != 1) lv = "2"; o.Append(pad).Append("<h").Append(lv).Append(Attrs(e, "")).Append('>').Append(Text(p, e, "text")).Append("</h").Append(lv).Append(">\n"); break; }
                case "text": o.Append(pad).Append("<p").Append(Attrs(e, "")).Append('>').Append(Text(p, e, "text").Replace("\n", "<br>")).Append("</p>\n"); break;
                case "richtext": o.Append(pad).Append("<div").Append(Attrs(e, "rich")).Append(">\n").Append(pad).Append("  ").Append(CleanHtml(e.Prop("html"))).Append('\n').Append(pad).Append("</div>\n"); break;
                case "image":
                    {
                        var src = e.Prop("src");
                        if (src.Length == 0) o.Append(pad).Append("<div role=\"img\" aria-label=\"").Append(H(e.Prop("alt"))).Append('"').Append(Attrs(e, "placeholder")).Append("></div>\n");
                        else o.Append(pad).Append("<img src=\"").Append(H(src)).Append("\" alt=\"").Append(H(e.Prop("alt"))).Append("\" loading=\"lazy\"").Append(Attrs(e, "")).Append(">\n");
                        break;
                    }
                case "video": o.Append(pad).Append("<video src=\"").Append(H(e.Prop("src"))).Append('"').Append(e.Prop("controls") == "true" ? " controls" : "").Append(" preload=\"metadata\"").Append(Attrs(e, "")).Append("></video>\n"); break;
                case "icon":
                    {
                        var label = e.Prop("label");
                        o.Append(pad).Append("<span").Append(label.Length > 0 ? " role=\"img\" aria-label=\"" + H(label) + "\"" : " aria-hidden=\"true\"").Append(Attrs(e, "icon")).Append('>').Append(H(e.Prop("symbol"))).Append("</span>\n"); break;
                    }
                case "button":
                    if (e.Prop("on-click") == "copy-text" || e.Prop("on-click") == "toggle-next")
                        o.Append(pad).Append("<button type=\"button\"").Append(Attrs(e, "btn")).Append('>').Append(Text(p, e, "text")).Append("</button>\n");
                    else o.Append(pad).Append("<a").Append(Href(e)).Append(Attrs(e, "btn")).Append('>').Append(Text(p, e, "text")).Append("</a>\n");
                    break;
                case "link": o.Append(pad).Append("<a").Append(Href(e)).Append(Attrs(e, "")).Append('>').Append(Text(p, e, "text")).Append("</a>\n"); break;
                case "navbar":
                    o.Append(pad).Append("<nav").Append(Attrs(e, "nav")).Append(" aria-label=\"Main\"><a class=\"brand\" href=\"/\">").Append(H(e.Prop("brand"))).Append("</a><ul class=\"menu\">");
                    foreach (var it in Lines(e.Prop("items"), 2)) o.Append("<li><a href=\"").Append(H(it[1].Length > 0 ? it[1] : "#")).Append("\">").Append(H(it[0])).Append("</a></li>");
                    o.Append("</ul></nav>\n"); break;
                case "menu":
                    o.Append(pad).Append("<ul").Append(Attrs(e, "menu")).Append('>');
                    foreach (var it in Lines(e.Prop("items"), 2)) o.Append("<li><a href=\"").Append(H(it[1].Length > 0 ? it[1] : "#")).Append("\">").Append(H(it[0])).Append("</a></li>");
                    o.Append("</ul>\n"); break;
                case "footer":
                    o.Append(pad).Append("<footer").Append(Attrs(e, "footer")).Append("><span>").Append(H(e.Prop("text"))).Append("</span>");
                    foreach (var it in Lines(e.Prop("items"), 2)) o.Append("<a href=\"").Append(H(it[1].Length > 0 ? it[1] : "#")).Append("\">").Append(H(it[0])).Append("</a>");
                    o.Append("</footer>\n"); break;
                case "list":
                    { var tag = e.Prop("numbered") == "true" ? "ol" : "ul"; o.Append(pad).Append('<').Append(tag).Append(Attrs(e, "")).Append('>'); foreach (var it in Lines(e.Prop("items"), 1)) o.Append("<li>").Append(H(it[0])).Append("</li>"); o.Append("</").Append(tag).Append(">\n"); break; }
                case "table":
                    {
                        var rows = Lines(e.Prop("rows"), 32).ToList();
                        int n = rows.Count == 0 ? 0 : Math.Min(32, e.Prop("rows").Replace("\r", "").Split('\n').First(l => l.Trim().Length > 0).Split('|').Length);
                        o.Append(pad).Append("<div style=\"overflow-x:auto\"><table").Append(Attrs(e, "")).Append('>');
                        for (int r = 0; r < rows.Count; r++)
                        {
                            o.Append(r == 0 ? "<thead><tr>" : (r == 1 ? "<tbody><tr>" : "<tr>"));
                            for (int c = 0; c < n; c++) o.Append(r == 0 ? "<th scope=\"col\">" : "<td>").Append(H(rows[r][c])).Append(r == 0 ? "</th>" : "</td>");
                            o.Append(r == 0 ? "</tr></thead>" : "</tr>");
                        }
                        if (rows.Count > 1) o.Append("</tbody>");
                        o.Append("</table></div>\n"); break;
                    }
                case "tabs":
                    {
                        var items = Lines(e.Prop("items"), 2).ToList();
                        o.Append(pad).Append("<div").Append(Attrs(e, "tabs")).Append("><div role=\"tablist\">");
                        for (int i = 0; i < items.Count; i++) o.Append("<button type=\"button\" role=\"tab\" aria-selected=\"").Append(i == 0 ? "true" : "false").Append("\">").Append(H(items[i][0])).Append("</button>");
                        o.Append("</div>");
                        for (int i = 0; i < items.Count; i++) o.Append("<div role=\"tabpanel\"").Append(i == 0 ? "" : " hidden").Append('>').Append(H(items[i][1])).Append("</div>");
                        o.Append("</div>\n"); break;
                    }
                case "accordion":
                    o.Append(pad).Append("<div").Append(Attrs(e, "accordion")).Append('>');
                    foreach (var it in Lines(e.Prop("items"), 2)) o.Append("<details><summary>").Append(H(it[0])).Append("</summary><p>").Append(H(it[1])).Append("</p></details>");
                    o.Append("</div>\n"); break;
                case "carousel":
                    o.Append(pad).Append("<div").Append(Attrs(e, "carousel")).Append(" tabindex=\"0\" aria-label=\"Slides\">");
                    foreach (var it in Lines(e.Prop("items"), 1))
                        o.Append(Regex.IsMatch(it[0], @"^(https?:|/|\./).+\.(png|jpe?g|gif|webp|svg)$", RegexOptions.IgnoreCase) ? "<img src=\"" + H(it[0]) + "\" alt=\"\">" : "<div>" + H(it[0]) + "</div>");
                    o.Append("</div>\n"); break;
                case "gallery":
                    {
                        int cols = int.TryParse(e.Prop("columns", "3"), out var cc) ? Math.Max(1, Math.Min(6, cc)) : 3;
                        o.Append(pad).Append("<div").Append(Attrs(e, "gallery")).Append(" style=\"grid-template-columns:repeat(").Append(cols).Append(",minmax(0,1fr))\">");
                        foreach (var it in Lines(e.Prop("items"), 1)) o.Append("<img src=\"").Append(H(it[0])).Append("\" alt=\"\" loading=\"lazy\">");
                        o.Append("</div>\n"); break;
                    }
                case "pricing":
                    o.Append(pad).Append("<div").Append(Attrs(e, "pricing")).Append("><h3>").Append(H(e.Prop("plan"))).Append("</h3><p class=\"price\">").Append(H(e.Prop("price"))).Append("</p><ul>");
                    foreach (var it in Lines(e.Prop("items"), 1)) o.Append("<li>").Append(H(it[0])).Append("</li>");
                    o.Append("</ul><a class=\"btn\" style=\"background:var(--brand);color:#fff;padding:10px 20px;border-radius:999px\" href=\"#\">").Append(H(e.Prop("cta"))).Append("</a></div>\n"); break;
                case "testimonial":
                    o.Append(pad).Append("<figure").Append(Attrs(e, "")).Append("><blockquote>").Append(H(e.Prop("quote"))).Append("</blockquote><figcaption>").Append(H(e.Prop("who"))).Append("</figcaption></figure>\n"); break;
                case "input":
                    {
                        var kind = e.Prop("kind", "text"); var req = e.Prop("required") == "true" ? " required" : ""; var ph = e.Prop("placeholder");
                        var phA = ph.Length > 0 ? " placeholder=\"" + H(ph) + "\"" : "";
                        o.Append(pad).Append("<label").Append(Attrs(e, "")).Append('>').Append(H(e.Prop("label")))
                         .Append(kind == "textarea" ? "<textarea name=\"" + H(e.Prop("name")) + "\"" + req + phA + "></textarea>" : "<input type=\"" + H(kind) + "\" name=\"" + H(e.Prop("name")) + "\"" + req + phA + ">")
                         .Append("</label>\n"); break;
                    }
                case "select":
                    o.Append(pad).Append("<label").Append(Attrs(e, "")).Append('>').Append(H(e.Prop("label"))).Append("<select name=\"").Append(H(e.Prop("name"))).Append("\">");
                    foreach (var it in Lines(e.Prop("items"), 1)) o.Append("<option>").Append(H(it[0])).Append("</option>");
                    o.Append("</select></label>\n"); break;
                case "checkbox":
                    o.Append(pad).Append("<label class=\"inline\"").Append(Attrs(e, "inline")).Append("><input type=\"checkbox\" name=\"").Append(H(e.Prop("name"))).Append("\">").Append(H(e.Prop("label"))).Append("</label>\n"); break;
                case "switch":
                    o.Append(pad).Append("<label class=\"inline\"").Append(Attrs(e, "inline")).Append("><input type=\"checkbox\" role=\"switch\" name=\"").Append(H(e.Prop("name"))).Append("\">").Append(H(e.Prop("label"))).Append("</label>\n"); break;
                case "submit": o.Append(pad).Append("<button type=\"submit\"").Append(Attrs(e, "btn")).Append('>').Append(H(e.Prop("text"))).Append("</button>\n"); break;
                case "chart":
                    {
                        var pts = Lines(e.Prop("data"), 2).Select(x => (x[0], double.TryParse(x[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0)).ToList();
                        double max = pts.Count == 0 ? 1 : Math.Max(1e-9, pts.Max(x => x.Item2));
                        o.Append(pad).Append("<div").Append(Attrs(e, "chart")).Append(" role=\"img\" aria-label=\"").Append(H(string.Join(", ", pts.Select(x => x.Item1 + " " + x.Item2.ToString(CultureInfo.InvariantCulture))))).Append("\">");
                        foreach (var pt in pts) o.Append("<span style=\"height:").Append((pt.Item2 / max * 100).ToString("0.#", CultureInfo.InvariantCulture)).Append("%\"><b>").Append(H(pt.Item1)).Append("</b></span>");
                        o.Append("</div>\n"); break;
                    }
                case "map":
                    { var place = e.Prop("place"); o.Append(pad).Append("<a").Append(Attrs(e, "map")).Append(" href=\"https://www.openstreetmap.org/search?query=").Append(WebUtility.UrlEncode(place)).Append("\" target=\"_blank\" rel=\"noopener\">").Append(H(place.Length > 0 ? "Open " + place + " on the map" : "Open the map")).Append("</a>\n"); break; }
                case "embed": o.Append(pad).Append("<div").Append(Attrs(e, "embed")).Append(">\n").Append(pad).Append("  ").Append(CleanHtml(e.Prop("html"))).Append('\n').Append(pad).Append("</div>\n"); break;
                default: o.Append(pad).Append("<div").Append(Attrs(e, "")).Append(">\n").Append(inner()).Append(pad).Append("</div>\n"); break;
            }
        }

        private static readonly Regex CssValue = new Regex(@"^[^{}<>;]*$", RegexOptions.Compiled);

        /// <summary>The element's settings as CSS: desktop rules, :hover and :focus-visible rules, then each breakpoint's overrides.</summary>
        private static void ElementCss(SiteElement e, StringBuilder css, string sel)
        {
            string Decls(IEnumerable<KeyValuePair<string, string>> kv, string prefix)
            {
                var sb = new StringBuilder();
                foreach (var d in kv)
                {
                    bool has = d.Key.Contains(':');
                    if (prefix == null ? has : !d.Key.StartsWith(prefix + ":", StringComparison.Ordinal)) continue;
                    var name = prefix == null ? d.Key : d.Key.Substring(prefix.Length + 1);
                    if (!Regex.IsMatch(name, "^[a-z-]+$") || string.IsNullOrWhiteSpace(d.Value) || !CssValue.IsMatch(d.Value)) continue;
                    sb.Append(name).Append(':').Append(d.Value.Trim()).Append(';');
                }
                return sb.ToString();
            }
            var baseDecl = Decls(e.Style, null);
            if (e.Type == "stack") baseDecl = "flex-direction:" + (e.Prop("direction") == "row" ? "row" : "column") + ";" + (e.Prop("wrap") == "true" ? "flex-wrap:wrap;" : "") + baseDecl;
            if (e.Type == "grid" || e.Type == "columns")
            {
                int n = int.TryParse(e.Prop("columns", e.Type == "grid" ? "3" : "2"), out var c) ? Math.Max(1, Math.Min(12, c)) : 2;
                baseDecl = "grid-template-columns:repeat(" + n + ",minmax(0,1fr));" + baseDecl;
            }
            if (e.Type == "form") baseDecl = "flex-direction:column;" + baseDecl;
            if (e.Type == "image" && e.Prop("src").Length == 0) baseDecl = "min-height:160px;background:linear-gradient(135deg,#E9C9A1,#C27E4A);" + baseDecl;
            var custom = e.Prop("css");
            if (custom.Length > 0 && !custom.Contains('{') && !custom.Contains('}') && !custom.Contains('<')) baseDecl += custom.Trim().TrimEnd(';') + ";";
            if (baseDecl.Length > 0) css.Append(sel).Append('{').Append(baseDecl).Append("}\n");
            var hover = Decls(e.Style, "hover"); if (hover.Length > 0) css.Append(sel).Append(":hover{").Append(hover).Append("}\n");
            var focus = Decls(e.Style, "focus"); if (focus.Length > 0) css.Append(sel).Append(":focus-visible{").Append(focus).Append("}\n");
            foreach (var bp in new[] { Breakpoints.Tablet, Breakpoints.Phone })
                if (e.Overrides.TryGetValue(bp, out var o))
                {
                    var d = Decls(o, null);
                    if (d.Length > 0) css.Append("@media ").Append(Breakpoints.Media(bp)).Append('{').Append(sel).Append('{').Append(d).Append("}}\n");
                }
        }
    }
}
