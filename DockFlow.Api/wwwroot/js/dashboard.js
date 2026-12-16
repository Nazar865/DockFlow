const PERIODS = [
  { value: 'Day', label: 'Day' },
  { value: 'Cw', label: 'CW' },
  { value: 'Month', label: 'Month' },
  { value: 'Quarter', label: 'Quarter' },
];

let selectedPeriod = 'Month';

function kpiCards(dash) {
  const na = dash.needAttention;
  const change = dash.completedChangePercent;
  const trend = change === null
    ? '<span style="color:#6B7280">no data for previous period</span>'
    : change === 0
      ? '<span style="color:#6B7280">⟶ same as last month</span>'
      : `<span style="color:${change > 0 ? '#16A34A' : '#DC2626'}">${change > 0 ? '▲' : '▼'} ${Math.abs(change)}% vs last month</span>`;

  const alertChip = na.alerts
    ? `<span style="font-size:11px;background:#FECACA;color:#7F1D1D;padding:3px 8px;border-radius:8px;font-weight:700">${na.alerts} · alert${na.firstAlertMessage ? ` (${esc(na.firstAlertMessage)} · ${esc(na.firstAlertOrderNumber)})` : ''}</span>`
    : '';

  return `
    <div class="kpi-grid">
      <div class="kpi kpi-accent-blue">
        <div class="label">Active Orders</div>
        <div class="value">${dash.activeOrders}</div>
        <div class="trend" style="color:#16A34A">▲ ${dash.activeOrdersThisWeek} this week</div>
      </div>
      <div class="kpi kpi-accent-green">
        <div class="label">Completed (30 d)</div>
        <div class="value">${dash.completed30Days}</div>
        <div class="trend">${trend}</div>
      </div>
      <a href="orders.html?tab=Alerts" class="kpi kpi-accent-red" title="Orders that need your action or have alerts" style="text-decoration:none;cursor:pointer;position:relative;grid-column:span 2;background:linear-gradient(90deg,#FEF2F2 0%,#FEE2E2 100%)">
        <div class="label" style="color:#B8142A;display:flex;align-items:center;gap:8px"><span>⚠ Need Attention</span></div>
        <div style="display:flex;align-items:baseline;gap:18px;margin-top:2px">
          <div>
            <div class="value" style="color:#B8142A">${na.total}</div>
            <div style="font-size:10px;color:#991B1B;font-weight:700;text-transform:uppercase;letter-spacing:0.06em">Total</div>
          </div>
          <div style="display:flex;gap:8px;flex-wrap:wrap">
            <span style="font-size:11px;background:#FED7AA;color:#9A3412;padding:3px 8px;border-radius:8px;font-weight:700">${na.awaitingAction} · awaiting your action</span>
            ${alertChip}
          </div>
        </div>
        <div style="position:absolute;bottom:10px;right:12px;font-size:11px;color:#B8142A;font-weight:800">Open list →</div>
      </a>
    </div>`;
}

function barChart(points) {
  const max = Math.max(...points.map((p) => p.completed), 1);
  const slot = 400 / points.length;
  const width = Math.min(24, slot * 0.6);
  const labelEvery = Math.ceil(points.length / 5);
  const bars = points.map((p, i) => {
    const height = Math.max((p.completed / max) * 100, p.completed ? 3 : 0);
    const x = i * slot + (slot - width) / 2;
    return `<rect x="${x.toFixed(1)}" y="${(110 - height).toFixed(1)}" width="${width.toFixed(1)}" height="${height.toFixed(1)}" rx="3" fill="#16A34A" opacity="${p.completed ? 0.85 : 0.15}"><title>${esc(p.label)}: ${p.completed}</title></rect>`;
  }).join('');
  const labels = points.map((p, i) => i % labelEvery === 0
    ? `<text x="${(i * slot + slot / 2).toFixed(1)}" y="119" font-size="9" fill="#94A3B8" text-anchor="middle">${esc(p.label)}</text>` : '').join('');
  return `<svg viewBox="0 0 400 120" style="width:100%;height:120px">
    <line x1="0" y1="30" x2="400" y2="30" stroke="#F1F5F9"/><line x1="0" y1="60" x2="400" y2="60" stroke="#F1F5F9"/><line x1="0" y1="90" x2="400" y2="90" stroke="#F1F5F9"/>
    ${bars}${labels}</svg>`;
}

function lineChart(points) {
  const max = Math.max(...points.map((p) => p.spend), 1);
  const slot = 400 / points.length;
  const coords = points.map((p, i) => [i * slot + slot / 2, 105 - (p.spend / max) * 90]);
  const line = coords.map(([x, y], i) => `${i ? 'L' : 'M'} ${x.toFixed(1)},${y.toFixed(1)}`).join(' ');
  const area = `${line} L ${coords[coords.length - 1][0].toFixed(1)},110 L ${coords[0][0].toFixed(1)},110 Z`;
  const dots = coords.map(([x, y], i) => `<circle cx="${x.toFixed(1)}" cy="${y.toFixed(1)}" r="3" fill="#ED1C2E"><title>${esc(points[i].label)}: ${money(points[i].spend)}</title></circle>`).join('');
  const labelEvery = Math.ceil(points.length / 5);
  const labels = points.map((p, i) => i % labelEvery === 0
    ? `<text x="${coords[i][0].toFixed(1)}" y="119" font-size="9" fill="#94A3B8" text-anchor="middle">${esc(p.label)}</text>` : '').join('');
  return `<svg viewBox="0 0 400 120" style="width:100%;height:120px">
    <line x1="0" y1="30" x2="400" y2="30" stroke="#F1F5F9"/><line x1="0" y1="60" x2="400" y2="60" stroke="#F1F5F9"/><line x1="0" y1="90" x2="400" y2="90" stroke="#F1F5F9"/>
    <path d="${area}" fill="#ED1C2E" opacity="0.12"/>
    <path d="${line}" stroke="#ED1C2E" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round"/>
    ${dots}${labels}</svg>`;
}

