const esc = (value) =>
  String(value ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

const money = (value) =>
  '$' + Number(value ?? 0).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

const dateTime = (iso) =>
  new Date(iso).toLocaleString('en-GB', { timeZone: 'UTC', day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit', hour12: false });

const dateOnly = (iso) =>
  new Date(iso).toLocaleDateString('en-GB', { timeZone: 'UTC', day: 'numeric', month: 'short', year: 'numeric' });

const DEMO_TITLE = 'Not available in this demo';

const demoButton = (label, cls = 'btn-secondary', style = '') =>
  `<button type="button" class="btn ${cls} demo-only" title="${DEMO_TITLE}"${style ? ` style="${style}"` : ''}>${label}</button>`;

let demoToastTimer;
document.addEventListener('click', (event) => {
  if (!event.target.closest('.demo-only')) return;
  let toast = document.querySelector('.demo-toast');
  if (!toast) {
    toast = document.createElement('div');
    toast.className = 'demo-toast';
    document.body.appendChild(toast);
  }
  toast.textContent = DEMO_TITLE;
  toast.classList.add('visible');
  clearTimeout(demoToastTimer);
  demoToastTimer = setTimeout(() => toast.classList.remove('visible'), 1800);
});

const dayMonth = (iso) =>
  new Date(iso).toLocaleDateString('en-GB', { timeZone: 'UTC', day: 'numeric', month: 'short' });

async function api(path, params = {}) {
  const query = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') query.set(key, value);
  });
  const url = query.toString() ? `${path}?${query}` : path;
  const response = await fetch(url);
  if (!response.ok) {
    const error = new Error(`Request failed: ${response.status}`);
    error.status = response.status;
    throw error;
  }
  return response.json();
}

function renderShell(dash, {
  crumbs,
  search = '',
  onSearch = null,
  showHelp = false,
  showNewOrder = false,
  showBadge = true,
  showBalance = true,
  searchPlaceholder = 'Search orders, invoices, documents…',
}) {
  const attention = dash.needAttention.total;
  const user = dash.currentUser;
  document.getElementById('app').innerHTML = `
    <div class="fc-shell">
      <aside class="fc-sidebar">
        <a href="index.html" class="fc-logo" style="display:block;text-decoration:none;color:inherit">FREITT<span>Y</span></a>
        <ul class="fc-nav">
          <li class="active"><a href="orders.html">📦 Orders ${showBadge && attention ? `<span class="badge">${attention}</span>` : ''}</a></li>
          <li class="demo-only" title="${DEMO_TITLE}">⚙️ Settings</li>
        </ul>
        ${showNewOrder ? `<div style="padding: 20px; margin-top: 20px; border-top: 1px solid rgba(255,255,255,.1)">${demoButton('+ New Order', 'btn-primary', 'width:100%')}</div>` : ''}
      </aside>
      <main class="fc-main">
        <div class="fc-topbar">
          <div class="fc-search">🔍 <input id="topSearch" type="text" placeholder="${esc(searchPlaceholder)}" value="${esc(search)}"></div>
          <div class="spacer"></div>
          ${showBalance ? `<div title="${DEMO_TITLE}" class="demo-only" style="display:flex;align-items:center;gap:6px;padding:6px 12px;background:#FEF2F2;border:1px solid #FECACA;border-radius:999px;font-size:12px;font-weight:700;color:#B8142A;margin-right:4px">💳 ${money(dash.balance)} <span style="font-size:10px;font-weight:600;color:#DC2626">Top up →</span></div>` : ''}
          <div class="fc-topbar-btn">🔔 <span class="dot"></span></div>
          ${showHelp ? '<div class="fc-topbar-btn">❓</div>' : ''}
          ${user ? `<div class="fc-user"><div class="avatar">${esc(user.initials)}</div><div class="name">${esc(user.name)}</div></div>` : ''}
        </div>
        <div class="fc-content">
          <div class="fc-crumbs">${crumbs}</div>
          <div id="page"></div>
        </div>
      </main>
    </div>`;

  const input = document.getElementById('topSearch');
  if (onSearch) {
    let timer;
    input.addEventListener('input', () => {
      clearTimeout(timer);
      timer = setTimeout(() => onSearch(input.value.trim()), 300);
    });
  } else {
    input.addEventListener('keydown', (event) => {
      if (event.key === 'Enter') {
        window.location.href = `orders.html?search=${encodeURIComponent(input.value.trim())}`;
      }
    });
  }

  return document.getElementById('page');
}

const statusBadge = (status, hasAlert) => {
  if (hasAlert) return '<span class="badge badge-alert">Alert</span>';
  switch (status) {
    case 'New': return '<span class="badge badge-new">New</span>';
    case 'InProgress': return '<span class="badge badge-prog">In progress</span>';
    case 'Completed': return '<span class="badge badge-done">Completed</span>';
    default: return '<span class="badge" style="background:#E5E7EB;color:#374151">DRAFT</span>';
  }
};

const typeBadge = (type) =>
  type === 'Consolidation'
    ? '<span class="badge badge-consol">Consolidation</span>'
    : '<span class="badge badge-simple">Cross-Dock</span>';

const userChip = (user) => {
  const cls = `u${esc(user.initials).replace(/\D/g, '')}`;
  const role = user.role === 'Admin' ? '<span class="role">Admin</span>' : '<span class="role disp">Dispatcher</span>';
  return `<div class="oc-by"><span class="lbl">by</span><span class="chip"><span class="ava ${cls}">${esc(user.initials)}</span>${esc(user.name)}</span>${role}</div>`;
};

function referencesHtml(references, alertMessage, open = false, compact = false) {
  if (!references.length) return '';
  if (references.length === 1) {
    return `<div class="ref-n-inline"><span class="lbl">Ref N:</span><span class="val">${esc(references[0].referenceNumber)}</span></div>`;
  }
  const items = references.map((r) => {
    const flagged = alertMessage && r.subNumber && alertMessage.includes(r.subNumber);
    const pallets = r.pallets ? `${r.pallets} pallets` : '';
    const flag = flagged ? ` · <em style="color:#DC2626">⚠ ${compact ? 'alert' : 'missing photo'}</em>` : '';
    return `<div class="ref-item"><span class="sub-id">${esc(r.subNumber ?? '')}</span><span class="sub-ref">${esc(r.referenceNumber)}</span><span class="sub-desc">${pallets}${flag}</span></div>`;
  }).join('');
  return `<details class="ref-n-multi" ${open ? 'open' : ''}><summary><span class="lbl">Ref N</span><span class="count">${compact ? references.length : `${references.length} refs`}</span></summary><div class="ref-list">${items}</div></details>`;
}

function quantityText(cargo) {
  if (!cargo.length) return '—';
  const hasDelta = cargo.some((c) => c.actualQuantity !== null && c.actualQuantity !== c.declaredQuantity);
  if (hasDelta) {
    const declared = cargo.reduce((sum, c) => sum + c.declaredQuantity, 0);
    const actual = cargo.reduce((sum, c) => sum + (c.actualQuantity ?? c.declaredQuantity), 0);
    return `${declared} decl · <span style="color:#EA580C">${actual} actual</span>`;
  }
  return cargo.map((c) => `${c.declaredQuantity} × ${esc(c.unitTypeName)}`).join(' + ');
}

function countdown(iso) {
  if (!iso) return '';
  const minutes = Math.round((new Date(iso).getTime() - Date.now()) / 60000);
  if (minutes <= 0) return '';
  return ` · <strong style="color:#1F2A3A">${Math.floor(minutes / 60)}h ${minutes % 60}m</strong>`;
}

function orderCard(order, { compact = false } = {}) {
  const href = `order.html?id=${order.id}`;
  const hasAlert = Boolean(order.alertMessage);

  if (order.status === 'Draft') {
    return `
      <div class="order-card" data-href="${href}" style="border-style:dashed;opacity:.75">
        <div class="oc-head">
          <div><div class="oc-num">${esc(order.number)}</div><div class="oc-type">${esc(order.type)} · incomplete</div></div>
          <div>${statusBadge('Draft', false)}</div>
        </div>
        <div class="oc-body">
          <div><div class="k">Hub</div><div class="v">${esc(order.hubName)}</div></div>
          <div><div class="k">Date</div><div class="v">${dayMonth(order.scheduledAtUtc)}</div></div>
          <div><div class="k">Q-ty</div><div class="v">${quantityText(order.cargo)}</div></div>
          <div><div class="k">Carrier</div><div class="v">${esc(order.carrierName ?? '—')}</div></div>
        </div>
        <div class="oc-footer"><div style="color:#2E75B6;font-weight:600">Continue editing →</div><div class="oc-icons"><span>🗑</span></div></div>
      </div>`;
  }

  const typeLine = order.type === 'Consolidation'
    ? `Consolidation · ${order.references.length} sub-orders`
    : `Cross-Dock${order.purpose ? ' · ' + esc(order.purpose) : ''}`;
  const carrier = order.carrierName ?? (order.driverName ? `Driver: ${order.driverName}` : '—');
  const date = compact ? dayMonth(order.scheduledAtUtc) : dateTime(order.scheduledAtUtc);
  const trailers = order.consolidatedTrailers
    ? `<span style="background:#EDE9FE;color:#5B21B6;padding:1px 8px;border-radius:8px;font-weight:800;font-size:11px">${order.consolidatedTrailers} consolidated</span>`
    : '—';
  const destination = `<div class="k">Destination </div><div class="v">${esc(order.destination)}</div>`;
  const extra = compact ? '' : order.type === 'Consolidation'
    ? `
        <div>${destination}</div>
        <div><div class="k">Trailers </div><div class="v">${trailers}</div></div>`
    : `
        <div style="grid-column:span 2">${destination}</div>`;
  const isPaid = order.status === 'Completed' && order.lastPaymentAmount !== null && order.lastPaymentAmount !== undefined;
  const invoice = compact || !order.lastInvoiceNumber ? '' : ` · <span style="color:#2E75B6">${esc(order.lastInvoiceNumber)}</span>`;
  const next = isPaid
    ? `<div>Next: Paid · ${money(order.lastPaymentAmount)}${invoice}</div>`
    : order.nextAction
    ? `<div${hasAlert ? ' style="color:#DC2626;font-weight:700"' : ''}>${hasAlert ? '⚠ ' : ''}Next: ${esc(order.nextAction)}${countdown(order.nextActionDueAtUtc)}</div>`
    : '<div></div>';

  return `
    <div class="order-card" data-href="${href}"${hasAlert ? ' style="border-top:2px solid #DC2626"' : ''}>
      <div class="oc-head">
        <div>
          <div class="oc-id-row"><div class="oc-num">${esc(order.number)}</div>${referencesHtml(order.references, order.alertMessage, hasAlert && !compact, compact)}</div>
          <div class="oc-type">${typeLine}</div>
          ${userChip(order.createdBy)}
        </div>
        <div>${typeBadge(order.type)} ${statusBadge(order.status, hasAlert)}</div>
      </div>
      <div class="oc-body">
        <div><div class="k">Hub</div><div class="v">${esc(order.hubName)}</div></div>
        <div><div class="k">Date</div><div class="v">${date}</div></div>
        <div><div class="k">Q-ty</div><div class="v">${quantityText(order.cargo)}</div></div>
        <div><div class="k">Carrier</div><div class="v">${esc(carrier)}</div></div>
        ${extra}
      </div>
      <div class="oc-footer">${next}<div class="oc-icons"><span>💬</span><span>📷</span><span>📄</span><span>🖨</span><span>⏱</span></div></div>
    </div>`;
}

function showError(target, message) {
  target.innerHTML = `<div class="state-box">${esc(message)}</div>`;
}

document.addEventListener('click', (event) => {
  if (event.target.closest('details')) return;
  const card = event.target.closest('.order-card[data-href]');
  if (card) window.location.href = card.dataset.href;
});
