// The web studio's element catalogue, the same as the app's (src/MonitoringTools/Core/WebStudio/ElementCatalog.cs):
// every element the palette offers, its defaults, and the settings each inspector section edits. Keep the two in step;
// the build checks that the page and the app generate the same site from the same project.

export const CATEGORIES = ['Layout', 'Basic', 'Navigation', 'Content', 'Sections', 'Media', 'Forms', 'Interactive', 'Smart features', 'Data and embeds'];

const ICON = {
  section: 'M3 5h18v14H3zM3 10h18', container: 'M4 4h16v16H4z', stack: 'M5 4h14v4H5zM5 10h14v4H5zM5 16h14v4H5z',
  grid: 'M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z', columns: 'M3 5h5v14H3zM9.5 5h5v14h-5zM16 5h5v14h-5z', spacer: 'M12 4v16M8 8l4-4 4 4M8 16l4 4 4-4',
  heading: 'M6 5v14M18 5v14M6 12h12', text: 'M5 6h14M5 10h14M5 14h10M5 18h7', rich: 'M5 6h14M5 10h9M5 14h14M5 18h6',
  image: 'M3 5h18v14H3zM21 16l-5-5-8 8', video: 'M3 6h13v12H3zM16 10l5-3v10l-5-3', icon: 'M12 4l2.4 5 5.6.6-4.2 3.8 1.2 5.6L12 16.3 7 19l1.2-5.6L4 9.6 9.6 9z',
  button: 'M3 8h18v8H3zM8 12h8', link: 'M10 14a4 4 0 0 0 5.7 0l3-3a4 4 0 0 0-5.7-5.7l-1 1M14 10a4 4 0 0 0-5.7 0l-3 3a4 4 0 0 0 5.7 5.7l1-1',
  nav: 'M3 5h18v5H3zM6 7.5h3M13 7.5h2', menu: 'M4 7h16M4 12h16M4 17h16', footer: 'M3 14h18v5H3z',
  card: 'M4 4h16v16H4zM4 11h16M7 14h7', list: 'M9 6h11M9 12h11M9 18h11M5 6h.01M5 12h.01M5 18h.01', table: 'M3 5h18v14H3zM3 10h18M3 15h18M9 5v14',
  tabs: 'M3 19V8h6V5h6v3h6v11z', accordion: 'M3 4h18v5H3zM3 11h18v9H3z', carousel: 'M6 5h12v14H6zM3 8v8M21 8v8',
  gallery: 'M3 3h8v8H3zM13 3h8v8h-8zM3 13h8v8H3zM13 13h8v8h-8z', price: 'M12 3v18M16 7h-6a2.5 2.5 0 0 0 0 5h4a2.5 2.5 0 0 1 0 5H8',
  quote: 'M7 11h4v6H5v-4a6 6 0 0 1 4-6M17 11h4v6h-6v-4a6 6 0 0 1 4-6', form: 'M4 3h16v18H4zM8 8h8M8 12h8M8 16h4', input: 'M3 7h18v10H3zM7 10v4',
  select: 'M3 7h18v10H3zM14 11l2 2 2-2', check: 'M4 4h16v16H4zM8 12l3 3 5-6', switch: 'M3 7h18v10H3zM16 9a3 3 0 1 1 0 6 3 3 0 0 1 0-6',
  chart: 'M4 20V4M4 20h16M7 15l4-4 3 3 5-6', map: 'M3 6l6-2 6 2 6-2v14l-6 2-6-2-6 2zM9 4v14M15 6v14', code: 'M8 8l-4 4 4 4M16 8l4 4-4 4M14 5l-4 14',
  page: 'M7 3h7l5 5v13H7zM14 3v5h5',
  divider: 'M3 12h18', badge: 'M4 8h16v8H4z', kbd: 'M3 7h18v10H3zM7 11h2M11 11h2M15 11h2M8 14h8', callout: 'M12 3l10 18H2zM12 10v4M12 17h.01',
  avatar: 'M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM4 21a8 8 0 0 1 16 0', crumbs: 'M3 12h4l2-3 2 3h4l2-3 2 3', pager: 'M4 8h4v8H4zM10 8h4v8h-4zM16 8h4v8h-4z',
  totop: 'M12 19V5M6 11l6-6 6 6', social: 'M18 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6zM6 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6zM18 22a3 3 0 1 0 0-6 3 3 0 0 0 0 6zM8.6 13.5l6.8 4M15.4 6.5l-6.8 4',
  toc: 'M4 6h16M8 12h12M8 18h12M4 12h.01M4 18h.01', announce: 'M3 10v4l13 5V5zM16 9a3 3 0 0 1 0 6', stat: 'M4 20V10M10 20V4M16 20v-7M22 20H2',
  progress: 'M3 10h18v4H3zM3 12h11', rating: 'M12 4l2.4 5 5.6.6-4.2 3.8 1.2 5.6L12 16.3 7 19l1.2-5.6L4 9.6 9.6 9z', timeline: 'M6 3v18M6 7h12M6 13h9M6 19h12',
  steps: 'M4 18h4v-4h4v-4h4V6h4', features: 'M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM16.5 13v7M13 16.5h7', person: 'M12 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM4 21a8 8 0 0 1 16 0',
  logos: 'M4 8h4v8H4zM10 8h4v8h-4zM16 8h4v8h-4z', contact: 'M4 5h16v14H4zM4 7l8 6 8-6', hero: 'M3 4h18v16H3zM6 9h7M6 12h5M15 8h3v6h-3z',
  ctaband: 'M3 8h18v8H3zM15 12h3', newsletter: 'M4 6h16v12H4zM4 8l8 5 8-5', split: 'M3 5h8v14H3zM14 8h7M14 12h7M14 16h4', audio: 'M9 18V6l10-2v12M9 18a3 3 0 1 1-6 0 3 3 0 0 1 6 0zM19 16a3 3 0 1 1-6 0 3 3 0 0 1 6 0z',
  figure: 'M3 4h18v12H3zM3 19h12', videolink: 'M7 5v14l11-7z', radios: 'M8 7a2 2 0 1 0 0 .01M8 12a2 2 0 1 0 0 .01M8 17a2 2 0 1 0 0 .01M12 7h8M12 12h8M12 17h8',
  range: 'M3 12h18M15 9v6', upload: 'M12 16V4M7 9l5-5 5 5M5 20h14', colour: 'M12 3a9 9 0 1 0 0 18c1 0 1.5-.8 1.5-1.6 0-1-.8-1.4-.8-2.4 0-1 .8-1.5 1.8-1.5H17a4 4 0 0 0 4-4C21 6.6 17 3 12 3z',
  modal: 'M4 5h16v14H4zM8 9h8M8 13h5', countdown: 'M12 22a9 9 0 1 0 0-18 9 9 0 0 0 0 18zM12 9v5l3 2M10 2h4', copybox: 'M9 9h11v11H9zM5 15H4V4h11v1',
  reveal: 'M6 9l6 6 6-6', rxsearch: 'M11 4a7 7 0 1 0 0 14 7 7 0 0 0 0-14zM20 20l-4-4M8 11h.01M11 11h3', lang: 'M4 5h8M8 3v2M6 5c0 4 4 7 6 8M10 5c0 3-3 7-6 8M13 20l4-9 4 9M14.5 17h5',
  theme: 'M21 13A9 9 0 1 1 11 3a7 7 0 0 0 10 10z', motion: 'M4 12h4M10 12h4M16 12h4', palette: 'M4 4h16v16H4zM8 9h8M8 13h8M8 17h4', tour: 'M5 21V4M5 4h11l-2 4 2 4H5',
  toast: 'M4 15h16v5H4zM8 17.5h8M12 4v7', banner: 'M3 5h18v14H3zM3 15l5-4 4 3 3-2 6 4', faq: 'M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .8-1 1.5v.7M12 17h.01M3 4h18v16H3z',
  plans: 'M3 6h5v12H3zM9.5 4h5v16h-5zM16 6h5v12h-5z', quotes: 'M7 11h4v6H5v-4a6 6 0 0 1 4-6M17 11h4v6h-6v-4a6 6 0 0 1 4-6', checklist: 'M4 7l2 2 3-3M4 14l2 2 3-3M12 8h8M12 15h8',
  glossary: 'M4 4h12a4 4 0 0 1 4 4v12H8a4 4 0 0 1-4-4zM8 8h8M8 12h6', btngroup: 'M2 9h9v6H2zM13 9h9v6h-9z', linkcards: 'M3 4h8v8H3zM13 4h8v8h-8zM3 14h8M13 14h8M3 18h6M13 18h6',
  pagelist: 'M7 3h7l5 5v13H7zM10 12h6M10 16h6', clock: 'M12 21a9 9 0 1 0 0-18 9 9 0 0 0 0 18zM12 7v5l3 2', status: 'M3 12h4l3-7 4 14 3-7h4', dimsum: 'M4 13h16a8 8 0 0 1-16 0zM8 13c0-3 2-5 4-6 2 1 4 3 4 6', pie: 'M12 3v9h9A9 9 0 1 1 12 3zM15 3.5A9 9 0 0 1 20.5 9H15z',
};

