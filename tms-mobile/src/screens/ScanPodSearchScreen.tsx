import React, { useRef, useState, useEffect, useMemo } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView from 'react-native-webview';

import { API_BASE } from '../../index';

type TabType = 'PENDING' | 'COMPLETED' | 'ALL';

// ─── Row builder (identical to TrackDocketListScreen) ────────────────────────
function buildRows(deliveries: any[]): string {
  if (!deliveries || deliveries.length === 0) {
    return `<div class="flex flex-col items-center justify-center py-20 text-slate-400">
      <span class="material-symbols-outlined text-5xl mb-3">search_off</span>
      <p class="font-semibold">No dockets found</p>
      <p class="text-xs mt-1 opacity-60">Try a different search or filter</p>
    </div>`;
  }

  // ── Single result → compact card matching DocketDelivery style ────────────────
  if (deliveries.length === 1) {
    const d = deliveries[0];
    const docketNo = d.DocketNo || d.docketNo || '';
    const origin = d.Origin || d.origin || 'N/A';
    const dest = d.Destination || d.destination || 'N/A';
    const status = d.DocketStatus || d.docketStatus || 'Unknown';
    const consignee = d.ConsigneeName || d.consigneeName || 'N/A';
    const pkgs = d.TotalPackages || d.totalPackages || 0;
    const wt = d.TotalChargedWeight || d.totalChargedWeight || 0;
    const delivered = d.IsDelivered === true || d.isDelivered === true;
    const statusCss = delivered ? 'bg-emerald-100 text-emerald-700' : 'bg-blue-100 text-blue-700';

    return `
    <div class="bg-white border border-slate-200 rounded-2xl overflow-hidden shadow-sm mt-3 mx-4">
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
        <div class="flex items-start gap-2">
          <span class="material-symbols-outlined text-slate-400 text-sm mt-0.5">route</span>
          <div>
            <p class="text-[11px] text-slate-400 leading-none mb-0.5">Route</p>
            <p class="text-sm font-semibold leading-tight">${origin} <span class="text-slate-400 font-normal mx-0.5">→</span> ${dest}</p>
          </div>
        </div>
        ${pkgs > 0 ? `<div class="flex gap-4 text-xs text-slate-500 mt-2 pt-2 border-t border-slate-50">
          <span>📦 ${pkgs} pkg</span>
          <span>⚖️ ${wt} kg</span>
        </div>` : ''}
      </div>
      <div class="flex gap-2 px-4 pb-4">
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'navigate',docketNo:'${docketNo}'}))"
          class="flex-1 bg-primary text-white py-2.5 rounded-xl font-bold text-sm flex items-center justify-center gap-1 active:opacity-80">
          <span class="material-symbols-outlined text-base">add_a_photo</span> Upload POD
        </button>
      </div>
    </div>`;
  }

  // ── Multiple results → compact list rows ────────────────────────────────────
  return deliveries.map((d, i) => {
    const docketNo = d.DocketNo || d.docketNo || `#${i + 1}`;
    const consignee = d.ConsigneeName || d.consigneeName || 'N/A';
    const dest = d.Destination || d.destination || 'N/A';
    const origin = d.Origin || d.origin || 'N/A';
    const status = d.DocketStatus || d.docketStatus || 'Unknown';
    const delivered = d.IsDelivered === true || d.isDelivered === true;

    const statusCss = delivered
      ? 'bg-emerald-100 text-emerald-700'
      : status.toLowerCase().includes('transit') || status.toLowerCase().includes('delivery')
        ? 'bg-amber-100 text-amber-700'
        : 'bg-blue-100 text-blue-700';
    const dotColor = delivered ? 'bg-emerald-500' : 'bg-blue-400';

    return `
    <div class="flex items-center gap-3 px-4 py-3 border-b border-slate-100 active:bg-slate-50 cursor-pointer"
      onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'navigate',docketNo:'${docketNo}',consignee:decodeURIComponent('${encodeURIComponent(consignee)}')}))">
      <div class="w-2 h-2 rounded-full ${dotColor} shrink-0"></div>
      <span class="text-sm font-bold text-primary w-28 shrink-0 truncate">${docketNo}</span>
      <span class="text-xs text-slate-500 flex-1 truncate">${origin} → ${dest}</span>
      <span class="px-2 py-0.5 rounded-full text-[10px] font-bold shrink-0 max-w-[80px] truncate ${statusCss}" title="${status}">${status}</span>
      <span class="material-symbols-outlined text-slate-300 text-base shrink-0">chevron_right</span>
    </div>`;
  }).join('');
}

