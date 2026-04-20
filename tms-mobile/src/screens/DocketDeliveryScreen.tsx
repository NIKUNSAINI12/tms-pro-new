import React, { useRef, useState, useEffect, useMemo } from 'react';
import { View, StyleSheet, Alert, StatusBar } from 'react-native';
import WebView from 'react-native-webview';
import { TOAST_JS } from '../utils/toastSnippet';

import { API_BASE } from '../../index';

type TabType = 'PENDING' | 'COMPLETED' | 'ALL';
type TmsStatus = { codeId: number; codeDesc: string };

// ─── Pure helper functions (outside component, no hooks) ─────────────────────

function getStatus(d: any, statuses: TmsStatus[]): string {
  // Prefer resolving from StatusId via CL_Master_General list
  const sid = d.StatusId ?? d.statusId;
  if (sid && statuses.length > 0) {
    const found = statuses.find(s => s.codeId === sid);
    if (found) { return found.codeDesc; }
  }
  // Fallback to DocketStatus string already set in DB
  return d.DocketStatus ?? d.docketStatus ?? d.Status ?? d.status ?? 'Unknown';
}

function isDelivered(d: any, statuses: TmsStatus[]): boolean {
  return d.IsDelivered === true || d.isDelivered === true || getStatus(d, statuses).toLowerCase().includes('delivered');
}

// ─── Card HTML ────────────────────────────────────────────────────────────────

function buildCards(deliveries: any[], tab: TabType, statuses: TmsStatus[]): string {
  if (!deliveries || deliveries.length === 0) {
    return `<div class="flex flex-col items-center justify-center py-20 text-slate-400">
      <span class="material-symbols-outlined text-6xl mb-4">inbox</span>
      <p class="text-lg font-semibold">No ${tab === 'PENDING' ? 'pending' : tab === 'COMPLETED' ? 'completed' : ''} deliveries</p>
      <p class="text-sm mt-1 opacity-60">Pull to refresh or change search</p>
    </div>`;
  }

  return deliveries.map((d, i) => {
    const docketNo = d.DocketNo ?? d.docketNo ?? `#${i + 1}`;
    const consignee = d.ConsigneeName ?? d.consigneeName ?? d.ReceiverName ?? 'N/A';
    const dest = d.Destination ?? d.destination ?? d.destinationCity ?? 'N/A';
    const origin = d.Origin ?? d.origin ?? 'N/A';
    const status = getStatus(d, statuses) || 'Unknown';
    const delivered = isDelivered(d, statuses);
    const packages = d.TotalPackages ?? d.totalPackages ?? 0;
    const weight = d.TotalChargedWeight ?? d.totalChargedWeight ?? 0;
    const rawEdd = d.EDD ?? d.edd;
    const edd = rawEdd ? new Date(rawEdd).toLocaleDateString('en-IN', { day: '2-digit', month: 'short' }) : '';

    const statusCss = delivered
      ? 'bg-emerald-100 text-emerald-700'
      : status === 'Out For Delivery'
        ? 'bg-amber-100 text-amber-700'
        : 'bg-blue-100 text-blue-700';

    return `
    <div class="docket-card bg-white border border-slate-200 rounded-2xl overflow-hidden shadow-sm"
      onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'navigate',docketNo:'${docketNo}', origin: decodeURIComponent('${encodeURIComponent(origin)}'), destination: decodeURIComponent('${encodeURIComponent(dest)}'), consignee: decodeURIComponent('${encodeURIComponent(consignee)}')}))">
      <div class="flex items-center justify-between px-4 py-3 border-b border-slate-100 bg-slate-50">
        <div class="flex items-center gap-2">
          <span class="material-symbols-outlined text-primary">package_2</span>
          <span class="text-sm font-bold text-primary">${docketNo}</span>
        </div>
        <span class="px-2.5 py-1 rounded-full text-[11px] font-bold max-w-[100px] truncate ${statusCss}" title="${status}">${status}</span>
      </div>
      <div class="px-4 py-3 space-y-2">
        <div class="flex items-start gap-2">
          <span class="material-symbols-outlined text-slate-400 text-sm mt-0.5">person</span>
          <div>
            <p class="text-[11px] text-slate-400 leading-none mb-0.5">Consignee</p>
            <p class="text-sm font-semibold leading-tight">${consignee}</p>
          </div>
        </div>
        <div class="flex items-start gap-2 mt-1">
          <span class="material-symbols-outlined text-slate-400 text-sm mt-0.5">route</span>
          <div>
            <p class="text-[11px] text-slate-400 leading-none mb-0.5">Route</p>
            <p class="text-sm font-semibold leading-tight">${origin} <span class="text-slate-400 font-normal mx-0.5">→</span> ${dest}</p>
          </div>
        </div>
        ${packages > 0 ? `<div class="flex gap-4 text-xs text-slate-500 mt-2 pt-2 border-t border-slate-50">
          <span>📦 ${packages} pkg</span>
          <span>⚖️ ${weight} kg</span>
          ${edd ? `<span>📅 EDD: ${edd}</span>` : ''}
        </div>` : ''}
      </div>
      <div class="flex gap-2 px-4 pb-4">
        <button onclick="event.stopPropagation();window.ReactNativeWebView.postMessage(JSON.stringify({type:'navigate',docketNo:'${docketNo}', origin: decodeURIComponent('${encodeURIComponent(origin)}'), destination: decodeURIComponent('${encodeURIComponent(dest)}'), consignee: decodeURIComponent('${encodeURIComponent(consignee)}')}))"
          class="flex-1 bg-primary text-white py-2.5 rounded-xl font-bold text-sm flex items-center justify-center gap-1 active:opacity-80">
          <span class="material-symbols-outlined text-base">local_shipping</span> Update
        </button>
      </div>
    </div>`;
  }).join('');
}

