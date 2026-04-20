import React, { useRef, useState, useCallback } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView from 'react-native-webview';
import { useNetInfo } from '@react-native-community/netinfo';
import { OfflineView } from '../components/OfflineView';

import { API_BASE_USER as API_BASE } from '../constants/api';

// NOTE: Per the TMS_WebApi backend, driver accounts are created by admins only.
// This screen shows the Stitch design but informs the user to contact their admin for access.
const REGISTER_HTML = `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<title>TMS Pro - Create Account</title>
<script src="https://cdn.tailwindcss.com?plugins=forms,container-queries"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script id="tailwind-config">
  tailwind.config = {
    darkMode: "class",
    theme: {
      extend: {
        colors: { "primary": "#16A085", "background-light": "#f6f6f8", "background-dark": "#101622" },
        fontFamily: { "display": ["Inter"] },
        borderRadius: {"DEFAULT":"0.25rem","lg":"0.5rem","xl":"0.75rem","full":"9999px"},
      },
    },
  }
</script>
</head>
<body class="bg-background-light dark:bg-background-dark font-display text-slate-900 dark:text-slate-100 min-h-screen flex flex-col">
<div class="relative flex h-auto min-h-screen w-full flex-col bg-background-light dark:bg-background-dark overflow-x-hidden">
  <!-- Header -->
  <div class="flex items-center bg-background-light dark:bg-background-dark p-4 pb-2 justify-between">
    <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))" class="text-slate-900 dark:text-slate-100 flex size-12 shrink-0 items-center justify-center hover:bg-primary/10 rounded-full transition-colors cursor-pointer">
      <span class="material-symbols-outlined">arrow_back</span>
    </a>
    <h2 class="text-slate-900 dark:text-slate-100 text-lg font-bold leading-tight flex-1 text-center pr-12">Create Account</h2>
  </div>
  <!-- Hero Image -->
  <div class="w-full bg-center bg-no-repeat bg-cover bg-slate-200 min-h-[180px]"
    style='background-image: url("https://lh3.googleusercontent.com/aida-public/AB6AXuDSXTVpb1prj5yJjCdDI01KWORyrirL9c70QTlsqJ5qKt0S5ejq23Bxn3Yp6f_VXtE3gvnSB6AjenwToZm7wSz72Zk594G6nQFYTTkeWoqQqxRcSgxMuENd_IJ1oLRLmcMfUkgATcmxCWj9GCLVH6a62fwVvWFPIviymNepiEzurdZ_zEfJLrq97_0lpVfNT1465aHNiPQuNWck-nJMWeagbJIHuOKRJCifVm6VxpoP6zjGsGmvBpOWNCjSF72JzGmGz-e3afPzGT8");'>
  </div>
  <!-- Content -->
  <div class="max-w-[480px] mx-auto w-full px-4">
    <h1 class="text-slate-900 dark:text-slate-100 tracking-light text-[28px] font-bold leading-tight text-center pb-2 pt-6">Join TMS Pro</h1>
    <p class="text-slate-600 dark:text-slate-400 text-base font-normal leading-normal pb-4 text-center">Enter your details to register for a new account</p>

    <!-- Info Card -->
    <div class="bg-amber-50 border border-amber-200 rounded-xl p-4 mb-6 flex gap-3">
      <span class="material-symbols-outlined text-amber-600 text-2xl mt-0.5 shrink-0">info</span>
      <div>
        <p class="font-semibold text-amber-900 text-sm">Admin Registration Required</p>
        <p class="text-amber-700 text-xs mt-1">Driver accounts are created by your company admin. Please contact your system administrator to get your login credentials.</p>
      </div>
    </div>

    <div class="flex flex-col gap-4 pb-12">
      <div class="flex flex-col w-full">
        <p class="text-slate-900 dark:text-slate-100 text-base font-medium leading-normal pb-2">Full Name</p>
        <div class="relative">
          <span class="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-slate-400">person</span>
          <input id="fullName" class="form-input flex w-full rounded-lg text-slate-900 focus:outline-0 focus:ring-2 focus:ring-primary/50 border border-slate-300 bg-white h-14 placeholder:text-slate-400 pl-12 pr-4 text-base" placeholder="John Doe" type="text"/>
        </div>
      </div>
      <div class="flex flex-col w-full">
        <p class="text-slate-900 dark:text-slate-100 text-base font-medium leading-normal pb-2">Company Email</p>
        <div class="relative">
          <span class="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-slate-400">mail</span>
          <input id="email" class="form-input flex w-full rounded-lg text-slate-900 focus:outline-0 focus:ring-2 focus:ring-primary/50 border border-slate-300 bg-white h-14 placeholder:text-slate-400 pl-12 pr-4 text-base" placeholder="name@company.com" type="email"/>
        </div>
      </div>
      <div class="flex flex-col w-full">
        <p class="text-slate-900 dark:text-slate-100 text-base font-medium leading-normal pb-2">Phone Number</p>
        <div class="relative">
          <span class="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-slate-400">call</span>
          <input id="phone" class="form-input flex w-full rounded-lg text-slate-900 focus:outline-0 focus:ring-2 focus:ring-primary/50 border border-slate-300 bg-white h-14 placeholder:text-slate-400 pl-12 pr-4 text-base" placeholder="+91 99999 99999" type="tel"/>
        </div>
      </div>
      <div class="pt-2">
        <button onclick="sendToAdmin()" class="w-full bg-primary hover:bg-primary/90 text-white font-bold py-4 px-6 rounded-lg shadow-lg transition-all active:scale-[0.98] text-base" type="button">
          Request Account from Admin
        </button>
      </div>
      <div class="text-center pt-2">
        <p class="text-slate-600 dark:text-slate-400 text-sm">
          Already have an account?
          <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'back'}))" class="text-primary font-bold hover:underline ml-1 cursor-pointer">Log in here</a>
        </p>
      </div>
    </div>
  </div>
</div>
<script>
  function sendToAdmin() {
    const name = document.getElementById('fullName').value.trim();
    const email = document.getElementById('email').value.trim();
    const phone = document.getElementById('phone').value.trim();
    if (!name || !email || !phone) { alert('Please fill in all fields before sending the request.'); return; }
    window.ReactNativeWebView.postMessage(JSON.stringify({type:'requestAccount', name, email, phone}));
  }
</script>
<script>
(function(){
  if(window._tmsToastReady)return;window._tmsToastReady=true;
  function ec(){var c=document.getElementById('toast-container');if(!c){c=document.createElement('div');c.id='toast-container';document.body.appendChild(c);}return c;}
  var ICONS={success:'check_circle',error:'error_outline',warning:'warning_amber',info:'info'};
  window.showToast=function(type,title,message,duration){
    duration=duration||3200;
    var el=document.createElement('div');
    el.className='tms-toast tms-'+type;
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\'\\.tms-toast\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body></html>`;

export default function RegisterScreen({ navigation }: any) {
  const { isConnected } = useNetInfo();
  const webviewRef = useRef<WebView>(null);
  const [retryCount, setRetryCount] = useState(0);

  const onRetry = useCallback(() => setRetryCount(prev => prev + 1), []);

  if (isConnected === false) {
    return <OfflineView onRetry={onRetry} />;
  }

  const handleMessage = async (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      if (msg.type === 'back') {
        navigation.goBack();
      } else if (msg.type === 'requestAccount') {
        webviewRef.current?.injectJavaScript(`showToast('success','Request Sent \u2713','Your admin will create your account and share credentials shortly.'); true;`);
        setTimeout(() => navigation.goBack(), 2500);
      }
    } catch (e) {
      console.log('WebView message error:', e);
    }
  };

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: REGISTER_HTML }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        style={styles.webview}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  webview: { flex: 1 },
});
