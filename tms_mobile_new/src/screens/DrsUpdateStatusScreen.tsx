import React, { useState, useEffect } from 'react';
import {
  View, Text, ScrollView, StyleSheet, TouchableOpacity, TextInput,
  Alert, ActivityIndicator, StatusBar, SafeAreaView, Image, PermissionsAndroid, Platform, Linking,
  Modal, Animated, Easing
} from 'react-native';
import * as ImagePicker from 'react-native-image-picker';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import Geolocation from '@react-native-community/geolocation';
import AsyncStorage from '@react-native-async-storage/async-storage';
import notifee, { AndroidImportance } from '@notifee/react-native';
import { API_BASE, API_BASE_USER } from '../constants/api';
import { session } from './LoginScreen';
import { useActiveNav } from '../context/ActiveNavContext';
import SignaturePad from '../components/SignaturePad';
import AppFooter from '../components/AppFooter';

type DeliveryType = 'delivered' | 'partial' | 'undelivered';

const STATUS_CONFIG = {
  delivered: { label: 'Delivered', color: '#10B981', bg: '#ecfdf5', border: '#10B981', menuKey: 'drs_status_delivered' },
  partial: { label: 'Part Delivery', color: '#F59E0B', bg: '#fffbeb', border: '#F59E0B', menuKey: 'drs_status_partial' },
  undelivered: { label: 'Undelivered', color: '#EF4444', bg: '#fef2f2', border: '#EF4444', menuKey: 'drs_status_undelivered' },
};

interface ReasonItem {
  codeTypeId: number;
  reasonId: number;
  reasonLabel: string;
}

interface DrsPartItem {
  invoiceId: number;
  partId: number;
  partName: string;
  totalQty: number;
  deliveredSoFar: number;
  remainingQty: number;
  isFullyDelivered: boolean;
  partAmount: number;
  isCod: boolean;
  dktFreight?: number;
  dktBrokerage?: number;
}