const T = (key, label, help) => ({ key, label, kind: 'text', help });
const M = (key, label, help) => ({ key, label, kind: 'multiline', help });
const C = (key, label, ...choices) => ({ key, label, kind: 'choice', choices });
const S = (key, label, help) => ({ key, label, kind: 'switch', help });
const N = (key, label, help) => ({ key, label, kind: 'number', help });

const KINDS = [];
function K(type, label, category, icon, container = false) {
  const k = { type, label, category, icon: ICON[icon], container, defaultProps: {}, defaultStyle: {}, content: [] };
  KINDS.push(k); return k;
}

let k;
k = K('section', 'Section', 'Layout', 'section', true); k.defaultStyle.padding = '48px 32px'; k.content.push(T('anchor', 'Anchor name', 'Lets a link jump here, as #name.'));
k = K('container', 'Container', 'Layout', 'container', true); k.defaultStyle['max-width'] = '1120px'; k.defaultStyle.margin = '0 auto';
k = K('stack', 'Stack', 'Layout', 'stack', true); k.defaultProps.direction = 'column'; k.defaultStyle.gap = '12px';
k.content.push(C('direction', 'Direction', 'column', 'row')); k.content.push(S('wrap', 'Wrap onto new lines'));
k = K('grid', 'Grid', 'Layout', 'grid', true); k.defaultProps.columns = '3'; k.defaultStyle.gap = '16px';
k.content.push(N('columns', 'Columns', 'On phones the grid becomes one column unless the Responsive section says otherwise.'));
k = K('columns', 'Columns', 'Layout', 'columns', true); k.defaultProps.columns = '2'; k.defaultStyle.gap = '24px'; k.content.push(N('columns', 'Columns'));
k = K('spacer', 'Spacer', 'Layout', 'spacer'); k.defaultStyle.height = '32px';

