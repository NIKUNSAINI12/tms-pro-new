import React, { useRef, useState, useEffect, useCallback } from 'react';
import {
  View, StyleSheet, StatusBar, ActivityIndicator, Alert,
  Modal, TouchableOpacity, Text, FlatList, SafeAreaView, Platform, PermissionsAndroid, Linking
} from 'react-native';
import WebView from 'react-native-webview';
import { useNetInfo } from '@react-native-community/netinfo';
import { OfflineView } from '../components/OfflineView';
import { useFocusEffect } from '@react-navigation/native';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { session } from './LoginScreen';
import { API_BASE, POD_BASE_URL } from '../constants/api';
import { getLocalAlerts, LocalAlert } from '../utils/localAlerts';
import { HighlightedTripBar } from '../components/GlobalActiveTripUI';
import { useActiveNav } from '../context/ActiveNavContext';
import AppFooter from '../components/AppFooter';

const buildDashboardHtml = (stats: any, drsStats: any, alerts: any[], supportPhone: string, menuAccess: any[]) => {
  const isVisible = (key: string) => {
    const item = menuAccess?.find((a: any) => a.menuKey === key || a.MenuKey === key);
    return item ? (item.isVisible || item.IsVisible) : false;
  };

  const docketButtons = [
    { key: 'createDocket', title: 'Create Docket', icon: 'add_box', class: 'col-span-2 bg-primary text-white border-primary/20 flex justify-center' },
    { key: 'trackDocket', title: 'Track Docket', icon: 'location_searching', iconColor: 'text-primary' },
    { key: 'updateDocketList', title: 'Update Docket', icon: 'edit_document', iconColor: 'text-primary' },
    { key: 'docketDelivery', title: 'Manual Deliveries', icon: 'local_shipping', iconColor: 'text-primary' },
    { key: 'scanPod', title: 'Scan POD', icon: 'qr_code_scanner', iconColor: 'text-primary' }
  ].filter(b => isVisible(b.key));

  const drsButtons = [
    { key: 'drsDelivery', title: 'DRS Delivery', icon: 'route', iconColor: 'text-emerald-600', class: 'bg-emerald-50 text-emerald-700 border-emerald-200 flex justify-center col-span-2' },
  ].filter(b => isVisible(b.key));

  const utilityButtons = [
    { key: 'printLabels', title: 'Print', icon: 'print', iconColor: 'text-orange-600', class: 'bg-orange-50 text-orange-700 border-orange-200 flex justify-center col-span-1' },
    { key: 'scan', title: 'Scan', icon: 'barcode_scanner', iconColor: 'text-blue-600', class: 'bg-blue-50 text-blue-700 border-blue-200 flex justify-center col-span-1' }
  ].filter(b => isVisible(b.key));

  const showDocket = docketButtons.length > 0;
  const showDrs = drsButtons.length > 0;
  const showUtils = utilityButtons.length > 0;
  const totalVisibleButtons = docketButtons.length + drsButtons.length + utilityButtons.length;

  const isCompact = showDocket && showDrs && totalVisibleButtons >= 5;

  const ui = isCompact ? {
    headerP: 'p-2', headerLogo: 'size-8', headerIcon: 'text-xl', headerText: 'text-base', headerBtn: 'h-7 w-7', headerBtnIcon: 'text-xs', headerNavIdx: 'h-9 w-9',
    mainPb: 'pb-24', greetingP: 'p-3', greetingTitle: 'text-xl', greetingSub: 'text-xs', greetingMb: 'mb-0.5',
    sectionMb: 'mb-3', statsPb: 'pb-2', cardP: 'p-2', cardGap: 'gap-0.5', cardText: 'text-[9px]', cardVal: 'text-base',
    btnP: 'p-2.5', btnText: 'text-xs', btnGap: 'gap-2', btnIcon: 'text-lg',
    subHeaderMb: 'mb-1.5', subHeaderText: 'text-[9px]'
  } : {
    headerP: 'p-4', headerLogo: 'size-10', headerIcon: 'text-2xl', headerText: 'text-lg', headerBtn: 'h-8 w-8', headerBtnIcon: 'text-sm', headerNavIdx: 'h-10 w-10',
    mainPb: 'pb-32', greetingP: 'p-4', greetingTitle: 'text-2xl', greetingSub: 'text-sm', greetingMb: 'mb-1',
    sectionMb: 'mb-6', statsPb: 'pb-4', cardP: 'p-3', cardGap: 'gap-1', cardText: 'text-[10px]', cardVal: 'text-xl',
    btnP: 'p-4', btnText: 'text-sm', btnGap: 'gap-3', btnIcon: 'text-xl',
    subHeaderMb: 'mb-3', subHeaderText: 'text-[10px]'
  };

  return `<!DOCTYPE html>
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
<style>html, body { height: 100%; margin: 0; padding: 0; } body { min-height: 100%; }  #toast-container{position:fixed;top:12px;left:12px;right:12px;z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;}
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
<div class="relative flex min-h-full w-full flex-col max-w-md mx-auto bg-background-light dark:bg-background-dark shadow-xl">

  <header class="flex items-center bg-white dark:bg-slate-900 ${ui.headerP} border-b border-slate-200 dark:border-slate-800 sticky top-0 z-10 justify-between">
    <div class="flex ${ui.headerLogo} shrink-0 items-center justify-center rounded-full bg-primary/10 text-primary">
      <span class="material-symbols-outlined ${ui.headerIcon}">local_shipping</span>
    </div>
    <h2 class="text-slate-900 dark:text-slate-100 ${ui.headerText} font-bold leading-tight tracking-tight flex-1 ml-3">TMS Pro</h2>
    <div class="flex items-center gap-1.5">
      <div class="flex items-center bg-slate-100 dark:bg-slate-800 rounded-lg px-1.5 py-0.5 mr-0.5">
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'callSupport', phone:'${supportPhone}'}))"
          class="flex ${ui.headerBtn} items-center justify-center rounded-full bg-primary text-white active:scale-95 transition-transform">
          <span class="material-symbols-outlined ${ui.headerBtnIcon}">call</span>
        </button>
      </div>
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'notifications'}))"
        class="relative flex items-center justify-center rounded-lg ${ui.headerNavIdx} bg-slate-100 dark:bg-slate-800 text-slate-700 dark:text-slate-300 active:scale-95 transition-transform">
        <span class="material-symbols-outlined text-xl">notifications</span>
        ${alerts.length > 0 ? `<span class="absolute top-1.5 right-1.5 flex h-1.5 w-1.5 rounded-full bg-red-500"></span>` : ''}
      </button>
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'userProfile'}))"
        class="h-9 w-9 rounded-full border-2 border-primary/20 bg-primary/10 flex items-center justify-center text-primary active:scale-95 transition-transform">
        <span class="material-symbols-outlined ${ui.headerIcon}">account_circle</span>
      </button>
    </div>
  </header>

  <main class="flex-1 ${ui.mainPb}">
    <div class="${ui.greetingP} bg-gradient-to-b from-white to-background-light dark:from-slate-900 dark:to-background-dark">
      <h1 class="${ui.greetingTitle} font-bold ${ui.greetingMb}">Hello, ${session.userName ? session.userName.split(' ')[0] : 'User'} 👋</h1>
      <p class="text-slate-500 dark:text-slate-400 ${ui.greetingSub}">Here is your fleet overview for today.</p>
    </div>

    <!-- Docket Section -->
    ${showDocket ? `
    <section class="${ui.sectionMb}">
      <!-- Docket Stats -->
      <div class="px-4 ${ui.statsPb}">
        <div class="grid grid-cols-3 gap-2">
          <div class="flex flex-col ${ui.cardGap} rounded-xl ${ui.cardP} bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <p class="text-slate-500 dark:text-slate-400 ${ui.cardText} font-bold uppercase tracking-tight">Booked</p>
            <p class="text-slate-900 dark:text-slate-100 ${ui.cardVal} font-bold">${stats.bookedCount ?? stats.BookedCount ?? 0}</p>
          </div>
          <div class="flex flex-col ${ui.cardGap} rounded-xl ${ui.cardP} bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <p class="text-slate-500 dark:text-slate-400 ${ui.cardText} font-bold uppercase tracking-tight">In Transit</p>
            <p class="text-slate-900 dark:text-slate-100 ${ui.cardVal} font-bold">${stats.inTransitCount ?? stats.InTransitCount ?? 0}</p>
          </div>
          <div class="flex flex-col ${ui.cardGap} rounded-xl ${ui.cardP} bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <p class="text-slate-500 dark:text-slate-400 ${ui.cardText} font-bold uppercase tracking-tight">Delivered</p>
            <p class="text-slate-900 dark:text-slate-100 ${ui.cardVal} font-bold">${stats.deliveredCount ?? stats.DeliveredCount ?? 0}</p>
          </div>
        </div>
      </div>

      <!-- Docket Buttons -->
      <div class="px-4">
        <h3 class="text-slate-400 dark:text-slate-500 ${ui.subHeaderText} font-bold uppercase tracking-widest ${ui.subHeaderMb} ml-1">Docket Management</h3>
        <div class="grid grid-cols-2 gap-2">
          ${docketButtons.map(b => `
            <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'${b.key}'}))"
              class="${b.class || 'bg-white dark:bg-slate-800 text-slate-900 dark:text-white border-slate-200 dark:border-slate-800'} flex items-center ${ui.btnGap} rounded-xl border ${ui.btnP} transition-transform active:scale-95 shadow-sm">
              <span class="material-symbols-outlined ${ui.btnIcon} ${b.iconColor || ''}">${b.icon}</span>
              <span class="${ui.btnText} font-bold">${b.title}</span>
            </button>
          `).join('')}
        </div>
      </div>
    </section>
    ` : ''}

    <!-- DRS Section -->
    ${showDrs ? `
    <section class="${ui.sectionMb}">
      <!-- DRS Stats (Orders) -->
      <div class="px-4 ${ui.statsPb}">
        <h3 class="text-slate-400 dark:text-slate-500 ${ui.subHeaderText} font-bold uppercase tracking-widest ${ui.subHeaderMb} ml-1">DRS Orders Status</h3>
        <div class="grid grid-cols-4 gap-2">
          <div class="flex flex-col items-center justify-center ${ui.cardP} rounded-xl bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <span class="${ui.cardText} font-bold text-slate-500 uppercase mb-0.5">Booked</span>
            <span class="${ui.cardVal} font-bold text-slate-900 dark:text-slate-100">${drsStats.bookedCount ?? drsStats.BookedCount ?? 0}</span>
          </div>
          <div class="flex flex-col items-center justify-center ${ui.cardP} rounded-xl bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <span class="${ui.cardText} font-bold text-slate-500 uppercase mb-0.5">Deliv.</span>
            <span class="${ui.cardVal} font-bold text-slate-900 dark:text-slate-100">${drsStats.deliveredCount ?? drsStats.DeliveredCount ?? 0}</span>
          </div>
          <div class="flex flex-col items-center justify-center ${ui.cardP} rounded-xl bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <span class="${ui.cardText} font-bold text-slate-500 uppercase mb-0.5">Partial</span>
            <span class="${ui.cardVal} font-bold text-slate-900 dark:text-slate-100">${drsStats.partiallyDeliveredCount ?? drsStats.PartiallyDeliveredCount ?? 0}</span>
          </div>
          <div class="flex flex-col items-center justify-center ${ui.cardP} rounded-xl bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 shadow-sm">
            <span class="${ui.cardText} font-bold text-slate-500 uppercase mb-0.5">Undeliv.</span>
            <span class="${ui.cardVal} font-bold text-slate-900 dark:text-slate-100">${drsStats.undeliveredCount ?? drsStats.UndeliveredCount ?? 0}</span>
          </div>
        </div>
      </div>

      <!-- DRS Buttons -->
      <div class="px-4">
        <h3 class="text-slate-400 dark:text-slate-500 ${ui.subHeaderText} font-bold uppercase tracking-widest ${ui.subHeaderMb} ml-1">DRS Actions</h3>
        <div class="grid grid-cols-2 gap-2">
          ${drsButtons.map(b => `
            <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'${b.key}'}))"
              class="${b.class || 'bg-white dark:bg-slate-800 text-slate-900 dark:text-white border-slate-200 dark:border-slate-800'} flex items-center ${ui.btnGap} rounded-xl border ${ui.btnP} transition-transform active:scale-95 shadow-sm">
              <span class="material-symbols-outlined ${ui.btnIcon} ${b.iconColor || ''}">${b.icon}</span>
              <span class="${ui.btnText} font-bold">${b.title}</span>
            </button>
          `).join('')}
        </div>
      </div>
    </section>
    ` : ''}
    
    <!-- Utility Section -->
    ${showUtils ? `
    <section class="${ui.sectionMb}">
      <div class="px-4">
        <h3 class="text-slate-400 dark:text-slate-500 ${ui.subHeaderText} font-bold uppercase tracking-widest ${ui.subHeaderMb} ml-1">Tools & Utilities</h3>
        <div class="grid grid-cols-2 gap-2">
          ${utilityButtons.map(b => `
            <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'${b.key}'}))"
              class="${b.class || 'bg-white dark:bg-slate-800 text-slate-900 dark:text-white border-slate-200 dark:border-slate-800'} flex items-center ${ui.btnGap} rounded-xl border ${ui.btnP} transition-transform active:scale-95 shadow-sm">
              <span class="material-symbols-outlined ${ui.btnIcon} ${b.iconColor || ''}">${b.icon}</span>
              <span class="${ui.btnText} font-bold">${b.title}</span>
            </button>
          `).join('')}
        </div>
      </div>
    </section>
    ` : ''}

    <!-- Recent Alerts -->

    <section class="px-4 py-4">
      <div class="flex items-center justify-between mb-3 ml-1">
        <h3 class="text-slate-400 dark:text-slate-500 text-[10px] font-bold uppercase tracking-widest">Recent Alerts</h3>
      </div>
      <div class="space-y-3">
        ${alerts.length === 0 ? `
          <div class="text-center p-6 text-slate-500 dark:text-slate-400">
             <span class="material-symbols-outlined text-4xl mb-2 opacity-30">notifications_off</span>
             <p class="text-xs font-medium">No recent alerts</p>
          </div>
        ` : ''}
        ${alerts.map((a: any) => {
    const sDesc = a.statusDesc || a.StatusDesc || 'Status Update';
    const dNo = a.docketNo || a.DocketNo || '';
    const aTime = a.alertTime || a.AlertTime;
    const isDeliv = a.isDelivered || a.IsDelivered;
    const sId = a.statusId || a.StatusId;

    let icon = 'info';
    let colorClass = 'blue';
    if (isDeliv || sId === 6 || sId === 7) { icon = 'check_circle'; colorClass = 'emerald'; }
    else if (sDesc.toLowerCase().includes('fail') || sDesc.toLowerCase().includes('delay')) { icon = 'warning'; colorClass = 'orange'; }

    let dateStr = 'Just now';
    if (aTime) {
      const date = new Date(aTime);
      dateStr = date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', month: 'short', day: 'numeric' });
    }

    return `
          <div onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'trackDetail', docketNo:'${dNo}'}))"
               class="flex gap-4 rounded-xl border-l-4 border-${colorClass}-500 bg-white dark:bg-slate-800 p-4 shadow-sm active:scale-[0.98] transition-all cursor-pointer">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-${colorClass}-100 dark:bg-${colorClass}-900/30 text-${colorClass}-600">
              <span class="material-symbols-outlined">${icon}</span>
            </div>
            <div class="flex-1 min-w-0">
              <div class="flex items-center justify-between">
                <h4 class="text-sm font-bold truncate pr-3">${sDesc}</h4>
                <span class="text-[10px] text-slate-400 shrink-0">${dateStr}</span>
              </div>
              <p class="text-xs text-slate-500 dark:text-slate-400 mt-1 truncate">Docket ${dNo}</p>
            </div>
          </div>
          `;
  }).join('')}
      </div>
    </section>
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
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\\'\\.tms-toast\\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body></html>`;
};

