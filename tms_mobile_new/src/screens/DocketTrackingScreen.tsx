import React, { useRef, useState, useEffect } from 'react';
import { useRoute, useNavigation, useFocusEffect } from '@react-navigation/native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { View, StyleSheet, Alert, StatusBar } from 'react-native';
import WebView from 'react-native-webview';
import AsyncStorage from '@react-native-async-storage/async-storage';

import { API_BASE, DELETE_STATUS_API, DELETE_POD_API } from '../constants/api';
import { session } from './LoginScreen';
import { useActiveNav } from '../context/ActiveNavContext';
import AppFooter from '../components/AppFooter'; // Assuming AppFooter is a new component

type TmsStatus = { codeId: number; codeDesc: string };

// Status CodeIds from CL_Master_General (CodeTypeId=77):
// 1=At Booking Location, 2=In Transit, 3=At Transshipment, 4=Pending For DRS
// 5=Gone For Delivery, 6=Delivered, 7=Part Delivery, 8=Fail Delivery, 9=UnDelivered
const DELIVERED_IDS = [6, 7]; // Delivered, Part Delivery
const IN_TRANSIT_IDS = [2, 3, 4, 5, 6, 7, 8, 9]; // anything past booking

// Global in-memory cache for statuses so we don't fetch them every time the screen opens
let cachedStatuses: TmsStatus[] | null = null;

