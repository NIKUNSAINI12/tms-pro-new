import React, { useState, useEffect, useCallback } from 'react';
import { useNavigation, useRoute, useFocusEffect } from '@react-navigation/native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import {
  View, Text, StyleSheet, FlatList, TouchableOpacity,
  Alert, ActivityIndicator, Platform, StatusBar, Modal, ScrollView, PermissionsAndroid
} from 'react-native';
import { BluetoothManager, BluetoothTscPrinter } from '@vardrz/react-native-bluetooth-escpos-printer';
import Icon from 'react-native-vector-icons/MaterialCommunityIcons';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { API_BASE } from '../constants/api';
import { session } from './LoginScreen';
import AppFooter from '../components/AppFooter';

// --- Interfaces ---
interface LabelDesign {
  logoSpace: number;
  barcodeX: number; barcodeY: number; barcodeHeight: number; barcodeWidth: number;
  barcodeTextX: number; barcodeTextY: number;
  dateX: number; dateY: number; pkgsX: number; pkgsY: number;
  modeX: number; modeY: number;
  cityOriginX: number; cityOriginY: number; cityDestX: number; cityDestY: number;
  cnorX: number; cnorY: number; cneeX: number; cneeY: number;
  boxX: number; boxY: number; boxWidth: number; boxHeight: number;
  globalX: number; globalY: number;
  footerX: number; footerY: number; footerText: string;
}

const DEFAULT_DESIGN: LabelDesign = {
  logoSpace: 0, barcodeX: 95, barcodeY: 20, barcodeHeight: 60, barcodeWidth: 2,
  barcodeTextX: 150, barcodeTextY: 100, dateX: 80, dateY: 130, pkgsX: 215, pkgsY: 130,
  modeX: 340, modeY: 130, cityOriginX: 145, cityOriginY: 165, cityDestX: 230, cityDestY: 165,
  cnorX: 10, cnorY: 205, cneeX: 10, cneeY: 240, boxX: 5, boxY: 5, boxWidth: 460, boxHeight: 320,
  globalX: 0, globalY: 145, footerX: -5, footerY: 285, footerText: ''
};

const LABEL_SIZES = [
  { id: 'SQUARE', name: 'SQUARE (60X60MM)', width: 60, height: 60 },
  { id: 'SMALL', name: 'SMALL (60X35MM)', width: 60, height: 35 },
  { id: 'STANDARD', name: 'STANDARD (75X50MM)', width: 75, height: 50 },
];

