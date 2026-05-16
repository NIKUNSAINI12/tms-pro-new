import React, { useRef, useState, useEffect } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView from 'react-native-webview';
import AsyncStorage from '@react-native-async-storage/async-storage';
import Tts from 'react-native-tts';
import { session } from './LoginScreen';
import { API_BASE, APP_VERSION } from '../constants/api';
import { TOAST_CSS, TOAST_JS } from '../utils/toastSnippet';
import AppFooter from '../components/AppFooter';

const USER_PROFILE_HTML = (userId: string, userName: string, userEmail: string, userRole: string, currentLang: string, appVersion: string) => `<!DOCTYPE html>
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
<title>User Profile</title>
<style>
  body { min-height: 100dvh; }
  ${TOAST_CSS}
  .toggle-checkbox:checked { right: 0; border-color: #16A085; }
  .toggle-checkbox:checked + .toggle-label { background-color: #16A085; }
</style>
</head>
<body class="bg-background-light dark:bg-background-dark font-display text-slate-900 dark:text-slate-100">
<div class="relative flex min-h-screen w-full flex-col max-w-md mx-auto bg-background-light dark:bg-background-dark shadow-xl">

  <!-- Header -->
  <header class="flex items-center bg-white dark:bg-slate-900 px-4 py-3 border-b border-slate-200 dark:border-slate-800 sticky top-0 z-10">
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'goBack'}))"
      class="flex h-10 w-10 items-center justify-center rounded-full active:bg-slate-100 dark:active:bg-slate-800 text-slate-600 dark:text-slate-300 transition-colors">
      <span class="material-symbols-outlined text-2xl">arrow_back</span>
    </button>
    <h1 class="text-lg font-bold ml-2">User Profile</h1>
  </header>

  <!-- Main Content -->
  <main class="flex-1 overflow-y-auto pb-24">
    <!-- Profile Header Section -->
    <div class="bg-white dark:bg-slate-900 pt-6 pb-8 px-4 flex flex-col items-center border-b border-slate-200 dark:border-slate-800 relative">
       <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'logout'}))" class="absolute top-4 right-4 text-xs font-bold text-red-500 bg-red-100 dark:bg-red-900/30 px-3 py-1.5 rounded-full flex items-center gap-1 active:scale-95 transition-transform"><span class="material-symbols-outlined text-sm">logout</span> Logout</button>
      <div class="h-24 w-24 rounded-full bg-primary/10 border-4 border-white dark:border-slate-800 shadow-md flex items-center justify-center text-primary mb-3 relative">
        <span class="material-symbols-outlined text-4xl">person</span>
      </div>
      <h2 class="text-xl font-bold text-slate-900 dark:text-slate-100" id="userNameLabel">${userName}</h2>
      <p class="text-sm text-slate-500 dark:text-slate-400 mt-1" id="userRoleLabel">${userRole}</p>
    </div>



      <!-- Personal Info -->
      <h3 class="text-xs font-bold text-slate-400 uppercase tracking-wider mt-8 mb-3 ml-1">Personal Information</h3>
      <div class="bg-white dark:bg-slate-900 rounded-2xl border border-slate-200 dark:border-slate-800 overflow-hidden shadow-sm">
        <div class="flex items-center justify-between p-4 border-b border-slate-100 dark:border-slate-800/50">
          <div class="flex items-center gap-3">
             <div class="h-8 w-8 rounded-full bg-slate-100 dark:bg-slate-800 flex items-center justify-center text-slate-500">
               <span class="material-symbols-outlined text-[18px]">badge</span>
             </div>
             <div>
               <p class="text-[10px] text-slate-500 font-medium">User ID</p>
               <p class="text-sm font-semibold text-slate-900 dark:text-slate-100 mt-0.5" id="userIdLabel">${userId}</p>
             </div>
          </div>
        </div>
        <div class="flex items-center justify-between p-4">
          <div class="flex items-center gap-3">
             <div class="h-8 w-8 rounded-full bg-slate-100 dark:bg-slate-800 flex items-center justify-center text-slate-500">
               <span class="material-symbols-outlined text-[18px]">mail</span>
             </div>
             <div>
               <p class="text-[10px] text-slate-500 font-medium">Email Address</p>
               <p class="text-sm font-semibold text-slate-900 dark:text-slate-100 mt-0.5" id="userEmailLabel">${userEmail}</p>
             </div>
          </div>
        </div>
      </div>

      <!-- Voice & Scanning -->
      <h3 class="text-xs font-bold text-slate-400 uppercase tracking-wider mt-8 mb-3 ml-1">Voice & Localization</h3>
      <div class="bg-white dark:bg-slate-900 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm px-4 py-1">
        <div class="flex items-center justify-between py-4 border-b border-slate-50 dark:border-slate-800/50">
          <div class="flex items-center gap-3">
             <div class="h-8 w-8 rounded-full bg-slate-100 dark:bg-slate-800 flex items-center justify-center text-slate-500">
               <span class="material-symbols-outlined text-[18px]">translate</span>
             </div>
             <div><p class="text-sm font-semibold text-slate-900 dark:text-slate-100">Scanning Voice Language</p></div>
          </div>
          <select id="voiceLanguage" onchange="window.ReactNativeWebView.postMessage(JSON.stringify({type:'setLanguage', lang:this.value}))" class="text-sm border-none bg-transparent font-bold text-primary focus:ring-0 cursor-pointer">
            <option value="en-IN">English (India)</option>
            <option value="hi-IN">Hindi (India)</option>
          </select>
        </div>
        <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'testVoice'}))" class="w-full mt-2 mb-3 py-2 bg-slate-100 dark:bg-slate-800 rounded-xl text-xs font-bold text-slate-600 dark:text-slate-300 active:scale-95 transition-transform flex items-center justify-center gap-2">
          <span class="material-symbols-outlined text-sm">volume_up</span> Test Voice Output
        </button>
      </div>

      <!-- App Info Section -->
      <h3 class="text-xs font-bold text-slate-400 uppercase tracking-wider mt-8 mb-3 ml-1">App Info</h3>
      <div class="bg-white dark:bg-slate-900 rounded-2xl border border-slate-200 dark:border-slate-800 px-4 py-4 shadow-sm flex justify-between items-center mb-6">
         <span class="text-sm font-semibold text-slate-900 dark:text-slate-100">App Version</span>
         <span class="text-xs font-bold bg-slate-100 dark:bg-slate-800 text-slate-500 px-2 py-1 rounded-md">${appVersion}</span>
      </div>

      <!-- Security Section -->
    </div>
  </main>

  <!-- Password Modal -->
  <div id="pwdModal" style="display: none; opacity: 0; transition: opacity 0.3s;" class="fixed inset-0 z-50 items-center justify-center bg-black/40 backdrop-blur-sm">
    <div class="bg-white dark:bg-slate-900 rounded-2xl w-11/12 max-sm p-5 shadow-2xl" id="pwdModalContent" style="transform: scale(0.95); transition: transform 0.3s;">
      <div class="flex justify-between items-center mb-4">
        <h4 class="text-lg font-bold text-slate-900 dark:text-slate-100 flex items-center gap-2">Change Password</h4>
        <button onclick="closePasswordModal()" class="text-slate-400 hover:text-slate-600 p-1"><span class="material-symbols-outlined">close</span></button>
      </div>
      <div class="space-y-4">
        <input type="password" id="currentPwd" placeholder="Current Password" class="w-full bg-slate-50 dark:bg-slate-800 border-slate-200 rounded-xl px-4 py-3 text-sm outline-none"/>
        <input type="password" id="newPwd" placeholder="New Password" class="w-full bg-slate-50 dark:bg-slate-800 border-slate-200 rounded-xl px-4 py-3 text-sm outline-none"/>
        <input type="password" id="confirmPwd" placeholder="Confirm New Password" class="w-full bg-slate-50 dark:bg-slate-800 border-slate-200 rounded-xl px-4 py-3 text-sm outline-none"/>
        <button onclick="changePassword()" class="w-full bg-primary text-white font-bold py-3.5 rounded-xl active:scale-[0.98]">Update Password</button>
      </div>
    </div>
  </div>

</div>
<script>
  ${TOAST_JS}


  window.closePasswordModal = function() {
      document.getElementById('pwdModal').style.opacity = '0'; 
      document.getElementById('pwdModalContent').style.transform = 'scale(0.95)'; 
      setTimeout(function(){ document.getElementById('pwdModal').style.display = 'none'; }, 300);
  };

  function changePassword() {
    window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'changePassword' }));
  }

  // Set the current language value on load
  (function() {
    const currentLang = '${currentLang}';
    const select = document.getElementById('voiceLanguage');
    if (select) select.value = currentLang;
  })();
</script>
</body></html>`;

