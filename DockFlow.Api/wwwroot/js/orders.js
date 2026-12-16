const PAGE_SIZE = 6;

const TABS = [
  { value: 'All', label: 'All', count: 'all' },
  { value: 'CrossDock', label: 'Cross-Dock', count: 'crossDock' },
  { value: 'Consolidation', label: 'Consolidation', count: 'consolidation' },
  { value: 'Alerts', label: 'Alerts', count: 'alerts', alert: true },
  { value: 'Drafts', label: 'Drafts', count: 'drafts' },
];

const urlParams = new URLSearchParams(window.location.search);

const state = {
  tab: TABS.some((t) => t.value === urlParams.get('tab')) ? urlParams.get('tab') : 'All',
  search: urlParams.get('search') ?? '',
  hubId: '',
  status: '',
  range: '30d',
  page: 1,
};

const isoDay = (date) => date.toISOString().slice(0, 10);

function dateRange() {
  const today = new Date();
  const day = (offset) => isoDay(new Date(Date.UTC(today.getUTCFullYear(), today.getUTCMonth(), today.getUTCDate() + offset)));
  switch (state.range) {
    case 'today': return { dateFrom: day(0), dateTo: day(0) };
    case 'week': return { dateFrom: day(-((today.getUTCDay() + 6) % 7)), dateTo: '' };
    case '30d': return { dateFrom: day(-30), dateTo: '' };
    default: return { dateFrom: '', dateTo: '' };
  }
}

const commonFilters = () => ({
  search: state.search,
  hubId: state.hubId,
  status: state.status,
  ...dateRange(),
});

function tabsHtml(counts) {
  return TABS.map((t) => {
    const count = counts ? counts[t.count] : '';
    const style = t.alert ? ' style="background:#FEE2E2;color:#991B1B"' : '';
    return `<div class="tab ${t.value === state.tab ? 'active' : ''}" data-tab="${t.value}" style="cursor:pointer">${t.label} <span class="count"${style}>${count}</span></div>`;
  }).join('');
}

function toolbarHtml(hubs) {
  const select = 'padding:6px 10px;border:1px solid #D0D7DE;border-radius:6px;font-size:12px';
  const hubOptions = ['<option value="">Hub: All</option>']
    .concat(hubs.map((h) => `<option value="${h.id}" ${String(h.id) === state.hubId ? 'selected' : ''}>${esc(h.name)}</option>`)).join('');
  const rangeOptions = [['any', 'Date: Any time'], ['today', 'Date: Today'], ['week', 'Date: This week'], ['30d', 'Date: Last 30 days']]
    .map(([v, l]) => `<option value="${v}" ${v === state.range ? 'selected' : ''}>${l}</option>`).join('');
  const statusOptions = [['', 'Status: Any'], ['Draft', 'Draft'], ['New', 'New'], ['InProgress', 'In progress'], ['Completed', 'Completed']]
    .map(([v, l]) => `<option value="${v}" ${v === state.status ? 'selected' : ''}>${l}</option>`).join('');

  return `
    <div style="display:flex;gap:8px;margin-bottom:16px;align-items:center;flex-wrap:wrap">
      <select id="hubFilter" style="${select}">${hubOptions}</select>
      <select id="rangeFilter" style="${select}">${rangeOptions}</select>
      <select id="statusFilter" style="${select}">${statusOptions}</select>
      <div style="margin-left:auto;display:flex;gap:4px;padding:3px;background:#F0F2F5;border-radius:6px">
        <button type="button" style="padding:4px 10px;background:#fff;border:none;border-radius:4px;font-size:12px;font-weight:600">⊞ Cards</button>
        <button type="button" class="demo-only" title="${DEMO_TITLE}" style="padding:4px 10px;background:transparent;border:none;font-size:12px;color:#6B7280">☰ Table</button>
        <button type="button" class="demo-only" title="${DEMO_TITLE}" style="padding:4px 10px;background:transparent;border:none;font-size:12px;color:#6B7280">⎔ Pipeline</button>
      </div>
    </div>`;
}

function pagerHtml(result) {
  const from = result.total ? (result.page - 1) * result.pageSize + 1 : 0;
  const to = Math.min(result.page * result.pageSize, result.total);
  return `
    <div style="display:flex;justify-content:space-between;align-items:center;margin-top:20px;font-size:12px;color:#6B7280">
      <div>Showing ${from}–${to} of ${result.total}</div>
      <div style="display:flex;gap:8px;align-items:center">
        <button class="btn btn-secondary pager-btn" id="prevPage" style="padding:4px 10px" ${result.page <= 1 ? 'disabled' : ''}>← Prev</button>
        <span>Page ${result.totalPages ? result.page : 0} of ${result.totalPages}</span>
        <button class="btn btn-secondary pager-btn" id="nextPage" style="padding:4px 10px" ${result.page >= result.totalPages ? 'disabled' : ''}>Next →</button>
      </div>
    </div>`;
}

let requestId = 0;

async function loadList() {
  const current = ++requestId;
  const list = document.getElementById('list');
  const filters = commonFilters();

  try {
    const [result, counts] = await Promise.all([
      api('/api/orders', { ...filters, tab: state.tab, page: state.page, pageSize: PAGE_SIZE }),
      api('/api/orders/counts', filters),
    ]);
    if (current !== requestId) return;

    document.getElementById('tabs').innerHTML = tabsHtml(counts);
    list.innerHTML = result.items.length
      ? `<div class="cards-grid" style="grid-template-columns:repeat(3,1fr)">${result.items.map((o) => orderCard(o, { compact: true })).join('')}</div>${pagerHtml(result)}`
      : '<div class="state-box">No orders match the current filters</div>';

    document.getElementById('prevPage')?.addEventListener('click', () => { state.page -= 1; loadList(); });
    document.getElementById('nextPage')?.addEventListener('click', () => { state.page += 1; loadList(); });
  } catch {
    if (current === requestId) showError(list, 'Could not load orders. Please try again.');
  }
}

function resetAndLoad() {
  state.page = 1;
  loadList();
}

async function renderOrders() {
  const [dash, hubs] = await Promise.all([api('/api/dashboard'), api('/api/hubs')]);

  const page = renderShell(dash, {
    crumbs: '<a href="index.html" style="color:inherit;text-decoration:none">Home</a> <span>›</span> Orders',
    search: state.search,
    onSearch: (value) => { state.search = value; resetAndLoad(); },
  });

  page.innerHTML = `
    <div class="fc-page-title">
      <h1>All Orders</h1>
      <div style="margin-left:auto;display:flex;gap:8px">${demoButton('📥 Export CSV')}${demoButton('+ New Order', 'btn-primary')}</div>
    </div>
    <div class="tabs" id="tabs">${tabsHtml(null)}</div>
    ${toolbarHtml(hubs)}
    <div id="list"></div>`;

  document.getElementById('tabs').addEventListener('click', (event) => {
    const tab = event.target.closest('[data-tab]');
    if (!tab || tab.dataset.tab === state.tab) return;
    state.tab = tab.dataset.tab;
    resetAndLoad();
  });
  document.getElementById('hubFilter').addEventListener('change', (e) => { state.hubId = e.target.value; resetAndLoad(); });
  document.getElementById('rangeFilter').addEventListener('change', (e) => { state.range = e.target.value; resetAndLoad(); });
  document.getElementById('statusFilter').addEventListener('change', (e) => { state.status = e.target.value; resetAndLoad(); });

  loadList();
}

renderOrders().catch(() => {
  document.getElementById('app').innerHTML = '<div class="state-box" style="margin:40px">Could not load orders. Please try again.</div>';
});