// ─── Full Page HTML Shell (Only rendered once!) ───────────────────────────────

function buildStaticHtml(): string {
  const tab2 = (label: string, t: TabType, active: boolean) => {
    return `<button id="tab-${t}" onclick="switchTab('${t}')"
      class="flex items-center gap-1.5 py-3 border-b-2 text-sm font-semibold whitespace-nowrap
      ${active ? 'border-primary text-primary' : 'border-transparent text-slate-500'}">
      ${label}
    </button>`;
  };

  const TOAST_JS = `
    (function () {
      if (window._tmsToastReady) return; window._tmsToastReady = true;
      function ec() { var c = document.getElementById('toast-container'); if (!c) { c = document.createElement('div'); c.id = 'toast-container'; document.body.appendChild(c); } return c; }
      var ICONS = { success: 'check_circle', error: 'error_outline', warning: 'warning_amber', info: 'info' };
      window.showToast = function (type, title, message, duration) {
        duration = duration || 3200;
        var el = document.createElement('div');
        el.className = 'tms-toast tms-' + type;
        el.innerHTML = '<span class="material-symbols-outlined tms-toast-icon">' + (ICONS[type] || 'info') + '</span><div style="flex:1;min-width:0"><p class="tms-toast-title">' + title + '</p>' + (message ? '<p class="tms-toast-msg">' + message + '</p>' : '') + '</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\\'\\.tms-toast\\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:' + duration + 'ms"></div>';
        ec().appendChild(el);
        requestAnimationFrame(function () { requestAnimationFrame(function () { el.classList.add('tms-show'); }); });
        setTimeout(function () { el.classList.remove('tms-show'); el.classList.add('tms-hide'); setTimeout(function () { if (el.parentNode) el.parentNode.removeChild(el); }, 380); }, duration);
      };
    })();
  `;

  return `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<script src="https://cdn.tailwindcss.com?plugins=forms,container-queries"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script>
  tailwind.config={theme:{extend:{colors:{"primary":"#16A085"},fontFamily:{"display":["Inter"]}}}}
  
  function toggleSearch() {
    const bar = document.getElementById('search-bar');
    if (bar.classList.contains('hidden')) {
      bar.classList.remove('hidden');
      document.getElementById('search-input').focus();
    } else {
      bar.classList.add('hidden');
      document.getElementById('search-input').value = '';
      window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'search', text: '' }));
    }
  }

  function toggleFilter() {
    const p = document.getElementById('filter-panel');
    const b = document.getElementById('btn-filter');
    if (p.classList.contains('hidden')) {
      p.classList.remove('hidden');
      b.classList.add('bg-indigo-100', 'text-indigo-700');
      b.classList.remove('text-slate-600', 'active:bg-slate-100');
    } else {
      p.classList.add('hidden');
      b.classList.remove('bg-indigo-100', 'text-indigo-700');
      b.classList.add('text-slate-600', 'active:bg-slate-100');
    }
  }

  function applyFilters() {
    const c = document.getElementById('filter-consignee').value;
    const r = document.getElementById('filter-route').value;
    toggleFilter(); // autoclose
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'filterApply', consignee: c, route: r }));
  }

  function clearFilters() {
    document.getElementById('filter-consignee').value = '';
    document.getElementById('filter-route').value = '';
    toggleFilter(); // autoclose
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'filterClear' }));
  }
  
  function filterDockets(val) {
    if(window.searchTimer) clearTimeout(window.searchTimer);
    window.searchTimer = setTimeout(() => {
      window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'search', text: val }));
    }, 600); // Debounce typing
  }

  function switchTab(t) {
    // Optimistic UI update for tabs
    const tabs = ['PENDING', 'COMPLETED', 'ALL'];
    tabs.forEach(x => {
      const el = document.getElementById('tab-' + x);
      if(x === t) {
        el.className = el.className.replace('border-transparent text-slate-500', 'border-primary text-primary');
      } else {
        el.className = el.className.replace('border-primary text-primary', 'border-transparent text-slate-500');
      }
    });
    // Triggers full search replacement in RN
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'tabChange', tab: t }));
  }

  // Infinite Scroll Listener
  document.addEventListener('DOMContentLoaded', () => {
    const main = document.querySelector('main');
    if(main) {
      let isFetching = false;
      main.addEventListener('scroll', () => {
        if(isFetching) return;
        if(main.scrollTop + main.clientHeight >= main.scrollHeight - 100) {
          isFetching = true;
          window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'loadMore' }));
          setTimeout(() => { isFetching = false; }, 1000); // Throttle
        }
      });
      document.addEventListener('unlockScroll', () => { isFetching = false; });
    }
  });

  let startX = 0, startY = 0;
  document.addEventListener('touchstart', function(e) { startX = e.changedTouches[0].screenX; startY = e.changedTouches[0].screenY; }, {passive: true});
  document.addEventListener('touchend', function(e) {
    let diffX = e.changedTouches[0].screenX - startX;
    let diffY = e.changedTouches[0].screenY - startY;
    if (Math.abs(diffX) > Math.abs(diffY) && Math.abs(diffX) > 60) {
      window.ReactNativeWebView.postMessage(JSON.stringify({ type: diffX > 0 ? 'swipeRight' : 'swipeLeft' }));
    }
  }, {passive: true});
</script>
<style>
  body{font-family:'Inter',sans-serif;background:#f6f6f8}
  .material-symbols-outlined{font-variation-settings:'FILL' 0,'wght' 400,'GRAD' 0,'opsz' 24;user-select:none}
  .app-header{background:linear-gradient(135deg,#0A4A32,#16A085)!important;border-color:transparent!important;}
  .app-header h1{color:#ffffff!important;}
  .app-header .subtitle{color:rgba(255,255,255,0.72)!important;}
  .app-header p{color:rgba(255,255,255,0.72)!important;}
  .app-header .material-symbols-outlined{color:rgba(255,255,255,0.92)!important;}
  .app-header button{background:rgba(255,255,255,0.14)!important;border-radius:8px;}  #toast-container{position:fixed;top:12px;left:12px;right:12px;z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;}
  .tms-toast{display:flex;align-items:flex-start;gap:10px;padding:13px 14px;border-radius:14px;background:#fff;box-shadow:0 8px 30px rgba(0,0,0,0.13),0 2px 8px rgba(0,0,0,0.07);border-left:4px solid #ccc;pointer-events:all;position:relative;overflow:hidden;transform:translateY(-120%);opacity:0;transition:transform 0.38s cubic-bezier(0.175,0.885,0.32,1.275),opacity 0.3s ease;}
  .tms-toast.tms-show{transform:translateY(0);opacity:1;}
  .tms-toast.tms-hide{transform:translateY(-120%);opacity:0;}
  .tms-toast.tms-success{border-color:#16A085;}.tms-toast.tms-error{border-color:#E53E3E;}.tms-toast.tms-warning{border-color:#F59E0B;}.tms-toast.tms-info{border-color:#3B82F6;}
  .tms-toast-icon{font-size:22px;flex-shrink:0;margin-top:1px;}
  .tms-success .tms-toast-icon{color:#16A085;}.tms-error .tms-toast-icon{color:#E53E3E;}.tms-warning .tms-toast-icon{color:#F59E0B;}.tms-info .tms-toast-icon{color:#3B82F6;}
  .tms-toast-title{font-weight:700;font-size:13px;color:#1a202c;line-height:1.3;}
  .tms-toast-msg{font-size:11px;color:#718096;margin-top:2px;line-height:1.4;}
  .tms-toast-close{margin-left:auto;color:#cbd5e0;font-size:16px;padding:0 0 0 4px;cursor:pointer;flex-shrink:0;}
  .tms-toast-bar{position:absolute;bottom:0;left:0;height:3px;width:100%;transform-origin:left;animation:tmsBar linear forwards;}
  .tms-success .tms-toast-bar{background:#16A085;}.tms-error .tms-toast-bar{background:#E53E3E;}.tms-warning .tms-toast-bar{background:#F59E0B;}.tms-info .tms-toast-bar{background:#3B82F6;}
  @keyframes tmsBar{from{transform:scaleX(1);}to{transform:scaleX(0);}}</style>
</head>
<body class="text-slate-900">
<div class="flex flex-col h-[100dvh] max-w-md mx-auto bg-white shadow-xl overflow-hidden">

  <!-- Header -->
  <header class="app-header px-4 py-3 flex items-center justify-between shrink-0">
    <div class="flex items-center gap-2.5">
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))"
        class="p-2 rounded-lg bg-slate-100 active:bg-slate-200">
        <span class="material-symbols-outlined block text-xl">arrow_back</span>
      </button>
      <div>
        <h1 class="text-base font-bold leading-tight">Deliveries</h1>
        <p class="text-[10px] text-slate-400">Manage and update routes</p>
      </div>
    </div>
    <div class="flex items-center gap-1">
      <button id="btn-filter" onclick="toggleFilter()" class="p-2 rounded-lg text-slate-500 active:bg-slate-100">
        <span class="material-symbols-outlined block text-xl">filter_list</span>
      </button>
      <button onclick="toggleSearch()" class="p-2 rounded-lg text-slate-500 active:bg-slate-100">
        <span class="material-symbols-outlined block text-xl">search</span>
      </button>
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'refresh'}))"
        class="p-2 rounded-lg bg-primary/10 text-primary active:bg-primary/20">
        <span class="material-symbols-outlined block text-xl">refresh</span>
      </button>
    </div>
  </header>

  <!-- Search Bar -->
  <div id="search-bar" class="hidden px-4 py-2 border-b border-slate-200 bg-slate-50 shrink-0">
    <div class="relative">
      <span class="material-symbols-outlined absolute left-3 top-2.5 text-slate-400 text-[18px]">search</span>
      <input id="search-input" oninput="filterDockets(this.value)" type="text"
        placeholder="Docket no, city, consignee..."
        class="w-full bg-white border border-slate-300 rounded-xl pl-9 pr-4 py-2 text-sm focus:outline-none focus:border-primary focus:ring-1 focus:ring-primary">
    </div>
  </div>

  <!-- Filter panel -->
  <div id="filter-panel" class="hidden px-4 py-3 border-b border-slate-200 bg-indigo-50/50 shrink-0 space-y-2">
    <input id="filter-consignee" type="text" placeholder="Consignee name..."
      class="w-full bg-white border border-slate-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:border-primary">
    <input id="filter-route" type="text" placeholder="Origin or destination city..."
      class="w-full bg-white border border-slate-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:border-primary">
    <div class="flex gap-2">
      <button onclick="clearFilters()" class="flex-1 py-2 rounded-lg border border-slate-300 bg-white text-sm font-semibold text-slate-600 active:bg-slate-50">Clear</button>
      <button onclick="applyFilters()" class="flex-1 py-2 rounded-lg bg-primary text-sm font-semibold text-white active:opacity-80">Apply</button>
    </div>
  </div>

  <!-- Tabs -->
  <nav class="bg-white border-b border-slate-200 flex gap-5 px-4 shrink-0 overflow-x-auto">
    ${tab2('Pending', 'PENDING', true)}
    ${tab2('Completed', 'COMPLETED', false)}
    ${tab2('All', 'ALL', false)}
  </nav>

  <!-- List -->
  <main class="flex-1 overflow-y-auto bg-slate-50 p-4 pb-24 space-y-4">
    <div class="flex justify-center py-10"><span class="material-symbols-outlined animate-spin text-primary text-3xl">sync</span></div>
  </main>

</div>

  <!-- Bottom Nav -->
  <nav class="absolute bottom-0 left-0 w-full bg-white border-t border-slate-200 flex items-center justify-around py-2 px-4 shadow-[0_-4px_6px_-1px_rgba(0,0,0,0.05)] z-20">
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'dashboard'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">home</span>
      <span class="text-[10px] font-bold">Home</span>
    </a>
    <a class="flex flex-col items-center gap-1 text-primary cursor-pointer">
      <span class="material-symbols-outlined" style="font-variation-settings: 'FILL' 1">package</span>
      <span class="text-[10px] font-bold">Deliveries</span>
    </a>
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'trackDocket'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">local_shipping</span>
      <span class="text-[10px] font-bold">Track</span>
    </a>
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'scanPod'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">qr_code_scanner</span>
      <span class="text-[10px] font-bold">Scan POD</span>
    </a>
  </nav>

<script>
  ${TOAST_JS}
</script>
</body>
</html>`;
}

