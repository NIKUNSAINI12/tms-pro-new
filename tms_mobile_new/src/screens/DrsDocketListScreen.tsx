import React, { useState, useCallback, useEffect } from 'react';
import {
    View, Text, StyleSheet, FlatList, TouchableOpacity,
    ActivityIndicator, RefreshControl, SafeAreaView, StatusBar, TextInput, Alert, Platform, Linking,
    LayoutAnimation, PanResponder, Animated
} from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import AsyncStorage from '@react-native-async-storage/async-storage';
import Geolocation from '@react-native-community/geolocation';
import notifee, { AndroidImportance } from '@notifee/react-native';
import { API_BASE, API_BASE_USER } from '../constants/api';
import { session } from './LoginScreen';
import { useActiveNav } from '../context/ActiveNavContext';
import AppFooter from '../components/AppFooter';

interface DrsDocketItem {
    docketId: number;
    docketNo: string;
    docketSuffix: string;
    docketDate: string;
    consignorName: string;
    consigneeName: string;
    packages: number;
    actualWeight: number;
    origin: string;
    destination: string;
    paybas: string;
    deliveredPackages: number | null;
    isDelivered: boolean | null;
    isProcessed?: boolean;
    consigneeAddress?: string;
    consigneePincode?: string;
    consigneeCity?: string;
    consigneeMobileNo?: string;
    latitude?: string;
    longitude?: string;
    hasParts?: number;
}

interface DrsHeader {
    drsId: number;
    drsNo: string;
    drsDate: string;
    vehicleNo: string;
    driverName: string;
    routeName: string;
    totalDocket: number;
    totalPackages: number;
    totalActualWeight: number;
    hasParts?: number;
}

// Helper to compare coordinates (ignoring zero values)
const areCoordinatesEqual = (lat1?: string | number, lon1?: string | number, lat2?: string | number, lon2?: string | number) => {
    const l1 = parseFloat(String(lat1 || '0'));
    const n1 = parseFloat(String(lon1 || '0'));
    const l2 = parseFloat(String(lat2 || '0'));
    const n2 = parseFloat(String(lon2 || '0'));
    return l1 !== 0 && n1 !== 0 && l1 === l2 && n1 === n2;
};

// Helper to normalize address text (ignores casing and whitespace)
const normalizeText = (text?: string) => {
    return (text || '').replace(/\s+/g, '').toLowerCase();
};

// Helper to compare address text (ignores casing and whitespace)
const areAddressesEqual = (addr1?: string, city1?: string, addr2?: string, city2?: string) => {
    const norm1 = normalizeText(addr1);
    const norm2 = normalizeText(addr2);
    const cityNorm1 = normalizeText(city1);
    const cityNorm2 = normalizeText(city2);
    if (!norm1 && !cityNorm1) return false;
    if (!norm2 && !cityNorm2) return false;
    return norm1 === norm2 && cityNorm1 === cityNorm2;
};

interface SwipeToStartProps {
    onSwipeComplete: () => void;
    title: string;
}

const SwipeToStart: React.FC<SwipeToStartProps> = ({ onSwipeComplete, title }) => {
    const pan = React.useRef(new Animated.ValueXY()).current;
    const [sliderWidth, setSliderWidth] = useState(0);
    const buttonWidth = 48; // width of sliding handle
    const padding = 4;

    const onSwipeCompleteRef = React.useRef(onSwipeComplete);
    onSwipeCompleteRef.current = onSwipeComplete;

    const sliderWidthRef = React.useRef(0);
    sliderWidthRef.current = sliderWidth;

    const panResponder = React.useRef(
        PanResponder.create({
            onStartShouldSetPanResponder: () => true,
            onMoveShouldSetPanResponder: () => true,
            onPanResponderGrant: () => {
                const valX = (pan.x as any)._value || 0;
                pan.setOffset({ x: valX, y: 0 });
                pan.setValue({ x: 0, y: 0 });
            },
            onPanResponderMove: (e, gestureState) => {
                const maxRange = sliderWidthRef.current - buttonWidth - padding * 2;
                let newX = gestureState.dx;
                const offsetX = (pan.x as any)._offset || 0;
                if (offsetX + newX < 0) {
                    newX = -offsetX;
                } else if (offsetX + newX > maxRange) {
                    newX = maxRange - offsetX;
                }
                pan.x.setValue(newX);
            },
            onPanResponderRelease: (e, gestureState) => {
                pan.flattenOffset();
                const maxRange = sliderWidthRef.current - buttonWidth - padding * 2;
                const threshold = maxRange * 0.85;
                const valX = (pan.x as any)._value || 0;

                if (valX >= threshold) {
                    // Snap to end
                    Animated.spring(pan.x, {
                        toValue: maxRange,
                        useNativeDriver: false,
                        bounciness: 0,
                    }).start(() => {
                        onSwipeCompleteRef.current();
                        // Reset slider
                        setTimeout(() => {
                            pan.setValue({ x: 0, y: 0 });
                        }, 500);
                    });
                } else {
                    // Snap back to start
                    Animated.spring(pan.x, {
                        toValue: 0,
                        useNativeDriver: false,
                    }).start();
                }
            },
        })
    ).current;

    const translateX = pan.x;

    return (
        <View
            style={styles.sliderContainer}
            onLayout={(e) => setSliderWidth(e.nativeEvent.layout.width)}
        >
            <Text style={styles.sliderText}>{title}</Text>
            <Animated.View
                style={[
                    styles.sliderHandle,
                    { transform: [{ translateX }] }
                ]}
                {...panResponder.panHandlers}
            >
                <Icon name="keyboard-arrow-right" size={28} color="#0F6B56" />
            </Animated.View>
        </View>
    );
};

