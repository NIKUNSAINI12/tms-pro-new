import React, { useState, useCallback } from 'react';
import {
    View, Text, StyleSheet, FlatList, TouchableOpacity,
    ActivityIndicator, RefreshControl, SafeAreaView, StatusBar, TextInput, Alert, Platform, Linking
} from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import AsyncStorage from '@react-native-async-storage/async-storage';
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

export default function DrsDocketListScreen({ navigation, route }: any) {
    const { drsId, drsNo } = route.params || {};
    const [header, setHeader] = useState<DrsHeader | null>(null);
    const [dockets, setDockets] = useState<DrsDocketItem[]>([]);
    const [loading, setLoading] = useState(false);
    const [refreshing, setRefreshing] = useState(false);
    const [searchQuery, setSearchQuery] = useState('');
    const [showSearch, setShowSearch] = useState(false);
    const [showFilter, setShowFilter] = useState(false);
    const { 
        startTrip, activeTrip, 
        hasOverlayPermission, setIsPermissionGuideVisible 
    } = useActiveNav();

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

                setDockets(normalizedDockets);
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

        // Always start the trip & open maps.
        // If overlay permission is missing, show guide non-blocking so user can grant
        // it after navigation without being stuck.
        if (Platform.OS === 'android' && !hasOverlayPermission) {
            setIsPermissionGuideVisible(true);
        }

        startTrip({
            drsNo: drsNo || '',
            docketNo: item.docketNo,
            docketId: item.docketId,
            address: address || '',
            pincode: pincode || '',
            city: city || '',
            latitude: latitude || '',
            longitude: longitude || ''
        }, session.userId);

        // Small delay to allow state/bubble logic to settle before handing off to Maps
        setTimeout(() => {
            Linking.openURL(`https://www.google.com/maps/dir/?api=1&destination=${destinationQuery}`).catch(() => {
                Alert.alert('Error', 'Unable to open maps.');
            });
        }, 400);
    };

    const renderDocket = ({ item }: { item: DrsDocketItem }) => {
        const color = getStatusColor(item);
        const isActive = activeTrip?.docketId === item.docketId && !item.isDelivered;

        return (
            <TouchableOpacity
                style={[styles.card, { borderLeftColor: isActive ? '#F39C12' : color, borderLeftWidth: 4 }, isActive && styles.activeCard]}
                activeOpacity={0.85}
                onPress={() =>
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
                    })
                }
            >
                {isActive && (
                    <View style={styles.activeBanner}>
                        <Text style={styles.activeBannerText}>🧭 ACTIVE TRIP</Text>
                    </View>
                )}
                <View style={styles.cardTopRow}>
                    <Text style={styles.docketNo}>{item.docketNo}{(item.docketSuffix && item.docketSuffix !== '.') ? `/${item.docketSuffix}` : ''}</Text>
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
                    <TouchableOpacity style={[styles.navBtn, isActive && styles.activeNavBtn]} onPress={() => handleNavigate(item)}>
                        <Text style={[styles.navBtnText, isActive && styles.activeNavBtnText]}>🧭 Navigate</Text>
                    </TouchableOpacity>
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
                    data={sortedDockets}
                    keyExtractor={item => `${item.docketId}-${item.docketSuffix}`}
                    renderItem={renderDocket}
                    contentContainerStyle={sortedDockets.length === 0 ? styles.emptyContainer : { padding: 12, paddingBottom: 140 }}
                    refreshControl={<RefreshControl refreshing={refreshing} onRefresh={onRefresh} colors={['#16A085']} />}
                    ListEmptyComponent={<View style={styles.emptyBox}><Icon name="inventory" size={48} color="#CBD5E1" /><Text style={styles.emptyText}>No dockets in this DRS</Text></View>}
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
    navBtn: { backgroundColor: '#EBF5FB', paddingHorizontal: 10, paddingVertical: 5, borderRadius: 6, borderWidth: 1, borderColor: '#AED6F1' },
    navBtnText: { color: '#2980B9', fontSize: 11, fontWeight: '700' },
    activeNavBtn: { backgroundColor: '#FEF9E7', borderColor: '#F39C12' },
    activeNavBtnText: { color: '#D35400' },
    emptyContainer: { flex: 1 },
    emptyBox: { alignItems: 'center', justifyContent: 'center', marginTop: 80 },
    emptyText: { fontSize: 15, fontWeight: '600', color: '#555', marginTop: 12 },
});
