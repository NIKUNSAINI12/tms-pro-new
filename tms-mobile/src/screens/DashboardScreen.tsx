import React, { useRef, useState, useEffect } from 'react';
import { View, StyleSheet, StatusBar, ActivityIndicator } from 'react-native';
import WebView from 'react-native-webview';
import { useFocusEffect } from '@react-navigation/native';
import { session } from './LoginScreen';

import { API_BASE } from '../../index';

const buildDashboardHtml = (stats: any, alerts: any[]) => `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<script src="https://cdn.tailwindcss.com?plugins=forms,container-queries"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script id="tailwind-config">
  tailwind.config = {
    darkMode: "class",
    theme: {
      extend: {
        colors: { "primary": "#16A085", "background-light": "#f6f6f8", "background-dark": "#121320" },
        fontFamily: { "display": ["Inter", "sans-serif"] },
        borderRadius: {"DEFAULT": "0.25rem", "lg": "0.5rem", "xl": "0.75rem", "full": "9999px"},
      },
    },
  }
</script>
<title>TMS Dashboard</title>
<style>body { min-height: max(884px, 100dvh); }  #toast-container{position:fixed;top:12px;left:12px;right:12px;z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;}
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
<body class="bg-background-light dark:bg-background-dark font-display text-slate-900 dark:text-slate-100">
<div class="relative flex h-auto min-h-screen w-full flex-col max-w-md mx-auto bg-background-light dark:bg-background-dark shadow-xl">

  <!-- Header -->
  <header class="flex items-center bg-white dark:bg-slate-900 p-4 border-b border-slate-200 dark:border-slate-800 sticky top-0 z-10 justify-between">
    <div class="flex size-10 shrink-0 items-center justify-center rounded-full bg-primary/10 text-primary">
      <span class="material-symbols-outlined text-2xl">local_shipping</span>
    </div>
    <h2 class="text-slate-900 dark:text-slate-100 text-lg font-bold leading-tight tracking-tight flex-1 ml-3">TMS Pro</h2>
    <div class="flex items-center gap-2">
      <button class="relative flex items-center justify-center rounded-lg h-10 w-10 bg-slate-100 dark:bg-slate-800 text-slate-700 dark:text-slate-300 pointer-events-none">
        <span class="material-symbols-outlined">notifications</span>
        ${alerts.length > 0 ? `<span class="absolute top-2 right-2 flex h-2 w-2 rounded-full bg-red-500"></span>` : ''}
      </button>
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'userProfile'}))"
        class="h-10 w-10 rounded-full border-2 border-primary/20 bg-primary/10 flex items-center justify-center text-primary active:scale-95 transition-transform">
        <span class="material-symbols-outlined text-xl">account_circle</span>
      </button>
    </div>
  </header>

  <!-- Main -->
  <main class="flex-1 pb-24">
    <div class="p-4 bg-gradient-to-b from-white to-background-light dark:from-slate-900 dark:to-background-dark">
      <h1 class="text-2xl font-bold mb-1">Hello, ${session.userName ? session.userName.split(' ')[0] : 'Driver'} 👋</h1>
      <p class="text-slate-500 dark:text-slate-400 text-sm">Here is your fleet overview for today.</p>
    </div>

    <!-- Stats Cards -->
    <div class="px-4 pb-4">
      <div class="grid grid-cols-3 gap-3">
        <div class="flex flex-col gap-1 rounded-xl p-4 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700">
          <p class="text-slate-500 dark:text-slate-400 text-xs font-medium">Booked</p>
          <p class="text-slate-900 dark:text-slate-100 text-xl font-bold">${stats.bookedCount ?? stats.BookedCount ?? 0}</p>
        </div>
        <div class="flex flex-col gap-1 rounded-xl p-4 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700">
          <p class="text-slate-500 dark:text-slate-400 text-xs font-medium">In Transit</p>
          <p class="text-slate-900 dark:text-slate-100 text-xl font-bold">${stats.inTransitCount || 0}</p>
        </div>
        <div class="flex flex-col gap-1 rounded-xl p-4 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700">
          <p class="text-slate-500 dark:text-slate-400 text-xs font-medium">Delivered</p>
          <p class="text-slate-900 dark:text-slate-100 text-xl font-bold">${stats.deliveredCount || 0}</p>
        </div>
      </div>
    </div>

    <!-- Quick Actions -->
    <section class="px-4 py-2">
      <h3 class="text-slate-900 dark:text-slate-100 text-sm font-bold uppercase tracking-wider mb-3">Quick Actions</h3>
      <div class="grid grid-cols-2 gap-3">
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'createDocket'}))"
          class="col-span-2 flex items-center justify-center gap-3 rounded-xl border border-primary/20 bg-primary text-white p-4 transition-transform active:scale-95 shadow-sm">
          <span class="material-symbols-outlined">add_box</span>
          <span class="text-sm font-bold">Create Docket</span>
        </button>
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'trackDocket'}))"
          class="flex items-center gap-3 rounded-xl border border-slate-200 dark:border-slate-700 bg-white dark:bg-slate-800 p-4 transition-transform active:scale-95 shadow-sm">
          <span class="material-symbols-outlined text-primary">location_searching</span>
          <span class="text-sm font-bold">Track Docket</span>
        </button>
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'updateDocketList'}))"
          class="flex items-center gap-3 rounded-xl border border-slate-200 dark:border-slate-700 bg-white dark:bg-slate-800 p-4 transition-transform active:scale-95 shadow-sm">
          <span class="material-symbols-outlined text-primary">edit_document</span>
          <span class="text-sm font-bold">Update Docket</span>
        </button>
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'docketDelivery'}))"
          class="flex items-center gap-3 rounded-xl border border-slate-200 dark:border-slate-700 bg-white dark:bg-slate-800 p-4 transition-transform active:scale-95 shadow-sm">
          <span class="material-symbols-outlined text-primary">local_shipping</span>
          <span class="text-sm font-bold">Deliveries</span>
        </button>
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'scanPod'}))"
          class="flex items-center gap-3 rounded-xl border border-slate-200 dark:border-slate-700 bg-white dark:bg-slate-800 p-4 transition-transform active:scale-95 shadow-sm">
          <span class="material-symbols-outlined text-primary">document_scanner</span>
          <span class="text-sm font-bold">Scan POD</span>
        </button>
      </div>
    </section>

    <!-- Recent Alerts -->
    <section class="px-4 py-6">
      <div class="flex items-center justify-between mb-3">
        <h3 class="text-slate-900 dark:text-slate-100 text-sm font-bold uppercase tracking-wider">Recent Alerts</h3>
      </div>
      <div class="space-y-3">
        ${alerts.length === 0 ? `
          <div class="text-center p-6 text-slate-500 dark:text-slate-400">
             <span class="material-symbols-outlined text-4xl mb-2 opacity-50">notifications_off</span>
             <p class="text-sm">No recent alerts</p>
          </div>
        ` : ''}
        ${alerts.map((a: any) => {
  let icon = 'info';
  let colorClass = 'blue';
  if (a.isDelivered || a.statusId === 6 || a.statusId === 7) { icon = 'check_circle'; colorClass = 'emerald'; }
  else if (a.statusDesc.toLowerCase().includes('fail') || a.statusDesc.toLowerCase().includes('delay')) { icon = 'warning'; colorClass = 'orange'; }

  let dateStr = 'Just now';
  if (a.alertTime) {
    const date = new Date(a.alertTime);
    dateStr = date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', month: 'short', day: 'numeric' });
  }

  return `
          <div onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'trackDetail', docketNo:'${a.docketNo}'}))"
               class="flex gap-4 rounded-xl border-l-4 border-${colorClass}-500 bg-white dark:bg-slate-800 p-4 shadow-sm active:scale-[0.98] transition-all cursor-pointer">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-${colorClass}-100 dark:bg-${colorClass}-900/30 text-${colorClass}-600">
              <span class="material-symbols-outlined">${icon}</span>
            </div>
            <div class="flex-1 min-w-0">
              <div class="flex items-center justify-between">
                <h4 class="text-sm font-bold truncate pr-3">${a.statusDesc}</h4>
                <span class="text-[10px] text-slate-400 shrink-0">${dateStr}</span>
              </div>
              <p class="text-xs text-slate-500 dark:text-slate-400 mt-1 truncate">Docket ${a.docketNo}</p>
              ${a.location ? `<p class="text-[10px] text-slate-400 mt-0.5"><span class="material-symbols-outlined text-[10px] align-middle">place</span> ${a.location}</p>` : ''}
            </div>
          </div>
          `;
}).join('')}
      </div>
    </section>
  </main>

  <!-- Bottom Nav -->
  <nav class="fixed bottom-0 left-1/2 -translate-x-1/2 w-full max-w-md bg-white dark:bg-slate-900 border-t border-slate-200 dark:border-slate-800 flex items-center justify-around py-2 px-4 z-20">
    <a class="flex flex-col items-center gap-1 text-primary" href="#">
      <span class="material-symbols-outlined" style="font-variation-settings: 'FILL' 1">home</span>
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
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'scanPod'}))" class="flex flex-col items-center gap-1 text-slate-400 cursor-pointer transition-colors hover:text-primary">
      <span class="material-symbols-outlined">qr_code_scanner</span>
      <span class="text-[10px] font-bold">Scan POD</span>
    </a>
  </nav>
</div>
<script>
(function(){
  if(window._tmsToastReady)return;window._tmsToastReady=true;

  let startX = 0, startY = 0;
  document.addEventListener('touchstart', function(e) { startX = e.changedTouches[0].screenX; startY = e.changedTouches[0].screenY; }, {passive: true});
  document.addEventListener('touchend', function(e) {
    let diffX = e.changedTouches[0].screenX - startX;
    let diffY = e.changedTouches[0].screenY - startY;
    if (Math.abs(diffX) > Math.abs(diffY) && Math.abs(diffX) > 60) {
      window.ReactNativeWebView.postMessage(JSON.stringify({ type: diffX > 0 ? 'swipeRight' : 'swipeLeft' }));
    }
  }, {passive: true});
  function ec(){var c=document.getElementById('toast-container');if(!c){c=document.createElement('div');c.id='toast-container';document.body.appendChild(c);}return c;}
  var ICONS={success:'check_circle',error:'error_outline',warning:'warning_amber',info:'info'};
  window.showToast=function(type,title,message,duration){
    duration=duration||3200;
    var el=document.createElement('div');
    el.className='tms-toast tms-'+type;
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\\'\\.tms-toast\\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body></html>`;

