import React, { useRef, useState, useCallback } from 'react';
import { View, StyleSheet, StatusBar, Platform } from 'react-native';
import WebView from 'react-native-webview';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { useNetInfo } from '@react-native-community/netinfo';
import { getNotificationCSS, getNotificationJS, inlineBanner } from '../utils/notifications';
import { useActiveNav } from '../context/ActiveNavContext';
import { OfflineView } from '../components/OfflineView';

// Simple in-memory session store (replace with SecureStorage later)
export const session = { accessToken: '', refreshToken: '', userId: '', userName: '', companyId: '' };

// Importing dynamic API constants and the setter for the company name
import { API_BASE_USER as API_BASE, setCompanyName } from '../constants/api';

const SHARED_HEAD = `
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
  <style>${getNotificationCSS()}  #toast-container{position:fixed;top:12px;left:12px;right:12px;z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;}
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
`;

const LOGIN_HTML = `<!DOCTYPE html>
<html class="light" lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<title>TMS Pro - Login</title>
${SHARED_HEAD}
</head>
<body class="bg-background-light dark:bg-background-dark font-display antialiased">
<div class="relative flex h-auto min-h-screen w-full flex-col bg-background-light dark:bg-background-dark overflow-x-hidden">
  <!-- Hero Section -->
  <div class="w-full bg-center bg-no-repeat bg-cover flex flex-col justify-end overflow-hidden bg-primary min-h-[240px] shadow-lg"
    style='background-image: url("https://lh3.googleusercontent.com/aida-public/AB6AXuC9BLErFAxGJsNywmIjDdW_xIu9afH_4GE2Mvey_Hfnpo53SSa4t3QhzkgaQuByIV8-X8naX3lV-9IHrLfftlw1tcfQjXEocxKE6OB8lgOfmwW58LhWo277eyZ04l_ydjAmkHJXe0_yLDd17MjE5GNvxwNSrQTfBiWtGKYZKhiDla5VK3B9DF9Ey_0U9iYZoqHc-FWVvgvxW14TFyQX1CRdHdeX4VpfjP4E1lUBf7gXw-yEIe0Ee9sN0MVVyQZi6allMvcbx3SielU");'>
    <div class="p-6 pb-8 bg-gradient-to-t from-primary/80 to-transparent">
      <h1 class="text-white text-3xl font-bold drop-shadow">TMS Pro</h1>
      <p class="text-white/70 text-sm">Transport Management System</p>
    </div>
  </div>
  <!-- Login Form -->
  <div class="flex flex-col flex-1 px-6 pb-10 pt-8 max-w-[480px] mx-auto w-full">
    <div class="mb-6">
      <h1 class="text-slate-900 tracking-tight text-[28px] font-bold leading-tight">Welcome Back</h1>
      <p class="text-slate-500 text-base leading-normal mt-1">Secure access to your fleet management dashboard</p>
    </div>
    <div class="space-y-4">
      <div class="flex flex-col w-full">
        <label class="text-slate-700 text-sm font-semibold pb-2">Company Code</label>
        <input id="companyCode" class="form-input flex w-full rounded-xl text-slate-900 focus:outline-0 focus:ring-2 focus:ring-primary/50 border border-slate-300 bg-white h-14 placeholder:text-slate-400 p-[15px] text-base" placeholder="e.g. TMS001" type="text"/>
      </div>
      <div class="flex flex-col w-full">
        <label class="text-slate-700 text-sm font-semibold pb-2">Username</label>
        <input id="username" class="form-input flex w-full rounded-xl text-slate-900 focus:outline-0 focus:ring-2 focus:ring-primary/50 border border-slate-300 bg-white h-14 placeholder:text-slate-400 p-[15px] text-base" placeholder="Enter your username" type="text"/>
      </div>
      <div class="flex flex-col w-full">
        <label class="text-slate-700 text-sm font-semibold pb-2">Password</label>
        <div class="flex w-full items-stretch rounded-xl shadow-sm">
          <input id="password" class="form-input flex w-full min-w-0 flex-1 rounded-l-xl text-slate-900 focus:outline-0 focus:ring-2 focus:ring-primary/50 border border-slate-300 bg-white h-14 placeholder:text-slate-400 p-[15px] border-r-0 text-base" placeholder="Enter your password" type="password"/>
          <button onclick="togglePwd()" class="text-slate-500 flex border border-slate-300 bg-white items-center justify-center px-4 rounded-r-xl border-l-0 hover:text-primary" type="button">
            <span class="material-symbols-outlined" id="eyeIcon">visibility</span>
          </button>
        </div>
      </div>
      <div class="pt-4">
        <button onclick="doLogin()" id="loginBtn" class="w-full bg-primary hover:bg-primary/90 text-white font-bold py-4 px-6 rounded-xl shadow-md transition-all active:scale-[0.98] text-lg flex items-center justify-center gap-2" type="button">
          <span class="material-symbols-outlined">login</span>
          Login to Dashboard
        </button>
      </div>
    </div>
    <div class="mt-auto pt-10 text-center">
      <p class="text-slate-500 text-sm">
        New to TMS Pro?
        <a onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'goRegister'}))" class="text-primary font-bold hover:underline ml-1 cursor-pointer">Register</a>
      </p>
    </div>
  </div>
</div>
<script>
  ${getNotificationJS()}
  function togglePwd() {
    const p = document.getElementById('password');
    const icon = document.getElementById('eyeIcon');
    p.type = p.type === 'password' ? 'text' : 'password';
    icon.textContent = p.type === 'password' ? 'visibility' : 'visibility_off';
  }
  function doLogin() {
    const c = document.getElementById('companyCode').value.trim();
    const u = document.getElementById('username').value.trim();
    const p = document.getElementById('password').value;
    if (!c) { toastWarning('Company Code is required.', 'Missing Field'); return; }
    if (!u) { toastWarning('Username is required.', 'Missing Field'); return; }
    if (!p) { toastWarning('Password is required.', 'Missing Field'); return; }
    const btn = document.getElementById('loginBtn');
    btn.disabled = true;
    btn.innerHTML = '<span class="material-symbols-outlined animate-spin">cached</span> Logging in...';
    window.ReactNativeWebView.postMessage(JSON.stringify({type:'login', companyCode:c, userName:u, password:p}));
  }
  function resetBtn() {
    const btn = document.getElementById('loginBtn');
    if (btn) { btn.disabled = false; btn.innerHTML = '<span class="material-symbols-outlined">login</span> Login to Dashboard'; }
  }
  window.onLoginError = function(msg) { resetBtn(); toastError(msg, 'Login Failed'); };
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
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\'\.tms-toast\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body></html>`;

