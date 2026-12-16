const STATUS_FLOW = [
  { value: 'Draft', label: 'Draft' },
  { value: 'New', label: 'New' },
  { value: 'InProgress', label: 'In Progress' },
  { value: 'Completed', label: 'Completed' },
];

const STATUS_LABEL = { Draft: 'Draft', New: 'New', InProgress: 'In progress', Completed: 'Completed' };

const unitLabels = (cargo) =>
  [...new Set(cargo.map((c) => (c.unitDimensions ? `${c.unitTypeName} · ${c.unitDimensions}` : c.unitTypeName)))].join(', ');

const isToday = (iso) => iso.slice(0, 10) === new Date().toISOString().slice(0, 10);

const operationTime = (iso) => dateTime(iso).replace(', ', ' · ');

function totals(order) {
  const declared = order.cargo.reduce((sum, c) => sum + c.declaredQuantity, 0);
  const hasActual = order.cargo.some((c) => c.actualQuantity !== null);
  const actual = order.cargo.reduce((sum, c) => sum + (c.actualQuantity ?? c.declaredQuantity), 0);
  const deltas = order.cargo.filter((c) => c.actualQuantity !== null && c.actualQuantity !== c.declaredQuantity).length;
  return { declared, actual, hasActual, delta: actual - declared, deltas };
}

function badgesFor(order, t) {
  const type = order.type === 'Consolidation'
    ? '<span class="badge badge-consol">Consolidation</span>'
    : '<span class="badge" style="background:#DBEAFE;color:#1E40AF">Cross-Dock</span>';
  const status = statusBadge(order.status, false);
  const delta = t.deltas ? '<span class="badge" style="background:#FEF3C7;color:#92400E">⚠ Actual ≠ Expected</span>' : '';
  const alerts = order.alerts.map((a) => `<span class="badge badge-alert">⚠ ${esc(a)}</span>`).join(' ');
  return { main: `${type} ${status}`, flags: `${delta} ${alerts}` };
}

function summaryGrid(order, t) {
  const services = order.serviceNames.length
    ? order.serviceNames.map((s, i) => `<span class="badge" style="background:${i % 2 ? '#EDE9FE;color:#5B21B6' : '#DBEAFE;color:#1E40AF'}">${esc(s)}</span>`).join(' ')
    : '—';
  const unitNames = unitLabels(order.cargo);
  const deltaBadge = t.deltas
    ? `<span class="badge" style="background:#FB923C;color:#fff;font-size:10px">Δ ${t.delta > 0 ? '+' : ''}${t.delta}</span>` : '';
  const row = (k, v) => `<div style="color:#6B7280">${k}</div><div>${v}</div>`;
  const flow = STATUS_FLOW.map((s) => (s.value === order.status ? `<strong style="color:#2563EB">${s.label}</strong>` : s.label)).join(' → ');

  return `
    <div style="display:grid;grid-template-columns:1fr 1fr;gap:14px;margin-bottom:16px;background:#fff;border:1px solid #E5E7EB;border-radius:10px;padding:14px">
      <div style="display:grid;grid-template-columns:130px 1fr;gap:6px 14px;font-size:13px">
        ${row('Customer', `<span style="font-weight:600">${esc(order.companyName)}</span>`)}
        ${row('Hub', `${esc(order.hubName)} (${esc(order.hubProvince)})`)}
        ${row('Services', services)}
        ${row('Date', isToday(order.scheduledAtUtc)
          ? `<span style="color:#DC2626;font-weight:600">${dateOnly(order.scheduledAtUtc)} · today</span>`
          : `<span style="font-weight:600">${dateOnly(order.scheduledAtUtc)}</span>`)}
        ${row('Declared q-ty', `<span style="font-weight:600">${t.declared}</span> <span style="font-size:11px;color:#6B7280">${esc(unitNames)}</span>`)}
        ${row('Actual q-ty', t.hasActual ? `<span style="font-weight:600;color:#78350F">${t.actual}</span> ${deltaBadge}` : '—')}
        ${row('Trailer type', order.trailerType ? `<span class="badge" style="background:#F3F4F6;color:#374151">${esc(order.trailerType)}</span>` : '—')}
      </div>
      <div style="display:grid;grid-template-columns:130px 1fr;gap:6px 14px;font-size:13px">
        ${row('Carrier', `<span style="font-weight:600">${esc(order.carrierName ?? '—')}</span>`)}
        ${row('Phone', esc(order.carrierPhone ?? '—'))}
        ${row('Truck / trailer', `${esc(order.truckNumber ?? '—')} / ${esc(order.trailerNumber ?? '—')}`)}
        ${row('Dock', order.dock ? `<strong style="color:#ED1C2E">${esc(order.dock)}</strong>` : '—')}
        ${row('Assigned to', order.assignedTo ? `<span style="color:#ED1C2E;font-weight:600">${esc(order.assignedTo)}</span>` : '—')}
        ${row('Status flow', `<span style="font-size:11px;color:#374151">${flow}</span>`)}
        ${row('Deltas detected', t.deltas ? `<span class="badge" style="background:#FEF3C7;color:#92400E;font-size:10px">${t.deltas} (q-ty)</span> <span class="demo-only" title="${DEMO_TITLE}" style="color:#2563EB;font-size:11px;font-weight:700;margin-left:6px">View all →</span>` : '0')}
      </div>
    </div>`;
}