export default function DashboardScreen({ navigation }: any) {
  const webviewRef = useRef<WebView>(null);
  const [stats, setStats] = useState<any>({});
  const [alerts, setAlerts] = useState<any[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isWebviewLoaded, setIsWebviewLoaded] = useState(false);

  // Re-trigger loader if user focuses screen and we need to fetch
  const fetchDashboardData = async () => {
    setIsLoading(true);
    setIsWebviewLoaded(false); // Reset webview loading state
    try {
      const response = await fetch(`${API_BASE}/dashboard-stats?userId=${session.userId || 0}`);
      const json = await response.json();
      if (json.isSuccess && json.data) {
        setStats(json.data.stats || {});
        setAlerts(json.data.alerts || []);
      }
    } catch (e) {
      console.warn('Failed to fetch dashboard stats', e);
    } finally {
      setIsLoading(false);
    }
  };

  useFocusEffect(
    React.useCallback(() => {
      fetchDashboardData();
    }, [])
  );

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      switch (msg.type) {
        case 'swipeLeft':
          navigation.replace('DocketDelivery');
          break;
        case 'swipeRight':
          // Home is the first tab, no screen to the left.
          break;
        case 'createDocket':
          navigation.navigate('DocketEntry');
          break;
        case 'updateDocketList':
          navigation.navigate('UpdateDocketList');
          break;
        case 'trackDocket':
          navigation.navigate('TrackDocketList');
          break;
        case 'docketDelivery':
          navigation.navigate('DocketDelivery');
          break;
        case 'scanPod':
          navigation.navigate('ScanPodSearch');
          break;
        case 'trackDetail':
          navigation.navigate('TrackDocketDetail', { docketNo: msg.docketNo });
          break;
        case 'userProfile':
          navigation.navigate('UserProfile');
          break;
        case 'logout':
          navigation.replace('Login');
          break;
      }
    } catch (e) {
      console.log('WebView message error:', e);
    }
  };

  const showLoader = isLoading || !isWebviewLoaded;

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />

      {showLoader && (
        <View style={[StyleSheet.absoluteFill, styles.loaderContainer]}>
          <ActivityIndicator size="large" color="#16A085" />
        </View>
      )}

      {/* Render WebView immediately so it can load, but hide via opacity if still loading */}
      {!isLoading && (
        <WebView
          ref={webviewRef}
          originWhitelist={['*']}
          source={{ html: typeof buildDashboardHtml === 'function' ? buildDashboardHtml(stats, alerts) : '' }}
          onMessage={handleMessage}
          onLoadEnd={() => setIsWebviewLoaded(true)}
          javaScriptEnabled={true}
          domStorageEnabled={true}
          showsVerticalScrollIndicator={false}
          bounces={false}
          style={[styles.webview, { opacity: showLoader ? 0 : 1 }]}
        />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#fff' },
  webview: { flex: 1, backgroundColor: 'transparent' },
  loaderContainer: { zIndex: 10, flex: 1, justifyContent: 'center', alignItems: 'center', backgroundColor: '#fff' },
});