const OTP_HTML = (userId: number, devOtp: string) => `<!DOCTYPE html>
<html lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<title>TMS Pro - Verify OTP</title>
${SHARED_HEAD}
</head>
<body class="font-display bg-background-light min-h-screen">
<div class="max-w-md w-full mx-auto px-6 pt-16 pb-10">
  <div class="text-center mb-8">
    <div class="w-20 h-20 bg-primary/10 rounded-full flex items-center justify-center mx-auto mb-4">
      <span class="material-symbols-outlined text-primary" style="font-size: 40px">security</span>
    </div>
    <h1 class="text-2xl font-bold text-slate-900">Verify OTP</h1>
    <p class="text-slate-500 mt-2 text-sm">Enter the OTP sent to your registered mobile or email.</p>
  </div>

  <!-- Always-visible Dev OTP Box (filled by React Native after load) -->
  <div id="devOtpBox" style="display:none" class="alert-banner alert-dev mb-2">
    <span class="material-symbols-outlined alert-icon">bug_report</span>
    <div>
      <div class="alert-title">&#x1F527; Dev Mode — Your OTP</div>
      <div class="alert-body" id="devOtpValue" style="font-size:22px;font-weight:800;letter-spacing:0.25em">---</div>
      <div style="font-size:11px;opacity:0.6;margin-top:2px">Copy this into the field below</div>
    </div>
  </div>

  <div class="space-y-4 mt-4">
    <input id="otpInput" maxlength="6" inputmode="numeric" value="${devOtp}"
      class="form-input w-full rounded-xl border-2 border-slate-300 bg-white h-16 text-center text-3xl font-bold tracking-[0.4em] text-primary focus:ring-2 focus:ring-primary/50 focus:border-primary focus:outline-none transition-all"
      placeholder="• • • • • •" type="number"/>
    <button onclick="verifyOtp()" id="verifyBtn"
      class="w-full bg-primary text-white font-bold py-4 rounded-xl shadow-md text-lg active:scale-[0.98] transition-all flex items-center justify-center gap-2">
      <span class="material-symbols-outlined">verified</span>
      Verify &amp; Login
    </button>
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'otpBack'}))"
      class="w-full text-primary font-semibold py-3 text-sm flex items-center justify-center gap-1">
      <span class="material-symbols-outlined text-sm">arrow_back</span> Back to Login
    </button>
  </div>
</div>
<script>
  ${getNotificationJS()}
  function verifyOtp() {
    const otp = document.getElementById('otpInput').value.trim();
    if (!otp || otp.length < 4) { toastWarning('Please enter the OTP first.', 'Missing OTP'); return; }
    const btn = document.getElementById('verifyBtn');
    btn.disabled = true;
    btn.innerHTML = '<span class="material-symbols-outlined">cached</span> Verifying...';
    window.ReactNativeWebView.postMessage(JSON.stringify({type:'verifyOtp', userId:${userId}, otp:otp}));
  }
  function resetBtn() {
    const btn = document.getElementById('verifyBtn');
    if (btn) { btn.disabled = false; btn.innerHTML = '<span class="material-symbols-outlined">verified</span> Verify & Login'; }
  }
  window.onOtpError = function(msg) { resetBtn(); toastError(msg, 'OTP Error'); };
  // Wait for page to initialize, then check if OTP is already pre-filled
  window.addEventListener('load', function() {
    window.ReactNativeWebView.postMessage(JSON.stringify({type:'otpScreenReady'}));
    var otpVal = document.getElementById('otpInput').value;
    if (otpVal && otpVal.length >= 4) {
      if (typeof showToast === 'function') {
        showToast('info', 'OTP Auto-filled', 'OTP has been populated.');
      }
      setTimeout(verifyOtp, 600);
    }
  });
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
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\'\.tms-toast\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body></html>`;

