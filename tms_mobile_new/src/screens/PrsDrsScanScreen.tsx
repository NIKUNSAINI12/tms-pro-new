import React, { useState, useEffect, useRef } from 'react';
import {
  View, Text, StyleSheet, FlatList, TextInput, TouchableOpacity,
  ActivityIndicator, Alert, SafeAreaView, Vibration, Platform, StatusBar, PermissionsAndroid, BackHandler, Animated
} from 'react-native';
import { useRoute, useNavigation, useFocusEffect } from '@react-navigation/native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { API_BASE } from '../constants/api';
import { session } from './LoginScreen';
import { TOAST_CSS, TOAST_JS } from '../utils/toastSnippet';
import { Camera, CameraType } from 'react-native-camera-kit';
import Icon from 'react-native-vector-icons/MaterialIcons';
import AppFooter from '../components/AppFooter';
import Tts from 'react-native-tts';

const TRANSLATIONS: any = {
  'en-IN': {
    invalid: "Invalid Barcode. Does not belong to this list.",
    duplicate: "Already scanned.",
    success: "Accepted.",
  },
  'hi-IN': {
    invalid: "गलत बारकोड। यह इस लिस्ट में नहीं है।",
    duplicate: "यह पहले ही स्कैन हो चुका है।",
    success: "सफल हुआ।",
  },
  'mr-IN': {
    invalid: "चुकीचा बारकोड. या यादीत नाही.",
    duplicate: "आधीच स्कॅन झाले आहे.",
    success: "यशस्वी झाले.",
  },
  'gu-IN': {
    invalid: "ખોટો બારકોડ. આ લિસ્ટમાં નથી.",
    duplicate: "પહેલેથી જ સ્કેન કરેલું છે.",
    success: "સ્વીકારાયેલું.",
  }
};

interface BarcodeItem {
  barcodeNo: string;
  cnoteNo: string;
  isScanned?: boolean;
  isChecklistDone?: boolean;
}