export default function UserProfileScreen({ navigation }: any) {
  const webviewRef = useRef<WebView>(null);
  const [scanMode, setScanMode] = useState<string>('HHT');
  const [userLang, setUserLang] = useState<string>('en-IN');
  const [isLoaded, setIsLoaded] = useState(false);

  useEffect(() => {
    (async () => {
      const saved = await AsyncStorage.getItem('scanning_mode');
      if (saved) setScanMode(saved);
      const lang = await AsyncStorage.getItem('userLanguage');
      if (lang) setUserLang(lang);
      setIsLoaded(true);
    })();
  }, []);

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      switch (msg.type) {
        case 'goBack':
          navigation.goBack();
          break;

        case 'logout':
          (async () => {
             await AsyncStorage.removeItem('accessToken');
             await AsyncStorage.removeItem('userId');
             navigation.replace('Login');
          })();
          break;

        case 'setLanguage':
          (async () => {
             await AsyncStorage.setItem('userLanguage', msg.lang);
             setUserLang(msg.lang);
             Tts.setDefaultLanguage(msg.lang);
             Tts.speak(msg.lang === 'hi-IN' ? 'भाषा बदल दी गई है' : 'Language updated');
             webviewRef.current?.injectJavaScript(`showToast('Language updated to ' + '${msg.lang}', 'success')`);
          })();
          break;

        case 'testVoice':
          Tts.speak(userLang === 'hi-IN' ? 'यह एक परीक्षण आवाज है' : 'This is a test voice output');
          break;
      }
    } catch (e) { console.log('WebView message error:', e); }
  };

  if (!isLoaded) return null; // Avoid render before reading storage

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
      {isLoaded && (
        <WebView
          ref={webviewRef}
          originWhitelist={['*']}
          source={{
            html: USER_PROFILE_HTML(
              session.userId || 'User',
              session.userName || 'John Doe',
              (session.userName || 'user').toLowerCase().replace(/ /g, '.') + '@fleet.com',
              'Driver',
              userLang,
              APP_VERSION
            )
          }}
          onMessage={handleMessage}
          javaScriptEnabled={true}
          domStorageEnabled={true}
          showsVerticalScrollIndicator={false}
          style={styles.webview}
        />
      )}
      <AppFooter />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#fff' },
  webview: { flex: 1, backgroundColor: 'transparent' },
});
