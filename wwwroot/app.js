'use strict';

/* ───────────────────────── Icons (Lucide-style paths) ───────────────────────── */
const ICONS = {
  sparkles: '<path d="M12 3l1.9 5.1L19 10l-5.1 1.9L12 17l-1.9-5.1L5 10l5.1-1.9z"/><path d="M19 15l.9 2.1L22 18l-2.1.9L19 21l-.9-2.1L16 18l2.1-.9z"/>',
  board: '<rect x="3" y="3" width="7" height="9" rx="1.5"/><rect x="14" y="3" width="7" height="5" rx="1.5"/><rect x="14" y="12" width="7" height="9" rx="1.5"/><rect x="3" y="16" width="7" height="5" rx="1.5"/>',
  activity: '<path d="M22 12h-4l-3 9L9 3l-3 9H2"/>',
  settings: '<path d="M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z"/><circle cx="12" cy="12" r="3"/>',
  plus: '<path d="M12 5v14M5 12h14"/>',
  play: '<polygon points="7 4 20 12 7 20 7 4"/>',
  stop: '<rect x="6" y="6" width="12" height="12" rx="2"/>',
  clock: '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
  calendar: '<rect x="3" y="4" width="18" height="18" rx="2"/><path d="M16 2v4M8 2v4M3 10h18"/>',
  user: '<path d="M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/>',
  search: '<circle cx="11" cy="11" r="7"/><path d="M21 21l-4.3-4.3"/>',
  file: '<path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5z"/><path d="M14 2v6h6M12 18v-6M9 15l3-3 3 3"/>',
  x: '<path d="M18 6L6 18M6 6l12 12"/>',
  check: '<path d="M20 6L9 17l-5-5"/>',
  checkCircle: '<circle cx="12" cy="12" r="9"/><path d="M8.5 12.5l2.5 2.5 4.5-5"/>',
  trash: '<path d="M3 6h18M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6M10 11v6M14 11v6M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2"/>',
  external: '<path d="M15 3h6v6M10 14L21 3M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"/>',
  left: '<path d="M15 18l-6-6 6-6"/>',
  right: '<path d="M9 18l6-6-6-6"/>',
  download: '<path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4M7 10l5 5 5-5M12 15V3"/>',
  alert: '<circle cx="12" cy="12" r="9"/><path d="M12 8v4M12 16h.01"/>',
  info: '<circle cx="12" cy="12" r="9"/><path d="M12 16v-4M12 8h.01"/>',
  jira: '<path d="M11.5 2.5l-9 9 9 9 2.5-2.5-6.5-6.5 6.5-6.5zM12.5 21.5l9-9-9-9-2.5 2.5 6.5 6.5-6.5 6.5z"/>',
  link: '<path d="M10 13a5 5 0 0 0 7.5.5l3-3a5 5 0 0 0-7-7l-1.7 1.7"/><path d="M14 11a5 5 0 0 0-7.5-.5l-3 3a5 5 0 0 0 7 7l1.7-1.7"/>',
  folder: '<path d="M3 7a2 2 0 0 1 2-2h4l2 2h8a2 2 0 0 1 2 2v9a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/>',
  cpu: '<rect x="4" y="4" width="16" height="16" rx="2"/><rect x="9" y="9" width="6" height="6"/><path d="M9 1v3M15 1v3M9 20v3M15 20v3M20 9h3M20 14h3M1 9h3M1 14h3"/>',
  key: '<circle cx="7.5" cy="15.5" r="5.5"/><path d="M21 2l-9.6 9.6M15.5 7.5l3 3L22 7l-3-3"/>',
  sun: '<circle cx="12" cy="12" r="4"/><path d="M12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M4.9 19.1l1.4-1.4M17.7 6.3l1.4-1.4"/>',
  inbox: '<path d="M22 12h-6l-2 3h-4l-2-3H2"/><path d="M5.5 5.1L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6l-3.5-6.9A2 2 0 0 0 16.8 4H7.2a2 2 0 0 0-1.7 1.1z"/>',
  edit: '<path d="M12 20h9M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"/>',
  mic: '<rect x="9" y="2" width="6" height="12" rx="3"/><path d="M5 10v1a7 7 0 0 0 14 0v-1M12 18v4M8 22h8"/>',
  monitor: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8M12 17v4"/>',
  retry: '<path d="M3 12a9 9 0 0 1 15.5-6.2L21 8M21 3v5h-5M21 12a9 9 0 0 1-15.5 6.2L3 16M3 21v-5h5"/>',
  meeting: '<path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.9M16 3.1a4 4 0 0 1 0 7.8"/>',
};
const icon = (name, cls = '') => `<svg class="ic ${cls}" viewBox="0 0 24 24">${ICONS[name] || ''}</svg>`;

/* ───────────────────────── Bridge to the C# host ───────────────────────── */
let seq = 0;
const pending = new Map();
function call(method, args = {}) {
  return new Promise((resolve, reject) => {
    const id = ++seq;
    pending.set(id, { resolve, reject });
    window.chrome.webview.postMessage({ id, method, args });
  });
}
window.chrome.webview.addEventListener('message', (ev) => {
  const m = ev.data;
  if (m.event === 'state') { S = m.data; onState(); return; }
  if (m.event === 'recorder') { onRecorder(m.data); return; }
  if (m.event === 'review') { loadRecording(m.id); return; }
  const p = pending.get(m.id);
  if (!p) return;
  pending.delete(m.id);
  if (m.ok) p.resolve(m.result);
  else { const err = new Error(m.error || 'Something went wrong.'); err.cancelled = !!m.cancelled; p.reject(err); }
});

/* ───────────────────────── Helpers ───────────────────────── */
const $ = (sel, el = document) => el.querySelector(sel);
const $$ = (sel, el = document) => [...el.querySelectorAll(sel)];
const esc = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const pad = (n) => String(n).padStart(2, '0');
const isoDate = (d) => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
const parseDate = (s) => { const [y, m, d] = s.split('-').map(Number); return new Date(y, m - 1, d); };
const todayISO = () => isoDate(new Date());
const DAY = 86400000;
const startOfDay = (d) => new Date(d.getFullYear(), d.getMonth(), d.getDate());

function overlap(session, from, to) {
  const s = Math.max(new Date(session.start).getTime(), from);
  const e = Math.min(session.end ? new Date(session.end).getTime() : Date.now(), to);
  return Math.max(0, e - s);
}
const taskTime = (t, from = 0, to = 8.64e15) => t.sessions.reduce((a, s) => a + overlap(s, from, to), 0);
const isRunning = (t) => t.sessions.some((s) => !s.end);
const runningTask = () => S?.tasks.find(isRunning);

function fmtDur(ms) {
  const m = Math.floor(ms / 60000);
  if (m >= 60) return `${Math.floor(m / 60)}h ${pad(m % 60)}m`;
  if (m >= 1) return `${m}m`;
  return ms > 0 ? `${Math.floor(ms / 1000)}s` : '0m';
}
function fmtClock(ms) {
  const s = Math.floor(ms / 1000);
  return `${Math.floor(s / 3600)}:${pad(Math.floor(s / 60) % 60)}:${pad(s % 60)}`;
}
function dueInfo(t) {
  if (!t.due) return null;
  const d = parseDate(t.due);
  const days = Math.round((d - startOfDay(new Date())) / DAY);
  const label = days === 0 ? 'Today' : days === 1 ? 'Tomorrow' : days === -1 ? 'Yesterday'
    : d.toLocaleDateString(undefined, { month: 'short', day: 'numeric' });
  const cls = t.status === 'Done' ? '' : days < 0 ? 'overdue' : days <= 1 ? 'soon' : '';
  return { label, cls, overdue: t.status !== 'Done' && days < 0 };
}
function hue(name) {
  let h = 0;
  for (const c of name) h = (h * 31 + c.charCodeAt(0)) % 360;
  return h;
}
function avatar(name) {
  if (!name) return `<span class="avatar none">${icon('user', 'sm')}</span>`;
  const parts = name.trim().split(/\s+/);
  const initials = (parts[0][0] + (parts.length > 1 ? parts[parts.length - 1][0] : '')).toUpperCase();
  return `<span class="avatar" style="--h:${hue(name.toLowerCase())}">${esc(initials)}</span>`;
}
function isMe(owner) {
  const me = (S.settings.myName || '').trim();
  if (!me || !owner) return false;
  if (owner.toLowerCase() === me.toLowerCase()) return true;
  const myFirst = me.split(/\s+/)[0].toLowerCase();
  const ownerParts = owner.trim().split(/\s+/);
  // Meetings often use first names only: "Usman" should match "Usman Khaled".
  return ownerParts[0].toLowerCase() === myFirst && (ownerParts.length === 1 || !me.includes(' '));
}
const owners = () => [...new Set([...S.tasks.map((t) => t.owner), S.settings.myName].filter(Boolean))]
  .sort((a, b) => a.localeCompare(b));

function toast(message, kind = 'ok', ms) {
  const el = document.createElement('div');
  el.className = `toast ${kind}`;
  el.innerHTML = `${icon(kind === 'err' ? 'alert' : kind === 'info' ? 'info' : 'checkCircle')}<div>${esc(message)}</div>`;
  $('#toasts').appendChild(el);
  setTimeout(() => { el.classList.add('out'); setTimeout(() => el.remove(), 300); }, ms ?? (kind === 'err' ? 7000 : 3500));
}

/* ───────────────────────── State ───────────────────────── */
let S = null;
let page = localStorage.getItem('page') || 'capture';
let renderedPage = null;
const draft = {
  title: '', date: todayISO(), transcript: '', busy: false, sending: false,
  result: null, tasks: [], toLocal: true, toJira: false, done: null, initialized: false, recId: null,
};
const ui = { search: '', owner: 'Everyone', range: 'day', anchor: todayISO(), showAllDone: false,
  calMonth: todayISO().slice(0, 8) + '01', calSel: todayISO() };

