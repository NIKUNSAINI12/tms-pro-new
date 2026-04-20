import React, { useState, useEffect, useCallback } from 'react';
import {
  View, Text, StyleSheet, FlatList, TouchableOpacity,
  Alert, ActivityIndicator, Platform, PermissionsAndroid,
  TextInput, RefreshControl, StatusBar, SafeAreaView, Modal, ScrollView, KeyboardAvoidingView
} from 'react-native';
import { BluetoothManager, BluetoothTscPrinter } from '@vardrz/react-native-bluetooth-escpos-printer';
import Icon from 'react-native-vector-icons/MaterialCommunityIcons';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { useNavigation, useFocusEffect } from '@react-navigation/native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { API_BASE } from '../constants/api';
import { session } from './LoginScreen';
import AppFooter from '../components/AppFooter';

// ─── Interfaces ────────────────────────────────────────────────────────────
interface Docket {
  docketId: number;
  docketNo: string;
  consignorName: string;
  consigneeName: string;
  origin: string;
  destination: string;
  totalPackages: number;
  packages?: number;
}

interface LabelSize { id: string; name: string; width: number; height: number; scaleLabel: string; }

interface LabelDesign {
  logoSpace: number;
  barcodeX: number; barcodeY: number; barcodeHeight: number; barcodeWidth: number;
  barcodeTextX: number; barcodeTextY: number; barcodeTextSize: number;
  dateX: number; dateY: number; dateSize: number;
  pkgsX: number; pkgsY: number; pkgsSize: number;
  modeX: number; modeY: number; modeSize: number;
  cityOriginX: number; cityOriginY: number; cityOriginSize: number;
  cityDestX: number; cityDestY: number; cityDestSize: number;
  cnorX: number; cnorY: number; cnorSize: number;
  cneeX: number; cneeY: number; cneeSize: number;
  boxX: number; boxY: number; boxWidth: number; boxHeight: number;
  globalX: number; globalY: number;
  footerX: number; footerY: number; footerSize: number; footerText: string;
}

const DEFAULT_DESIGN: LabelDesign = {
  logoSpace: 0, barcodeX: 95, barcodeY: 20, barcodeHeight: 60, barcodeWidth: 2,
  barcodeTextX: 150, barcodeTextY: 100, barcodeTextSize: 12,
  dateX: 80, dateY: 130, dateSize: 10,
  pkgsX: 215, pkgsY: 130, pkgsSize: 10,
  modeX: 340, modeY: 130, modeSize: 10,
  cityOriginX: 145, cityOriginY: 165, cityOriginSize: 14,
  cityDestX: 230, cityDestY: 165, cityDestSize: 14,
  cnorX: 10, cnorY: 205, cnorSize: 11,
  cneeX: 10, cneeY: 240, cneeSize: 11,
  boxX: 5, boxY: 5, boxWidth: 460, boxHeight: 320,
  globalX: 0, globalY: 145,
  footerX: -5, footerY: 285, footerSize: 9, footerText: ''
};

const LABEL_SIZES: LabelSize[] = [
  { id: 'SQUARE', name: 'SQUARE (60X60MM)', width: 60, height: 60, scaleLabel: 'SQUARE' },
  { id: 'SMALL', name: 'SMALL (60X35MM)', width: 60, height: 35, scaleLabel: 'SMALL' },
  { id: 'STANDARD', name: 'STANDARD (75X50MM)', width: 75, height: 50, scaleLabel: 'STANDARD' },
];

// ─── Component: Visual Label Preview ───────────────────────────────────────
const LabelLivePreview = ({ design, size, docket }: { design: LabelDesign; size: LabelSize; docket?: any }) => {
  const DOTS_PER_MM = 8;
  const labelWidthDots = Number(size.width || 60) * DOTS_PER_MM;
  const displayWidth = Number(design.boxWidth) > 500 ? 320 : 280; // Adaptive width
  const dotsToPx = displayWidth / labelWidthDots;
  const sc = (d: any) => Number(d || 0) * dotsToPx;
  
  const dk = docket || {};
  const globalX = Number(design.globalX || 0);
  const globalY = Number(design.globalY || 0);
  const logoH = Number(design.logoSpace || 0);

  const pkgs = dk.totalPackages || dk.packages || 1;

  return (
    <View style={styles.previewContainer}>
      <View style={{ width: displayWidth, height: (Number(size.height || 60) * DOTS_PER_MM) * dotsToPx, backgroundColor: '#fff', position: 'relative', borderBottomWidth: 1, borderRightWidth: 1, borderColor: '#eee', elevation: 2, overflow: 'hidden' }}>
        <View style={{ width: '100%', height: sc(logoH), backgroundColor: '#F9FAFB', borderBottomWidth: 1, borderBottomColor: '#E2E8F0', justifyContent: 'center', alignItems: 'center' }}>
           <Text style={{ fontSize: 8, color: '#94A3B8', fontWeight: 'bold' }}>[LOGO SPACE]</Text>
        </View>
        <View style={{ position: 'absolute', left: sc(Number(design.boxX)), top: sc(Number(design.boxY) + (logoH / 2)), width: sc(Number(design.boxWidth)), height: sc(Number(design.boxHeight)), borderWidth: 2, borderColor: '#000' }} />
        <View style={{ position: 'absolute', left: sc(Number(design.barcodeX) + globalX), top: sc(Number(design.barcodeY) + logoH + globalY), width: sc(Number(design.barcodeWidth) * 60), height: sc(Number(design.barcodeHeight)), backgroundColor: '#000' }} />
        <Text style={{ position: 'absolute', left: sc(Number(design.barcodeTextX) + globalX), top: sc(Number(design.barcodeTextY) + logoH + globalY), fontSize: sc(Number(design.barcodeTextSize) || 12), fontWeight: 'bold', width: 250, color: '#000' }}>{dk.docketNo || '12345-0001'}</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.dateX) + globalX), top: sc(Number(design.dateY) + logoH + globalY), fontSize: sc(Number(design.dateSize) || 10), color: '#000' }}>17/03/2026 15:45</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.pkgsX) + globalX), top: sc(Number(design.pkgsY) + logoH + globalY), fontSize: sc(Number(design.pkgsSize) || 10), fontWeight: 'bold', color: '#000' }}>Pkts: 1/{pkgs}</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.modeX) + globalX), top: sc(Number(design.modeY) + logoH + globalY), fontSize: sc(Number(design.modeSize) || 10), fontWeight: 'bold', color: '#000' }}>ROAD</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.cityOriginX) + globalX), top: sc(Number(design.cityOriginY) + logoH + globalY), fontSize: sc(Number(design.cityOriginSize) || 14), fontWeight: '900', color: '#000', width: 250 }}>{dk.origin || 'DELHI'}</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.cityDestX) + globalX), top: sc(Number(design.cityDestY) + logoH + globalY), fontSize: sc(Number(design.cityDestSize) || 14), fontWeight: '900', color: '#000', width: 250 }}>TO {dk.destination || 'MUMBAI'}</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.cnorX) + globalX), top: sc(Number(design.cnorY) + logoH + globalY), fontSize: sc(Number(design.cnorSize) || 11), color: '#000', width: 250 } } numberOfLines={1}>C/Nor: {dk.consignorName || 'SENDER NAME PVT LTD'}</Text>
        <Text style={{ position: 'absolute', left: sc(Number(design.cneeX) + globalX), top: sc(Number(design.cneeY) + logoH + globalY), fontSize: sc(Number(design.cneeSize) || 11), color: '#000', width: 250 }}>C/Nee: {dk.consigneeName || 'RECIPIENT TRADERS'}</Text>
        <View style={{ position: 'absolute', left: sc(Number(design.footerX || 0)), bottom: sc(Number(design.footerY || 0) + 15), width: '100%', alignItems: 'center' }}>
           <Text style={{ fontSize: sc(Number(design.footerSize) || 9), fontWeight: 'bold', color: '#000' }}>{String(design.footerText || '')}</Text>
        </View>
      </View>
    </View>
  );
};

