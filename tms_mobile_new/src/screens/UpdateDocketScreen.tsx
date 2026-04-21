import React, { useRef, useState, useEffect } from 'react';
import { View, StyleSheet, StatusBar } from 'react-native';
import WebView, { WebViewMessageEvent } from 'react-native-webview';

import { API_BASE } from '../constants/api';
import { session } from './LoginScreen';
import AsyncStorage from '@react-native-async-storage/async-storage';
import AppFooter from '../components/AppFooter';

const HTML_CONTENT = `<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8"/>
<meta content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=0" name="viewport"/>
<script src="https://cdn.tailwindcss.com?plugins=forms"></script>
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet"/>
<link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
<script>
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
  @keyframes tmsBar{from{transform:scaleX(1);}to{transform:scaleX(0);}}
  .locked-overlay { position:absolute; top:0;left:0;right:0;bottom:0; background:rgba(255,255,255,0.6); z-index:40; cursor:not-allowed; display:flex; align-items:center; justify-content:center; backdrop-filter: blur(1px); border-radius:12px; }
  .dark .locked-overlay { background:rgba(15,23,42,0.6); }
</style>
</head>
<body class="bg-background-light dark:bg-slate-800 font-display text-slate-900 dark:text-slate-100 min-h-screen pb-20">

<header class="sticky top-0 z-50 bg-white dark:bg-slate-900 border-b border-primary/10 px-4 py-3 flex items-center justify-between">
  <div class="flex items-center gap-3">
    <button onclick="window.ReactNativeWebView.postMessage(JSON.stringify({type:'goBack'}))" class="flex items-center justify-center size-10 rounded-lg hover:bg-primary/10 text-primary transition-colors">
      <span class="material-symbols-outlined">arrow_back</span>
    </button>
    <h1 class="text-xl font-bold tracking-tight">Update <span id="docket-title-span"></span></h1>
  </div>
  <div class="flex items-center gap-2">
    <span class="text-xs font-medium px-2 py-1 bg-amber-100 text-amber-700 rounded-md uppercase tracking-wider font-bold">Edit Mode</span>
  </div>
</header>

<main class="w-full mx-auto p-4 md:p-8 relative">
  <div id="loader" class="absolute inset-0 z-50 bg-white dark:bg-slate-800 flex items-center justify-center">
    <span class="material-symbols-outlined animate-spin text-primary text-4xl">sync</span>
  </div>

  <div id="locked-msg" class="hidden absolute inset-0 z-40 locked-overlay">
    <div class="bg-white dark:bg-slate-900 p-6 rounded-2xl shadow-2xl flex flex-col items-center text-center max-w-[80%] border border-rose-100 dark:border-rose-900/30">
        <span class="material-symbols-outlined text-rose-500 text-5xl mb-3">lock</span>
        <h3 class="text-lg font-bold text-slate-900 dark:text-white mb-1">Docket is Delivered</h3>
        <p class="text-sm text-slate-500 dark:text-slate-400">You cannot edit a docket that has already been marked as strictly delivered.</p>
    </div>
  </div>

  <form id="docketForm" onsubmit="event.preventDefault(); submitForm();" class="space-y-6">
    
    <!-- Section: Sender & Receiver Information -->
    <section class="bg-white dark:bg-slate-900 rounded-xl shadow-sm border border-primary/5 p-5 relative">
      <div class="flex items-center gap-2 mb-4 border-b border-primary/5 pb-3">
        <span class="material-symbols-outlined text-primary">person_pin_circle</span>
        <h2 class="text-base font-bold">Party Information</h2>
      </div>
      <div class="flex flex-col gap-5">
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
    <section class="bg-white dark:bg-slate-900 rounded-xl shadow-sm border border-primary/5 p-5 relative">
      <div class="flex items-center gap-2 mb-4 border-b border-primary/5 pb-3">
        <span class="material-symbols-outlined text-primary">inventory_2</span>
        <h2 class="text-base font-bold">Consignment Specifications</h2>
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
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Payment Basis</span>
          <select id="paybas-input" class="form-select w-full h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700 font-medium">
            <option value="1">Paid (1)</option>
            <option value="2">TBB (2)</option>
            <option value="3">To Pay (3)</option>
          </select>
        </label>
        
        <label class="flex flex-col gap-1.5">
          <span class="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">Mode of Transport</span>
          <select id="transportmode-input" class="form-select w-full h-11 rounded-lg border-slate-200 focus:border-primary bg-slate-50 dark:bg-slate-800 dark:border-slate-700 font-medium">
            <option value="1">Air</option>
            <option value="2">Road</option>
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
        <span class="material-symbols-outlined">save</span> Update Docket
      </button>
    </div>
  </form>
</main>

<script>
  window.DOCKET_NO = '';

  window.prefillForm = function(docketNo, data) {
    document.getElementById('loader').style.display = 'none';
    window.DOCKET_NO = docketNo;
    document.getElementById('docket-title-span').innerText = docketNo;

    // Check if locked (StatusId = 6 / Delivered)
    if (data.StatusId === 6 || data.statusId === 6 || (data.DocketStatus || '').toLowerCase().includes('delivered')) {
       document.getElementById('locked-msg').classList.remove('hidden');
       document.getElementById('submitBtn').disabled = true;
       // We can just leave prefill and let the overlay mask it
    }

    // Prefill fields
    var setField = function(id, val, text, cityid) {
       var el = document.getElementById(id + '-input');
       if (!el) return;
       if (val !== undefined) el.value = val;
       if (text !== undefined) {
         el.dataset.selectedText = el.value;
       }
       if (data[id+'Id'] !== undefined) el.dataset.id = data[id+'Id'];
       if (cityid !== undefined) el.dataset.cityid = cityid;
    }

    // The API might return PascalCase or camelCase depending on JSON serializer
    setField('consignor', data.ConsignorName || data.consignorName, true);
    document.getElementById('consignor-input').dataset.id = data.ConsignorId || data.consignorId || 0;

    setField('consignee', data.ConsigneeName || data.consigneeName, true);
    document.getElementById('consignee-input').dataset.id = data.ConsigneeId || data.consigneeId || 0;

    setField('from-address', data.ConsignorAddress1 || data.consignorAddress1, false);
    setField('frompincode', data.ConsignorPincode || data.consignorPincode, false);
    setField('fromcity', data.ConsignorCityName || data.consignorCityName, true, data.ConsignorCityId || data.consignorCityId);
    if(data.ConsignorPincode || data.consignorPincode) document.getElementById('fromcity-input').disabled = true;

    setField('to-address', data.ConsigneeAddress1 || data.consigneeAddress1, false);
    setField('topincode', data.ConsigneePincode || data.consigneePincode, false);
    setField('tocity', data.ConsigneeCityName || data.consigneeCityName, true, data.ConsigneeCityId || data.consigneeCityId);
    if(data.ConsigneePincode || data.consigneePincode) document.getElementById('tocity-input').disabled = true;

    var packages = data.TotalPackages || data.Packages || data.totalPackages || data.packages || data.NoOfPkt || 0;
    document.getElementById('packages-input').value = packages;

    var weight = data.TotalChargedWeight || data.TotalActualWeight || data.ActualWeight || data.totalChargedWeight || data.ActualWeight || 0;
    document.getElementById('weight-input').value = weight;

    if (data.PaybasId || data.paybasId) {
       document.getElementById('paybas-input').value = data.PaybasId || data.paybasId;
    }
    if (data.TransportModeId || data.transportModeId) {
       document.getElementById('transportmode-input').value = data.TransportModeId || data.transportModeId;
    }
  };

  var searchTimers = {};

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
       // Only clear city dataset id if deleting, don't proactively blast the autocomplete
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
      if (field === 'consignor' || field === 'consignee') {
        id = item.customerId;
        mainText = item.customerName;
        subText = item.customerCode;
      } else if (field === 'fromcity' || field === 'tocity') {
        id = item.CityId || item.cityId;
        cityId = item.CityId || item.cityId;
        mainText = item.CityName || item.cityName;
        subText = 'City ID: ' + cityId;
      } else if (field === 'frompincode' || field === 'topincode') {
        id = item.pincodeId;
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
    ['consignor', 'consignee', 'fromcity', 'tocity', 'frompincode', 'topincode'].forEach(field => {
      const input = document.getElementById(field + '-input');
      const dropdown = document.getElementById(field + '-dropdown');
      if (input && dropdown && !input.contains(e.target) && !dropdown.contains(e.target)) {
        dropdown.classList.add('hidden');
      }
    });
  });

  function submitForm() {
    const btn = document.getElementById('submitBtn');
    btn.disabled = true;
    btn.innerHTML = '<span class="material-symbols-outlined animate-spin">refresh</span> Updating...';
    btn.classList.add('opacity-70');

    // Gather data
    const payload = {
      DocketNo: window.DOCKET_NO,
      UpdatedBy: 0, 
      ConsignorId: document.getElementById('consignor-input').dataset.id,
      ConsignorName: document.getElementById('consignor-input').value,
      ConsignorAddress1: document.getElementById('from-address-input').value,
      ConsignorPincode: document.getElementById('frompincode-input').value,
      ConsignorCityId: document.getElementById('fromcity-input').dataset.cityid || 0,
      
      ConsigneeId: document.getElementById('consignee-input').dataset.id,
      ConsigneeName: document.getElementById('consignee-input').value,
      ConsigneeAddress1: document.getElementById('to-address-input').value,
      ConsigneePincode: document.getElementById('topincode-input').value,
      ConsigneeCityId: document.getElementById('tocity-input').dataset.cityid || 0,
      
      FromLocationId: 0,
      ToLocationId: 0,
      FromCityId: document.getElementById('fromcity-input').dataset.cityid || 0,
      ToCityId: document.getElementById('tocity-input').dataset.cityid || 0,
      ToPincodeId: 0, // Fallback since API still has it in the legacy model although not used as heavily

      NoofPkt: document.getElementById('packages-input').value,
      ActualWeight: document.getElementById('weight-input').value,
      PaybasId: document.getElementById('paybas-input').value,
      TransportModeId: document.getElementById('transportmode-input').value
    };

    // Send payload to React Native
    window.ReactNativeWebView.postMessage(JSON.stringify({
      type: 'submitData',
      payload: payload
    }));
  }

  function resetBtn() {
    const btn = document.getElementById('submitBtn');
    btn.disabled = false;
    btn.innerHTML = '<span class="material-symbols-outlined">save</span> Update Docket';
    btn.classList.remove('opacity-70');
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
    el.innerHTML='<span class="material-symbols-outlined tms-toast-icon">'+(ICONS[type]||'info')+'</span><div style="flex:1;min-width:0"><p class="tms-toast-title">'+title+'</p>'+(message?'<p class="tms-toast-msg">'+message+'</p>':'')+'</div><span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\\'\.tms-toast\\').remove()">close</span><div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';
    ec().appendChild(el);
    requestAnimationFrame(function(){requestAnimationFrame(function(){el.classList.add('tms-show');});});
    setTimeout(function(){el.classList.remove('tms-show');el.classList.add('tms-hide');setTimeout(function(){if(el.parentNode)el.parentNode.removeChild(el);},380);},duration);
  };
})();
</script></body>
</html>`;