export default function DrsUpdateStatusScreen({ navigation, route }: any) {
  const {
    drsId, drsNo,
    docketId, docketNo, docketSuffix,
    packages = 1, hasParts = 0, consigneeName = '',
    consigneeAddress = '', consigneeCity = '', consigneePincode = '',
    consigneeMobileNo = '',
    origin = '', destination = '',
    vehicleNo = '', driverName = '', routeName = '',
    totalActualWeight = 0, actualWeight = 0,
    latitude: targetLat, longitude: targetLon,
  } = route.params || {};

  const [deliveryType, setDeliveryType] = useState<DeliveryType>('delivered');
  const [deliveredPkgs, setDeliveredPkgs] = useState(packages > 0 ? packages : 1);
  const [rcvName, setRcvName] = useState('');
  const [remark, setRemark] = useState('');
  const [partReasonKey, setPartReasonKey] = useState<string | null>(null);
  const [undelReasonKey, setUndelReasonKey] = useState<string | null>(null);
  const [podBase64, setPodBase64] = useState<string | null>(null);
  const [deliveredPhotoBase64, setDeliveredPhotoBase64] = useState<string | null>(null);
  const [partialPhotoBase64, setPartialPhotoBase64] = useState<string | null>(null);
  const [undeliveredPhotoBase64, setUndeliveredPhotoBase64] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [signatureBase64, setSignatureBase64] = useState<string | null>(null);
  const [showSigPad, setShowSigPad] = useState(false);
  const { activeTrip, stopTrip, reasons, loadingGlobalData: fetchingReasons, menuAccess, isMenuVisible, isPhotoVisible, isPhotoRequired } = useActiveNav();
  const partReasons = reasons ? reasons.filter(r => r.codeTypeId === 40 || r.codeTypeId === 41) : [];
  const undelReasons = reasons ? reasons.filter(r => r.codeTypeId === 42) : [];
  const [isRto, setIsRto] = useState(false);
  const [lastLocation, setLastLocation] = useState<{lat: number, lon: number} | null>(null);
  const insets = useSafeAreaInsets();

  // Part-level delivery state
  const [docketParts, setDocketParts] = useState<DrsPartItem[]>([]);
  const [partDeliveries, setPartDeliveries] = useState<Record<string, string>>({});

  // Confirmation Modal State
  const [showConfirm, setShowConfirm] = useState(false);
  const animScale = React.useRef(new Animated.Value(0)).current;
  const floatAnim = React.useRef(new Animated.Value(0)).current;

  // Pre-fetch location on mount using network first (fast), GPS as fallback
  const fetchCurrentLocation = (): Promise<{lat: number, lon: number} | null> => {
    return new Promise((resolve) => {
      // Try network/cell location first — fast and reliable
      Geolocation.getCurrentPosition(
        (pos) => resolve({ lat: pos.coords.latitude, lon: pos.coords.longitude }),
        () => {
          // Fallback: try with full GPS
          Geolocation.getCurrentPosition(
            (pos) => resolve({ lat: pos.coords.latitude, lon: pos.coords.longitude }),
            (err) => { console.warn('GPS fallback err:', err); resolve(null); },
            { enableHighAccuracy: true, timeout: 20000, maximumAge: 60000 }
          );
        },
        { enableHighAccuracy: false, timeout: 10000, maximumAge: 60000 }
      );
    });
  };

  React.useEffect(() => {
    if (docketId) fetchDocketParts();
    requestAppPermissions();
    
    // Auto-select first allowed tab
    const allTypes = (Object.keys(STATUS_CONFIG) as DeliveryType[]);
    const firstAllowed = allTypes.find(key => isMenuVisible(STATUS_CONFIG[key].menuKey));
    if (firstAllowed) setDeliveryType(firstAllowed);

    // Pre-fetch location in background
    fetchCurrentLocation().then(loc => { if (loc) setLastLocation(loc); });
  }, [menuAccess]); // Re-run if permissions load later

  const requestAppPermissions = async () => {
    if (Platform.OS === 'android') {
      try {
        const granted = await PermissionsAndroid.requestMultiple([
          PermissionsAndroid.PERMISSIONS.ACCESS_FINE_LOCATION,
          PermissionsAndroid.PERMISSIONS.CAMERA,
        ]);
        if (granted['android.permission.ACCESS_FINE_LOCATION'] !== PermissionsAndroid.RESULTS.GRANTED) {
          Alert.alert('Permission Denied', 'Location access is required for status updates.');
        }
      } catch (err) {
        console.warn(err);
      }
    }
  };




  const fetchDocketParts = async () => {
    if (!session.accessToken) {
      console.warn('fetchDocketParts aborted: missing accessToken');
      return;
    }
    try {
      const res = await fetch(`${API_BASE}/drs/parts/${docketId}`, {
        headers: { 'Authorization': `Bearer ${session.accessToken}` }
      });
      const json = await res.json();
      if (json.isSuccess && json.data) {
        console.log('--- DOCKET PARTS DATA ---', json.data);
        const parts: DrsPartItem[] = json.data;
        setDocketParts(parts);
        // Pre-fill quantities to remaining (user can reduce)
        const init: Record<string, string> = {};
        parts.forEach(p => {
          if (!p.isFullyDelivered)
            init[`${p.invoiceId}_${p.partId}`] = String(p.remainingQty > 0 ? p.remainingQty : 0);
        });
        setPartDeliveries(init);
      }
    } catch (e) {
      console.warn('Failed to fetch docket parts', e);
    }
  };

  const cfg = STATUS_CONFIG[deliveryType];

  const capturePhoto = () => {
    ImagePicker.launchCamera({ mediaType: 'photo', quality: 0.6, includeBase64: true }, (r) => {
      if (r.didCancel || r.errorCode) return;
      const a = r.assets?.[0];
      if (a?.base64) setPodBase64(`data:image/jpeg;base64,${a.base64}`);
    });
  };

  const captureDeliveredPhoto = () => {
    ImagePicker.launchCamera({ mediaType: 'photo', quality: 0.6, includeBase64: true }, (r) => {
      if (r.didCancel || r.errorCode) return;
      const a = r.assets?.[0];
      if (a?.base64) setDeliveredPhotoBase64(`data:image/jpeg;base64,${a.base64}`);
    });
  };

  const capturePartialPhoto = () => {
    ImagePicker.launchCamera({ mediaType: 'photo', quality: 0.6, includeBase64: true }, (r) => {
      if (r.didCancel || r.errorCode) return;
      const a = r.assets?.[0];
      if (a?.base64) setPartialPhotoBase64(`data:image/jpeg;base64,${a.base64}`);
    });
  };

  const captureUndeliveredPhoto = () => {
    ImagePicker.launchCamera({ mediaType: 'photo', quality: 0.6, includeBase64: true }, (r) => {
      if (r.didCancel || r.errorCode) return;
      const a = r.assets?.[0];
      if (a?.base64) setUndeliveredPhotoBase64(`data:image/jpeg;base64,${a.base64}`);
    });
  };

  const adjustCount = (d: number) =>
    setDeliveredPkgs((p: number) => Math.max(1, Math.min(packages - 1, p + d)));

  const handleCountInput = (v: string) => {
    const n = parseInt(v, 10);
    setDeliveredPkgs(isNaN(n) ? 1 : Math.max(1, Math.min(packages - 1, n)));
  };

  const hasPartsParam = route.params?.hasParts === 1;
  const isPartsActive = hasPartsParam || docketParts.length > 0;
  const computedDeliveredPkgs = isPartsActive 
    ? docketParts.reduce((sum, p) => sum + (parseFloat(partDeliveries[`${p.invoiceId}_${p.partId}`] || '0') || 0), 0)
    : deliveredPkgs;
  
  const getDistance = (lat1: number, lon1: number, lat2: number, lon2: number) => {
    const R = 6371e3; // metres
    const φ1 = lat1 * Math.PI / 180;
    const φ2 = lat2 * Math.PI / 180;
    const Δφ = (lat2 - lat1) * Math.PI / 180;
    const Δλ = (lon2 - lon1) * Math.PI / 180;

    const a = Math.sin(Δφ / 2) * Math.sin(Δφ / 2) +
            Math.cos(φ1) * Math.cos(φ2) *
            Math.sin(Δλ / 2) * Math.sin(Δλ / 2);
    const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

    return R * c; // in metres
  };

  const triggerConfirm = async () => {
    // Run form validations first (before any async work)
    if (deliveryType === 'partial') {
      if (!computedDeliveredPkgs || computedDeliveredPkgs <= 0) { Alert.alert('Validation', 'Enter delivered packages.'); return; }
      if (!isPartsActive && computedDeliveredPkgs >= packages) { Alert.alert('Validation', `Must be less than total (${packages}).`); return; }
    }
    if (deliveryType === 'partial' && !partReasonKey) {
      Alert.alert('Validation Error', 'Please select a reason for Part Delivery.');
      return;
    }
    if (deliveryType === 'undelivered' && !undelReasonKey) {
      Alert.alert('Validation Error', 'Please select an Undelivered reason.');
      return;
    }
    if (deliveryType !== 'undelivered' && !rcvName.trim()) { Alert.alert('Validation', 'Enter the Receiver Name.'); return; }

    // Photo validations using our new isPhotoRequired helper
    if (deliveryType === 'delivered') {
      if (isPhotoRequired('drs_delivered_photo') && !deliveredPhotoBase64) {
        Alert.alert('Validation Error', 'Please upload a Delivered photo before submitting.');
        return;
      }
    } else if (deliveryType === 'partial') {
      if (isPhotoRequired('drs_partial_photo') && !partialPhotoBase64) {
        Alert.alert('Validation Error', 'Please upload a Part Delivery photo before submitting.');
        return;
      }
    } else if (deliveryType === 'undelivered') {
      if (isPhotoRequired('drs_undelivered_photo') && !undeliveredPhotoBase64) {
        Alert.alert('Validation Error', 'Please upload an Undelivered photo before submitting.');
        return;
      }
    }

    // Tab-wise Geofencing logic (delivered_geofencing, partial_geofencing, undelivered_geofencing)
    const checkKey = `${deliveryType}_geofencing`;
    
    if (isMenuVisible(checkKey)) {
      const geoAccess = menuAccess.find((a: any) => a.MenuKey === checkKey || a.menuKey === checkKey);
      const allowedDist = geoAccess?.AllowedDistance || geoAccess?.allowedDistance || 500;
      const tLat = parseFloat(targetLat || '0');
      const tLon = parseFloat(targetLon || '0');

      if (!isNaN(tLat) && !isNaN(tLon) && tLat !== 0 && tLon !== 0) {
        // Use pre-fetched location if available, otherwise fetch right now
        let currentLocation = lastLocation;
        if (!currentLocation) {
          setSubmitting(true);
          currentLocation = await fetchCurrentLocation();
          setSubmitting(false);

          if (!currentLocation) {
            Alert.alert('Location Error', 'Could not get your GPS location. Make sure location permission is granted for this app in Settings.');
            return;
          }
          setLastLocation(currentLocation);
        }

        const dist = getDistance(currentLocation.lat, currentLocation.lon, tLat, tLon);
        console.log(`[GEOFENCE] Distance to consignee: ${dist.toFixed(2)}m. Allowed: ${allowedDist}m`);

        if (dist > allowedDist) {
          Alert.alert(
            'Geofencing Alert',
            `You are ${dist.toFixed(0)}m away from the delivery location. You must be within ${allowedDist}m to update status.`
          );
          return;
        }
      }
    }

    setShowConfirm(true);
    animScale.setValue(0);
    Animated.spring(animScale, {
      toValue: 1,
      useNativeDriver: true,
      bounciness: 12,
      speed: 14
    }).start();

    Animated.loop(
      Animated.sequence([
        Animated.timing(floatAnim, { toValue: 1, duration: 1500, easing: Easing.inOut(Easing.ease), useNativeDriver: true }),
        Animated.timing(floatAnim, { toValue: 0, duration: 1500, easing: Easing.inOut(Easing.ease), useNativeDriver: true }),
      ])
    ).start();
  };

  const executeSubmit = async () => {
    setShowConfirm(false);
    setSubmitting(true);

    // 2. Prepare Data
    const now = new Date();
    const deliveredPackagesVal =
          deliveryType === 'delivered' ? packages :
            deliveryType === 'partial' ? computedDeliveredPkgs : 0;
    
    const parsedPartReasonId = partReasonKey ? parseInt(partReasonKey.split('_')[1], 10) : null;
    const parsedUndelReasonId = undelReasonKey ? parseInt(undelReasonKey.split('_')[1], 10) : null;

    // Get dynamic action photo based on tab
    let actionPhotoBase64: string | null = null;
    let actionPhotoType: string | null = null;

    if (deliveryType === 'delivered') {
      actionPhotoBase64 = deliveredPhotoBase64;
      actionPhotoType = 'Delivered';
    } else if (deliveryType === 'partial') {
      actionPhotoBase64 = partialPhotoBase64;
      actionPhotoType = 'PartDelivery';
    } else if (deliveryType === 'undelivered') {
      actionPhotoBase64 = undeliveredPhotoBase64;
      actionPhotoType = 'Undelivered';
    }

    const basePayload = {
      drsId, drsNo, updateBy: session.userId ? parseInt(session.userId, 10) : 0, endKm: 0,
      docketDetails: [{
        docketId, docketNo, docketSuffix: docketSuffix || '',
        isDelivered: deliveryType === 'delivered',
        deliveryDateTime: now.toISOString(),
        deliveryTime: now.toTimeString().slice(0, 8),
        pendingPackages: packages - deliveredPackagesVal,
        deliveredPackages: deliveredPackagesVal,
        receiverName: rcvName.trim() || null,
        partDeliveryReasonId: deliveryType === 'partial' ? parsedPartReasonId : null,
        lateDeliveryReasonId: null,
        undeliveredReasonId: deliveryType === 'undelivered' ? parsedUndelReasonId : null,
        remark: remark.trim() || null,
        isRto: deliveryType !== 'delivered' ? isRto : false,
        isChecked: true,
        amountCollected: grandTotal,
        driverName: driverName,
        driverPhone: null,
        vehicleNo: vehicleNo,
        updateSource: 'MOBILE APP',
        actionPhotoBase64: actionPhotoBase64 || null,
        actionPhotoType: actionPhotoType || null,
        partDeliveries: deliveryType === 'delivered'
          ? docketParts.map(p => ({
            InvoiceId: p.invoiceId,
            PartId: p.partId,
            PartName: p.partName,
            TotalQty: p.totalQty,
            DeliveredQty: p.totalQty,
            CollectedAmount: (p.partAmount || 0) * p.remainingQty
          }))
          : deliveryType === 'partial'
            ? docketParts
              .filter(p => !p.isFullyDelivered)
              .map(p => {
                const deliveredQty = parseFloat(partDeliveries[`${p.invoiceId}_${p.partId}`] || '0') || 0;
                const unitPrice = p.partAmount || 0;
                const collectedAmount = unitPrice * deliveredQty;
                return {
                  InvoiceId: p.invoiceId,
                  PartId: p.partId,
                  PartName: p.partName,
                  TotalQty: p.totalQty,
                  DeliveredQty: deliveredQty,
                  CollectedAmount: collectedAmount,
                };
              })
            : null,
      }],
    };

    // SYNC PAYLOAD (Status + POD + Action Photo)
    const syncPayload = {
      ...basePayload,
      docketDetails: [{
        ...basePayload.docketDetails[0],
        documentBase64: podBase64 || null,
        documentName: podBase64 ? `pod_${docketNo}_${Date.now()}.jpg` : null,
        signatureBase64: null,
        signatureName: null,
        latitude: lastLocation?.lat || 0,
        longitude: lastLocation?.lon || 0,
      }]
    };

    // ASYNC PAYLOAD (Signature + Coordinates)
    const asyncPayload = {
      ...basePayload,
      docketDetails: [{
        ...basePayload.docketDetails[0],
        documentBase64: null,
        documentName: null,
        actionPhotoBase64: null,
        actionPhotoType: null,
        signatureBase64: signatureBase64 || null,
        signatureName: signatureBase64 ? `sig_${docketNo}_${Date.now()}.jpg` : null,
        latitude: lastLocation?.lat || 0,
        longitude: lastLocation?.lon || 0,
      }]
    };

    try {
      console.log('--- STARTING SYNC SUBMISSION (Status + POD) ---');
      const res = await fetch(`${API_BASE}/drs/update-status`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${session.accessToken || ''}` },
        body: JSON.stringify(syncPayload),
      });

      const data = await res.json();
      if (!data.isSuccess) {
        setSubmitting(false);
        Alert.alert('Sync Submission Failed', data.message || 'Unknown error');
        return;
      }

      console.log('--- SYNC SUCCESS. STARTING ASYNC BACKGROUND (Sig + Coords) ---');
      runBackgroundSubmission(asyncPayload);
      
      setSubmitting(false);
      navigation.replace('TrackDocketDetail', {
        docketNo,
        origin,
        destination,
        consignee: consigneeName
      });

    } catch (err: any) {
      setSubmitting(false);
      console.error('Sync Submission Error:', err);
      Alert.alert('Connection Error', err.message || 'Failed to connect to server');
    }
  };

  const runBackgroundSubmission = async (payload: any) => {
    const channelId = await notifee.createChannel({
      id: 'delivery_updates',
      name: 'Delivery Status Updates',
      importance: AndroidImportance.HIGH,
    });

    const notificationId = `async_${docketNo}`;
    
    try {
      await notifee.displayNotification({
        id: notificationId,
        title: '⏳ Finalizing Update...',
        body: `Sending coordinates and signature for ${docketNo}`,
        android: {
          channelId,
          ongoing: true,
          asForegroundService: true,
          smallIcon: 'ic_launcher',
          progress: { max: 10, current: 0, indeterminate: true },
        },
      });

      const res = await fetch(`${API_BASE}/drs/update-status`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${session.accessToken || ''}` },
        body: JSON.stringify(payload),
      });

      const data = await res.json();
      if (data.isSuccess) {
        await notifee.displayNotification({
          id: notificationId,
          title: '✅ Update Complete',
          body: `Signature and location saved for ${docketNo}`,
          android: { channelId, smallIcon: 'ic_launcher', ongoing: false, asForegroundService: false },
        });

        if (activeTrip && activeTrip.docketId === docketId) {
          stopTrip(session.userId);
        }
      } else {
        await notifee.displayNotification({
          id: notificationId,
          title: '❌ Async Update Failed',
          body: `Error for ${docketNo}: ${data.message || 'Unknown error'}`,
          android: { channelId, smallIcon: 'ic_launcher', ongoing: false, asForegroundService: false },
        });
      }
    } catch (err: any) {
      console.error('BG Async Submission Error:', err);
      await notifee.displayNotification({
        id: notificationId,
        title: '⚠️ Connection Error',
        body: `Failed to upload extras for ${docketNo}.`,
        android: { channelId, smallIcon: 'ic_launcher', ongoing: false, asForegroundService: false },
      });
    }
  };

  const routeDisplay = origin && destination ? `${origin} → ${destination}` : (routeName || '—');

  const firstPart = docketParts[0];
  const dktFreightTotal = firstPart?.dktFreight || 0;
  const dktBrokerageTotal = firstPart?.dktBrokerage || 0;
  const totalDktPkgUnits = packages || 1;

  const itemTotal = deliveryType === 'delivered'
    ? docketParts.reduce((sum, p) => {
        if (!p.partAmount || p.totalQty <= 0) return sum;
        return sum + ((p.partAmount || 0) * p.remainingQty);
      }, 0)
    : deliveryType === 'partial'
      ? docketParts.reduce((sum, p) => {
        if (!p.partAmount || p.totalQty <= 0) return sum;
        const delivering = parseFloat(partDeliveries[`${p.invoiceId}_${p.partId}`] || '0') || 0;
        return sum + ((p.partAmount || 0) * delivering);
      }, 0)
      : 0;

  const currentDeliveringPkgUnits = deliveryType === 'delivered'
    ? docketParts.reduce((sum, p) => sum + p.remainingQty, 0)
    : (deliveryType === 'partial' ? computedDeliveredPkgs : 0);

  const allocatedFreight = (dktFreightTotal / totalDktPkgUnits) * currentDeliveringPkgUnits;
  const allocatedBrokerage = (dktBrokerageTotal / totalDktPkgUnits) * currentDeliveringPkgUnits;
  const grandTotal = itemTotal + allocatedFreight + allocatedBrokerage;

  return (
    <View style={[styles.safe, { paddingTop: Platform.OS === 'android' ? (StatusBar.currentHeight || 0) : 0 }]}>
      <StatusBar barStyle="light-content" backgroundColor="#0A4A32" translucent={true} />

      {/* Header */}
      <View style={styles.header}>
        <TouchableOpacity onPress={() => navigation.goBack()} style={styles.backBtn}>
          <Text style={styles.backBtnText}>✕</Text>
        </TouchableOpacity>
        <View>
          <Text style={styles.headerTitle}>Update Delivery Status</Text>
          <Text style={styles.headerSub}>{docketNo}{(docketSuffix && docketSuffix !== '.') ? ` | ${docketSuffix}` : ''}</Text>
        </View>
      </View>

      <ScrollView 
        contentContainerStyle={[styles.body, { paddingBottom: Math.max(80, 60 + insets.bottom + (Platform.OS === 'android' ? 24 : 0)) }]} 
        keyboardShouldPersistTaps="handled" 
        showsVerticalScrollIndicator={false}
      >
        {/* Compact Info Card */}
        <View style={styles.infoCard}>
          <View style={{ marginBottom: 16 }}>
            <Text style={styles.sectionTitle}>CONSIGNEE DETAILS</Text>
            <Text style={styles.infoValue}>{consigneeName || '—'}</Text>
          </View>
          
          <View style={styles.infoGrid}>
            <View style={{ marginBottom: 10 }}>
              <Text style={styles.infoLabel}>Delivery Address</Text>
              <Text style={[styles.infoValue, { fontSize: 13, color: '#475569', fontWeight: '500' }]}>
                {[consigneeAddress, consigneeCity, consigneePincode].filter(Boolean).join(', ') || 'Address not available'}
              </Text>
            </View>
            
            <View style={styles.infoRowSplit}>
              <InfoRow label={isPartsActive ? "Total Box" : "Total Pkgs"} value={String(packages)} flex={1} />
              <InfoRow label="Actual Weight" value={actualWeight > 0 ? `${actualWeight} kg` : '—'} flex={1} />
              
              {consigneeMobileNo ? (
                <View style={{ flex: 1.2, alignItems: 'flex-end', justifyContent: 'center' }}>
                  <TouchableOpacity
                    style={[styles.callBtn, { paddingVertical: 4, paddingHorizontal: 10 }]}
                    onPress={() => Linking.openURL(`tel:${consigneeMobileNo}`)}
                    activeOpacity={0.7}
                  >
                    <Text style={styles.callBtnIcon}>📞</Text>
                    <Text style={styles.callBtnText}>Call</Text>
                  </TouchableOpacity>
                  <Text style={[styles.phoneLabel, { marginTop: 2 }]}>{consigneeMobileNo}</Text>
                </View>
              ) : null}
            </View>
          </View>
        </View>

        {/* Status Selection */}
        <Text style={styles.sectionTitleLabel}>SELECT STATUS</Text>
        <View style={styles.statusRow}>
          {(Object.keys(STATUS_CONFIG) as DeliveryType[]).filter(key => isMenuVisible(STATUS_CONFIG[key].menuKey)).map(key => {
            const c = STATUS_CONFIG[key];
            const selected = deliveryType === key;
            return (
              <TouchableOpacity
                key={key}
                style={[
                  styles.statusBtn,
                  selected && {
                    backgroundColor: c.bg,
                    borderColor: c.border,
                    borderWidth: 2,
                  },
                ]}
                onPress={() => setDeliveryType(key)}
                activeOpacity={0.7}
              >
                <View style={[styles.radioOuter, selected && { borderColor: c.color }]}>
                  {selected && <View style={[styles.radioInner, { backgroundColor: c.color }]} />}
                </View>
                <Text style={[styles.statusLabel, selected && { color: c.color, fontWeight: '700' }]}>
                  {c.label}
                </Text>
              </TouchableOpacity>
            );
          })}
          {menuAccess.length > 0 && !(Object.keys(STATUS_CONFIG) as DeliveryType[]).some(key => isMenuVisible(STATUS_CONFIG[key].menuKey)) && (
            <View style={{ flex: 1, padding: 20, alignItems: 'center' }}>
              <Text style={{ color: '#EF4444', fontWeight: 'bold' }}>No access to update status.</Text>
            </View>
          )}
        </View>

        {/* Render Parts List independent of status (hidden for undelivered) */}
        {docketParts.length > 0 && (deliveryType === 'partial' || deliveryType === 'delivered') && (
          <View style={styles.formContainer}>
            <View style={styles.formSection}>
              <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 8 }}>
                <Text style={styles.inputLabel}>Invoice Parts Overview</Text>
                <Text style={{ fontSize: 13, fontWeight: '700', color: '#16A34A' }}>
                  Total: ₹{docketParts.reduce((sum, p) => sum + ((p.partAmount || 0) * p.totalQty), 0).toFixed(2)}
                </Text>
              </View>
              {docketParts.map((p, index) => {
                const key = `${p.invoiceId}_${p.partId}`;
                // Disable inputs if fully delivered before, or if user is marking the entire docket as Delivered now.
                const disabled = p.isFullyDelivered || deliveryType === 'delivered';

                return (
                  <View key={key}>
                    <View style={[
                      styles.partRow,
                      disabled && { opacity: 0.45, backgroundColor: '#F1F5F9' },
                    ]}>
                      <View style={{ flex: 1 }}>
                        <Text style={styles.partName} numberOfLines={1}>{p.partName}</Text>
                        <Text style={styles.partSub}>
                          Qty: {p.totalQty} | Rem: {p.remainingQty}
                        </Text>
                        <View style={{ flexDirection: 'row', gap: 10, marginTop: 2 }}>
                          <Text style={{ fontSize: 11, color: '#64748b', fontWeight: '500' }}>
                            Unit: ₹{(p.partAmount || 0).toFixed(2)}
                          </Text>
                        </View>
                        {p.isFullyDelivered && <Text style={styles.partFullBadge}>✓ Fully Delivered</Text>}
                        {(deliveryType === 'delivered' && !p.isFullyDelivered) && <Text style={[styles.partFullBadge, { backgroundColor: '#e0f2fe', color: '#0369a1' }]}>Delivering: {p.remainingQty}</Text>}
                      </View>

                      {/* Only show stepper input when Partial mode and not fully completed */}
                      {!disabled && (
                        <View style={styles.partQtyContainer}>
                          <TouchableOpacity
                            style={styles.partQtyBtn}
                            onPress={() => {
                              const cur = parseFloat(partDeliveries[key] || '0') || 0;
                              if (cur > 0)
                                setPartDeliveries(prev => ({ ...prev, [key]: String(Math.max(0, cur - 1)) }));
                            }}
                          >
                            <Text style={styles.partQtyBtnText}>−</Text>
                          </TouchableOpacity>
                          <TextInput
                            style={styles.partQtyInput}
                            keyboardType="numeric"
                            value={partDeliveries[key] ?? '0'}
                            onChangeText={v => {
                              const n = parseFloat(v) || 0;
                              const clamped = Math.min(n, p.remainingQty);
                              setPartDeliveries(prev => ({ ...prev, [key]: String(clamped) }));
                            }}
                          />
                          <TouchableOpacity
                            style={styles.partQtyBtn}
                            onPress={() => {
                              const cur = parseFloat(partDeliveries[key] || '0') || 0;
                              if (cur < p.remainingQty)
                                setPartDeliveries(prev => ({ ...prev, [key]: String(Math.min(p.remainingQty, cur + 1)) }));
                            }}
                          >
                            <Text style={styles.partQtyBtnText}>+</Text>
                          </TouchableOpacity>
                        </View>
                      )}
                    </View>
                    {(!p.isFullyDelivered && (p.partAmount || 0) > 0) && (
                      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginTop: 4, marginBottom: 8 }}>
                        <Text style={{ fontSize: 11, color: '#065f46', fontWeight: '700' }}>
                          Total: ₹{((p.partAmount || 0) * p.remainingQty).toFixed(2)}
                        </Text>
                        {(!disabled) ? (
                          <Text style={{ fontSize: 11, color: '#16A085', fontWeight: '600' }}>
                            + Rs. {((parseFloat(partDeliveries[key] || '0') || 0) * (p.partAmount || 0)).toFixed(2)} to collect
                          </Text>
                        ) : (deliveryType === 'delivered') ? (
                          <Text style={{ fontSize: 11, color: '#16A085', fontWeight: '600' }}>
                            + Rs. {((p.partAmount || 0) * p.remainingQty).toFixed(2)} to collect
                          </Text>
                        ) : <View />}
                      </View>
                    )}
                  </View>
                );
              })}
            </View>
          </View>
        )}

        {/* Conditional Sections */}
        <View style={styles.formContainer}>

          {deliveryType === 'partial' && (
            <View style={styles.formSection}>
              <Text style={[styles.inputLabel, { textAlign: 'center', fontSize: 14, marginBottom: 12 }]}>{isPartsActive ? 'Delivered Boxes' : 'Delivered Packages'}</Text>
              <View style={styles.counterContainer}>
                <View style={styles.counterRow}>
                  <TouchableOpacity 
                    style={[styles.counterBtn, isPartsActive && { opacity: 0.5 }]} 
                    disabled={isPartsActive} 
                    onPress={() => adjustCount(-1)}>
                    <Text style={styles.counterBtnText}>−</Text>
                  </TouchableOpacity>
                  <TextInput
                    style={[styles.counterInput, isPartsActive && { backgroundColor: '#f3f4f6', color: '#9ca3af' }]}
                    keyboardType="numeric"
                    value={String(computedDeliveredPkgs)}
                    onChangeText={handleCountInput}
                    editable={!isPartsActive}
                  />
                  <TouchableOpacity 
                    style={[styles.counterBtn, isPartsActive && { opacity: 0.5 }]} 
                    disabled={isPartsActive} 
                    onPress={() => adjustCount(1)}>
                    <Text style={styles.counterBtnText}>+</Text>
                  </TouchableOpacity>
                </View>
                <Text style={styles.counterTotal}>{isPartsActive ? `out of ${packages} boxes` : `out of ${packages} total packages`}</Text>
              </View>

              <Text style={[styles.inputLabel, { marginTop: 16 }]}>Part Delivery Reason *</Text>
              {fetchingReasons ? <ActivityIndicator size="small" color="#F59E0B" /> : (
                <View style={styles.chipContainer}>
                  {partReasons.map(r => {
                    const rKey = `${r.codeTypeId}_${r.reasonId}`;
                    return (
                      <TouchableOpacity
                        key={rKey}
                        style={[styles.chip, partReasonKey === rKey && { backgroundColor: '#F59E0B', borderColor: '#F59E0B' }]}
                        onPress={() => setPartReasonKey(rKey)}
                      >
                        <Text style={[styles.chipText, partReasonKey === rKey && { color: '#fff' }]}>{r.reasonLabel}</Text>
                      </TouchableOpacity>
                    );
                  })}
                </View>
              )}
            </View>
          )}

          {deliveryType === 'undelivered' && (
            <>
              <View style={styles.formSection}>
                <Text style={styles.inputLabel}>Undelivered Reason *</Text>
                {fetchingReasons ? <ActivityIndicator size="small" color="#EF4444" /> : (
                  <View style={styles.chipContainer}>
                    {undelReasons.map(r => {
                      const rKey = `${r.codeTypeId}_${r.reasonId}`;
                      return (
                        <TouchableOpacity
                          key={rKey}
                          style={[styles.chip, undelReasonKey === rKey && { backgroundColor: '#EF4444', borderColor: '#EF4444' }]}
                          onPress={() => setUndelReasonKey(rKey)}
                        >
                          <Text style={[styles.chipText, undelReasonKey === rKey && { color: '#fff' }]}>{r.reasonLabel}</Text>
                        </TouchableOpacity>
                      );
                    })}
                  </View>
                )}
              </View>

              {isPhotoVisible('drs_undelivered_photo') && (
                <View style={styles.formSection}>
                  <Text style={[styles.inputLabel, { color: '#EF4444' }]}>📸 Undelivered Photo</Text>
                  <TouchableOpacity 
                    style={[styles.photoBtn, { borderColor: '#EF4444', borderStyle: 'dashed' }, undeliveredPhotoBase64 && { backgroundColor: '#fef2f2' }]} 
                    onPress={captureUndeliveredPhoto}
                  >
                    <Text style={[styles.photoBtnText, { color: '#EF4444', fontWeight: 'bold' }]}>
                      {undeliveredPhotoBase64 ? '🔄 Retake Undelivered Photo' : '📸 Capture Undelivered Photo'}
                    </Text>
                  </TouchableOpacity>
                  {undeliveredPhotoBase64 && (
                    <View style={styles.podPreviewContainer}>
                      <Image source={{ uri: undeliveredPhotoBase64 }} style={styles.podPreviewImage} resizeMode="contain" />
                      <TouchableOpacity 
                        style={{ position: 'absolute', top: -5, right: -5, backgroundColor: '#EF4444', borderRadius: 12, width: 24, height: 24, alignItems: 'center', justifyContent: 'center' }}
                        onPress={() => setUndeliveredPhotoBase64(null)}
                      >
                        <Text style={{ color: '#fff', fontSize: 14, fontWeight: '700' }}>×</Text>
                      </TouchableOpacity>
                    </View>
                  )}
                </View>
              )}
            </>
          )}

          {/* RTO Toggle — visible for Part Delivery and Undelivered */}
          {deliveryType !== 'delivered' && (
            <TouchableOpacity
              style={[
                styles.rtoToggleRow,
                isRto && { backgroundColor: '#FEE2E2', borderColor: '#EF4444' },
              ]}
              onPress={() => setIsRto((prev: boolean) => !prev)}
              activeOpacity={0.8}
            >
              <View style={[styles.rtoCheckbox, isRto && { backgroundColor: '#EF4444', borderColor: '#EF4444' }]}>
                {isRto && <Text style={{ color: '#fff', fontSize: 13, fontWeight: '700' }}>✓</Text>}
              </View>
              <View style={{ flex: 1, marginLeft: 12 }}>
                <Text style={[styles.rtoToggleLabel, isRto && { color: '#EF4444' }]}>Mark as RTO</Text>
                <Text style={styles.rtoToggleSubLabel}>Package will return to origin</Text>
              </View>
            </TouchableOpacity>
          )}

          {deliveryType !== 'undelivered' && (
            <View style={styles.formSection}>
              <Text style={styles.inputLabel}>Receiver Name *</Text>
              <TextInput
                style={styles.textInput}
                placeholder="Enter receiver's name"
                value={rcvName}
                onChangeText={setRcvName}
              />
              <Text style={[styles.inputLabel, { marginTop: 16 }]}>POD Photo</Text>
              <TouchableOpacity style={styles.photoBtn} onPress={capturePhoto}>
                <Text style={styles.photoBtnText}>{podBase64 ? 'Retake Photo' : 'Capture Photo'}</Text>
              </TouchableOpacity>
              {podBase64 && (
                <View style={styles.podPreviewContainer}>
                  <Image source={{ uri: podBase64 }} style={styles.podPreviewImage} resizeMode="contain" />
                  <Text style={styles.photoSuccessText}>Photo attached successfully</Text>
                </View>
              )}

              {/* DEDICATED Delivered Photo Section */}
              {deliveryType === 'delivered' && isPhotoVisible('drs_delivered_photo') && (
                <>
                  <Text style={[styles.inputLabel, { marginTop: 16, color: '#10B981' }]}>📸 Delivered Photo</Text>
                  <TouchableOpacity 
                    style={[styles.photoBtn, { borderColor: '#10B981', borderStyle: 'dashed' }, deliveredPhotoBase64 && { backgroundColor: '#ecfdf5' }]} 
                    onPress={captureDeliveredPhoto}
                  >
                    <Text style={[styles.photoBtnText, { color: '#10B981', fontWeight: 'bold' }]}>
                      {deliveredPhotoBase64 ? '🔄 Retake Delivered Photo' : '📸 Capture Delivered Photo'}
                    </Text>
                  </TouchableOpacity>
                  {deliveredPhotoBase64 && (
                    <View style={styles.podPreviewContainer}>
                      <Image source={{ uri: deliveredPhotoBase64 }} style={styles.podPreviewImage} resizeMode="contain" />
                      <TouchableOpacity 
                        style={{ position: 'absolute', top: -5, right: -5, backgroundColor: '#EF4444', borderRadius: 12, width: 24, height: 24, alignItems: 'center', justifyContent: 'center' }}
                        onPress={() => setDeliveredPhotoBase64(null)}
                      >
                        <Text style={{ color: '#fff', fontSize: 14, fontWeight: '700' }}>×</Text>
                      </TouchableOpacity>
                    </View>
                  )}
                </>
              )}

              {/* DEDICATED Part Delivery Photo Section */}
              {deliveryType === 'partial' && isPhotoVisible('drs_partial_photo') && (
                <>
                  <Text style={[styles.inputLabel, { marginTop: 16, color: '#F59E0B' }]}>📸 Part Delivery Photo</Text>
                  <TouchableOpacity 
                    style={[styles.photoBtn, { borderColor: '#F59E0B', borderStyle: 'dashed' }, partialPhotoBase64 && { backgroundColor: '#fffbeb' }]} 
                    onPress={capturePartialPhoto}
                  >
                    <Text style={[styles.photoBtnText, { color: '#F59E0B', fontWeight: 'bold' }]}>
                      {partialPhotoBase64 ? '🔄 Retake Part Delivery Photo' : '📸 Capture Part Delivery Photo'}
                    </Text>
                  </TouchableOpacity>
                  {partialPhotoBase64 && (
                    <View style={styles.podPreviewContainer}>
                      <Image source={{ uri: partialPhotoBase64 }} style={styles.podPreviewImage} resizeMode="contain" />
                      <TouchableOpacity 
                        style={{ position: 'absolute', top: -5, right: -5, backgroundColor: '#EF4444', borderRadius: 12, width: 24, height: 24, alignItems: 'center', justifyContent: 'center' }}
                        onPress={() => setPartialPhotoBase64(null)}
                      >
                        <Text style={{ color: '#fff', fontSize: 14, fontWeight: '700' }}>×</Text>
                      </TouchableOpacity>
                    </View>
                  )}
                </>
              )}

              <Text style={[styles.inputLabel, { marginTop: 16 }]}>E-Signature</Text>
              <TouchableOpacity 
                style={[styles.photoBtn, signatureBase64 && { borderColor: '#10B981', backgroundColor: '#ecfdf5' }]} 
                onPress={() => setShowSigPad(true)}
              >
                <Text style={[styles.photoBtnText, signatureBase64 && { color: '#059669' }]}>
                  {signatureBase64 ? '✍️ Resign' : '✍️ Collect Signature'}
                </Text>
              </TouchableOpacity>
              {signatureBase64 && (
                <View style={[styles.podPreviewContainer, { height: 120, justifyContent: 'center' }]}>
                  <Image 
                    source={{ uri: signatureBase64 }} 
                    style={{ width: '100%', height: '100%' }} 
                    resizeMode="contain" 
                  />
                  <TouchableOpacity 
                    style={{ position: 'absolute', top: -10, right: -10, backgroundColor: '#EF4444', borderRadius: 12, width: 24, height: 24, alignItems: 'center', justifyContent: 'center' }}
                    onPress={() => setSignatureBase64(null)}
                  >
                    <Text style={{ color: '#fff', fontSize: 14, fontWeight: '700' }}>×</Text>
                  </TouchableOpacity>
                </View>
              )}
            </View>
          )}

          <View style={styles.formSection}>
            <Text style={styles.inputLabel}>Remark (Optional)</Text>
            <TextInput
              style={[styles.textInput, { height: 80, textAlignVertical: 'top' }]}
              placeholder="Add note..."
              value={remark}
              onChangeText={setRemark}
              multiline
            />
          </View>

        </View>

        {/* Zomato-style Payment Breakdown */}
        {grandTotal > 0 && deliveryType !== 'undelivered' && (
          <View style={styles.paymentSummaryCard}>
            <Text style={styles.paymentSummaryTitle}>Bill Details</Text>
            
            <View style={styles.paymentSummaryRow}>
              <Text style={styles.paymentSummaryLabel}>Items Total</Text>
              <Text style={styles.paymentSummaryValue}>₹{itemTotal.toFixed(2)}</Text>
            </View>

            {allocatedFreight > 0 && (
              <View style={styles.paymentSummaryRow}>
                <Text style={styles.paymentSummaryLabel}>Freight Charge{deliveryType === 'delivered' && currentDeliveringPkgUnits < packages ? ' (Rem.)' : ''}</Text>
                <Text style={styles.paymentSummaryValue}>₹{allocatedFreight.toFixed(2)}</Text>
              </View>
            )}

            {allocatedBrokerage > 0 && (
              <View style={styles.paymentSummaryRow}>
                <Text style={styles.paymentSummaryLabel}>Brokerage Charge{deliveryType === 'delivered' && currentDeliveringPkgUnits < packages ? ' (Rem.)' : ''}</Text>
                <Text style={styles.paymentSummaryValue}>₹{allocatedBrokerage.toFixed(2)}</Text>
              </View>
            )}

            <View style={styles.paymentSummaryDivider} />
            
            <View style={styles.paymentSummaryRow}>
              <Text style={[styles.paymentSummaryLabel, { fontWeight: '800', color: '#1E293B', fontSize: 16 }]}>Total Amount</Text>
              <Text style={[styles.paymentSummaryValue, { fontWeight: '800', color: '#059669', fontSize: 18 }]}>₹{grandTotal.toFixed(2)}</Text>
            </View>
            
            <Text style={styles.paymentSummaryFootnote}>Hand over collected amount to driver upon delivery</Text>
          </View>
        )}

        {/* Dynamic Submit Button */}
        <TouchableOpacity
          style={[
            styles.submitBtn,
            { backgroundColor: cfg.color },
            submitting && { opacity: 0.7 }
          ]}
          onPress={triggerConfirm}
          disabled={submitting}
        >
          {submitting ? (
            <ActivityIndicator color="#fff" />
          ) : (
            <Text style={styles.submitBtnText}>Submit {cfg.label}</Text>
          )}
        </TouchableOpacity>
      </ScrollView>

      <SignaturePad
        visible={showSigPad}
        onSave={(base64) => {
          setSignatureBase64(base64);
          setShowSigPad(false);
        }}
        onClose={() => setShowSigPad(false)}
      />

      <Modal transparent visible={showConfirm} animationType="fade" onRequestClose={() => setShowConfirm(false)}>
        <View style={styles.modalOverlay}>
          <Animated.View style={[styles.confirmCard, { transform: [{ scale: animScale }] }]}>
            
            {/* 3D-like Animated Characters using emojis and drop shadows */}
            <View style={styles.characterContainer}>
              <Animated.Text style={[styles.animChar, { transform: [{ translateY: floatAnim.interpolate({ inputRange: [0, 1], outputRange: [0, -10] }) }] }]}>
                🚚
              </Animated.Text>
              <Animated.Text style={[styles.animChar, { fontSize: 50, transform: [{ translateY: floatAnim.interpolate({ inputRange: [0, 1], outputRange: [-5, 5] }) }] }]}>
                📦
              </Animated.Text>
              <Animated.Text style={[styles.animChar, { transform: [{ translateY: floatAnim.interpolate({ inputRange: [0, 1], outputRange: [0, -12] }) }] }]}>
                ✨
              </Animated.Text>
            </View>

            <Text style={styles.confirmTitle}>Confirm Update</Text>
            <Text style={styles.confirmSub}>Are you sure you want to mark {docketNo} as <Text style={{ color: cfg.color, fontWeight: '700' }}>{cfg.label}</Text>?</Text>

            <View style={styles.confirmActions}>
              <TouchableOpacity style={styles.confirmCancelBtn} onPress={() => setShowConfirm(false)}>
                <Text style={styles.confirmCancelText}>Cancel</Text>
              </TouchableOpacity>
              <TouchableOpacity style={[styles.confirmOkBtn, { backgroundColor: cfg.color }]} onPress={executeSubmit}>
                <Text style={styles.confirmOkText}>Yes, Update It!</Text>
              </TouchableOpacity>
            </View>
          </Animated.View>
        </View>
      </Modal>
      <AppFooter />
    </View>
  );
}