function photoThumbs(count) {
  if (!count) return '';
  const tile = (content, size = 14) => `<div style="width:34px;height:34px;background:#E5E7EB;border-radius:4px;display:flex;align-items:center;justify-content:center;font-size:${size}px;color:#6B7280">${content}</div>`;
  const shown = Math.min(count, 2);
  return `<div style="margin-top:6px;display:flex;gap:4px">${Array.from({ length: shown }, () => tile('📷')).join('')}${count > shown ? tile(`+${count - shown}`, 11) : ''}</div>`;
}

function neighbourDock(dockNumber, offset, side) {
  const number = dockNumber + offset;
  return number > 0
    ? `<div style="position:absolute;top:44px;${side}:30px;width:38px;height:50px;background:#9CA3AF;border-radius:4px;display:flex;align-items:center;justify-content:center;color:#fff;font-size:9px">${number}</div>`
    : '';
}

function dockRow(order, t) {
  const cards = `
    <div style="display:grid;grid-template-columns:repeat(3,1fr);gap:10px">
      <div style="background:#fff;border:1px solid #E5E7EB;border-radius:10px;padding:12px">
        <div style="font-size:10px;text-transform:uppercase;color:#6B7280;font-weight:700;margin-bottom:6px">Expected (BOL)</div>
        <div style="font-size:28px;font-weight:700;color:#1F2A3A">${t.declared}</div>
        <div style="font-size:11px;color:#6B7280">${esc(unitLabels(order.cargo) || '—')}</div>
      </div>
      <div style="background:${t.deltas ? '#FEF3C7;border:1px solid #FDE68A' : '#fff;border:1px solid #E5E7EB'};border-radius:10px;padding:12px">
        <div style="font-size:10px;text-transform:uppercase;color:${t.deltas ? '#78350F' : '#6B7280'};font-weight:700;margin-bottom:6px">Actual (warehouse)</div>
        <div style="font-size:28px;font-weight:700;color:${t.deltas ? '#78350F' : '#1F2A3A'};display:flex;align-items:baseline;gap:6px">
          ${t.hasActual ? t.actual : '—'}
          ${t.deltas ? `<span style="font-size:12px;background:#FB923C;color:#fff;padding:2px 8px;border-radius:10px">${t.delta > 0 ? '+' : ''}${t.delta}</span>` : ''}
        </div>
        <div style="font-size:11px;color:${t.deltas ? '#78350F' : '#6B7280'}">${t.deltas ? 'Delta from BOL · read-only' : 'Matches BOL'}</div>
      </div>
      <div style="background:#fff;border:1px solid #E5E7EB;border-radius:10px;padding:12px">
        <div style="font-size:10px;text-transform:uppercase;color:#6B7280;font-weight:700;margin-bottom:6px">Warehouse note</div>
        <div style="font-size:12px;color:#1F2A3A;line-height:1.5">${order.warehouseNote ? `"${esc(order.warehouseNote)}"` : '—'}</div>
        ${photoThumbs(order.photosCount)}
      </div>
    </div>`;

  if (!order.dock) return `<div style="margin-bottom:16px">${cards}</div>`;

  const dockNumber = Number(order.dock.match(/\d+/)?.[0]);

  return `
    <div style="display:grid;grid-template-columns:300px 1fr;gap:14px;margin-bottom:16px">
      <div style="background:#fff;border:1px solid #E5E7EB;border-radius:10px;padding:14px">
        <div style="font-size:11px;text-transform:uppercase;color:#6B7280;font-weight:700;margin-bottom:10px">Your assigned dock</div>
        <div style="background:linear-gradient(180deg,#F9FAFB,#E5E7EB);border-radius:8px;padding:14px;position:relative;height:150px;overflow:hidden">
          <div style="position:absolute;top:12px;left:12px;right:12px;height:22px;background:#1F2A3A;border-radius:4px;display:flex;align-items:center;justify-content:center;color:#fff;font-size:10px;font-weight:700;letter-spacing:1px">${esc(order.hubName.toUpperCase())} HUB</div>
          ${Number.isFinite(dockNumber) ? neighbourDock(dockNumber, -1, 'left') + neighbourDock(dockNumber, 1, 'right') : ''}
          <div style="position:absolute;top:44px;left:50%;transform:translateX(-50%);padding:0 10px;height:50px;background:#ED1C2E;border:2px solid #991B1B;border-radius:4px;display:flex;align-items:center;justify-content:center;color:#fff;font-size:11px;font-weight:700;white-space:nowrap">${esc(order.dock.split('·')[0].trim().toUpperCase())}</div>
          ${order.trailerNumber ? `<div style="position:absolute;bottom:10px;left:50%;transform:translateX(-50%);padding:4px 8px;background:#fff;border:2px solid #1F2A3A;border-radius:3px;font-size:9px;font-weight:700;white-space:nowrap">🚚 ${esc(order.trailerNumber)}</div>` : ''}
        </div>
        <div style="font-size:12px;margin-top:10px;line-height:1.55"><strong>${esc(order.dock)}</strong></div>
      </div>
      ${cards}
    </div>`;
}