export default function DrsDocketListScreen({ navigation, route }: any) {
    const { drsId, drsNo } = route.params || {};
    const [header, setHeader] = useState<DrsHeader | null>(null);
    const [dockets, setDockets] = useState<DrsDocketItem[]>([]);
    const [loading, setLoading] = useState(false);
    const [refreshing, setRefreshing] = useState(false);
    const [searchQuery, setSearchQuery] = useState('');
    const [showSearch, setShowSearch] = useState(false);
    const [showFilter, setShowFilter] = useState(false);
    // 'gps' = optimized from live GPS, 'coords' = sorted by docket coordinates, 'none' = default DB order
    const [routeOptimizeMode, setRouteOptimizeMode] = useState<'gps' | 'coords' | 'none'>('none');

    const {
        startTrip, activeTrip,
        hasOverlayPermission, setIsPermissionGuideVisible,
        menuAccess, isMenuVisible, isMenuRequired
    } = useActiveNav();

    // Haversine distance helper (km)
    const getHaversineDistance = (lat1: number, lon1: number, lat2: number, lon2: number) => {
        const R = 6371; // Earth's radius in km
        const dLat = (lat2 - lat1) * Math.PI / 180;
        const dLon = (lon2 - lon1) * Math.PI / 180;
        const a =
            Math.sin(dLat / 2) * Math.sin(dLat / 2) +
            Math.cos(lat1 * Math.PI / 180) * Math.cos(lat2 * Math.PI / 180) *
            Math.sin(dLon / 2) * Math.sin(dLon / 2);
        const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
        return R * c;
    };

    // Geographic Nearest-Neighbor Route Optimization
    const getOptimizedRoute = (currentLat: number, currentLon: number, stops: DrsDocketItem[]) => {
        let unvisited = [...stops];
        let orderedRoute: DrsDocketItem[] = [];
        let currentPt = { lat: currentLat, lon: currentLon };

        while (unvisited.length > 0) {
            let nearestIndex = 0;
            let minDistance = Infinity;

            for (let i = 0; i < unvisited.length; i++) {
                const stopLat = parseFloat(unvisited[i].latitude || '0');
                const stopLon = parseFloat(unvisited[i].longitude || '0');

                if (stopLat && stopLon && stopLat !== 0 && stopLon !== 0) {
                    const dist = getHaversineDistance(currentPt.lat, currentPt.lon, stopLat, stopLon);
                    if (dist < minDistance) {
                        minDistance = dist;
                        nearestIndex = i;
                    }
                }
            }

            const nextStop = unvisited.splice(nearestIndex, 1)[0];
            orderedRoute.push(nextStop);

            const nextLat = parseFloat(nextStop.latitude || '0');
            const nextLon = parseFloat(nextStop.longitude || '0');
            if (nextLat && nextLon && nextLat !== 0 && nextLon !== 0) {
                currentPt = { lat: nextLat, lon: nextLon };
            }
        }
        return orderedRoute;
    };

    // Filter based on search query (and exclude processed dockets)
    const filteredDockets = dockets.filter(d => !d.isProcessed && (
        (d.docketNo || '').toLowerCase().includes(searchQuery.toLowerCase()) ||
        (d.consigneeName || '').toLowerCase().includes(searchQuery.toLowerCase()) ||
        (d.consignorName || '').toLowerCase().includes(searchQuery.toLowerCase()) ||
        (d.consigneeCity || '').toLowerCase().includes(searchQuery.toLowerCase())
    ));

    // Sort: active docket first (only if it's not yet delivered/processed)
    const sortedDockets = activeTrip
        ? [
            ...filteredDockets.filter(d => d.docketId === activeTrip.docketId && !d.isProcessed),
            ...filteredDockets.filter(d => !(d.docketId === activeTrip.docketId && !d.isProcessed)),
        ]
        : filteredDockets;

    const totalCount = header?.totalDocket ?? dockets.length;
    const pendingCount = dockets.length;
    const completedCount = Math.max(0, totalCount - pendingCount);

    const MAX_VISIBLE_STOPS = 5;
    const visibleDockets = sortedDockets.slice(0, MAX_VISIBLE_STOPS);

    const firstStop = sortedDockets[0];

    // All other pending stops that match firstStop's location
    const coLocatedDockets = firstStop ? sortedDockets.filter(d => {
        if (d.docketId === firstStop.docketId) return false;
        const coordsMatch = areCoordinatesEqual(d.latitude, d.longitude, firstStop.latitude, firstStop.longitude);
        const addressMatch = areAddressesEqual(d.consigneeAddress, d.consigneeCity, firstStop.consigneeAddress, firstStop.consigneeCity);
        return coordsMatch || addressMatch;
    }) : [];

    // Check if ALL remaining pending stops are at the same location as firstStop
    const allSameLocation = !!(firstStop && sortedDockets.length > 1 && sortedDockets.every(d => {
        if (d.docketId === firstStop.docketId) return true;
        const coordsMatch = areCoordinatesEqual(d.latitude, d.longitude, firstStop.latitude, firstStop.longitude);
        const addressMatch = areAddressesEqual(d.consigneeAddress, d.consigneeCity, firstStop.consigneeAddress, firstStop.consigneeCity);
        return coordsMatch || addressMatch;
    }));

    const hasCoLocated = coLocatedDockets.length > 0;

    // Keep notification center updated with the route optimization progress
    useEffect(() => {
        if (dockets.length === 0) {
            notifee.cancelNotification('route_progress_notif').catch(() => {});
            return;
        }

        const updateRouteNotif = async () => {
            await notifee.requestPermission();
            const channelId = await notifee.createChannel({
                id: 'route_progress',
                name: 'Route Progress',
                importance: AndroidImportance.LOW,
            });

            const modeLabel = routeOptimizeMode === 'gps'
                ? '🧭 GPS Optimized Route'
                : routeOptimizeMode === 'coords'
                    ? '📍 Coordinate Sorted Route'
                    : '📋 Default Order';

            await notifee.displayNotification({
                id: 'route_progress_notif',
                title: modeLabel,
                body: `Delivered: ${completedCount} / ${totalCount} Stops (${pendingCount} pending)`,
                android: {
                    channelId,
                    ongoing: true,
                    autoCancel: false,
                    smallIcon: 'ic_launcher',
                    onlyAlertOnce: true,
                    progress: {
                        max: totalCount,
                        current: completedCount,
                    },
                },
            });
        };

        updateRouteNotif().catch((err) => console.log('[RouteNotif] Error updating:', err));

        return () => {
            notifee.cancelNotification('route_progress_notif').catch(() => {});
        };
    }, [completedCount, totalCount, routeOptimizeMode, dockets.length]);

    const fetchData = async () => {
        if (!session.accessToken) {
            console.warn('fetchData aborted: missing accessToken');
            return;
        }
        try {
            const res = await fetch(`${API_BASE}/drs/dockets/${drsId}`, {
                headers: {
                    'Authorization': `Bearer ${session.accessToken || ''}`
                }
            });

            if (res.status === 401) {
                Alert.alert('Session Expired', 'Please log in again.');
                return;
            }

            const json = await res.json();
            if (json.isSuccess && (json.data || json.Data)) {
                const data = json.data || json.Data;
                const h = data.header || data.Header || {};
                setHeader({
                    drsId: h.drsId ?? h.DrsId,
                    drsNo: h.drsNo ?? h.DrsNo,
                    drsDate: h.drsDate ?? h.DrsDate,
                    vehicleNo: h.vehicleNo ?? h.VehicleNo,
                    driverName: h.driverName ?? h.DriverName,
                    routeName: h.routeName ?? h.RouteName,
                    totalDocket: h.totalDocket ?? h.TotalDocket,
                    totalPackages: h.totalPackages ?? h.TotalPackages,
                    totalActualWeight: h.totalActualWeight ?? h.TotalActualWeight,
                    hasParts: h.hasParts ?? h.HasParts,
                });

                let rawDockets = [];
                if (Array.isArray(data)) {
                    rawDockets = data;
                } else if (data.dockets || data.Dockets) {
                    rawDockets = data.dockets || data.Dockets;
                }
                const normalizedDockets = rawDockets.map((d: any) => ({
                    ...d,
                    docketId: d.docketId ?? d.DocketId,
                    docketNo: d.docketNo ?? d.DocketNo,
                    docketSuffix: d.docketSuffix ?? d.DocketSuffix,
                    consigneeName: d.consigneeName ?? d.ConsigneeName,
                    consignorName: d.consignorName ?? d.ConsignorName,
                    consigneeAddress: d.consigneeAddress ?? d.ConsigneeAddress,
                    consigneeCity: d.consigneeCity ?? d.ConsigneeCity,
                    consigneePincode: d.consigneePincode ?? d.ConsigneePincode,
                    consigneeMobileNo: d.consigneeMobileNo ?? d.ConsigneeMobileNo,
                    packages: d.packages ?? d.Packages,
                    actualWeight: d.actualWeight ?? d.ActualWeight,
                    origin: d.origin ?? d.Origin,
                    destination: d.destination ?? d.Destination,
                    paybas: d.paybas ?? d.Paybas,
                    isDelivered: d.isDelivered ?? d.IsDelivered,
                    isProcessed: d.isProcessed ?? d.IsProcessed,
                    deliveredPackages: d.deliveredPackages ?? d.DeliveredPackages,
                    latitude: d.latitude ?? d.Latitude,
                    longitude: d.longitude ?? d.Longitude,
                    hasParts: d.hasParts ?? d.HasParts,
                }));

                const isOptimizationEnabled = menuAccess && menuAccess.length > 0 ? isMenuVisible('route_optimization') : true;

                if (!isOptimizationEnabled) {
                    console.log('[Route] Optimization disabled via config.');
                    LayoutAnimation.configureNext(LayoutAnimation.Presets.easeInEaseOut);
                    setDockets(normalizedDockets);
                    setRouteOptimizeMode('none');
                    return;
                }

                // Get coordinates and optimize route
                try {
                    const position = await new Promise<any>((resolve, reject) => {
                        Geolocation.getCurrentPosition(
                            resolve,
                            reject,
                            { enableHighAccuracy: false, timeout: 8000, maximumAge: 120000 }
                        );
                    });
                    const { latitude, longitude } = position.coords;
                    console.log('[Route] GPS success:', latitude, longitude);
                    const optimized = getOptimizedRoute(latitude, longitude, normalizedDockets);
                    LayoutAnimation.configureNext(LayoutAnimation.Presets.easeInEaseOut);
                    setDockets(optimized);
                    setRouteOptimizeMode('gps');
                } catch (gpsErr) {
                    // GPS failed — still run optimization using the first docket's coords as starting point
                    console.warn('[Route] GPS failed, running coordinate-based sort:', gpsErr);
                    const firstWithCoords = normalizedDockets.find(
                        (d: DrsDocketItem) => parseFloat(d.latitude || '0') !== 0 && parseFloat(d.longitude || '0') !== 0
                    );
                    if (firstWithCoords) {
                        const fallbackLat = parseFloat(firstWithCoords.latitude || '0');
                        const fallbackLon = parseFloat(firstWithCoords.longitude || '0');
                        console.log('[Route] Fallback coords:', fallbackLat, fallbackLon);
                        const optimized = getOptimizedRoute(fallbackLat, fallbackLon, normalizedDockets);
                        LayoutAnimation.configureNext(LayoutAnimation.Presets.easeInEaseOut);
                        setDockets(optimized);
                        setRouteOptimizeMode('coords');
                    } else {
                        // No coords at all — just use DB order
                        console.warn('[Route] No coords on any docket, using DB order.');
                        LayoutAnimation.configureNext(LayoutAnimation.Presets.easeInEaseOut);
                        setDockets(normalizedDockets);
                        setRouteOptimizeMode('none');
                    }
                }
            }
        } catch (e) {
            Alert.alert('Error', 'Could not load DRS dockets.');
        }
    };

    const onRefresh = async () => {
        setRefreshing(true);
        await fetchData();
        setRefreshing(false);
    };

    useFocusEffect(
        useCallback(() => {
            setLoading(true);
            fetchData().finally(() => setLoading(false));
        }, [drsId])
    );

    const getStatusColor = (item: DrsDocketItem) => {
        if (item.isDelivered) return '#16A085';
        if (item.deliveredPackages != null && item.deliveredPackages > 0) return '#F39C12';
        return '#64748B';
    };

    const getStatusLabel = (item: DrsDocketItem) => {
        if (item.isDelivered) return 'Delivered';
        if (item.deliveredPackages != null && item.deliveredPackages > 0) return 'Partial';
        return 'Pending';
    };

    const handleStartTrip = (item: DrsDocketItem) => {
        const { consigneeAddress: address = '', consigneePincode: pincode = '', consigneeCity: city = '', latitude, longitude } = item;

        if (Platform.OS === 'android' && !hasOverlayPermission) {
            setIsPermissionGuideVisible(true);
        }

        const total = header?.totalDocket ?? dockets.length;
        const pending = dockets.length;
        const completed = Math.max(0, total - pending);

        startTrip({
            drsNo: drsNo || '',
            docketNo: item.docketNo,
            docketId: item.docketId,
            address: address || '',
            pincode: pincode || '',
            city: city || '',
            latitude: latitude || '',
            longitude: longitude || '',
            completedStops: completed,
            pendingStops: pending,
            totalStops: total
        }, session.userId);
    };

    const handleNavigate = (item: DrsDocketItem) => {
        const { latitude, longitude, consigneeAddress: address = '', consigneePincode: pincode = '', consigneeCity: city = '' } = item;
        let destinationQuery = "";
        if (latitude && longitude && latitude !== "0" && longitude !== "0") {
            destinationQuery = `${latitude},${longitude}`;
        } else if (address || pincode || city) {
            destinationQuery = encodeURIComponent(`${address} ${pincode} ${city}`.trim());
        } else {
            Alert.alert('Location Missing', 'No address or coordinates available.');
            return;
        }

        Linking.openURL(`https://www.google.com/maps/dir/?api=1&destination=${destinationQuery}`).catch(() => {
            Alert.alert('Error', 'Unable to open maps.');
        });
    };

    const renderDocket = ({ item, index }: { item: DrsDocketItem; index: number }) => {
        const color = getStatusColor(item);
        const isActive = activeTrip?.docketId === item.docketId && !item.isDelivered;

        const isOptimizationEnabled = menuAccess && menuAccess.length > 0 ? isMenuVisible('route_optimization') : true;
        const isLockingEnabled = menuAccess && menuAccess.length > 0 ? isMenuRequired('route_optimization') : true;

        const firstStop = visibleDockets[0];
        const isSameAddress = !!(firstStop && (
            areCoordinatesEqual(item.latitude, item.longitude, firstStop.latitude, firstStop.longitude) ||
            areAddressesEqual(item.consigneeAddress, item.consigneeCity, firstStop.consigneeAddress, firstStop.consigneeCity)
        ));
        const isLocked = isOptimizationEnabled && isLockingEnabled && index > 0 && !isSameAddress;

        return (
            <TouchableOpacity
                style={[
                    styles.card,
                    { borderLeftColor: isActive ? '#F39C12' : color, borderLeftWidth: 4 },
                    isActive && styles.activeCard,
                    isLocked && styles.lockedCard
                ]}
                activeOpacity={isLocked ? 1 : 0.85}
                onPress={() => {
                    if (isLocked) {
                        Alert.alert('Stop Locked', 'Please deliver the current stop first.');
                        return;
                    }
                    navigation.navigate('DrsUpdateStatus', {
                        drsId, drsNo, docketId: item.docketId, docketNo: item.docketNo,
                        docketSuffix: item.docketSuffix, packages: item.packages,
                        consigneeName: item.consigneeName, consigneeAddress: item.consigneeAddress,
                        consigneeCity: item.consigneeCity, consigneePincode: item.consigneePincode,
                        consigneeMobileNo: item.consigneeMobileNo, origin: item.origin,
                        destination: item.destination, vehicleNo: header?.vehicleNo || '',
                        driverName: header?.driverName || '', routeName: header?.routeName || '',
                        totalActualWeight: header?.totalActualWeight || 0, actualWeight: item.actualWeight || 0,
                        hasParts: item.hasParts ?? 0,
                        latitude: item.latitude, longitude: item.longitude,
                    });
                }}
            >
                {isActive && (
                    <View style={styles.activeBanner}>
                        <Text style={styles.activeBannerText}>🧭 ACTIVE TRIP</Text>
                    </View>
                )}
                <View style={styles.cardTopRow}>
                    <Text style={styles.docketNo}>{item.docketNo}{(item.docketSuffix && item.docketSuffix !== '.') ? `/${item.docketSuffix}` : ''}</Text>
                    {hasCoLocated && isSameAddress && (
                        <View style={styles.sameLocationBadge}>
                            <Text style={styles.sameLocationBadgeText}>📍 Same Location</Text>
                        </View>
                    )}
                    <View style={[styles.statusBadge, { backgroundColor: color + '22', borderColor: color + '55' }]}>
                        <Text style={[styles.statusText, { color }]}>{getStatusLabel(item)}</Text>
                    </View>
                </View>

                <View style={styles.infoRow}><Text style={styles.label}>From:</Text><Text style={styles.value}>{item.consignorName || '—'}</Text></View>
                <View style={styles.infoRow}><Text style={styles.label}>To:</Text><Text style={styles.value} numberOfLines={1}>{item.consigneeName || '—'}</Text></View>
                <View style={styles.infoRow}>
                    <Text style={styles.label}>Address:</Text>
                    <Text style={styles.value} numberOfLines={2}>{[item.consigneeAddress, item.consigneeCity, item.consigneePincode].filter(Boolean).join(', ') || '—'}</Text>
                </View>

                <View style={styles.footerRow}>
                    <View style={{ flex: 1, flexDirection: 'row', flexWrap: 'wrap', gap: 12, alignItems: 'center' }}>
                        <View style={styles.footerItem}>
                            <Icon name="inventory" size={14} color="#94A3B8" />
                            <Text style={styles.footerText}>{item.packages ?? 0} {item.hasParts ? 'boxes' : 'pkgs'}</Text>
                        </View>
                        <View style={styles.footerItem}>
                            <Icon name="fitness-center" size={14} color="#94A3B8" />
                            <Text style={styles.footerText}>{item.actualWeight ?? 0} kg</Text>
                        </View>
                        <View style={styles.footerItem}>
                            <Icon name="calendar-today" size={12} color="#94A3B8" />
                            <Text style={styles.footerText}>{item.docketDate ? new Date(item.docketDate).toLocaleDateString('en-IN', { day: '2-digit', month: 'short' }) : '—'}</Text>
                        </View>
                        {item.deliveredPackages != null && (
                            <View style={styles.footerItem}>
                                <Icon name="check-circle" size={14} color="#16A085" />
                                <Text style={styles.footerText}>{item.deliveredPackages} delivered</Text>
                            </View>
                        )}
                    </View>
                    <View style={styles.actionsRow}>
                        {/* Start Button */}
                        <TouchableOpacity
                            style={[
                                styles.actionBtn,
                                styles.startBtn,
                                isActive && styles.startedBtn,
                                (isLocked || (activeTrip && !isActive)) && styles.disabledActionBtn
                            ]}
                            disabled={isLocked || activeTrip !== null}
                            onPress={() => handleStartTrip(item)}
                        >
                            <Text style={[
                                styles.actionBtnText,
                                styles.startBtnText,
                                isActive && styles.startedBtnText,
                                (index > 0 || (activeTrip && !isActive)) && styles.disabledActionBtnText
                            ]}>
                                {isActive ? '✓ Started' : '🚀 Start'}
                            </Text>
                        </TouchableOpacity>

                        {/* Navigate Button */}
                        <TouchableOpacity
                            style={[
                                styles.actionBtn,
                                styles.navBtn,
                                !isActive && styles.disabledActionBtn
                            ]}
                            disabled={!isActive}
                            onPress={() => handleNavigate(item)}
                        >
                            <Text style={[
                                styles.actionBtnText,
                                styles.navBtnText,
                                !isActive && styles.disabledActionBtnText
                            ]}>
                                🧭 Navigate
                            </Text>
                        </TouchableOpacity>
                    </View>
                </View>
            </TouchableOpacity>
        );
    };

    return (
        <View style={[styles.safe, { paddingTop: Platform.OS === 'android' ? (StatusBar.currentHeight || 0) : 0 }]}>
            <StatusBar barStyle="light-content" backgroundColor="#0A4A32" translucent={true} />
            <View style={styles.header}>
                <TouchableOpacity onPress={() => navigation.goBack()} style={styles.backBtn}>
                    <Icon name="arrow-back" size={24} color="#ffffff" />
                </TouchableOpacity>
                <View style={{ flex: 1, minWidth: 0 }}>
                    <Text style={styles.headerTitle} numberOfLines={1}>DRS Docket List</Text>
                    <Text style={styles.headerSub}>{drsNo || 'Manage your dockets'}</Text>
                </View>
                <View style={styles.headerStats}>
                    <Text style={styles.headerStatsVal}>{header?.totalDocket || 0}</Text>
                    <Text style={styles.headerStatsLabel}>Dockets</Text>
                </View>
                <TouchableOpacity onPress={() => { setShowFilter(!showFilter); setShowSearch(false); }} style={[styles.headerIconBtn, showFilter && styles.activeHeaderBtn]}>
                    <Icon name="filter-list" size={22} color="#ffffff" />
                </TouchableOpacity>
                <TouchableOpacity onPress={() => { setShowSearch(!showSearch); setShowFilter(false); }} style={[styles.headerIconBtn, showSearch && styles.activeHeaderBtn]}>
                    <Icon name="search" size={22} color="#ffffff" />
                </TouchableOpacity>
                <TouchableOpacity onPress={onRefresh} style={styles.headerIconBtn}>
                    <Icon name="refresh" size={22} color="#ffffff" />
                </TouchableOpacity>
            </View>

            {header && (
                <View style={styles.summaryBar}>
                    <View style={styles.summaryItem}><Text style={styles.summaryLabel}>Vehicle</Text><Text style={styles.summaryValue}>{header.vehicleNo}</Text></View>
                    <View style={styles.summaryItem}><Text style={styles.summaryLabel}>Route</Text><Text style={styles.summaryValue}>{header.routeName}</Text></View>
                    <View style={styles.summaryItem}><Text style={styles.summaryLabel}>Driver</Text><Text style={styles.summaryValue}>{header.driverName}</Text></View>
                </View>
            )}

            {/* Auto-Optimized Route Progress Banner */}
            {dockets.length > 0 && (
                <View style={styles.routeBannerContainer}>
                    <View style={styles.routeBanner}>
                        <View style={styles.bannerHeader}>
                            <Text style={styles.bannerTitle}>
                                {routeOptimizeMode === 'gps'
                                    ? '🧭 GPS Optimized'
                                    : routeOptimizeMode === 'coords'
                                        ? '📍 Coordinate Sorted'
                                        : '📋 Default Order'}
                                {` (${completedCount} / ${totalCount} Stops)`}
                            </Text>
                        </View>
                        <View style={styles.progressBarBg}>
                            <View
                                style={[
                                    styles.progressBarFill,
                                    { width: `${totalCount > 0 ? (completedCount / totalCount) * 100 : 0}%` }
                                ]}
                            />
                        </View>
                    </View>
                </View>
            )}

            {showSearch && (
                <View style={styles.searchRow}>
                    <View style={styles.searchContainer}>
                        <Icon name="search" size={18} color="#94A3B8" style={{ marginRight: 8 }} />
                        <TextInput
                            style={styles.searchInput}
                            placeholder="Quick search Docket No..."
                            placeholderTextColor="#94A3B8"
                            value={searchQuery}
                            onChangeText={setSearchQuery}
                            autoFocus
                        />
                    </View>
                </View>
            )}

            {showFilter && (
                <View style={styles.filterBar}>
                    <View style={styles.filterInputGroup}>
                        <Icon name="business" size={16} color="#64748B" />
                        <TextInput
                            style={styles.filterInput}
                            placeholder="Origin..."
                            placeholderTextColor="#94A3B8"
                            onChangeText={(t) => setSearchQuery(t)}
                        />
                    </View>
                    <View style={styles.filterInputGroup}>
                        <Icon name="location-on" size={16} color="#64748B" />
                        <TextInput
                            style={styles.filterInput}
                            placeholder="Dest..."
                            placeholderTextColor="#94A3B8"
                            onChangeText={(t) => setSearchQuery(t)}
                        />
                    </View>
                </View>
            )}

            {loading ? (
                <View style={styles.loadingCenter}><ActivityIndicator size="large" color="#16A085" /><Text style={styles.loadingText}>Loading dockets...</Text></View>
            ) : (
                <FlatList
                    data={visibleDockets}
                    keyExtractor={item => `${item.docketId}-${item.docketSuffix}`}
                    renderItem={renderDocket}
                    contentContainerStyle={visibleDockets.length === 0 ? styles.emptyContainer : { padding: 12, paddingBottom: 140 }}
                    refreshControl={<RefreshControl refreshing={refreshing} onRefresh={onRefresh} colors={['#16A085']} />}
                    ListEmptyComponent={<View style={styles.emptyBox}><Icon name="inventory" size={48} color="#CBD5E1" /><Text style={styles.emptyText}>No dockets in this DRS</Text></View>}
                />
            )}
            {completedCount > 0 && !activeTrip && firstStop && (
                <SwipeToStart
                    title="Slide to Start Next Trip"
                    onSwipeComplete={() => handleStartTrip(firstStop)}
                />
            )}
            <AppFooter />
        </View>
    );
}