function onState() {
  if (!draft.initialized) {
    draft.toLocal = S.settings.sendToLocalByDefault;
    draft.toJira = S.settings.sendToJiraByDefault && S.settings.jiraConfigured;
    draft.initialized = true;
  }
  $('#owners').innerHTML = owners().map((o) => `<option value="${esc(o)}">`).join('');
  renderSidebar();
  // Pages that hold the user's typing only re-render when the user navigates to them.
  if (page === 'tasks') renderBoard();
  else if (page === 'activity') renderActivity();
  else if (page === 'calendar') renderCalendar();
  else if (page === 'capture' && renderedPage === 'capture') renderRecArea();
  else if (renderedPage !== page) renderPage();
}

/* ───────────────────────── Theme ───────────────────────── */
function applyTheme() {
  const pref = localStorage.getItem('theme') || 'system';
  const dark = pref === 'dark' || (pref === 'system' && matchMedia('(prefers-color-scheme: dark)').matches);
  document.documentElement.dataset.theme = dark ? 'dark' : 'light';
}
matchMedia('(prefers-color-scheme: dark)').addEventListener('change', applyTheme);
applyTheme();

/* ───────────────────────── Sidebar ───────────────────────── */
function renderSidebar() {
  const open = S.tasks.filter((t) => t.status !== 'Done').length;
  const items = [
    ['capture', 'sparkles', 'New meeting', ''],
    ['tasks', 'board', 'Tasks', open ? `<span class="count">${open}</span>` : ''],
    ['calendar', 'calendar', 'Calendar', ''],
    ['activity', 'activity', 'Activity', ''],
    ['settings', 'settings', 'Settings', ''],
  ];
  $('#nav').innerHTML = items.map(([id, ic, label, extra]) =>
    `<button class="nav-item ${page === id ? 'active' : ''}" data-action="nav" data-page="${id}">${icon(ic)}<span>${label}</span>${extra}</button>`).join('');
  renderTimerWidget();
  $('#engineBadge').innerHTML = `<div class="engine-badge" title="Change it in Settings"><span class="dot ${S.ai.ready ? '' : 'warn'}"></span>
    ${esc(S.ai.name)}</div>`;
}

function renderRecWidget() {
  const r = S.recorder;
  $('#recWidget').innerHTML = r.recording ? `<div class="rec-widget">
      <div class="tw-label"><span class="live-dot"></span>Recording</div>
      <div class="tw-title">${esc(r.app || 'Meeting')}</div>
      <div class="tw-row"><span class="tw-clock" data-live="recClock">${fmtClock(Date.now() - new Date(r.startedAt))}</span>
      <button data-action="recStop" title="Stop recording (Ctrl+Alt+R)">${icon('stop', 'sm')}Stop</button></div></div>` : '';
}

function renderTimerWidget() {
  renderRecWidget();
  const t = runningTask();
  if (t) {
    const cur = t.sessions.find((s) => !s.end);
    $('#timerWidget').innerHTML = `<div class="timer-widget">
      <div class="tw-label"><span class="dot"></span>Tracking time</div>
      <div class="tw-title" title="${esc(t.title)}">${esc(t.title)}</div>
      <div class="tw-row"><span class="tw-clock" data-live="clock">${fmtClock(Date.now() - new Date(cur.start))}</span>
      <button data-action="stopTimer" title="Stop timer: ${esc(t.title)}">${icon('stop', 'sm')}Stop</button></div></div>`;
  } else {
    const today = startOfDay(new Date()).getTime();
    const ms = S.tasks.reduce((a, t) => a + taskTime(t, today, today + DAY), 0);
    $('#timerWidget').innerHTML = `<div class="today-widget"><b>${fmtDur(ms)}</b>tracked today. Start a timer on any task.</div>`;
  }
}

/* ───────────────────────── Router ───────────────────────── */
function go(p) {
  page = p;
  localStorage.setItem('page', p);
  renderSidebar();
  renderPage();
  $('.main').scrollTop = 0;
}
function renderPage() {
  renderedPage = page;
  ({ capture: renderCapture, tasks: renderTasks, calendar: renderCalendar, activity: renderActivity, settings: renderSettings }[page] || renderCapture)();
}

/* ───────────────────────── New meeting ───────────────────────── */
function renderCapture() {
  const words = draft.transcript.trim() ? draft.transcript.trim().split(/\s+/).length : 0;
  let html = `<header class="page-head"><div><h1>New meeting</h1>
    <p>Paste a transcript and AI turns it into tasks with owners and due dates.</p></div></header>`;

  if (draft.done) {
    html += `<section class="card success">
      <div class="badge">${icon('check')}</div>
      <h2>${draft.done.count} task${draft.done.count === 1 ? '' : 's'} sent to ${esc(draft.done.where)}</h2>
      <p class="muted">${draft.done.jira ? `${draft.done.jira} Jira issue${draft.done.jira === 1 ? '' : 's'} created. ` : ''}Nice work. Nothing falls through the cracks.</p>
      <div class="row gap" style="justify-content:center;margin-top:18px">
        <button class="btn" data-action="nav" data-page="tasks">${icon('board')}View tasks</button>
        <button class="btn primary" data-action="newMeeting">${icon('plus')}New meeting</button>
      </div></section>`;
    $('#page').innerHTML = html;
    return;
  }

  html += `<div id="recArea"></div>
    <div class="or-line"><span>or paste a transcript</span></div>
    <section class="card composer">
    <div class="meta">
      <label class="field"><span>Meeting title</span><input data-draft="title" value="${esc(draft.title)}" placeholder="Optional. The AI suggests one"></label>
      <label class="field"><span>Meeting date</span><input type="date" data-draft="date" value="${esc(draft.date)}"></label>
    </div>
    <label class="field"><span>Transcript</span>
      <textarea data-draft="transcript" placeholder="Paste the meeting transcript or notes here…&#10;&#10;Sara: I'll send the pricing to Acme by Friday.&#10;Usman: I'll fix the login bug before the release.">${esc(draft.transcript)}</textarea></label>
    <div class="actions">
      <button class="btn" data-action="openFile">${icon('file')}Open file</button>
      <span class="muted small" id="wordCount">${words ? `${words.toLocaleString()} words` : '.txt, .vtt, .srt or .md'}</span>
      <span class="spacer"></span>
      <span class="muted small kbd-hint"><span class="kbd">Ctrl</span> + <span class="kbd">Enter</span></span>
      ${draft.busy
        ? `<button class="btn" data-action="cancelExtract">${icon('x')}Cancel</button>`
        : `<button class="btn primary lg" data-action="extract">${icon('sparkles')}Extract tasks</button>`}
    </div></section>`;

  if (draft.busy) {
    html += `<section class="card"><div class="working"><div class="spinner"></div>
      <div><b>AI is reading the transcript…</b><div class="muted small">Finding commitments, owners and deadlines. This usually takes 10–30 seconds.</div></div></div>
      <div class="skeleton"></div><div class="skeleton" style="opacity:.7"></div><div class="skeleton" style="opacity:.4"></div></section>`;
  } else if (draft.result) {
    const r = draft.result;
    html += `<section class="card summary" style="margin-top:16px"><div class="sparkle">${icon('sparkles')}</div>
      <div><h2>${esc(r.meetingTitle || 'Meeting summary')}</h2><p>${esc(r.summary)}</p>
      <div class="muted small" style="margin-top:6px">Extracted with ${esc(r.engine)}</div></div></section>`;
    if (!draft.tasks.length) {
      html += `<section class="card empty">${icon('inbox')}<h3>No action items found</h3><p>Nobody committed to anything in this transcript.</p></section>`;
    } else {
      html += `<div class="row between" style="margin-top:22px"><h2 style="font-size:17px">Review ${draft.tasks.length} task${draft.tasks.length === 1 ? '' : 's'}</h2>
        <span class="muted small">Edit anything, untick what you don't want.</span></div>
        <div class="review-list">${draft.tasks.map(reviewCard).join('')}</div>
        ${sendBar()}`;
    }
  }
  $('#page').innerHTML = html;
  renderRecArea();
}

/* ───────────────────────── Recording ───────────────────────── */
const REC_LABEL = {
  Recording: ['live', 'Recording'], Transcribing: ['work', 'Transcribing'], Extracting: ['work', 'Finding tasks'],
  Ready: ['ok', 'Tasks ready'], Transcribed: ['info', 'Transcript ready'], Failed: ['err', 'Failed'], Sent: ['done', 'Sent'],
};

function renderRecArea() {
  const area = $('#recArea');
  if (!area) return;
  const r = S.recorder;
  let html;
  if (r.recording) {
    html = `<section class="card rec-card live"><div class="rec-main">
        <button class="rec-btn stop" data-action="recStop" title="Stop recording (Ctrl+Alt+R)"><span class="rec-square"></span></button>
        <div class="grow"><div class="rec-label"><span class="live-dot"></span>Recording · ${esc(r.app || 'Meeting')}</div>
          <div class="rec-clock" data-live="recClock">${fmtClock(Date.now() - new Date(r.startedAt))}</div></div>
        <div class="meters">
          <div class="meter">${icon('mic', 'sm')}<span>You</span><div class="m"><i data-meter="mic"></i></div></div>
          <div class="meter">${icon('monitor', 'sm')}<span>Others</span><div class="m"><i data-meter="sys"></i></div></div>
        </div></div>
      <p class="consent">${icon('info', 'sm')}Let everyone in the meeting know they're being recorded.
        ${r.hasMic ? '' : ' <b>No microphone found:</b> only your computer\'s audio is recorded.'} Press <span class="kbd">Ctrl</span>+<span class="kbd">Alt</span>+<span class="kbd">R</span> to stop from anywhere.</p>
      </section>`;
  } else {
    html = `<section class="card rec-card"><div class="rec-main">
        <button class="rec-btn" data-action="recStart" title="Start recording (Ctrl+Alt+R)"><span class="rec-dot"></span></button>
        <div class="grow"><h2>Record a meeting</h2>
          <p class="muted" style="margin:3px 0 0">Records your microphone and your computer's audio, so it works with Teams, Zoom, Google Meet in the browser or any other app.
          It's transcribed on this PC, then AI finds the tasks.</p></div>
        <div class="muted small kbd-hint" style="text-align:right">From anywhere<br><span class="kbd">Ctrl</span>+<span class="kbd">Alt</span>+<span class="kbd">R</span></div>
      </div>
      ${r.detectedApp ? `<div class="detected">${icon('meeting', 'sm')}<span><b>${esc(r.detectedApp)}</b> is using your microphone. Is this a meeting?</span>
        <span class="spacer"></span><button class="btn sm rec-solid" data-action="recStart">${icon('mic', 'sm')}Record this meeting</button></div>` : ''}
      </section>`;
  }
  const list = S.recordings || [];
  if (list.length) {
    const shown = ui.allRecs ? list : list.slice(0, 4);
    html += `<section class="card" style="margin-top:16px"><div class="card-title">${icon('mic')}Recent recordings
        <span class="sub">Audio is processed on this PC</span></div>
      <div class="rec-list">${shown.map(recRow).join('')}</div>
      ${list.length > 4 ? `<button class="btn ghost sm" style="margin-top:8px" data-action="toggleRecs">${ui.allRecs ? 'Show fewer' : `Show all ${list.length}`}</button>` : ''}
      </section>`;
  }
  area.innerHTML = html;
  onRecorder(r);
}