function buildTrackingHtml(
  docketNo: string,
  dData: any,
  params: any,
  statuses: TmsStatus[],
  history: any[],
  pods: any[] = [],
  canDeleteHistory: boolean = false,
  canDeletePod: boolean = false,
  userData: any = null
) {
  // Inject the permission flag into the global JS context of the WebView
  const injectPermissions = `<script>window.CAN_DELETE_HISTORY = ${canDeleteHistory};</script>`;
  const status = dData?.DocketStatus || dData?.docketStatus || params?.docketStatus || 'Pending';
  const totalPackages = dData?.TotalPackages || dData?.totalPackages || dData?.NoOfPkt || dData?.NoofPkt || params?.totalPackages || 0;
  const totalWeight = dData?.TotalActualWeight || dData?.totalActualWeight || params?.totalWeight || 0;
  const statusId: number = dData?.StatusId || dData?.statusId || 1;
  const getVal = (apiVal: any, routeVal: any) => {
    let val = routeVal || apiVal;
    if (typeof val === 'string') val = val.trim();
    return (val && val !== 'null' && val !== 'undefined') ? val : 'N/A';
  };
  const origin = getVal(dData?.Origin || dData?.origin, params?.origin);
  const destination = getVal(dData?.Destination || dData?.destination, params?.destination);
  const createdDate = dData?.DocketDateTime || dData?.createdDate || '';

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
${injectPermissions}
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" name="viewport"/>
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
    ${pods && pods.length > 0 ? `
    <div class="px-4 pb-4">
      <div class="flex items-center gap-2 mb-3">
        <span class="material-symbols-outlined text-primary">photo_camera</span>
        <h3 class="text-slate-900 dark:text-slate-100 text-base font-bold">Proof of Delivery</h3>
        <span class="px-2 py-0.5 text-xs font-bold rounded-full bg-primary/10 text-primary">${pods.length} photo${pods.length > 1 ? 's' : ''}</span>
      </div>
      <div class="flex gap-3 overflow-x-auto pb-2">
        ${pods.map((p: any) => {
          const url = p.PodUrl || p.podUrl || '';
          const pid = p.PodId || p.podId || 0;
          return url ? `
          <div class="relative group shrink-0 w-36 h-36 rounded-xl overflow-hidden border border-slate-200 shadow-sm bg-slate-100">
            <img src="${url}" alt="POD" style="width:100%;height:100%;object-fit:cover" onclick="window.openFullScreen('${url}')" />
            ${canDeletePod ? `
            <button onclick="event.stopPropagation(); window.deletePod(${pid})" 
              class="absolute top-2 right-2 w-8 h-8 rounded-full bg-red-500/90 text-white flex items-center justify-center shadow-lg active:scale-90 transition-all border border-white/50">
              <span class="material-symbols-outlined text-sm">delete</span>
            </button>` : ''}
          </div>` : '';
        }).join('')}
      </div>
    </div>` : ''}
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
        const hId = h.HistoryId || h.historyId || 0;
        const isActive = h.IsActive !== false;
        if (!isActive) return ''; 

        const photoUrl = h.StatusPhotoUrl || h.statusPhotoUrl || '';
        const photoHtml = photoUrl ? `
          <div class="mt-2 rounded-xl overflow-hidden border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-850 max-w-[120px] shadow-sm">
            <img src="${photoUrl}" class="w-full h-20 object-cover bg-slate-50"
              onerror="this.src=''; this.parentElement.innerHTML='<div class=\\'flex items-center justify-center h-20 bg-slate-50 dark:bg-slate-900\\'><span class=\\'material-symbols-outlined text-slate-300 dark:text-slate-600 text-xl\\'>broken_image</span></div>'"
              onclick="window.openFullScreen('${photoUrl}')" />
          </div>` : '';

        return `<div class="flex gap-3 relative group">
          <div class="flex flex-col items-center">
            <div class="w-9 h-9 rounded-full ${isFirst ? 'bg-primary ring-4 ring-primary/20' : 'bg-slate-300 dark:bg-slate-600'} flex items-center justify-center shrink-0 z-10 shadow">
              <span class="material-symbols-outlined text-white text-sm">${isFirst ? 'radio_button_checked' : 'task_alt'}</span>
            </div>
            ${!isLast ? '<div class="w-0.5 flex-1 bg-slate-200 dark:bg-slate-700 mt-1 min-h-[24px]"></div>' : ''}
          </div>
          <div class="pb-6 flex-1 flex justify-between items-start">
            <div class="min-w-0 flex-1">
              <p class="text-sm font-bold ${isFirst ? 'text-primary' : 'text-slate-900 dark:text-slate-100'}">${statusLabel}</p>
              ${loc ? `<p class="text-xs text-slate-500 mt-0.5"><span class="material-symbols-outlined text-[11px] align-middle">location_on</span> ${loc}</p>` : ''}
              ${remark ? `<p class="text-xs text-slate-400 mt-0.5 italic">"${remark}"</p>` : ''}
              <p class="text-[10px] text-slate-400 mt-1">${dateStr}</p>
              ${photoHtml}
            </div>
            ${canDeleteHistory ? `
            <button onclick="event.stopPropagation(); window.deleteHistoryStatus('${hId}')" 
              class="p-2 text-slate-300 hover:text-red-500 active:scale-90 transition-all">
              <span class="material-symbols-outlined text-base">delete</span>
            </button>` : ''}
          </div>
        </div>`;
      }).join('')}
    </div>`
    }
</div>
</div>
</div>
<script>
  window.onerror = function(msg, url, line, col, error) {
    window.ReactNativeWebView.postMessage(JSON.stringify({
      type: 'error',
      message: msg,
      line: line,
      column: col
    }));
    return false;
  };
  window.openFullScreen = function(url) {
    let scale = 1, lastScale = 1;
    let posX = 0, posY = 0;
    let lastPosX = 0, lastPosY = 0;
    let dist = 0, initialDist = 0;

    const modal = document.createElement('div');
    modal.id = 'pod_modal_zoom';
    modal.className = 'fixed inset-0 bg-black bg-opacity-95 flex flex-col z-[999999] touch-none';
    modal.innerHTML = \`
      <div class="absolute top-0 w-full flex justify-between items-center p-4 z-[9999999] bg-gradient-to-b from-black/80 to-transparent">
         <div id="zoomBadge" class="text-white text-xs font-bold px-3 py-1 rounded-full bg-white/20 backdrop-blur-md border border-white/20">Zoom: 100%</div>
         <div class="w-10 h-10 bg-white/20 rounded-full flex items-center justify-center text-white cursor-pointer active:scale-95 transition-transform" onclick="window.closeFullScreen()">
           <span class="material-symbols-outlined font-bold text-xl">close</span>
         </div>
      </div>
      <div id="zoomContainer" class="flex-1 w-full h-full flex items-center justify-center overflow-hidden relative">
         <img id="zoomImg" src="\${url}" class="max-w-full max-h-full object-contain origin-center transition-transform duration-100 ease-out" style="transform: translate3d(0,0,0) scale(1);" />
      </div>
      <div class="absolute bottom-8 left-0 right-0 flex justify-center gap-6 z-[9999999]">
         <div class="flex bg-white/10 backdrop-blur-xl rounded-full p-1 border border-white/10 shadow-2xl">
           <button class="w-12 h-12 flex items-center justify-center text-white/80 active:text-white" onclick="window.modZoom(-0.5)"><span class="material-symbols-outlined">zoom_out</span></button>
           <div class="w-[1px] h-6 bg-white/10 self-center"></div>
           <button class="w-12 h-12 flex items-center justify-center text-white/80 active:text-white" onclick="window.modZoom(0.5)"><span class="material-symbols-outlined">zoom_in</span></button>
         </div>
      </div>
    \`;

    document.body.appendChild(modal);
    const img = document.getElementById('zoomImg');
    const badge = document.getElementById('zoomBadge');
    const container = document.getElementById('zoomContainer');

    const update = () => {
      if (scale < 1) scale = 1;
      if (scale > 6) scale = 6;
      img.style.transform = 'translate3d(' + posX + 'px, ' + posY + 'px, 0) scale(' + scale + ')';
      badge.innerText = 'Zoom: ' + Math.round(scale * 100) + '%';
    };

    window.modZoom = (delta) => {
      scale += delta;
      if(scale <= 1) { scale = 1; posX = 0; posY = 0; }
      update();
    };

    window.closeFullScreen = () => document.getElementById('pod_modal_zoom')?.remove();

    container.addEventListener('touchstart', (e) => {
      if (e.touches.length === 2) {
        initialDist = Math.hypot(e.touches[0].pageX - e.touches[1].pageX, e.touches[0].pageY - e.touches[1].pageY);
      } else {
        lastPosX = e.touches[0].pageX - posX;
        lastPosY = e.touches[0].pageY - posY;
      }
    }, { passive: false });

    container.addEventListener('touchmove', (e) => {
      e.preventDefault();
      if (e.touches.length === 2 && initialDist > 0) {
        dist = Math.hypot(e.touches[0].pageX - e.touches[1].pageX, e.touches[0].pageY - e.touches[1].pageY);
        scale = Math.min(Math.max(1, lastScale * (dist / initialDist)), 6);
        update();
      } else if (e.touches.length === 1 && scale > 1) {
        posX = e.touches[0].pageX - lastPosX;
        posY = e.touches[0].pageY - lastPosY;
        update();
      }
    }, { passive: false });

    container.addEventListener('touchend', (e) => {
      lastScale = scale;
      if (scale <= 1) { posX = 0; posY = 0; }
      update();
    });
  };

      window.deleteHistoryStatus = function(historyId) {
        if(window.showToast) window.showToast('info', 'Processing...', 'Requesting status removal');
        window.ReactNativeWebView.postMessage(JSON.stringify({type: 'deleteStatus', hId: historyId, userId: ${userData?.userId || 0}}));
      };
      
      window.deletePod = function(podId) {
        if(window.showToast) window.showToast('info', 'Processing...', 'Requesting POD removal');
        window.ReactNativeWebView.postMessage(JSON.stringify({type: 'deletePod', podId: podId, userId: ${userData?.userId || 0}}));
      };

      window.CAN_DELETE_HISTORY = ${canDeleteHistory};
      window.CAN_DELETE_POD = ${canDeletePod};
</script>
<script>
(function(){
  if(window._tmsToastReady)return;window._tmsToastReady=true;
  function ec(){var c=document.getElementById('toast-container');if(!c){c=document.createElement('div');c.id='toast-container';document.body.appendChild(c);}return c;}
  var ICONS={success:'check_circle',error:'error_outline',warning:'warning_amber',info:'info'};
  window.showToast = function(type, title, message, duration) {
    duration = duration || 3200;
    var el = document.createElement('div');
    el.className = 'tms-toast tms-' + type;
    var icon = ICONS[type] || 'info';
    var msgHtml = message ? '<p class="tms-toast-msg">' + message + '</p>' : '';
    el.innerHTML = '<span class="material-symbols-outlined tms-toast-icon">' + icon + '</span>' +
      '<div style="flex:1;min-width:0"><p class="tms-toast-title">' + title + '</p>' + msgHtml + '</div>' +
      '<span class="material-symbols-outlined tms-toast-close" onclick="this.parentNode.remove()">close</span>' +
      '<div class="tms-toast-bar" style="animation-duration:' + duration + 'ms"></div>';
    ec().appendChild(el);
    setTimeout(function() { el.classList.add('tms-show'); }, 10);
    setTimeout(function() {
      el.classList.remove('tms-show'); el.classList.add('tms-hide');
      setTimeout(function() { if (el.parentNode) el.parentNode.removeChild(el); }, 400);
    }, duration);
  };
})();
</script></body></html>`;
}

