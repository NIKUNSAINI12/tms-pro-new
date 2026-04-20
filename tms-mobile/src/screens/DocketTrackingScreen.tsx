import React, { useRef, useState, useEffect } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView from 'react-native-webview';

import { API_BASE } from '../../index';

type TmsStatus = { codeId: number; codeDesc: string };

// Status CodeIds from CL_Master_General (CodeTypeId=77):
// 1=At Booking Location, 2=In Transit, 3=At Transshipment, 4=Pending For DRS
// 5=Gone For Delivery, 6=Delivered, 7=Part Delivery, 8=Fail Delivery, 9=UnDelivered
const DELIVERED_IDS = [6, 7]; // Delivered, Part Delivery
const IN_TRANSIT_IDS = [2, 3, 4, 5, 6, 7, 8, 9]; // anything past booking

// Global in-memory cache for statuses so we don't fetch them every time the screen opens
let cachedStatuses: TmsStatus[] | null = null;

function buildTrackingHtml(docketNo: string, data: any, routeParams: any, statuses: TmsStatus[], history: any[]): string {
  const totalPackages: number = data?.TotalPackages ?? data?.totalPackages ?? data?.Packages ?? data?.packages ?? 0;
  const totalWeight: number = data?.TotalChargedWeight ?? data?.totalChargedWeight ?? data?.TotalActualWeight ?? data?.totalActualWeight ?? data?.Weight ?? data?.weight ?? 0;
  const status = data?.DocketStatus || data?.docketStatus || data?.currentStatus || 'At Booking Location';
  const statusId: number = data?.StatusId || data?.statusId || 1;
  const getVal = (apiVal: any, routeVal: any) => {
    let val = routeVal || apiVal;
    if (typeof val === 'string') val = val.trim();
    return (val && val !== 'null' && val !== 'undefined') ? val : 'N/A';
  };
  const origin = getVal(data?.Origin || data?.origin, routeParams?.origin);
  const destination = getVal(data?.Destination || data?.destination, routeParams?.destination);
  const createdDate = data?.DocketDateTime || data?.createdDate || '';

  // Use StatusId for logical step progression — no text guessing
  const step1Done = true;
  const step2Done = IN_TRANSIT_IDS.includes(statusId);
  const step3Done = DELIVERED_IDS.includes(statusId);

  const stepCircle = (done: boolean, active: boolean, icon: string) => {
    if (done || active) {
      return `<div class="flex items-center justify-center w-10 h-10 rounded-full border border-white bg-primary text-white shadow shrink-0 z-10 ${active ? 'ring-4 ring-primary/20' : ''}">
        <span class="material-symbols-outlined text-lg">${icon}</span>
      </div>`;
    }
    return `<div class="flex items-center justify-center w-10 h-10 rounded-full border border-white bg-slate-200 dark:bg-slate-700 text-slate-400 shrink-0 z-10">
      <span class="material-symbols-outlined text-lg">${icon}</span>
    </div>`;
  };

  // Serialize the full status list as JSON to inject into the HTML
  const statusListJson = JSON.stringify(statuses.map(s => ({ id: s.codeId, label: s.codeDesc })));

  return `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<title>Track Docket - TMS</title>
<script src="https://cdn.tailwindcss.com?plugins=forms,container-queries"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script id="tailwind-config">
  tailwind.config = {
    darkMode: "class",
    theme: {
      extend: {
        colors: {
          "primary": "#16A085",
          "background-light": "#f6f6f8",
          "background-dark": "#121320",
        },
        fontFamily: { "display": ["Inter"] },
        borderRadius: {"DEFAULT": "0.25rem", "lg": "0.5rem", "xl": "0.75rem", "full": "9999px"},
      },
    },
  }
</script>
<style>
  body { font-family: 'Inter', sans-serif; }
  .material-symbols-outlined { font-variation-settings: 'FILL' 0, 'wght' 400, 'GRAD' 0, 'opsz' 24; }
  #toast-container{position:fixed;top:12px;left:12px;right:12px;z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;}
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
<script>
  // Statuses from CL_Master_General (CodeTypeId=77) injected from backend
  window.STATUS_OPTIONS = ${statusListJson};
  window.selectedStatusId = null;
  window.TOTAL_PACKAGES = ${totalPackages};

  // ── Packet stepper logic ──────────────────────────────────
  window.PACKET_MAX = window.TOTAL_PACKAGES; // dynamically updated per status
  window.getPacketCount = function() {
    return parseInt(document.getElementById('packetCount').value, 10) || 0;
  };

  window.stepPackets = function(delta) {
    if (window.selectedStatusId !== 6 && window.selectedStatusId !== 7) return;
    var input = document.getElementById('packetCount');
    var cur = parseInt(input.value, 10) || 0;
    var next = Math.max(1, Math.min(window.PACKET_MAX, cur + delta));
    input.value = next;
    window.updatePacketCounter();
  };

  window.updatePacketCounter = function() {
    var input = document.getElementById('packetCount');
    var total = window.TOTAL_PACKAGES;
    var max = window.PACKET_MAX;
    // Clamp: min 1, max depends on status (totalPackages for Delivered, totalPackages-1 for Partial)
    var raw = parseInt(input.value, 10);
    if (isNaN(raw) || raw < 1) raw = 1;
    if (raw > max) raw = max;
    input.value = raw;
    var count = raw;
    var counter = document.getElementById('packetCounter');
    if (counter) {
      counter.textContent = count + ' / ' + total + ' pkgs';
      counter.className = count < total
        ? 'text-xs font-bold text-amber-600'
        : 'text-xs font-bold text-emerald-600';
    }
  };

  window.setStepperLocked = function(locked) {
    var box = document.getElementById('stepperBox');
    var input = document.getElementById('packetCount');
    if (locked) {
      box.classList.add('opacity-50', 'pointer-events-none');
      input.setAttribute('readonly', 'true');
    } else {
      box.classList.remove('opacity-50', 'pointer-events-none');
      input.removeAttribute('readonly');
    }
  };

  window.filterStatusOptions = function(val) {
    const list = document.getElementById('statusDropdown');
    const filtered = window.STATUS_OPTIONS.filter(s =>
      s.label.toLowerCase().includes((val || '').toLowerCase())
    );
    if (filtered.length === 0) {
      list.innerHTML = '<div class="px-4 py-3 text-sm text-slate-500 text-center">No matches found</div>';
    } else {
      list.innerHTML = filtered.map(s =>
        '<div onmousedown="window.selectStatus(' + s.id + ',\\'' + s.label.replace(/\'/g, "\\'") + '\\')" class="px-4 py-3 text-sm font-semibold text-slate-700 hover:bg-slate-50 active:bg-slate-100 cursor-pointer border-b border-slate-100 last:border-0">' + s.label + '</div>'
      ).join('');
    }
  };

  window.showStatusOptions = function() {
    document.getElementById('statusDropdown').classList.remove('hidden');
    window.filterStatusOptions(document.getElementById('statusInput').value);
  };

  window.hideStatusOptions = function() {
    setTimeout(function() {
      const el = document.getElementById('statusDropdown');
      if (el) el.classList.add('hidden');
    }, 150);
  };

  window.selectStatus = function(id, label) {
    window.selectedStatusId = id;
    document.getElementById('statusInput').value = label;
    // Hide Remarks when Delivered (6) or Partial Delivered (7)
    var remarksRow = document.getElementById('remarksRow');
    if (id === 6 || id === 7) {
      remarksRow.classList.add('hidden');
    } else {
      remarksRow.classList.remove('hidden');
    }
    // Unlock stepper for Delivered (6) or Partial Delivered (7); lock for all others
    var isPartial = (id === 7);
    var isFullDelivered = (id === 6);
    if (isFullDelivered) {
      window.PACKET_MAX = window.TOTAL_PACKAGES;        // allow = total
      window.setStepperLocked(false);
      document.getElementById('packetCount').value = window.TOTAL_PACKAGES;
      window.updatePacketCounter();
    } else if (isPartial) {
      window.PACKET_MAX = window.TOTAL_PACKAGES - 1;   // cap at total-1
      window.setStepperLocked(false);
      // Reset to total-1 if current value is >= total
      var cur = parseInt(document.getElementById('packetCount').value, 10) || 0;
      if (cur >= window.TOTAL_PACKAGES) {
        document.getElementById('packetCount').value = window.TOTAL_PACKAGES - 1;
      }
      window.updatePacketCounter();
    } else {
      window.PACKET_MAX = window.TOTAL_PACKAGES;
      window.setStepperLocked(true);
      document.getElementById('packetCount').value = window.TOTAL_PACKAGES;
      window.updatePacketCounter();
    }
    window.hideStatusOptions();
  };

  window.submitStatus = function() {
    const label = document.getElementById('statusInput').value.trim();
    const isFullDelivered = window.selectedStatusId === 6;
    const isPartial = window.selectedStatusId === 7;
    const isDelivered = isFullDelivered || isPartial;
    const remarks = isDelivered ? '' : document.getElementById('remarksInput').value.trim();
    const packetCount = window.getPacketCount();
    const deliveredPackages = isPartial ? packetCount : (isFullDelivered ? window.TOTAL_PACKAGES : null);

    if (!label || window.selectedStatusId === null) {
      alert('Please select a status from the list.');
      return;
    }
    if (!isDelivered && !remarks) {
      alert('Remarks are required. Please enter a remark before updating.');
      return;
    }
    if (isPartial && (packetCount <= 0 || packetCount >= window.TOTAL_PACKAGES)) {
      alert('For partial delivery, packets must be between 1 and ' + (window.TOTAL_PACKAGES - 1) + '.');
      return;
    }
    window.ReactNativeWebView.postMessage(JSON.stringify({
      type: 'updateStatus',
      statusId: window.selectedStatusId,
      statusLabel: label,
      remarks: remarks,
      deliveredPackages: deliveredPackages
    }));
  };
</script>
</head>
<body class="bg-background-light dark:bg-background-dark text-slate-900 dark:text-slate-100 font-display">
<div class="relative flex min-h-screen w-full flex-col max-w-md mx-auto bg-white dark:bg-slate-900 shadow-xl overflow-x-hidden">
<!-- Header -->
<div class="flex items-center bg-white dark:bg-slate-900 p-4 pb-2 justify-between border-b border-slate-100 dark:border-slate-800">
  <div class="flex items-center gap-2">
    <div onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))"
      class="text-primary dark:text-slate-100 flex size-10 shrink-0 items-center justify-center rounded-full hover:bg-primary/10 cursor-pointer">
      <span class="material-symbols-outlined">arrow_back</span>
    </div>
  </div>
  <h2 class="text-slate-900 dark:text-slate-100 text-lg font-bold leading-tight tracking-tight flex-1 text-center">Track Docket</h2>
  <div class="flex items-center gap-2">
    <div onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'editDocket'}))"
      class="text-amber-600 bg-amber-50 dark:bg-amber-900/20 dark:text-amber-400 flex px-3 py-1.5 shrink-0 items-center justify-center rounded-full hover:bg-amber-100 dark:hover:bg-amber-900/40 cursor-pointer transition-colors border border-amber-200 dark:border-amber-800/30 shadow-sm">
      <span class="material-symbols-outlined text-sm mr-1">edit</span>
      <span class="text-xs font-bold uppercase tracking-wider">Edit</span>
    </div>
  </div>
</div>
<!-- Docket Info Bar -->
<div class="px-4 py-3 bg-primary/5 border-b border-primary/10">
  <div class="flex items-center justify-between">
    <div>
      <p class="text-xs text-slate-500 uppercase tracking-wider font-semibold">Docket No</p>
      <p class="text-lg font-bold text-primary">${docketNo}</p>
    </div>
    <div class="flex gap-3">
      ${totalPackages > 0 ? `<div class="text-center">
        <p class="text-[10px] text-slate-400 uppercase tracking-wide">Packets</p>
        <p class="text-sm font-bold text-slate-700">📦 ${totalPackages}</p>
      </div>` : ''}
      ${totalWeight > 0 ? `<div class="text-center">
        <p class="text-[10px] text-slate-400 uppercase tracking-wide">Weight</p>
        <p class="text-sm font-bold text-slate-700">⚖️ ${totalWeight} kg</p>
      </div>` : ''}
    </div>
  </div>
  <div class="flex gap-6 mt-2">
    <div>
      <p class="text-xs text-slate-400">From</p>
      <p class="text-sm font-semibold">${origin}</p>
    </div>
    <div>
      <p class="text-xs text-slate-400">To</p>
      <p class="text-sm font-semibold">${destination}</p>
    </div>
  </div>
</div>
<!-- Update Status Section -->
<div class="px-4 pt-5 pb-2">
  <p class="text-xs text-slate-500 uppercase tracking-wider font-semibold mb-3">Update Status</p>

  <!-- Status Dropdown -->
  <div class="relative z-50">
    <div class="flex items-center bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded-xl px-4 py-3 shadow-sm focus-within:border-primary focus-within:ring-1 focus-within:ring-primary">
      <input type="text" id="statusInput" placeholder="${statuses.length > 0 ? 'Select a status...' : 'Loading statuses...'}" autocomplete="off"
        class="flex-1 bg-transparent text-sm font-semibold text-slate-900 dark:text-slate-100 border-none outline-none focus:ring-0 p-0"
        oninput="window.selectedStatusId = null; window.filterStatusOptions(this.value)"
        onfocus="window.showStatusOptions()"
        onblur="window.hideStatusOptions()" />
      <span class="material-symbols-outlined text-slate-400 cursor-pointer" onclick="window.showStatusOptions()">
        arrow_drop_down
      </span>
    </div>
    <!-- Dropdown menu -->
    <div id="statusDropdown" class="hidden absolute left-0 right-0 top-full mt-2 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl shadow-lg overflow-hidden max-h-48 overflow-y-auto">
    </div>
  </div>

  <!-- Remarks input — hidden when Delivered (6) or Partial Delivered (7) is selected -->
  <div id="remarksRow" class="mt-3">
    <input type="text" id="remarksInput" placeholder="Remarks (required)"
      class="w-full bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded-xl px-4 py-3 text-sm text-slate-900 dark:text-slate-100 outline-none focus:border-primary focus:ring-1 focus:ring-primary" />
  </div>

  <!-- Packet Count Stepper — only editable when Partial Delivered (7) is selected -->
  <div id="stepperBox" class="mt-3 bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 opacity-50 pointer-events-none">
    <div class="flex items-center justify-between mb-1">
      <p class="text-xs text-slate-500 font-semibold uppercase tracking-wide">No. of Packets Delivered</p>
      <span id="packetCounter" class="text-xs font-bold text-emerald-600">${totalPackages} / ${totalPackages} pkgs</span>
    </div>
    <div class="flex items-center gap-3">
      <button onmousedown="window.stepPackets(-1)" class="w-10 h-10 rounded-full bg-white border border-slate-200 text-slate-700 text-xl font-bold flex items-center justify-center active:bg-slate-100 select-none shadow-sm">−</button>
      <input id="packetCount" type="number" value="${totalPackages}" min="1" max="${totalPackages > 0 ? totalPackages - 1 : 1}"
        oninput="window.updatePacketCounter()" readonly
        class="flex-1 text-center text-lg font-bold text-slate-900 bg-white border border-slate-200 rounded-xl py-2 outline-none focus:border-primary focus:ring-1 focus:ring-primary" />
      <button onmousedown="window.stepPackets(1)" class="w-10 h-10 rounded-full bg-white border border-slate-200 text-slate-700 text-xl font-bold flex items-center justify-center active:bg-slate-100 select-none shadow-sm">+</button>
    </div>
    <p class="text-[10px] text-slate-400 mt-2 text-center">Only editable when Partial Delivered is selected</p>
  </div>

  <button onclick="window.submitStatus()" class="w-full mt-4 py-3.5 rounded-xl bg-primary text-white font-bold text-sm shadow-md active:scale-95 transition-transform flex justify-center items-center gap-2">
    <span class="material-symbols-outlined text-base">update</span> Update Status
  </button>
</div>
<!-- Journey Status Section -->
<div class="flex-1 px-4 py-6">
  <div class="flex items-center justify-between mb-5">
    <h3 class="text-slate-900 dark:text-slate-100 text-lg font-bold leading-tight tracking-tight">Journey Status</h3>
    <span class="px-3 py-1 text-xs font-bold rounded-full uppercase bg-primary/10 text-primary">${status}</span>
  </div>
  ${history.length === 0
      ? `<div class="text-center text-slate-400 text-sm py-8">No status history yet.</div>`
      : `<div class="space-y-0">
      ${history.map((h: any, i: number) => {
        const isFirst = i === 0;
        const isLast = i === history.length - 1;
        const dateStr = (h.StatusDate || h.statusDate) ? new Date(h.StatusDate || h.statusDate).toLocaleString('en-IN', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' }) : '';
        const loc = h.Location || h.location || '';
        const remark = h.Remark || h.remark || '';
        const statusLabel = h.Status || h.status || 'Unknown';
        return `<div class="flex gap-3 relative">
          <div class="flex flex-col items-center">
            <div class="w-9 h-9 rounded-full ${isFirst ? 'bg-primary ring-4 ring-primary/20' : 'bg-slate-300 dark:bg-slate-600'} flex items-center justify-center shrink-0 z-10 shadow">
              <span class="material-symbols-outlined text-white text-sm">${isFirst ? 'radio_button_checked' : 'task_alt'}</span>
            </div>
            ${!isLast ? '<div class="w-0.5 flex-1 bg-slate-200 dark:bg-slate-700 mt-1 min-h-[24px]"></div>' : ''}
          </div>
          <div class="pb-6 flex-1">
            <p class="text-sm font-bold ${isFirst ? 'text-primary' : 'text-slate-900 dark:text-slate-100'}">${statusLabel}</p>
            ${loc ? `<p class="text-xs text-slate-500 mt-0.5"><span class="material-symbols-outlined text-[11px] align-middle">location_on</span> ${loc}</p>` : ''}
            ${remark ? `<p class="text-xs text-slate-400 mt-0.5 italic">"${remark}"</p>` : ''}
            <p class="text-[10px] text-slate-400 mt-1">${dateStr}</p>
          </div>
        </div>`;
      }).join('')}
    </div>`
    }
</div>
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

export default function DocketTrackingScreen({ navigation, route }: any) {
  const webviewRef = useRef<WebView>(null);
  const docketNo: string = route?.params?.docketNo || '';
  const [statuses, setStatuses] = useState<TmsStatus[]>([]);
  const [docketData, setDocketData] = useState<any>(route?.params || {});
  const [history, setHistory] = useState<any[]>([]);
  const [htmlContent, setHtmlContent] = useState(
    buildTrackingHtml(docketNo, route?.params || {}, route?.params || {}, [], []),
  );

  useEffect(() => {
    fetchDocketStatus();
    fetchStatuses();
  }, [docketNo]);

  const fetchStatuses = async () => {
    try {
      if (cachedStatuses) {
        setStatuses(cachedStatuses);
        return;
      }
      const response = await fetch(`${API_BASE}/statuses`);
      if (!response.ok) { return; }
      const result = await response.json();
      const list: TmsStatus[] = result?.Data || result?.data || [];
      cachedStatuses = list;
      setStatuses(list);
    } catch (error) {
      console.log('Could not fetch statuses:', error);
    }
  };

  const fetchDocketStatus = async () => {
    try {
      const response = await fetch(
        `${API_BASE}/docket-status/${encodeURIComponent(docketNo)}`,
      );
      if (!response.ok) { throw new Error('API error'); }
      const result = await response.json();
      // ModelResponse serializes as PascalCase: { IsSuccess, Data: { Summary: {...}, History: [...] } }
      const payload = result?.Data || result?.data || result || {};
      const data = payload?.Summary || payload?.summary || payload;
      const hist: any[] = payload?.History || payload?.history || [];
      setDocketData(data);
      setHistory(hist);
    } catch (error) {
      console.log('Could not fetch docket status:', error);
    }
  };

  // Reactively rebuild HTML whenever core state changes
  useEffect(() => {
    setHtmlContent(buildTrackingHtml(docketNo, docketData, route?.params || {}, statuses, history));
  }, [docketNo, docketData, statuses, history, route?.params]);

  const updateStatus = async (statusId: number, statusLabel: string, remarks: string, deliveredPackages?: number) => {
    try {
      const response = await fetch(`${API_BASE}/update-status`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ docketNo, statusId, remarks, deliveredPackages, podDocumentBase64: '' }),
      });
      if (!response.ok) throw new Error('Update failed');

      const isDelivery = statusLabel?.toLowerCase()?.includes('deliver');
      webviewRef.current?.injectJavaScript(`showToast('success','Status Updated','${statusLabel} recorded successfully.'); true;`);

      setTimeout(() => {
        if (isDelivery) {
          navigation.navigate('ScanPod', { docketNo, statusId });
        } else {
          // Clear stack; back from DocketDelivery → Dashboard
          navigation.reset({ index: 1, routes: [{ name: 'Dashboard' }, { name: 'DocketDelivery' }] });
        }
      }, 1200);
    } catch {
      webviewRef.current?.injectJavaScript(`showToast('error','Update Failed','Could not update status. Please try again.'); true;`);
    }
  };

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      if (msg.type === 'back') {
        if (msg.reload) {
          fetchDocketStatus(); // Refresh if we came back from an edit
        } else {
          navigation.goBack();
        }
      } else if (msg.type === 'editDocket') {
        navigation.navigate('UpdateDocket', { docketNo });
      } else if (msg.type === 'updateStatus') {
        updateStatus(msg.statusId, msg.statusLabel, msg.remarks || '', msg.deliveredPackages);
      }
    } catch (e) {
      console.log('WebView message error', e);
    }
  };

  // Listen for focus so we can reload the docket data if we just returned from UpdateDocketScreen
  useEffect(() => {
    const unsubscribe = navigation.addListener('focus', () => {
      fetchDocketStatus();
    });
    return unsubscribe;
  }, [navigation, docketNo]);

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