// ─── Static HTML shell (same as TrackDocketListScreen, icon swapped) ──────────
function buildStaticHtml(): string {
  const tab = (label: string, t: TabType, active: boolean) =>
    `<button id="tab-${t}" onclick="switchTab('${t}')"
      class="flex items-center gap-1 py-3 px-1 border-b-2 text-xs font-bold whitespace-nowrap
      ${active ? 'border-primary text-primary' : 'border-transparent text-slate-400'}">${label}
    </button>`;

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

  function filterDockets(val) {
    if (window.searchTimer) clearTimeout(window.searchTimer);
    window.searchTimer = setTimeout(() => {
      window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'search', text: val }));
    }, 500);
  }

  function toggleFilter() {
    const p = document.getElementById('filter-panel');
    const b = document.getElementById('btn-filter');
    if (p.classList.contains('hidden')) {
      p.classList.remove('hidden');
      b.classList.add('text-primary');
    } else {
      p.classList.add('hidden');
      b.classList.remove('text-primary');
    }
  }

  function applyFilters() {
    const c = document.getElementById('filter-consignee').value;
    const r = document.getElementById('filter-route').value;
    toggleFilter();
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'filterApply', consignee: c, route: r }));
  }

  function clearFilters() {
    document.getElementById('filter-consignee').value = '';
    document.getElementById('filter-route').value = '';
    toggleFilter();
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'filterClear' }));
  }

  function switchTab(t) {
    ['PENDING','COMPLETED','ALL'].forEach(x => {
      const el = document.getElementById('tab-' + x);
      if (x === t) el.className = el.className.replace('border-transparent text-slate-400','border-primary text-primary');
      else         el.className = el.className.replace('border-primary text-primary','border-transparent text-slate-400');
    });
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'tabChange', tab: t }));
  }

  function unlockScroll() { document.dispatchEvent(new Event('unlockScroll')); }

  document.addEventListener('DOMContentLoaded', () => {
    const main = document.querySelector('main');
    if (!main) return;
    let isFetching = false;
    main.addEventListener('scroll', () => {
      if (isFetching) return;
      if (main.scrollTop + main.clientHeight >= main.scrollHeight - 80) {
        isFetching = true;
        window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'loadMore' }));
        setTimeout(() => { isFetching = false; }, 1000);
      }
    });
    document.addEventListener('unlockScroll', () => { isFetching = false; });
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
        <h1 class="text-base font-bold leading-tight">Scan POD</h1>
        <p class="text-[10px] text-slate-400">Select a docket to upload POD</p>
      </div>
    </div>
    <div class="flex items-center gap-1">
      <button id="btn-filter" onclick="toggleFilter()" class="p-2 rounded-lg text-slate-500 active:bg-slate-100">
        <span class="material-symbols-outlined block text-xl">filter_list</span>
      </button>
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'refresh'}))"
        class="p-2 rounded-lg bg-primary/10 text-primary active:bg-primary/20">
        <span class="material-symbols-outlined block text-xl">refresh</span>
      </button>
    </div>
  </header>

  <!-- Search box — same style as Docket Delivery screen -->
  <div class="px-4 py-2 border-b border-slate-200 bg-slate-50 shrink-0">
    <div class="relative">
      <span class="material-symbols-outlined absolute left-3 top-2.5 text-slate-400 text-[20px]">search</span>
      <input id="search-input" oninput="filterDockets(this.value)" type="text"
        placeholder="Search docket, city, consignee..."
        class="w-full bg-white border border-slate-300 rounded-xl pl-10 pr-4 py-2 text-sm focus:outline-none focus:border-primary focus:ring-1 focus:ring-primary">
    </div>
  </div>

  <!-- Filter Panel -->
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

  <!-- Column header -->
  <div class="flex items-center gap-3 px-4 py-2 bg-slate-50 border-b border-slate-200 shrink-0">
    <div class="w-2 shrink-0"></div>
    <span class="text-[10px] font-bold text-slate-400 uppercase tracking-wider w-28 shrink-0">Docket No</span>
    <span class="text-[10px] font-bold text-slate-400 uppercase tracking-wider flex-1">Route</span>
    <span class="text-[10px] font-bold text-slate-400 uppercase tracking-wider">Status</span>
    <div class="w-5 shrink-0"></div>
  </div>

  <!-- Tabs -->
  <nav class="bg-white border-b border-slate-200 flex gap-5 px-4 shrink-0 overflow-x-auto">
    ${tab('Pending', 'PENDING', false)}
    ${tab('Completed', 'COMPLETED', true)}
    ${tab('All', 'ALL', false)}
  </nav>

  <!-- List -->
  <main class="flex-1 overflow-y-auto bg-white pb-[80px]">
    <div class="flex justify-center py-10"><span class="material-symbols-outlined animate-spin text-primary text-3xl">sync</span></div>
  </main>
  
  <!-- Bottom Nav -->
  <nav class="absolute bottom-0 left-0 w-full bg-white border-t border-slate-200 flex items-center justify-around py-2 px-4 shadow-[0_-4px_6px_-1px_rgba(0,0,0,0.05)] z-20">
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'dashboard'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">home</span>
      <span class="text-[10px] font-bold">Home</span>
    </a>
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'docketDelivery'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">package</span>
      <span class="text-[10px] font-bold">Deliveries</span>
    </a>
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'trackDocket'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">local_shipping</span>
      <span class="text-[10px] font-bold">Track</span>
    </a>
    <a class="flex flex-col items-center gap-1 text-primary cursor-pointer">
      <span class="material-symbols-outlined" style="font-variation-settings: 'FILL' 1">qr_code_scanner</span>
      <span class="text-[10px] font-bold">Scan POD</span>
    </a>
  </nav>