function operationsTable(order) {
  const rows = order.operations.map((op) => {
    const disposal = op.name === 'Disposal';
    const name = op.isBillable
      ? `<span style="color:#059669;font-weight:700">$</span> ${esc(op.name)}`
      : disposal ? `<span class="badge" style="background:#FEE2E2;color:#991B1B">${esc(op.name)}</span>` : esc(op.name);
    return `
      <tr style="border-top:1px solid #F3F4F6${disposal ? ';background:#FEF2F2' : ''}">
        <td style="padding:10px 14px">${name}</td>
        <td style="padding:10px 6px">${esc(op.trailerNumber ?? '—')}</td>
        <td style="padding:10px 6px;text-align:right;color:${disposal ? '#DC2626' : '#2563EB'};font-weight:600">${op.quantity}</td>
        <td style="padding:10px 6px">${esc(op.unitTypeName ? (op.unitDimensions ? `${op.unitTypeName} (${op.unitDimensions})` : op.unitTypeName) : '—')}</td>
        <td style="padding:10px 6px;color:#6B7280">${operationTime(op.appliedAtUtc)}</td>
        <td style="padding:10px 6px;color:#9CA3AF">💬 ${op.commentsCount} · 📷 ${op.photosCount} · <span class="demo-only" title="${DEMO_TITLE}">⧉ · 🗑</span></td>
      </tr>`;
  }).join('');

  return `
    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:10px;overflow:hidden;margin-bottom:14px">
      <div style="display:flex;align-items:center;justify-content:space-between;padding:12px 14px;border-bottom:1px solid #E5E7EB">
        <div style="font-weight:700;color:#1F2A3A">Operations</div>
        ${demoButton('+ Operation', 'btn-secondary', 'font-size:12px;padding:4px 10px')}
      </div>
      <table style="width:100%;border-collapse:collapse;font-size:13px">
        <thead style="background:#F9FAFB;font-size:11px;text-transform:uppercase;color:#6B7280">
          <tr><th style="text-align:left;padding:8px 14px">Operation</th><th style="text-align:left;padding:8px 6px">Trailer</th><th style="text-align:right;padding:8px 6px">Q-ty</th><th style="text-align:left;padding:8px 6px">Unit</th><th style="text-align:left;padding:8px 6px">Applied at</th><th style="text-align:left;padding:8px 6px">Action</th></tr>
        </thead>
        <tbody>${rows || '<tr><td colspan="6" style="padding:16px;text-align:center;color:#6B7280">No operations yet</td></tr>'}</tbody>
      </table>
    </div>`;
}

