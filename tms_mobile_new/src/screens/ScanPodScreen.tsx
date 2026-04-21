import React, { useRef, useState, useEffect } from 'react';
import { View, StyleSheet, StatusBar, PermissionsAndroid, Platform } from 'react-native';
import WebView from 'react-native-webview';
import * as ImagePicker from 'react-native-image-picker';
import AsyncStorage from '@react-native-async-storage/async-storage';

import { API_BASE } from '../constants/api';
import { session } from './LoginScreen';
import AppFooter from '../components/AppFooter';

function buildScanPodHtml(docketNo: string, photoBase64: string | null, hideRemarks: boolean = false, isStandalone: boolean = false): string {
  const imageElement = photoBase64
    ? `<img src="data:image/jpeg;base64,${photoBase64}" class="w-full h-full object-cover" />`
    : `<div class="absolute inset-0 flex flex-col items-center justify-center text-slate-400">
         <span class="material-icons text-6xl mb-2 opacity-30">camera_alt</span>
         <p class="text-sm">Tap the capture button to take a photo</p>
       </div>`;

  const feedbackElement = photoBase64
    ? `<div class="bg-emerald-50 dark:bg-emerald-900/20 border border-emerald-200 dark:border-emerald-800 p-3 rounded-lg flex items-center gap-3">
        <div class="w-10 h-10 rounded-full bg-emerald-500 flex items-center justify-center text-white shrink-0">
          <span class="material-icons">check_circle</span>
        </div>
        <div class="flex-1">
          <p class="font-semibold text-emerald-900 dark:text-emerald-400">Photo Attached</p>
          <p class="text-xs text-emerald-700 dark:text-emerald-500">Ready to submit.</p>
        </div>
      </div>`
    : ``;

  const btnText = photoBase64 ? 'SUBMIT POD' : (isStandalone ? 'TAKE PHOTO TO SUBMIT' : 'SKIP POD & FINISH');
  const isButtonDisabled = isStandalone && !photoBase64;

  return `<!DOCTYPE html>
<html class="light" lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no, viewport-fit=cover" name="viewport"/>
<title>TMS Scan POD</title>
<script src="https://cdn.tailwindcss.com?plugins=forms,container-queries"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet"/>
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
      },
    },
  }
</script>
</head>
<body class="bg-background-light dark:bg-background-dark font-display text-slate-900 dark:text-slate-100 min-h-screen">
<div class="max-w-md mx-auto min-h-screen flex flex-col bg-white dark:bg-slate-900 shadow-xl overflow-hidden">
<!-- Header -->
<header class="p-4 flex items-center justify-between border-b border-slate-200 dark:border-slate-800">
  <div class="flex items-center gap-3">
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))" class="p-2 hover:bg-slate-100 dark:hover:bg-slate-800 rounded-full transition-colors">
      <span class="material-icons text-slate-600 dark:text-slate-400">arrow_back</span>
    </button>
    <h1 class="text-xl font-bold text-primary">Scan POD</h1>
  </div>
</header>
<!-- Main Content -->
<main class="flex-1 flex flex-col p-4 pb-20 gap-4 overflow-y-auto" style="padding-bottom: calc(5rem + env(safe-area-inset-bottom, 0px));">
  <div class="bg-primary/5 dark:bg-primary/10 p-3 rounded-lg border border-primary/10">
    <div class="flex justify-between items-start">
      <div class="max-w-full min-w-0">
        <p class="text-xs font-semibold text-primary uppercase tracking-wider">Docket ID</p>
        <p class="font-bold truncate max-w-[200px]">${docketNo}</p>
      </div>
    </div>
  </div>
  <!-- Camera Viewfinder -->
  <div class="relative flex-1 min-h-[400px] bg-slate-900 rounded-xl overflow-hidden group">
    <div class="absolute inset-0 flex items-center justify-center">
      ${imageElement}
    </div>
    <!-- Camera Overlay -->
    <div class="absolute inset-0 border-[32px] border-slate-900/40 pointer-events-none">
      <div class="w-full h-full border-2 border-dashed border-white/50 rounded-lg relative"></div>
    </div>
    <!-- Controls -->
    <div class="absolute bottom-6 left-0 right-0 flex justify-center items-center gap-8">
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'takePhoto'}))" class="w-20 h-20 rounded-full bg-white p-1 shadow-lg active:scale-95 transition-transform">
        <div class="w-full h-full rounded-full border-4 border-slate-900 flex items-center justify-center">
          <div class="w-14 h-14 bg-primary rounded-full"></div>
        </div>
      </button>
    </div>
  </div>
  
  ${feedbackElement}

  <!-- Remarks Input (Conditional) -->
  ${!hideRemarks ? `
  <div class="mt-2">
    <label for="remarksInput" class="block text-xs font-semibold text-slate-500 uppercase tracking-wider mb-1">Remarks (Required)</label>
    <textarea id="remarksInput" rows="2" placeholder="e.g. Left at front door, signed by John" 
      class="w-full rounded-xl border border-slate-200 dark:border-slate-700 bg-slate-50 dark:bg-slate-800 p-3 text-sm focus:border-primary focus:ring-1 focus:ring-primary"></textarea>
  </div>
  ` : `<input type="hidden" id="remarksInput" value="Standalone POD delivery" />`}

  <button id="submitBtn" ${isButtonDisabled ? 'disabled' : ''} onclick="
      ${isStandalone && !photoBase64 ? `alert('A POD photo is required for this delivery.'); return;` : ''}
      const remarks = document.getElementById('remarksInput').value;
      ${!hideRemarks ? `if (!remarks.trim()) { alert('Please enter remarks before submitting.'); return; }` : ''}
      const btn = document.getElementById('submitBtn');
      btn.disabled = true;
      btn.innerText = 'Submitting...';
      btn.classList.add('opacity-50', 'cursor-not-allowed');
      window.ReactNativeWebView.postMessage(JSON.stringify({type:'submit', remarks: remarks}))" 
    class="w-full py-4 ${isButtonDisabled ? 'bg-slate-300 dark:bg-slate-800 text-slate-500 cursor-not-allowed' : 'bg-primary text-white active:scale-[0.98]'} font-bold rounded-xl shadow-lg mt-auto transition-all">
    ${btnText}
  </button>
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

export default function ScanPodScreen({ navigation, route }: any) {
  const webviewRef = useRef<WebView>(null);
  const docketNo: string = route?.params?.docketNo || 'Unknown';
  const statusId: number = route?.params?.statusId || 6;
  const deliveredPackages: number | undefined = route?.params?.deliveredPackages;
  const hideRemarks: boolean = route?.params?.hideRemarks === true;
  const isStandalone: boolean = route?.params?.standalone === true;
  const [photoBase64, setPhotoBase64] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    const requestCameraPermission = async () => {
      if (Platform.OS === 'android') {
        try {
          await PermissionsAndroid.request(PermissionsAndroid.PERMISSIONS.CAMERA);
        } catch (err) {
          console.warn(err);
        }
      }
    };
    requestCameraPermission();
  }, []);

  const toast = (type: string, title: string, msg = '') =>
    webviewRef.current?.injectJavaScript(`showToast('${type}','${title}','${msg}'); true;`);

  const submitPod = async (enteredRemarks: string) => {
    if (isSubmitting) return;
    setIsSubmitting(true);
    try {
      const token = await AsyncStorage.getItem('accessToken');
      
      const payload = {
        docketNo,
        statusId,
        status: statusId === 7 ? 'Part Delivery' : 'Delivered',
        remarks: enteredRemarks,
        deliveredPackages: deliveredPackages,
        podDocumentBase64: photoBase64 || '',
      };
      
      const response = await fetch(`${API_BASE}/update-status`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token || ''}`
        },
        body: JSON.stringify(payload),
      });

      const result = await response.json();
      const isSuccess = result.isSuccess || result.IsSuccess || result.statusCode === 200 || result.StatusCode === 200;

      if (!response.ok || !isSuccess) {
        throw new Error(result.message || result.Message || 'Server error');
      }

      toast('success', photoBase64 ? 'POD Submitted ✓' : 'Status Updated', photoBase64 ? 'POD uploaded successfully!' : 'Status updated without POD.');
      setTimeout(() => {
        navigation.replace('TrackDocketDetail', { docketNo });
      }, 1800);
    } catch (error: any) {
      const errorMsg = error.message || 'Could not upload POD. Please try again.';
      toast('error', 'Upload Failed', errorMsg.replace(/'/g, "\\'"));
      setIsSubmitting(false);
      webviewRef.current?.injectJavaScript(`
        var btn = document.getElementById('submitBtn');
        if (btn) { btn.disabled=false; btn.innerText='Submit POD'; btn.classList.remove('opacity-50','cursor-not-allowed'); }
        true;
      `);
    }
  };

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      if (msg.type === 'back') {
        navigation.goBack();
      } else if (msg.type === 'takePhoto') {
        ImagePicker.launchCamera(
          { mediaType: 'photo', includeBase64: true, quality: 0.5, maxWidth: 1000, maxHeight: 1000 },
          (response) => {
            if (response.didCancel) return;
            if (response.errorCode) {
              toast('error', 'Camera Error', response.errorMessage || 'Could not open camera.');
              return;
            }
            if (response.assets && response.assets.length > 0) {
              setPhotoBase64(response.assets[0].base64 || null);
            }
          },
        );
      } else if (msg.type === 'submit') {
        submitPod(msg.remarks);
      }
    } catch (e) {
      console.log('WebView message error', e);
    }
  };

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: buildScanPodHtml(docketNo, photoBase64, hideRemarks, isStandalone) }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        style={styles.webview}
      />
      <AppFooter />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  webview: { flex: 1 },
});

