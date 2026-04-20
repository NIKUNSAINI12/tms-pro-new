import React, { useRef, useState, useEffect } from 'react';
import {
  View, StyleSheet, StatusBar,
  ActivityIndicator, Text, Modal, Image, TouchableOpacity,
} from 'react-native';
import WebView from 'react-native-webview';
import { launchImageLibrary } from 'react-native-image-picker';

import { API_BASE } from '../../index';
// POD images served from D:\TMS_Angular\working\Image\POD via /pod-images/ static file route
const POD_BASE_URL = 'http://172.16.16.123:5128/pod-images/';

// ─── HTML builder ─────────────────────────────────────────────────────────────

function buildDetailHtml(
  docketNo: string,
  data: any,
  routeParams: any,
  history: any[],
  pods: any[],
): string {
  const getVal = (apiVal: any, routeVal: any) => {
    let v = routeVal || apiVal;
    if (typeof v === 'string') v = v.trim();
    return v && v !== 'null' && v !== 'undefined' ? v : 'N/A';
  };

  const origin = getVal(data?.Origin || data?.origin, routeParams?.origin);
  const destination = getVal(data?.Destination || data?.destination, routeParams?.destination);
  const consignee = getVal(data?.ConsigneeName || data?.consigneeName, routeParams?.consignee);
  const status = data?.DocketStatus || data?.docketStatus || 'At Booking Location';
  const statusId: number = data?.StatusId || data?.statusId || 1;
  const delivered = [6, 7].includes(statusId) || data?.IsDelivered === true;
  const statusCss = delivered ? 'bg-emerald-100 text-emerald-700' : 'bg-blue-100 text-blue-700';

  // ─── POD Gallery ────────────────────────────────────────────────────────────
  const podGallery = pods.length === 0
    ? `<div class="flex items-center gap-3 p-4 rounded-xl border-2 border-dashed border-slate-200 bg-slate-50">
        <span class="material-symbols-outlined text-slate-300 text-3xl">image_not_supported</span>
        <div>
          <p class="text-sm font-semibold text-slate-500">No POD uploaded yet</p>
          <p class="text-xs text-slate-400 mt-0.5">Tap "Add POD" below to attach an image</p>
        </div>
      </div>`
    : `<div class="grid grid-cols-2 gap-3">
        ${pods.map((p: any, i: number) => {
      // SP returns just the filename; prepend local API base to get full URL
      const filename = p.PodUrl || p.podUrl || p.DocumentName || p.documentName || '';
      const url = filename.startsWith('http') ? filename : POD_BASE_URL + filename;
      const uploadedOn = p.UploadedOn || p.uploadedOn
        ? new Date(p.UploadedOn || p.uploadedOn).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' })
        : '';
      return `<div class="rounded-xl overflow-hidden border border-slate-200 bg-white shadow-sm">
            <div class="relative">
              <img src="${url}" class="w-full h-32 object-cover bg-slate-100"
                onerror="this.src=''; this.parentElement.innerHTML='<div class=\\'flex items-center justify-center h-32 bg-slate-100\\'><span class=\\'material-symbols-outlined text-slate-300 text-3xl\\'>broken_image</span></div>'"
                onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'viewPod',url:decodeURIComponent('${encodeURIComponent(url)}')}))" />
              <div class="absolute top-1.5 right-1.5 bg-black/40 rounded-full px-1.5 py-0.5 text-[9px] text-white font-bold">#${i + 1}</div>
            </div>
            ${uploadedOn ? `<p class="text-[9px] text-slate-400 px-2 py-1.5 font-medium">${uploadedOn}</p>` : ''}
          </div>`;
    }).join('')}
      </div>`;

  const historyHtml = history.length === 0
    ? `<div class="flex flex-col items-center justify-center py-10 text-slate-400">
        <span class="material-symbols-outlined text-4xl mb-2">history</span>
        <p class="font-semibold text-sm">No status history yet</p>
      </div>`
    : `<div class="space-y-0">${history.map((h: any, i: number) => {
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
      return `<div class="flex gap-2.5">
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
          </div>
        </div>`;
    }).join('')}</div>`;

  if (Object.keys(data).length === 0) {
    return `<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8"/>
  <meta content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=0" name="viewport"/>
  <script src="https://cdn.tailwindcss.com?plugins=forms"></script>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
  <link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
  <script>tailwind.config={theme:{extend:{colors:{primary:"#16A085"},fontFamily:{display:["Inter"]}}}}</script>
</head>
<body class="bg-[#f6f6f8] text-slate-900 font-display">
<div class="flex flex-col h-[100dvh] max-w-md mx-auto bg-[#f6f6f8] overflow-hidden">
  <header class="bg-gradient-to-br from-[#0A4A32] to-[#16A085] px-4 py-3 flex items-center gap-3 shrink-0">
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))" class="p-2 rounded-lg bg-white/20 active:bg-white/30 shrink-0">
      <span class="material-symbols-outlined block text-xl text-white">arrow_back</span>
    </button>
    <div class="flex-1 min-w-0">
      <h1 class="text-base font-bold leading-tight truncate text-white">Docket Detail</h1>
      <p class="text-[10px] text-white/70">Tracking &amp; POD view</p>
    </div>
  </header>
  <main class="flex-1 overflow-y-auto pb-6 px-4 pt-10 flex justify-center py-10">
    <span class="material-symbols-outlined animate-spin text-primary text-4xl">sync</span>
  </main>
</div>
</body>
</html>`;
  }

  return `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=0" name="viewport"/>
<script src="https://cdn.tailwindcss.com?plugins=forms"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script>tailwind.config={theme:{extend:{colors:{"primary":"#16A085"},fontFamily:{"display":["Inter"]}}}}</script>
<style>
  body{font-family:'Inter',sans-serif;background:#f6f6f8}
  .material-symbols-outlined{font-variation-settings:'FILL' 0,'wght' 400,'GRAD' 0,'opsz' 24}
  .app-header{background:linear-gradient(135deg,#0A4A32,#16A085)!important;border-color:transparent!important;}
  .app-header h1{color:#ffffff!important;}
  .app-header p{color:rgba(255,255,255,0.72)!important;}
  .app-header .material-symbols-outlined{color:rgba(255,255,255,0.92)!important;}
  .app-header button{background:rgba(255,255,255,0.14)!important;border-radius:8px;}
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
</head>
<body class="text-slate-900">
<div class="flex flex-col h-[100dvh] max-w-md mx-auto bg-white shadow-xl overflow-hidden">

  <!-- Header -->
  <header class="app-header px-4 py-3 flex items-center gap-3 shrink-0">
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))"
      class="p-2 rounded-lg bg-white/20 active:bg-white/30 shrink-0">
      <span class="material-symbols-outlined block text-xl">arrow_back</span>
    </button>
    <div class="flex-1 min-w-0">
      <h1 class="text-base font-bold leading-tight truncate">Docket Detail</h1>
      <p class="text-[10px] text-slate-400">Tracking &amp; POD view</p>
    </div>
    <span class="px-3 py-1 text-xs font-bold rounded-full ${statusCss} shrink-0 max-w-[120px] truncate">${status}</span>
  </header>

  <!-- Scrollable body -->
  <main class="flex-1 overflow-y-auto pb-6">

    <!-- Docket Info Card -->
    <div class="mx-4 mt-4 rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">
      <div class="px-4 py-3 bg-primary/5 border-b border-primary/10">
        <p class="text-[10px] text-slate-400 uppercase tracking-wider font-semibold">Docket No</p>
        <p class="text-xl font-bold text-primary">${docketNo}</p>
      </div>
      <div class="grid grid-cols-2 divide-x divide-slate-100">
        <div class="px-4 py-3">
          <p class="text-[10px] text-slate-400 uppercase tracking-wider font-semibold mb-0.5">From</p>
          <p class="text-sm font-semibold">${origin}</p>
        </div>
        <div class="px-4 py-3">
          <p class="text-[10px] text-slate-400 uppercase tracking-wider font-semibold mb-0.5">To</p>
          <p class="text-sm font-semibold">${destination}</p>
        </div>
      </div>
      <div class="px-4 py-3 border-t border-slate-100 flex items-center gap-2">
        <span class="material-symbols-outlined text-slate-400 text-sm">person</span>
        <div>
          <p class="text-[10px] text-slate-400 uppercase tracking-wider font-semibold">Consignee</p>
          <p class="text-sm font-semibold">${consignee}</p>
        </div>
      </div>
    </div>

    <!-- POD Gallery Section -->
    <div class="mx-4 mt-5">
      <div class="flex items-center justify-between mb-3">
        <div>
          <p class="text-xs font-bold text-slate-700 uppercase tracking-wider">Proof of Delivery</p>
          <p class="text-[10px] text-slate-400 mt-0.5">${pods.length} image${pods.length !== 1 ? 's' : ''} uploaded</p>
        </div>
        ${pods.length > 0 ? `<span class="flex items-center gap-1 px-2 py-1 rounded-full bg-emerald-100 text-emerald-700 text-[10px] font-bold">
          <span class="material-symbols-outlined text-[12px]">verified</span> POD Available
        </span>` : ''}
      </div>

      ${podGallery}
    </div>

    <!-- Journey History -->
    <div class="mx-4 mt-6">
      <p class="text-xs font-bold text-slate-700 uppercase tracking-wider mb-4">Journey History</p>
      ${historyHtml}
    </div>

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
}

// ─── Screen ───────────────────────────────────────────────────────────────────

export default function TrackDocketDetailScreen({ navigation, route }: any) {
  const webviewRef = useRef<WebView>(null);
  const docketNo: string = route?.params?.docketNo || '';

  const [docketData, setDocketData] = useState<any>(route?.params || {});
  const [history, setHistory] = useState<any[]>([]);
  const [pods, setPods] = useState<any[]>([]);
  const [uploading, setUploading] = useState(false);
  const [podViewUrl, setPodViewUrl] = useState<string | null>(null);
  const [htmlContent, setHtmlContent] = useState(
    buildDetailHtml(docketNo, route?.params || {}, route?.params || {}, [], []),
  );

  const fetchDocketStatus = async () => {
    try {
      const res = await fetch(`${API_BASE}/docket-status/${encodeURIComponent(docketNo)}`);
      if (!res.ok) throw new Error('API error');
      const result = await res.json();
      const payload = result?.Data || result?.data || result || {};
      const data = payload?.Summary || payload?.summary || payload;
      const hist: any[] = payload?.History || payload?.history || [];
      const podList: any[] = payload?.Pods || payload?.pods || [];
      setDocketData(data);
      setHistory(hist);
      setPods(podList);
    } catch (err) {
      console.log('fetchDocketStatus error:', err);
    }
  };

  useEffect(() => { fetchDocketStatus(); }, [docketNo]);

  useEffect(() => {
    setHtmlContent(buildDetailHtml(docketNo, docketData, route?.params || {}, history, pods));
  }, [docketNo, docketData, history, pods]);

  const uploadPod = async () => {
    try {
      const pickerResult = await launchImageLibrary({
        mediaType: 'photo',
        quality: 0.7,
        includeBase64: true,
      });
      if (pickerResult.didCancel || !pickerResult.assets?.length) return;
      const asset = pickerResult.assets[0];
      if (!asset.base64) {
        webviewRef.current?.injectJavaScript(`showToast('error','Image Error','Could not read the selected image.'); true;`);
        return;
      }

      setUploading(true);
      const res = await fetch(`${API_BASE}/update-status`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          docketNo,
          statusId: docketData?.StatusId || 0,
          remarks: 'POD uploaded via Track Docket',
          deliveredPackages: null,
          podDocumentBase64: asset.base64,
        }),
      });
      setUploading(false);
      if (!res.ok) throw new Error('Upload failed');
      webviewRef.current?.injectJavaScript(`showToast('success','POD Uploaded ✓','POD image added successfully.'); true;`);
      setTimeout(fetchDocketStatus, 1500);
    } catch (err: any) {
      setUploading(false);
      webviewRef.current?.injectJavaScript(`showToast('error','Upload Failed','Could not upload POD. Please try again.'); true;`);
    }
  };

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      if (msg.type === 'back') navigation.goBack();
      else if (msg.type === 'uploadPod') uploadPod();
      else if (msg.type === 'viewPod' && msg.url) setPodViewUrl(msg.url);
    } catch (e) {
      console.log('WebView msg error', e);
    }
  };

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
      {uploading && (
        <View style={styles.overlay}>
          <ActivityIndicator size="large" color="#16A085" />
          <Text style={styles.overlayText}>Uploading POD…</Text>
        </View>
      )}

      {/* Full-screen POD viewer */}
      <Modal visible={!!podViewUrl} transparent animationType="fade" onRequestClose={() => setPodViewUrl(null)}>
        <View style={styles.modalBg}>
          <Image
            source={{ uri: podViewUrl || '' }}
            style={styles.modalImage}
            resizeMode="contain"
          />
          <TouchableOpacity style={styles.modalClose} onPress={() => setPodViewUrl(null)}>
            <Text style={styles.modalCloseText}>✕  Close</Text>
          </TouchableOpacity>
        </View>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  webview: { flex: 1 },
  overlay: {
    ...StyleSheet.absoluteFillObject,
    backgroundColor: 'rgba(0,0,0,0.45)',
    alignItems: 'center',
    justifyContent: 'center',
    gap: 12,
  },
  overlayText: { color: '#fff', fontWeight: '700', fontSize: 15 },
  modalBg: {
    flex: 1,
    backgroundColor: 'rgba(0,0,0,0.95)',
    alignItems: 'center',
    justifyContent: 'center',
  },
  modalImage: {
    width: '100%',
    height: '85%',
  },
  modalClose: {
    marginTop: 16,
    paddingHorizontal: 28,
    paddingVertical: 12,
    backgroundColor: '#16A085',
    borderRadius: 999,
  },
  modalCloseText: { color: '#fff', fontWeight: '700', fontSize: 15 },
});