// ─── Screen Component ─────────────────────────────────────────────────────────

export default function DocketDeliveryScreen({ navigation }: any) {
  const webviewRef = useRef<WebView>(null);

  // States managed natively and synced with WebView solely by DOM Injection
  const [tab, setTab] = useState<TabType>('PENDING');
  const [searchText, setSearchText] = useState<string>('');
  const [consignee, setConsignee] = useState<string>('');
  const [route, setRoute] = useState<string>('');

  const [page, setPage] = useState<number>(1);
  const [allData, setAllData] = useState<any[]>([]);
  const [statuses, setStatuses] = useState<TmsStatus[]>([]);

  // The HTML shell is only built once! It will NEVER reload or unmount naturally.
  const htmlContent = useMemo(() => buildStaticHtml(), []);

  // Initial Fetch on component mount
  useEffect(() => {
    fetch(`${API_BASE}/statuses`)
      .then(r => r.json())
      .then(j => setStatuses(j?.data || j?.Data || []))
      .catch(() => { });
    // Slight delay to ensure webview is initialized
    setTimeout(() => {
      loadDeliveries(true, '', 'PENDING', '', '');
    }, 500);
  }, []);

  async function loadDeliveries(
    resetPage: boolean,
    searchOverride?: string,
    tabOverride?: TabType,
    consigneeOverride?: string,
    routeOverride?: string
  ) {
    try {
      const qTab = tabOverride ?? tab;
      const qSearch = searchOverride !== undefined ? searchOverride : searchText;
      const qConsignee = consigneeOverride !== undefined ? consigneeOverride : consignee;
      const qRoute = routeOverride !== undefined ? routeOverride : route;
      const qPage = resetPage ? 1 : page + 1;

      // When starting a new search/filter, immediately inject a loading spinner
      if (resetPage && webviewRef.current) {
        webviewRef.current.injectJavaScript(`
           (function(){
             const m = document.querySelector('main');
             if(m && m.innerHTML.indexOf('animate-spin') === -1) {
               m.innerHTML = '<div class="flex justify-center py-10"><span class="material-symbols-outlined animate-spin text-primary text-3xl">sync</span></div>';
             }
           })();
           true;
         `);
      }

      const res = await fetch(`${API_BASE}/deliveries?status=${qTab}&searchText=${encodeURIComponent(qSearch)}&consignee=${encodeURIComponent(qConsignee)}&route=${encodeURIComponent(qRoute)}&pageNumber=${qPage}&pageSize=20`, {
        headers: { Accept: 'application/json' },
      });
      if (!res.ok) throw new Error(`HTTP ${res.status}`);
      const json = await res.json();
      const list: any[] = json?.Data ?? json?.data ?? [];

      if (!resetPage) {
        // APPEND (Infinite Scroll)
        const newList = [...allData, ...list];
        setPage(qPage);
        setAllData(newList);

        if (list.length > 0 && webviewRef.current) {
          const newHtml = buildCards(list, qTab, statuses);
          const escapedHtml = newHtml.replace(/\\/g, '\\\\').replace(/\`/g, '\\\`').replace(/\$/g, '\\$');
          webviewRef.current.injectJavaScript(`
            (function(){
              const main = document.querySelector('main');
              if(main) main.insertAdjacentHTML('beforeend', \`${escapedHtml}\`);
              unlockScroll();
            })();
            true;
          `);
        } else if (webviewRef.current) {
          webviewRef.current.injectJavaScript('unlockScroll(); true;');
        }
      } else {
        // REPLACE (Fresh Search/Tab/Filter)
        setPage(1);
        setAllData(list);
        if (webviewRef.current) {
          const newHtml = buildCards(list, qTab, statuses);
          const escapedHtml = newHtml.replace(/\\/g, '\\\\').replace(/\`/g, '\\\`').replace(/\$/g, '\\$');
          // Compute totals from list
          const totalPkgs = list.reduce((s: number, d: any) => s + (d.TotalPackages ?? d.totalPackages ?? 0), 0);
          const totalWt = list.reduce((s: number, d: any) => s + (d.TotalChargedWeight ?? d.totalChargedWeight ?? d.TotalActualWeight ?? d.totalActualWeight ?? 0), 0);
          const statsHtml = totalPkgs > 0
            ? `<div class='flex gap-3 text-white text-xs font-bold'><span>📦 ${totalPkgs} pkgs</span><span>⚖️ ${totalWt.toFixed(1)} kg</span></div>`
            : '';
          webviewRef.current.injectJavaScript(`
            (function(){
              const main = document.querySelector('main');
              if(main) {
                main.innerHTML = \`${escapedHtml}\`;
                main.scrollTop = 0;
              }
              var hs = document.getElementById('header-stats');
              if(hs) { hs.innerHTML = \`${statsHtml}\`; hs.style.display = '${totalPkgs > 0 ? 'flex' : 'none'}'; }
              unlockScroll();
            })();
            true;
          `);
        }
      }
    } catch (err: any) {
      console.error('Fetch deliveries error:', err);
      if (webviewRef.current && !resetPage) {
        webviewRef.current.injectJavaScript('unlockScroll(); true;');
      } else if (webviewRef.current && resetPage) {
        webviewRef.current.injectJavaScript(`
          (function(){
            const m = document.querySelector('main');
            if(m) m.innerHTML = '<div class="flex justify-center py-10"><p class="text-red-500 font-bold">Failed to load data.</p></div>';
          })();
          true;
        `);
      }
    }
  }

  function handleMessage(event: any) {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      switch (msg.type) {
        case 'swipeLeft':
          navigation.navigate('TrackDocketList');
          break;
        case 'swipeRight':
          navigation.navigate('Dashboard');
          break;
        case 'tabChange':
          setTab(msg.tab as TabType);
          loadDeliveries(true, undefined, msg.tab as TabType);
          break;
        case 'search':
          setSearchText(msg.text);
          loadDeliveries(true, msg.text);
          break;
        case 'filterApply':
          setConsignee(msg.consignee);
          setRoute(msg.route);
          loadDeliveries(true, undefined, undefined, msg.consignee, msg.route);
          break;
        case 'filterClear':
          setConsignee('');
          setRoute('');
          loadDeliveries(true, undefined, undefined, '', '');
          break;
        case 'loadMore':
          loadDeliveries(false);
          break;
        case 'navigate': navigation.navigate('DocketTracking', { docketNo: msg.docketNo, origin: msg.origin, destination: msg.destination, consignee: msg.consignee }); break;
        case 'refresh': loadDeliveries(true); break;
        case 'back': navigation.goBack(); break;
        case 'dashboard': navigation.navigate('Dashboard'); break;
        case 'trackDocket': navigation.navigate('TrackDocketList'); break;
        case 'scanPod': navigation.navigate('ScanPodSearch'); break;
        case 'userProfile': navigation.navigate('UserProfile'); break;
      }
    } catch (e) {
      console.log('WebView message error', e);
    }
  }

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: htmlContent }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        startInLoadingState={true}
        style={styles.webview}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#fff',
  },
  webview: {
    flex: 1,
    backgroundColor: 'transparent',
  },
});