export default function DocketTrackingScreen() {
  const webviewRef = useRef<WebView>(null);
  const route = useRoute<any>();
  const navigation = useNavigation<any>();
  const insets = useSafeAreaInsets();

  const docketNo: string = route?.params?.docketNo || '';
  const { statuses, userData } = useActiveNav();
  const [docketData, setDocketData] = useState<any>(null);
  const [history, setHistory] = useState<any[]>([]);
  const [pods, setPods] = useState<any[]>([]);
  const [menuAccess, setMenuAccess] = useState<any[]>([]);
  const [htmlContent, setHtmlContent] = useState(
    buildTrackingHtml(docketNo, route?.params || {}, route?.params || {}, statuses || [], [], [], false, false, userData),
  );

  useEffect(() => {
    AsyncStorage.getItem('cachedMenuAccess').then(val => {
      if (val) setMenuAccess(JSON.parse(val));
    });
  }, []);

  useEffect(() => {
    fetchDocketStatus();
  }, [docketNo]);

  const fetchDocketStatus = async () => {
    if (!session.accessToken) return;
    try {
      const response = await fetch(
        `${API_BASE}/docket-status/${encodeURIComponent(docketNo)}`,
        { headers: { 'Authorization': `Bearer ${session.accessToken}` } }
      );
      if (!response.ok) { throw new Error('API error'); }
      const result = await response.json();
      // ModelResponse serializes as PascalCase: { IsSuccess, Data: { Summary: {...}, History: [...] } }
      const payload = result?.Data || result?.data || result || {};
      const data = payload?.Summary || payload?.summary || payload;
      const hist: any[] = payload?.History || payload?.history || [];
      const podsList: any[] = payload?.Pods || payload?.pods || [];
      setDocketData(data);
      setHistory(hist);
      setPods(podsList);
    } catch (error) {
      console.log('Could not fetch docket status:', error);
    }
  };

  // Reactively rebuild HTML whenever core state changes
  useEffect(() => {
    const accessArray = Array.isArray(menuAccess) ? menuAccess : [];
    const canDeleteHistory = accessArray.some(m => (m?.MenuKey === 'DeleteDocket' || m?.menuKey === 'DeleteDocket') && (m?.IsVisible || m?.isVisible));
    const canDeletePod = accessArray.some(m => (m?.MenuKey === 'DeletePOD' || m?.menuKey === 'DeletePOD') && (m?.IsVisible || m?.isVisible));
    const allowedStatuses = (statuses || []).filter(s => s && s.codeId !== 99); 

    setHtmlContent(buildTrackingHtml(docketNo, docketData, route?.params || {}, allowedStatuses, history, pods, canDeleteHistory, canDeletePod, userData));
  }, [docketNo, docketData, statuses, history, pods, route?.params, menuAccess, userData]);

  const updateStatus = async (statusId: number, statusLabel: string, remarks: string, deliveredPackages?: number) => {
    if (!session.accessToken) return;
    try {
      const response = await fetch(`${API_BASE}/update-status`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${session.accessToken}`
        },
        body: JSON.stringify({ docketNo, statusId, remarks, deliveredPackages, podDocumentBase64: '' }),
      });

      const result = await response.json();
      const isSuccess = result.isSuccess || result.IsSuccess || result.statusCode === 200 || result.StatusCode === 200;

      if (!response.ok || !isSuccess) {
        throw new Error(result.message || result.Message || 'Update failed');
      }

      const isDelivery = DELIVERED_IDS.includes(statusId);
      webviewRef.current?.injectJavaScript(`showToast('success','Status Updated','${statusLabel} recorded successfully.'); true;`);

      setTimeout(() => {
        if (isDelivery) {
          navigation.navigate('ScanPod', { docketNo, statusId, deliveredPackages });
        } else {
          fetchDocketStatus();
        }
      }, 1200);
    } catch (error: any) {
      const errorMsg = error.message || 'Could not update status. Please try again.';
      webviewRef.current?.injectJavaScript(`showToast('error','Update Failed','${errorMsg.replace(/'/g, "\\'")}'); true;`);
    }
  };

  const deleteHistoryStatus = async (historyId: string, userId: number) => {
    if (!session.accessToken) return;
    try {
      Alert.alert(
        'Confirm Delete',
        'Are you sure you want to delete this status entry?',
        [
          { text: 'Cancel', style: 'cancel' },
          { 
            text: 'Delete', 
            style: 'destructive',
            onPress: async () => {
              const url = DELETE_STATUS_API;
              console.log('--- Deleting status at:', url);
              const response = await fetch(url, {
                method: 'POST',
                headers: {
                  'Content-Type': 'application/json',
                  'Authorization': `Bearer ${session.accessToken}`
                },
                body: JSON.stringify({ DocketNo: docketNo, HistoryId: historyId, UserId: userId }),
              });
              const result = await response.json();
              if (result.isSuccess || result.IsSuccess) {
                webviewRef.current?.injectJavaScript(`showToast('success','Status Removed','Entry has been deactivated.'); true;`);
                fetchDocketStatus();
              } else {
                throw new Error(result.message || 'Could not delete entry.');
              }
            }
          }
        ]
      );
    } catch (error: any) {
      webviewRef.current?.injectJavaScript(`showToast('error','Action Failed','${error.message || 'Error'}'); true;`);
    }
  };

  const deletePod = async (podId: number, userId: number) => {
    if (!session.accessToken) return;
    try {
      Alert.alert(
        'Confirm Delete',
        'Are you sure you want to delete this POD image?',
        [
          { text: 'Cancel', style: 'cancel' },
          { 
            text: 'Delete', 
            style: 'destructive',
            onPress: async () => {
              const url = DELETE_POD_API;
              console.log('--- Deleting POD at:', url);
              const response = await fetch(url, {
                method: 'POST',
                headers: {
                  'Content-Type': 'application/json',
                  'Authorization': `Bearer ${session.accessToken}`
                },
                body: JSON.stringify({ DocketNo: docketNo, PodId: podId, UserId: userId }),
              });
              const result = await response.json();
              if (result.isSuccess || result.IsSuccess) {
                webviewRef.current?.injectJavaScript(`showToast('success','POD Removed','Image has been deactivated.'); true;`);
                fetchDocketStatus();
              } else {
                throw new Error(result.message || 'Could not delete POD.');
              }
            }
          }
        ]
      );
    } catch (error: any) {
      webviewRef.current?.injectJavaScript(`showToast('error','Action Failed','${error.message || 'Error'}'); true;`);
    }
  };

  const handleMessage = (event: any) => {
    try {
      console.log('--- WebView Message Received:', event.nativeEvent.data);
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
      } else if (msg.type === 'deleteStatus' && (msg.hId || msg.historyId)) {
        deleteHistoryStatus(msg.hId || msg.historyId, msg.userId);
      } else if (msg.type === 'deletePod' && msg.podId) {
        deletePod(msg.podId, msg.userId);
      } else if (msg.type === 'error') {
        console.error('--- WebView JS Error:', msg.message, 'at line', msg.line);
      }
    } catch (e) {
      console.log('WebView message error', e);
    }
  };

  // Listen for focus so we can reload the docket data if we just returned from UpdateDocketScreen
  useFocusEffect(
    React.useCallback(() => {
      fetchDocketStatus();
    }, [docketNo])
  );

  return (
    <View style={[styles.container, { paddingTop: insets?.top || 0 }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: htmlContent }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        startInLoadingState={true}
        style={styles.webview}
        scalesPageToFit={false}
      />
      <AppFooter />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  webview: { flex: 1 },
});