function activityBlock(dash) {
  const buttons = PERIODS.map((p) => p.value === selectedPeriod
    ? `<button data-period="${p.value}" style="padding:5px 12px;border:1.5px solid #ED1C2E;background:#ED1C2E;color:#fff;border-radius:999px;font-size:11px;font-weight:700;cursor:pointer">${p.label}</button>`
    : `<button data-period="${p.value}" style="padding:5px 12px;border:1px solid #E2E8F0;background:#fff;border-radius:999px;font-size:11px;color:#64748B;font-weight:600;cursor:pointer">${p.label}</button>`).join('');
  const change = dash.completedChangePercent;
  const changeText = change === null
    ? 'no previous period to compare'
    : `<strong style="color:${change >= 0 ? '#16A34A' : '#DC2626'}">${change > 0 ? '+' : ''}${change}%</strong> completed orders vs previous month`;
  const best = dash.bestPeriodLabel
    ? `⭐ Best period: ${esc(dash.bestPeriodLabel)} (peak spend ${money(dash.bestPeriodSpend)})`
    : '⭐ No spend in this range yet';

  return `
    <div style="margin-top:24px;padding:20px;background:#fff;border:1px solid #E2E8F0;border-radius:10px;box-shadow:0 1px 2px rgba(0,0,0,0.04)">
      <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px">
        <h2 style="font-size:16px;color:#1F2A3A;font-weight:700;margin:0">📊 Your activity</h2>
        <div id="periodButtons" style="display:flex;gap:6px">${buttons}</div>
      </div>
      <div style="display:grid;grid-template-columns:1fr 1fr;gap:20px">
        <div>
          <div style="display:flex;justify-content:space-between;align-items:baseline;margin-bottom:8px">
            <span style="font-size:12px;color:#64748B;font-weight:600;text-transform:uppercase;letter-spacing:0.5px">Completed orders</span>
            <span style="font-size:20px;font-weight:800;color:#16A34A">${dash.completed30Days} <span style="font-size:11px;color:#64748B;font-weight:600">last 30d</span></span>
          </div>
          ${barChart(dash.activity)}
        </div>
        <div>
          <div style="display:flex;justify-content:space-between;align-items:baseline;margin-bottom:8px">
            <span style="font-size:12px;color:#64748B;font-weight:600;text-transform:uppercase;letter-spacing:0.5px">Spend</span>
            <span style="font-size:20px;font-weight:800;color:#ED1C2E">${money(dash.spend30Days)} <span style="font-size:11px;color:#64748B;font-weight:600">last 30d</span></span>
          </div>
          ${lineChart(dash.activity)}
        </div>
      </div>
      <div style="margin-top:14px;padding:10px 14px;background:#F1F5F9;border-radius:6px;font-size:12px;color:#475569;display:flex;gap:16px;flex-wrap:wrap">
        <span>📈 ${changeText}</span>
        <span>💰 <strong style="color:#ED1C2E">${money(dash.spend30Days)}</strong> spent · avg ${money(dash.averageSpendPerOrder)}/order</span>
        <span>${best}</span>
      </div>
    </div>`;
}

async function renderDashboard() {
  const [dash, recent] = await Promise.all([
    api('/api/dashboard', { period: selectedPeriod }),
    api('/api/orders/recent', { count: 4 }),
  ]);

  const page = renderShell(dash, {
    crumbs: 'Home <span>›</span> Dashboard',
    showHelp: true,
    showNewOrder: true,
  });

  page.innerHTML = `
    <div class="fc-page-title"><h1>Welcome, ${esc(dash.currentUser?.name ?? '')} 👋</h1></div>
    ${kpiCards(dash)}
    <div style="display:flex;justify-content:space-between;align-items:center;margin:20px 0 12px">
      <h2 style="font-size:16px;color:#1F2A3A;font-weight:700">Recent Orders</h2>
      <a href="orders.html" style="font-size:12px;color:#2E75B6;text-decoration:none;font-weight:600">View all →</a>
    </div>
    <div class="cards-grid">${recent.map((o) => orderCard(o)).join('') || '<div class="state-box">No orders yet</div>'}</div>
    <div id="activity">${activityBlock(dash)}</div>`;

  bindPeriodButtons();
}

function bindPeriodButtons() {
  document.getElementById('periodButtons').addEventListener('click', async (event) => {
    const button = event.target.closest('button[data-period]');
    if (!button || button.dataset.period === selectedPeriod) return;
    selectedPeriod = button.dataset.period;
    const dash = await api('/api/dashboard', { period: selectedPeriod });
    document.getElementById('activity').innerHTML = activityBlock(dash);
    bindPeriodButtons();
  });
}

renderDashboard().catch(() => {
  document.getElementById('app').innerHTML = '<div class="state-box" style="margin:40px">Could not load the dashboard. Please try again.</div>';
});