function recRow(r) {
  const [cls, label] = REC_LABEL[r.status] || ['info', r.status];
  const start = new Date(r.startedAt);
  const dur = r.endedAt ? fmtDur(new Date(r.endedAt) - start) : '';
  const busy = r.status === 'Transcribing' || r.status === 'Extracting';
  let detail = '';
  if (r.status === 'Transcribing') {
    detail = `<div class="progress"><i style="width:${Math.round((r.progress || 0) * 100)}%"></i></div>
      <div class="muted small">${esc(r.statusText || 'Transcribing…')} ${r.progress ? Math.round(r.progress * 100) + '%' : ''}</div>`;
  } else if (r.status === 'Extracting') {
    detail = `<div class="muted small row gap"><span class="spinner" style="width:13px;height:13px;border-width:2px"></span>${esc(r.statusText || 'Finding tasks…')}</div>`;
  } else if (r.error) {
    detail = `<div class="small" style="color:${r.status === 'Failed' ? 'var(--red)' : 'var(--amber)'}">${esc(r.error)}</div>`;
  }
  const canReview = r.hasTranscript && !busy;
  const canRetry = !busy && r.status !== 'Recording' && (r.status === 'Failed' ? r.hasAudio : r.status === 'Transcribed');
  return `<div class="rec-row">
      <div class="rec-ic ${cls}">${icon(r.app === 'Browser meeting' ? 'monitor' : 'meeting', 'sm')}</div>
      <div class="grow" style="min-width:0">
        <div class="row gap" style="flex-wrap:wrap"><b>${esc(r.app)} meeting</b>
          <span class="rec-pill ${cls}">${label}${r.status === 'Ready' && r.taskCount != null ? ` · ${r.taskCount}` : ''}</span></div>
        <div class="muted small">${start.toLocaleDateString(undefined, { weekday: 'short', month: 'short', day: 'numeric' })} at
          ${start.toLocaleTimeString(undefined, { hour: '2-digit', minute: '2-digit' })}${dur ? ` · ${dur}` : ''}</div>
        ${detail}
      </div>
      <div class="row" style="gap:4px">
        ${canRetry ? `<button class="btn sm" data-action="recRetry" data-id="${r.id}">${icon('retry', 'sm')}${r.status === 'Transcribed' ? 'Find tasks' : 'Retry'}</button>` : ''}
        ${canReview ? `<button class="btn sm ${r.status === 'Ready' ? 'primary' : ''}" data-action="recReview" data-id="${r.id}">${r.status === 'Sent' ? 'View' : 'Review'}</button>` : ''}
        <button class="icon-btn" data-action="recFolder" data-id="${r.id}" title="Open folder">${icon('folder', 'sm')}</button>
        ${busy || r.status === 'Recording' ? '' : `<button class="icon-btn" data-action="recDelete" data-id="${r.id}" title="Delete">${icon('trash', 'sm')}</button>`}
      </div></div>`;
}

function onRecorder(r) {
  const wasRecording = S.recorder?.recording;
  S.recorder = r;
  if (wasRecording !== r.recording) { renderSidebar(); renderRecArea(); return; }
  const mic = $('[data-meter="mic"]'), sys = $('[data-meter="sys"]');
  if (mic) mic.style.width = `${Math.round(Math.min(1, r.micLevel * 1.6) * 100)}%`;
  if (sys) sys.style.width = `${Math.round(Math.min(1, r.systemLevel * 1.6) * 100)}%`;
}

async function loadRecording(id) {
  try {
    const r = await call('recGet', { id });
    Object.assign(draft, {
      recId: r.id, done: null, busy: false,
      title: r.extraction?.meetingTitle || `${r.app} meeting`,
      date: isoDate(new Date(r.startedAt)), transcript: r.transcript,
      result: r.extraction ? { ...r.extraction, engine: r.engine } : null,
      tasks: (r.extraction?.tasks || []).map((t) => ({
        include: true, title: t.title, owner: t.owner, due: t.dueDate, priority: t.priority, description: t.description, evidence: t.evidence,
      })),
    });
    go('capture');
    setTimeout(() => ($('.summary') || $('.composer'))?.scrollIntoView({ behavior: 'smooth', block: 'start' }), 50);
    if (!r.extraction) toast('Transcript loaded. Click Extract tasks to find the tasks.', 'info');
  } catch (e) { toast(e.message, 'err'); }
}

function reviewCard(t, i) {
  return `<article class="review ${t.include ? '' : 'off'}" data-i="${i}">
    <div class="pick"><input type="checkbox" data-task="${i}" data-field="include" ${t.include ? 'checked' : ''}></div>
    <div class="review-body">
      <input class="title-input" data-task="${i}" data-field="title" value="${esc(t.title)}">
      <div class="meta-row">
        <label class="chip-input" title="Owner">${icon('user', 'sm')}<input list="owners" data-task="${i}" data-field="owner" value="${esc(t.owner)}" placeholder="Unassigned"></label>
        <label class="chip-input" title="Due date">${icon('calendar', 'sm')}<input type="date" data-task="${i}" data-field="due" value="${esc(t.due)}"></label>
        <div class="seg prio">${['High', 'Medium', 'Low'].map((p) =>
          `<button class="${t.priority === p ? 'on' : ''}" data-action="draftPrio" data-i="${i}" data-v="${p}">${p}</button>`).join('')}</div>
      </div>
      <textarea class="desc-input" rows="2" data-task="${i}" data-field="description" placeholder="Details">${esc(t.description)}</textarea>
      ${t.evidence ? `<p class="quote">“${esc(t.evidence)}”</p>` : ''}
    </div></article>`;
}

function sendBar() {
  const n = draft.tasks.filter((t) => t.include).length;
  const jiraOk = S.settings.jiraConfigured;
  return `<div class="sendbar"><span class="muted" style="font-weight:600">Send to</span>
    <button class="toggle-chip ${draft.toLocal ? 'on' : ''}" data-action="toggleDest" data-dest="toLocal"><span class="box">${draft.toLocal ? icon('check') : ''}</span>${icon('board', 'sm')}My task tracker</button>
    <button class="toggle-chip ${draft.toJira ? 'on' : ''}" data-action="toggleDest" data-dest="toJira"><span class="box">${draft.toJira ? icon('check') : ''}</span>${icon('jira', 'sm')}Jira${jiraOk ? '' : '<span class="note">set up in Settings</span>'}</button>
    <span class="spacer"></span>
    <button class="btn primary lg" data-action="send" id="sendBtn" ${n && !draft.sending ? '' : 'disabled'}>
      ${draft.sending ? '<span class="spinner" style="width:16px;height:16px;border-width:2px"></span>Sending…' : `Send ${n} task${n === 1 ? '' : 's'}${icon('right', 'sm')}`}</button></div>`;
}

async function extract() {
  if (draft.busy) return;
  if (draft.transcript.trim().length < 20) { toast('Paste or open a meeting transcript first.', 'info'); return; }
  draft.busy = true; draft.result = null; draft.tasks = [];
  renderCapture();
  try {
    const r = await call('extract', { transcript: draft.transcript, date: draft.date });
    draft.result = r;
    if (!draft.title) draft.title = r.meetingTitle;
    draft.tasks = r.tasks.map((t) => ({
      include: true, title: t.title, owner: t.owner, due: t.dueDate, priority: t.priority,
      description: t.description, evidence: t.evidence,
    }));
  } catch (e) {
    if (!e.cancelled) toast(e.message, 'err', 10000);
  } finally {
    draft.busy = false;
    if (page === 'capture') renderCapture();
  }
}

async function send() {
  const chosen = draft.tasks.map((t, i) => ({ t, i })).filter((x) => x.t.include);
  if (!chosen.length) return;
  if (!draft.toLocal && !draft.toJira) { toast('Choose where to send the tasks.', 'info'); return; }
  if (chosen.some((x) => !x.t.title.trim())) { toast('Every task needs a title.', 'info'); return; }
  draft.sending = true; renderCapture();
  try {
    const r = await call('send', {
      meetingTitle: draft.title, date: draft.date, toLocal: draft.toLocal, toJira: draft.toJira,
      tasks: chosen.map(({ t }) => ({ title: t.title, owner: t.owner, due: t.due, priority: t.priority, description: t.description })),
    });
    const sentIdx = new Set(r.sent.map((k) => chosen[k].i));
    draft.tasks = draft.tasks.filter((_, i) => !sentIdx.has(i));
    r.notes.forEach((n) => toast(n, 'err', 10000));
    if (!draft.tasks.length) {
      draft.done = { count: r.sent.length, where: r.where, jira: r.jiraCreated };
      if (draft.recId) { call('recMarkSent', { id: draft.recId }).catch(() => {}); draft.recId = null; }
    } else {
      toast(`${r.sent.length} task(s) sent to ${r.where}.`);
    }
  } catch (e) {
    toast(e.message, 'err');
  } finally {
    draft.sending = false;
    if (page === 'capture') renderCapture();
  }
}

