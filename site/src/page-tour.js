(function () {
  'use strict';

  const pageSteps = {
    home: ['#download', 'Get the installer', 'Download the installer from the release linked here.', '下載安裝程式', '喺呢度連結嘅版本下載安裝程式。'],
    docs: ['#main h1', 'Read the guide', 'Use the links on this page to open a task, an article, or its related reading.', '睇指引', '用呢頁嘅連結開啟工作指引、文章或者相關內容。'],
    wiki: ['#main h1', 'Find a wiki workflow', 'Use the wiki links to follow quick packing or Compose operations.', '搵維基工作流程', '跟維基連結睇快速封裝或者 Compose 操作。'],
    settings: ['#set-q', 'Find a setting', 'Search for a preference, then adjust it here. Changes apply to this browser.', '搵設定', '搜尋你想改嘅偏好，再喺呢度調整。改動會套用到呢個瀏覽器。'],
    shots: ['#gallery-filter', 'Filter the gallery', 'Choose a category and open a screenshot to read its caption and inspect the surface.', '篩選相簿', '揀分類，再打開截圖睇說明同介面。'],
    status: ['#main h1', 'Read delivery status', 'Check the evidence and remaining work beside each feature.', '睇交付進度', '睇每項功能旁邊嘅證據同剩低要做嘅工作。'],
    diagram: ['#main h1', 'Explore the workflow', 'Play the demonstration or choose a step to see what happens next.', '了解工作流程', '播放示範或者揀一步，睇之後會發生咩事。'],
  };

  window.SITE = window.SITE || { actions: [] };
  window.SITE.installPageTour = function ({ page, root, node, read, write, translate }) {
    const storageKey = 'mt-site-tour-progress';
    const openingStep = pageSteps[document.body.dataset.area] || pageSteps.docs;
    const steps = [
      openingStep,
      ['[data-feature="search-regex"]', 'Search the documentation', 'Type a word to find related pages. The Builder beside search lets you construct a regular expression.', '搜尋說明', '輸入字詞搵相關頁面。搜尋旁邊嘅「砌表達式」可以建立正規表達式。'],
      ['#tabstrip', 'Return to open pages', 'Use the tab strip to switch between pages you have already opened.', '返去開咗嘅頁面', '用分頁列切換返你已經開咗嘅頁面。'],
    ];
    const raw = read(storageKey, {});
    const saved = raw && typeof raw === 'object' && !Array.isArray(raw) ? raw : {};
    const index = window.SITE_INDEX || [];
    const pages = new Set(['index.html', 'docs/index.html', 'wiki/index.html', 'settings/index.html', 'screenshots/index.html', ...index.map((entry) => entry.u.split('#')[0])]);
    const title = document.body.dataset.title || document.title;
    const card = node('section', { class: 'page-guide', role: 'dialog', 'aria-labelledby': 'page-guide-title', 'aria-describedby': 'page-guide-description', hidden: '' });
    const count = node('p', { class: 'page-guide-count', 'aria-live': 'polite' });
    const headline = node('h2', { id: 'page-guide-title' });
    const description = node('p', { id: 'page-guide-description' });
    const unavailable = node('p', { class: 'hint', role: 'status', hidden: '' });
    const ring = node('div', { class: 'page-guide-ring', 'aria-hidden': 'true', hidden: '' });
    const controls = node('div', { class: 'page-guide-controls' });
    const close = node('button', { type: 'button', class: 'icon-btn page-guide-close' }, '×');
    const back = node('button', { type: 'button', class: 'chip' });
    const skip = node('button', { type: 'button', class: 'chip' });
    const next = node('button', { type: 'button', class: 'chip page-guide-next' });
    const reveal = node('button', { type: 'button', class: 'chip', hidden: '' });
    const header = node('div', { class: 'page-guide-header' });
    header.append(count, close);
    controls.append(back, skip, next);
    card.append(header, headline, description, unavailable, reveal, controls);
    document.body.append(ring, card);
    let priorFocus;
    let current = 0;

    function target() { return document.querySelector(steps[current][0]); }

    function position() {
      if (card.hidden) return;
      const item = target();
      const bounds = item && item.getClientRects().length ? item.getBoundingClientRect() : null;
      const visible = bounds && bounds.bottom > 0 && bounds.top < innerHeight && bounds.right > 0 && bounds.left < innerWidth;
      ring.hidden = !visible;
      const left = visible ? Math.max(3, bounds.left - 4) : 8;
      if (visible) {
        const top = Math.max(3, bounds.top - 4);
        ring.style.left = `${left}px`;
        ring.style.top = `${top}px`;
        ring.style.width = `${Math.max(0, Math.min(innerWidth - 3, bounds.right + 4) - left)}px`;
        ring.style.height = `${Math.max(0, Math.min(innerHeight - 3, bounds.bottom + 4) - top)}px`;
      }
      const below = visible ? bounds.bottom + 12 : 8;
      const above = visible ? bounds.top - card.offsetHeight - 12 : 8;
      const limit = Math.max(8, innerHeight - card.offsetHeight - 8);
      card.style.left = `${Math.max(8, Math.min(left, innerWidth - card.offsetWidth - 8))}px`;
      card.style.top = `${below <= limit ? below : Math.max(8, Math.min(above, limit))}px`;
    }

    function refresh() {
      const [, heading, body, headingYue, bodyYue] = steps[current];
      count.textContent = translate(`Step ${current + 1} of ${steps.length} of this tour`, `呢個導覽嘅第 ${current + 1}／${steps.length} 步`);
      headline.textContent = translate(heading, headingYue);
      description.textContent = translate(body, bodyYue);
      back.textContent = translate('Back', '上一步');
      skip.textContent = translate('Skip this step', '跳過呢步');
      next.textContent = current === steps.length - 1 ? translate('Finish', '完成') : translate('Next', '下一步');
      close.setAttribute('aria-label', translate('Close tour', '關閉導覽'));
      reveal.textContent = translate('Show control', '顯示控制項');
      back.disabled = current === 0;
      skip.hidden = current === steps.length - 1;
      const item = target();
      unavailable.hidden = !!(item && item.getClientRects().length);
      unavailable.textContent = translate('This control is hidden on this page right now.', '呢個控制項而家冇喺呢頁顯示。');
      reveal.hidden = !(item && item.closest('details:not([open])'));
      position();
      refreshHistory();
    }

    function remember(done) {
      saved[page] = { title, step: current, done };
      write(storageKey, saved);
      refreshHistory();
    }

    function showStep() {
      const item = target();
      if (item && item.getClientRects().length) item.scrollIntoView({ block: 'nearest', behavior: 'instant' });
      refresh();
      next.focus({ preventScroll: true });
      remember(false);
    }

    function start(trigger) {
      if (!card.hidden) { next.focus(); return; }
      priorFocus = trigger || document.activeElement;
      const progress = saved[page];
      current = progress && !progress.done && Number.isInteger(progress.step) ? Math.max(0, Math.min(steps.length - 1, progress.step)) : 0;
      card.hidden = false;
      showStep();
    }

    function exit(done) {
      card.hidden = true;
      ring.hidden = true;
      remember(done);
      if (priorFocus && priorFocus.isConnected) priorFocus.focus({ preventScroll: true });
    }

    function forward() {
      if (current === steps.length - 1) { exit(true); return; }
      current++;
      showStep();
    }

    function previous() {
      if (current === 0) return;
      current--;
      showStep();
    }

    const history = document.querySelector('[data-tour-history]');
    function refreshHistory() {
      if (!history) return;
      history.replaceChildren();
      const entries = Object.entries(saved).filter(([route, result]) => pages.has(route) && result && typeof result.title === 'string' && Number.isInteger(result.step));
      for (const [route, result] of entries) {
        const row = node('li');
        row.append(node('a', { href: `${root}${route}?tour=1` }, result.title));
        row.append(node('span', { class: 'hint' }, result.done ? translate('Done', '完成') : translate(`Step ${result.step + 1} of ${steps.length}`, `第 ${result.step + 1}／${steps.length} 步`)));
        history.append(row);
      }
      if (!entries.length) history.append(node('li', { class: 'hint' }, translate('Start a tour from any page.', '喺任何一頁都可以開始導覽。')));
    }

    next.addEventListener('click', forward);
    back.addEventListener('click', previous);
    skip.addEventListener('click', forward);
    close.addEventListener('click', () => exit(false));
    reveal.addEventListener('click', () => {
      for (let details = target()?.closest('details:not([open])'); details; details = details.parentElement?.closest('details:not([open])')) details.open = true;
      showStep();
    });
    document.querySelectorAll('[data-open-page-tour]').forEach((button) => button.addEventListener('click', () => start(button)));
    card.addEventListener('keydown', (event) => {
      if (!['Escape', 'ArrowLeft', 'ArrowRight'].includes(event.key)) return;
      event.preventDefault();
      event.stopPropagation();
      if (event.key === 'Escape') exit(false);
      else if (event.key === 'ArrowLeft') previous();
      else forward();
    });
    addEventListener('resize', position);
    addEventListener('scroll', position, { passive: true });
    refreshHistory();
    if (new URLSearchParams(location.search).get('tour') === '1') start();
    return { start, refresh };
  };
})();