const CATEGORY_STYLE = {
  Securement: 'background:#DBEAFE;color:#1E40AF',
  'Edge protect': 'background:#FEF3C7;color:#92400E',
  Wrap: 'background:#DCFCE7;color:#166534',
};

function suppliesTable(order) {
  const rows = order.supplies.map((s) => `
    <tr style="border-top:1px solid #F3F4F6">
      <td style="padding:10px 14px">${esc(s.sku)}</td>
      <td style="padding:10px 6px"><span class="badge" style="${CATEGORY_STYLE[s.category] ?? 'background:#F3F4F6;color:#374151'};font-size:10px">${esc(s.category)}</span></td>
      <td style="padding:10px 6px;text-align:right;color:#1F2A3A;font-weight:600">${s.quantity}</td>
      <td style="padding:10px 6px;text-align:right">${money(s.unitPrice)}</td>
      <td style="padding:10px 6px;text-align:right;font-weight:600">${money(s.total)}</td>
      <td style="padding:10px 14px;color:#9CA3AF"><span class="demo-only" title="${DEMO_TITLE}">✏️ · 🗑</span></td>
    </tr>`).join('');

  return `
    <div style="background:#fff;border:1px solid #E5E7EB;border-radius:10px;overflow:hidden">
      <div style="display:flex;align-items:center;justify-content:space-between;padding:10px 14px;border-bottom:1px solid #E5E7EB">
        <div style="display:flex;align-items:center;gap:8px">
          <strong style="color:#1F2A3A">Supplies</strong>
          <span style="font-size:11px;color:#6B7280">mandatory stock items purchased as Platform Sale</span>
        </div>
        ${demoButton('+ Supply', 'btn-secondary', 'font-size:12px;padding:4px 10px')}
      </div>
      <table style="width:100%;border-collapse:collapse;font-size:13px">
        <thead style="background:#F9FAFB;font-size:11px;text-transform:uppercase;color:#6B7280">
          <tr><th style="text-align:left;padding:8px 14px">SKU</th><th style="text-align:left;padding:8px 6px">Category</th><th style="text-align:right;padding:8px 6px">Q-ty</th><th style="text-align:right;padding:8px 6px">Unit $</th><th style="text-align:right;padding:8px 6px">Line total</th><th style="text-align:left;padding:8px 14px">Action</th></tr>
        </thead>
        <tbody>${rows || '<tr><td colspan="6" style="padding:16px;text-align:center;color:#6B7280">No supplies</td></tr>'}</tbody>
        <tfoot style="background:#F9FAFB;font-size:12px">
          <tr style="border-top:1px solid #E5E7EB">
            <td colspan="4" style="padding:10px 14px;text-align:right;color:#6B7280;font-weight:600">Supply subtotal</td>
            <td style="padding:10px 6px;text-align:right;font-weight:700;color:#1F2A3A">${money(order.suppliesTotal)}</td>
            <td style="padding:10px 14px;color:#6B7280;font-size:11px">→ Invoice line items</td>
          </tr>
        </tfoot>
      </table>
    </div>`;
}

