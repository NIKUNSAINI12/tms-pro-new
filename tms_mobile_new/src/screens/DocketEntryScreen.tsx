import React, { useRef, useState, useEffect, useCallback } from 'react';
import { View, StyleSheet, StatusBar, Alert } from 'react-native';
import WebView, { WebViewMessageEvent } from 'react-native-webview';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { useNetInfo } from '@react-native-community/netinfo';
import { OfflineView } from '../components/OfflineView';
import { API_BASE } from '../constants/api';
import { addLocalAlert } from '../utils/localAlerts';
import { session } from './LoginScreen';

const HTML_CONTENT = `<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=0, viewport-fit=cover" name="viewport"/>
<script src="https://cdn.tailwindcss.com?plugins=forms"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script>
  window.onerror = function(msg, url, line, col, error) {
    window.ReactNativeWebView.postMessage(JSON.stringify({
      type: 'error',
      message: 'JS Error: ' + msg + ' (Line: ' + line + ')'
    }));
    return false;
  };

  tailwind.config = {
      darkMode: "class",
      theme: {
          extend: {
              colors: {
                  "primary": "#16A085",
                  "background-light": "#f6f6f8",
                  "background-dark": "#121320",
              },
              fontFamily: {
                  "display": ["Inter", "sans-serif"]
              },
          },
      },
  }
</script>
<style>
  html, body { min-height: 100%; -webkit-text-size-adjust: 100%; }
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
<body class="bg-background-light dark:bg-slate-800 font-display text-slate-900 dark:text-slate-100 min-h-screen pb-20">

<header class="sticky top-0 z-10 bg-white dark:bg-slate-900 border-b border-primary/10 px-4 py-3 flex items-center justify-between">
  <div class="flex items-center gap-3">
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'goBack'}))" class="flex items-center justify-center size-10 rounded-lg hover:bg-primary/10 text-primary transition-colors">
      <span class="material-symbols-outlined">arrow_back</span>
    </button>
    <h1 class="text-xl font-bold tracking-tight">New Docket Entry</h1>
  </div>
  <div class="flex items-center gap-2">
    <span class="text-xs font-medium px-2 py-1 bg-primary/10 text-primary rounded-md uppercase tracking-wider font-bold">Quick Create</span>
  </div>
</header>

<main class="w-full mx-auto p-4 md:p-8">
  <form id="docketForm" onsubmit="event.preventDefault(); submitForm();" class="space-y-6">
    
    <!-- Section: Sender & Receiver Information -->
    <section class="bg-white dark:bg-slate-900 rounded-xl shadow-sm border border-primary/5 p-5">
      <div class="flex items-center gap-2 mb-4 border-b border-primary/5 pb-3">
        <span class="material-symbols-outlined text-primary">person_pin_circle</span>
        <h2 class="text-base font-bold">Party Information</h2>
      </div>
      <div class="flex flex-col gap-5">
        <label class="flex flex-col gap-1.5 relative">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Billing Party (Customer)</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">badge</span>
            <input id="customer-input" oninput="handleInput('customer', this.value)" data-id="" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="Search billing customer..." type="text"/>
          </div>
          <ul id="customer-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
        </label>
        
        <label class="flex flex-col gap-1.5 relative">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Consignor Name</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">business</span>
            <input id="consignor-input" oninput="handleInput('consignor', this.value)" data-id="" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="Search consignor..." type="text"/>
          </div>
          <ul id="consignor-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
        </label>
        
        <label class="flex flex-col gap-1.5 relative">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Consignee Name</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">local_shipping</span>
            <input id="consignee-input" oninput="handleInput('consignee', this.value)" data-id="" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="Search consignee..." type="text"/>
          </div>
          <ul id="consignee-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
        </label>
      </div>
    </section>

    <!-- Section: Route Details (From) -->
    <section class="bg-white dark:bg-slate-900 rounded-xl shadow-sm border border-primary/5 p-5 relative">
      <div class="flex items-center gap-2 mb-4 border-b border-primary/5 pb-3">
        <span class="material-symbols-outlined text-primary">trip_origin</span>
        <h2 class="text-base font-bold">Pick-up (From)</h2>
      </div>
      <div class="flex flex-col gap-5">
        <label class="flex flex-col gap-1.5 relative">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">From Address</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">home</span>
            <input id="from-address-input" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="Enter Full Address..." type="text"/>
          </div>
        </label>
        
        <div class="flex flex-col gap-5">
          <label class="flex flex-col gap-1.5 relative">
            <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">From Pincode (Optional)</span>
            <div class="relative">
              <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">pin_drop</span>
              <input id="frompincode-input" oninput="handleInput('frompincode', this.value)" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="e.g. 110001" type="number" maxlength="6"/>
            </div>
            <ul id="frompincode-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
          </label>
          <label class="flex flex-col gap-1.5 relative">
            <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">From City</span>
            <div class="relative">
              <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">location_city</span>
              <input id="fromcity-input" oninput="handleInput('fromcity', this.value)" data-id="" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700 disabled:opacity-50" placeholder="Search city..." type="text"/>
            </div>
            <ul id="fromcity-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
          </label>
        </div>
      </div>
    </section>

    <!-- Section: Route Details (To) -->
    <section class="bg-white dark:bg-slate-900 rounded-xl shadow-sm border border-primary/5 p-5 relative">
      <div class="flex items-center gap-2 mb-4 border-b border-primary/5 pb-3">
        <span class="material-symbols-outlined text-primary">pin_drop</span>
        <h2 class="text-base font-bold">Delivery (To)</h2>
      </div>
      <div class="flex flex-col gap-5">
        <label class="flex flex-col gap-1.5 relative">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">To Address</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">home</span>
            <input id="to-address-input" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="Enter Full Address..." type="text"/>
          </div>
        </label>
        
        <div class="flex flex-col gap-5">
          <label class="flex flex-col gap-1.5 relative">
            <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">To Pincode (Optional)</span>
            <div class="relative">
              <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">pin_drop</span>
              <input id="topincode-input" oninput="handleInput('topincode', this.value)" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="e.g. 400001" type="number" maxlength="6"/>
            </div>
            <ul id="topincode-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
          </label>
          <label class="flex flex-col gap-1.5 relative">
            <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">To City</span>
            <div class="relative">
              <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">location_city</span>
              <input id="tocity-input" oninput="handleInput('tocity', this.value)" data-id="" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700 disabled:opacity-50" placeholder="Search city..." type="text"/>
            </div>
            <ul id="tocity-dropdown" class="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-lg shadow-xl max-h-48 overflow-y-auto hidden"></ul>
          </label>
        </div>
      </div>
    </section>

    <!-- Section: Consignment Details -->
    <section class="bg-white dark:bg-slate-900 rounded-xl shadow-sm border border-primary/5 p-5">
      <div class="flex items-center gap-2 mb-4 border-b border-primary/5 pb-3">
        <span class="material-symbols-outlined text-primary">inventory_2</span>
        <h2 class="text-base font-bold">Consignment Specifications</h2>
      </div>

      <div class="mb-4">
        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Service Type</span>
          <select id="servicetype-input" class="form-select w-full h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700 font-medium">
            <option value="" disabled selected>Loading Service Types...</option>
          </select>
        </label>
      </div>

      <div class="grid grid-cols-2 gap-4">
        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Packages</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">box_add</span>
            <input id="packages-input" class="form-input w-full pl-9 h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="0" type="number" min="1"/>
          </div>
        </label>
        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Weight (kg)</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">weight</span>
            <input id="weight-input" class="form-input w-full pl-9 h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="0.00" type="number" step="0.01" min="0"/>
          </div>
        </label>
      </div>
      
      <div class="mt-4 flex flex-col gap-4">
        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Docket Type</span>
          <select id="dockettype-input" class="form-select w-full h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700 font-medium">
            <option value="CMP">System Generated (CMP)</option>
            <option value="MANUAL">Manual</option>
          </select>
        </label>
        
        <label id="manual-docket-group" class="hidden flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Manual Docket No</span>
          <div class="relative">
            <span class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 text-sm">tag</span>
            <input id="manualdocketno-input" autocomplete="off" class="form-input w-full pl-10 h-11 rounded-lg border-slate-200 focus:border-primary focus:ring-primary/20 bg-slate-50 dark:bg-slate-800 dark:border-slate-700" placeholder="Enter manual docket no" type="text" maxlength="30"/>
          </div>
          <p id="manual-docket-validation" class="text-xs text-slate-500"></p>
        </label>

        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Payment Basis</span>
          <select id="paybas-input" class="form-select w-full h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700 font-medium">
            <option value="1">Paid (1)</option>
            <option value="2" selected>TBB (2)</option>
            <option value="3">To Pay (3)</option>
          </select>
        </label>
        
        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Mode of Transport</span>
          <select id="transportmode-input" class="form-select w-full h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700 font-medium">
            <option value="1">Air</option>
            <option value="2" selected>Road</option>
            <option value="3">Train</option>
            <option value="4">Express</option>
          </select>
        </label>
      </div>
    </section>

    <!-- Action Buttons -->
    <div class="flex flex-col sm:flex-row items-center justify-end gap-3 pt-4">
      <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'goBack'}))" class="w-full sm:w-auto px-6 py-3.5 rounded-lg border-2 border-slate-200 font-bold text-slate-600 hover:bg-slate-50 transition-all dark:border-slate-700 dark:text-slate-300" type="button">
        Cancel
      </button>
      <button id="submitBtn" class="w-full sm:w-auto px-8 py-3.5 rounded-lg bg-primary text-white font-bold shadow-lg shadow-primary/30 hover:bg-primary/90 transition-all flex items-center justify-center gap-2" type="submit">
        <span class="material-symbols-outlined">add_box</span> Create Docket
      </button>
    </div>
  </form>
</main>

<script>
  var searchTimers = {};
  var manualDocketValidationTimer = null;
  window._manualDocketValidation = { status: 'idle', message: '' };

  // Request Service Types when the initial script loads
  setTimeout(() => {
    if(window.ReactNativeWebView){
        window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'fetchServiceTypes' }));
    }
  }, 500);

    function populateServiceTypes(data) {
      if (!Array.isArray(data)) return;
      const select = document.getElementById('servicetype-input');
      select.innerHTML = '<option value="" disabled selected>Select Service...</option>';
      data.forEach(item => {
        const val = item.CodeId;
        const label = item.CodeDescription || item.CodeDesc;
        const opt = document.createElement('option');
        opt.value = val;
        opt.textContent = label;
        select.appendChild(opt);
      });
    }

  function handlePincodeInput(type, pincode) {
    const cityInput = document.getElementById(type + 'city-input');
    if (pincode && pincode.length === 6) {
      window.ReactNativeWebView.postMessage(JSON.stringify({
        type: 'fetchCityByPincode',
        pincodeType: type,
        pincode: pincode
      }));
    } else {
      cityInput.disabled = false;
      if (pincode.length === 0) {
        cityInput.value = '';
        cityInput.dataset.cityid = '';
      }
    }
  }

  function handleInput(field, text) {
    if (searchTimers[field]) clearTimeout(searchTimers[field]);
    var inputEl = document.getElementById(field + '-input');
    
    // VISUAL DEBUG - to see if JS is alive
    inputEl.style.borderWidth = '2px';
    inputEl.style.borderColor = 'orange';

    // Clear data-id if they modify the text after selecting
    if (inputEl.dataset.selectedText && inputEl.value !== inputEl.dataset.selectedText) {
       inputEl.dataset.id = '';
       inputEl.dataset.cityid = '';
       inputEl.dataset.selectedText = '';
    }

    if (!text || text.length < 1) {
      document.getElementById(field + '-dropdown').classList.add('hidden');
      return;
    }
    
    // If typing pincode, trigger auto-fetch on 6 digits
    if ((field === 'frompincode' || field === 'topincode') && text.length === 6) {
       var type = field.replace('pincode', '');
       handlePincodeInput(type, text);
    } else if ((field === 'frompincode' || field === 'topincode') && text.length < 6) {
       var type = field.replace('pincode', '');
       document.getElementById(type + 'city-input').disabled = false;
       // Only clear city dataset id if deleting, don't proactively blast the text value
       document.getElementById(type + 'city-input').dataset.cityid = '';
       if(text.length === 0){
           document.getElementById(type + 'city-input').value = '';
       }
    }

    searchTimers[field] = setTimeout(function() {
      try {
        if (!window.ReactNativeWebView) {
          inputEl.value = 'ERR: ReactNativeWebView undefined';
          return;
        }
        window.ReactNativeWebView.postMessage(JSON.stringify({
          type: 'searchAutocomplete',
          field: field,
          text: text
        }));
        inputEl.style.borderColor = 'green';
      } catch(e) {
        inputEl.value = 'ERR: ' + e.message;
      }
    }, 400); // 400ms debounce
  }

  function setManualDocketValidationStatus(status, message) {
    const el = document.getElementById('manual-docket-validation');
    if (!el) return;
    window._manualDocketValidation = { status: status, message: message || '' };

    el.className = 'text-xs';
    if (status === 'valid') {
      el.classList.add('text-emerald-600');
      el.textContent = message || 'Manual docket number is valid.';
      return;
    }
    if (status === 'invalid') {
      el.classList.add('text-red-600');
      el.textContent = message || 'Manual docket number is invalid.';
      return;
    }
    if (status === 'checking') {
      el.classList.add('text-amber-600');
      el.textContent = message || 'Validating manual docket number...';
      return;
    }

    el.classList.add('text-slate-500');
    el.textContent = message || '';
  }

  function queueManualDocketValidation() {
    const docketTypeEl = document.getElementById('dockettype-input');
    const inputEl = document.getElementById('manualdocketno-input');
    if (!docketTypeEl || !inputEl) return;

    const isManual = docketTypeEl.value === 'MANUAL';
    const docketNo = (inputEl.value || '').trim().toUpperCase();
    inputEl.value = docketNo;

    if (!isManual) {
      setManualDocketValidationStatus('idle', '');
      return;
    }

    if (!docketNo) {
      setManualDocketValidationStatus('idle', '');
      return;
    }

    if (!/^[A-Z0-9./-]+$/.test(docketNo)) {
      setManualDocketValidationStatus('invalid', 'Manual Docket No allows only letters, numbers, dot, slash and dash');
      return;
    }

    if (manualDocketValidationTimer) clearTimeout(manualDocketValidationTimer);
    setManualDocketValidationStatus('checking', 'Validating manual docket number...');

    manualDocketValidationTimer = setTimeout(function() {
      if (!window.ReactNativeWebView) {
        setManualDocketValidationStatus('invalid', 'Validation channel is unavailable.');
        return;
      }
      window.ReactNativeWebView.postMessage(JSON.stringify({
        type: 'validateManualDocketNo',
        docketNo: docketNo
      }));
    }, 450);
  }

  window.applyManualDocketValidationResult = function(docketNo, isValid, message) {
    const inputEl = document.getElementById('manualdocketno-input');
    const docketTypeEl = document.getElementById('dockettype-input');
    if (!inputEl || !docketTypeEl || docketTypeEl.value !== 'MANUAL') return;

    const current = (inputEl.value || '').trim().toUpperCase();
    if (!current || current !== (docketNo || '').trim().toUpperCase()) return;

    if (isValid) setManualDocketValidationStatus('valid', message || 'Manual docket number is valid.');
    else setManualDocketValidationStatus('invalid', message || 'Manual docket number is invalid.');
  };

  function renderDropdown(field, results) {
    const ul = document.getElementById(field + '-dropdown');
    ul.innerHTML = '';
    if (!results || results.length === 0) {
      ul.classList.add('hidden');
      return;
    }

    results.forEach(item => {
      const li = document.createElement('li');
      li.className = "px-4 py-3 border-b border-slate-100 dark:border-slate-700 hover:bg-slate-50 dark:hover:bg-slate-700 cursor-pointer transition-colors";
      
      let mainText, subText, id, cityId;
      if (field === 'consignor' || field === 'consignee' || field === 'customer') {
        id = item.CustomerId || item.customerId;
        mainText = item.CustomerName || item.customerName;
        subText = item.CustomerCode || item.customerCode;
      } else if (field === 'fromcity' || field === 'tocity') {
        id = item.CityId || item.cityId;
        cityId = item.CityId || item.cityId;
        mainText = item.CityName || item.cityName;
        subText = 'City ID: ' + cityId;
      } else if (field === 'frompincode' || field === 'topincode') {
        id = item.PincodeId || item.pincodeId;
        cityId = item.CityId || item.cityId;
        mainText = item.Pincode || item.pincode;
        var cityName = item.CityName || item.cityName || 'Unknown';
        subText = 'City: ' + cityName;
      }

      li.innerHTML = \`<div class="font-semibold text-sm">\${mainText}</div><div class="text-xs text-slate-500">\${subText}</div>\`;
      
      li.onclick = () => {
        const inputEl = document.getElementById(field + '-input');
        inputEl.value = mainText; // Display name
        inputEl.dataset.id = id;
        inputEl.dataset.selectedText = mainText;
        if (cityId) inputEl.dataset.cityid = cityId;
        ul.classList.add('hidden');
        
        if (field === 'frompincode' || field === 'topincode') {
           const type = field.replace('pincode', '');
           handlePincodeInput(type, mainText);
        }
      };
      
      ul.appendChild(li);
    });
    
    ul.classList.remove('hidden');
  }

  // Close dropdowns on outside click
  document.addEventListener('click', (e) => {
    ['customer', 'consignor', 'consignee', 'fromcity', 'tocity', 'frompincode', 'topincode'].forEach(field => {
      const input = document.getElementById(field + '-input');
      const dropdown = document.getElementById(field + '-dropdown');
      if (input && dropdown && !input.contains(e.target) && !dropdown.contains(e.target)) {
        dropdown.classList.add('hidden');
      }
    });
  });

  function submitForm() {
    try {
      const btn = document.getElementById('submitBtn');
      if (!btn) return;
      btn.disabled = true;
      btn.innerHTML = '<span class="material-symbols-outlined animate-spin">refresh</span> Creating...';
      btn.classList.add('opacity-70');

      // Gather data
      const payload = {
        EntryBy: 1, 
        CustomerId: document.getElementById('customer-input').dataset.id || 0,
        ConsignorId: document.getElementById('consignor-input').dataset.id || 0,
        ConsignorName: document.getElementById('consignor-input').value,
        ConsignorAddress1: document.getElementById('from-address-input').value,
        ConsignorPincode: document.getElementById('frompincode-input').value,
        ConsignorCityId: document.getElementById('fromcity-input').dataset.cityid || 0,

        ConsigneeId: document.getElementById('consignee-input').dataset.id || 0,
        ConsigneeName: document.getElementById('consignee-input').value,
        ConsigneeAddress1: document.getElementById('to-address-input').value,
        ConsigneePincode: document.getElementById('topincode-input').value,
        ConsigneeCityId: document.getElementById('tocity-input').dataset.cityid || 0,

        FromLocationId: 0,
        FromCityId: document.getElementById('fromcity-input').dataset.cityid || 0,
        ToLocationId: 0,
        ToCityId: document.getElementById('tocity-input').dataset.cityid || 0,
        FromPincodeId: document.getElementById('frompincode-input').dataset.id || 0,
        ToPincodeId: document.getElementById('topincode-input').dataset.id || 0, 

        Packages: document.getElementById('packages-input').value,
        Weight: document.getElementById('weight-input').value,
        PaybasId: document.getElementById('paybas-input').value,
        TransportModeId: document.getElementById('transportmode-input').value,
        ServiceTypeId: document.getElementById('servicetype-input').value,
        DocketType: document.getElementById('dockettype-input').value,
        DocketNo: ((document.getElementById('manualdocketno-input') && document.getElementById('manualdocketno-input').value) || '').trim().toUpperCase(),
        IsConsignorWalking: document.getElementById('consignor-input').dataset.id ? "false" : "true",
        IsConsigneeWalking: document.getElementById('consignee-input').dataset.id ? "false" : "true"
      };

      // Validation
      const errors = [];
      if (!document.getElementById('customer-input').value) errors.push('Billing Customer is required');
      if (!payload.ConsignorName) errors.push('Consignor is required');
      if (!payload.ConsigneeName) errors.push('Consignee is required');
      if (!payload.ConsignorPincode) errors.push('From Pincode is required');
      if (!payload.ConsigneePincode) errors.push('To Pincode is required');
      if (!payload.ServiceTypeId) errors.push('Service Type is required');
      
      // For Cities, we still prefer IDs but will allow manual text for now to prevent blocking the user
      if (!document.getElementById('fromcity-input').value) errors.push('From City is required');
      if (!document.getElementById('tocity-input').value) errors.push('To City is required');
      
      if (!payload.Packages || payload.Packages <= 0) errors.push('Valid Packages count is required');
      if (!payload.Weight || payload.Weight <= 0) errors.push('Valid Weight is required');
      if (payload.DocketType === 'MANUAL') {
        if (!payload.DocketNo) {
          errors.push('Manual Docket No is required');
        } else if (!/^[A-Z0-9./-]+$/.test(payload.DocketNo)) {
          errors.push('Manual Docket No allows only letters, numbers, dot, slash and dash');
        } else if (window._manualDocketValidation && window._manualDocketValidation.status === 'checking') {
          errors.push('Manual Docket No validation is in progress. Please wait.');
        } else if (window._manualDocketValidation && window._manualDocketValidation.status === 'invalid') {
          errors.push(window._manualDocketValidation.message || 'Manual Docket No is invalid');
        }
      } else {
        payload.DocketNo = '';
      }

      if (errors.length > 0) {
        window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'error', message: errors.join('<br>') }));
        resetBtn();
        return;
      }

      // Send payload to React Native
      window.ReactNativeWebView.postMessage(JSON.stringify({
        type: 'submitData',
        payload: payload
      }));
    } catch (err) {
      window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'error', message: 'JS Submit Error: ' + err.message }));
      resetBtn();
    }
  }

  function resetBtn() {
    const btn = document.getElementById('submitBtn');
    btn.disabled = false;
    btn.innerHTML = '<span class="material-symbols-outlined">add_box</span> Create Docket';
    btn.classList.remove('opacity-70');
  }

  function syncDocketTypeUI() {
    const docketTypeEl = document.getElementById('dockettype-input');
    const manualGroupEl = document.getElementById('manual-docket-group');
    const manualInputEl = document.getElementById('manualdocketno-input');
    if (!docketTypeEl || !manualGroupEl) return;

    const isManual = docketTypeEl.value === 'MANUAL';
    manualGroupEl.classList.toggle('hidden', !isManual);
    if (manualInputEl) {
      manualInputEl.required = isManual;
      if (!isManual) {
        manualInputEl.value = '';
        setManualDocketValidationStatus('idle', '');
      }
    }
  }

  document.addEventListener('DOMContentLoaded', function() {
    const docketTypeEl = document.getElementById('dockettype-input');
    const manualInputEl = document.getElementById('manualdocketno-input');
    if (docketTypeEl) {
      docketTypeEl.addEventListener('change', syncDocketTypeUI);
    }
    if (manualInputEl) {
      manualInputEl.addEventListener('input', queueManualDocketValidation);
    }
    syncDocketTypeUI();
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
</script></body>
</html>`;

