import React, { useRef, useState, useEffect, useMemo } from 'react';
import { View, StyleSheet, Alert, StatusBar } from 'react-native';
import WebView from 'react-native-webview';

import { API_BASE } from '../constants/api';
import { session } from './LoginScreen';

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

    const podUrl = d.PodUrl ?? d.podUrl;

    return `
    <div class="docket-card bg-white border border-slate-200 rounded-2xl overflow-hidden shadow-sm"
      onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'navigate',docketNo:'${docketNo}', origin: decodeURIComponent('${encodeURIComponent(origin)}'), destination: decodeURIComponent('${encodeURIComponent(dest)}'), consignee: decodeURIComponent('${encodeURIComponent(consignee)}')}))">
      <div class="flex items-center justify-between px-4 py-3 border-b border-slate-100 bg-slate-50">
        <div class="flex items-center gap-2">
          <span class="material-symbols-outlined text-primary">package_2</span>
          <span class="text-sm font-bold text-primary">${docketNo}</span>
        </div>
        <span class="px-2.5 py-1 rounded-full text-[11px] font-bold ${statusCss}">${status}</span>
      </div>
      <div class="flex gap-4 p-4">
        <div class="flex-1 space-y-2">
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
        </div>
        ${podUrl ? `
        <div class="shrink-0">
          <img src="${podUrl}" 
               onerror="this.parentElement.style.display='none'"
               class="w-16 h-16 rounded-xl border border-slate-100 object-cover shadow-sm bg-slate-50" 
               alt="POD Thumbnail" />
        </div>` : ''}
      </div>
      <div class="px-4 pb-3">
        ${packages > 0 ? `
        <div class="flex items-center gap-4 py-2.5 border-t border-slate-50">
          <div class="flex items-center gap-1.5">
            <span class="material-symbols-outlined text-[15px] text-slate-300">inventory_2</span>
            <span class="text-[11px] font-bold text-slate-500">${packages} pkgs</span>
          </div>
          <div class="flex items-center gap-1.5">
            <span class="material-symbols-outlined text-[15px] text-slate-300">fitness_center</span>
            <span class="text-[11px] font-bold text-slate-500">${weight} kg</span>
          </div>
          ${edd ? `
          <div class="flex items-center gap-1.5">
            <span class="material-symbols-outlined text-[15px] text-slate-300">calendar_today</span>
            <span class="text-[11px] font-bold text-slate-500">${edd}</span>
          </div>` : ''}
        </div>` : ''}
      </div>
      <div class="flex gap-2 px-4 pb-4 mt-1">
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

  return `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=yes" name="viewport"/>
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
      // Listen for unlock events from React Native when fetch finishes
      document.addEventListener('unlockScroll', () => { isFetching = false; });
    }
  });

  function unlockScroll() {
    document.dispatchEvent(new Event('unlockScroll'));
  }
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
        <h1 class="text-lg font-bold leading-tight">Docket Deliveries</h1>
        <p class="text-xs text-slate-400">Live Server Search</p>
      </div>
    </div>
    <div class="flex items-center gap-1">
      <button id="btn-filter" onclick="toggleFilter()" class="p-2 rounded-lg text-slate-600 active:bg-slate-100">
        <span class="material-symbols-outlined block text-xl">filter_list</span>
      </button>
      <button onclick="toggleSearch()" class="p-2 rounded-lg text-slate-600 active:bg-slate-100">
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
      <span class="material-symbols-outlined absolute left-3 top-2.5 text-slate-400 text-[20px]">search</span>
      <input id="search-input" oninput="filterDockets(this.value)" type="text" placeholder="Search docket, city, consignee..." 
        class="w-full bg-white border border-slate-300 rounded-xl pl-10 pr-4 py-2 text-sm focus:outline-none focus:border-primary focus:ring-1 focus:ring-primary">
    </div>
  </div>

  <!-- Advanced Filters Bar -->
  <div id="filter-panel" class="hidden px-4 py-3 border-b border-slate-200 bg-indigo-50/50 shrink-0 space-y-3">
    <div>
      <label class="block text-xs font-semibold text-slate-500 mb-1">Consignee Name</label>
      <input id="filter-consignee" type="text" placeholder="Exact or partial name..." 
        class="w-full bg-white border border-slate-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:border-primary">
    </div>
    <div>
      <label class="block text-xs font-semibold text-slate-500 mb-1">Route / City</label>
      <input id="filter-route" type="text" placeholder="Origin or Destination city..." 
        class="w-full bg-white border border-slate-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:border-primary">
    </div>
    <div class="flex gap-2 pt-1">
      <button onclick="clearFilters()" class="flex-1 py-2 rounded-lg border border-slate-300 bg-white font-semibold text-sm text-slate-600 active:bg-slate-50">Clear</button>
      <button onclick="applyFilters()" class="flex-1 py-2 rounded-lg bg-primary font-semibold text-sm text-white active:opacity-80">Apply Filters</button>
    </div>
  </div>

  <!-- Tabs -->
  <nav class="bg-white border-b border-slate-200 flex gap-6 px-4 shrink-0 overflow-x-auto">
    ${tab2('Pending', 'PENDING', true)}
    ${tab2('Completed', 'COMPLETED', false)}
    ${tab2('All', 'ALL', false)}
  </nav>
  <!-- List -->
  <main class="flex-1 p-4 space-y-4 overflow-y-auto">
    <!-- Initial Loading State placeholder -->
    <div class="flex justify-center py-10"><span class="material-symbols-outlined animate-spin text-primary text-3xl">sync</span></div>
  </main>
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
    if (session.accessToken) {
      fetch(`${API_BASE}/statuses`, {
        headers: { 'Authorization': `Bearer ${session.accessToken}` }
      })
        .then(r => r.json())
        .then(j => setStatuses(j?.data || j?.Data || []))
        .catch(() => { });
    }

    setTimeout(() => {
      if (!session.accessToken) {
        console.warn('No access token yet, skipping initial load');
        return;
      }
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
    if (!session.accessToken) {
      console.warn('loadDeliveries aborted: missing accessToken');
      return;
    }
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
        headers: {
          'Accept': 'application/json',
          'Authorization': `Bearer ${session.accessToken || ''}`
        },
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
          webviewRef.current.injectJavaScript(`
            (function(){
              const main = document.querySelector('main');
              if(main) {
                main.innerHTML = \`${escapedHtml}\`;
                main.scrollTop = 0;
              }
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
        scalesPageToFit={true}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  webview: { flex: 1 },
});