// ─── Component: Numbered Nudge Input ─────────────────────────────────────────
const NudgeRow = ({ num, label, value, onChange }: { num: any; label: string; value: number; onChange: (v: number) => void }) => (
  <View style={styles.nudgeFullRow}>
     <Text style={styles.nudgeTextLabel}>{num}. {label}</Text>
     <View style={styles.nudgeCtrlArea}>
        <TouchableOpacity style={styles.nudgeAction} onPress={() => onChange(value - 1)}><Icon name="minus" size={18} color="#475569" /></TouchableOpacity>
        <TextInput 
          style={styles.nudgeValueDisplay} 
          value={String(value)} 
          keyboardType="numeric" 
          onChangeText={(txt) => onChange(parseInt(txt || '0', 10))}
          selectTextOnFocus
        />
        <TouchableOpacity style={styles.nudgeAction} onPress={() => onChange(value + 1)}><Icon name="plus" size={18} color="#475569" /></TouchableOpacity>
     </View>
  </View>
);

// ─── Main Screen Component ───────────────────────────────────────────────────
export default function LabelPrinterScreen() {
  const [dockets, setDockets] = useState<Docket[]>([]);
  const [loading, setLoading] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [page, setPage] = useState(1);
  const [hasMore, setHasMore] = useState(true);

  const [scanning, setScanning] = useState(false);
  const [connectedDevice, setConnectedDevice] = useState<{ addr: string; name: string } | null>(null);
  const [nearbyDevices, setNearbyDevices] = useState<any[]>([]);

  const [design, setDesign] = useState<LabelDesign>(DEFAULT_DESIGN);
  const [selectedSize, setSelectedSize] = useState<LabelSize>(LABEL_SIZES[2]);
  
  const [designModalVisible, setDesignModalVisible] = useState(false);
  const [sizePickerVisible, setSizePickerVisible] = useState(false);
  const [previewOnlyVisible, setPreviewOnlyVisible] = useState(false);
  const [previewDocket, setPreviewDocket] = useState<Docket | null>(null);

  const [unitsModalVisible, setUnitsModalVisible] = useState(false);
  const [activeDocket, setActiveDocket] = useState<Docket | null>(null);
  const [docketUnits, setDocketUnits] = useState<any[]>([]);
  const [selectedUnitIds, setSelectedUnitIds] = useState<string[]>([]);
  const [loadingUnits, setLoadingUnits] = useState(false);
  const [unitSearchQuery, setUnitSearchQuery] = useState('');
  const [showUnitSearch, setShowUnitSearch] = useState(false);

  const navigation = useNavigation<any>();
  const insets = useSafeAreaInsets();
  const [activeDesignTab, setActiveDesignTab] = useState<'pos' | 'size'>('pos');

  useEffect(() => { fetchDockets(1, ''); loadLabelConfig(); startScanInternal(); }, []);

  const startScanInternal = async () => {
    if (Platform.OS === 'android') {
      const apiLevel = typeof Platform.Version === 'string' ? parseInt(Platform.Version, 10) : Platform.Version;
      const permissions = [PermissionsAndroid.PERMISSIONS.ACCESS_FINE_LOCATION];
      if (apiLevel >= 31) {
        permissions.push(PermissionsAndroid.PERMISSIONS.BLUETOOTH_SCAN);
        permissions.push(PermissionsAndroid.PERMISSIONS.BLUETOOTH_CONNECT);
      }
      const granted = await PermissionsAndroid.requestMultiple(permissions);
      const allGranted = Object.values(granted).every(status => status === PermissionsAndroid.RESULTS.GRANTED);
      if (!allGranted) {
        Alert.alert('Permissions Required', 'Bluetooth and Location permissions are needed to find printers.');
        return;
      }
    }

    setScanning(true);
    try {
      const isEnabled = await BluetoothManager.isBluetoothEnabled();
      if (!isEnabled) {
        Alert.alert('Bluetooth Off', 'Please turn on Bluetooth to scan for printers.');
        setScanning(false);
        return;
      }

      const rsp = await BluetoothManager.scanDevices();
      const s = typeof rsp === 'string' ? JSON.parse(rsp) : rsp;
      setNearbyDevices([...(s.paired || []), ...(s.found || [])]);
    } catch (err: any) {
      console.error('Scan Error:', err);
      Alert.alert('Scanner Error', err?.message || 'Failed to start Bluetooth scan.');
    } finally {
      setScanning(false);
    }
  };

  const connectDevice = async (addr: string, name: string) => {
    setLoading(true);
    try { await BluetoothManager.connect(addr); setConnectedDevice({ addr, name }); }
    catch (_) { Alert.alert('Connection Failed', 'Switch printer to TSC mode.'); }
    finally { setLoading(false); }
  };

  const loadLabelConfig = async () => {
    try {
      const res = await fetch(`${API_BASE}/label-config`, { headers: { 'Authorization': `Bearer ${session.accessToken}` } });
      const json = await res.json();
      if (json.isSuccess && json.data) { setDesign(json.data); return; }
    } catch (_) {}
    const saved = await AsyncStorage.getItem('TMS_LABEL_CONFIG');
    if (saved) setDesign(JSON.parse(saved));
  };

  const saveLabelConfig = async () => {
    await AsyncStorage.setItem('TMS_LABEL_CONFIG', JSON.stringify(design));
    try {
      await fetch(`${API_BASE}/label-config`, {
        method: 'POST', headers: { 'Authorization': `Bearer ${session.accessToken}`, 'Content-Type': 'application/json' },
        body: JSON.stringify(design)
      });
    } catch (_) {}
    setDesignModalVisible(false);
  };

  const fetchDockets = async (p: number, q: string, append = false) => {
    if (loading) return; setLoading(true);
    try {
      const res = await fetch(`${API_BASE}/dockets/all?pageNumber=${p}&pageSize=20&searchText=${encodeURIComponent(q)}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken}` }
      });
      const json = await res.json();
      const data = json.isSuccess ? (json.data || []) : [];
      setDockets(append ? prev => [...prev, ...data] : data);
      setPage(p); setHasMore(data.length === 20);
    } catch (_) {} finally { setLoading(false); }
  };

  const openUnitsSelection = async (docket: Docket) => {
    setActiveDocket(docket);
    setUnitsModalVisible(true);
    setLoadingUnits(true);
    setSelectedUnitIds([]);
    setUnitSearchQuery('');
    setShowUnitSearch(false);
    try {
      const res = await fetch(`${API_BASE}/dockets/barcodes/${docket.docketNo}`, { headers: { 'Authorization': `Bearer ${session.accessToken}` } });
      const json = await res.json();
      setDocketUnits(json.isSuccess ? (json.data || []) : []);
    } catch (_) { setDocketUnits([]); }
    finally { setLoadingUnits(false); }
  };

  const toggleUnitSelection = (barcode: string) => {
     setSelectedUnitIds(prev => prev.includes(barcode) ? prev.filter(i => i !== barcode) : [...prev, barcode]);
  };

  const filteredUnits = (docketUnits || []).filter(u => 
    (u.BarCode || '').toLowerCase().includes(unitSearchQuery.toLowerCase())
  );

  const toggleAllUnits = () => {
     if (selectedUnitIds.length === filteredUnits.length) setSelectedUnitIds([]);
     else setSelectedUnitIds(filteredUnits.map(u => u.BarCode));
  };

  const printBatch = async () => {
     if (!connectedDevice) { Alert.alert('Printer Required', 'Please connect a printer first.'); return; }
     if (selectedUnitIds.length === 0) { Alert.alert('Selection Empty', 'Check at least one label.'); return; }
     
     for (const barcode of selectedUnitIds) {
        const unit = docketUnits.find(u => u.BarCode === barcode);
        if (unit) {
          await printSingle(unit);
          await new Promise(resolve => setTimeout(() => resolve(null), 100)); // buffer safety
        }
     }
     Alert.alert('Done', 'Printing batch completed.');
  };

  const printSingle = async (unit: any) => {
    if (!connectedDevice) {
      Alert.alert('Not Connected', 'Please connect to a printer first.');
      return;
    }
    
    try {
      const ls = Number(design.logoSpace || 0);
      const pkgs = activeDocket?.totalPackages || activeDocket?.packages || 1;
      
      const originStr = activeDocket?.origin || '';
      const destStr = activeDocket?.destination || '';
      const cnorStr = (activeDocket?.consignorName || '');
      const cneeStr = (activeDocket?.consigneeName || '');
      const barcodeStr = unit?.BarCode || '';

      // Precise Scaling Logic: Maps requested numeric size to the best Font Type + Multiplier
      const getFC = (requestedSize: any) => {
        const s = Number(requestedSize || 10);
        if (s <= 13) return { type: '1', scal: 1 };
        if (s <= 17) return { type: '2', scal: 1 };
        if (s <= 21) return { type: '3', scal: 1 };
        if (s <= 25) return { type: '4', scal: 1 };
        if (s <= 34) return { type: '2', scal: 2 };
        if (s <= 42) return { type: '3', scal: 2 };
        if (s <= 55) return { type: '5', scal: 1 };
        if (s <= 70) return { type: '4', scal: 2 };
        return { type: '5', scal: 2 };
      };

      const fcBT = getFC(design.barcodeTextSize);
      const fcPkgs = getFC(design.pkgsSize);
      const fcMode = getFC(design.modeSize);
      const fcCityO = getFC(design.cityOriginSize);
      const fcCityD = getFC(design.cityDestSize);
      const fcCnor = getFC(design.cnorSize);
      const fcCnee = getFC(design.cneeSize);
      const fcDate = getFC(design.dateSize);
      const fcFoot = getFC(design.footerSize);
      
      await (BluetoothTscPrinter as any).printLabel({
        width: selectedSize.width,
        height: selectedSize.height,
        gap: 3,
        direction: 1,
        reference: [Number(design.globalX || 0), Number(design.globalY || 0)],
        text: [
          { text: barcodeStr, x: design.barcodeTextX, y: design.barcodeTextY + ls, fonttype: fcBT.type, rotation: 0, xscal: fcBT.scal, yscal: fcBT.scal },
          { text: `Pkts: ${unit?.sno || 1}/${pkgs}`, x: design.pkgsX, y: design.pkgsY + ls, fonttype: fcPkgs.type, rotation: 0, xscal: fcPkgs.scal, yscal: fcPkgs.scal },
          { text: 'ROAD', x: design.modeX, y: design.modeY + ls, fonttype: fcMode.type, rotation: 0, xscal: fcMode.scal, yscal: fcMode.scal },
          { text: String(originStr), x: design.cityOriginX, y: design.cityOriginY + ls, fonttype: fcCityO.type, rotation: 0, xscal: fcCityO.scal, yscal: fcCityO.scal },
          { text: `TO ${destStr}`, x: design.cityDestX, y: design.cityDestY + ls, fonttype: fcCityD.type, rotation: 0, xscal: fcCityD.scal, yscal: fcCityD.scal },
          { text: `C/Nor: ${cnorStr}`, x: design.cnorX, y: design.cnorY + ls, fonttype: fcCnor.type, rotation: 0, xscal: fcCnor.scal, yscal: fcCnor.scal },
          { text: `C/Nee: ${cneeStr}`, x: design.cneeX, y: design.cneeY + ls, fonttype: fcCnee.type, rotation: 0, xscal: fcCnee.scal, yscal: fcCnee.scal },
          { text: String(design.footerText || ''), x: design.footerX, y: design.footerY + ls, fonttype: fcFoot.type, rotation: 0, xscal: fcFoot.scal, yscal: fcFoot.scal },
          { text: '17/03/26', x: design.dateX, y: design.dateY + ls, fonttype: fcDate.type, rotation: 0, xscal: fcDate.scal, yscal: fcDate.scal },
        ],
        barcode: [
          { code: barcodeStr || '00', x: design.barcodeX, y: design.barcodeY + ls, type: '128', height: design.barcodeHeight, narrow: design.barcodeWidth, wide: Math.max(Number(design.barcodeWidth) * 2, Number(design.barcodeWidth) + 1), rotation: 0, readable: 0 }
        ],
        box: [
          { x: design.boxX, y: design.boxY + ls, xend: Number(design.boxX) + Number(design.boxWidth), yend: Number(design.boxY) + ls + Number(design.boxHeight), thickness: 2 }
        ]
      });
    } catch (err: any) {
      console.error(err);
      Alert.alert('Print Error', err?.message || 'Failed to print. Check connection.');
    }
  };


  return (
    <View style={[styles.container, { paddingTop: insets.top }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />

      {/* ── Main Header ── */}
      <View style={styles.mainHeader}>
         <View style={{ flexDirection: 'row', alignItems: 'center' }}>
            <TouchableOpacity onPress={() => navigation.goBack()} style={{ marginRight: 12 }}>
               <Icon name="arrow-left" size={26} color="#1E293B" />
            </TouchableOpacity>
            <Text style={styles.screenTitle}>Label Printer</Text>
         </View>
         <TouchableOpacity 
            style={[styles.findPrinterBtn, scanning && { opacity: 0.7 }]} 
            onPress={startScanInternal} 
            disabled={scanning}
         >
            <Icon name="bluetooth" size={18} color="#fff" />
            <Text style={styles.findPrinterText}>{scanning ? 'Searching...' : 'Find Printer'}</Text>
         </TouchableOpacity>
      </View>

      {/* ── Nearby Printers ── */}
      <View style={styles.nearbyArea}>
         <View style={styles.nearbyHeaderRow}>
            <View style={{ flexDirection: 'row', alignItems: 'center', gap: 6 }}>
               <Text style={styles.nearbyTitle}>Nearby Printers</Text>
               <TouchableOpacity onPress={() => setDesignModalVisible(true)}><Icon name="tune" size={18} color="#16A085" /></TouchableOpacity>
            </View>
            <TouchableOpacity style={styles.sizeSelectionBtn} onPress={() => setSizePickerVisible(true)}>
               <Text style={styles.sizeSelectionText}>Label: {selectedSize.name.split(' (')[0].charAt(0) + selectedSize.name.split(' (')[0].slice(1).toLowerCase()} ({selectedSize.width}x{selectedSize.height}mm)</Text>
               <Icon name="chevron-down" size={14} color="#F97316" />
            </TouchableOpacity>
         </View>
         
         <FlatList
            horizontal
            showsHorizontalScrollIndicator={false}
            data={nearbyDevices}
            keyExtractor={d => d.address}
            renderItem={({ item }) => (
              <TouchableOpacity style={[styles.pCard, connectedDevice?.addr === item.address && styles.pCardActive]} onPress={() => connectDevice(item.address, item.name || item.address)}>
                 <Icon name={connectedDevice?.addr === item.address ? 'printer-check' : 'printer-wireless'} size={24} color={connectedDevice?.addr === item.address ? '#fff' : '#16A085'} />
                 <Text style={[styles.pName, connectedDevice?.addr === item.address && { color: '#fff' }]} numberOfLines={1}>{item.name || 'Printer'}</Text>
                 <Text style={[styles.pAddr, connectedDevice?.addr === item.address && { color: 'rgba(255,255,255,0.7)' }]}>{item.address.substring(0, 12)}</Text>
              </TouchableOpacity>
            )}
            contentContainerStyle={{ paddingVertical: 10 }}
         />
         {nearbyDevices.length === 0 && !scanning && <Text style={styles.noDeviceSub}>No Bluetooth devices found. Pair your printer first.</Text>}
         
         <View style={styles.searchBarWrap}>
            <Icon name="magnify" size={20} color="#94A3B8" />
            <TextInput 
               style={styles.searchInMain} 
               placeholder="Search Docket, Party, or Route..." 
               value={searchQuery} 
               onChangeText={(txt) => { setSearchQuery(txt); fetchDockets(1, txt); }}
               onSubmitEditing={() => fetchDockets(1, searchQuery)}
            />
         </View>
      </View>

      {/* ── Recent Deliveries ── */}
      <View style={styles.feedArea}>
         <View style={styles.feedHead}><Text style={styles.feedTitle}>Recent Deliveries</Text><Text style={styles.feedCount}>{dockets.length} Items</Text></View>
         <FlatList
           data={dockets}
           keyExtractor={(item) => String(item.docketNo)}
           renderItem={({ item }) => (
             <TouchableOpacity style={styles.dCard} onPress={() => openUnitsSelection(item)}>
                <View style={{ flex: 1 }}>
                   <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}>
                      <Text style={styles.dNo}>{item.docketNo}</Text>
                      <TouchableOpacity onPress={() => { setPreviewDocket(item); setPreviewOnlyVisible(true); }}><Icon name="eye" size={20} color="#16A085" /></TouchableOpacity>
                   </View>
                   <Text style={styles.dRoute}>{item.origin} → {item.destination}</Text>
                   <Text style={styles.dParties} numberOfLines={1}>{item.consignorName} to {item.consigneeName}</Text>
                </View>
                <TouchableOpacity style={styles.dPrintBtn} onPress={() => openUnitsSelection(item)}><Icon name="printer" size={16} color="#64748B" /><Text style={styles.dPrintTxt}>Print</Text></TouchableOpacity>
             </TouchableOpacity>
           )}
           contentContainerStyle={{ paddingBottom: 100 }}
           refreshControl={<RefreshControl refreshing={loading} onRefresh={() => fetchDockets(1, searchQuery)} />}
         />
      </View>

      {/* ── PREVIEW MODAL ── */}
      <Modal visible={previewOnlyVisible} animationType="fade">
         <View style={styles.pvFullContainer}>
            <View style={styles.pvHeader}><Text style={styles.pvTitle}>Preview</Text><TouchableOpacity onPress={() => setPreviewOnlyVisible(false)}><Icon name="close" size={28} /></TouchableOpacity></View>
            <View style={styles.pvContent}><LabelLivePreview design={design} size={selectedSize} docket={previewDocket} /></View>
         </View>
      </Modal>

      {/* ── UNITS MODAL ── */}
      <Modal visible={unitsModalVisible} transparent animationType="slide">
         <KeyboardAvoidingView behavior={Platform.OS === 'ios' ? 'padding' : undefined} style={{ flex: 1 }}>
            <View style={styles.overlay}>
               <View style={styles.pPop}>
                  <View style={styles.pPopHeader}>
                    <View>
                      <Text style={styles.pPopTitle}>{activeDocket?.docketNo}</Text>
                      <Text style={styles.pPopSub}>Select boxes to print</Text>
                    </View>
                    <View style={{ flexDirection: 'row', gap: 12 }}>
                       <TouchableOpacity onPress={() => { setShowUnitSearch(!showUnitSearch); if(showUnitSearch) setUnitSearchQuery(''); }}>
                          <Icon name={showUnitSearch ? "magnify-minus" : "magnify"} size={26} color="#16A085" />
                       </TouchableOpacity>
                       <TouchableOpacity onPress={() => setUnitsModalVisible(false)}>
                          <Icon name="close" size={26} color="#666" />
                       </TouchableOpacity>
                    </View>
                  </View>

                  {showUnitSearch && (
                    <View style={[styles.searchBarWrap, { marginBottom: 15, height: 42, backgroundColor: '#F1F5F9' }]}>
                       <Icon name="magnify" size={18} color="#94A3B8" />
                       <TextInput 
                          style={[styles.searchInMain, { fontSize: 13 }]} 
                          placeholder="Search Barcode SN..." 
                          value={unitSearchQuery} 
                          onChangeText={setUnitSearchQuery}
                          autoFocus
                       />
                    </View>
                  )}

                  <View style={styles.pPopSelectAll}>
                    <TouchableOpacity style={styles.allToggleRow} onPress={toggleAllUnits}>
                      <Icon name={selectedUnitIds.length > 0 && selectedUnitIds.length === filteredUnits.length ? 'checkbox-marked' : 'checkbox-blank-outline'} size={24} color={selectedUnitIds.length > 0 && selectedUnitIds.length === filteredUnits.length ? '#16A085' : '#94A3B8'} />
                      <Text style={styles.allLabel}>Select All ({selectedUnitIds.length}/{filteredUnits.length})</Text>
                    </TouchableOpacity>
                  </View>

                  {loadingUnits ? (
                    <View style={{ height: 200, justifyContent: 'center' }}><ActivityIndicator color="#16A085" /></View>
                  ) : (
                    <FlatList
                      data={filteredUnits}
                      keyExtractor={u => u.BarCode}
                      style={{ maxHeight: 350 }}
                      ListEmptyComponent={<View style={{ padding: 40, alignItems: 'center' }}><Text style={{ color: '#94A3B8' }}>No matching barcodes</Text></View>}
                      renderItem={({ item }) => (
                        <TouchableOpacity style={styles.unitOption} onPress={() => toggleUnitSelection(item.BarCode)}>
                          <Icon name={selectedUnitIds.includes(item.BarCode) ? 'checkbox-marked' : 'checkbox-blank-outline'} size={22} color={selectedUnitIds.includes(item.BarCode) ? '#16A085' : '#CBD5E1'} />
                          <View style={{ flex: 1, marginLeft: 12 }}>
                            <Text style={styles.unitBarText}>{item.BarCode}</Text>
                          </View>
                          <TouchableOpacity style={styles.uMiniPrint} onPress={() => printSingle(item)}>
                            <Icon name="printer" size={16} color="#64748B" />
                          </TouchableOpacity>
                        </TouchableOpacity>
                      )}
                    />
                  )}
                  <TouchableOpacity style={[styles.pMainPrintBtn, selectedUnitIds.length === 0 && { opacity: 0.5 }]} onPress={printBatch} disabled={selectedUnitIds.length === 0}><Text style={styles.pMainPrintTxt}>PRINT SELECTED ({selectedUnitIds.length})</Text></TouchableOpacity>
               </View>
            </View>
         </KeyboardAvoidingView>
      </Modal>

      {/* ── REDESIGN MODAL (COMPLETED WITH ALL FIELDS) ── */}
      <Modal visible={designModalVisible} animationType="slide">
         <SafeAreaView style={{ flex: 1, backgroundColor: '#F8FAFC' }}>
            <View style={styles.edHeader}><Text style={styles.edTitle}>Redesign Label</Text><TouchableOpacity style={styles.edDoneBtn} onPress={saveLabelConfig}><Text style={styles.edDoneTxt}>Done</Text></TouchableOpacity></View>
            
            <View style={{ backgroundColor: '#fff', borderBottomWidth: 1, borderBottomColor: '#E2E8F0', padding: 16, alignItems: 'center', zIndex: 10, elevation: 5 }}>
               <LabelLivePreview design={design} size={selectedSize} />
            </View>
            
            <View style={styles.edTabContainer}>
               <TouchableOpacity 
                 style={[styles.edTab, activeDesignTab === 'pos' && styles.edTabActive]} 
                 onPress={() => setActiveDesignTab('pos')}
               >
                 <Icon name="move-resize-variant" size={20} color={activeDesignTab === 'pos' ? '#16A085' : '#94A3B8'} />
                 <Text style={[styles.edTabText, activeDesignTab === 'pos' && styles.edTabTextActive]}>Positioning</Text>
               </TouchableOpacity>
               <TouchableOpacity 
                 style={[styles.edTab, activeDesignTab === 'size' && styles.edTabActive]} 
                 onPress={() => setActiveDesignTab('size')}
               >
                 <Icon name="format-size" size={20} color={activeDesignTab === 'size' ? '#16A085' : '#94A3B8'} />
                 <Text style={[styles.edTabText, activeDesignTab === 'size' && styles.edTabTextActive]}>Resizing</Text>
               </TouchableOpacity>
            </View>

            <ScrollView style={{ flex: 1 }} keyboardShouldPersistTaps="handled">
               {activeDesignTab === 'pos' ? (
                 <View style={styles.edCtrlFrame}>
                    <Text style={styles.edSecText}>CALIBRATION & LOGO</Text>
                    <NudgeRow num={1} label="Logo Height Space" value={Number(design.logoSpace || 0)} onChange={v => setDesign({...design, logoSpace: v})} />
                    <NudgeRow num={2} label="Global X Offset" value={Number(design.globalX || 0)} onChange={v => setDesign({...design, globalX: v})} />
                    <NudgeRow num={3} label="Global Y Offset" value={Number(design.globalY || 0)} onChange={v => setDesign({...design, globalY: v})} />

                    <Text style={styles.edSecText}>VERTICAL OFFSETS (UP/DOWN)</Text>
                    <NudgeRow num={4} label="Barcode Y" value={Number(design.barcodeY || 0)} onChange={v => setDesign({...design, barcodeY: v})} />
                    <NudgeRow num={5} label="Docket Text Y" value={Number(design.barcodeTextY || 0)} onChange={v => setDesign({...design, barcodeTextY: v})} />
                    <NudgeRow num={6} label="Date Y" value={Number(design.dateY || 0)} onChange={v => setDesign({...design, dateY: v})} />
                    <NudgeRow num={7} label="Pkgs Y" value={Number(design.pkgsY || 0)} onChange={v => setDesign({...design, pkgsY: v})} />
                    <NudgeRow num={8} label="From City Y" value={Number(design.cityOriginY || 0)} onChange={v => setDesign({...design, cityOriginY: v})} />
                    <NudgeRow num={9} label="To City Y" value={Number(design.cityDestY || 0)} onChange={v => setDesign({...design, cityDestY: v})} />
                    <NudgeRow num={10} label="Consignor Y" value={Number(design.cnorY || 0)} onChange={v => setDesign({...design, cnorY: v})} />
                    <NudgeRow num={11} label="Consignee Y" value={Number(design.cneeY || 0)} onChange={v => setDesign({...design, cneeY: v})} />
                    <NudgeRow num={12} label="Footer Y" value={Number(design.footerY || 0)} onChange={v => setDesign({...design, footerY: v})} />
                    <NudgeRow num={13} label="Mode Y" value={Number(design.modeY || 0)} onChange={v => setDesign({...design, modeY: v})} />

                    <Text style={styles.edSecText}>HORIZONTAL OFFSETS (LEFT/RIGHT)</Text>
                    <NudgeRow num={13} label="Barcode X" value={Number(design.barcodeX || 0)} onChange={v => setDesign({...design, barcodeX: v})} />
                    <NudgeRow num={14} label="Docket Text X" value={Number(design.barcodeTextX || 0)} onChange={v => setDesign({...design, barcodeTextX: v})} />
                    <NudgeRow num={15} label="Date X" value={Number(design.dateX || 0)} onChange={v => setDesign({...design, dateX: v})} />
                    <NudgeRow num={16} label="Pkgs X" value={Number(design.pkgsX || 0)} onChange={v => setDesign({...design, pkgsX: v})} />
                    <NudgeRow num={17} label="From City X" value={Number(design.cityOriginX || 0)} onChange={v => setDesign({...design, cityOriginX: v})} />
                    <NudgeRow num={18} label="To City X" value={Number(design.cityDestX || 0)} onChange={v => setDesign({...design, cityDestX: v})} />
                    <NudgeRow num={19} label="Mode X" value={Number(design.modeX || 0)} onChange={v => setDesign({...design, modeX: v})} />
                    
                    <Text style={styles.edSecText}>FOOTER TEXT</Text>
                    <TextInput style={styles.footerIn} value={design.footerText} onChangeText={v => setDesign({...design, footerText: v})} />
                 </View>
               ) : (
                 <View style={styles.edCtrlFrame}>
                    <Text style={styles.edSecText}>ELEMENT DIMENSIONS</Text>
                    <NudgeRow num={1} label="Barcode Height" value={design.barcodeHeight} onChange={v => setDesign({...design, barcodeHeight: v})} />
                    <NudgeRow num={2} label="Barcode Thickness" value={design.barcodeWidth} onChange={v => setDesign({...design, barcodeWidth: v})} />
                    <NudgeRow num={3} label="Box Width" value={design.boxWidth} onChange={v => setDesign({...design, boxWidth: v})} />
                    <NudgeRow num={4} label="Box Height" value={design.boxHeight} onChange={v => setDesign({...design, boxHeight: v})} />

                    <Text style={styles.edSecText}>FONT SIZES</Text>
                    <NudgeRow num={5} label="Docket Text Size" value={Number(design.barcodeTextSize || 12)} onChange={v => setDesign({...design, barcodeTextSize: v})} />
                    <NudgeRow num={6} label="Date Size" value={Number(design.dateSize || 10)} onChange={v => setDesign({...design, dateSize: v})} />
                    <NudgeRow num={7} label="Pkts Size" value={Number(design.pkgsSize || 10)} onChange={v => setDesign({...design, pkgsSize: v})} />
                    <NudgeRow num={8} label="Mode Size" value={Number(design.modeSize || 10)} onChange={v => setDesign({...design, modeSize: v})} />
                    <NudgeRow num={9} label="From City Size" value={Number(design.cityOriginSize || 14)} onChange={v => setDesign({...design, cityOriginSize: v})} />
                    <NudgeRow num={10} label="To City Size" value={Number(design.cityDestSize || 14)} onChange={v => setDesign({...design, cityDestSize: v})} />
                    <NudgeRow num={11} label="Consignor Size" value={Number(design.cnorSize || 11)} onChange={v => setDesign({...design, cnorSize: v})} />
                    <NudgeRow num={12} label="Consignee Size" value={Number(design.cneeSize || 11)} onChange={v => setDesign({...design, cneeSize: v})} />
                    <NudgeRow num={13} label="Footer Size" value={Number(design.footerSize || 9)} onChange={v => setDesign({...design, footerSize: v})} />
                 </View>
               )}
            </ScrollView>
         </SafeAreaView>
      </Modal>

      {/* ── Paper Sizes Popup ── */}
      <Modal visible={sizePickerVisible} transparent animationType="fade">
         <View style={styles.modalOverlay}>
            <View style={styles.sizePaperBox}>
               <Text style={styles.sizePaperTitle}>Paper Sizes</Text>
               <View style={{ marginTop: 24 }}>
                  {LABEL_SIZES.map(s => (
                    <TouchableOpacity key={s.id} style={styles.sizePaperRow} onPress={() => { setSelectedSize(s); setSizePickerVisible(false); }}>
                       <Text style={styles.sizePaperText}>{s.name}</Text>
                    </TouchableOpacity>
                  ))}
               </View>
            </View>
         </View>
      </Modal>

      <AppFooter />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#ffffff' },
  mainHeader: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 16, paddingVertical: 14 },
  screenTitle: { fontSize: 22, fontWeight: 'bold', color: '#1E293B' },
  findPrinterBtn: { flexDirection: 'row', alignItems: 'center', gap: 6, backgroundColor: '#0D6B4E', paddingHorizontal: 14, paddingVertical: 8, borderRadius: 20 },
  findPrinterText: { color: '#fff', fontSize: 13, fontWeight: 'bold' },
  nearbyArea: { paddingHorizontal: 16 },
  nearbyHeaderRow: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginBottom: 5 },
  nearbyTitle: { fontSize: 12, fontWeight: 'bold', color: '#64748B', textTransform: 'uppercase' },
  sizeSelectionBtn: { flexDirection: 'row', alignItems: 'center', gap: 4 },
  sizeSelectionText: { fontSize: 11, fontWeight: 'bold', color: '#F97316' },
  pCard: { width: 110, height: 90, backgroundColor: '#fff', borderRadius: 12, borderWidth: 1, borderColor: '#F1F5F9', padding: 12, alignItems: 'center', justifyContent: 'center', marginRight: 10, elevation: 1 },
  pCardActive: { backgroundColor: '#16A085', borderColor: '#16A085' },
  pName: { fontSize: 13, fontWeight: 'bold', color: '#1E293B', marginTop: 6 },
  pAddr: { fontSize: 9, color: '#94A3B8' },
  noDeviceSub: { color: '#94A3B8', fontSize: 13, textAlign: 'center', marginVertical: 15 },
  searchBarWrap: { flexDirection: 'row', alignItems: 'center', backgroundColor: '#F8F9FA', borderRadius: 12, paddingHorizontal: 15, height: 48, marginBottom: 20 },
  searchInMain: { flex: 1, marginLeft: 10, color: '#1E293B', fontSize: 15 },
  feedArea: { flex: 1, paddingHorizontal: 16 },
  feedHead: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginBottom: 16 },
  feedTitle: { fontSize: 14, fontWeight: 'bold', color: '#1E293B' },
  feedCount: { fontSize: 11, color: '#94A3B8' },
  dCard: { backgroundColor: '#fff', borderRadius: 12, padding: 16, marginBottom: 12, borderWidth: 1, borderColor: '#F1F5F9', elevation: 1 },
  dNo: { fontSize: 18, fontWeight: '900', color: '#1E293B' },
  dRoute: { fontSize: 12, fontWeight: 'bold', color: '#16A085', marginTop: 3 },
  dParties: { fontSize: 11, color: '#64748B', marginTop: 2 },
  dPrintBtn: { position: 'absolute', bottom: 12, right: 12, flexDirection: 'row', alignItems: 'center', gap: 6, backgroundColor: '#F8FAFC', paddingHorizontal: 10, paddingVertical: 6, borderRadius: 10 },
  dPrintTxt: { fontSize: 12, fontWeight: '600', color: '#64748B' },
  pvFullContainer: { flex: 1, backgroundColor: '#fff' },
  pvHeader: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', padding: 16, borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  pvTitle: { fontSize: 18, fontWeight: 'bold' },
  pvContent: { flex: 1, alignItems: 'center', justifyContent: 'center', padding: 20 },
  overlay: { flex: 1, backgroundColor: 'rgba(0,0,0,0.6)', justifyContent: 'flex-end' },
  pPop: { backgroundColor: '#fff', borderTopLeftRadius: 30, borderTopRightRadius: 30, padding: 24, minHeight: 400, maxHeight: '90%' },
  pPopHeader: { flexDirection: 'row', justifyContent: 'space-between', marginBottom: 20 },
  pPopTitle: { fontSize: 22, fontWeight: '900', color: '#1E293B' },
  pPopSub: { fontSize: 13, color: '#64748B' },
  pPopSelectAll: { paddingVertical: 10, borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  allToggleRow: { flexDirection: 'row', alignItems: 'center' },
  allLabel: { fontSize: 14, fontWeight: 'bold', color: '#475569', marginLeft: 10 },
  unitOption: { flexDirection: 'row', alignItems: 'center', paddingVertical: 15, borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  unitBarText: { fontSize: 16, fontWeight: 'bold', color: '#1E293B' },
  uMiniPrint: { padding: 10, borderRadius: 10, backgroundColor: '#F8FAFC' },
  pMainPrintBtn: { backgroundColor: '#16A085', padding: 18, borderRadius: 16, marginTop: 25, alignItems: 'center' },
  pMainPrintTxt: { color: '#fff', fontWeight: 'bold' },
  edHeader: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', padding: 16, backgroundColor: '#fff', borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  edTitle: { fontSize: 18, fontWeight: 'bold' },
  edDoneBtn: { backgroundColor: '#16A085', paddingHorizontal: 16, paddingVertical: 8, borderRadius: 12 },
  edDoneTxt: { color: '#fff', fontWeight: 'bold' },
  edPvFrame: { padding: 20, alignItems: 'center' },
  previewContainer: { padding: 16, backgroundColor: '#F1F5F9', borderRadius: 20, alignItems: 'center', borderWidth: 1, borderColor: '#E2E8F0' },
  edCtrlFrame: { padding: 16 },
  edSecText: { fontSize: 11, fontWeight: 'bold', color: '#94A3B8', marginTop: 20, marginBottom: 14, letterSpacing: 1 },
  nudgeFullRow: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginBottom: 16 },
  nudgeTextLabel: { fontSize: 14, fontWeight: 'bold', color: '#475569' },
  nudgeCtrlArea: { flexDirection: 'row', alignItems: 'center', backgroundColor: '#fff', borderRadius: 10, borderWidth: 1, borderColor: '#F1F5F9' },
  nudgeAction: { width: 44, height: 44, alignItems: 'center', justifyContent: 'center' },
  nudgeValueDisplay: { 
    width: 60, height: 44, textAlign: 'center', 
    fontSize: 14, fontWeight: 'bold', color: '#16A085',
    borderLeftWidth: 1, borderRightWidth: 1, borderColor: '#F1F5F9',
    padding: 0
  },
  footerIn: { backgroundColor: '#fff', borderWidth: 1, borderColor: '#F1F5F9', borderRadius: 10, padding: 15 },
  modalOverlay: { flex: 1, backgroundColor: 'rgba(0,0,0,0.4)', justifyContent: 'center', padding: 30 },
  sizePaperBox: { backgroundColor: '#fff', borderRadius: 2, padding: 24 },
  sizePaperTitle: { fontSize: 18, color: '#1E293B', marginBottom: 8 },
  sizePaperRow: { paddingVertical: 14, alignItems: 'flex-end' },
  sizePaperText: { fontSize: 13, fontWeight: 'bold', color: '#16A085' },
  edTabContainer: { flexDirection: 'row', backgroundColor: '#fff', borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  edTab: { flex: 1, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', paddingVertical: 14, gap: 8 },
  edTabActive: { borderBottomWidth: 2, borderBottomColor: '#16A085' },
  edTabText: { fontSize: 13, fontWeight: 'bold', color: '#94A3B8' },
  edTabTextActive: { color: '#16A085' },
});