</div>
<script>
(function(){
  if(window._tmsToastReady)return;window._tmsToastReady=true;
  function ec(){var c=document.getElementById('toast-container');if(!c){c=document.createElement('div');c.id='toast-container';document.body.appendChild(c);}return c;}
  var ICONS={success:'check_circle',error:'error_outline',warning:'warning_amber',info:'info'};
  window.showToast=function(type,title,message,duration){
    duration=duration||3200;
    var el=document.createElement('div');
    el.className='tms-toast tms-'+type;
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\'\.tms-toast\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body></html>`;
}

// ─── Screen ───────────────────────────────────────────────────────────────────
export default function ScanPodSearchScreen({ navigation }: any) {
  const webviewRef = useRef<WebView>(null);

  const [tab, setTab] = useState<TabType>('COMPLETED');
  const [searchText, setSearchText] = useState('');
  const [consignee, setConsignee] = useState('');
  const [route, setRoute] = useState('');
  const [page, setPage] = useState(1);
  const [allData, setAllData] = useState<any[]>([]);

  const htmlContent = useMemo(() => buildStaticHtml(), []);

  useEffect(() => {
    setTimeout(() => loadDockets(true, '', 'COMPLETED', '', ''), 500);
  }, []);

  async function loadDockets(
    resetPage: boolean,
    searchOverride?: string,
    tabOverride?: TabType,
    consigneeOverride?: string,
    routeOverride?: string,
  ) {
    try {
      const qTab = tabOverride ?? tab;
      const qSearch = searchOverride !== undefined ? searchOverride : searchText;
      const qConsignee = consigneeOverride !== undefined ? consigneeOverride : consignee;
      const qRoute = routeOverride !== undefined ? routeOverride : route;
      const qPage = resetPage ? 1 : page + 1;

      if (resetPage && webviewRef.current) {
        webviewRef.current.injectJavaScript(`
          (function(){const m=document.querySelector('main');
          if(m)m.innerHTML='<div class="flex justify-center py-10"><span class="material-symbols-outlined animate-spin text-primary text-3xl">sync</span></div>';
          })(); true;`);
      }

      const res = await fetch(
        `${API_BASE}/deliveries?status=${qTab}&searchText=${encodeURIComponent(qSearch)}&consignee=${encodeURIComponent(qConsignee)}&route=${encodeURIComponent(qRoute)}&pageNumber=${qPage}&pageSize=30`,
        { headers: { Accept: 'application/json' } },
      );
      if (!res.ok) throw new Error(`HTTP ${res.status}`);
      const json = await res.json();
      const list: any[] = json?.Data ?? json?.data ?? [];

      if (resetPage) {
        setPage(1);
        // Sort: Delivered (IsDelivered=true) floats to top in COMPLETED tab
        const sorted = [...list].sort((a, b) => {
          const aD = a.IsDelivered === true || a.isDelivered === true ? 0 : 1;
          const bD = b.IsDelivered === true || b.isDelivered === true ? 0 : 1;
          return aD - bD;
        });
        setAllData(sorted);
        if (webviewRef.current) {
          const html = buildRows(sorted);
          const escaped = html.replace(/\\/g, '\\\\').replace(/`/g, '\\`').replace(/\$/g, '\\$');
          webviewRef.current.injectJavaScript(
            `(function(){const m=document.querySelector('main');if(m){m.innerHTML=\`${escaped}\`;m.scrollTop=0;}unlockScroll();})(); true;`);
        }
      } else {
        setPage(qPage);
        setAllData(prev => [...prev, ...list]);
        if (webviewRef.current) {
          if (list.length > 0) {
            const html = buildRows(list);
            const escaped = html.replace(/\\/g, '\\\\').replace(/`/g, '\\`').replace(/\$/g, '\\$');
            webviewRef.current.injectJavaScript(
              `(function(){const m=document.querySelector('main');if(m)m.insertAdjacentHTML('beforeend',\`${escaped}\`);unlockScroll();})(); true;`);
          } else {
            webviewRef.current.injectJavaScript('unlockScroll(); true;');
          }
        }
      }
    } catch {
      if (webviewRef.current) {
        if (resetPage) {
          webviewRef.current.injectJavaScript(
            `(function(){const m=document.querySelector('main');if(m)m.innerHTML='<div class="flex justify-center py-10"><p class="text-red-500 font-bold">Failed to load.</p></div>';})(); true;`);
        } else {
          webviewRef.current.injectJavaScript('unlockScroll(); true;');
        }
      }
    }
  }

  function handleMessage(event: any) {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      switch (msg.type) {
        case 'swipeLeft':
          // Scan POD is the last tab, no screen to the left.
          break;
        case 'swipeRight':
          navigation.navigate('TrackDocketList');
          break;
        case 'back': navigation.goBack(); break;
        case 'refresh': loadDockets(true); break;
        case 'tabChange':
          setTab(msg.tab);
          loadDockets(true, undefined, msg.tab);
          break;
        case 'search':
          setSearchText(msg.text);
          loadDockets(true, msg.text);
          break;
        case 'filterApply':
          setConsignee(msg.consignee);
          setRoute(msg.route);
          loadDockets(true, undefined, undefined, msg.consignee, msg.route);
          break;
        case 'filterClear':
          setConsignee('');
          setRoute('');
          loadDockets(true, undefined, undefined, '', '');
          break;
        case 'loadMore': loadDockets(false); break;
        case 'navigate':
          navigation.navigate('ScanPod', {
            docketNo: msg.docketNo,
            hideRemarks: true,
            standalone: true,
          });
          break;
        case 'dashboard': navigation.navigate('Dashboard'); break;
        case 'docketDelivery': navigation.navigate('DocketDelivery'); break;
        case 'trackDocket': navigation.navigate('TrackDocketList'); break;
        case 'userProfile': navigation.navigate('UserProfile'); break;
      }
    } catch (e) {
      console.log('WebView msg error', e);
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
  container: { flex: 1 },
  webview: { flex: 1 },
});