export default function DashboardScreen({ navigation }: any) {
  const { isConnected } = useNetInfo();
  const webviewRef = useRef<WebView>(null);
  const [stats, setStats] = useState<any>({});
  const [drsStats, setDrsStats] = useState<any>({});
  const [menuAccess, setMenuAccess] = useState<any[]>([]);
  const [alerts, setAlerts] = useState<any[]>([]);
  const [supportPhone, setSupportPhone] = useState<string>('...');
  const [isLoading, setIsLoading] = useState(true);
  const [isWebviewLoaded, setIsWebviewLoaded] = useState(false);
  const { initForUser, clearSession, setNavMenuAccess } = useActiveNav();

  const [showScanModal, setShowScanModal] = useState(false);

  const onRetry = useCallback(() => fetchDashboardData(), []);

  // Notification panel state
  const [showNotif, setShowNotif] = useState(false);
  const [notifDate, setNotifDate] = useState<string>(new Date().toISOString().split('T')[0]);
  const [notifAlerts, setNotifAlerts] = useState<any[]>([]);
  const [notifLoading, setNotifLoading] = useState(false);
  const [showDatePicker, setShowDatePicker] = useState(false);

  const todayStr = () => new Date().toISOString().split('T')[0];

  const isMenuVisible = (key: string) => {
    const item = menuAccess?.find((a: any) => a.menuKey === key || a.MenuKey === key);
    return item ? (item.isVisible || item.IsVisible) : false;
  };

  const fetchNotifications = async (date: string) => {
    if (!session.accessToken) return;
    setNotifLoading(true);
    try {
      const res = await fetch(
        `${API_BASE}/dashboard-stats?userId=${session.userId || 0}&fromDate=${date}&toDate=${date}`,
        { headers: { 'Authorization': `Bearer ${session.accessToken}` } }
      );
      const json = await res.json();
      if (json.isSuccess && json.data) {
        setNotifAlerts(json.data.alerts || []);
      }
    } catch (e) {
      console.warn('Failed to fetch notifications', e);
    } finally {
      setNotifLoading(false);
    }
  };

  const openNotifPanel = () => {
    const today = todayStr();
    setNotifDate(today);
    setShowNotif(true);
    fetchNotifications(today);
  };

  const shiftDate = (days: number) => {
    const d = new Date(notifDate);
    d.setDate(d.getDate() + days);
    const str = d.toISOString().split('T')[0];
    setNotifDate(str);
    fetchNotifications(str);
  };

  const formatAlertDate = (iso: string) => {
    if (!iso) return '';
    const d = new Date(iso);
    return d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  };

  const formatNotifDate = (str: string) => {
    const d = new Date(str + 'T00:00:00');
    return d.toLocaleDateString([], { weekday: 'short', day: 'numeric', month: 'short', year: 'numeric' });
  };

  const fetchSupportContact = async () => {
    try {
      const res = await fetch(`${API_BASE}/support-contact?compId=${session.companyId || 0}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken}` }
      });
      const json = await res.json();
      if (json.isSuccess && json.data) {
        setSupportPhone(json.data.phoneNumber || json.data.PhoneNumber || 'N/A');
      }
    } catch (e) {
      console.warn('Failed to fetch support contact', e);
    }
  };

  const fetchDashboardData = async () => {
    console.log('--- fetchDashboardData started');
    if (!session.accessToken) {
      console.warn('fetchDashboardData aborted: missing accessToken');
      setIsLoading(false);
      return;
    }
    setIsLoading(true);
    setIsWebviewLoaded(false);
    try {
      const today = todayStr();
      const response = await fetch(
        `${API_BASE}/dashboard-stats?userId=${session.userId || 0}&fromDate=${today}&toDate=${today}`,
        { headers: { 'Authorization': `Bearer ${session.accessToken}`, 'Content-Type': 'application/json' } }
      );
      const json = await response.json();
      if (json.isSuccess && json.data) {
        const d = json.data;
        setStats(d.stats || d.Stats || {});
        setDrsStats(d.drsStats || d.DrsStats || {});
        const menuData = d.menuAccess || d.MenuAccess || [];
        setMenuAccess(menuData);
        setNavMenuAccess(menuData);  // Push to context so AppFooter updates immediately
        AsyncStorage.setItem('cachedMenuAccess', JSON.stringify(menuData));
        const serverAlerts = d.alerts || d.Alerts || [];
        const local = await getLocalAlerts();
        
        // Merge: Local first, then server alerts that aren't duplications
        const merged = [...local];
        serverAlerts.forEach((sa: any) => {
          if (!merged.some(m => m.DocketNo === sa.DocketNo || m.DocketNo === sa.docketNo)) {
            merged.push(sa);
          }
        });

        setAlerts(merged.slice(0, 10)); // Keep top 10
      }
    } catch (e) {
      console.warn('Failed to fetch dashboard stats', e);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    if (session.accessToken) fetchSupportContact();
  }, [session.accessToken]);

  useEffect(() => {
    const requestPermissions = async () => {
      if (Platform.OS === 'android') {
        try {
          await PermissionsAndroid.requestMultiple([
            PermissionsAndroid.PERMISSIONS.ACCESS_FINE_LOCATION,
            PermissionsAndroid.PERMISSIONS.CAMERA,
          ]);
        } catch (err) {
          console.warn(err);
        }
      }
    };
    requestPermissions();
  }, []);

  useFocusEffect(
    React.useCallback(() => {
      fetchDashboardData();
      if (session.userId) {
        initForUser(session.userId, session.accessToken);
      }
    }, [])
  );

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      switch (msg.type) {
        case 'scan':
          setShowScanModal(true);
          break;
        case 'createDocket':
          setShowNotif(false);
          navigation.navigate('DocketEntry');
          break;
        case 'updateDocketList':
          setShowNotif(false);
          navigation.navigate('UpdateDocketList');
          break;
        case 'trackDocket':
          setShowNotif(false);
          navigation.navigate('TrackDocketList');
          break;
        case 'docketDelivery':
          setShowNotif(false);
          navigation.navigate('DocketDelivery');
          break;
        case 'scanPod':
          setShowNotif(false);
          navigation.navigate('ScanPodSearch');
          break;
        case 'drsDelivery':
          setShowNotif(false);
          navigation.navigate('DrsDeliveryList');
          break;
        case 'printLabels':
          setShowNotif(false);
          navigation.navigate('PrintLabelPrinter');
          break;
        case 'trackDetail':
          setShowNotif(false);
          navigation.navigate('TrackDocketDetail', { docketNo: msg.docketNo });
          break;
        case 'notifications':
          openNotifPanel();
          break;
        case 'userProfile':
          navigation.navigate('UserProfile');
          break;
        case 'callSupport':
          const phoneNumber = msg.phone || supportPhone;
          Alert.alert(
            "Call Support",
            `Do you want to call support at ${phoneNumber}?`,
            [
              { text: "No", style: "cancel" },
              { text: "Yes", onPress: () => { try { Linking.openURL(`tel:${phoneNumber}`); } catch (e) { } } }
            ]
          );
          break;
        case 'logout':
          (async () => {
            try {
              const refreshToken = await AsyncStorage.getItem('refreshToken');
              if (refreshToken && session.accessToken) {
                await fetch(`${API_BASE}/Logout`, {
                  method: 'POST',
                  headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${session.accessToken}` },
                  body: JSON.stringify({ refreshToken })
                });
              }
            } catch (e) { }
            finally {
              await AsyncStorage.removeItem('accessToken');
              await AsyncStorage.removeItem('refreshToken');
              session.accessToken = ''; session.refreshToken = '';
              clearSession();
              navigation.replace('Login');
            }
          })();
          break;
      }
    } catch (e) { }
  };

  if (isConnected === false) {
    return <OfflineView onRetry={onRetry} />;
  }

  const showLoader = isLoading || !isWebviewLoaded;
  const isToday = notifDate === todayStr();

  // Button logic for UI (WebView part is handled inside buildDashboardHtml)
  // This part is React Native

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
      <HighlightedTripBar />

      {showLoader && (
        <View style={[StyleSheet.absoluteFill, styles.loaderContainer]}>
          <ActivityIndicator size="large" color="#16A085" />
        </View>
      )}

      {!isLoading && (
        <WebView
          ref={webviewRef}
          originWhitelist={['*']}
          source={{ html: typeof buildDashboardHtml === 'function' ? buildDashboardHtml(stats, drsStats, alerts, supportPhone, menuAccess) : '' }}
          onMessage={handleMessage}
          onLoadEnd={() => setIsWebviewLoaded(true)}
          javaScriptEnabled={true}
          domStorageEnabled={true}
          showsVerticalScrollIndicator={false}
          bounces={false}
          style={[styles.webview, { opacity: showLoader ? 0 : 1 }]}
        />
      )}

      {/* Scan Selection Modal */}
      <Modal visible={showScanModal} transparent animationType="fade" onRequestClose={() => setShowScanModal(false)}>
        <TouchableOpacity style={styles.modalOverlay} activeOpacity={1} onPress={() => setShowScanModal(false)}>
          <View style={styles.scanModalContent}>
            <View style={styles.modalHeader}>
              <Text style={styles.modalTitle}>Choose Scanning Module</Text>
              <TouchableOpacity onPress={() => setShowScanModal(false)} style={styles.closeBtn}>
                <Text style={styles.closeBtnText}>×</Text>
              </TouchableOpacity>
            </View>
            <View style={[styles.scanOptions, { flexWrap: 'wrap' }]}>
              {isMenuVisible('scan_prs') && (
                <TouchableOpacity
                  style={[styles.scanCard, { borderColor: '#7C3AED', width: '47%', flex: 0 }]}
                  onPress={() => { setShowScanModal(false); navigation.navigate('PrsDrsScan', { mode: 'PRS' }); }}
                >
                  <View style={[styles.scanIconBg, { backgroundColor: '#F5F3FF' }]}>
                    <Text style={{ fontSize: 32 }}>📦</Text>
                  </View>
                  <Text style={styles.scanCardTitle}>PRS</Text>
                  <Text style={styles.scanCardSub}>Pick-up</Text>
                </TouchableOpacity>
              )}

              {isMenuVisible('scan_drs') && (
                <TouchableOpacity
                  style={[styles.scanCard, { borderColor: '#10B981', width: '47%', flex: 0 }]}
                  onPress={() => { setShowScanModal(false); navigation.navigate('PrsDrsScan', { mode: 'DRS' }); }}
                >
                  <View style={[styles.scanIconBg, { backgroundColor: '#ECFDF5' }]}>
                    <Text style={{ fontSize: 32 }}>🚚</Text>
                  </View>
                  <Text style={styles.scanCardTitle}>DRS</Text>
                  <Text style={styles.scanCardSub}>Delivery</Text>
                </TouchableOpacity>
              )}

              {isMenuVisible('scan_ls') && (
                <TouchableOpacity
                  style={[styles.scanCard, { borderColor: '#3B82F6', width: '47%', flex: 0 }]}
                  onPress={() => { setShowScanModal(false); navigation.navigate('PrsDrsScan', { mode: 'LS' }); }}
                >
                  <View style={[styles.scanIconBg, { backgroundColor: '#EFF6FF' }]}>
                    <Text style={{ fontSize: 32 }}>📑</Text>
                  </View>
                  <Text style={styles.scanCardTitle}>LS</Text>
                  <Text style={styles.scanCardSub}>Loading Sheet</Text>
                </TouchableOpacity>
              )}

              {isMenuVisible('scan_stock') && (
                <TouchableOpacity
                  style={[styles.scanCard, { borderColor: '#F59E0B', width: '47%', flex: 0 }]}
                  onPress={() => { setShowScanModal(false); navigation.navigate('PrsDrsScan', { mode: 'STOCK' }); }}
                >
                  <View style={[styles.scanIconBg, { backgroundColor: '#FFFBEB' }]}>
                    <Text style={{ fontSize: 32 }}>🏢</Text>
                  </View>
                  <Text style={styles.scanCardTitle}>Stock</Text>
                  <Text style={styles.scanCardSub}>Godown Audit</Text>
                </TouchableOpacity>
              )}
            </View>
          </View>
        </TouchableOpacity>
      </Modal>

      <AppFooter />

      {/* Notification Panel Modal */}
      <Modal visible={showNotif} animationType="slide" transparent={false} onRequestClose={() => setShowNotif(false)}>
        <SafeAreaView style={styles.notifSafe}>
          {/* Header */}
          <View style={styles.notifHeader}>
            <TouchableOpacity onPress={() => setShowNotif(false)} style={styles.notifBackBtn}>
              <Text style={styles.notifBackIcon}>←</Text>
            </TouchableOpacity>
            <Text style={styles.notifTitle}>Notifications</Text>
            <TouchableOpacity onPress={() => { const t = todayStr(); setNotifDate(t); fetchNotifications(t); }} style={styles.notifTodayBtn}>
              <Text style={[styles.notifTodayText, isToday && { color: '#7C3AED' }]}>Today</Text>
            </TouchableOpacity>
          </View>

          {/* Date Navigator / Picker Toggle */}
          <View style={styles.dateNav}>
            <TouchableOpacity onPress={() => shiftDate(-1)} style={styles.dateNavBtn}>
              <Text style={styles.dateNavArrow}>‹</Text>
            </TouchableOpacity>
            <TouchableOpacity onPress={() => setShowDatePicker(true)} style={{ flex: 1, alignItems: 'center' }}>
              <Text style={styles.dateNavText}>{formatNotifDate(notifDate)} ▾</Text>
            </TouchableOpacity>
            <TouchableOpacity onPress={() => shiftDate(1)} style={[styles.dateNavBtn, isToday && styles.dateNavBtnDisabled]} disabled={isToday}>
              <Text style={[styles.dateNavArrow, isToday && { color: '#CBD5E1' }]}>›</Text>
            </TouchableOpacity>
          </View>

          {/* Custom Date Picker Modal */}
          <Modal visible={showDatePicker} transparent animationType="fade" onRequestClose={() => setShowDatePicker(false)}>
            <TouchableOpacity style={styles.pickerOverlay} activeOpacity={1} onPress={() => setShowDatePicker(false)}>
              <View style={styles.pickerContent}>
                <Text style={styles.pickerTitle}>Select Date</Text>
                <FlatList
                  data={Array.from({ length: 14 }, (_, i) => {
                    const d = new Date();
                    d.setDate(d.getDate() - i);
                    return d.toISOString().split('T')[0];
                  })}
                  keyExtractor={i => i}
                  numColumns={2}
                  renderItem={({ item }) => (
                    <TouchableOpacity
                      style={[styles.pickerItem, notifDate === item && styles.pickerItemSelected]}
                      onPress={() => {
                        setNotifDate(item);
                        fetchNotifications(item);
                        setShowDatePicker(false);
                      }}
                    >
                      <Text style={[styles.pickerItemText, notifDate === item && { color: '#fff' }]}>
                        {item === todayStr() ? 'Today' : new Date(item + 'T00:00:00').toLocaleDateString([], { day: '2-digit', month: 'short' })}
                      </Text>
                    </TouchableOpacity>
                  )}
                />
              </View>
            </TouchableOpacity>
          </Modal>

          {/* List */}
          {notifLoading ? (
            <View style={styles.notifCenter}>
              <ActivityIndicator size="large" color="#16A085" />
            </View>
          ) : notifAlerts.length === 0 ? (
            <View style={styles.notifCenter}>
              <Text style={styles.notifEmptyIcon}>🔔</Text>
              <Text style={styles.notifEmptyText}>No notifications for this date</Text>
            </View>
          ) : (
            <FlatList
              data={notifAlerts}
              keyExtractor={(_, i) => String(i)}
              contentContainerStyle={{ padding: 16, paddingBottom: 32 }}
              renderItem={({ item }) => {
                const isDelivered = item.isDelivered || item.IsDelivered;
                const statusDesc = item.statusDesc || item.StatusDesc || 'Status Update';
                const docketNo = item.docketNo || item.DocketNo || '';
                const location = item.location || item.Location || '';
                const alertTime = item.alertTime || item.AlertTime || '';
                const remark = item.remark || item.Remark || '';
                const dotColor = isDelivered ? '#10B981' : '#3B82F6';
                return (
                  <TouchableOpacity
                    style={styles.notifCard}
                    activeOpacity={0.75}
                    onPress={() => {
                      setShowNotif(false);
                      setTimeout(() => navigation.navigate('TrackDocketDetail', { docketNo }), 300);
                    }}
                  >
                    <View style={[styles.notifDot, { backgroundColor: dotColor }]} />
                    <View style={{ flex: 1 }}>
                      <View style={styles.notifCardRow}>
                        <Text style={styles.notifCardStatus} numberOfLines={1}>{statusDesc}</Text>
                        <Text style={styles.notifCardTime}>{formatAlertDate(alertTime)}</Text>
                      </View>
                      <Text style={styles.notifCardDocket}>Docket: {docketNo}</Text>
                      {!!location && <Text style={styles.notifCardLocation}>📍 {location}</Text>}
                      {!!remark && <Text style={styles.notifCardRemark} numberOfLines={1}>{remark}</Text>}
                    </View>
                    <Text style={styles.notifChevron}>›</Text>
                  </TouchableOpacity>
                );
              }}
            />
          )}
        </SafeAreaView>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#fff' },
  webview: { flex: 1, backgroundColor: 'transparent' },
  loaderContainer: { zIndex: 10, flex: 1, justifyContent: 'center', alignItems: 'center', backgroundColor: '#fff' },

  // Notification Modal
  notifSafe: { flex: 1, backgroundColor: '#F8FAFC' },
  notifHeader: { flexDirection: 'row', alignItems: 'center', backgroundColor: '#fff', paddingHorizontal: 16, paddingVertical: 14, borderBottomWidth: 1, borderBottomColor: '#E2E8F0' },
  notifBackBtn: { width: 36, height: 36, alignItems: 'center', justifyContent: 'center', marginRight: 8 },
  notifBackIcon: { fontSize: 22, color: '#334155', fontWeight: '700' },
  notifTitle: { flex: 1, fontSize: 17, fontWeight: '700', color: '#0F172A' },
  notifTodayBtn: { paddingHorizontal: 12, paddingVertical: 6, borderRadius: 8, backgroundColor: '#F1F5F9' },
  notifTodayText: { fontSize: 13, fontWeight: '600', color: '#475569' },
  dateNav: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 16, paddingVertical: 12, backgroundColor: '#fff', borderBottomWidth: 1, borderBottomColor: '#E2E8F0' },
  dateNavBtn: { width: 40, height: 40, alignItems: 'center', justifyContent: 'center', borderRadius: 10, backgroundColor: '#F1F5F9' },
  dateNavBtnDisabled: { backgroundColor: '#F8FAFC' },
  dateNavArrow: { fontSize: 24, color: '#334155', fontWeight: '700' },
  dateNavText: { fontSize: 14, fontWeight: '600', color: '#1E293B' },
  notifCenter: { flex: 1, alignItems: 'center', justifyContent: 'center', gap: 12 },
  notifEmptyIcon: { fontSize: 48 },
  notifEmptyText: { fontSize: 14, color: '#94A3B8', fontWeight: '500' },
  notifCard: { flexDirection: 'row', alignItems: 'flex-start', gap: 12, backgroundColor: '#fff', borderRadius: 12, padding: 14, marginBottom: 10, shadowColor: '#000', shadowOffset: { width: 0, height: 1 }, shadowOpacity: 0.06, shadowRadius: 4, elevation: 2 },
  notifDot: { width: 10, height: 10, borderRadius: 5, marginTop: 5, flexShrink: 0 },
  notifCardRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 2 },
  notifCardStatus: { fontSize: 13, fontWeight: '700', color: '#1E293B', flex: 1, marginRight: 8 },
  notifCardTime: { fontSize: 11, color: '#94A3B8', flexShrink: 0 },
  notifCardDocket: { fontSize: 12, color: '#64748B', fontWeight: '500' },
  notifCardLocation: { fontSize: 11, color: '#94A3B8', marginTop: 2 },
  notifCardRemark: { fontSize: 11, color: '#94A3B8', marginTop: 2, fontStyle: 'italic' },
  notifChevron: { fontSize: 20, color: '#CBD5E1', alignSelf: 'center', marginLeft: 4 },
  pickerOverlay: { flex: 1, backgroundColor: 'rgba(0,0,0,0.4)', justifyContent: 'center', alignItems: 'center' },
  pickerContent: { backgroundColor: '#fff', width: '85%', borderRadius: 20, padding: 20, elevation: 10, maxHeight: 400 },
  pickerTitle: { fontSize: 18, fontWeight: '700', color: '#1E293B', marginBottom: 15, textAlign: 'center' },
  pickerItem: { flex: 1, padding: 12, margin: 5, borderRadius: 10, backgroundColor: '#F1F5F9', alignItems: 'center' },
  pickerItemSelected: { backgroundColor: '#16A085' },
  pickerItemText: { fontSize: 13, fontWeight: '600', color: '#475569' },

  // New Scan Modal Styles
  modalOverlay: { flex: 1, backgroundColor: 'rgba(15, 23, 42, 0.6)', justifyContent: 'flex-end' },
  scanModalContent: { backgroundColor: '#fff', borderTopLeftRadius: 32, borderTopRightRadius: 32, padding: 24, paddingBottom: 40 },
  modalHeader: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 24 },
  modalTitle: { fontSize: 20, fontWeight: '800', color: '#0F172A' },
  closeBtn: { width: 32, height: 32, borderRadius: 16, backgroundColor: '#F1F5F9', alignItems: 'center', justifyContent: 'center' },
  closeBtnText: { fontSize: 24, color: '#64748B', fontWeight: '300', marginTop: -2 },
  scanOptions: { flexDirection: 'row', gap: 16 },
  scanCard: { flex: 1, padding: 20, borderRadius: 24, borderWidth: 2, alignItems: 'center', backgroundColor: '#fff', shadowColor: '#000', shadowOffset: { width: 0, height: 4 }, shadowOpacity: 0.05, shadowRadius: 10, elevation: 3 },
  scanIconBg: { width: 64, height: 64, borderRadius: 20, alignItems: 'center', justifyContent: 'center', marginBottom: 12 },
  scanCardTitle: { fontSize: 15, fontWeight: '700', color: '#1E293B', marginBottom: 4 },
  scanCardSub: { fontSize: 11, color: '#94A3B8', textAlign: 'center' },
});