k = K('heading', 'Heading', 'Basic', 'heading'); k.defaultProps.text = 'A clear headline'; k.defaultProps.level = '2';
k.content.push(T('text', 'Text')); k.content.push(C('level', 'Level', '1', '2', '3', '4'));
k = K('text', 'Text', 'Basic', 'text'); k.defaultProps.text = 'A short paragraph that says what this part of the page is for.'; k.content.push(M('text', 'Text'));
k = K('richtext', 'Rich text', 'Basic', 'rich'); k.defaultProps.html = '<p>Rich text with <strong>bold</strong> and <a href="#">links</a>.</p>';
k.content.push(M('html', 'Formatted text', 'Kept as written. Scripts and event attributes are removed when the site is built.'));
k = K('image', 'Image', 'Basic', 'image'); k.defaultProps.src = ''; k.defaultProps.alt = 'Describe the picture'; k.defaultStyle['border-radius'] = '12px';
k.content.push(T('src', 'Picture address or file')); k.content.push(T('alt', 'Alternative text', 'Read aloud by screen readers. Leave empty only for decoration.'));
k = K('video', 'Video', 'Basic', 'video'); k.content.push(T('src', 'Video address or file')); k.content.push(S('controls', 'Show controls')); k.defaultProps.controls = 'true';
k = K('icon', 'Icon', 'Basic', 'icon'); k.defaultProps.symbol = '★'; k.content.push(T('symbol', 'Symbol or character')); k.content.push(T('label', 'Accessible label'));
k = K('button', 'Button', 'Basic', 'button'); k.defaultProps.text = 'Get started'; k.defaultProps.href = '#';
k.defaultStyle.background = 'var(--brand)'; k.defaultStyle.color = '#ffffff'; k.defaultStyle.padding = '12px 24px'; k.defaultStyle['border-radius'] = '999px';
k.content.push(T('text', 'Label')); k.content.push(T('href', 'Link to', 'A page route such as /menu, an anchor such as #contact, or a full address.'));
k.content.push(S('newtab', 'Open in a new tab'));
k = K('link', 'Link', 'Basic', 'link'); k.defaultProps.text = 'Read more'; k.defaultProps.href = '#'; k.content.push(T('text', 'Text')); k.content.push(T('href', 'Link to')); k.content.push(S('newtab', 'Open in a new tab'));

k = K('navbar', 'Nav bar', 'Navigation', 'nav'); k.defaultProps.brand = 'My site'; k.defaultProps.items = 'Home|/\nAbout|/about';
k.content.push(T('brand', 'Brand name')); k.content.push(M('items', 'Links, one per line', 'Write each as Label|/route.'));
k = K('menu', 'Menu', 'Navigation', 'menu'); k.defaultProps.items = 'First|#\nSecond|#'; k.content.push(M('items', 'Links, one per line', 'Write each as Label|/route.'));
k = K('footer', 'Footer', 'Navigation', 'footer'); k.defaultProps.text = '© My site'; k.defaultProps.items = ''; k.content.push(T('text', 'Text')); k.content.push(M('items', 'Links, one per line'));

k = K('card', 'Card', 'Content', 'card', true); k.defaultStyle.padding = '16px'; k.defaultStyle.border = '1px solid var(--line)'; k.defaultStyle['border-radius'] = '16px'; k.defaultStyle.background = '#ffffff';
k.content.push(T('collection', 'Repeat for each row of', 'The name of a collection. Leave empty for one card.'));
k = K('list', 'List', 'Content', 'list'); k.defaultProps.items = 'First point\nSecond point\nThird point'; k.content.push(M('items', 'Items, one per line')); k.content.push(S('numbered', 'Numbered'));
k = K('table', 'Table', 'Content', 'table'); k.defaultProps.rows = 'Name|Price\nCoffee|3.50\nTea|3.00'; k.content.push(M('rows', 'Rows, cells split by |', 'The first row is the header.'));
k = K('tabs', 'Tabs', 'Content', 'tabs'); k.defaultProps.items = 'First|What the first tab says.\nSecond|What the second tab says.'; k.content.push(M('items', 'Tabs, one per line', 'Write each as Title|Text.'));
k = K('accordion', 'Accordion', 'Content', 'accordion'); k.defaultProps.items = 'A question|Its answer.\nAnother question|Another answer.'; k.content.push(M('items', 'Items, one per line', 'Write each as Title|Text.'));
k = K('carousel', 'Carousel', 'Content', 'carousel'); k.defaultProps.items = 'Slide one\nSlide two\nSlide three'; k.content.push(M('items', 'Slides, one per line', 'A picture address, or text.'));
k = K('gallery', 'Gallery', 'Content', 'gallery'); k.defaultProps.items = ''; k.defaultProps.columns = '3'; k.content.push(M('items', 'Pictures, one address per line')); k.content.push(N('columns', 'Columns'));
k = K('pricing', 'Pricing', 'Content', 'price'); k.defaultProps.plan = 'Standard'; k.defaultProps.price = '[YOUR PRICE]'; k.defaultProps.items = 'What is included\nAnother benefit'; k.defaultProps.cta = 'Choose';
k.content.push(T('plan', 'Plan name')); k.content.push(T('price', 'Price')); k.content.push(M('items', 'Features, one per line')); k.content.push(T('cta', 'Button label'));
k = K('testimonial', 'Testimonial', 'Content', 'quote'); k.defaultProps.quote = '[A REAL QUOTE FROM A REAL PERSON]'; k.defaultProps.who = '[NAME, ROLE]';
k.content.push(M('quote', 'Quote', 'Only publish words a real person said and agreed to share.')); k.content.push(T('who', 'Who said it'));