/* ───────────────────────── Tasks board ───────────────────────── */
function renderTasks() {
  const others = owners();
  $('#page').innerHTML = `<header class="page-head"><div><h1>Tasks</h1><p id="tasksSub"></p></div>
      <button class="btn primary" data-action="newTask">${icon('plus')}New task</button></header>
    <div class="toolbar">
      <label class="search">${icon('search')}<input class="input" data-ui="search" placeholder="Search tasks" value="${esc(ui.search)}"></label>
      <div class="seg" id="ownerSeg">${['Everyone', 'Me', 'Unassigned'].map((o) =>
        `<button class="${ui.owner === o ? 'on' : ''}" data-action="ownerFilter" data-v="${o}">${o}</button>`).join('')}</div>
      <select class="input" style="width:auto" data-ui="ownerSelect">
        <option value="">Person…</option>${others.map((o) => `<option ${ui.owner === o ? 'selected' : ''}>${esc(o)}</option>`).join('')}
      </select>
    </div>
    <div class="board" id="board"></div>`;
  renderBoard();
}

function filteredTasks() {
  const q = ui.search.trim().toLowerCase();
  return S.tasks.filter((t) => {
    if (ui.owner === 'Me' && !isMe(t.owner)) return false;
    if (ui.owner === 'Unassigned' && t.owner) return false;
    if (!['Everyone', 'Me', 'Unassigned'].includes(ui.owner) && t.owner.toLowerCase() !== ui.owner.toLowerCase()) return false;
    if (q && !`${t.title} ${t.description} ${t.owner} ${t.source} ${t.jiraKey || ''}`.toLowerCase().includes(q)) return false;
    return true;
  });
}

function renderBoard() {
  const board = $('#board');
  if (!board) return;
  const open = S.tasks.filter((t) => t.status !== 'Done');
  const overdue = open.filter((t) => dueInfo(t)?.overdue).length;
  $('#tasksSub').innerHTML = `${open.length} open${overdue ? ` · <span style="color:var(--red);font-weight:600">${overdue} overdue</span>` : ''} · drag cards between columns`;
  const prioRank = { High: 0, Medium: 1, Low: 2 };
  const tasks = filteredTasks();
  if (!S.tasks.length) {
    board.outerHTML = `<div id="board" class="card empty">${icon('inbox')}<h3>No tasks yet</h3>
      <p>Extract tasks from a meeting, or add one yourself.</p>
      <div class="row gap" style="justify-content:center;margin-top:14px">
      <button class="btn" data-action="newTask">${icon('plus')}New task</button>
      <button class="btn primary" data-action="nav" data-page="capture">${icon('sparkles')}New meeting</button></div></div>`;
    return;
  }
  if (board.classList.contains('empty')) { board.className = 'board'; }
  const cols = [
    ['ToDo', 'To do', '#8a93a6'],
    ['InProgress', 'In progress', '#5b5bf0'],
    ['Done', 'Done', '#16a34a'],
  ];
  board.innerHTML = cols.map(([status, label, color]) => {
    let list = tasks.filter((t) => t.status === status);
    if (status === 'Done') list.sort((a, b) => new Date(b.completedAt || 0) - new Date(a.completedAt || 0));
    else list.sort((a, b) => (isRunning(b) - isRunning(a)) || ((a.due || '9999') < (b.due || '9999') ? -1 : (a.due || '9999') > (b.due || '9999') ? 1 : 0)
      || prioRank[a.priority] - prioRank[b.priority]);
    const total = list.length;
    if (status === 'Done' && !ui.showAllDone) list = list.slice(0, 8);
    return `<section class="column" data-status="${status}">
      <div class="column-head"><span class="dot" style="background:${color}"></span>${label}<span class="n">${total}</span>
        ${status === 'ToDo' ? `<button class="icon-btn" data-action="newTask" title="Add task">${icon('plus', 'sm')}</button>` : ''}</div>
      <div class="cards">${list.map(taskCard).join('') || `<div class="muted small" style="text-align:center;padding:18px 0">Nothing here</div>`}</div>
      ${status === 'Done' && total > 8 ? `<button class="btn ghost sm more" data-action="toggleDone">${ui.showAllDone ? 'Show fewer' : `Show all ${total}`}</button>` : ''}
    </section>`;
  }).join('');
}

function taskCard(t) {
  const run = isRunning(t);
  const due = dueInfo(t);
  const done = t.status === 'Done';
  return `<article class="task-card ${run ? 'running' : ''} ${done ? 'done' : ''}" draggable="true" data-action="editTask" data-id="${t.id}">
    <div class="tc-top">
      <span class="pill ${t.priority}">${t.priority}</span>
      ${t.jiraKey ? `<span class="pill jira" data-action="openUrl" data-url="${esc(t.jiraUrl || '')}" title="Open in Jira">${esc(t.jiraKey)}</span>` : ''}
      <span class="actions">
        ${done ? '' : run
          ? `<button class="icon-btn stop" data-action="stopTimer" title="Stop timer">${icon('stop', 'sm')}</button>`
          : `<button class="icon-btn play" data-action="startTimer" data-id="${t.id}" title="Start timer">${icon('play', 'sm')}</button>`}
        <button class="icon-btn complete" data-action="toggleDoneTask" data-id="${t.id}" title="${done ? 'Reopen' : 'Mark done'}">${icon(done ? 'left' : 'check', 'sm')}</button>
      </span>
    </div>
    <h3>${esc(t.title)}</h3>
    ${t.description ? `<p>${esc(t.description)}</p>` : ''}
    <div class="tc-foot">
      ${avatar(t.owner)}<span class="owner">${esc(t.owner || 'Unassigned')}</span><span class="spacer"></span>
      ${due ? `<span class="pill ${due.cls}">${icon('calendar', 'sm')}${due.label}</span>` : ''}
      ${run ? `<span class="pill live" data-live-task="${t.id}">${icon('clock', 'sm')}${fmtDur(taskTime(t))}</span>`
            : taskTime(t) > 0 ? `<span class="time">${icon('clock', 'sm')}${fmtDur(taskTime(t))}</span>` : ''}
    </div></article>`;
}

/* ───────────────────────── Task modal ───────────────────────── */
function openTaskModal(id, presetDue = '') {
  const t = id ? S.tasks.find((x) => x.id === id) : null;
  const m = {
    id: t?.id ?? null, title: t?.title ?? '', description: t?.description ?? '', owner: t?.owner ?? (S.settings.myName || ''),
    due: t?.due ?? presetDue, priority: t?.priority ?? 'Medium', status: t?.status ?? 'ToDo',
  };
  const tracked = t ? taskTime(t) : 0;
  const render = () => {
    $('#modalRoot').innerHTML = `<div class="backdrop" data-action="closeModalBackdrop"><div class="modal" role="dialog">
      <div class="modal-head"><h2>${t ? 'Edit task' : 'New task'}</h2><button class="icon-btn" data-action="closeModal">${icon('x')}</button></div>
      <div class="modal-body">
        <label class="field"><span>Title</span><input id="mTitle" value="${esc(m.title)}" placeholder="What needs to happen?"></label>
        <label class="field"><span>Details</span><textarea id="mDesc" rows="3" placeholder="Context, links, notes">${esc(m.description)}</textarea></label>
        <div class="grid-2">
          <label class="field"><span>Owner</span><input id="mOwner" list="owners" value="${esc(m.owner)}" placeholder="Unassigned"></label>
          <label class="field"><span>Due date</span><input id="mDue" type="date" value="${esc(m.due)}"></label>
        </div>
        <div class="grid-2">
          <div class="field"><span>Priority</span><div class="seg prio">${['High', 'Medium', 'Low'].map((p) =>
            `<button class="${m.priority === p ? 'on' : ''}" data-action="mPrio" data-v="${p}">${p}</button>`).join('')}</div></div>
          <div class="field"><span>Status</span><div class="seg">${[['ToDo', 'To do'], ['InProgress', 'In progress'], ['Done', 'Done']].map(([v, l]) =>
            `<button class="${m.status === v ? 'on' : ''}" data-action="mStatus" data-v="${v}">${l}</button>`).join('')}</div></div>
        </div>
        ${t ? `<div class="modal-info"><span>${icon('clock', 'sm')}${fmtDur(tracked)} tracked in ${t.sessions.length} session${t.sessions.length === 1 ? '' : 's'}</span>
          <span>${icon('meeting', 'sm')}${esc(t.source)}</span>
          <span>${icon('calendar', 'sm')}Created ${new Date(t.createdAt).toLocaleDateString()}</span></div>` : ''}
      </div>
      <div class="modal-foot">
        ${t ? `<button class="btn danger" data-action="deleteTask" data-id="${t.id}">${icon('trash', 'sm')}Delete</button>
          ${t.jiraKey ? `<button class="btn ghost" data-action="openUrl" data-url="${esc(t.jiraUrl || '')}">${icon('external', 'sm')}${esc(t.jiraKey)}</button>`
                      : `<button class="btn ghost" data-action="taskToJira" data-id="${t.id}">${icon('jira', 'sm')}Send to Jira</button>`}` : ''}
        <span class="spacer"></span>
        <button class="btn" data-action="closeModal">Cancel</button>
        <button class="btn primary" data-action="saveTask">${t ? 'Save changes' : 'Add task'}</button>
      </div></div></div>`;
    $('#mTitle').focus();
  };
  const capture = () => {
    m.title = $('#mTitle').value; m.description = $('#mDesc').value; m.owner = $('#mOwner').value; m.due = $('#mDue').value;
  };
  modal = { m, render, capture };
  render();
}
let modal = null;
function closeModal() { $('#modalRoot').innerHTML = ''; modal = null; }

function confirmBox(text, okLabel = 'Delete') {
  return new Promise((resolve) => {
    const root = document.createElement('div');
    root.innerHTML = `<div class="backdrop"><div class="modal small"><div class="modal-body" style="padding-top:22px">
      <h2 style="font-size:17px">Are you sure?</h2><p class="muted" style="margin:0">${esc(text)}</p></div>
      <div class="modal-foot"><span class="spacer"></span><button class="btn" data-r="0">Cancel</button>
      <button class="btn primary" style="background:var(--red);border-color:var(--red)" data-r="1">${esc(okLabel)}</button></div></div></div>`;
    document.body.appendChild(root);
    root.addEventListener('click', (e) => {
      const b = e.target.closest('[data-r]');
      if (b) { root.remove(); resolve(b.dataset.r === '1'); }
    });
  });
}

