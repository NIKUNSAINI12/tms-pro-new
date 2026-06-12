import React, { useRef, useState, useEffect } from 'react';
import {
  View, StyleSheet, StatusBar,
  ActivityIndicator, Text, Linking, Platform
} from 'react-native';
import WebView from 'react-native-webview';
import { launchImageLibrary } from 'react-native-image-picker';

import { API_BASE, POD_BASE_URL } from '../constants/api';
import { session } from './LoginScreen';

function buildDetailHtml(
  docketNo: string,
  data: any,
  routeParams: any,
  history: any[],
  pods: any[],
  drsParts: any[] = [],
  cbuForms: any[] = [],
  barcodes: any[] = [],
  statusBarHeight: number = 0,
): string {
  const getVal = (apiVal: any, routeVal: any) => {
    let v = routeVal || apiVal;
    if (typeof v === 'string') v = v.trim();
    return v && v !== 'null' && v !== 'undefined' ? v : 'N/A';
  };

  const origin = getVal(data?.Origin || data?.origin, routeParams?.origin);
  const destination = getVal(data?.Destination || data?.destination, routeParams?.destination);
  const consignee = getVal(data?.ConsigneeName || data?.consigneeName, routeParams?.consignee);
  
  const address = data?.ConsigneeAddress || data?.consigneeAddress || '';
  const city = data?.ConsigneeCity || data?.consigneeCity || '';
  const pincode = data?.ConsigneePincode || data?.consigneePincode || '';
  let fullAddress = [address, city, pincode].filter(Boolean).join(', ');
  if (!fullAddress) fullAddress = 'Address not available';

  const status = data?.DocketStatus || data?.docketStatus || 'At Booking Location';
  const statusId: number = data?.StatusId || data?.statusId || 1;
  const delivered = [6, 7].includes(statusId) || data?.IsDelivered === true;
  const statusCss = delivered ? 'bg-emerald-100 text-emerald-700' : 'bg-blue-100 text-blue-700';

  let podItems = '';
  if (pods.length === 0) {
    podItems = `<div class="flex items-center gap-3 p-4 rounded-xl border-2 border-dashed border-slate-200 bg-slate-50">
        <span class="material-symbols-outlined text-slate-300 text-3xl">image_not_supported</span>
        <div>
          <p class="text-sm font-semibold text-slate-500">No POD uploaded yet</p>
          <p class="text-xs text-slate-400 mt-0.5">Tap "Add POD" below to attach an image</p>
        </div>
      </div>`;
  } else {
    podItems = '<div class="grid grid-cols-2 gap-3">';
    pods.forEach((p, i) => {
      const filename = p.PodUrl || p.podUrl || p.DocumentName || p.documentName || '';
      const url = (filename.indexOf('http') === 0 || filename.indexOf('data:') === 0) ? filename : (POD_BASE_URL + filename);
      const uploadedOnVar = p.UploadedOn || p.uploadedOn;
      const uploadedOn = uploadedOnVar ? new Date(uploadedOnVar).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' }) : '';

      podItems += `<div class="rounded-xl overflow-hidden border border-slate-200 bg-white shadow-sm">
            <div class="relative">
              <img src="${url}" class="w-full h-32 object-cover bg-slate-100"
                onerror="this.src=''; this.parentElement.innerHTML='<div class=\\'flex items-center justify-center h-32 bg-slate-100\\'><span class=\\'material-symbols-outlined text-slate-300 text-3xl\\'>broken_image</span></div>'"
                onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'viewPod',url:decodeURIComponent('${encodeURIComponent(url)}')}))" />
              <div class="absolute top-1.5 right-1.5 bg-black/40 rounded-full px-1.5 py-0.5 text-[9px] text-white font-bold">#${i + 1}</div>
            </div>
            ${uploadedOn ? `<p class="text-[9px] text-slate-400 px-2 py-1.5 font-medium">${uploadedOn}</p>` : ''}
          </div>`;
    });
    podItems += '</div>';
  }

  const sigs = pods.filter(p => !!(p.SigUrl || p.sigUrl || p.ESignature || p.eSignature));
  let sigGallery = '';
  if (sigs.length > 0) {
    sigGallery = `<div class="mt-6">
        <div class="flex items-center justify-between mb-3">
          <p class="text-xs font-bold text-slate-700 uppercase tracking-wider">E-Signature</p>
          <span class="flex items-center gap-1 px-2 py-1 rounded-full bg-blue-100 text-blue-700 text-[10px] font-bold">
            <span class="material-symbols-outlined text-[12px]">draw</span> SIGNED
          </span>
        </div>
        <div class="grid grid-cols-2 gap-3">`;
    sigs.forEach((s) => {
      const filename = s.SigUrl || s.sigUrl || s.ESignature || s.eSignature || '';
      const url = (filename.indexOf('http') === 0 || filename.indexOf('data:') === 0) ? filename : (POD_BASE_URL + filename);
      sigGallery += `<div class="rounded-xl overflow-hidden border border-slate-200 bg-white shadow-sm p-2">
            <img src="${url}" class="w-full h-24 object-contain bg-slate-50"
              onerror="this.src=''; this.parentElement.innerHTML='<div class=\\'flex items-center justify-center h-24 bg-slate-50\\'><span class=\\'material-symbols-outlined text-slate-300 text-2xl\\'>broken_image</span></div>'"
              onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'viewPod',url:decodeURIComponent('${encodeURIComponent(url)}')}))" />
          </div>`;
    });
    sigGallery += '</div></div>';
  }

  let historyItems = '';
  if (history.length === 0) {
    historyItems = `<div class="flex flex-col items-center justify-center py-10 text-slate-400">
        <span class="material-symbols-outlined text-4xl mb-2">history</span>
        <p class="font-semibold text-sm">No status history yet</p>
      </div>`;
  } else {
    historyItems = '<div class="space-y-0">';
    history.forEach((h, i) => {
      const isFirst = i === 0;
      const isLast = i === history.length - 1;
      const dateRaw = h.StatusDate || h.statusDate;
      let dateStr = '', timeStr = '';
      if (dateRaw) {
        const d = new Date(dateRaw);
        dateStr = d.toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
        timeStr = d.toLocaleTimeString('en-IN', { hour: '2-digit', minute: '2-digit', hour12: true });
      }
      const loc = h.Location || h.location || '';
      const remark = h.Remark || h.remark || '';
      const label = h.Status || h.status || 'Unknown';
      const photoUrl = h.StatusPhotoUrl || h.statusPhotoUrl || '';
      const photoHtml = photoUrl ? `
        <div class="mt-2 rounded-xl overflow-hidden border border-slate-200 bg-white max-w-[120px] shadow-sm">
          <img src="${photoUrl}" class="w-full h-20 object-cover bg-slate-50"
            onerror="this.src=''; this.parentElement.innerHTML='<div class=\\'flex items-center justify-center h-20 bg-slate-50\\'><span class=\\'material-symbols-outlined text-slate-300 text-xl\\'>broken_image</span></div>'"
            onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'viewPod',url:decodeURIComponent('${encodeURIComponent(photoUrl)}')}))" />
        </div>` : '';

      historyItems += `<div class="flex gap-2.5">
          <div class="flex flex-col items-center">
            <div class="w-6 h-6 rounded-full ${isFirst ? 'bg-primary ring-2 ring-primary/20' : 'bg-slate-200'} flex items-center justify-center shrink-0 z-10 mt-0.5">
              <span class="material-symbols-outlined text-white text-[12px]">${isFirst ? 'radio_button_checked' : 'task_alt'}</span>
            </div>
            ${!isLast ? '<div class="w-px flex-1 bg-slate-200 mt-1 min-h-[16px]"></div>' : ''}
          </div>
          <div class="pb-3 flex-1">
            <p class="text-[12px] font-bold leading-tight ${isFirst ? 'text-primary' : 'text-slate-700'}">${label}</p>
            ${loc ? `<p class="text-[10px] text-slate-500 mt-0.5 flex items-center gap-0.5"><span class="material-symbols-outlined text-[10px]">location_on</span> ${loc}</p>` : ''}
            ${remark ? `<p class="text-[10px] italic text-slate-400 mt-0.5">"${remark}"</p>` : ''}
            <div class="flex items-center gap-2 mt-1">
                <span class="text-[9px] text-slate-400 bg-slate-100 px-1 py-0.5 rounded">${dateStr}</span>
                <span class="text-[9px] text-slate-400 bg-slate-100 px-1 py-0.5 rounded">${timeStr}</span>
            </div>
            ${photoHtml}
          </div>
        </div>`;
    });
    historyItems += '</div>';
  }

  let partLog = '';
  if (drsParts.length > 0) {
    const groups: any = {};
    drsParts.forEach(p => {
      const drsNo = p.DrsNo || p.drsNo || 'N/A';
      if (!groups[drsNo]) groups[drsNo] = [];
      groups[drsNo].push(p);
    });

    partLog = '<div class="mx-4 mt-6"><p class="text-xs font-bold text-slate-700 uppercase tracking-wider mb-3">Part Deliveries</p><div class="space-y-4">';
    Object.keys(groups).forEach(drsNo => {
      const parts = groups[drsNo];
      const dateRaw = parts[0]?.DeliveredOn || parts[0]?.deliveredOn;
      const dateStr = dateRaw ? new Date(dateRaw).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' }) : '';
      partLog += `<div class="rounded-xl border border-slate-200 bg-white shadow-sm overflow-hidden">
          <div class="px-3 py-2 bg-slate-50 border-b border-slate-100 flex items-center justify-between">
            <p class="text-[10px] font-bold text-slate-600 truncate mr-2">DRS: ${drsNo}</p>
            <span class="text-[9px] text-slate-400 bg-slate-200/50 px-1.5 py-0.5 rounded">${dateStr}</span>
          </div>
          <div class="divide-y divide-slate-50">`;
      parts.forEach((p: any) => {
        partLog += `<div class="px-3 py-2.5 flex items-center justify-between">
                <div class="flex-1 pr-3">
                  <p class="text-xs font-semibold text-slate-800 line-clamp-1">${p.PartName || p.partName}</p>
                  <p class="text-[9px] text-slate-500 mt-0.5">Out of ${p.TotalQty || p.totalQty} total parts</p>
                </div>
                <div class="text-right">
                  <span class="inline-block bg-primary/10 text-primary font-bold text-xs px-2 py-1 rounded-md">
                    ${p.DeliveredQty || p.deliveredQty} <span class="text-[9px] font-medium opacity-70">DELIVERED</span>
                  </span>
                </div>
              </div>`;
      });
      partLog += '</div></div>';
      partLog += '</div></div>';
    });
    partLog += '</div></div>';
  }

  let cbuLog = '';
  if (cbuForms && cbuForms.length > 0) {
    cbuLog = '<div class="mx-4 mt-6"><p class="text-xs font-bold text-slate-700 uppercase tracking-wider mb-3">CBU Checklists</p><div class="space-y-4">';
    cbuForms.forEach(f => {
      const barcode = f.BarcodeNo || f.barcodeNo || 'Unknown Barcode';
      const model = f.ModelVariant || f.modelVariant || 'N/A';
      const color = f.ModelColor || f.modelColor || 'N/A';
      const hasIssues = f.HasScratches || f.hasScratches || f.HasDents || f.hasDents || f.HasBrokenParts || f.hasBrokenParts || f.HasPaintDamage || f.hasPaintDamage || f.ConditionRemarks || f.conditionRemarks;

      cbuLog += `<div ontouchend="window.handleChecklist('${barcode}', '${f.DocumentId || f.documentId || 0}')" class="rounded-xl border border-slate-200 bg-white shadow-sm overflow-hidden active:bg-slate-50 transition-colors cursor-pointer">
          <div class="px-3 py-2 bg-slate-50 border-b border-slate-100 flex items-center justify-between">
            <p class="text-[10px] font-bold text-primary truncate mr-2">SN: ${barcode} <span class="text-[8px] text-slate-400 font-normal ml-1">(Tap to View)</span></p>
            <span class="text-[9px] ${hasIssues ? 'text-red-600 bg-red-100' : 'text-emerald-600 bg-emerald-100'} px-1.5 py-0.5 font-bold rounded">${hasIssues ? 'ISSUES LOGGED' : 'CLEAN'}</span>
          </div>
          <div class="px-3 py-2.5">
            <div class="flex items-center gap-1 mb-2">
                <span class="material-symbols-outlined text-[14px] text-slate-400">two_wheeler</span>
                <p class="text-[11px] font-semibold text-slate-700">${model} <span class="font-normal">(${color})</span></p>
            </div>`;

      if (f.OdometerReading || f.odometerReading) {
        cbuLog += `<p class="text-[10px] text-slate-500 mb-2">Odometer: <span class="font-semibold text-slate-700">${f.OdometerReading || f.odometerReading} km</span></p>`;
      }

      if (hasIssues) {
        cbuLog += `<p class="text-[10px] text-red-500 font-bold mb-1 mt-2">Identified Exceptions:</p><ul class="pl-4 list-disc text-[10px] text-slate-600 space-y-1">`;

        if (f.HasScratches || f.hasScratches) cbuLog += `<li>Scratches: ${f.ScratchesRemark || f.scratchesRemark || ''}</li>`;
        if (f.HasDents || f.hasDents) cbuLog += `<li>Dents: ${f.DentsRemark || f.dentsRemark || ''}</li>`;
        if (f.HasBrokenParts || f.hasBrokenParts) cbuLog += `<li>Broken Parts: ${f.BrokenPartsRemark || f.brokenPartsRemark || ''}</li>`;
        if (f.HasPaintDamage || f.hasPaintDamage) cbuLog += `<li>Paint Damage: ${f.PaintDamageRemark || f.paintDamageRemark || ''}</li>`;
        if (f.ConditionRemarks || f.conditionRemarks) cbuLog += `<li>Remarks: ${f.ConditionRemarks || f.conditionRemarks}</li>`;

        cbuLog += `</ul>`;
      } else {
        cbuLog += `<p class="text-[10px] text-emerald-600 font-medium">All components are intact and matching.</p>`;
      }

      cbuLog += `</div></div>`;
    });
    cbuLog += '</div></div>';
  }

  let barcodeLog = '';
  if (barcodes && barcodes.length > 0) {
    barcodeLog = `<div class="mx-4 mt-6">
      <p class="text-xs font-bold text-slate-700 uppercase tracking-wider mb-3">Scanned Barcodes</p>
      <div class="grid grid-cols-1 gap-2">`;
    barcodes.forEach(b => {
      const bc = b.BarCode || b.barCode || b.Barcode || b.barcode || 'Unknown';
      const hasCS = b.HasChecksheet || b.hasChecksheet;
      barcodeLog += `<div ontouchend="window.handleChecklist('${bc}', '${data.DocketId || data.docketId || 0}')" 
        class="px-3 py-3 rounded-xl border ${hasCS ? 'border-primary/40 bg-primary/5' : 'border-slate-200 bg-white'} flex items-center justify-between active:bg-slate-50 transition-colors cursor-pointer">
          <div class="flex items-center gap-2">
            <span class="material-symbols-outlined text-[18px] ${hasCS ? 'text-primary' : 'text-slate-400'}">qr_code_2</span>
            <p class="text-xs font-bold ${hasCS ? 'text-primary' : 'text-slate-700'}">${bc}</p>
          </div>
          <div class="flex items-center gap-1">
             ${hasCS ? '<span class="text-[9px] font-bold text-primary uppercase">Filled</span>' : '<span class="text-[9px] font-bold text-slate-400 uppercase">View Checklist</span>'}
             <span class="material-symbols-outlined text-[14px] text-slate-300">chevron_right</span>
          </div>
        </div>`;
    });
    barcodeLog += '</div></div>';
  }

  const pdfBtn = (data?.PdfUrl || data?.pdfUrl) ? `<button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'viewPdf',url:'${data.PdfUrl || data.pdfUrl}'}))" class="px-3 py-1.5 bg-red-500 text-white text-[10px] font-bold rounded-lg shadow-sm">VIEW PDF</button>` : '';

  const stylesInternal = `
    body{font-family:'Inter',sans-serif;background:#f6f6f8;overflow-x:hidden;}
    .material-symbols-outlined{font-variation-settings:'FILL' 0,'wght' 400,'GRAD' 0,'opsz' 24}
    .app-header{background:linear-gradient(135deg,#0A4A32,#16A085)!important;}
    #toast-container{position:fixed;top:12px;left:12px;right:12px;z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;}
    .tms-toast{display:flex;align-items:flex-start;gap:10px;padding:13px 14px;border-radius:14px;background:#fff;box-shadow:0 8px 30px rgba(0,0,0,0.13),0 2px 8px rgba(0,0,0,0.07);border-left:4px solid #ccc;pointer-events:all;position:relative;overflow:hidden;transform:translateY(-120%);opacity:0;transition:transform 0.38s cubic-bezier(0.175,0.885,0.32,1.275),opacity 0.3s ease;}
    .tms-toast.tms-show{transform:translateY(0);opacity:1;}
    .tms-toast.tms-hide{transform:translateY(-120%);opacity:0;}
    #pod_modal_zoom{position:fixed;inset:0;background:rgba(0,0,0,0.95);display:flex;flex-direction:column;z-index:999999;touch-action:none;}`;

  const headerMeta = `
  <meta charset="utf-8"/><meta content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" name="viewport"/>
  <script src="https://cdn.tailwindcss.com?plugins=forms"></script>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
  <link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
  <script>
    tailwind.config={theme:{extend:{colors:{primary:"#16A085"},fontFamily:{display:["Inter"]}}}};
    window.handleChecklist = function(barcode, docId) {
      if (window.ReactNativeWebView) {
        window.ReactNativeWebView.postMessage(JSON.stringify({type:'viewChecklist', barcode: barcode, docId: docId}));
      } else {
        console.error('ReactNativeWebView not found');
      }
    };
  </script>
  <style>${stylesInternal}</style>`;

  if (!data || Object.keys(data).length === 0) {
    return '<html><head>' + headerMeta + '</head><body>' +
      '<div class="flex flex-col h-[100dvh] max-w-md mx-auto overflow-hidden">' +
      '<header class="app-header px-4 py-3 flex items-center gap-3 shadow-lg" style="padding-top:' + (statusBarHeight + 6) + 'px"><div class="flex-1 text-white font-bold">Docket Detail</div></header>' +
      '<main class="flex-1 flex items-center justify-center"><span class="material-symbols-outlined animate-spin text-primary text-4xl">sync</span></main>' +
      '</div></body></html>';
  }

  const htmlStart = '<html><head>' + headerMeta + '</head><body class="text-slate-900"><div class="flex flex-col h-[100dvh] max-w-md mx-auto bg-white shadow-xl overflow-hidden">';
  const headerUi = '<header class="app-header px-4 py-3 flex items-center gap-3 shrink-0 text-white shadow-md" style="padding-top:' + (statusBarHeight + 6) + 'px">' +
    '<button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:\'back\'}))" class="p-2 bg-white/20 rounded-lg active:bg-white/30"><span class="material-symbols-outlined block text-xl">arrow_back</span></button>' +
    '<div class="flex-1 min-w-0"><h1 class="text-base font-bold leading-tight truncate">Docket Detail</h1><p class="text-[10px] text-white/70">Tracking & POD</p></div>' +
    '<span class="px-3 py-1 text-[10px] font-bold rounded-full ' + statusCss + ' max-w-[150px] truncate shrink-0">' + status + '</span></header>';

  const mainUi = '<main class="flex-1 overflow-y-auto pb-6">' +
    '<div class="mx-4 mt-4 rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">' +
    '<div class="px-4 py-3 bg-primary/5 border-b border-primary/10 flex items-center justify-between">' +
    '<div><p class="text-[10px] text-slate-400 font-bold uppercase tracking-wider">Docket No</p><p class="text-xl font-bold text-primary">' + docketNo + '</p></div>' + pdfBtn +
    '</div>' +
    '<div class="grid grid-cols-2 divide-x divide-slate-100"><div class="px-4 py-3"><p class="text-[10px] text-slate-400 font-bold uppercase tracking-wider">From</p><p class="text-sm font-semibold">' + origin + '</p></div><div class="px-4 py-3"><p class="text-[10px] text-slate-400 font-bold uppercase tracking-wider">To</p><p class="text-sm font-semibold">' + destination + '</p></div></div>' +
    '<div class="px-4 py-3 border-t border-slate-100 flex items-start gap-2"><span class="material-symbols-outlined text-slate-400 text-sm mt-0.5">person</span><div><p class="text-[10px] text-slate-400 font-bold uppercase tracking-wider">Consignee</p><p class="text-sm font-semibold">' + consignee + '</p><p class="text-[11px] text-slate-500 mt-0.5">' + fullAddress + '</p></div></div>' +
    '</div>' +
    '<div class="mx-4 mt-5"><div><p class="text-xs font-bold text-slate-700 uppercase tracking-wider">Proof of Delivery</p><p class="text-[10px] text-slate-400 mt-0.5">' + pods.length + ' images</p></div>' + podItems + sigGallery + '</div>' +
    '<div class="mx-4 mt-6"><p class="text-xs font-bold text-slate-700 uppercase tracking-wider mb-4">Journey History</p>' + historyItems + '</div>' +
    partLog + cbuLog + barcodeLog + '<div style="height:40px"></div></main>';

  const footerUi = '';

  const scriptZoom = '<script>' +
    'window.openFullScreen = function(url) {' +
    'if (document.getElementById("pod_modal_zoom")) return;' +
    'let scale = 1, lastScale = 1; let posX = 0, posY = 0; let lastPosX = 0, lastPosY = 0; let dist = 0, initialDist = 0;' +
    'const modal = document.createElement("div"); modal.id = "pod_modal_zoom";' +
    'modal.innerHTML = \'<div style="position:absolute;top:0;width:100%;display:flex;justify-content:space-between;align-items:center;padding:16px;padding-top:' + (statusBarHeight + 8) + 'px;z-index:9999999;background:linear-gradient(to bottom, rgba(0,0,0,0.8), transparent);"><div id="zoomBadge" style="color:white;font-size:12px;font-weight:bold;padding:4px 12px;border-radius:999px;background:rgba(255,255,255,0.2);backdrop-filter:blur(4px);border:1px solid rgba(255,255,255,0.2);">Zoom: 100%</div><div style="width:40px;height:40px;background:rgba(255,255,255,0.2);border-radius:50%;display:flex;align-items:center;justify-content:center;color:white;cursor:pointer;" onclick="window.closeFullScreen()"><span class="material-symbols-outlined" style="font-weight:bold;font-size:24px;">close</span></div></div><div id="zoomContainer" style="flex:1;width:100%;height:100%;display:flex;align-items:center;justify-content:center;overflow:hidden;position:relative;background:black;"><img id="zoomImg" src="\' + url + \'" style="max-width:100%;max-height:100%;object-fit:contain;transition:transform 100ms ease-out;transform: translate3d(0,0,0) scale(1);" /></div><div style="position:absolute;bottom:40px;left:0;right:0;display:flex;justify-content:center;z-index:9999999;"><div style="display:flex;background:rgba(0,0,0,0.5);backdrop-filter:blur(24px);border-radius:999px;padding:6px;border:1px solid rgba(255,255,255,0.15);box-shadow:0 15px 50px rgba(0,0,0,0.6);"><button style="width:52px;height:52px;display:flex;align-items:center;justify-content:center;color:white;background:transparent;border:none;outline:none;padding:0;" onclick="window.modZoom(-0.5)"><span class="material-symbols-outlined" style="font-size:28px;">zoom_out</span></button><div style="width:1px;height:24px;background:rgba(255,255,255,0.2);align-self:center;margin:0 4px;"></div><button style="width:52px;height:52px;display:flex;align-items:center;justify-content:center;color:white;background:transparent;border:none;outline:none;padding:0;" onclick="window.modZoom(0.5)"><span class="material-symbols-outlined" style="font-size:28px;">zoom_in</span></button></div></div>\';' +
    'document.body.appendChild(modal);' +
    'const img = document.getElementById("zoomImg"); const badge = document.getElementById("zoomBadge"); const container = document.getElementById("zoomContainer");' +
    'const update = function() { scale = Math.min(Math.max(1, scale), 6); img.style.transform = "translate3d(" + posX + "px, " + posY + "px, 0) scale(" + scale + ")"; badge.innerText = "Zoom: " + Math.round(scale * 100) + "%"; };' +
    'window.modZoom = function(delta) { scale += delta; if(scale <= 1) { scale = 1; posX = 0; posY = 0; } update(); };' +
    'window.closeFullScreen = function() { document.getElementById("pod_modal_zoom").remove(); };' +
    'container.addEventListener("touchstart", function(e) { if (e.touches.length === 2) initialDist = Math.hypot(e.touches[0].pageX - e.touches[1].pageX, e.touches[0].pageY - e.touches[1].pageY); else { lastPosX = e.touches[0].pageX - posX; lastPosY = e.touches[0].pageY - posY; } }, { passive: false });' +
    'container.addEventListener("touchmove", function(e) { e.preventDefault(); if (e.touches.length === 2 && initialDist > 0) { dist = Math.hypot(e.touches[0].pageX - e.touches[1].pageX, e.touches[0].pageY - e.touches[1].pageY); scale = Math.min(Math.max(1, lastScale * (dist / initialDist)), 6); update(); } else if (e.touches.length === 1 && scale > 1) { posX = e.touches[0].pageX - lastPosX; posY = e.touches[0].pageY - lastPosY; update(); } }, { passive: false });' +
    'container.addEventListener("touchend", function(e) { lastScale = scale; if (scale <= 1) { posX = 0; posY = 0; } update(); });' +
    '};' +
    '</script>';

  const scriptToast = '<script>(function(){if(window._tmsReady)return;window._tmsReady=true;function ec(){var c=document.getElementById("toast-container");if(!c){c=document.createElement("div");c.id="toast-container";document.body.appendChild(c);}return c;}window.showToast=function(type,title,message,duration){duration=duration||3200;var el=document.createElement("div");el.className="tms-toast tms-"+type;el.innerHTML="<div style=\'flex:1;min-width:0\'><p style=\'font-weight:bold;margin:0\'>"+title+"</p>"+(message?"<p style=\'margin:0\'>"+message+"</p>":"")+"</div>";ec().appendChild(el);setTimeout(function(){el.classList.add("tms-show");},10);setTimeout(function(){el.classList.remove("tms-show");setTimeout(function(){el.remove();},400);},duration);};})();</script>';

  return htmlStart + headerUi + mainUi + footerUi + '</div>' + scriptZoom + scriptToast + '</body></html>';
}