k = K('form', 'Form', 'Forms', 'form', true); k.defaultProps.action = '/api/submit'; k.defaultProps.store = 'Submissions'; k.defaultStyle.gap = '12px';
k.content.push(T('action', 'Send to')); k.content.push(T('store', 'Keep submissions in collection')); k.content.push(T('success', 'Message after sending'));
k = K('input', 'Input', 'Forms', 'input'); k.defaultProps.label = 'Your name'; k.defaultProps.name = 'name'; k.defaultProps.kind = 'text';
k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name')); k.content.push(C('kind', 'Kind', 'text', 'email', 'tel', 'number', 'date', 'password', 'textarea')); k.content.push(S('required', 'Required')); k.content.push(T('placeholder', 'Placeholder'));
k = K('select', 'Select', 'Forms', 'select'); k.defaultProps.label = 'Choose one'; k.defaultProps.name = 'choice'; k.defaultProps.items = 'First\nSecond';
k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name')); k.content.push(M('items', 'Options, one per line'));
k = K('checkbox', 'Checkbox', 'Forms', 'check'); k.defaultProps.label = 'I agree'; k.defaultProps.name = 'agree'; k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name'));
k = K('switch', 'Switch', 'Forms', 'switch'); k.defaultProps.label = 'Send me updates'; k.defaultProps.name = 'updates'; k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name'));
k = K('submit', 'Submit', 'Forms', 'button'); k.defaultProps.text = 'Send'; k.defaultStyle.background = 'var(--brand)'; k.defaultStyle.color = '#ffffff'; k.defaultStyle.padding = '12px 24px'; k.defaultStyle['border-radius'] = '999px';
k.content.push(T('text', 'Label'));

k = K('chart', 'Chart', 'Data and embeds', 'chart'); k.defaultProps.data = 'Mon|3\nTue|5\nWed|4\nThu|7\nFri|6'; k.defaultProps.kind = 'bars';
k.content.push(M('data', 'Values, one per line', 'Write each as Label|Number.')); k.content.push(C('kind', 'Kind', 'bars', 'line'));
k = K('map', 'Map', 'Data and embeds', 'map'); k.defaultProps.place = ''; k.content.push(T('place', 'Address or place', 'Shown as a link to the map service; no tracking script is added.'));
k = K('embed', 'Code embed', 'Data and embeds', 'code'); k.defaultProps.html = '<!-- your HTML -->'; k.content.push(M('html', 'HTML', 'Inserted as written. Check anything you paste here.'));

