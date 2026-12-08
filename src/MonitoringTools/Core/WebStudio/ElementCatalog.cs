using System;
using System.Collections.Generic;
using System.Linq;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>What a setting edits and how the inspector shows it.</summary>
    public enum FieldKind { Text, Multiline, Choice, Color, Length, Number, Switch }

    public sealed class FieldSpec
    {
        public string Key, Label, Help;
        public FieldKind Kind;
        public string[] Choices;
        public FieldSpec(string key, string label, FieldKind kind, string help = null, params string[] choices)
        { Key = key; Label = label; Kind = kind; Help = help; Choices = choices; }
    }

    /// <summary>One kind of element the palette offers: its label, category, icon, whether it holds children, and its defaults.</summary>
    public sealed class ElementKind
    {
        public string Type, Label, Category, Icon;
        public bool Container;
        public Dictionary<string, string> DefaultProps = new Dictionary<string, string>(StringComparer.Ordinal);
        public Dictionary<string, string> DefaultStyle = new Dictionary<string, string>(StringComparer.Ordinal);
        public List<FieldSpec> Content = new List<FieldSpec>();
    }

    /// <summary>
    /// Every element the studio can place, grouped as the palette shows them, and the settings each section of the
    /// inspector offers. Content settings differ by element; layout, style, states, accessibility and advanced settings are
    /// shared by every element.
    /// </summary>
    public static class ElementCatalog
    {
        public static readonly string[] Categories = { "Layout", "Basic", "Navigation", "Content", "Forms", "Data and embeds" };

        // icon paths on a 24 px grid, stroked
        private const string ISection = "M3 5h18v14H3zM3 10h18", IContainer = "M4 4h16v16H4z", IStack = "M5 4h14v4H5zM5 10h14v4H5zM5 16h14v4H5z",
            IGrid = "M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z", IColumns = "M3 5h5v14H3zM9.5 5h5v14h-5zM16 5h5v14h-5z", ISpacer = "M12 4v16M8 8l4-4 4 4M8 16l4 4 4-4",
            IHeading = "M6 5v14M18 5v14M6 12h12", IText = "M5 6h14M5 10h14M5 14h10M5 18h7", IRich = "M5 6h14M5 10h9M5 14h14M5 18h6",
            IImage = "M3 5h18v14H3zM21 16l-5-5-8 8", IVideo = "M3 6h13v12H3zM16 10l5-3v10l-5-3", IIcon = "M12 4l2.4 5 5.6.6-4.2 3.8 1.2 5.6L12 16.3 7 19l1.2-5.6L4 9.6 9.6 9z",
            IButton = "M3 8h18v8H3zM8 12h8", ILink = "M10 14a4 4 0 0 0 5.7 0l3-3a4 4 0 0 0-5.7-5.7l-1 1M14 10a4 4 0 0 0-5.7 0l-3 3a4 4 0 0 0 5.7 5.7l1-1",
            INav = "M3 5h18v5H3zM6 7.5h3M13 7.5h2", IMenu = "M4 7h16M4 12h16M4 17h16", IFooter = "M3 14h18v5H3z",
            ICard = "M4 4h16v16H4zM4 11h16M7 14h7", IList = "M9 6h11M9 12h11M9 18h11M5 6h.01M5 12h.01M5 18h.01", ITable = "M3 5h18v14H3zM3 10h18M3 15h18M9 5v14",
            ITabs = "M3 19V8h6V5h6v3h6v11z", IAccordion = "M3 4h18v5H3zM3 11h18v9H3z", ICarousel = "M6 5h12v14H6zM3 8v8M21 8v8",
            IGallery = "M3 3h8v8H3zM13 3h8v8h-8zM3 13h8v8H3zM13 13h8v8h-8z", IPrice = "M12 3v18M16 7h-6a2.5 2.5 0 0 0 0 5h4a2.5 2.5 0 0 1 0 5H8",
            IQuote = "M7 11h4v6H5v-4a6 6 0 0 1 4-6M17 11h4v6h-6v-4a6 6 0 0 1 4-6", IForm = "M4 3h16v18H4zM8 8h8M8 12h8M8 16h4", IInput = "M3 7h18v10H3zM7 10v4",
            ISelect = "M3 7h18v10H3zM14 11l2 2 2-2", ICheck = "M4 4h16v16H4zM8 12l3 3 5-6", ISwitch = "M3 7h18v10H3zM16 9a3 3 0 1 1 0 6 3 3 0 0 1 0-6",
            IChart = "M4 20V4M4 20h16M7 15l4-4 3 3 5-6", IMap = "M3 6l6-2 6 2 6-2v14l-6 2-6-2-6 2zM9 4v14M15 6v14", ICode = "M8 8l-4 4 4 4M16 8l4 4-4 4M14 5l-4 14";

        private static readonly List<ElementKind> All = Build();
        private static readonly Dictionary<string, ElementKind> ByType = All.ToDictionary(k => k.Type, StringComparer.Ordinal);

        public static IReadOnlyList<ElementKind> Kinds => All;
        public static ElementKind Get(string type) => type != null && ByType.TryGetValue(type, out var k) ? k : type == "page" ? Page : null;
        public static readonly ElementKind Page = new ElementKind { Type = "page", Label = "Page", Category = "Layout", Icon = "M7 3h7l5 5v13H7zM14 3v5h5", Container = true };

        public static bool IsContainer(string type) => Get(type)?.Container == true;

        private static List<ElementKind> Build()
        {
            var l = new List<ElementKind>();
            ElementKind K(string type, string label, string cat, string icon, bool container = false)
            {
                var k = new ElementKind { Type = type, Label = label, Category = cat, Icon = icon, Container = container };
                l.Add(k); return k;
            }
            FieldSpec T(string key, string label, string help = null) => new FieldSpec(key, label, FieldKind.Text, help);
            FieldSpec M(string key, string label, string help = null) => new FieldSpec(key, label, FieldKind.Multiline, help);
            FieldSpec C(string key, string label, params string[] choices) => new FieldSpec(key, label, FieldKind.Choice, null, choices);
            FieldSpec S(string key, string label, string help = null) => new FieldSpec(key, label, FieldKind.Switch, help);
            FieldSpec N(string key, string label, string help = null) => new FieldSpec(key, label, FieldKind.Number, help);

            var k = K("section", "Section", "Layout", ISection, true);
            k.DefaultStyle["padding"] = "48px 32px"; k.Content.Add(T("anchor", "Anchor name", "Lets a link jump here, as #name."));
            k = K("container", "Container", "Layout", IContainer, true); k.DefaultStyle["max-width"] = "1120px"; k.DefaultStyle["margin"] = "0 auto";
            k = K("stack", "Stack", "Layout", IStack, true); k.DefaultProps["direction"] = "column"; k.DefaultStyle["gap"] = "12px";
            k.Content.Add(C("direction", "Direction", "column", "row")); k.Content.Add(S("wrap", "Wrap onto new lines"));
            k = K("grid", "Grid", "Layout", IGrid, true); k.DefaultProps["columns"] = "3"; k.DefaultStyle["gap"] = "16px";
            k.Content.Add(N("columns", "Columns", "On phones the grid becomes one column unless the Responsive section says otherwise."));
            k = K("columns", "Columns", "Layout", IColumns, true); k.DefaultProps["columns"] = "2"; k.DefaultStyle["gap"] = "24px"; k.Content.Add(N("columns", "Columns"));
            k = K("spacer", "Spacer", "Layout", ISpacer); k.DefaultStyle["height"] = "32px";

            k = K("heading", "Heading", "Basic", IHeading); k.DefaultProps["text"] = "A clear headline"; k.DefaultProps["level"] = "2";
            k.Content.Add(T("text", "Text")); k.Content.Add(C("level", "Level", "1", "2", "3", "4"));
            k = K("text", "Text", "Basic", IText); k.DefaultProps["text"] = "A short paragraph that says what this part of the page is for."; k.Content.Add(M("text", "Text"));
            k = K("richtext", "Rich text", "Basic", IRich); k.DefaultProps["html"] = "<p>Rich text with <strong>bold</strong> and <a href=\"#\">links</a>.</p>";
            k.Content.Add(M("html", "Formatted text", "Kept as written. Scripts and event attributes are removed when the site is built."));
            k = K("image", "Image", "Basic", IImage); k.DefaultProps["src"] = ""; k.DefaultProps["alt"] = "Describe the picture"; k.DefaultStyle["border-radius"] = "12px";
            k.Content.Add(T("src", "Picture address or file")); k.Content.Add(T("alt", "Alternative text", "Read aloud by screen readers. Leave empty only for decoration."));
            k = K("video", "Video", "Basic", IVideo); k.Content.Add(T("src", "Video address or file")); k.Content.Add(S("controls", "Show controls")); k.DefaultProps["controls"] = "true";
            k = K("icon", "Icon", "Basic", IIcon); k.DefaultProps["symbol"] = "★"; k.Content.Add(T("symbol", "Symbol or character")); k.Content.Add(T("label", "Accessible label"));
            k = K("button", "Button", "Basic", IButton); k.DefaultProps["text"] = "Get started"; k.DefaultProps["href"] = "#";
            k.DefaultStyle["background"] = "var(--brand)"; k.DefaultStyle["color"] = "#ffffff"; k.DefaultStyle["padding"] = "12px 24px"; k.DefaultStyle["border-radius"] = "999px";
            k.Content.Add(T("text", "Label")); k.Content.Add(T("href", "Link to", "A page route such as /menu, an anchor such as #contact, or a full address."));
            k.Content.Add(S("newtab", "Open in a new tab"));
            k = K("link", "Link", "Basic", ILink); k.DefaultProps["text"] = "Read more"; k.DefaultProps["href"] = "#"; k.Content.Add(T("text", "Text")); k.Content.Add(T("href", "Link to")); k.Content.Add(S("newtab", "Open in a new tab"));

            k = K("navbar", "Nav bar", "Navigation", INav); k.DefaultProps["brand"] = "My site"; k.DefaultProps["items"] = "Home|/\nAbout|/about";
            k.Content.Add(T("brand", "Brand name")); k.Content.Add(M("items", "Links, one per line", "Write each as Label|/route."));
            k = K("menu", "Menu", "Navigation", IMenu); k.DefaultProps["items"] = "First|#\nSecond|#"; k.Content.Add(M("items", "Links, one per line", "Write each as Label|/route."));
            k = K("footer", "Footer", "Navigation", IFooter); k.DefaultProps["text"] = "© My site"; k.DefaultProps["items"] = ""; k.Content.Add(T("text", "Text")); k.Content.Add(M("items", "Links, one per line"));

            k = K("card", "Card", "Content", ICard, true); k.DefaultStyle["padding"] = "16px"; k.DefaultStyle["border"] = "1px solid var(--line)"; k.DefaultStyle["border-radius"] = "16px"; k.DefaultStyle["background"] = "#ffffff";
            k.Content.Add(T("collection", "Repeat for each row of", "The name of a collection. Leave empty for one card."));
            k = K("list", "List", "Content", IList); k.DefaultProps["items"] = "First point\nSecond point\nThird point"; k.Content.Add(M("items", "Items, one per line")); k.Content.Add(S("numbered", "Numbered"));
            k = K("table", "Table", "Content", ITable); k.DefaultProps["rows"] = "Name|Price\nCoffee|3.50\nTea|3.00"; k.Content.Add(M("rows", "Rows, cells split by |", "The first row is the header."));
            k = K("tabs", "Tabs", "Content", ITabs); k.DefaultProps["items"] = "First|What the first tab says.\nSecond|What the second tab says."; k.Content.Add(M("items", "Tabs, one per line", "Write each as Title|Text."));
            k = K("accordion", "Accordion", "Content", IAccordion); k.DefaultProps["items"] = "A question|Its answer.\nAnother question|Another answer."; k.Content.Add(M("items", "Items, one per line", "Write each as Title|Text."));
            k = K("carousel", "Carousel", "Content", ICarousel); k.DefaultProps["items"] = "Slide one\nSlide two\nSlide three"; k.Content.Add(M("items", "Slides, one per line", "A picture address, or text."));
            k = K("gallery", "Gallery", "Content", IGallery); k.DefaultProps["items"] = ""; k.DefaultProps["columns"] = "3"; k.Content.Add(M("items", "Pictures, one address per line")); k.Content.Add(N("columns", "Columns"));
            k = K("pricing", "Pricing", "Content", IPrice); k.DefaultProps["plan"] = "Standard"; k.DefaultProps["price"] = "[YOUR PRICE]"; k.DefaultProps["items"] = "What is included\nAnother benefit"; k.DefaultProps["cta"] = "Choose";
            k.Content.Add(T("plan", "Plan name")); k.Content.Add(T("price", "Price")); k.Content.Add(M("items", "Features, one per line")); k.Content.Add(T("cta", "Button label"));
            k = K("testimonial", "Testimonial", "Content", IQuote); k.DefaultProps["quote"] = "[A REAL QUOTE FROM A REAL PERSON]"; k.DefaultProps["who"] = "[NAME, ROLE]";
            k.Content.Add(M("quote", "Quote", "Only publish words a real person said and agreed to share.")); k.Content.Add(T("who", "Who said it"));

            k = K("form", "Form", "Forms", IForm, true); k.DefaultProps["action"] = "/api/submit"; k.DefaultProps["store"] = "Submissions"; k.DefaultStyle["gap"] = "12px";
            k.Content.Add(T("action", "Send to")); k.Content.Add(T("store", "Keep submissions in collection")); k.Content.Add(T("success", "Message after sending"));
            k = K("input", "Input", "Forms", IInput); k.DefaultProps["label"] = "Your name"; k.DefaultProps["name"] = "name"; k.DefaultProps["kind"] = "text";
            k.Content.Add(T("label", "Label")); k.Content.Add(T("name", "Field name")); k.Content.Add(C("kind", "Kind", "text", "email", "tel", "number", "date", "password", "textarea")); k.Content.Add(S("required", "Required")); k.Content.Add(T("placeholder", "Placeholder"));
            k = K("select", "Select", "Forms", ISelect); k.DefaultProps["label"] = "Choose one"; k.DefaultProps["name"] = "choice"; k.DefaultProps["items"] = "First\nSecond";
            k.Content.Add(T("label", "Label")); k.Content.Add(T("name", "Field name")); k.Content.Add(M("items", "Options, one per line"));
            k = K("checkbox", "Checkbox", "Forms", ICheck); k.DefaultProps["label"] = "I agree"; k.DefaultProps["name"] = "agree"; k.Content.Add(T("label", "Label")); k.Content.Add(T("name", "Field name"));
            k = K("switch", "Switch", "Forms", ISwitch); k.DefaultProps["label"] = "Send me updates"; k.DefaultProps["name"] = "updates"; k.Content.Add(T("label", "Label")); k.Content.Add(T("name", "Field name"));
            k = K("submit", "Submit", "Forms", IButton); k.DefaultProps["text"] = "Send"; k.DefaultStyle["background"] = "var(--brand)"; k.DefaultStyle["color"] = "#ffffff"; k.DefaultStyle["padding"] = "12px 24px"; k.DefaultStyle["border-radius"] = "999px";
            k.Content.Add(T("text", "Label"));

            k = K("chart", "Chart", "Data and embeds", IChart); k.DefaultProps["data"] = "Mon|3\nTue|5\nWed|4\nThu|7\nFri|6"; k.DefaultProps["kind"] = "bars";
            k.Content.Add(M("data", "Values, one per line", "Write each as Label|Number.")); k.Content.Add(C("kind", "Kind", "bars", "line"));
            k = K("map", "Map", "Data and embeds", IMap); k.DefaultProps["place"] = ""; k.Content.Add(T("place", "Address or place", "Shown as a link to the map service; no tracking script is added."));
            k = K("embed", "Code embed", "Data and embeds", ICode); k.DefaultProps["html"] = "<!-- your HTML -->"; k.Content.Add(M("html", "HTML", "Inserted as written. Check anything you paste here."));
            return l;
        }

        /// <summary>Layout settings every element has, as CSS properties.</summary>
        public static readonly FieldSpec[] Layout =
        {
            new FieldSpec("display", "Display", FieldKind.Choice, null, "", "block", "inline-block", "flex", "grid", "none"),
            new FieldSpec("width", "Width", FieldKind.Length, "Any CSS length: 320px, 50%, auto."),
            new FieldSpec("max-width", "Max width", FieldKind.Length),
            new FieldSpec("min-height", "Min height", FieldKind.Length),
            new FieldSpec("height", "Height", FieldKind.Length),
            new FieldSpec("padding", "Padding", FieldKind.Length, "One to four values: top right bottom left."),
            new FieldSpec("margin", "Margin", FieldKind.Length),
            new FieldSpec("gap", "Gap between children", FieldKind.Length),
            new FieldSpec("justify-content", "Spread along", FieldKind.Choice, null, "", "flex-start", "center", "flex-end", "space-between", "space-around"),
            new FieldSpec("align-items", "Align across", FieldKind.Choice, null, "", "stretch", "flex-start", "center", "flex-end"),
            new FieldSpec("text-align", "Text alignment", FieldKind.Choice, null, "", "left", "center", "right"),
        };

        /// <summary>Style settings every element has, as CSS properties.</summary>
        public static readonly FieldSpec[] Style =
        {
            new FieldSpec("background", "Fill", FieldKind.Color, "A colour such as #C2410C, a token such as var(--brand), or a gradient."),
            new FieldSpec("color", "Text colour", FieldKind.Color),
            new FieldSpec("font-family", "Font", FieldKind.Text),
            new FieldSpec("font-size", "Text size", FieldKind.Length),
            new FieldSpec("font-weight", "Weight", FieldKind.Choice, null, "", "400", "500", "600", "700", "800"),
            new FieldSpec("line-height", "Line height", FieldKind.Length),
            new FieldSpec("border", "Border", FieldKind.Text, "For example 1px solid #E3D8CB."),
            new FieldSpec("border-radius", "Corner radius", FieldKind.Length),
            new FieldSpec("box-shadow", "Shadow", FieldKind.Text, "For example 0 8px 24px rgba(0,0,0,.12)."),
            new FieldSpec("opacity", "Opacity", FieldKind.Number, "0 to 1."),
        };

        /// <summary>Hover and focus settings, written as :hover and :focus-visible rules.</summary>
        public static readonly FieldSpec[] States =
        {
            new FieldSpec("hover:background", "Fill on hover", FieldKind.Color),
            new FieldSpec("hover:color", "Text colour on hover", FieldKind.Color),
            new FieldSpec("hover:transform", "Move on hover", FieldKind.Text, "For example translateY(-2px)."),
            new FieldSpec("focus:outline", "Focus ring", FieldKind.Text, "Leave empty for the site's clear default focus ring."),
            new FieldSpec("transition", "Transition", FieldKind.Text, "For example all .18s ease. Visitors who ask for reduced motion get none."),
        };

        public static readonly FieldSpec[] Accessibility =
        {
            new FieldSpec("aria-label", "Accessible name", FieldKind.Text, "What a screen reader says for this element."),
            new FieldSpec("role", "Role", FieldKind.Choice, null, "", "region", "navigation", "banner", "contentinfo", "complementary", "button", "link", "img", "presentation"),
            new FieldSpec("tabindex", "Tab order", FieldKind.Choice, null, "", "0", "-1"),
            new FieldSpec("lang", "Language of this part", FieldKind.Text, "For example yue-HK."),
        };

        public static readonly FieldSpec[] Advanced =
        {
            new FieldSpec("html-id", "Element id", FieldKind.Text),
            new FieldSpec("class", "Classes", FieldKind.Text),
            new FieldSpec("attrs", "Attributes", FieldKind.Multiline, "One per line, as name=value. Event attributes such as onclick are removed."),
            new FieldSpec("css", "Custom CSS", FieldKind.Multiline, "Declarations for this element, such as letter-spacing: .2px;"),
        };

        public static readonly FieldSpec[] Data =
        {
            new FieldSpec("bind-text", "Text from", FieldKind.Text, "collection.field or settings.key. The canvas and preview show the real value."),
            new FieldSpec("show-when", "Show only when", FieldKind.Text, "settings.key is true, or empty to always show."),
        };

        public static readonly FieldSpec[] Actions =
        {
            new FieldSpec("on-click", "When clicked", FieldKind.Choice, null, "", "navigate", "open-link", "scroll-to", "submit-form", "toggle-next", "copy-text"),
            new FieldSpec("on-click-target", "Target", FieldKind.Text, "A route, an address, #anchor or the text to copy."),
            new FieldSpec("track", "Track as event", FieldKind.Text, "A name written to the site's own log; nothing is sent to other services."),
        };
    }
}