function renderOrder(order) {
  const t = totals(order);
  const byChip = userChip(order.createdBy).replace('class="oc-by"', 'class="oc-by" style="margin-left:auto;margin-top:0"');
  const badges = badgesFor(order, t);
  const iconButton = (label) => demoButton(label, 'btn-secondary', 'padding:7px 12px;font-size:12px');

  return `
    <div style="display:flex;align-items:center;gap:12px;padding:8px 0 14px;border-bottom:1px solid #E5E7EB;margin-bottom:14px">
      <div style="width:40px;height:40px;background:#ED1C2E;border-radius:8px;display:flex;align-items:center;justify-content:center;color:#fff;font-weight:900;font-size:22px">F</div>
      <div style="font-size:18px;font-weight:700;color:#1F2A3A">${order.type === 'Consolidation' ? 'Consolidation' : 'Cross-Dock'} management</div>
      <div class="demo-only" title="${DEMO_TITLE}" style="margin-left:auto;width:36px;height:36px;background:#F3F4F6;border-radius:8px;display:flex;align-items:center;justify-content:center;color:#6B7280">☰</div>
    </div>
    <div style="display:flex;align-items:center;gap:10px;margin-bottom:12px;flex-wrap:wrap">
      <a href="orders.html" class="btn btn-secondary" style="padding:6px 10px;font-size:14px;text-decoration:none">←</a>
      <span style="color:#2563EB;font-size:20px">📦</span>
      <span style="font-size:13px;color:#6B7280">Order#:</span>
      <strong style="font-size:15px;color:#1F2A3A">${esc(order.number)}</strong>
      <span style="color:#16A34A;font-size:16px;font-weight:700">$</span>
      <span style="color:#6B7280;font-size:16px">🚚</span>
      ${badges.main}
      ${order.references.length === 1 ? `<span class="ref-n-inline"><span class="lbl">Ref N:</span><span class="val">${esc(order.references[0].referenceNumber)}</span></span>` : ''}
      ${byChip}
      ${badges.flags}
    </div>
    <div style="display:flex;align-items:center;gap:8px;margin-bottom:16px;flex-wrap:wrap">
      ${iconButton(`💬 <span style="color:#9CA3AF">${order.commentsCount}</span>`)}
      ${iconButton(`📷 <span style="color:#9CA3AF">${order.photosCount}</span>`)}
      ${iconButton('$')}
      ${iconButton('🖨')}
      ${iconButton('📦')}
      ${iconButton('🕘')}
      <div style="margin-left:auto;display:flex;gap:8px">
        ${demoButton('📷 Share QR', 'btn-secondary', 'font-size:12px;padding:7px 12px')}
        ${demoButton('📥 BOL PDF', 'btn-primary', 'font-size:12px;padding:7px 12px')}
        ${demoButton('✏️ Edit', 'btn-primary', 'padding:7px 14px;font-size:12px')}
      </div>
    </div>
    ${summaryGrid(order, t)}
    ${order.references.length > 1 ? `<div style="background:#fff;border:1px solid #E5E7EB;border-radius:10px;padding:12px 14px;margin-bottom:16px;display:flex;align-items:center;gap:10px"><strong style="font-size:13px;color:#1F2A3A">Sub-orders</strong>${referencesHtml(order.references, order.alerts.join(' '), true)}</div>` : ''}
    ${dockRow(order, t)}
    ${operationsTable(order)}
    ${suppliesTable(order)}`;
}

async function loadOrder() {
  const id = new URLSearchParams(window.location.search).get('id');
  const dash = await api('/api/dashboard');
  const page = renderShell(dash, {
    crumbs: '<a href="orders.html" style="color:inherit;text-decoration:none">Orders</a> <span>›</span> <span id="crumbNumber">…</span>',
    showBadge: false,
    showBalance: false,
    searchPlaceholder: 'Search…',
  });

  if (!id) {
    showError(page, 'Order not specified.');
    return;
  }

  try {
    const order = await api(`/api/orders/${encodeURIComponent(id)}`);
    document.getElementById('crumbNumber').textContent = order.number;
    document.title = `Freitty — ${order.number}`;
    page.innerHTML = renderOrder(order);
  } catch (error) {
    showError(page, error.status === 404 ? 'Order not found.' : 'Could not load the order. Please try again.');
  }
}

loadOrder().catch(() => {
  document.getElementById('app').innerHTML = '<div class="state-box" style="margin:40px">Could not load the page. Please try again.</div>';
});