export default function DocketBarcodesScreen() {
  const navigation = useNavigation<any>();
  const route = useRoute<any>();
  const insets = useSafeAreaInsets();
  const { docketNo } = route.params || {};
  const [loading, setLoading] = useState(true);
  const [docketData, setDocketData] = useState<any>(null);
  const [barcodes, setBarcodes] = useState<any[]>([]);
  const [selectedBarcodes, setSelectedBarcodes] = useState<string[]>([]);
  const [design, setDesign] = useState<LabelDesign>(DEFAULT_DESIGN);
  const [selectedSize, setSelectedSize] = useState(LABEL_SIZES[2]);
  
  const [scanning, setScanning] = useState(false);
  const [connectedDevice, setConnectedDevice] = useState<{ addr: string; name: string } | null>(null);
  const [nearbyDevices, setNearbyDevices] = useState<any[]>([]);

  useEffect(() => {
    if (docketNo) {
      fetchInitialData();
      startScanInternal();
    }
  }, [docketNo]);

  const fetchInitialData = async () => {
    setLoading(true);
    try {
      console.log('--- FETCHING DOCKET:', docketNo);
      // 1. Fetch Docket Details
      const detRes = await fetch(`${API_BASE}/dockets/search/${docketNo}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken}` }
      });
      if (detRes.ok) {
        const detJson = await detRes.json();
        if (detJson.isSuccess || detJson.IsSuccess) {
           setDocketData(detJson.data || detJson.Data);
        }
      } else {
        console.warn('Docket details fetch failed:', detRes.status);
      }

      // 2. Fetch Barcodes
      const barRes = await fetch(`${API_BASE}/dockets/barcodes/${docketNo}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken}` }
      });
      if (barRes.ok) {
        const barJson = await barRes.json();
        if (barJson.isSuccess || barJson.IsSuccess) {
          setBarcodes(barJson.data || barJson.Data || []);
        }
      }

      // 3. Load Design
      const saved = await AsyncStorage.getItem('TMS_LABEL_CONFIG');
      if (saved) setDesign(JSON.parse(saved));
      else {
          const cfgRes = await fetch(`${API_BASE}/label-config`, { headers: { 'Authorization': `Bearer ${session.accessToken}` } });
          if (cfgRes.ok) {
            const cfgJson = await cfgRes.json();
            if ((cfgJson.isSuccess || cfgJson.IsSuccess) && (cfgJson.data || cfgJson.Data)) {
              setDesign(cfgJson.data || cfgJson.Data);
            }
          }
      }
    } catch (e) {
      console.error('Fetch Error:', e);
      Alert.alert('Load Error', 'Failed to fetch docket details or barcodes. Please check network.');
    } finally {
      setLoading(false);
    }
  };

  const startScanInternal = async () => {
    if (Platform.OS === 'android') {
      const apiLevel = typeof Platform.Version === 'string' ? parseInt(Platform.Version, 10) : Platform.Version;
      const permissions = [Platform.Version >= 31 ? PermissionsAndroid.PERMISSIONS.BLUETOOTH_SCAN : PermissionsAndroid.PERMISSIONS.ACCESS_FINE_LOCATION];
      if (apiLevel >= 31) {
        permissions.push(PermissionsAndroid.PERMISSIONS.BLUETOOTH_CONNECT);
      }
      await PermissionsAndroid.requestMultiple(permissions);
    }

    setScanning(true);
    try {
      const isEnabled = await BluetoothManager.isBluetoothEnabled();
      if (!isEnabled) {
        Alert.alert('Bluetooth Off', 'Turn on Bluetooth to scan.');
        setScanning(false);
        return;
      }
      const rsp = await BluetoothManager.scanDevices();
      const s = typeof rsp === 'string' ? JSON.parse(rsp) : rsp;
      setNearbyDevices([...(s.paired || []), ...(s.found || [])]);
    } catch (_) {} finally { setScanning(false); }
  };

  const connectDevice = async (addr: string, name: string) => {
    try { 
      await BluetoothManager.connect(addr); 
      setConnectedDevice({ addr, name }); 
      Alert.alert('Connected', `Connected to ${name}`);
    } catch (_) { 
      Alert.alert('Connection Failed', 'Ensure printer is in TSC mode.'); 
    }
  };

  const toggleSelection = (code: string) => {
    setSelectedBarcodes(prev => prev.includes(code) ? prev.filter(c => c !== code) : [...prev, code]);
  };

  const printSingle = async (unit: any) => {
    if (!connectedDevice) {
      Alert.alert('Not Connected', 'Please connect a printer first.');
      return;
    }
    try {
      const ls = Number(design.logoSpace || 0);
      const pkgs = docketData?.totalPackages || docketData?.packages || 1;
      const originStr = docketData?.origin || '';
      const destStr = docketData?.destination || '';
      const cnorStr = (docketData?.consignorName || '');
      const cneeStr = (docketData?.consigneeName || '');
      const barcodeStr = unit?.BarCode || '';
      
      await (BluetoothTscPrinter as any).printLabel({
        width: selectedSize.width,
        height: selectedSize.height,
        gap: 3,
        direction: 1,
        reference: [design.globalX || 0, design.globalY || 0],
        text: [
          { text: barcodeStr, x: design.barcodeTextX, y: design.barcodeTextY + ls, fonttype: '2', rotation: 0, xscal: 1, yscal: 1 },
          { text: `Pkts: ${unit?.sno || 1}/${pkgs}`, x: design.pkgsX, y: design.pkgsY + ls, fonttype: '1', rotation: 0, xscal: 1, yscal: 1 },
          { text: `${originStr} TO ${destStr}`, x: design.cityOriginX, y: design.cityOriginY + ls, fonttype: '2', rotation: 0, xscal: 1, yscal: 1 },
          { text: `C/Nor: ${cnorStr}`, x: design.cnorX, y: design.cnorY + ls, fonttype: '1', rotation: 0, xscal: 1, yscal: 1 },
          { text: `C/Nee: ${cneeStr}`, x: design.cneeX, y: design.cneeY + ls, fonttype: '1', rotation: 0, xscal: 1, yscal: 1 },
          { text: design.footerText || '', x: design.footerX, y: design.footerY + ls, fonttype: '1', rotation: 0, xscal: 1, yscal: 1 },
          { text: new Date().toLocaleDateString('en-GB'), x: design.dateX, y: design.dateY + ls, fonttype: '1', rotation: 0, xscal: 1, yscal: 1 },
        ],
        barcode: [
          { code: barcodeStr || '00', x: design.barcodeX, y: design.barcodeY + ls, type: '128', height: design.barcodeHeight, narrow: design.barcodeWidth, wide: design.barcodeWidth * 2, rotation: 0, readable: 0 }
        ],
        box: [
          { x: design.boxX, y: design.boxY + ls, xend: design.boxX + design.boxWidth, yend: design.boxY + ls + design.boxHeight, thickness: 2 }
        ]
      });
    } catch (err: any) {
      Alert.alert('Print Error', err?.message || 'Failed to print.');
    }
  };

  const printBatch = async () => {
    if (!connectedDevice) { Alert.alert('Printer Required', 'Please connect a printer first.'); return; }
    if (selectedBarcodes.length === 0) { Alert.alert('Selection Empty', 'Select at least one barcode.'); return; }
    
    for (const code of selectedBarcodes) {
      const unit = barcodes.find(u => u.BarCode === code);
      if (unit) {
        await printSingle(unit);
        await new Promise(r => setTimeout(() => r(null), 200));
      }
    }
    Alert.alert('Success', 'Batch printing complete.');
  };

  return (
    <View style={[styles.container, { paddingTop: insets.top }]}>
      <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
      
      {/* Header */}
      <View style={styles.header}>
        <TouchableOpacity onPress={() => navigation.goBack()} style={styles.backBtn}>
          <Icon name="arrow-left" size={26} color="#1E293B" />
        </TouchableOpacity>
        <View>
          <Text style={styles.title}>Docket Barcodes</Text>
          <Text style={styles.subtitle}>{docketNo}</Text>
        </View>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: 10, marginLeft: 'auto' }}>
          <TouchableOpacity 
            style={{ flexDirection: 'row', alignItems: 'center', gap: 6, backgroundColor: '#16A085', paddingHorizontal: 10, paddingVertical: 6, borderRadius: 20 }} 
            onPress={startScanInternal}
            disabled={scanning}
          >
            <Icon name="bluetooth" size={16} color="#fff" />
            <Text style={{ color: '#fff', fontSize: 11, fontWeight: 'bold' }}>{scanning ? 'Searching...' : 'Find Printer'}</Text>
          </TouchableOpacity>
          <TouchableOpacity style={styles.refreshBtn} onPress={fetchInitialData}>
            <Icon name="refresh" size={22} color="#16A085" />
          </TouchableOpacity>
        </View>
      </View>

      <ScrollView style={{ flex: 1 }}>
        {/* Printer Selection */}
        <View style={styles.printerSection}>
          <Text style={styles.sectionTitle}>Select Printer</Text>
          <FlatList
            horizontal
            showsHorizontalScrollIndicator={false}
            data={nearbyDevices}
            keyExtractor={item => item.address}
            renderItem={({ item }) => (
              <TouchableOpacity 
                style={[styles.printerCard, connectedDevice?.addr === item.address && styles.activeCard]} 
                onPress={() => connectDevice(item.address, item.name || item.address)}
              >
                <Icon name={connectedDevice?.addr === item.address ? 'printer-check' : 'printer-wireless'} size={24} color={connectedDevice?.addr === item.address ? '#fff' : '#16A085'} />
                <Text style={[styles.printerName, connectedDevice?.addr === item.address && { color: '#fff' }]} numberOfLines={1}>{item.name || 'Printer'}</Text>
              </TouchableOpacity>
            )}
            style={{ paddingVertical: 10 }}
          />
        </View>

        {/* Barcode List */}
        <View style={styles.listSection}>
          <View style={styles.listHeader}>
            <Text style={styles.sectionTitle}>Barcodes ({barcodes.length})</Text>
            <TouchableOpacity onPress={() => setSelectedBarcodes(selectedBarcodes.length === barcodes.length ? [] : barcodes.map(b => b.BarCode))}>
              <Text style={styles.selectAllText}>{selectedBarcodes.length === barcodes.length ? 'Deselect All' : 'Select All'}</Text>
            </TouchableOpacity>
          </View>

          {loading ? (
            <ActivityIndicator size="large" color="#16A085" style={{ marginTop: 40 }} />
          ) : (
            barcodes.map((item, index) => (
              <TouchableOpacity key={index} style={styles.barcodeRow} onPress={() => toggleSelection(item.BarCode)}>
                <Icon 
                  name={selectedBarcodes.includes(item.BarCode) ? 'checkbox-marked' : 'checkbox-blank-outline'} 
                  size={24} 
                  color={selectedBarcodes.includes(item.BarCode) ? '#16A085' : '#CBD5E1'} 
                />
                <View style={{ flex: 1, marginLeft: 15 }}>
                  <Text style={styles.barcodeText}>{item.BarCode}</Text>
                  <Text style={styles.barcodeSub}>Seq: {item.sno || index + 1}</Text>
                </View>
                <TouchableOpacity style={styles.miniBtn} onPress={() => printSingle(item)}>
                  <Icon name="printer" size={18} color="#64748B" />
                </TouchableOpacity>
              </TouchableOpacity>
            ))
          )}
        </View>
      </ScrollView>

      {/* Footer Actions */}
      <View style={styles.footer}>
        <TouchableOpacity 
          style={[styles.printBtn, selectedBarcodes.length === 0 && { opacity: 0.5 }]} 
          onPress={printBatch}
          disabled={selectedBarcodes.length === 0}
        >
          <Text style={styles.printBtnText}>PRINT SELECTED ({selectedBarcodes.length})</Text>
        </TouchableOpacity>
        <TouchableOpacity style={styles.doneBtn} onPress={() => navigation.replace('TrackDocketDetail', { docketNo })}>
          <Text style={styles.doneBtnText}>TRACK DOCKET</Text>
        </TouchableOpacity>
      </View>
      <AppFooter />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#ffffff' },
  header: { flexDirection: 'row', alignItems: 'center', padding: 16, borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  backBtn: { marginRight: 15 },
  title: { fontSize: 20, fontWeight: 'bold', color: '#1E293B' },
  subtitle: { fontSize: 13, color: '#64748B' },
  refreshBtn: { marginLeft: 'auto', padding: 5 },
  printerSection: { padding: 16, backgroundColor: '#F8FAFC' },
  sectionTitle: { fontSize: 12, fontWeight: 'bold', color: '#64748B', textTransform: 'uppercase', marginBottom: 5 },
  printerCard: { width: 100, height: 80, backgroundColor: '#fff', borderRadius: 12, borderWidth: 1, borderColor: '#F1F5F9', padding: 10, alignItems: 'center', justifyContent: 'center', marginRight: 10, elevation: 1 },
  activeCard: { backgroundColor: '#16A085', borderColor: '#16A085' },
  printerName: { fontSize: 11, fontWeight: 'bold', color: '#1E293B', marginTop: 5 },
  listSection: { padding: 16 },
  listHeader: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 15 },
  selectAllText: { color: '#16A085', fontSize: 14, fontWeight: '600' },
  barcodeRow: { flexDirection: 'row', alignItems: 'center', paddingVertical: 12, borderBottomWidth: 1, borderBottomColor: '#F1F5F9' },
  barcodeText: { fontSize: 16, fontWeight: 'bold', color: '#1E293B' },
  barcodeSub: { fontSize: 12, color: '#94A3B8' },
  miniBtn: { padding: 8, backgroundColor: '#F1F5F9', borderRadius: 8 },
  footer: { padding: 16, borderTopWidth: 1, borderTopColor: '#F1F5F9', gap: 10 },
  printBtn: { backgroundColor: '#16A085', padding: 16, borderRadius: 12, alignItems: 'center' },
  printBtnText: { color: '#fff', fontWeight: 'bold' },
  doneBtn: { padding: 16, borderRadius: 12, alignItems: 'center', borderWidth: 1, borderColor: '#E2E8F0' },
  doneBtnText: { color: '#64748B', fontWeight: 'bold' }
});