export default function DocketEntryScreen({ navigation }: any) {
  const { isConnected } = useNetInfo();
  const webviewRef = useRef<WebView>(null);
  const [accessToken, setAccessToken] = useState<string>('');

  const onRetry = useCallback(() => {
    fetchServiceTypes();
  }, []);

  useEffect(() => {
    const loadToken = async () => {
      const token = await AsyncStorage.getItem('accessToken');
      if (token) setAccessToken(token);
    };
    loadToken();
  }, []);

  if (isConnected === false) {
    return <OfflineView onRetry={onRetry} />;
  }

  const handleMessage = async (event: WebViewMessageEvent) => {
    try {
      const data = JSON.parse(event.nativeEvent.data);
      // TEMPORARY DEBUG LOG
      console.log('WebView Message Received:', data);

      if (data.type === 'goBack') {
        navigation.goBack();
      } else if (data.type === 'error') {
        webviewRef.current?.injectJavaScript(`showToast('warning','Validation Error', ${JSON.stringify(data.message || '')}); true;`);
      } else if (data.type === 'searchAutocomplete') {
        await fetchAutocompleteData(data.field, data.text);
      } else if (data.type === 'fetchCityByPincode') {
        await fetchCityByPincode(data.pincodeType, data.pincode);
      } else if (data.type === 'fetchServiceTypes') {
        await fetchServiceTypes();
      } else if (data.type === 'validateManualDocketNo') {
        await validateManualDocketNo(data.docketNo);
      } else if (data.type === 'submitData') {
        await createQuickDocket(data.payload);
      }
    } catch (e) {
      console.warn('Error parsing webview message', e);
    }
  };

  const fetchServiceTypes = async () => {
    try {
      const token = session.accessToken || await AsyncStorage.getItem('accessToken');
      if (!token) return;
      const response = await fetch(`${API_BASE}/services`, {
        headers: { 'Authorization': `Bearer ${token}` }
      });
      if (response.ok) {
        const json = await response.json();
        const isSuccess = json.isSuccess ?? json.IsSuccess;
        const data = json.data ?? json.Data;
        if (isSuccess && data) {
          webviewRef.current?.injectJavaScript(`
            try {
              if (typeof populateServiceTypes === 'function') {
                populateServiceTypes(${JSON.stringify(data)});
              }
            } catch (e) {
              console.error(e);
            }
            true;
          `);
        }
      }
    } catch (e) {
      console.warn('Failed to fetch service types', e);
    }
  };

  const fetchAutocompleteData = async (field: string, text: string) => {
    let endpoint = '';
    if (field === 'consignor' || field === 'consignee' || field === 'customer') {
      endpoint = '/customers/search';
    } else if (field === 'fromcity' || field === 'tocity') {
      endpoint = '/cities/search';
    } else if (field === 'frompincode' || field === 'topincode') {
      endpoint = '/pincodes/search';
    }

    if (!endpoint) return;

    try {
      const response = await fetch(`${API_BASE}${endpoint}?q=${encodeURIComponent(text)}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken || ''}` }
      });
      if (!response.ok) {
        throw new Error(`HTTP ${response.status}: ${response.statusText}`);
      }
      const json = await response.json();
      console.log('Autocomp JSON: ' + JSON.stringify(json)); // DEBUG
      const isSuccess = json.isSuccess ?? json.IsSuccess;
      const data = json.data ?? json.Data;

      if (isSuccess && data) {
        webviewRef.current?.injectJavaScript(`
          try {
        if (typeof renderDropdown === 'function') {
          renderDropdown('${field}', ${JSON.stringify(data)});
        }
      } catch (e) {
        window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'error', message: 'Eval err: ' + e.message }));
      }
      true;
      `);
      } else {
        webviewRef.current?.injectJavaScript(`showToast('warning', 'Search Error', 'No data found.'); true; `);
      }
    } catch (e: any) {
      webviewRef.current?.injectJavaScript(`showToast('error', 'Network Error', 'Could not reach server.'); true; `);
    }
  };

  const fetchCityByPincode = async (type: string, pincode: string) => {
    try {
      const response = await fetch(`${API_BASE}/cities/by-pincode/${encodeURIComponent(pincode)}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken || ''}` }
      });
      const json = await response.json();
      const isSuccess = json.isSuccess ?? json.IsSuccess;
      const data = json.data ?? json.Data;

      if (isSuccess && data) {
        const cityId = data.cityId || data.CityId;
        const cityName = data.cityName || data.CityName;
        webviewRef.current?.injectJavaScript(`
      try {
        const input = document.getElementById('${type}city-input');
        if (input) {
          input.value = '${cityName}';
          input.dataset.cityid = '${cityId}';
          input.disabled = true; // Lock it since pincode is provided
        }
      } catch (e) { }
      true;
      `);
      } else {
        webviewRef.current?.injectJavaScript(`
      try {
        const input = document.getElementById('${type}city-input');
        if (input) {
          input.disabled = false;
          input.value = '';
          input.dataset.cityid = '';
        }
      } catch (e) { }
      showToast('warning', 'Pincode Not Found', 'City not found for this pincode. Please enter manually.');
      true;
      `);
      }
    } catch (e) {
      webviewRef.current?.injectJavaScript(`showToast('error', 'Network Error', 'Could not fetch City.'); true; `);
    }
  };

  const validateManualDocketNo = async (docketNoRaw: string) => {
    const docketNo = (docketNoRaw || '').trim().toUpperCase();
    if (!docketNo) {
      return;
    }

    const escapeForJs = (v: any) =>
      String(v ?? '')
        .replace(/\\/g, '\\\\')
        .replace(/'/g, "\\'")
        .replace(/\r?\n/g, ' ');

    try {
      const response = await fetch(`${API_BASE}/dockets/validate-manual-no?docketNo=${encodeURIComponent(docketNo)}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken || ''}` }
      });

      const raw = await response.text();
      let result: any = null;
      try { result = JSON.parse(raw); } catch { result = null; }

      const isSuccess = Boolean(result?.isSuccess ?? result?.IsSuccess);
      const message =
        result?.message ||
        result?.Message ||
        (response.ok ? 'Manual docket number is valid.' : 'Manual docket number is invalid.');

      const safeNo = escapeForJs(docketNo);
      const safeMessage = escapeForJs(message);
      webviewRef.current?.injectJavaScript(`
        try {
          if (typeof window.applyManualDocketValidationResult === 'function') {
            window.applyManualDocketValidationResult('${safeNo}', ${isSuccess ? 'true' : 'false'}, '${safeMessage}');
          }
        } catch (e) {}
        true;
      `);
    } catch {
      const safeNo = escapeForJs(docketNo);
      webviewRef.current?.injectJavaScript(`
        try {
          if (typeof window.applyManualDocketValidationResult === 'function') {
            window.applyManualDocketValidationResult('${safeNo}', false, 'Unable to validate manual docket number right now.');
          }
        } catch (e) {}
        true;
      `);
    }
  };

  const createQuickDocket = async (payloadRaw: any) => {
    const escapeForJs = (v: any) =>
      String(v ?? '')
        .replace(/\\/g, '\\\\')
        .replace(/'/g, "\\'")
        .replace(/\r?\n/g, ' ');

    const showToastAndReset = (type: 'success' | 'error' | 'warning' | 'info', title: string, message: string) => {
      const safeType = escapeForJs(type);
      const safeTitle = escapeForJs(title);
      const safeMessage = escapeForJs(message);
      webviewRef.current?.injectJavaScript(`
        (function(){
          try {
            if (typeof showToast === 'function') {
              showToast('${safeType}', '${safeTitle}', '${safeMessage}');
            }
          } catch (e) {}
          try {
            if (typeof resetBtn === 'function') {
              resetBtn();
            } else {
              var btn = document.getElementById('submitBtn');
              if (btn) {
                btn.disabled = false;
                btn.innerHTML = '<span class="material-symbols-outlined">add_box</span> Create Docket';
                btn.classList.remove('opacity-70');
              }
            }
          } catch (e) {}
        })();
        true;
      `);
    };
    const notifyFailure = (title: string, message: string) => {
      showToastAndReset('error', title, message);
      Alert.alert(title, message);
    };

    try {
      const extractBackendMessage = (resultObj: any, rawText: string, status: number) => {
        const fromErrorsObject = (() => {
          const errs = resultObj?.errors || resultObj?.Errors;
          if (!errs || typeof errs !== 'object') return '';
          const parts: string[] = [];
          Object.keys(errs).forEach((k) => {
            const v = errs[k];
            if (Array.isArray(v)) parts.push(...v.map(String));
            else if (v != null) parts.push(String(v));
          });
          return parts.join(', ');
        })();

        const message =
          resultObj?.message ||
          resultObj?.Message ||
          resultObj?.error ||
          resultObj?.Error ||
          resultObj?.errorMessage ||
          resultObj?.ErrorMessage ||
          resultObj?.detail ||
          resultObj?.Detail ||
          fromErrorsObject ||
          '';

        if (message) return String(message);
        if (rawText && rawText.trim()) return rawText.trim();
        return `Request failed with status ${status}`;
      };

      const finalPayload = {
        CustomerId: parseInt(payloadRaw.CustomerId) || 0,
        ConsigneeId: parseInt(payloadRaw.ConsigneeId) || 0,
        ConsignorId: parseInt(payloadRaw.ConsignorId) || 0,

        ConsignorName: payloadRaw.ConsignorName,
        ConsignorAddress1: payloadRaw.ConsignorAddress1 || "",
        ConsignorPincode: payloadRaw.ConsignorPincode || "",
        ConsignorCityId: parseInt(payloadRaw.ConsignorCityId) || 0,

        ConsigneeName: payloadRaw.ConsigneeName,
        ConsigneeAddress1: payloadRaw.ConsigneeAddress1 || "",
        ConsigneePincode: payloadRaw.ConsigneePincode || "",
        ConsigneeCityId: parseInt(payloadRaw.ConsigneeCityId) || 0,

        FromLocationId: 0,
        ToLocationId: 0,
        FromCityId: parseInt(payloadRaw.FromCityId) || 0,
        ToCityId: parseInt(payloadRaw.ToCityId) || 0,
        ToPincodeId: parseInt(payloadRaw.ToPincodeId) || 0,
        FromPincodeId: parseInt(payloadRaw.FromPincodeId) || 0,

        PaybasId: parseInt(payloadRaw.PaybasId) || 0,
        TransportModeId: parseInt(payloadRaw.TransportModeId) || 0,
        ServiceTypeId: parseInt(payloadRaw.ServiceTypeId) || 0,
        NoofPkt: parseInt(payloadRaw.Packages) || 0,
        ActualWeight: parseFloat(payloadRaw.Weight) || 0,
        EntryBy: payloadRaw.EntryBy,
        DocketType: payloadRaw.DocketType,
        DocketNo: (payloadRaw.DocketNo || '').trim(),
        IsConsignorWalking: payloadRaw.IsConsignorWalking === 'true',
        IsConsigneeWalking: payloadRaw.IsConsigneeWalking === 'true',
      };

      if (finalPayload.DocketType === 'MANUAL' && !finalPayload.DocketNo) {
        notifyFailure('Validation Error', 'Manual Docket No is required.');
        return;
      }

      const controller = new AbortController();
      const timeoutId = setTimeout(() => controller.abort(), 15000);

      const response = await fetch(`${API_BASE}/dockets/quick-create`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${session.accessToken || ''}`
        },
        body: JSON.stringify(finalPayload),
        signal: controller.signal
      });
      clearTimeout(timeoutId);

      console.log('--- QUICK CREATE FETCH --- Status:', response.status);

      if (response.status === 401) {
        notifyFailure('Session Expired', 'Please login again.');
        return;
      }

      const textResult = await response.text();
      console.log('Raw Payload Response:', textResult);

      let result: any = null;
      try {
        result = JSON.parse(textResult);
      } catch {
        result = null;
      }

      // Handle middleware returning 200 with 401 in body
      if ((result?.StatusCode === 401 || result?.statusCode === 401)) {
        notifyFailure('Session Expired', 'Please login again.');
        return;
      }

      const isSuccess = Boolean(result?.isSuccess ?? result?.IsSuccess);
      const serverMessage = extractBackendMessage(result, textResult, response.status);

      if (!response.ok || !isSuccess) {
        notifyFailure('Creation Failed', serverMessage);
        return;
      }

      if (isSuccess) {
        showToastAndReset('success', 'Docket Created \u2713', serverMessage);
        
        // --- NEW: DIRECT NAVIGATION TO BARCODE PRINTING ---
        const newDocketNo = result.data?.DocumentNo || result.Data?.DocumentNo || result.data?.documentNo || result.Data?.documentNo || '';
        
        if (newDocketNo) {
          // Add to local cache for immediate dashboard visibility
          addLocalAlert({
            DocketNo: newDocketNo,
            StatusDesc: 'Booked',
            AlertTime: new Date().toISOString(),
            Location: '-',
            Remark: 'Docket Created (Local)',
            IsDelivered: 0,
            StatusId: 1
          });
          navigation.replace('DocketBarcodesScreen', { docketNo: newDocketNo });
        } else {
          Alert.alert('Success', `Docket created successfully.`, [{ text: 'OK', onPress: () => navigation.goBack() }]);
        }
      }
    } catch (ex: any) {
      console.error('--- QUICK CREATE CRASH ---', ex);
      const crashMsg = ex?.message || 'Cannot reach server.';
      notifyFailure('Network Error', crashMsg);
    }
  };

  return (
    <View style={[styles.container, { paddingTop: StatusBar.currentHeight || 0 }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
      <WebView
        ref={webviewRef}
        originWhitelist={['*']}
        source={{ html: HTML_CONTENT }}
        onMessage={handleMessage}
        javaScriptEnabled={true}
        domStorageEnabled={true}
        showsVerticalScrollIndicator={false}
        bounces={false}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#fff',
  },
});