export default function LoginScreen({ navigation, route }: any) {
  const { isConnected } = useNetInfo();
  const webviewRef = useRef<WebView>(null);
  const [screen, setScreen] = useState<'login' | 'otp'>('login');
  const [retryCount, setRetryCount] = useState(0);
  const [otpData, setOtpData] = useState<{ userId: number; devOtp: string }>({ userId: 0, devOtp: '' });
  const { initForUser } = useActiveNav();
  // Ref so onLoad always sees latest OTP without stale closure
  const otpRef = React.useRef('');

  const onRetry = useCallback(() => setRetryCount(prev => prev + 1), []);

  if (isConnected === false) {
    return <OfflineView onRetry={onRetry} />;
  }

  const injectError = (fnName: string, msg: string) => {
    webviewRef.current?.injectJavaScript(`window.${fnName}('${msg.replace(/'/g, "\\'")}')||true;`);
  };

  const handleMessage = async (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);

      if (msg.type === 'otpScreenReady') {
        if (otpRef.current) {
          webviewRef.current?.injectJavaScript(`
            try {
              var input = document.getElementById('otpInput');
              if (input && (!input.value || input.value.length < 4)) {
                 input.value = '${otpRef.current}';
                 if (typeof showToast === 'function') {
                    showToast('info', 'OTP Auto-filled', 'OTP has been populated.');
                 }
                 if (typeof verifyOtp === 'function') setTimeout(verifyOtp, 600);
              }
            } catch(e){}
            true;
          `);
        }
      } else if (msg.type === 'goRegister') {
        navigation.navigate('Register');

      } else if (msg.type === 'login') {
        try {
          const res = await fetch(`${API_BASE}/Login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Accept': 'application/json' },
            body: JSON.stringify({ CompanyCode: msg.companyCode, UserName: msg.userName, Password: msg.password }),
          });
          const json = await res.json();
          console.log('Login Response:', JSON.stringify(json));

          if (json.IsSuccess || json.isSuccess) {
            const data = json.Data ?? json.data ?? {};
            const userId = data.UserId ?? data.userId ?? 0;
            // Catch all possible case variations for otp
            const devOtp = String(data.OTP ?? data.oTP ?? data.Otp ?? data.otp ?? '');
            console.log('[Login] userId:', userId, 'devOtp:', devOtp);
            session.userName = msg.userName;
            otpRef.current = devOtp;
            setOtpData({ userId, devOtp });
            setScreen('otp');
          } else {
            injectError('onLoginError', json.Message || json.message || 'Invalid credentials.');
          }
        } catch (e: any) {
          injectError('onLoginError', 'Could not reach the server. Check your network.');
        }

      } else if (msg.type === 'verifyOtp') {
        try {
          const res = await fetch(`${API_BASE}/VerifyOtp`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Accept': 'application/json' },
            body: JSON.stringify({ UserId: msg.userId, Otp: msg.otp }),
          });
          const json = await res.json();
          console.log('VerifyOTP Response:', JSON.stringify(json));

          if (json.IsSuccess || json.isSuccess) {
            const data = json.Data ?? json.data ?? {};
            session.accessToken = data.AccessToken ?? data.accessToken ?? '';
            session.refreshToken = data.RefreshToken ?? data.refreshToken ?? '';
            session.userId = String(data.UserId ?? data.userId ?? '');
            session.companyId = String(data.CompanyId ?? data.companyId ?? '');

            await AsyncStorage.setItem('accessToken', session.accessToken);
            await AsyncStorage.setItem('refreshToken', session.refreshToken);
            await AsyncStorage.setItem('userId', session.userId);
            await AsyncStorage.setItem('userName', session.userName);
            await AsyncStorage.setItem('companyId', session.companyId);
            
            // Synchronize Company Name from the backend (DefaultCompanyName) 
            // and update the global branding state.
            const companyName = data.DefaultCompanyName ?? data.CompanyName ?? data.defaultCompanyName ?? data.companyName;
            if (companyName) {
              await AsyncStorage.setItem('company_name', companyName);
              setCompanyName(companyName);
            }

            await initForUser(session.userId, session.accessToken);
            navigation.replace('Dashboard');
          } else {
            injectError('onOtpError', json.Message || json.message || 'Invalid or expired OTP.');
          }
        } catch (e: any) {
          injectError('onOtpError', 'Could not reach the server. Check your network.');
        }

      } else if (msg.type === 'otpBack') {
        setScreen('login');
      }
    } catch (e) {
      console.log('WebView message error:', e);
    }
  };

  return (
    <View style={[styles.container, { paddingTop: Platform.OS === 'android' ? (StatusBar.currentHeight || 0) : 0 }]}>
      <StatusBar barStyle="light-content" backgroundColor="#16A085" translucent={true} />
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: screen === 'login' ? LOGIN_HTML : OTP_HTML(otpData.userId, otpData.devOtp) }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        style={styles.webview}
        onLoadEnd={() => {
          if (screen === 'login' && route?.params?.successMessage) {
            const msg = route.params.successMessage;
            webviewRef.current?.injectJavaScript(`
              setTimeout(function() {
                if (typeof showToast === 'function') {
                  showToast('success', 'Verification Successful', '${msg.replace(/'/g, "\\'")}', 4000);
                }
              }, 600);
              true;
            `);
          }
        }}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  webview: { flex: 1 },
});