const styles = StyleSheet.create({
    safe: { flex: 1, backgroundColor: '#f6f6f8' },
    header: { backgroundColor: '#0F6B56', flexDirection: 'row', alignItems: 'center', paddingHorizontal: 16, paddingBottom: 14, paddingTop: 10 },
    backBtn: { width: 36, height: 36, marginRight: 12, borderRadius: 10, backgroundColor: 'rgba(255,255,255,0.15)', alignItems: 'center', justifyContent: 'center' },
    headerTitle: { color: '#ffffff', fontSize: 17, fontWeight: '700' },
    headerSub: { color: 'rgba(255,255,255,0.72)', fontSize: 11, marginTop: 2 },
    headerIconBtn: { width: 36, height: 36, marginLeft: 8, borderRadius: 10, backgroundColor: 'rgba(255,255,255,0.15)', alignItems: 'center', justifyContent: 'center' },
    activeHeaderBtn: { backgroundColor: 'rgba(255,255,255,0.3)' },
    headerStats: { alignItems: 'center', backgroundColor: 'rgba(255,255,255,0.12)', paddingHorizontal: 10, paddingVertical: 4, borderRadius: 8, marginLeft: 8 },
    headerStatsVal: { color: '#fff', fontSize: 13, fontWeight: '800' },
    headerStatsLabel: { color: 'rgba(255,255,255,0.6)', fontSize: 8, fontWeight: '700', textTransform: 'uppercase' },
    summaryBar: { flexDirection: 'row', backgroundColor: '#fff', paddingVertical: 10, paddingHorizontal: 12, borderBottomWidth: 1, borderBottomColor: '#eee', justifyContent: 'space-between' },
    summaryItem: { flex: 1, alignItems: 'center' },
    summaryLabel: { fontSize: 9, color: '#aaa', fontWeight: '700', textTransform: 'uppercase', marginBottom: 2 },
    summaryValue: { fontSize: 11, color: '#333', fontWeight: '800' },
    searchRow: { backgroundColor: '#fff', paddingHorizontal: 12, paddingVertical: 8, borderBottomWidth: 1, borderBottomColor: '#E2E8F0' },
    searchContainer: { flexDirection: 'row', alignItems: 'center', backgroundColor: '#F1F5F9', borderRadius: 12, paddingHorizontal: 12, height: 44 },
    searchInput: { flex: 1, fontSize: 14, color: '#1E293B' },
    filterBar: { flexDirection: 'row', backgroundColor: '#F8FAFC', paddingHorizontal: 12, paddingVertical: 10, borderBottomWidth: 1, borderBottomColor: '#E2E8F0', gap: 8 },
    filterInputGroup: { flex: 1, flexDirection: 'row', alignItems: 'center', backgroundColor: '#fff', borderColor: '#CBD5E1', borderWidth: 1, borderRadius: 8, paddingHorizontal: 8, height: 36 },
    filterInput: { flex: 1, fontSize: 12, color: '#1E293B', padding: 0, marginLeft: 6 },
    loadingCenter: { flex: 1, alignItems: 'center', justifyContent: 'center' },
    loadingText: { marginTop: 12, color: '#64748B', fontSize: 13, fontWeight: '500' },
    card: { backgroundColor: '#fff', borderRadius: 12, marginBottom: 10, padding: 14, elevation: 2 },
    activeCard: { borderWidth: 2, borderColor: '#F39C12', backgroundColor: '#FFFDF4', elevation: 5 },
    activeBanner: { backgroundColor: '#F39C12', borderRadius: 4, paddingHorizontal: 8, paddingVertical: 2, alignSelf: 'flex-start', marginBottom: 8 },
    activeBannerText: { color: '#fff', fontSize: 10, fontWeight: '800' },
    cardTopRow: { flexDirection: 'row', alignItems: 'center', marginBottom: 8 },
    docketNo: { fontSize: 15, fontWeight: '700', color: '#1a1a2e', flex: 1 },
    statusBadge: { borderRadius: 20, paddingHorizontal: 10, paddingVertical: 3, borderWidth: 1 },
    statusText: { fontSize: 11, fontWeight: '700' },
    infoRow: { flexDirection: 'row', marginBottom: 2 },
    label: { fontSize: 11, color: '#aaa', width: 55 },
    value: { fontSize: 12, color: '#333', fontWeight: '600', flex: 1 },
    footerRow: { flexDirection: 'row', alignItems: 'center', marginTop: 8, borderTopWidth: 1, borderTopColor: '#f0f0f0', paddingTop: 10 },
    footerItem: { flexDirection: 'row', alignItems: 'center' },
    footerText: { fontSize: 11, color: '#64748B', fontWeight: '700', marginLeft: 4 },
    actionsRow: {
        flexDirection: 'row',
        gap: 8,
        alignItems: 'center',
    },
    actionBtn: {
        paddingHorizontal: 10,
        paddingVertical: 5,
        borderRadius: 6,
        borderWidth: 1,
        justifyContent: 'center',
        alignItems: 'center',
        minWidth: 72,
    },
    actionBtnText: {
        fontSize: 11,
        fontWeight: '700',
    },
    startBtn: {
        backgroundColor: '#E8F8F5',
        borderColor: '#A3E4D7',
    },
    startBtnText: {
        color: '#16A085',
        fontSize: 11,
        fontWeight: '700',
    },
    startedBtn: {
        backgroundColor: '#D1F2EB',
        borderColor: '#76D7C4',
    },
    startedBtnText: {
        color: '#117864',
        fontSize: 11,
        fontWeight: '700',
    },
    navBtn: {
        backgroundColor: '#EBF5FB',
        borderColor: '#AED6F1',
    },
    navBtnText: {
        color: '#2980B9',
        fontSize: 11,
        fontWeight: '700',
    },
    disabledActionBtn: {
        backgroundColor: '#F1F5F9',
        borderColor: '#E2E8F0',
        opacity: 0.6,
    },
    disabledActionBtnText: {
        color: '#94A3B8',
    },
    emptyContainer: { flex: 1 },
    emptyBox: { alignItems: 'center', justifyContent: 'center', marginTop: 80 },
    emptyText: { fontSize: 15, fontWeight: '600', color: '#555', marginTop: 12 },
    lockedCard: {
        opacity: 0.55,
    },
    routeBannerContainer: {
        paddingHorizontal: 12,
        paddingTop: 10,
        paddingBottom: 2,
    },
    routeBanner: {
        backgroundColor: '#0F6B56',
        borderRadius: 8,
        paddingVertical: 6,
        paddingHorizontal: 10,
        elevation: 2,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 1 },
        shadowOpacity: 0.2,
        shadowRadius: 1.41,
    },
    bannerHeader: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        alignItems: 'center',
        marginBottom: 4,
    },
    bannerTitle: {
        color: '#FFFFFF',
        fontSize: 11,
        fontWeight: '800',
    },
    bannerProgressText: {
        color: '#E8F8F5',
        fontSize: 11,
        fontWeight: '700',
    },
    bannerInstruction: {
        color: 'rgba(255,255,255,0.78)',
        fontSize: 10,
        fontWeight: '600',
        marginBottom: 6,
    },
    progressBarBg: {
        height: 4,
        backgroundColor: 'rgba(255,255,255,0.2)',
        borderRadius: 2,
        overflow: 'hidden',
    },
    progressBarFill: {
        height: '100%',
        backgroundColor: '#2ECC71',
        borderRadius: 2,
    },
    bannerStatsRow: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        alignItems: 'center',
        marginTop: 5,
    },
    bannerStat: {
        color: '#E8F8F5',
        fontSize: 10,
        fontWeight: '700',
    },
    sameLocationBadge: {
        backgroundColor: '#E8F8F5',
        borderColor: '#A3E4D7',
        borderWidth: 1,
        borderRadius: 20,
        paddingHorizontal: 8,
        paddingVertical: 3,
        marginLeft: 8,
    },
    sameLocationBadgeText: {
        fontSize: 10,
        fontWeight: '700',
        color: '#16A085',
    },
    sliderContainer: {
        backgroundColor: '#0F6B56',
        borderRadius: 28,
        height: 52,
        padding: 4,
        flexDirection: 'row',
        alignItems: 'center',
        justifyContent: 'center',
        position: 'relative',
        overflow: 'hidden',
        marginTop: 12,
        marginBottom: 16,
        marginHorizontal: 16,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 2 },
        shadowOpacity: 0.15,
        shadowRadius: 3.84,
        elevation: 5,
    },
    sliderText: {
        color: '#E8F8F5',
        fontSize: 13,
        fontWeight: '800',
        letterSpacing: 0.5,
    },
    sliderHandle: {
        position: 'absolute',
        left: 4,
        width: 44,
        height: 44,
        borderRadius: 22,
        backgroundColor: '#FFFFFF',
        alignItems: 'center',
        justifyContent: 'center',
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 1 },
        shadowOpacity: 0.2,
        shadowRadius: 1.41,
        elevation: 2,
    },
});