// ---------------------------------------------------------------- the second wave of elements
// Same order, defaults and settings as ElementCatalog.Widgets.cs.
const TONES = ['brand', 'neutral', 'success', 'warning', 'danger'];
k = K('divider', 'Divider', 'Layout', 'divider'); k.defaultProps.label = ''; k.content.push(T('label', 'Label in the middle', 'Leave empty for a plain line.'));
k = K('badge', 'Badge', 'Basic', 'badge'); k.defaultProps.text = 'New'; k.defaultProps.tone = 'brand'; k.content.push(T('text', 'Text')); k.content.push(C('tone', 'Tone', ...TONES));
k = K('kbd', 'Keyboard keys', 'Basic', 'kbd'); k.defaultProps.keys = 'Ctrl+Shift+F'; k.content.push(T('keys', 'Keys', 'Split keys with +.'));
k = K('code', 'Code block', 'Basic', 'code'); k.defaultProps.code = 'docker compose up -d --build'; k.defaultProps.language = 'Shell'; k.defaultProps.copy = 'true';
k.content.push(M('code', 'Code')); k.content.push(T('language', 'Language label')); k.content.push(S('copy', 'Show a copy button'));
k = K('callout', 'Callout', 'Basic', 'callout'); k.defaultProps.tone = 'brand'; k.defaultProps.title = 'Good to know'; k.defaultProps.text = 'Booking is not needed before noon.';
k.content.push(C('tone', 'Tone', ...TONES)); k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text'));
k = K('avatar', 'Avatar', 'Basic', 'avatar'); k.defaultProps.name = 'Ada Lovelace'; k.defaultProps.src = ''; k.content.push(T('name', 'Name')); k.content.push(T('src', 'Picture address or file', 'Leave empty to show the initials.'));
k = K('pullquote', 'Pull quote', 'Basic', 'quote'); k.defaultProps.quote = 'The best bread in the harbour.'; k.defaultProps.cite = ''; k.content.push(M('quote', 'Quote')); k.content.push(T('cite', 'Source'));
k = K('breadcrumbs', 'Breadcrumbs', 'Navigation', 'crumbs'); k.defaultProps.items = 'Home|/\nMenu|/menu\nCakes|'; k.content.push(M('items', 'Links, one per line', 'Write each as Label|/route. The last one is the page you are on.'));
k = K('pagination', 'Pagination', 'Navigation', 'pager'); k.defaultProps.pages = '5'; k.defaultProps.current = '1'; k.defaultProps.base = '?page=';
k.content.push(N('pages', 'Pages')); k.content.push(N('current', 'Current page')); k.content.push(T('base', 'Link before the number'));
k = K('totop', 'Back to top', 'Navigation', 'totop'); k.defaultProps.text = 'Back to top'; k.content.push(T('text', 'Text'));
k = K('social', 'Social links', 'Navigation', 'social'); k.defaultProps.items = 'Mastodon|https://mastodon.social/\nGitHub|https://github.com/'; k.content.push(M('items', 'Links, one per line', 'Write each as Network|address.'));
k = K('toc', 'Contents', 'Navigation', 'toc'); k.defaultProps.title = 'On this page'; k.content.push(T('title', 'Title', 'Lists the page\'s level 2 and 3 headings when the page opens.'));
k = K('announce', 'Announcement bar', 'Navigation', 'announce'); k.defaultProps.text = 'Open late on Fridays this summer.'; k.defaultProps.link = 'See the hours'; k.defaultProps.href = '#visit'; k.defaultProps.dismiss = 'true';
k.content.push(T('text', 'Text')); k.content.push(T('link', 'Link text')); k.content.push(T('href', 'Link to')); k.content.push(S('dismiss', 'Can be dismissed', 'Remembered in the visitor\'s browser.'));
k = K('stat', 'Stat', 'Content', 'stat'); k.defaultProps.value = '1,280'; k.defaultProps.label = 'Happy guests'; k.defaultProps.note = '';
k.content.push(T('value', 'Number')); k.content.push(T('label', 'Label')); k.content.push(T('note', 'Note'));
k = K('progress', 'Progress bar', 'Content', 'progress'); k.defaultProps.label = 'Funded'; k.defaultProps.value = '64'; k.content.push(T('label', 'Label')); k.content.push(N('value', 'Percent', '0 to 100.'));
k = K('rating', 'Rating', 'Content', 'rating'); k.defaultProps.value = '4'; k.defaultProps.label = ''; k.content.push(N('value', 'Stars', '0 to 5.')); k.content.push(T('label', 'Label'));
k = K('timeline', 'Timeline', 'Content', 'timeline'); k.defaultProps.items = '2019|Opened|Two ovens and a coffee machine.\n2022|The terrace|Twenty seats by the water.\n2026|Bakery school|Classes on Sunday mornings.';
k.content.push(M('items', 'Events, one per line', 'Write each as Date|Title|Text.'));
k = K('steps', 'Steps', 'Content', 'steps'); k.defaultProps.items = 'Choose|Pick bread and pastries online.\nCollect|We pack it by seven.\nEnjoy|Still warm.'; k.content.push(M('items', 'Steps, one per line', 'Write each as Title|Text.'));
k = K('features', 'Feature grid', 'Content', 'features'); k.defaultProps.items = '☕|Slow coffee|Roasted down the road.\n🥐|Fresh bread|Out of the oven at six.\n🌊|By the water|Seats on the terrace.'; k.defaultProps.columns = '3';
k.content.push(M('items', 'Features, one per line', 'Write each as Symbol|Title|Text.')); k.content.push(N('columns', 'Columns'));
k = K('person', 'Team member', 'Content', 'person'); k.defaultProps.name = '[NAME]'; k.defaultProps.title = 'Head baker'; k.defaultProps.src = ''; k.defaultProps.bio = '';
k.content.push(T('name', 'Name')); k.content.push(T('title', 'Job title')); k.content.push(T('src', 'Picture address or file')); k.content.push(M('bio', 'About them'));
k = K('logos', 'Logo cloud', 'Content', 'logos'); k.defaultProps.items = 'Harbour Market\nSea Farm\nRoastery'; k.content.push(M('items', 'Logos, one per line', 'A picture address, or a name.'));
k = K('contact', 'Contact card', 'Content', 'contact'); k.defaultProps.address = '[STREET, TOWN]'; k.defaultProps.phone = ''; k.defaultProps.email = ''; k.defaultProps.hours = 'Every day 7:00 to 17:00';
k.content.push(T('address', 'Address')); k.content.push(T('phone', 'Phone')); k.content.push(T('email', 'Email')); k.content.push(T('hours', 'Opening hours'));
k = K('hero', 'Hero', 'Sections', 'hero'); k.defaultProps.eyebrow = 'New this season'; k.defaultProps.title = 'Fresh bread, slow coffee, right on the water.'; k.defaultProps.text = 'Open every day from seven.';
k.defaultProps.cta = 'Book a table'; k.defaultProps.href = '#'; k.defaultProps.cta2 = 'See the menu'; k.defaultProps.href2 = '#'; k.defaultProps.image = ''; k.defaultStyle.padding = '56px 32px';
k.content.push(T('eyebrow', 'Small line above')); k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text')); k.content.push(T('cta', 'Button')); k.content.push(T('href', 'Button links to'));
k.content.push(T('cta2', 'Second button')); k.content.push(T('href2', 'Second button links to')); k.content.push(T('image', 'Picture address or file'));
k = K('ctaband', 'Call to action', 'Sections', 'ctaband'); k.defaultProps.title = 'Hungry yet?'; k.defaultProps.text = 'Order before nine and collect on your way.'; k.defaultProps.cta = 'Order now'; k.defaultProps.href = '#'; k.defaultStyle.padding = '40px 32px';
k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text')); k.content.push(T('cta', 'Button')); k.content.push(T('href', 'Button links to'));
k = K('newsletter', 'Newsletter signup', 'Sections', 'newsletter'); k.defaultProps.title = 'The weekly menu, by email'; k.defaultProps.text = 'One email on Mondays. Leave any time.'; k.defaultProps.placeholder = 'you@example.com';
k.defaultProps.button = 'Subscribe'; k.defaultProps.action = '/api/subscribe'; k.defaultStyle.padding = '32px';
k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text')); k.content.push(T('placeholder', 'Placeholder')); k.content.push(T('button', 'Button')); k.content.push(T('action', 'Send to'));
k = K('split', 'Media and text', 'Sections', 'split'); k.defaultProps.title = 'Baked in the harbour'; k.defaultProps.text = 'Our ovens are in the old net store, a minute from the water.'; k.defaultProps.image = ''; k.defaultProps.alt = 'The bakery ovens';
k.defaultProps.side = 'left'; k.defaultProps.cta = ''; k.defaultProps.href = '#'; k.defaultStyle.padding = '40px 32px';
k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text')); k.content.push(T('image', 'Picture address or file')); k.content.push(T('alt', 'Alternative text')); k.content.push(C('side', 'Picture side', 'left', 'right'));
k.content.push(T('cta', 'Button')); k.content.push(T('href', 'Button links to'));
k = K('audio', 'Audio', 'Media', 'audio'); k.defaultProps.src = ''; k.defaultProps.controls = 'true'; k.content.push(T('src', 'Audio address or file')); k.content.push(S('controls', 'Show controls'));
k = K('figure', 'Picture with caption', 'Media', 'figure'); k.defaultProps.src = ''; k.defaultProps.alt = 'Describe the picture'; k.defaultProps.caption = 'A caption under the picture.';
k.content.push(T('src', 'Picture address or file')); k.content.push(T('alt', 'Alternative text')); k.content.push(T('caption', 'Caption'));
k = K('videolink', 'Video link', 'Media', 'videolink'); k.defaultProps.title = 'Watch the bakery tour'; k.defaultProps.url = ''; k.content.push(T('title', 'Title')); k.content.push(T('url', 'Video address', 'Opens on the video site; nothing from it is loaded into the page.'));
k = K('radios', 'Radio group', 'Forms', 'radios'); k.defaultProps.label = 'How did you hear about us?'; k.defaultProps.name = 'source'; k.defaultProps.items = 'A friend\nA search\nWalking past';
k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name')); k.content.push(M('items', 'Options, one per line'));
k = K('range', 'Slider', 'Forms', 'range'); k.defaultProps.label = 'Party size'; k.defaultProps.name = 'size'; k.defaultProps.min = '1'; k.defaultProps.max = '12'; k.defaultProps.value = '2';
k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name')); k.content.push(N('min', 'Lowest')); k.content.push(N('max', 'Highest')); k.content.push(N('value', 'Starts at'));
k = K('upload', 'File upload', 'Forms', 'upload'); k.defaultProps.label = 'Attach a photo'; k.defaultProps.name = 'photo'; k.defaultProps.accept = 'image/*';
k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name')); k.content.push(T('accept', 'Accepted files', 'For example image/* or .pdf.'));
k = K('colorfield', 'Colour picker', 'Forms', 'colour'); k.defaultProps.label = 'Favourite colour'; k.defaultProps.name = 'colour'; k.defaultProps.value = '#C2410C';
k.content.push(T('label', 'Label')); k.content.push(T('name', 'Field name')); k.content.push(T('value', 'Starts at'));
k = K('modal', 'Pop-up', 'Interactive', 'modal'); k.defaultProps.button = 'Opening hours'; k.defaultProps.title = 'Opening hours'; k.defaultProps.text = 'Every day from 7:00 to 17:00.'; k.defaultProps.close = 'Close';
k.content.push(T('button', 'Button')); k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text')); k.content.push(T('close', 'Close button'));
k = K('countdown', 'Countdown', 'Interactive', 'countdown'); k.defaultProps.date = '2027-01-01T00:00'; k.defaultProps.label = 'The new bakery opens in'; k.defaultProps.done = 'We are open!';
k.content.push(T('date', 'Counts down to', 'A date and time such as 2027-01-01T09:00, in the visitor\'s time zone.')); k.content.push(T('label', 'Label')); k.content.push(T('done', 'Text when it is over'));
k = K('copybox', 'Copy box', 'Interactive', 'copybox'); k.defaultProps.text = 'WELCOME10'; k.defaultProps.button = 'Copy'; k.content.push(T('text', 'Text to copy')); k.content.push(T('button', 'Button'));
k = K('reveal', 'Show more', 'Interactive', 'reveal'); k.defaultProps.button = 'Show more'; k.defaultProps.text = 'The rest of the story, shown when asked.'; k.content.push(T('button', 'Button')); k.content.push(M('text', 'Hidden text'));
k = K('rxsearch', 'Pattern search', 'Smart features', 'rxsearch'); k.defaultProps.placeholder = 'Search this page'; k.defaultProps.target = 'main article, main li, main tr';
k.content.push(T('placeholder', 'Placeholder')); k.content.push(T('target', 'What it filters', 'A CSS selector. Plain words by default; .* switches to a pattern, with a builder that explains each part.'));
k = K('langswitch', 'Language switch', 'Smart features', 'lang'); k.content.push(T('label', 'Accessible name')); k.defaultProps.label = 'Language';
k = K('themeswitch', 'Theme switch', 'Smart features', 'theme'); k.content.push(T('label', 'Accessible name')); k.defaultProps.label = 'Theme';
k = K('motionswitch', 'Reduce motion switch', 'Smart features', 'motion'); k.defaultProps.label = 'Reduce motion'; k.content.push(T('label', 'Label'));
k = K('palette', 'Command palette', 'Smart features', 'palette'); k.defaultProps.label = 'Search this site'; k.content.push(T('label', 'Button', 'Ctrl+Shift+F opens it from anywhere on the page.'));
k = K('tour', 'Guided tour', 'Smart features', 'tour'); k.defaultProps.label = 'Take a tour'; k.defaultProps.steps = '#main|Welcome|A quick look at this page.';
k.content.push(T('label', 'Button')); k.content.push(M('steps', 'Steps, one per line', 'Write each as #element-id|Title|Text. A step whose element is missing says so and can be skipped.'));
k = K('toast', 'Toast button', 'Smart features', 'toast'); k.defaultProps.label = 'Save my seat'; k.defaultProps.message = 'Seat saved. See you soon!';
k.content.push(T('label', 'Button')); k.content.push(T('message', 'Message', 'Shown for a few seconds without blocking the page; read out by screen readers.'));
k = K('dimsum', 'Dim sum surprise', 'Smart features', 'dimsum'); k.defaultProps.items = 'Har gow\nSiu mai\nChar siu bao\nEgg tart'; k.defaultProps.chance = '10';
k.content.push(M('items', 'Dishes, one per line')); k.content.push(N('chance', 'One visit in', 'Shows a dish on one visit in this many.'));
k = K('buttongroup', 'Button group', 'Basic', 'btngroup'); k.defaultProps.items = 'Order online|#\nCall us|#'; k.content.push(M('items', 'Buttons, one per line', 'Write each as Label|/route.'));
k = K('linkcards', 'Link cards', 'Navigation', 'linkcards'); k.defaultProps.items = 'Menu|What we bake this week.|/menu\nVisit|Where to find us.|#visit';
k.content.push(M('items', 'Cards, one per line', 'Write each as Title|Text|/route.'));
k = K('pagelist', 'Page list', 'Navigation', 'pagelist'); k.content.push(T('label', 'Accessible name')); k.defaultProps.label = 'Pages';
k = K('checklist', 'Checklist', 'Content', 'checklist'); k.defaultProps.items = 'Baked every morning\nLocal flour\nNo additives'; k.content.push(M('items', 'Items, one per line'));
k = K('glossary', 'Glossary', 'Content', 'glossary'); k.defaultProps.items = 'Levain|A sourdough starter.\nCrumb|The inside of the loaf.'; k.content.push(M('items', 'Terms, one per line', 'Write each as Term|Meaning.'));
k = K('banner', 'Image banner', 'Sections', 'banner'); k.defaultProps.image = ''; k.defaultProps.title = 'Summer on the terrace'; k.defaultProps.text = ''; k.defaultStyle['min-height'] = '280px';
k.content.push(T('image', 'Picture address or file')); k.content.push(T('title', 'Title')); k.content.push(M('text', 'Text'));
k = K('faq', 'FAQ section', 'Sections', 'faq'); k.defaultProps.title = 'Questions'; k.defaultProps.items = 'Do you bake gluten-free bread?|Every Thursday.\nCan I book a table?|Yes, online or by phone.'; k.defaultStyle.padding = '40px 32px';
k.content.push(T('title', 'Title')); k.content.push(M('items', 'Questions, one per line', 'Write each as Question|Answer.'));
k = K('plans', 'Pricing table', 'Sections', 'plans'); k.defaultProps.items = 'Starter|[PRICE]|Coffee;Pastry|Choose\nRegular|[PRICE]|Coffee;Pastry;Bread|Choose'; k.defaultStyle.padding = '40px 32px';
k.content.push(M('items', 'Plans, one per line', 'Write each as Name|Price|Features split by ;|Button.'));
k = K('quotes', 'Testimonials', 'Sections', 'quotes'); k.defaultProps.items = '[A REAL QUOTE FROM A REAL PERSON]|[NAME]\n[ANOTHER REAL QUOTE]|[NAME]'; k.defaultStyle.padding = '40px 32px';
k.content.push(M('items', 'Quotes, one per line', 'Write each as Quote|Who. Only publish words a real person said and agreed to share.'));
k = K('clock', 'Clock', 'Interactive', 'clock'); k.defaultProps.label = 'Time in the harbour'; k.defaultProps.timezone = '';
k.content.push(T('label', 'Label')); k.content.push(T('timezone', 'Time zone', 'A name such as Europe/London; empty uses the visitor\'s own.'));
k = K('livestatus', 'Live status', 'Smart features', 'status'); k.defaultProps.label = 'Site status'; k.defaultProps.url = '/health';
k.content.push(T('label', 'Label')); k.content.push(T('url', 'Checks', 'The site\'s own health address; it answers ok when the site is running.'));
k = K('pie', 'Pie chart', 'Data and embeds', 'pie'); k.defaultProps.data = 'Coffee|45\nTea|30\nCake|25'; k.content.push(M('data', 'Values, one per line', 'Write each as Label|Number.'));

export const PAGE = { type: 'page', label: 'Page', category: 'Layout', icon: ICON.page, container: true, defaultProps: {}, defaultStyle: {}, content: [] };
export const KINDS_LIST = KINDS;
const BY_TYPE = new Map(KINDS.map((x) => [x.type, x]));
export const kind = (type) => (type === 'page' ? PAGE : BY_TYPE.get(type) || null);
export const isContainer = (type) => !!(kind(type) && kind(type).container);

const F = (key, label, kindName, help, ...choices) => ({ key, label, kind: kindName, help, choices });
export const LAYOUT = [
  F('display', 'Display', 'choice', null, '', 'block', 'inline-block', 'flex', 'grid', 'none'),
  F('width', 'Width', 'length', 'Any CSS length: 320px, 50%, auto.'),
  F('max-width', 'Max width', 'length'), F('min-height', 'Min height', 'length'), F('height', 'Height', 'length'),
  F('padding', 'Padding', 'length', 'One to four values: top right bottom left.'), F('margin', 'Margin', 'length'), F('gap', 'Gap between children', 'length'),
  F('justify-content', 'Spread along', 'choice', null, '', 'flex-start', 'center', 'flex-end', 'space-between', 'space-around'),
  F('align-items', 'Align across', 'choice', null, '', 'stretch', 'flex-start', 'center', 'flex-end'),
  F('text-align', 'Text alignment', 'choice', null, '', 'left', 'center', 'right'),
];
export const STYLE = [
  F('background', 'Fill', 'color', 'A colour such as #C2410C, a token such as var(--brand), or a gradient.'), F('color', 'Text colour', 'color'),
  F('font-family', 'Font', 'text'), F('font-size', 'Text size', 'length'), F('font-weight', 'Weight', 'choice', null, '', '400', '500', '600', '700', '800'),
  F('line-height', 'Line height', 'length'), F('border', 'Border', 'text', 'For example 1px solid #E3D8CB.'), F('border-radius', 'Corner radius', 'length'),
  F('box-shadow', 'Shadow', 'text', 'For example 0 8px 24px rgba(0,0,0,.12).'), F('opacity', 'Opacity', 'number', '0 to 1.'),
];
export const STATES = [
  F('hover:background', 'Fill on hover', 'color'), F('hover:color', 'Text colour on hover', 'color'), F('hover:transform', 'Move on hover', 'text', 'For example translateY(-2px).'),
  F('focus:outline', 'Focus ring', 'text', "Leave empty for the site's clear default focus ring."), F('transition', 'Transition', 'text', 'For example all .18s ease. Visitors who ask for reduced motion get none.'),
];
export const ACCESSIBILITY = [
  F('aria-label', 'Accessible name', 'text', 'What a screen reader says for this element.'),
  F('role', 'Role', 'choice', null, '', 'region', 'navigation', 'banner', 'contentinfo', 'complementary', 'button', 'link', 'img', 'presentation'),
  F('tabindex', 'Tab order', 'choice', null, '', '0', '-1'), F('lang', 'Language of this part', 'text', 'For example yue-HK.'),
];
export const ADVANCED = [
  F('html-id', 'Element id', 'text'), F('class', 'Classes', 'text'),
  F('attrs', 'Attributes', 'multiline', 'One per line, as name=value. Event attributes such as onclick are removed.'),
  F('css', 'Custom CSS', 'multiline', 'Declarations for this element, such as letter-spacing: .2px;'),
];
export const DATA = [
  F('bind-text', 'Text from', 'text', 'collection.field or settings.key. The canvas and preview show the real value.'),
  F('show-when', 'Show only when', 'text', 'settings.key is true, or empty to always show.'),
];
export const ACTIONS = [
  F('on-click', 'When clicked', 'choice', null, '', 'navigate', 'open-link', 'scroll-to', 'submit-form', 'toggle-next', 'copy-text'),
  F('on-click-target', 'Target', 'text', 'A route, an address, #anchor or the text to copy.'),
  F('track', 'Track as event', 'text', "A name written to the site's own log; nothing is sent to other services."),
];