function InfoRow({ label, value, flex }: { label: string; value: string, flex?: number }) {
  return (
    <View style={[{ marginBottom: 6 }, flex ? { flex } : {}]}>
      <Text style={styles.infoLabel}>{label}</Text>
      <Text style={styles.infoValue}>{value}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  safe: { flex: 1, backgroundColor: '#F8FAFC' },
  header: {
    backgroundColor: '#0A4A32',
    paddingHorizontal: 16,
    paddingVertical: 14,
    flexDirection: 'row',
    alignItems: 'center',
    paddingTop: 10,
  },
  backBtn: { marginRight: 16 },
  backBtnText: { color: '#fff', fontSize: 20, fontWeight: '600' },
  headerTitle: { color: '#fff', fontSize: 16, fontWeight: '600' },
  headerSub: { color: '#CBD5E1', fontSize: 13, marginTop: 2 },

  body: { padding: 16, paddingBottom: 40 },

  // Compact Info Card
  infoCard: {
    backgroundColor: '#fff',
    borderRadius: 8,
    padding: 14,
    marginBottom: 20,
    borderWidth: 1,
    borderColor: '#E2E8F0',
  },
  sectionTitle: { fontSize: 11, fontWeight: '700', color: '#64748B', marginBottom: 10, letterSpacing: 0.5 },
  infoGrid: { flexDirection: 'column' },
  infoRowSplit: { flexDirection: 'row', gap: 12 },
  infoLabel: { fontSize: 11, color: '#64748B', fontWeight: '500' },
  infoValue: { fontSize: 14, color: '#1E293B', fontWeight: '600', marginTop: 2 },
  callBtn: {
    backgroundColor: '#10B981',
    flexDirection: 'row',
    alignItems: 'center',
    paddingHorizontal: 12,
    paddingVertical: 6,
    borderRadius: 20,
    gap: 6,
  },
  callBtnIcon: { fontSize: 14 },
  callBtnText: { color: '#fff', fontSize: 13, fontWeight: '700' },
  phoneLabel: { color: '#64748B', fontSize: 11, fontWeight: '600', marginTop: 4 },

  modalOverlay: {
    flex: 1,
    backgroundColor: 'rgba(15, 23, 42, 0.6)',
    justifyContent: 'center',
    alignItems: 'center',
    padding: 20,
  },
  confirmCard: {
    backgroundColor: '#fff',
    width: '100%',
    borderRadius: 24,
    padding: 24,
    alignItems: 'center',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 10 },
    shadowOpacity: 0.15,
    shadowRadius: 20,
    elevation: 10,
  },
  characterContainer: {
    flexDirection: 'row',
    alignItems: 'flex-end',
    justifyContent: 'center',
    height: 80,
    marginBottom: 16,
    gap: 10,
  },
  animChar: {
    fontSize: 40,
    textShadowColor: 'rgba(0,0,0,0.15)',
    textShadowOffset: { width: 0, height: 4 },
    textShadowRadius: 8,
  },
  confirmTitle: {
    fontSize: 22,
    fontWeight: '800',
    color: '#0F172A',
    marginBottom: 8,
    textAlign: 'center',
  },
  confirmSub: {
    fontSize: 15,
    color: '#475569',
    textAlign: 'center',
    marginBottom: 24,
    lineHeight: 22,
  },
  confirmActions: {
    flexDirection: 'row',
    gap: 12,
    width: '100%',
  },
  confirmCancelBtn: {
    flex: 1,
    paddingVertical: 14,
    borderRadius: 12,
    backgroundColor: '#F1F5F9',
    alignItems: 'center',
  },
  confirmCancelText: {
    color: '#64748B',
    fontSize: 15,
    fontWeight: '700',
  },
  confirmOkBtn: {
    flex: 1,
    paddingVertical: 14,
    borderRadius: 12,
    alignItems: 'center',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.2,
    shadowRadius: 8,
    elevation: 4,
  },
  confirmOkText: {
    color: '#fff',
    fontSize: 15,
    fontWeight: '700',
  },
  sectionTitleLabel: { fontSize: 12, fontWeight: '700', color: '#475569', marginBottom: 10, marginLeft: 4 },

  // Status Row
  statusRow: { flexDirection: 'row', gap: 8, marginBottom: 20 },
  statusBtn: {
    flex: 1,
    backgroundColor: '#fff',
    borderWidth: 1,
    borderColor: '#E2E8F0',
    borderRadius: 8,
    paddingVertical: 12,
    paddingHorizontal: 6,
    alignItems: 'center',
    justifyContent: 'center',
    flexDirection: 'column',
    gap: 8,
  },
  radioOuter: { width: 18, height: 18, borderRadius: 9, borderWidth: 2, borderColor: '#CBD5E1', alignItems: 'center', justifyContent: 'center' },
  radioInner: { width: 8, height: 8, borderRadius: 4 },
  statusLabel: { fontSize: 12, fontWeight: '500', color: '#475569', textAlign: 'center' },

  formContainer: { backgroundColor: '#fff', borderRadius: 8, borderWidth: 1, borderColor: '#E2E8F0', padding: 16, marginBottom: 20 },
  formSection: { marginBottom: 16 },
  inputLabel: { fontSize: 12, fontWeight: '600', color: '#475569', marginBottom: 6 },

  // Counter
  counterContainer: { alignItems: 'center', marginBottom: 20 },
  counterRow: { flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 20 },
  counterBtn: { width: 56, height: 56, backgroundColor: '#F1F5F9', borderRadius: 12, alignItems: 'center', justifyContent: 'center' },
  counterBtnText: { fontSize: 32, color: '#334155', fontWeight: '600' },
  counterInput: { width: 80, height: 56, borderWidth: 2, borderColor: '#CBD5E1', borderRadius: 12, textAlign: 'center', fontSize: 24, fontWeight: '700', color: '#0F172A', backgroundColor: '#fff' },
  counterTotal: { fontSize: 14, color: '#64748B', fontWeight: '500', marginTop: 12 },

  // Chips
  chipContainer: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  chip: { paddingHorizontal: 12, paddingVertical: 8, borderRadius: 20, borderWidth: 1, borderColor: '#CBD5E1', backgroundColor: '#F8FAFC' },
  chipText: { fontSize: 13, color: '#475569', fontWeight: '500' },

  // Inputs
  textInput: { borderWidth: 1, borderColor: '#CBD5E1', borderRadius: 6, paddingHorizontal: 12, paddingVertical: 10, fontSize: 14, color: '#1E293B', backgroundColor: '#fff' },

  // Photo
  photoBtn: { borderWidth: 1, borderStyle: 'dashed', borderColor: '#94A3B8', borderRadius: 6, paddingVertical: 14, alignItems: 'center', backgroundColor: '#F8FAFC' },
  photoBtnText: { color: '#475569', fontSize: 14, fontWeight: '500' },
  podPreviewContainer: { marginTop: 12, alignItems: 'center', backgroundColor: '#F8FAFC', borderRadius: 6, padding: 8, borderWidth: 1, borderColor: '#E2E8F0' },
  podPreviewImage: { width: '100%', height: 200, borderRadius: 4 },
  photoSuccessText: { color: '#10B981', fontSize: 12, fontWeight: '500', marginTop: 8 },

  // Submit
  submitBtn: { borderRadius: 8, paddingVertical: 16, alignItems: 'center', marginTop: 4 },
  submitBtnText: { color: '#fff', fontSize: 16, fontWeight: '700' },

  // RTO Toggle
  rtoToggleRow: { flexDirection: 'row', alignItems: 'center', marginTop: 16, padding: 12, borderRadius: 10, borderWidth: 1, borderColor: '#E2E8F0', backgroundColor: '#F8FAFC' },
  rtoCheckbox: { width: 22, height: 22, borderRadius: 5, borderWidth: 2, borderColor: '#CBD5E1', backgroundColor: '#fff', alignItems: 'center', justifyContent: 'center' },
  rtoToggleLabel: { fontSize: 14, fontWeight: '700', color: '#334155' },
  rtoToggleSubLabel: { fontSize: 12, color: '#94A3B8', marginTop: 2 },

  // Parts List
  partRow: {
    flexDirection: 'row', alignItems: 'center', gap: 10,
    backgroundColor: '#fff', borderRadius: 8, padding: 10, marginBottom: 8,
    borderWidth: 1, borderColor: '#E2E8F0',
  },
  partName: { fontSize: 13, fontWeight: '700', color: '#1E293B' },
  partSub: { fontSize: 11, color: '#64748B', marginTop: 2 },
  partFullBadge: { fontSize: 11, color: '#10B981', fontWeight: '600', marginTop: 3 },
  partQtyContainer: { flexDirection: 'row', alignItems: 'center', gap: 4 },
  partQtyBtn: { width: 28, height: 28, alignItems: 'center', justifyContent: 'center', backgroundColor: '#F1F5F9', borderRadius: 6, borderWidth: 1, borderColor: '#E2E8F0' },
  partQtyBtnText: { fontSize: 16, fontWeight: '700', color: '#334155' },
  partQtyInput: { width: 48, height: 32, borderWidth: 1, borderColor: '#CBD5E1', borderRadius: 6, textAlign: 'center', fontSize: 13, fontWeight: '600', color: '#1E293B', padding: 0 },

  // Zomato Style Payment Summary
  paymentSummaryCard: {
    backgroundColor: '#fff',
    borderRadius: 12,
    padding: 16,
    marginBottom: 20,
    borderWidth: 1,
    borderColor: '#E2E8F0',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.05,
    shadowRadius: 10,
    elevation: 2,
  },
  paymentSummaryTitle: {
    fontSize: 13,
    fontWeight: '800',
    color: '#334155',
    textTransform: 'uppercase',
    marginBottom: 12,
    letterSpacing: 0.5,
  },
  paymentSummaryRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 8,
  },
  paymentSummaryLabel: {
    fontSize: 14,
    color: '#64748B',
    fontWeight: '500',
  },
  paymentSummaryValue: {
    fontSize: 14,
    color: '#1E293B',
    fontWeight: '600',
  },
  paymentSummaryDivider: {
    height: 1,
    backgroundColor: '#F1F5F9',
    marginVertical: 12,
  },
  paymentSummaryFootnote: {
    fontSize: 11,
    color: '#94A3B8',
    marginTop: 8,
    fontStyle: 'italic',
    textAlign: 'center',
  },
});
