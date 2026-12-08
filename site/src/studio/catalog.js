// The web studio's element catalogue, the same as the app's (src/MonitoringTools/Core/WebStudio/ElementCatalog.cs):
// every element the palette offers, its defaults, and the settings each inspector section edits. Keep the two in step;
// the build checks that the page and the app generate the same site from the same project.

export const CATEGORIES = ['Layout', 'Basic', 'Navigation', 'Content', 'Forms', 'Data and embeds'];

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