export default function UpdateDocketScreen({ route, navigation }: any) {
  const { docketNo } = route.params || {};
  const webviewRef = useRef<WebView>(null);

  // Load the docket data on mount
  useEffect(() => {
    if (!docketNo) {
      setTimeout(() => navigation.goBack(), 1000);
      return;
    }

    // First fetch the docket details via GetDocketDetailsByNo
    const loadData = async () => {
      try {
        const res = await fetch(`${API_BASE}/dockets/search/${encodeURIComponent(docketNo)}`, {
          headers: { 'Authorization': `Bearer ${session.accessToken || ''}` }
        });
        const json = await res.json();

        let targetData = json?.Data || json?.data || {};

        // Also fetch the summary to get exact StatusId in case the detail endpoint doesn't return it
        const resStat = await fetch(`${API_BASE}/docket-status/${encodeURIComponent(docketNo)}`, {
          headers: { 'Authorization': `Bearer ${session.accessToken || ''}` }
        });
        const statJson = await resStat.json();
        const statSummary = statJson?.Data?.Summary || statJson?.data?.summary || {};

        targetData = { ...targetData, ...statSummary };

        webviewRef.current?.injectJavaScript(`
          if(window.prefillForm) {
            window.prefillForm('${docketNo}', ${JSON.stringify(targetData)});
          }
          true;
        `);
      } catch (e) {
        console.error(e);
        webviewRef.current?.injectJavaScript(`showToast('error','Load Error','Could not fetch docket details.'); true;`);
      }
    };

    // Delay slightly to ensure webview is loaded
    setTimeout(loadData, 500);
  }, [docketNo]);


  const handleMessage = async (event: WebViewMessageEvent) => {
    try {
      const data = JSON.parse(event.nativeEvent.data);

      if (data.type === 'goBack') {
        if (data.reload) {
          navigation.replace('TrackDocketDetail', { docketNo });
        } else {
          navigation.goBack();
        }
      } else if (data.type === 'error') {
        webviewRef.current?.injectJavaScript(`showToast('warning','Validation Error','${(data.message || '').replace(/'/g, "\\'")}'); true;`);
      } else if (data.type === 'searchAutocomplete') {
        await fetchAutocompleteData(data.field, data.text);
      } else if (data.type === 'fetchCityByPincode') {
        await fetchCityByPincode(data.pincodeType, data.pincode);
      } else if (data.type === 'submitData') {
        await updateDocket(data.payload);
      }
    } catch (e) {
      console.warn('Error parsing webview message', e);
    }
  };

  const fetchAutocompleteData = async (field: string, text: string) => {
    let endpoint = '';
    if (field === 'consignor' || field === 'consignee') {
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
      if (json.isSuccess && json.data) {
        // Send data safely via javascript injection by stringifying TWICE
        const safeData = JSON.stringify(JSON.stringify(json.data));
        webviewRef.current?.injectJavaScript(`
          try {
            if (typeof renderDropdown === 'function') {
              renderDropdown('${field}', JSON.parse(${safeData}));
            }
          } catch(e) {
            window.ReactNativeWebView.postMessage(JSON.stringify({type:'error', message:'Eval err: '+e.message}));
          }
          true;
        `);
      } else {
        webviewRef.current?.injectJavaScript(`showToast('warning','Search Error','No data found.'); true;`);
      }
    } catch (e: any) {
      webviewRef.current?.injectJavaScript(`showToast('error','Network Error','Could not reach server.'); true;`);
    }
  };

  const fetchCityByPincode = async (type: string, pincode: string) => {
    try {
      const token = await AsyncStorage.getItem('accessToken');
      const response = await fetch(`${API_BASE}/cities/by-pincode/${encodeURIComponent(pincode)}`, {
        headers: { 'Authorization': `Bearer ${token || ''}` }
      });
      const json = await response.json();
      if (json.isSuccess && json.data) {
        const cityId = json.data.cityId || json.data.CityId;
        const cityName = json.data.cityName || json.data.CityName;
        webviewRef.current?.injectJavaScript(`
          try {
            const input = document.getElementById('${type}city-input');
            if (input) {
              input.value = '${cityName}';
              input.dataset.cityid = '${cityId}';
              input.disabled = true; // Lock it since pincode is provided
            }
          } catch(e) {}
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
          } catch(e) {}
          showToast('warning', 'Pincode Not Found', 'City not found for this pincode. Please enter manually.');
          true;
        `);
      }
    } catch (e) {
      webviewRef.current?.injectJavaScript(`showToast('error','Network Error','Could not fetch City.'); true;`);
    }
  };

  const updateDocket = async (payloadRaw: any) => {
    try {
      const finalPayload = {
        DocketNo: payloadRaw.DocketNo,
        ConsignorId: parseInt(payloadRaw.ConsignorId) || 0,
        ConsignorName: payloadRaw.ConsignorName || "Unknown",
        ConsignorAddress1: payloadRaw.ConsignorAddress1 || "",
        ConsignorPincode: payloadRaw.ConsignorPincode || "",
        ConsignorCityId: parseInt(payloadRaw.ConsignorCityId) || 0,

        ConsigneeId: parseInt(payloadRaw.ConsigneeId) || 0,
        ConsigneeName: payloadRaw.ConsigneeName || "Unknown",
        ConsigneeAddress1: payloadRaw.ConsigneeAddress1 || "",
        ConsigneePincode: payloadRaw.ConsigneePincode || "",
        ConsigneeCityId: parseInt(payloadRaw.ConsigneeCityId) || 0,

        FromLocationId: 0,
        FromCityId: parseInt(payloadRaw.FromCityId) || 0,
        ToLocationId: 0,
        ToCityId: parseInt(payloadRaw.ToCityId) || 0,
        ToPincodeId: parseInt(payloadRaw.ToPincodeId) || 0,
        PaybasId: parseInt(payloadRaw.PaybasId) || 2,
        TransportModeId: parseInt(payloadRaw.TransportModeId) || 2,
        NoofPkt: parseInt(payloadRaw.NoofPkt) || 1,
        ActualWeight: parseFloat(payloadRaw.ActualWeight) || 1,
        UpdatedBy: session.userId ? parseInt(session.userId, 10) : 0
      };

      const token = await AsyncStorage.getItem('accessToken');
      const response = await fetch(`${API_BASE}/dockets/update-docket`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token || ''}`
        },
        body: JSON.stringify(finalPayload),
      });

      const result = await response.json();

      if (result.isSuccess || result.IsSuccess || result.statusCode === 200 || result.StatusCode === 200) {
        // Some api responses have 'isSuccess', others have 'IsSuccess'
        webviewRef.current?.injectJavaScript(`showToast('success','Docket Updated \u2713','${(result.message || result.Message || 'Docket updated successfully.')}'); true;`);
        setTimeout(() => {
          // Signal a reload is needed
          webviewRef.current?.injectJavaScript(`
              window.ReactNativeWebView.postMessage(JSON.stringify({type:'goBack', reload: true}));
              true;
            `);
        }, 1500);
      } else {
        webviewRef.current?.injectJavaScript(`showToast('error','Update Failed','${(result.message || result.Message || 'An error occurred.')}'); resetBtn(); true;`);
      }
    } catch (ex: any) {
      webviewRef.current?.injectJavaScript(`showToast('error','Network Error','Cannot reach server. Please try again.'); resetBtn(); true;`);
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
      <AppFooter />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#fff',
  },
});
