import React, { useRef, useState } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView from 'react-native-webview';
import { saveConfig } from '../utils/apiConfig';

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
`;

const SETUP_HTML = `<!DOCTYPE html>
<html class="light" lang="en"><head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, user-scalable=no" name="viewport"/>
<title>TMS Pro - Setup</title>
${SHARED_HEAD}
<style>
  .tms-input {
    width: 100%;
    border-radius: 0.75rem;
    border: 1px solid #d1d5db;
    background: #fff;
    height: 3.5rem;
    padding: 0 1rem;
    font-size: 1rem;
    transition: all 0.2s;
  }
  .tms-input:focus {
    outline: none;
    border-color: #16A085;
    box-shadow: 0 0 0 4px rgba(22, 160, 133, 0.1);
  }
</style>
</head>
<body class="bg-background-light font-display antialiased">
<div class="relative flex min-h-screen w-full flex-col bg-background-light">
  <!-- Hero Section -->
  <div class="w-full bg-primary min-h-[220px] flex flex-col justify-end p-6 shadow-lg relative overflow-hidden"
    style='background-image: url("https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&q=80&w=1000"); background-size: cover; background-position: center;'>
    <div class="absolute inset-0 bg-gradient-to-t from-black/60 to-transparent"></div>
    <div class="relative z-10">
      <h1 class="text-white text-3xl font-bold">TMS Pro</h1>
      <p class="text-white/80 text-sm mt-1">App Configuration & Setup</p>
    </div>
  </div>

  <!-- Setup Form -->
  <div class="flex-1 px-6 pt-8 pb-10 max-w-[480px] mx-auto w-full">
    <div class="mb-8">
      <h2 class="text-slate-900 text-2xl font-bold">Welcome</h2>
      <p class="text-slate-500 mt-1">Configure your API domain to get started</p>
    </div>

    <div class="space-y-5">
      <div>
        <label class="text-slate-700 text-sm font-semibold block mb-2">API Domain</label>
        <input id="domain" class="tms-input" placeholder="testapi.empowerlogics.com" type="text" />
      </div>
      
      <div>
        <label class="text-slate-700 text-sm font-semibold block mb-2">Company Code</label>
        <input id="companyCode" class="tms-input" placeholder="e.g. C001" type="text" />
      </div>

      <div>
        <label class="text-slate-700 text-sm font-semibold block mb-2">Username</label>
        <input id="username" class="tms-input" placeholder="Enter your username" type="text" />
      </div>

      <div>
        <label class="text-slate-700 text-sm font-semibold block mb-2">Password</label>
        <input id="password" class="tms-input" placeholder="Enter password" type="password" />
      </div>

      <div class="pt-4">
        <button onclick="doSetup()" id="setupBtn" class="w-full bg-primary hover:bg-primary/90 text-white font-bold py-4 rounded-xl shadow-md transition-all active:scale-[0.98] text-lg flex items-center justify-center gap-2">
          <span class="material-symbols-outlined">settings_suggest</span>
          Verify & Configure
        </button>
      </div>
    </div>

    <div class="mt-10 text-center">
      <p class="text-slate-400 text-xs uppercase tracking-widest font-bold">Powered by Empower Logics</p>
    </div>
  </div>
</div>

<script>
  function doSetup() {
    const d = document.getElementById('domain').value.trim();
    const c = document.getElementById('companyCode').value.trim();
    const u = document.getElementById('username').value.trim();
    const p = document.getElementById('password').value;
    
    if (!d || !c || !u || !p) {
      alert('Please fill in all fields.');
      return;
    }

    const btn = document.getElementById('setupBtn');
    btn.disabled = true;
    btn.innerHTML = '<span class="material-symbols-outlined animate-spin">sync</span> Validating...';
    
    window.ReactNativeWebView.postMessage(JSON.stringify({
      type: 'setup', 
      domain: d, 
      companyCode: c,
      username: u, 
      password: p
    }));
  }

  window.onSetupError = function(msg) {
    const btn = document.getElementById('setupBtn');
    btn.disabled = false;
    btn.innerHTML = '<span class="material-symbols-outlined">settings_suggest</span> Verify & Configure';
    alert(msg);
  };
</script>
</body></html>`;

/**
 * SETUP SCREEN
 * Purpose: Allows the user to configure the API Domain and Company Name on first installation.
 * Logic: Validates the domain by testing a Login call. If successful, saves the config 
 * and redirects to the main Login screen.
 */
export default function SetupScreen({ navigation }: any) {
  const webviewRef = useRef<WebView>(null);
  const [domain, setDomain] = useState('');
  const [username, setUsername] = useState('');

  const handleMessage = async (event: any) => {
    try {
      const msg = JSON.parse(event.nativeEvent.data);
      if (msg.type === 'setup') {
        const cleanDomain = msg.domain.replace(/^https?:\/\//, '').replace(/\/$/, '');
        const protocol = (cleanDomain.includes('localhost') || 
                          cleanDomain.includes('192.168.') || 
                          cleanDomain.includes('10.') || 
                          cleanDomain.includes('172.') || 
                          cleanDomain.match(/:\d+$/)) ? 'http' : 'https';
        const testUrl = `${protocol}://${cleanDomain}/api/v1/User/Login`;

        try {
          const response = await fetch(testUrl, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ 
              UserName: msg.username, 
              Password: msg.password,
              CompanyCode: msg.companyCode
            }),
          });

          const json = await response.json();
          if (json.IsSuccess === true || json.isSuccess === true) {
            const data = json.Data ?? json.data ?? {};
            // Extract company name from response if available (matching backend DefaultCompanyName)
            const companyName = data.DefaultCompanyName ?? data.CompanyName ?? data.defaultCompanyName ?? data.companyName ?? '';
            
            await saveConfig(cleanDomain, companyName);
            navigation.replace('Login', { successMessage: 'Authentication successful! Please log in.' });
          } else {
            webviewRef.current?.injectJavaScript(`window.onSetupError('${json.Message || json.message || 'Invalid credentials or domain.'}')`);
          }
        } catch (error) {
          webviewRef.current?.injectJavaScript(`window.onSetupError('Could not reach the server. Please check the domain.')`);
        }
      }
    } catch (e) {
      console.log('WebView message error:', e);
    }
  };

  return (
    <View style={styles.container}>
      <StatusBar barStyle="light-content" translucent backgroundColor="transparent" />
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: SETUP_HTML }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        style={styles.webview}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#121320' },
  webview: { flex: 1 },
});