export default function TrackDocketDetailScreen({ navigation, route }: any) {
  const webviewRef = useRef<WebView>(null);
  const docketNo: string = route?.params?.docketNo || '';

  const [docketData, setDocketData] = useState<any>(route?.params || {});
  const [history, setHistory] = useState<any[]>([]);
  const [pods, setPods] = useState<any[]>([]);
  const [drsParts, setDrsParts] = useState<any[]>([]);
  const [cbuForms, setCbuForms] = useState<any[]>([]);
  const [barcodes, setBarcodes] = useState<any[]>([]);
  const [uploading, setUploading] = useState(false);
  const [htmlContent, setHtmlContent] = useState('');

  const statusBarHeight = Platform.OS === 'android' ? (StatusBar.currentHeight || 0) : 20;

  useEffect(() => {
    setHtmlContent(buildDetailHtml(docketNo, docketData, route?.params || {}, history, pods, drsParts, cbuForms, barcodes, statusBarHeight));
  }, [docketNo, docketData, history, pods, drsParts, cbuForms, barcodes]);

  const fetchDocketStatus = async () => {
    if (!session.accessToken) return;
    try {
      const resp = await fetch(`${API_BASE}/docket-status/${encodeURIComponent(docketNo)}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken || ''}` }
      });
      const result = await resp.json();
      const payload = result?.Data || result?.data || result || {};
      const summary = payload?.Summary || payload?.summary || payload;
      setDocketData(summary);
      setHistory(payload?.History || payload?.history || []);
      setPods(payload?.Pods || payload?.pods || []);
      setDrsParts(payload?.DrsParts || payload?.drsParts || []);
      setCbuForms(payload?.CbuForms || payload?.cbuForms || []);
      setBarcodes(payload?.Barcodes || payload?.barcodes || []);
    } catch (err) { }
  };

  useEffect(() => { fetchDocketStatus(); }, [docketNo]);

  const uploadPod = async () => {
    try {
      const picker = await launchImageLibrary({ mediaType: 'photo', quality: 0.7, includeBase64: true });
      if (picker.didCancel || !picker.assets?.length) return;
      const asset = picker.assets[0];
      if (!asset.base64) return;
      setUploading(true);
      await fetch(`${API_BASE}/update-status`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${session.accessToken || ''}` },
        body: JSON.stringify({ docketNo, statusId: docketData?.StatusId || 0, remarks: 'POD uploaded via Track Docket', podDocumentBase64: asset.base64 }),
      });
      setUploading(false);
      webviewRef.current?.injectJavaScript(`showToast('success','POD Uploaded ✓','Success.'); true;`);
      fetchDocketStatus();
    } catch (err) { setUploading(false); }
  };

  const onMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      console.log('[TrackDocketDetail] Received Message:', msg);
      if (msg.type === 'back') navigation.goBack();
      else if (msg.type === 'uploadPod') uploadPod();
      else if (msg.type === 'viewPod' && msg.url) webviewRef.current?.injectJavaScript(`window.openFullScreen("${msg.url}"); true;`);
      else if (msg.type === 'viewPdf' && msg.url) navigation.navigate('PdfViewer', { pdfUrl: msg.url, docketNo });
      else if (msg.type === 'viewChecklist' && msg.barcode) {
        navigation.navigate('CbuCheckSheet', {
          documentId: msg.docId,
          barcodeNo: msg.barcode,
          readOnly: true
        });
      }
    } catch (e) {
      console.error('[TrackDocketDetail] onMessage Error:', e);
    }
  };

  return (
    <View style={styles.container}>
      <StatusBar translucent backgroundColor="transparent" barStyle="light-content" />
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: htmlContent }}
        onMessage={onMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        style={styles.webview}
        scalesPageToFit={false}
      />
      {uploading && (
        <View style={styles.overlay}>
          <ActivityIndicator size="large" color="#16A085" />
          <Text style={styles.overlayText}>Uploading POD…</Text>
        </View>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#0A4A32' },
  webview: { flex: 1 },
  overlay: { ...StyleSheet.absoluteFillObject, backgroundColor: 'rgba(0,0,0,0.6)', alignItems: 'center', justifyContent: 'center' },
  overlayText: { color: '#fff', fontWeight: 'bold', marginTop: 10 },
});