export default function PrsDrsScanScreen() {
  const route = useRoute<any>();
  const navigation = useNavigation<any>();
  const insets = useSafeAreaInsets();
  const { mode } = route.params;

  const [scanMode, setScanMode] = useState<string>('HHT');
  const [tripsheets, setTripsheets] = useState<any[]>([]);
  const [selectedTripsheet, setSelectedTripsheet] = useState<any>(null);

  useFocusEffect(
    React.useCallback(() => {
      const onBackPress = () => {
        if (selectedTripsheet) {
          setSelectedTripsheet(null);
          return true;
        }
        return false;
      };

      const subscription = BackHandler.addEventListener('hardwareBackPress', onBackPress);
      return () => subscription.remove();
    }, [selectedTripsheet])
  );

  const [barcodes, setBarcodes] = useState<BarcodeItem[]>([]);
  const [checklistDoneMap, setChecklistDoneMap] = useState<Record<string, boolean>>({});
  const [loading, setLoading] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [searchText, setSearchText] = useState('');
  const [showSearch, setShowSearch] = useState(false);
  const [barcodeSearchText, setBarcodeSearchText] = useState('');
  const [scanError, setScanError] = useState(false);
  const [scanMessage, setScanMessage] = useState<string | null>(null);
  const [userLanguage, setUserLanguage] = useState('en-IN');
  const scanInputRef = useRef<any>(null);
  const hhtBufferRef = useRef<string>('');
  const hhtTimerRef = useRef<any>(null);
  const [showBarcodeSearch, setShowBarcodeSearch] = useState(false);
  const [hasCameraPermission, setHasCameraPermission] = useState<boolean | null>(null);
  const toggleAnim = useRef(new Animated.Value(scanMode === 'HHT' ? 0 : 1)).current;

  useEffect(() => {
    Animated.timing(toggleAnim, {
      toValue: scanMode === 'HHT' ? 0 : 1,
      duration: 250,
      useNativeDriver: true,
    }).start();
  }, [scanMode]);

  useFocusEffect(
    React.useCallback(() => {
      (async () => {
        const savedMode = await AsyncStorage.getItem('scanning_mode');
        if (savedMode) setScanMode(savedMode);

        const lang = await AsyncStorage.getItem('userLanguage') || 'en-IN';
        if (lang) {
          setUserLanguage(lang);
          Tts.getInitStatus().then(() => {
            Tts.setDefaultLanguage(lang);
            Tts.setDefaultRate(0.62, true);
            Tts.setDefaultPitch(1.2);
          });
        }

        if (Platform.OS === 'android') {
          const granted = await PermissionsAndroid.request(PermissionsAndroid.PERMISSIONS.CAMERA);
          setHasCameraPermission(granted === PermissionsAndroid.RESULTS.GRANTED);
        } else {
          setHasCameraPermission(true);
        }
      })();
    }, [scanMode])
  );

  // New effect to load local checklist statuses when screen focuses or tripsheet changes
  useFocusEffect(
    React.useCallback(() => {
      if (selectedTripsheet && barcodes.length > 0) {
        loadChecklistStatuses();
      }
    }, [selectedTripsheet, barcodes.length])
  );

  const loadChecklistStatuses = async () => {
    if (!selectedTripsheet) return;
    const tripsheetId = selectedTripsheet.id || selectedTripsheet.Id;
    const newMap: Record<string, boolean> = {};

    try {
      // Check each barcode in the list
      for (const item of barcodes) {
        const key = `CHECKLIST_DONE_${tripsheetId}_${item.barcodeNo}`;
        const val = await AsyncStorage.getItem(key);
        if (val === 'true') {
          newMap[item.barcodeNo] = true;
        }
      }
      setChecklistDoneMap(newMap);
    } catch (e) {
      console.log('Error loading checklist statuses', e);
    }
  };

  useEffect(() => {
    fetchTripsheets();
  }, [mode]);

  const fetchTripsheets = async () => {
    setLoading(true);
    try {
      const token = await AsyncStorage.getItem('accessToken');
      const res = await fetch(`${API_BASE}/scanning/tripsheets?type=${mode}&searchText=${searchText}`, {
        headers: { 'Authorization': `Bearer ${token || ''}` }
      });
      const json = await res.json();
      if (json.isSuccess) setTripsheets(json.data || []);
    } catch (e) { Alert.alert('Error', 'Connection failed'); }
    finally { setLoading(false); }
  };

  const fetchBarcodes = async (tripsheet: any) => {
    setLoading(true);
    try {
      const tripsheetId = tripsheet.id || tripsheet.Id;
      const token = await AsyncStorage.getItem('accessToken');
      const res = await fetch(`${API_BASE}/scanning/barcodes/${tripsheetId}?type=${mode}`, {
        headers: { 'Authorization': `Bearer ${token || ''}` }
      });
      const json = await res.json();
      if (json.isSuccess) {
        const rawBarcodes = json.data?.barcodes || [];
        setBarcodes(rawBarcodes.map((b: any) => ({
          barcodeNo: b.barCodeNo || b.BarCodeNo || b.barcode || 'N/A',
          cnoteNo: b.cNoteNo || b.CNoteNo || b.docketNo || 'Unknown',
          isScanned: b.isScanned === true || b.IsScanned === true || false
        })));
        setSelectedTripsheet(tripsheet);
        if (scanMode === 'HHT') {
          setTimeout(() => scanInputRef.current?.focus(), 500);
        }
      }
    } catch (e) { Alert.alert('Error', 'Connection failed'); }
    finally { setLoading(false); }
  };

  const handleScan = (code: string) => {
    // 1. Trim the code and strip any hidden newlines
    let trimmed = code.trim().replace(/[\n\r\t]+/g, '');

    // 2. CipherLab/Hardware scanners prepend the symbology (e.g., "Code 128:BC-123"). Strip it:
    trimmed = trimmed.replace(/^Code\s*[a-zA-Z0-9\-_]+:/i, '').trim();

    // 3. The physical labels often format barcodes as `BarcodeNo:PackageNo` (e.g., `BC-PRS-1:8`).
    // The database expects the base barcode strings (`BC-PRS-1`), so we strip the package suffix:
    trimmed = trimmed.replace(/:\d+$/, '');

    if (!trimmed) return;

    // Clear the uncontrolled input via ref
    hhtBufferRef.current = '';
    scanInputRef.current?.clear();

    // Check if it matches exactly
    const index = barcodes.findIndex(b => b.barcodeNo === trimmed || b.barcodeNo === code);



    let msgType = '';

    if (index !== -1) {
      if (!barcodes[index].isScanned) {
        const newBarcodes = [...barcodes];
        // Clean React Update: creates a new object instance for the item
        newBarcodes[index] = { ...newBarcodes[index], isScanned: true };
        setBarcodes(newBarcodes);
        Vibration.vibrate(70);
        setScanError(false);
        setScanMessage(null);
        // Optional: Speak success if desired
        // Tts.speak(TRANSLATIONS[userLanguage]?.success || "OK");
      } else {
        setScanError(true);
        msgType = 'duplicate';
        Vibration.vibrate([0, 80, 40, 80]);
      }
    } else {
      setScanError(true);
      msgType = 'invalid';
      Vibration.vibrate([0, 100, 50, 100]);
    }

    if (msgType) {
      const msg = TRANSLATIONS[userLanguage]?.[msgType] || TRANSLATIONS['en-IN'][msgType];
      setScanMessage(msg);
      Tts.stop();
      Tts.speak(msg);
    }

    setTimeout(() => {
      setScanError(false);
      setScanMessage(null);
      if (scanMode === 'HHT') scanInputRef.current?.focus();
    }, 3000);
  };


  const handleSubmit = async () => {
    if (scannedCount === 0) {
      Alert.alert('No Scans', 'Please scan at least one barcode before submitting.');
      return;
    }
    Alert.alert(
      'Confirm Submission',
      `Are you sure you want to record ${scannedCount} scanned items to this ${mode}?`,
      [
        { text: 'Cancel', style: 'cancel' },
        {
          text: 'Yes, Submit Batch', onPress: async () => {
            setSubmitting(true);
            try {
              const token = await AsyncStorage.getItem('accessToken');
              const payload = {
                documentId: selectedTripsheet.id || selectedTripsheet.Id,
                documentType: mode,
                entryBy: parseInt(session.userId || '0', 10),
                scannedBarcodes: barcodes.filter(b => b.isScanned).map(b => ({ barCode: b.barcodeNo }))
              };
              const res = await fetch(`${API_BASE}/scanning/submit`, {
                method: 'POST',
                headers: { 'Authorization': `Bearer ${token || ''}`, 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
              });
              const json = await res.json();
              if (json.isSuccess) {
                Alert.alert('Success', 'Batch recorded successfully!', [{ text: 'OK', onPress: () => setSelectedTripsheet(null) }]);
              } else {
                Alert.alert('Error', json.message || 'Submission failed');
              }
            } catch (e) { Alert.alert('Error', 'Connection failed'); }
            finally { setSubmitting(false); }
          }
        }
      ]
    );
  };

  const toggleMode = async () => {
    const newMode = scanMode === 'CAMERA' ? 'HHT' : 'CAMERA';
    if (newMode === 'CAMERA' && !hasCameraPermission) {
      const granted = await PermissionsAndroid.request(PermissionsAndroid.PERMISSIONS.CAMERA);
      if (granted !== PermissionsAndroid.RESULTS.GRANTED) {
        Alert.alert('Permission Denied', 'Camera access is required for phone scanning.');
        return;
      }
      setHasCameraPermission(true);
    }
    setScanMode(newMode);
    await AsyncStorage.setItem('scanning_mode', newMode);
    if (newMode === 'HHT') {
      setTimeout(() => scanInputRef.current?.focus(), 400);
    }
  };

  const scannedCount = barcodes.filter(b => b.isScanned).length;
  const allScanned = barcodes.length > 0 && scannedCount === barcodes.length;
  const primaryColor = mode === 'PRS' ? '#7C3AED' : '#10B981';
  const filteredBarcodes = barcodes.filter(b =>
    b.barcodeNo.toLowerCase().includes(barcodeSearchText.toLowerCase()) ||
    b.cnoteNo.toLowerCase().includes(barcodeSearchText.toLowerCase())
  );

  return (
    <View style={[styles.container, { paddingTop: insets.top }]}>
      <StatusBar barStyle="light-content" backgroundColor="#0F6B56" translucent={true} />

      {!selectedTripsheet ? (
        <>
          <View style={styles.header}>
            <TouchableOpacity onPress={() => navigation.goBack()} style={styles.backBtn}>
              <Icon name="arrow-back" size={24} color="#ffffff" />
            </TouchableOpacity>
            <View style={{ flex: 1 }}>
              <Text style={styles.headerTitle}>{mode === 'LS' ? 'Loading Sheet' : mode === 'STOCK' ? 'Godown Audit' : mode} Selection</Text>
              <Text style={styles.headerSub}>Choose a tripsheet to start scanning</Text>
            </View>
            <TouchableOpacity onPress={() => setShowSearch(!showSearch)} style={[styles.headerIconBtn, showSearch && styles.activeHeaderBtn]}>
              <Icon name="search" size={22} color="#ffffff" />
            </TouchableOpacity>
            <TouchableOpacity onPress={fetchTripsheets} style={styles.headerIconBtn}>
              <Icon name="refresh" size={22} color="#ffffff" />
            </TouchableOpacity>
          </View>

          {showSearch && (
            <View style={styles.searchRow}>
              <View style={styles.searchContainer}>
                <Icon name="search" size={18} color="#94A3B8" style={{ marginRight: 8 }} />
                <TextInput
                  style={styles.searchInput}
                  placeholder="Search Vehicle or ID..."
                  placeholderTextColor="#94A3B8"
                  value={searchText}
                  onChangeText={setSearchText}
                  onSubmitEditing={fetchTripsheets}
                />
              </View>
            </View>
          )}

          {loading ? <ActivityIndicator size="large" color="#0F6B56" style={{ marginTop: 20 }} /> : (
            <FlatList
              data={tripsheets}
              keyExtractor={(item, index) => (item.id || item.Id || index).toString()}
              contentContainerStyle={{ padding: 12, paddingBottom: 120 }}
              renderItem={({ item }) => {
                const tripId = item.documentNo || item.DocumentNo || `Trip #${item.id || item.Id}`;
                const tripDate = item.documentDate || item.DocumentDate || '';
                return (
                  <TouchableOpacity style={styles.card} onPress={() => fetchBarcodes(item)}>
                    <View style={styles.cardHeader}>
                      <View style={{ flexDirection: 'row', alignItems: 'center', flex: 1, marginRight: 8 }}>
                        <View style={[styles.badge, mode === 'PRS' && { backgroundColor: '#7C3AED20' }]}>
                          <Text style={[styles.badgeText, mode === 'PRS' && { color: '#7C3AED' }]}>{mode}</Text>
                        </View>
                        <Text style={[styles.drsNo, { marginLeft: 8, flex: 1 }]} numberOfLines={1} ellipsizeMode="tail">{tripId}</Text>
                      </View>
                      <View style={{ alignItems: 'flex-end', justifyContent: 'center' }}>
                        {(item.isScanned || item.IsScanned) ? (
                          <View style={{ backgroundColor: '#10B981', paddingHorizontal: 6, paddingVertical: 2, borderRadius: 4 }}>
                            <Text style={{ fontSize: 10, color: '#fff', fontWeight: 'bold' }}>SCANNED ✓</Text>
                          </View>
                        ) : (
                          tripDate !== '' && <Text style={styles.drsDate}>{new Date(tripDate).toLocaleDateString()}</Text>
                        )}
                      </View>
                    </View>
                    <View style={styles.cardBody}>
                      <View style={styles.row}><Text style={styles.rowLabel}>Vehicle:</Text><Text style={styles.rowValue}>{item.vehicleNo || item.VehicleNo || 'N/A'}</Text></View>
                      <View style={styles.row}><Text style={styles.rowLabel}>Consignor:</Text><Text style={[styles.rowValue, { fontSize: 10 }]} numberOfLines={1}>{item.consignorName || item.ConsignorName || 'Multiple'}</Text></View>
                      <View style={styles.row}><Text style={styles.rowLabel}>Consignee:</Text><Text style={[styles.rowValue, { fontSize: 10 }]} numberOfLines={1}>{item.consigneeName || item.ConsigneeName || 'Multiple'}</Text></View>
                    </View>
                    <View style={styles.cardFooter}>
                      <View style={[styles.chip, { backgroundColor: '#16A08515', borderColor: '#16A08540' }]}>
                        <Text style={[styles.chipText, { color: '#16A085' }]}>{item.totalDockets || item.TotalDockets || 0} Dockets</Text>
                      </View>
                    </View>
                  </TouchableOpacity>
                );
              }}
            />
          )}
        </>
      ) : (
        <>
          <View style={styles.header}>
            <TouchableOpacity onPress={() => setSelectedTripsheet(null)} style={styles.backBtn}>
              <Icon name="arrow-back" size={24} color="#ffffff" />
            </TouchableOpacity>
            <View style={{ flex: 1, marginRight: 8 }}>
              <Text style={styles.headerTitle} numberOfLines={1} ellipsizeMode="tail">{selectedTripsheet.documentNo || selectedTripsheet.DocumentNo}</Text>
              <Text style={styles.headerSub}>{scanMode} SCANNING</Text>
            </View>

            <TouchableOpacity onPress={toggleMode} style={styles.toggleContainer} activeOpacity={0.9}>
              <Animated.View style={[styles.toggleHighlight, {
                transform: [{ translateX: toggleAnim.interpolate({ inputRange: [0, 1], outputRange: [2, 42] }) }]
              }]} />
              <View style={styles.toggleLabels}>
                <Text style={[styles.toggleLabel, scanMode === 'HHT' && styles.activeToggleLabel]}>HHT</Text>
                <Text style={[styles.toggleLabel, scanMode === 'CAMERA' && styles.activeToggleLabel]}>CAM</Text>
              </View>
            </TouchableOpacity>

            <TouchableOpacity onPress={() => setShowBarcodeSearch(!showBarcodeSearch)} style={[styles.headerIconBtn, showBarcodeSearch && styles.activeHeaderBtn]}>
              <Icon name="search" size={22} color="#ffffff" />
            </TouchableOpacity>
          </View>

          {showBarcodeSearch && (
            <View style={styles.searchRow}>
              <View style={styles.searchContainer}>
                <Icon name="search" size={18} color="#94A3B8" style={{ marginRight: 8 }} />
                <TextInput
                  style={styles.searchInput}
                  placeholder="Search SN or Docket..."
                  placeholderTextColor="#94A3B8"
                  value={barcodeSearchText}
                  onChangeText={setBarcodeSearchText}
                  autoFocus={true}
                />
              </View>
            </View>
          )}

          <View style={{ flex: 1, backgroundColor: '#F8FAFC' }}>
            <View style={{ height: scanMode === 'CAMERA' ? 250 : 'auto' }}>
              {scanMode === 'CAMERA' ? (
                <View style={{ flex: 1, backgroundColor: '#000', overflow: 'hidden' }}>
                  {hasCameraPermission && Camera ? (
                    <View style={{ flex: 1, borderColor: scanError ? '#EF4444' : 'transparent', borderWidth: scanError ? 4 : 0 }}>
                      <Camera
                        style={{ flex: 1 }}
                        cameraType={CameraType.Back}
                        scanBarcode={true}
                        onReadCode={(event: any) => {
                          const code = event.nativeEvent.codeStringValue || event.nativeEvent.code;
                          if (code) handleScan(code);
                        }}
                        showFrame={true}
                        laserColor={scanError ? '#EF4444' : '#16A085'}
                        frameColor={scanError ? '#EF4444' : '#16A085'}
                      />
                      {scanMessage && (
                        <View style={{ position: 'absolute', top: Math.max(20, insets.top), left: 0, right: 0, alignItems: 'center', zIndex: 100 }}>
                          <View style={styles.floatingMsg}>
                            <Icon name="warning" size={18} color="#fff" />
                            <Text style={styles.floatingMsgText}>{scanMessage}</Text>
                          </View>
                        </View>
                      )}
                    </View>
                  ) : (
                    <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center' }}>
                      <ActivityIndicator color="#fff" />
                      <Text style={{ color: '#fff', marginTop: 10 }}>Initializing Camera...</Text>
                    </View>
                  )}
                </View>
              ) : (
                <View>
                  <TextInput
                    ref={scanInputRef}
                    style={{ height: 1, width: 1, opacity: 0, position: 'absolute', top: -10 }}
                    onChangeText={(txt) => {
                      // HHTs often send fast characters. We buffer them.
                      hhtBufferRef.current = txt;
                      if (scanError) setScanError(false);

                      // Debounce: Wait a bit after the scanner stops 'typing'
                      if (hhtTimerRef.current) clearTimeout(hhtTimerRef.current);
                      hhtTimerRef.current = setTimeout(() => {
                        let buffered = hhtBufferRef.current;
                        // Some scanners append \n or \r. We strip them to get the raw code.
                        buffered = buffered.replace(/[\n\r]+/g, '').trim();
                        if (buffered.length > 0) {
                          handleScan(buffered);
                        }
                      }, 250); // Increased debounce to 250ms for slower hardware scanners
                    }}
                    onSubmitEditing={(e) => {
                      // If the scanner explicitly sends an 'Enter' key:
                      if (hhtTimerRef.current) clearTimeout(hhtTimerRef.current);
                      let code = e.nativeEvent.text;
                      code = code.replace(/[\n\r]+/g, '').trim();
                      if (code) handleScan(code);
                    }}
                    onBlur={() => {
                      // Auto-refocus so the scanner input is never lost
                      if (scanMode === 'HHT' && selectedTripsheet) {
                        setTimeout(() => scanInputRef.current?.focus(), 100);
                      }
                    }}
                    autoFocus={true} blurOnSubmit={false} showSoftInputOnFocus={false} autoCorrect={false} autoCapitalize="none"
                  />
                  <TouchableOpacity style={[styles.focusNotice, scanError && { backgroundColor: '#FEE2E2', borderBottomColor: '#F87171' }]} onPress={() => scanInputRef.current?.focus()} activeOpacity={0.8}>
                    <Text style={[styles.focusNoticeText, { fontSize: 13, color: scanError ? '#B91C1C' : '#92400E' }]}>{scanError ? `❌ ${scanMessage || 'INVALID BARCODE'}` : '🔌 HHT MODE ACTIVE'}</Text>
                    <Text style={{ fontSize: 10, color: scanError ? '#EF4444' : '#92400E', marginTop: 2 }}>{scanError ? 'This barcode does not belong to this tripsheet' : 'Tap here to re-focus scanner'}</Text>
                  </TouchableOpacity>
                </View>
              )}
            </View>

            <View style={{ flex: 1, backgroundColor: '#fff' }}>
              <View style={{ padding: 12, backgroundColor: '#F1F5F9', borderBottomWidth: 1, borderBottomColor: '#E2E8F0', flexDirection: 'row', justifyContent: 'space-between' }}>
                <Text style={{ fontSize: 12, fontWeight: '800', color: '#64748B' }}>SCANNED BARCODES LIST</Text>
                <Text style={{ fontSize: 12, fontWeight: '800', color: primaryColor }}>{scannedCount} of {barcodes.length} OK</Text>
              </View>
              <FlatList
                data={filteredBarcodes || []}
                keyExtractor={(item, index) => index.toString()}
                contentContainerStyle={{ padding: 12, paddingBottom: 180 }}
                renderItem={({ item }) => (
                  <TouchableOpacity
                    onPress={() => {
                      if (item.isScanned) {
                        navigation.navigate('CbuCheckSheet', {
                          documentId: selectedTripsheet.Id || selectedTripsheet.id,
                          barcodeNo: item.barcodeNo
                        });
                      } else {
                        Alert.alert('Scan Required', 'Please scan this barcode first to fill out the CBU check sheet.');
                      }
                    }}
                    activeOpacity={0.7}
                  >
                    <View style={[
                      styles.barcodeCard,
                      item.isScanned && styles.scannedCard,
                      checklistDoneMap[item.barcodeNo] && { backgroundColor: '#ECFDF5', borderColor: '#34D399' },
                      { flexDirection: 'row', alignItems: 'center' }
                    ]}>
                      <View style={{ flex: 1 }}>
                        <View style={{ flexDirection: 'row', alignItems: 'center' }}>
                          <Text style={styles.barcodeText}>Docket: {item.cnoteNo}</Text>
                          {checklistDoneMap[item.barcodeNo] ? (
                            <Icon name="verified" size={16} color="#10B981" style={{ marginLeft: 8 }} />
                          ) : item.isScanned && (
                            <Icon name="assignment" size={16} color="#3B82F6" style={{ marginLeft: 8 }} />
                          )}
                        </View>
                        <Text style={styles.barcodeSub}>SN: {item.barcodeNo}</Text>
                      </View>
                      <View style={{ alignItems: 'flex-end' }}>
                        {checklistDoneMap[item.barcodeNo] ? (
                          <View style={[styles.scannedBadge, { backgroundColor: '#059669' }]}><Text style={styles.scannedBadgeText}>VERIFIED ✓</Text></View>
                        ) : item.isScanned ? (
                          <View style={styles.scannedBadge}><Text style={styles.scannedBadgeText}>SCANNED ✓</Text></View>
                        ) : (
                          <Text style={{ fontSize: 11, color: '#94A3B8', fontWeight: '600' }}>PENDING</Text>
                        )}
                      </View>
                    </View>
                  </TouchableOpacity>
                )}
              />
            </View>
          </View>

          <View style={styles.footer}>
            <TouchableOpacity
              style={[styles.doneBtn, { backgroundColor: primaryColor }, !allScanned && styles.doneBtnDisabled]}
              disabled={submitting}
              onPress={handleSubmit}
            >
              <Text style={styles.doneBtnText}>{submitting ? 'RECORDING DATA...' : (allScanned ? 'Submit' : `Submit (${scannedCount}/${barcodes.length})`)}</Text>
            </TouchableOpacity>
          </View>
        </>
      )}

      {!loading && <AppFooter />}
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#F8FAFC' },
  header: { backgroundColor: '#0F6B56', flexDirection: 'row', alignItems: 'center', paddingHorizontal: 16, paddingBottom: 14, paddingTop: 10 },
  backBtn: { width: 36, height: 36, marginRight: 12, borderRadius: 10, backgroundColor: 'rgba(255,255,255,0.15)', alignItems: 'center', justifyContent: 'center' },
  headerTitle: { color: '#ffffff', fontSize: 17, fontWeight: '700' },
  headerSub: { color: 'rgba(255,255,255,0.72)', fontSize: 11, marginTop: 2 },
  headerIconBtn: { width: 36, height: 36, marginLeft: 8, borderRadius: 10, backgroundColor: 'rgba(255,255,255,0.15)', alignItems: 'center', justifyContent: 'center' },
  activeHeaderBtn: { backgroundColor: 'rgba(255,255,255,0.3)' },
  searchRow: { backgroundColor: '#fff', paddingHorizontal: 12, paddingVertical: 8, borderBottomWidth: 1, borderBottomColor: '#E2E8F0' },
  searchContainer: { flexDirection: 'row', alignItems: 'center', backgroundColor: '#F1F5F9', borderRadius: 12, paddingHorizontal: 12, height: 42 },
  searchInput: { flex: 1, fontSize: 14, color: '#1E293B', padding: 0 },
  card: { backgroundColor: '#fff', borderRadius: 14, marginBottom: 12, padding: 14, shadowColor: '#000', shadowOffset: { width: 0, height: 3 }, shadowOpacity: 0.08, shadowRadius: 8, elevation: 4, marginHorizontal: 2 },
  cardHeader: { flexDirection: 'row', alignItems: 'center', marginBottom: 10 },
  badge: { borderRadius: 6, paddingHorizontal: 7, paddingVertical: 2, marginRight: 8 },
  badgeText: { fontSize: 10, fontWeight: '800', letterSpacing: 0.5 },
  drsNo: { fontSize: 15, fontWeight: '700', color: '#0F172A', flex: 1 },
  drsDate: { fontSize: 11, color: '#64748B' },
  cardBody: { marginBottom: 10 },
  cardFooter: { flexDirection: 'row', gap: 6, flexWrap: 'wrap' },
  row: { flexDirection: 'row', marginBottom: 4 },
  rowLabel: { fontSize: 11, color: '#64748B', width: 62 },
  rowValue: { fontSize: 11, color: '#1E293B', fontWeight: '700', flex: 1 },
  chip: { borderRadius: 8, paddingHorizontal: 8, paddingVertical: 3, borderWidth: 1 },
  chipText: { fontSize: 10, fontWeight: '700' },
  focusNotice: { backgroundColor: '#FFFBEB', padding: 15, alignItems: 'center', borderBottomWidth: 1, borderBottomColor: '#FEF3C7' },
  focusNoticeText: { fontWeight: '900', color: '#92400E', fontSize: 16 },
  barcodeCard: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', backgroundColor: '#fff', padding: 14, borderRadius: 12, marginBottom: 8, borderWidth: 1, borderColor: '#F1F5F9', shadowColor: '#000', shadowOffset: { width: 0, height: 2 }, shadowOpacity: 0.03, shadowRadius: 3, elevation: 1 },
  scannedCard: { backgroundColor: '#F0FDF4', borderColor: '#BBF7D0' },
  barcodeText: { fontWeight: '700', fontSize: 14, color: '#1E293B' },
  barcodeSub: { fontSize: 12, color: '#64748B', marginTop: 2, fontWeight: '500' },
  scannedBadge: { backgroundColor: '#10B981', paddingHorizontal: 8, paddingVertical: 3, borderRadius: 6 },
  scannedBadgeText: { color: '#fff', fontSize: 10, fontWeight: '800' },
  footer: { padding: 16, backgroundColor: '#fff', borderTopWidth: 1, borderTopColor: '#F1F5F9' },
  doneBtn: { height: 52, borderRadius: 14, justifyContent: 'center', alignItems: 'center', shadowColor: '#000', shadowOffset: { width: 0, height: 4 }, shadowOpacity: 0.2, shadowRadius: 8, elevation: 6 },
  doneBtnDisabled: { opacity: 0.5 },
  doneBtnText: { color: '#fff', fontWeight: '900', fontSize: 15, letterSpacing: 1 },
  toggleContainer: { width: 84, height: 34, backgroundColor: 'rgba(0,0,0,0.4)', borderRadius: 17, padding: 2, marginRight: 8, position: 'relative', justifyContent: 'center', borderWidth: 1, borderColor: 'rgba(255,255,255,0.1)' },
  toggleHighlight: { position: 'absolute', width: 40, height: 28, backgroundColor: '#ffffff', borderRadius: 14, shadowColor: '#000', shadowOffset: { width: 0, height: 2 }, shadowOpacity: 0.3, shadowRadius: 2, elevation: 4 },
  toggleLabels: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 4 },
  toggleLabel: { fontSize: 10, fontWeight: '900', color: 'rgba(255,255,255,0.5)', textAlign: 'center', width: 36 },
  activeToggleLabel: { color: '#0F6B56' },
  floatingMsg: {
    flexDirection: 'row', alignItems: 'center', gap: 10,
    backgroundColor: 'rgba(239, 68, 68, 0.95)',
    paddingHorizontal: 16, paddingVertical: 12,
    borderRadius: 12, elevation: 10, shadowColor: '#000', shadowOpacity: 0.3, shadowRadius: 5, shadowOffset: { width: 0, height: 4 }
  },
  floatingMsgText: { color: '#fff', fontWeight: '900', fontSize: 14 }
});
