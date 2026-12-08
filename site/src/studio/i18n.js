// The studio's words in Cantonese. The site's language switch sets html[data-lang] to en, yue or both; visible labels
// carry both languages and the stylesheet shows the right one, so switching never redraws the studio.
const YUE = {
  // studio chrome
  'Web studio': '網頁工作室', 'Elements': '元件', 'Layers': '圖層', 'Pages': '頁面', 'Data': '資料', 'Inspector': '設定欄', 'Canvas': '畫布',
  'Undo': '復原', 'Redo': '重做', 'Desktop': '桌面', 'Tablet': '平板', 'Phone': '手機', 'Preview': '預覽', 'Import': '匯入', 'Export': '匯出',
  'Download': '下載', 'Deploy': '發佈', 'Fit': '貼合', 'Projects': '專案', 'Find an element': '搵元件', 'Filter layers': '篩選圖層',
  'Saved in this browser': '已經存喺呢個瀏覽器', 'Not saved: this browser blocks storage': '未存到：呢個瀏覽器唔俾儲存', 'Saving…': '儲存緊…',
  'version': '版本', 'Nothing selected': '未揀嘢', 'Page and site': '頁面同網站', 'Page': '頁面', 'Site': '網站',
  'Content': '內容', 'Layout': '排版', 'Style': '樣式', 'States': '狀態', 'Responsive': '響應式', 'Actions': '動作', 'Access': '無障礙', 'Advanced': '進階',
  'Reset': '重設', 'Duplicate': '複製一份', 'Delete': '刪除', 'Hide': '收埋', 'Show': '顯示', 'Lock': '鎖住', 'Unlock': '解鎖', 'Rename': '改名',
  'Copy': '複製', 'Paste': '貼上', 'Cut': '剪下', 'Move up': '向上移', 'Move down': '向下移', 'Indent': '放入上一個', 'Outdent': '拎出嚟',
  'Wrap in a container': '用容器包住', 'Select the parent': '揀返上一層', 'Add inside the selection': '加入揀咗嗰個入面',
  'Add after the selection': '加喺揀咗嗰個後面', 'Add at the end of the page': '加喺頁尾', 'Close': '關閉', 'Cancel': '取消', 'Done': '搞掂',
  'Add a page': '加一頁', 'Add a collection': '加一個資料集', 'Add a field': '加一個欄位', 'Add a row': '加一行', 'Paste rows': '貼上幾行',
  'Set as the home page': '設做主頁', 'Name': '名', 'Route': '路徑', 'Fields': '欄位', 'Rows': '行', 'Open': '打開', 'New blank project': '開個空白專案',
  'New from the café sample': '用咖啡店範例開', 'Kept in this browser': '存喺呢個瀏覽器', 'Download the zip': '下載 zip', 'Works here': '呢度用得',
  'Needs the app': '要用個程式', 'Open in Monitoring Tools': '喺 Monitoring Tools 打開', 'Export the project file': '匯出專案檔',
  'Import a project file': '匯入專案檔', 'Download the site': '下載個網站', 'This computer': '呢部電腦', 'Your own server': '你自己部伺服器',
  'Appliance image': '一體機映像', 'Nothing is uploaded from this page': '呢頁乜都唔會上載', 'Hidden': '收埋咗', 'Locked': '鎖住咗',
  'Element id': '元件編號', 'Breakpoint': '闊度', 'On tablets': '平板上', 'On phones': '手機上', 'Hide on tablets': '平板上收埋',
  'Hide on phones': '手機上收埋', 'Overrides': '覆寫', 'No overrides yet.': '未有覆寫。', 'Checks': '檢查', 'Nothing to fix.': '冇嘢要改。',
  'Theme': '主題', 'Brand colour': '品牌色', 'Ink': '字色', 'Paper': '底色', 'Lines': '線色', 'Corner radius of the site': '網站圓角',
  'Site font': '網站字型', 'Site language': '網站語言', 'Title': '標題', 'Project name': '專案名', 'Port': '埠', 'Version': '版本',
  'Body style': '頁身樣式', 'Pick a collection to edit its fields and rows.': '揀個資料集嚟改欄位同行。', 'No collections yet.': '仲未有資料集。',
  'Start a new project': '開新專案', 'Add as a new page': '加做新一頁', 'What could not be converted': '轉唔到嘅嘢', 'Everything converted.': '全部轉好晒。',
  'Drop a file here or choose one': '將檔案拖過嚟或者揀一個', 'Choose a file…': '揀檔案…', 'Or paste HTML': '或者貼 HTML',
  'Import the pasted HTML': '匯入貼咗嘅 HTML', 'Keyboard': '鍵盤', 'Command palette': '指令面板', 'Delete this element?': '刪咗呢個元件？',
  'Delete this page?': '刪咗呢一頁？', 'Delete this project?': '刪咗呢個專案？', 'Delete this collection?': '刪咗呢個資料集？',
  'Take a tour': '睇下點用', 'Page actions': '頁面動作', 'Edit at phone width': '用手機闊度改', 'Edit at tablet width': '用平板闊度改',
  'Copy the element as JSON': '將元件複製做 JSON', 'Drag onto the page or press Enter to add': '拖落頁面，或者撳 Enter 加入',
  'Light': '淺色', 'Dark': '深色', 'Zoom': '縮放', 'Show the canvas': '睇畫布', 'Show the panels': '睇面板', 'Show the inspector': '睇設定欄',
  // categories
  'Basic': '基本', 'Navigation': '導覽', 'Forms': '表格', 'Data and embeds': '資料同嵌入',
  // element kinds
  'Section': '區塊', 'Container': '容器', 'Stack': '堆疊', 'Grid': '格仔', 'Columns': '分欄', 'Spacer': '空位', 'Heading': '標題', 'Text': '文字',
  'Rich text': '豐富文字', 'Image': '圖片', 'Video': '影片', 'Icon': '圖示', 'Button': '按鈕', 'Link': '連結', 'Nav bar': '導覽列', 'Menu': '選單',
  'Footer': '頁腳', 'Card': '卡片', 'List': '清單', 'Table': '表格', 'Tabs': '分頁', 'Accordion': '摺疊', 'Carousel': '輪播', 'Gallery': '相簿',
  'Pricing': '價錢', 'Testimonial': '用家心聲', 'Form': '表單', 'Input': '輸入格', 'Select': '下拉選擇', 'Checkbox': '剔格', 'Switch': '開關',
  'Submit': '提交', 'Chart': '圖表', 'Map': '地圖', 'Code embed': '嵌入代碼',
  // content fields
  'Anchor name': '錨點名', 'Direction': '方向', 'Wrap onto new lines': '放唔落就落行', 'Level': '級數', 'Formatted text': '格式文字',
  'Picture address or file': '圖片地址或者檔案', 'Alternative text': '替代文字', 'Video address or file': '影片地址或者檔案', 'Show controls': '顯示控制',
  'Symbol or character': '符號或者字', 'Accessible label': '無障礙名', 'Label': '標籤', 'Link to': '連去', 'Open in a new tab': '喺新分頁開',
  'Brand name': '品牌名', 'Links, one per line': '連結，一行一個', 'Repeat for each row of': '每行重複一次，資料集', 'Items, one per line': '項目，一行一個',
  'Numbered': '有編號', 'Rows, cells split by |': '行，用 | 分格', 'Tabs, one per line': '分頁，一行一個', 'Slides, one per line': '幻燈，一行一張',
  'Pictures, one address per line': '圖片，一行一個地址', 'Plan name': '計劃名', 'Price': '價錢', 'Features, one per line': '功能，一行一個',
  'Button label': '按鈕字', 'Quote': '引言', 'Who said it': '邊個講', 'Send to': '送去', 'Keep submissions in collection': '提交存入資料集',
  'Message after sending': '送出後嘅訊息', 'Field name': '欄位名', 'Kind': '種類', 'Required': '必填', 'Placeholder': '提示字',
  'Options, one per line': '選項，一行一個', 'Values, one per line': '數值，一行一個', 'Address or place': '地址或者地方', 'HTML': 'HTML',
  // style fields
  'Display': '顯示方式', 'Width': '闊度', 'Max width': '最闊', 'Min height': '最矮', 'Height': '高度', 'Padding': '內距', 'Margin': '外距',
  'Gap between children': '入面元件嘅間距', 'Spread along': '主軸分佈', 'Align across': '交叉軸對齊', 'Text alignment': '文字對齊', 'Fill': '填色',
  'Text colour': '字色', 'Font': '字型', 'Text size': '字體大細', 'Weight': '粗幼', 'Line height': '行高', 'Border': '邊框', 'Corner radius': '圓角',
  'Shadow': '陰影', 'Opacity': '透明度', 'Fill on hover': '滑過填色', 'Text colour on hover': '滑過字色', 'Move on hover': '滑過郁動',
  'Focus ring': '焦點框', 'Transition': '過渡', 'Accessible name': '無障礙名', 'Role': '角色', 'Tab order': 'Tab 次序',
  'Language of this part': '呢部分嘅語言', 'Classes': 'Class', 'Attributes': '屬性', 'Custom CSS': '自訂 CSS', 'Text from': '文字來源',
  'Show only when': '幾時先顯示', 'When clicked': '撳落去', 'Target': '目標', 'Track as event': '記錄做事件',
};

export const lang = () => document.documentElement.dataset.lang || 'en';
export const yue = (s) => YUE[s] || null;

/** Text for an attribute (aria-label, title, placeholder): one string in the chosen language. */
export function t(s) {
  const y = YUE[s], l = lang();
  if (!y || l === 'en') return s;
  return l === 'yue' ? y : s + ' / ' + y;
}

/** A visible label in both languages; the stylesheet shows the one the site's language switch chose. */
export function L(s) {
  const f = document.createDocumentFragment();
  const y = YUE[s];
  const en = document.createElement('span'); en.className = y ? 'l-en has-yue' : 'l-en'; en.textContent = s; f.appendChild(en);
  if (y) { const c = document.createElement('span'); c.className = 'l-yue'; c.lang = 'yue'; c.textContent = y; f.appendChild(c); }
  return f;
}