/* ───────────────────────── Calendar ───────────────────────── */
// For each day: tasks due that day (split by their current status), tasks completed and created that day, time tracked.
function calendarIndex() {
  const idx = {};
  const day = (k) => (idx[k] ??= { due: [], completed: [], created: [] });
  for (const t of S.tasks) {
    if (t.due) day(t.due).due.push(t);
    if (t.completedAt) day(isoDate(new Date(t.completedAt))).completed.push(t);
    day(isoDate(new Date(t.createdAt))).created.push(t);
  }
  return idx;
}
const dayTime = (iso) => { const s = parseDate(iso).getTime(); return S.tasks.reduce((a, t) => a + taskTime(t, s, s + DAY), 0); };

function renderCalendar() {
  const first = parseDate(ui.calMonth);
  const y = first.getFullYear(), mo = first.getMonth();
  const monthStart = first.getTime(), monthEnd = new Date(y, mo + 1, 1).getTime();
  const gridStart = new Date(y, mo, 1 - ((first.getDay() + 6) % 7)); // weeks start on Monday
  const weeks = Math.ceil((((first.getDay() + 6) % 7) + new Date(y, mo + 1, 0).getDate()) / 7);
  const idx = calendarIndex();
  const today = todayISO();
  const inMonth = (iso) => iso && parseDate(iso).getTime() >= monthStart && parseDate(iso).getTime() < monthEnd;

  // Month summary
  const dueInMonth = S.tasks.filter((t) => inMonth(t.due));
  const completedInMonth = S.tasks.filter((t) => t.completedAt && inMonth(isoDate(new Date(t.completedAt)))).length;
  const inProgress = S.tasks.filter((t) => t.status === 'InProgress').length;
  const overdue = S.tasks.filter((t) => dueInfo(t)?.overdue).length;
  const monthTime = S.tasks.reduce((a, t) => a + taskTime(t, monthStart, monthEnd), 0);

  let cells = '';
  for (let i = 0; i < weeks * 7; i++) {
    const d = new Date(gridStart.getFullYear(), gridStart.getMonth(), gridStart.getDate() + i);
    const iso = isoDate(d);
    const info = idx[iso] || { due: [], completed: [], created: [] };
    const todo = info.due.filter((t) => t.status === 'ToDo').length;
    const prog = info.due.filter((t) => t.status === 'InProgress').length;
    const done = info.due.filter((t) => t.status === 'Done').length;
    const late = iso < today && todo + prog > 0;
    const ms = dayTime(iso);
    cells += `<button class="cal-day ${d.getMonth() !== mo ? 'other' : ''} ${iso === today ? 'today' : ''} ${iso === ui.calSel ? 'sel' : ''} ${late ? 'late' : ''}"
        data-action="calPick" data-d="${iso}">
      <div class="cal-top"><span class="num">${d.getDate()}</span>${ms ? `<span class="cal-time">${icon('clock', 'sm')}${fmtDur(ms)}</span>` : ''}</div>
      <div class="cal-chips">
        ${todo ? `<span class="cc todo ${late ? 'late' : ''}">${todo} to do</span>` : ''}
        ${prog ? `<span class="cc prog ${late ? 'late' : ''}">${prog} in progress</span>` : ''}
        ${done ? `<span class="cc done">${done} done</span>` : ''}
        ${info.completed.length ? `<span class="cc comp">${icon('check', 'sm')}${info.completed.length} finished</span>` : ''}
        ${info.created.length ? `<span class="cc new">+${info.created.length} new</span>` : ''}
      </div></button>`;
  }

  $('#page').innerHTML = `<header class="page-head"><div><h1>Calendar</h1><p>Deadlines, progress and finished work, day by day.</p></div>
    <div class="row gap">
      <div class="date-nav"><button class="icon-btn" data-action="calShift" data-v="-1">${icon('left')}</button>
        <span class="label">${first.toLocaleDateString(undefined, { month: 'long', year: 'numeric' })}</span>
        <button class="icon-btn" data-action="calShift" data-v="1">${icon('right')}</button></div>
      <button class="btn sm" data-action="calToday">Today</button>
    </div></header>
    <div class="stats">
      ${stat('calendar', 'Due this month', dueInMonth.length)}
      ${stat('checkCircle', 'Completed this month', completedInMonth)}
      ${stat('play', 'In progress now', inProgress)}
      ${stat('alert', 'Overdue now', overdue ? `<span style="color:var(--red)">${overdue}</span>` : 0)}
      ${stat('clock', 'Time this month', fmtDur(monthTime))}
    </div>
    <div class="cal-layout">
      <section class="card cal-card">
        <div class="cal-legend">
          <span><i class="legend-sw todo"></i>To do</span><span><i class="legend-sw prog"></i>In progress</span><span><i class="legend-sw done"></i>Done</span>
          <span class="muted">(tasks due that day)</span><span><i class="legend-sw comp"></i>Finished that day</span><span><i class="legend-sw new"></i>Created</span>
          <span><i class="legend-sw late"></i>Overdue</span>
        </div>
        <div class="cal-grid cal-head">${['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'].map((w) => `<div>${w}</div>`).join('')}</div>
        <div class="cal-grid">${cells}</div>
      </section>
      <aside class="card cal-side">${dayPanel(ui.calSel, idx)}</aside>
    </div>`;
}

function dayPanel(iso, idx) {
  const d = parseDate(iso);
  const info = idx[iso] || { due: [], completed: [], created: [] };
  const s = d.getTime();
  const timed = S.tasks.map((t) => ({ t, ms: taskTime(t, s, s + DAY) })).filter((x) => x.ms > 0).sort((a, b) => b.ms - a.ms);
  const statusDot = { ToDo: '#8a93a6', InProgress: '#5b5bf0', Done: '#16a34a' };
  const row = (t) => `<div class="mini-task" data-action="editTask" data-id="${t.id}">
      <span class="sdot" style="background:${statusDot[t.status]}" title="${t.status}"></span>
      <span class="mt-title ${t.status === 'Done' ? 'struck' : ''}">${esc(t.title)}</span>
      ${avatar(t.owner)}<span class="pill ${t.priority}">${t.priority[0]}</span></div>`;
  const section = (title, list, emptyText) => `<div class="side-sec"><div class="side-h">${title}<span>${list.length}</span></div>
      ${list.length ? list.map(row).join('') : `<div class="muted small">${emptyText}</div>`}</div>`;
  const total = timed.reduce((a, x) => a + x.ms, 0);
  return `<div class="side-date">${d.toLocaleDateString(undefined, { weekday: 'long' })}
      <b>${d.toLocaleDateString(undefined, { month: 'long', day: 'numeric', year: 'numeric' })}</b></div>
    <div class="side-stats">
      <div><b>${info.due.filter((t) => t.status !== 'Done').length}</b>open due</div>
      <div><b>${info.completed.length}</b>completed</div>
      <div><b>${fmtDur(total)}</b>tracked</div>
    </div>
    ${section('Due this day', info.due, 'Nothing due.')}
    ${section('Finished this day', info.completed, 'Nothing finished.')}
    ${section('Created this day', info.created, 'No new tasks.')}
    ${timed.length ? `<div class="side-sec"><div class="side-h">Time tracked<span>${fmtDur(total)}</span></div>
      ${timed.map((x) => `<div class="mini-time"><span>${esc(x.t.title)}</span><b>${fmtDur(x.ms)}</b></div>`).join('')}</div>` : ''}
    <button class="btn primary" style="width:100%;margin-top:6px" data-action="newTaskOn" data-d="${iso}">${icon('plus', 'sm')}Add task due this day</button>`;
}

/* ───────────────────────── Activity ───────────────────────── */
function activityRange() {
  const d = parseDate(ui.anchor);
  if (ui.range === 'day') return [d.getTime(), d.getTime() + DAY];
  const monday = new Date(d.getTime() - ((d.getDay() + 6) % 7) * DAY);
  return [monday.getTime(), monday.getTime() + 7 * DAY];
}

const KIND_ICON = { Created: 'plus', Completed: 'check', Timer: 'clock', Jira: 'jira', Meeting: 'meeting', Deleted: 'trash', Edited: 'edit', Status: 'right' };

