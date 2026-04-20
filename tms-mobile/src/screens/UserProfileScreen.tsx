import React, { useRef, useState } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView from 'react-native-webview';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { session } from './LoginScreen';
import { TOAST_CSS, TOAST_JS } from '../utils/toastSnippet';

const USER_PROFILE_HTML = (userId: string, userName: string, userEmail: string, userRole: string) => `<!DOCTYPE html>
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
  body { min-height: max(884px, 100dvh); }
  ${TOAST_CSS}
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
        <button class="absolute bottom-0 right-0 h-8 w-8 rounded-full bg-primary text-white border-2 border-white flex items-center justify-center active:scale-95 transition-transform shadow-sm">
           <span class="material-symbols-outlined text-sm">edit</span>
        </button>
      </div>
      <h2 class="text-xl font-bold text-slate-900 dark:text-slate-100" id="userNameLabel">${userName}</h2>
      <p class="text-sm text-slate-500 dark:text-slate-400 mt-1" id="userRoleLabel">${userRole}</p>
    </div>

    <!-- Details Section -->
    <div class="px-4 py-6">
      <h3 class="text-xs font-bold text-slate-400 uppercase tracking-wider mb-3 ml-1">Personal Information</h3>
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

        <div class="flex items-center justify-between p-4 border-b border-slate-100 dark:border-slate-800/50">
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
        
        <div class="flex items-center justify-between p-4">
          <div class="flex items-center gap-3">
             <div class="h-8 w-8 rounded-full bg-slate-100 dark:bg-slate-800 flex items-center justify-center text-slate-500">
               <span class="material-symbols-outlined text-[18px]">phone</span>
             </div>
             <div>
               <p class="text-[10px] text-slate-500 font-medium">Phone Number</p>
               <p class="text-sm font-semibold text-slate-900 dark:text-slate-100 mt-0.5">+1 (555) 000-0000</p>
             </div>
          </div>
        </div>

      </div>

    <!-- Change Password Section -->
      <h3 class="text-xs font-bold text-slate-400 uppercase tracking-wider mt-8 mb-3 ml-1">Security</h3>
      <div class="bg-white dark:bg-slate-900 rounded-2xl border border-slate-200 dark:border-slate-800 p-2 shadow-sm">
        <button onclick="document.getElementById('pwdModal').style.display = 'flex'; setTimeout(function(){ document.getElementById('pwdModal').style.opacity = '1'; document.getElementById('pwdModalContent').style.transform = 'scale(1)'; }, 10);" class="w-full flex items-center justify-between p-3 rounded-xl active:bg-slate-50 dark:active:bg-slate-800 transition-colors">
            <div class="flex items-center gap-3">
              <div class="h-8 w-8 rounded-full bg-primary/10 flex items-center justify-center text-primary">
                <span class="material-symbols-outlined text-[18px]">lock_reset</span>
              </div>
              <span class="text-sm font-bold text-slate-900 dark:text-slate-100">Change Password</span>
            </div>
            <span class="material-symbols-outlined text-slate-400">chevron_right</span>
        </button>
      </div>
    </div>
  </main>

  <!-- Password Modal -->
  <div id="pwdModal" style="display: none; opacity: 0; transition: opacity 0.3s;" class="fixed inset-0 z-50 items-center justify-center bg-black/40 backdrop-blur-sm">
    <div class="bg-white dark:bg-slate-900 rounded-2xl w-11/12 max-w-sm p-5 shadow-2xl" id="pwdModalContent" style="transform: scale(0.95); transition: transform 0.3s;">
      <div class="flex justify-between items-center mb-4">
        <h4 class="text-lg font-bold text-slate-900 dark:text-slate-100 flex items-center gap-2"><span class="material-symbols-outlined text-primary">encrypted</span> Change Password</h4>
        <button onclick="document.getElementById('pwdModal').style.opacity = '0'; document.getElementById('pwdModalContent').style.transform = 'scale(0.95)'; setTimeout(function(){ document.getElementById('pwdModal').style.display = 'none'; document.getElementById('currentPwd').value=''; document.getElementById('newPwd').value=''; document.getElementById('confirmPwd').value=''; }, 300);" class="text-slate-400 hover:text-slate-600 dark:hover:text-slate-200 p-1 rounded-full"><span class="material-symbols-outlined">close</span></button>
      </div>
      
      <div class="space-y-4">
        <div>
          <label class="block text-xs font-medium text-slate-600 dark:text-slate-400 mb-1.5">Current Password</label>
          <input type="password" id="currentPwd" placeholder="Enter current password" class="w-full bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl px-4 py-3 text-sm focus:ring-2 focus:ring-primary/20 focus:border-primary transition-colors outline-none"/>
        </div>
        <div>
          <label class="block text-xs font-medium text-slate-600 dark:text-slate-400 mb-1.5">New Password</label>
          <input type="password" id="newPwd" placeholder="Enter new password" class="w-full bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl px-4 py-3 text-sm focus:ring-2 focus:ring-primary/20 focus:border-primary transition-colors outline-none"/>
        </div>
        <div>
          <label class="block text-xs font-medium text-slate-600 dark:text-slate-400 mb-1.5">Confirm New Password</label>
          <input type="password" id="confirmPwd" placeholder="Confirm new password" class="w-full bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl px-4 py-3 text-sm focus:ring-2 focus:ring-primary/20 focus:border-primary transition-colors outline-none"/>
        </div>
        
        <button onclick="changePassword()" class="w-full mt-2 bg-primary hover:bg-emerald-600 text-white font-bold py-3.5 px-4 rounded-xl flex justify-center items-center gap-2 transition-colors shadow-sm active:scale-[0.98]">
            Update Password
        </button>
      </div>
    </div>
  </div>

</div>
<script>
  ${TOAST_JS}

  window.closePasswordModal = function() {
      document.getElementById('pwdModal').style.opacity = '0'; 
      document.getElementById('pwdModalContent').style.transform = 'scale(0.95)'; 
      setTimeout(function(){ 
          document.getElementById('pwdModal').style.display = 'none'; 
          document.getElementById('currentPwd').value=''; 
          document.getElementById('newPwd').value=''; 
          document.getElementById('confirmPwd').value=''; 
      }, 300);
  };

  function changePassword() {
    const cur = document.getElementById('currentPwd').value;
    const nw = document.getElementById('newPwd').value;
    const con = document.getElementById('confirmPwd').value;

    if (!cur || !nw || !con) {
       showToast('warning', 'Missing Fields', 'Please fill in all password fields.');
       return;
    }
    if (nw !== con) {
       showToast('error', 'Mismatch', 'New passwords do not match.');
       return;
    }
    if (nw.length < 6) {
       showToast('warning', 'Password too short', 'New password must be at least 6 characters.');
       return;
    }

    // Call out to React Native
    window.ReactNativeWebView.postMessage(JSON.stringify({
       type: 'changePassword',
       current: cur,
       new: nw
    }));
  }
  
  function resetPasswordForm() {
      document.getElementById('currentPwd').value = '';
      document.getElementById('newPwd').value = '';
      document.getElementById('confirmPwd').value = '';
  }
</script>
</body></html>`;

export default function UserProfileScreen({ navigation }: any) {
  const webviewRef = useRef<WebView>(null);

  const handleMessage = (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      switch (msg.type) {
        case 'goBack':
          navigation.goBack();
          break;
        case 'logout':
          AsyncStorage.multiRemove(['accessToken', 'userId', 'userName']).then(() => {
            navigation.replace('Login');
          }).catch(() => {
            navigation.replace('Login');
          });
          break;
        case 'changePassword':
          // Mock password change success
          webviewRef.current?.injectJavaScript(`showToast('success', 'Password Updated', 'Your password has been changed successfully.'); closePasswordModal(); true;`);
          break;
      }
    } catch (e) {
      console.log('WebView message error:', e);
    }
  };

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{
          html: USER_PROFILE_HTML(
            session.userId || 'DRV-1337',
            session.userName || 'John Doe',
            session.userName ? session.userName.toLowerCase().replace(' ', '.') + '@fleet.com' : 'driver@fleet.com',
            'USER'
          )
        }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        showsVerticalScrollIndicator={false}
        bounces={false}
        style={styles.webview}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#fff' },
  webview: { flex: 1, backgroundColor: 'transparent' },
});