function renderActivity() {
  const [from, to] = activityRange();
  const perTask = S.tasks.map((t) => ({ t, ms: taskTime(t, from, to) })).filter((x) => x.ms > 0).sort((a, b) => b.ms - a.ms);
  const total = perTask.reduce((a, x) => a + x.ms, 0);
  const entries = S.activity.filter((e) => { const at = new Date(e.at).getTime(); return at >= from && at < to; }).reverse();
  const count = (k) => entries.filter((e) => e.kind === k).length;
  const open = S.tasks.filter((t) => t.status !== 'Done').length;
  const overdue = S.tasks.filter((t) => dueInfo(t)?.overdue).length;
  const d0 = new Date(from);
  const label = ui.range === 'day'
    ? (isoDate(d0) === todayISO() ? 'Today' : d0.toLocaleDateString(undefined, { weekday: 'long', month: 'long', day: 'numeric' }))
    : `${d0.toLocaleDateString(undefined, { month: 'short', day: 'numeric' })} – ${new Date(to - DAY).toLocaleDateString(undefined, { month: 'short', day: 'numeric' })}`;
  const max = perTask[0]?.ms || 1;

  let week = '';
  if (ui.range === 'week') {
    const days = [...Array(7)].map((_, i) => {
      const s = from + i * DAY;
      return { s, ms: S.tasks.reduce((a, t) => a + taskTime(t, s, s + DAY), 0) };
    });
    const dmax = Math.max(...days.map((x) => x.ms), 1);
    week = `<section class="card" style="margin-bottom:16px"><div class="card-title">${icon('activity')}Time per day</div>
      <div class="week-chart">${days.map((x) => `<div class="col ${isoDate(new Date(x.s)) === todayISO() ? 'today' : ''}">
        <span class="v">${x.ms ? fmtDur(x.ms) : ''}</span><div class="b" style="height:${Math.round((x.ms / dmax) * 120)}px"></div>
        <span class="d">${new Date(x.s).toLocaleDateString(undefined, { weekday: 'short' })}</span></div>`).join('')}</div></section>`;
  }

  $('#page').innerHTML = `<header class="page-head"><div><h1>Activity</h1><p>Where your time went and everything that happened.</p></div>
    <div class="row gap">
      <div class="seg">${['day', 'week'].map((r) => `<button class="${ui.range === r ? 'on' : ''}" data-action="range" data-v="${r}">${r === 'day' ? 'Day' : 'Week'}</button>`).join('')}</div>
      <div class="date-nav"><button class="icon-btn" data-action="shift" data-v="-1">${icon('left')}</button>
        <span class="label">${esc(label)}</span><button class="icon-btn" data-action="shift" data-v="1">${icon('right')}</button></div>
      <button class="btn sm" data-action="today">Today</button>
      <button class="btn sm" data-action="exportCsv">${icon('download', 'sm')}Export</button>
    </div></header>
    <div class="stats">
      ${stat('clock', 'Time tracked', fmtDur(total))}
      ${stat('checkCircle', 'Completed', count('Completed'))}
      ${stat('plus', 'Tasks created', count('Created'))}
      ${stat('meeting', 'Meetings', count('Meeting'))}
      ${stat('inbox', 'Open now', `${open}${overdue ? `<small>${overdue} overdue</small>` : ''}`)}
    </div>
    ${week}
    <div class="split">
      <section class="card"><div class="card-title">${icon('clock')}Time by task<span class="sub">${fmtDur(total)}</span></div>
        ${perTask.length ? `<div class="bars">${perTask.map((x) => `<div class="bar-row"><div class="bar-label"><span title="${esc(x.t.title)}">${esc(x.t.title)}</span><span>${fmtDur(x.ms)}</span></div>
          <div class="bar"><i style="width:${Math.max(3, Math.round((x.ms / max) * 100))}%"></i></div></div>`).join('')}</div>`
          : `<div class="empty" style="padding:24px">${icon('clock')}<p>No time tracked ${ui.range === 'day' ? 'on this day' : 'this week'}.</p></div>`}
      </section>
      <section class="card"><div class="card-title">${icon('activity')}Timeline<span class="sub">${entries.length} event${entries.length === 1 ? '' : 's'}</span></div>
        ${entries.length ? `<div class="timeline">${entries.slice(0, 300).map((e) => `<div class="tl-item">
          <div class="tl-icon k-${esc(e.kind)}">${icon(KIND_ICON[e.kind] || 'info')}</div>
          <div class="tl-body"><div class="msg">${esc(e.message)}</div>
          <div class="when">${new Date(e.at).toLocaleString(undefined, ui.range === 'day' ? { hour: '2-digit', minute: '2-digit' } : { weekday: 'short', hour: '2-digit', minute: '2-digit' })} · ${esc(e.kind)}</div></div></div>`).join('')}</div>`
          : `<div class="empty" style="padding:24px">${icon('activity')}<p>Nothing happened ${ui.range === 'day' ? 'on this day' : 'this week'}.</p></div>`}
      </section>
    </div>`;
}
const stat = (ic, label, value) => `<div class="card stat"><div class="label">${icon(ic)}${label}</div><div class="value">${value}</div></div>`;

async function exportCsv() {
  const [from, to] = activityRange();
  const q = (s) => `"${String(s).replace(/"/g, '""')}"`;
  const lines = ['When,Type,What'];
  S.activity.filter((e) => { const at = new Date(e.at).getTime(); return at >= from && at < to; })
    .forEach((e) => { const d = new Date(e.at); lines.push(`${isoDate(d)} ${d.toTimeString().slice(0, 8)},${q(e.kind)},${q(e.message)}`); });
  lines.push('', 'Task,Owner,Status,Minutes');
  S.tasks.map((t) => ({ t, ms: taskTime(t, from, to) })).filter((x) => x.ms > 0)
    .forEach(({ t, ms }) => lines.push(`${q(t.title)},${q(t.owner)},${q(t.status)},${Math.round(ms / 60000)}`));
  try {
    const path = await call('saveCsv', { fileName: `activity-${isoDate(new Date(from))}.csv`, content: lines.join('\r\n') });
    if (path) toast(`Saved ${path}`);
  } catch (e) { toast(e.message, 'err'); }
}

/* ───────────────────────── Settings ───────────────────────── */
const settingsForm = { engine: null };
function renderSettings() {
  const s = S.settings;
  settingsForm.engine = s.aiEngine;
  const theme = localStorage.getItem('theme') || 'system';
  $('#page').innerHTML = `<header class="page-head"><div><h1>Settings</h1><p>Your profile, the AI engine and Jira.</p></div></header>
  <div class="settings">
    <section class="card"><div class="card-title">${icon('user')}Profile</div>
      <div class="fields">
        <label class="field"><span>Your name</span><input class="input" id="sName" value="${esc(s.myName)}">
          <span class="hint">As people say it in meetings. Used for the "Me" filter on Tasks.</span></label>
        <div class="field"><span>Appearance</span><div class="seg">${[['system', 'System'], ['light', 'Light'], ['dark', 'Dark']].map(([v, l]) =>
          `<button class="${theme === v ? 'on' : ''}" data-action="theme" data-v="${v}">${l}</button>`).join('')}</div></div>
      </div></section>

    <section class="card"><div class="card-title">${icon('cpu')}AI engine <span class="sub">Any AI installed on this PC, or any API key</span></div>
      <div class="fields">
        <div class="engine-group"><span>Choose automatically</span></div>
        <div class="choice engines" id="engineChoice">${engineButton('Auto', 'Auto', 'The first AI that is ready, in the order below')}</div>
        <div class="engine-group"><span>Installed on this PC</span><span class="muted small">Uses your existing sign-in. No API key.</span></div>
        <div class="choice engines">${[
          ['ClaudeCode', 'Claude Code', 'Anthropic'], ['CodexCli', 'Codex CLI', 'OpenAI / ChatGPT'],
          ['GeminiCli', 'Gemini CLI', 'Google'], ['Ollama', 'Ollama', 'Local models: Llama, Qwen, Mistral…'],
        ].map(([v, b, d]) => engineButton(v, b, d)).join('')}</div>
        <div class="engine-group"><span>With an API key</span><span class="muted small">Keys are encrypted for your Windows account.</span></div>
        <div class="choice engines">${[
          ['ClaudeApi', 'Claude API', 'Anthropic'], ['OpenAiApi', 'OpenAI API', 'GPT models'],
          ['GeminiApi', 'Gemini API', 'Google AI Studio'], ['OpenAiCompatible', 'OpenAI-compatible', 'LM Studio, OpenRouter, Groq, Mistral…'],
        ].map(([v, b, d]) => engineButton(v, b, d)).join('')}</div>
        <div id="engineStatus"></div>

        <div class="engine-cfg" data-for="ClaudeCode">${pathField('sCcPath', 'Claude Code location', s.claudeCodePath, 'claude')}</div>
        <div class="engine-cfg" data-for="CodexCli">${pathField('sCodexPath', 'Codex CLI location', s.codexPath, 'codex')}
          <span class="hint">Install with <code>npm i -g @openai/codex</code>, then run <code>codex login</code> once.</span></div>
        <div class="engine-cfg" data-for="GeminiCli">${pathField('sGeminiCliPath', 'Gemini CLI location', s.geminiCliPath, 'gemini')}
          <span class="hint">Install with <code>npm i -g @google/gemini-cli</code>, then run <code>gemini</code> once to sign in.</span></div>
        <div class="engine-cfg grid-2" data-for="Ollama">
          <label class="field"><span>Ollama address</span><input class="input" id="sOllamaUrl" value="${esc(s.ollamaUrl)}" placeholder="http://localhost:11434"></label>
          <label class="field"><span>Model</span><input class="input" id="sOllamaModel" value="${esc(s.ollamaModel)}" placeholder="First installed model, e.g. llama3.2">
            <span class="hint">Runs fully offline. Get a model with <code>ollama pull llama3.2</code>.</span></label></div>
        <div class="engine-cfg grid-2" data-for="ClaudeApi">${keyField('sAnthropicKey', 'Claude API key', s.hasAnthropicKey, 'anthropic', 'Optional with ant auth login or ANTHROPIC_API_KEY')}
          ${modelField('sAnthropicModel', s.anthropicModel, 'claude-opus-5-5')}</div>
        <div class="engine-cfg grid-2" data-for="OpenAiApi">${keyField('sOpenAiKey', 'OpenAI API key', s.hasOpenAiKey, 'openAi', 'sk-… or set OPENAI_API_KEY')}
          ${modelField('sOpenAiModel', s.openAiModel, 'gpt-5-mini')}</div>
        <div class="engine-cfg grid-2" data-for="GeminiApi">${keyField('sGeminiKey', 'Gemini API key', s.hasGeminiKey, 'gemini', 'From Google AI Studio, or set GEMINI_API_KEY')}
          ${modelField('sGeminiModel', s.geminiModel, 'gemini-2.5-flash')}</div>
        <div class="engine-cfg" data-for="OpenAiCompatible">
          <label class="field"><span>Server URL</span><input class="input" id="sCompatUrl" value="${esc(s.compatBaseUrl)}" placeholder="http://localhost:1234/v1">
            <span class="hint">LM Studio <code>http://localhost:1234/v1</code> · OpenRouter <code>https://openrouter.ai/api/v1</code> · Groq <code>https://api.groq.com/openai/v1</code> · Mistral <code>https://api.mistral.ai/v1</code> · DeepSeek <code>https://api.deepseek.com/v1</code></span></label>
          <div class="grid-2">${keyField('sCompatKey', 'API key', s.hasCompatKey, 'compat', 'Leave empty for local servers')}
            ${modelField('sCompatModel', s.compatModel, 'Model name on that server')}</div></div>
      </div></section>

    <section class="card"><div class="card-title">${icon('mic')}Recording &amp; background</div>
      <div class="fields">
        ${sw('sDetect', s.detectMeetings, 'Detect meetings', 'When Teams, Zoom, Slack, Webex or a browser starts using your microphone, offer to record.')}
        ${sw('sAutoRecord', s.autoRecord, 'Record automatically', 'Start recording without asking when a meeting is detected. Make sure everyone knows they are being recorded.')}
        ${sw('sAutoStop', s.autoStop, 'Stop when the meeting ends', 'Stop recording when the meeting app releases the microphone.')}
        ${sw('sAutoExtract', s.autoExtract, 'Find tasks automatically', 'Send the transcript to the AI as soon as it is ready. You still review the tasks before anything is sent.')}
        ${sw('sKeepAudio', s.keepAudio, 'Keep audio files', 'Otherwise the audio is deleted once the transcript is ready, and only the text is kept.')}
        ${sw('sBackground', s.runInBackground, 'Keep running in the background', 'Closing the window keeps Meeting Tasks in the system tray so it can catch meetings.')}
        ${sw('sStartup', s.startWithWindows, 'Start with Windows', 'Starts quietly in the tray when you sign in.')}
        <div class="grid-2">
          <label class="field"><span>Speech model</span><select class="input" id="sModel">${[
            ['base', 'Base: fast (142 MB)'], ['small', 'Small: more accurate (466 MB)'],
            ['medium', 'Medium: best for accents (1.5 GB)'], ['turbo', 'Turbo: large-v3-turbo (1.6 GB, fast PC)'],
          ].map(([v, l]) => `<option value="${v}" ${s.whisperModel === v ? 'selected' : ''}>${l}${S.whisperModels.find((m) => m.name === v)?.downloaded ? ' ✓' : ''}</option>`).join('')}</select>
            <span class="hint">Downloaded once, then everything runs offline. ✓ = already downloaded.</span></label>
          <label class="field"><span>Meeting language</span><select class="input" id="sLang">${[
            ['auto', 'Detect automatically'], ['en', 'English'], ['ur', 'Urdu'], ['hi', 'Hindi'], ['ar', 'Arabic'], ['es', 'Spanish'],
            ['fr', 'French'], ['de', 'German'], ['pt', 'Portuguese'], ['tr', 'Turkish'], ['zh', 'Chinese'], ['ja', 'Japanese'],
          ].map(([v, l]) => `<option value="${v}" ${s.transcriptLanguage === v ? 'selected' : ''}>${l}</option>`).join('')}</select></label>
        </div>
      </div></section>

    <section class="card"><div class="card-title">${icon('jira')}Jira <span class="sub">Optional. Skip it if you don't use Jira</span></div>
      <div class="fields">
        <label class="field"><span>Site URL</span><input class="input" id="sJiraUrl" value="${esc(s.jiraBaseUrl)}" placeholder="https://your-team.atlassian.net"></label>
        <div class="grid-2">
          <label class="field"><span>Account email</span><input class="input" id="sJiraEmail" value="${esc(s.jiraEmail)}"></label>
          <label class="field"><span>API token</span><input class="input" id="sJiraToken" type="password" placeholder="${s.hasJiraToken ? '•••••••• saved. Type to replace' : 'Paste your token'}">
            <span class="hint"><a class="link" data-action="openUrl" data-url="https://id.atlassian.com/manage-profile/security/api-tokens">Create an API token</a></span></label>
        </div>
        <div class="grid-2">
          <label class="field"><span>Project key</span><input class="input" id="sJiraProject" value="${esc(s.jiraProjectKey)}" placeholder="e.g. PROJ"></label>
          <label class="field"><span>Issue type</span><input class="input" id="sJiraType" value="${esc(s.jiraIssueType)}" placeholder="Task"></label>
        </div>
        <div><button class="btn" data-action="testJira">${icon('link', 'sm')}Test connection</button></div>
      </div></section>

    <section class="card"><div class="card-title">${icon('board')}Default destination for meeting tasks</div>
      <div class="row gap">
        <label class="row gap"><input type="checkbox" id="sDefLocal" ${s.sendToLocalByDefault ? 'checked' : ''}>My task tracker</label>
        <label class="row gap" style="margin-left:18px"><input type="checkbox" id="sDefJira" ${s.sendToJiraByDefault ? 'checked' : ''}>Jira</label>
      </div>
      <p class="muted small" style="margin:10px 0 0">You can still change this for each meeting. Tick both to keep a local copy of every Jira issue.</p>
      <p class="small" style="margin:14px 0 0"><a class="link" data-action="openDataFolder">${icon('folder', 'sm')} Open data folder</a></p>
    </section>
    <div class="savebar"><button class="btn primary" data-action="saveSettings">${icon('check', 'sm')}Save settings</button></div>
  </div>`;
  engineStatus = null;
  showEngineStatus();
  detectEngines();
}

const engineButton = (v, b, d) => `<button class="${settingsForm.engine === v ? 'on' : ''}" data-action="engine" data-v="${v}">
  <b><span class="edot" data-dot="${v}"></span>${b}</b><span>${d}</span></button>`;
const pathField = (id, label, value, exe) => `<label class="field"><span>${label}</span>
  <div class="input-row"><input class="input" id="${id}" value="${esc(value)}" placeholder="Found automatically">
  <button class="btn" data-action="browseExe" data-exe="${exe}" data-target="${id}">${icon('folder', 'sm')}Browse</button></div></label>`;
const keyField = (id, label, saved, which, hint) => `<label class="field"><span>${label}</span>
  <input class="input" id="${id}" type="password" autocomplete="off" placeholder="${saved ? '•••••••• saved. Type to replace' : esc(hint)}">
  ${saved ? `<span class="hint"><a class="link" data-action="clearKey" data-which="${which}">Remove saved key</a></span>` : ''}</label>`;
const modelField = (id, value, placeholder) => `<label class="field"><span>Model</span>
  <input class="input" id="${id}" value="${esc(value)}" placeholder="${esc(placeholder)}"></label>`;

const sw = (id, on, title, hint) => `<label class="switch-row"><span class="txt"><b>${title}</b><span>${hint}</span></span>
  <input type="checkbox" class="switch" id="${id}" ${on ? 'checked' : ''}></label>`;

let engineStatus = null;
let detectSeq = 0;

/** Asks C# which engines are ready (using the unsaved form values) and updates the dots and the status line. */
async function detectEngines() {
  const seq = ++detectSeq;
  try {
    const list = await call('detectEngines', aiFormValues());
    if (seq !== detectSeq) return;
    engineStatus = list;
    showEngineStatus();
  } catch { /* the page may have changed */ }
}

function showEngineStatus() {
  $$('.engine-cfg').forEach((el) => { el.style.display = el.dataset.for === settingsForm.engine ? '' : 'none'; });
  const el = $('#engineStatus');
  if (!el) return;
  if (!engineStatus) { el.innerHTML = '<div class="status-line warn"><span class="spinner" style="width:13px;height:13px;border-width:2px"></span><span>Checking which AI is available…</span></div>'; return; }
  engineStatus.forEach((e) => { const d = $(`[data-dot="${e.id}"]`); if (d) d.className = `edot ${e.ready ? 'ok' : ''}`; });
  const autoPick = engineStatus.find((e) => e.ready);
  const autoDot = $('[data-dot="Auto"]');
  if (autoDot) autoDot.className = `edot ${autoPick ? 'ok' : ''}`;
  let cls, text;
  if (settingsForm.engine === 'Auto') {
    cls = autoPick ? 'ok' : 'err';
    text = autoPick ? `Auto will use <b>${esc(autoPick.name)}</b>: ${esc(autoPick.detail)}`
      : 'No AI is ready yet. Install one of the apps above or add an API key.';
    text += `<div class="engine-order">${engineStatus.map((e) =>
      `<span class="${e.ready ? 'ok' : ''}">${e.ready ? '✓' : '○'} ${esc(e.name)}</span>`).join('<i>›</i>')}</div>`;
  } else {
    const e = engineStatus.find((x) => x.id === settingsForm.engine);
    cls = e.ready ? 'ok' : (e.id === 'ClaudeApi' ? 'warn' : 'err');
    text = `<b>${esc(e.name)}</b>: ${e.ready && !e.local ? esc(e.detail) : e.ready ? `found <code>${esc(e.detail)}</code>` : esc(e.detail)}`;
    if (!e.ready && e.id === 'ClaudeApi') text += ' Without a key, `ant auth login` is used if you signed in with it.';
  }
  el.innerHTML = `<div class="status-line ${cls}">${icon(cls === 'ok' ? 'checkCircle' : 'alert', 'sm')}<span>${text}</span></div>`;
}

function aiFormValues() {
  const v = (id) => $(id)?.value ?? '';
  return {
    aiEngine: settingsForm.engine, claudeCodePath: v('#sCcPath'), codexPath: v('#sCodexPath'), geminiCliPath: v('#sGeminiCliPath'),
    ollamaUrl: v('#sOllamaUrl'), ollamaModel: v('#sOllamaModel'),
    anthropicKey: v('#sAnthropicKey'), anthropicModel: v('#sAnthropicModel'),
    openAiKey: v('#sOpenAiKey'), openAiModel: v('#sOpenAiModel'),
    geminiKey: v('#sGeminiKey'), geminiModel: v('#sGeminiModel'),
    compatBaseUrl: v('#sCompatUrl'), compatKey: v('#sCompatKey'), compatModel: v('#sCompatModel'),
  };
}

function readSettingsForm(extra = {}) {
  return {
    myName: $('#sName').value, ...aiFormValues(), jiraBaseUrl: $('#sJiraUrl').value, jiraEmail: $('#sJiraEmail').value,
    jiraToken: $('#sJiraToken').value, jiraProjectKey: $('#sJiraProject').value, jiraIssueType: $('#sJiraType').value,
    sendToLocalByDefault: $('#sDefLocal').checked, sendToJiraByDefault: $('#sDefJira').checked,
    detectMeetings: $('#sDetect').checked, autoRecord: $('#sAutoRecord').checked, autoStop: $('#sAutoStop').checked,
    autoExtract: $('#sAutoExtract').checked, keepAudio: $('#sKeepAudio').checked, runInBackground: $('#sBackground').checked,
    startWithWindows: $('#sStartup').checked, whisperModel: $('#sModel').value, transcriptLanguage: $('#sLang').value, ...extra,
  };
}
async function saveSettings(extra) {
  S = await call('saveSettings', readSettingsForm(extra));
  draft.toLocal = S.settings.sendToLocalByDefault;
  draft.toJira = S.settings.sendToJiraByDefault && S.settings.jiraConfigured;
  renderSidebar();
  renderSettings();
}

/* ───────────────────────── Actions ───────────────────────── */
const actions = {
  nav: (el) => go(el.dataset.page),
  newMeeting: () => { Object.assign(draft, { title: '', date: todayISO(), transcript: '', result: null, tasks: [], done: null, recId: null }); renderCapture(); },
  recStart: () => call('recStart').catch((e) => toast(e.message, 'err')),
  recStop: () => call('recStop').then(() => toast('Recording saved. Transcribing on this PC…', 'info')).catch((e) => toast(e.message, 'err')),
  recReview: (el) => loadRecording(el.dataset.id),
  recRetry: (el) => call('recRetry', { id: el.dataset.id }).catch((e) => toast(e.message, 'err')),
  recFolder: (el) => call('recOpenFolder', { id: el.dataset.id }),
  recDelete: async (el) => {
    if (!await confirmBox('The recording, its transcript and any audio will be deleted.')) return;
    call('recDelete', { id: el.dataset.id }).then(() => toast('Recording deleted.')).catch((e) => toast(e.message, 'err'));
  },
  toggleRecs: () => { ui.allRecs = !ui.allRecs; renderRecArea(); },
  openFile: async () => {
    try {
      const f = await call('openTranscript');
      if (!f) return;
      draft.transcript = f.text; draft.date = f.date;
      if (!draft.title) draft.title = f.name;
      renderCapture();
    } catch (e) { toast(e.message, 'err'); }
  },
  extract: () => extract(),
  cancelExtract: () => call('cancelExtract'),
  draftPrio: (el) => { draft.tasks[+el.dataset.i].priority = el.dataset.v; $$('button', el.parentElement).forEach((b) => b.classList.toggle('on', b === el)); },
  toggleDest: (el) => {
    const k = el.dataset.dest;
    if (k === 'toJira' && !S.settings.jiraConfigured && !draft.toJira) {
      toast('Add your Jira details in Settings first.', 'info');
      return;
    }
    draft[k] = !draft[k];
    $('.sendbar').outerHTML = sendBar();
  },
  send: () => send(),

  newTask: () => openTaskModal(null),
  editTask: (el) => openTaskModal(el.dataset.id),
  startTimer: (el) => call('startTimer', { id: el.dataset.id }).catch((e) => toast(e.message, 'err')),
  stopTimer: () => call('stopTimer').catch((e) => toast(e.message, 'err')),
  toggleDoneTask: (el) => {
    const t = S.tasks.find((x) => x.id === el.dataset.id);
    call('setStatus', { id: t.id, status: t.status === 'Done' ? 'ToDo' : 'Done' })
      .then(() => { if (t.status !== 'Done') toast(`Done: ${t.title}`); })
      .catch((e) => toast(e.message, 'err'));
  },
  ownerFilter: (el) => { ui.owner = el.dataset.v; renderTasks(); },
  toggleDone: () => { ui.showAllDone = !ui.showAllDone; renderBoard(); },
  openUrl: (el) => { if (el.dataset.url) call('openUrl', { url: el.dataset.url }); },

  closeModal: () => closeModal(),
  closeModalBackdrop: (el, ev) => { if (ev.target === el) closeModal(); },
  mPrio: (el) => { modal.capture(); modal.m.priority = el.dataset.v; modal.render(); },
  mStatus: (el) => { modal.capture(); modal.m.status = el.dataset.v; modal.render(); },
  saveTask: async () => {
    modal.capture();
    if (!modal.m.title.trim()) { toast('A task needs a title.', 'info'); $('#mTitle').focus(); return; }
    try {
      const isNew = !modal.m.id;
      await call('saveTask', { ...modal.m, id: modal.m.id || undefined });
      closeModal();
      toast(isNew ? 'Task added.' : 'Task saved.');
    } catch (e) { toast(e.message, 'err'); }
  },
  deleteTask: async (el) => {
    const t = S.tasks.find((x) => x.id === el.dataset.id);
    const ok = await confirmBox(`"${t.title}" will be deleted.${t.jiraKey ? ` The Jira issue ${t.jiraKey} stays in Jira.` : ''}`);
    if (!ok) return;
    try { await call('deleteTask', { id: t.id }); closeModal(); toast('Task deleted.'); } catch (e) { toast(e.message, 'err'); }
  },
  taskToJira: async (el) => {
    el.disabled = true;
    try {
      const r = await call('sendTaskToJira', { id: el.dataset.id });
      closeModal();
      toast(`Created ${r.key} in Jira.`);
      if (r.warning) toast(r.warning, 'info', 9000);
    } catch (e) { toast(e.message, 'err'); el.disabled = false; }
  },

  calPick: (el) => { ui.calSel = el.dataset.d; renderCalendar(); },
  calShift: (el) => {
    const d = parseDate(ui.calMonth);
    ui.calMonth = isoDate(new Date(d.getFullYear(), d.getMonth() + (+el.dataset.v), 1));
    renderCalendar();
  },
  calToday: () => { ui.calMonth = todayISO().slice(0, 8) + '01'; ui.calSel = todayISO(); renderCalendar(); },
  newTaskOn: (el) => openTaskModal(null, el.dataset.d),
  range: (el) => { ui.range = el.dataset.v; renderActivity(); },
  shift: (el) => {
    const d = parseDate(ui.anchor);
    d.setDate(d.getDate() + (+el.dataset.v) * (ui.range === 'day' ? 1 : 7));
    ui.anchor = isoDate(d); renderActivity();
  },
  today: () => { ui.anchor = todayISO(); renderActivity(); },
  exportCsv: () => exportCsv(),

  theme: (el) => { localStorage.setItem('theme', el.dataset.v); applyTheme(); renderSettings(); },
  engine: (el) => {
    settingsForm.engine = el.dataset.v;
    $$('.engines button').forEach((b) => b.classList.toggle('on', b === el));
    showEngineStatus();
  },
  browseExe: async (el) => {
    const p = await call('browseExe', { name: el.dataset.exe });
    if (p) { $(`#${el.dataset.target}`).value = p; detectEngines(); }
  },
  clearKey: async (el) => { await saveSettings({ clearKey: el.dataset.which }); toast('Saved API key removed.'); },
  saveSettings: async () => { try { await saveSettings(); toast('Settings saved.'); } catch (e) { toast(e.message, 'err'); } },
  testJira: async (el) => {
    el.disabled = true;
    try { await saveSettings(); toast(await call('testJira')); } catch (e) { toast(e.message, 'err'); }
    finally { const b = $('[data-action="testJira"]'); if (b) b.disabled = false; }
  },
  openDataFolder: () => call('openDataFolder'),
};

/* ───────────────────────── Events ───────────────────────── */
document.addEventListener('click', (ev) => {
  const el = ev.target.closest('[data-action]');
  if (!el || el.disabled) return;
  const fn = actions[el.dataset.action];
  if (fn) { ev.preventDefault(); fn(el, ev); }
});

document.addEventListener('input', (ev) => {
  const el = ev.target;
  if (el.dataset.draft) {
    draft[el.dataset.draft] = el.value;
    if (el.dataset.draft === 'transcript') {
      const words = el.value.trim() ? el.value.trim().split(/\s+/).length : 0;
      const wc = $('#wordCount');
      if (wc) wc.textContent = words ? `${words.toLocaleString()} words` : '.txt, .vtt, .srt or .md';
    }
  } else if (el.dataset.task !== undefined && el.dataset.field && el.type !== 'checkbox') {
    draft.tasks[+el.dataset.task][el.dataset.field] = el.value;
  } else if (el.dataset.ui === 'search') {
    ui.search = el.value; renderBoard();
  } else if (el.closest?.('.engine-cfg')) {
    // Re-check engine status shortly after the user stops typing a path, URL, key or model.
    clearTimeout(detectEngines.t); detectEngines.t = setTimeout(detectEngines, 500);
  }
});

document.addEventListener('change', (ev) => {
  const el = ev.target;
  if (el.dataset.field === 'include') {
    const i = +el.dataset.task;
    draft.tasks[i].include = el.checked;
    el.closest('.review').classList.toggle('off', !el.checked);
    $('.sendbar').outerHTML = sendBar();
  } else if (el.dataset.ui === 'ownerSelect') {
    ui.owner = el.value || 'Everyone'; renderTasks();
  }
});

document.addEventListener('keydown', (ev) => {
  if (ev.key === 'Escape' && modal) closeModal();
  if (ev.key === 'Enter' && ev.ctrlKey && page === 'capture') extract();
  if (ev.key === 'Enter' && modal && ev.target.tagName === 'INPUT') actions.saveTask();
});

// Drag and drop cards between board columns.
document.addEventListener('dragstart', (ev) => {
  const card = ev.target.closest?.('.task-card');
  if (!card) return;
  ev.dataTransfer.setData('text/plain', card.dataset.id);
  ev.dataTransfer.effectAllowed = 'move';
  card.classList.add('dragging');
});
document.addEventListener('dragend', (ev) => {
  ev.target.closest?.('.task-card')?.classList.remove('dragging');
  $$('.column.drop').forEach((c) => c.classList.remove('drop'));
});
document.addEventListener('dragover', (ev) => {
  const col = ev.target.closest?.('.column');
  if (!col) return;
  ev.preventDefault();
  $$('.column.drop').forEach((c) => c !== col && c.classList.remove('drop'));
  col.classList.add('drop');
});
document.addEventListener('drop', (ev) => {
  const col = ev.target.closest?.('.column');
  if (!col) return;
  ev.preventDefault();
  col.classList.remove('drop');
  const id = ev.dataTransfer.getData('text/plain');
  const t = S.tasks.find((x) => x.id === id);
  if (t && t.status !== col.dataset.status) call('setStatus', { id, status: col.dataset.status }).catch((e) => toast(e.message, 'err'));
});

// Live clocks: update only the ticking numbers, so nothing the user is typing gets re-rendered.
setInterval(() => {
  if (S?.recorder?.recording) {
    const txt = fmtClock(Date.now() - new Date(S.recorder.startedAt));
    $$('[data-live="recClock"]').forEach((el) => { el.textContent = txt; });
  }
  const t = runningTask();
  if (!t) return;
  const cur = t.sessions.find((s) => !s.end);
  const clock = $('[data-live="clock"]');
  if (clock) clock.textContent = fmtClock(Date.now() - new Date(cur.start));
  $$(`[data-live-task="${t.id}"]`).forEach((el) => { el.innerHTML = `${icon('clock', 'sm')}${fmtDur(taskTime(t))}`; });
}, 1000);

/* ───────────────────────── Start ───────────────────────── */
call('getState').then((s) => { S = s; onState(); renderPage(); });
