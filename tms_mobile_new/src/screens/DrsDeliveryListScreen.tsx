import React, { useState, useCallback } from 'react';
import {
    View, Text, StyleSheet, FlatList, TouchableOpacity,
    ActivityIndicator, StatusBar, SafeAreaView, RefreshControl,
    TextInput, Alert, Platform
} from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import { API_BASE, API_BASE_USER } from '../constants/api';
import { session } from './LoginScreen';
import { HighlightedTripBar } from '../components/GlobalActiveTripUI';
import { useActiveNav } from '../context/ActiveNavContext';
import AppFooter from '../components/AppFooter';

interface DrsItem {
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

export default function DrsDeliveryListScreen({ navigation }: any) {
    const [drsList, setDrsList] = useState<DrsItem[]>([]);
    const [filtered, setFiltered] = useState<DrsItem[]>([]);
    const [loading, setLoading] = useState(false);
    const [refreshing, setRefreshing] = useState(false);
    const [search, setSearch] = useState('');
    const [showSearch, setShowSearch] = useState(false);
    const [showFilter, setShowFilter] = useState(false);
    const { activeTrip } = useActiveNav();

    // Sort list: active DRS first, rest in original order
    const sortedFiltered = activeTrip
        ? [
            ...filtered.filter(d => d.drsNo === activeTrip.drsNo),
            ...filtered.filter(d => d.drsNo !== activeTrip.drsNo),
          ]
        : filtered;

    const fetchDrsList = async () => {
        if (!session.accessToken) {
            console.warn('fetchDrsList aborted: missing accessToken');
            return;
        }
        try {
            const today = new Date();
            const fromDate = new Date('2024-01-01');

            const fmt = (d: Date) =>
                `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;

            const url = `${API_BASE}/drs/list?fromDate=${fmt(fromDate)}&toDate=${fmt(today)}`;
            const res = await fetch(url, {
                headers: {
                    'Authorization': `Bearer ${session.accessToken || ''}`
                }
            });

            if (res.status === 401) {
                Alert.alert('Session Expired', 'Please log in again.');
                return;
            }

            const json = await res.json();
            if (json.isSuccess && json.data) {
                const normalized = (json.data || []).map((d: any) => ({
                    drsId: d.drsId ?? d.DrsId,
                    drsNo: d.drsNo ?? d.DrsNo,
                    drsDate: d.drsDate ?? d.DrsDate,
                    vehicleNo: d.vehicleNo ?? d.VehicleNo,
                    driverName: d.driverName ?? d.DriverName,
                    routeName: d.routeName ?? d.RouteName,
                    totalDocket: d.totalDocket ?? d.TotalDocket,
                    totalPackages: d.totalPackages ?? d.TotalPackages,
                    totalActualWeight: d.totalActualWeight ?? d.TotalActualWeight,
                    hasParts: d.hasParts ?? d.HasParts,
                }));
                setDrsList(normalized);
                setFiltered(normalized);
            }
        } catch (e) {
            Alert.alert('Error', 'Failed to load DRS list.');
        }
    };

    const handleSearch = (text: string) => {
        setSearch(text);
        const low = text.toLowerCase();
        const results = drsList.filter(d =>
            (d.drsNo || '').toLowerCase().includes(low) ||
            (d.vehicleNo || '').toLowerCase().includes(low) ||
            (d.driverName || '').toLowerCase().includes(low)
        );
        setFiltered(results);
    };

    const onRefresh = async () => {
        setRefreshing(true);
        await fetchDrsList();
        setRefreshing(false);
    };

    useFocusEffect(
        useCallback(() => {
            setLoading(true);
            fetchDrsList().finally(() => setLoading(false));
        }, [])
    );

    const renderItem = ({ item }: { item: DrsItem }) => {
        const isActive = activeTrip?.drsNo === item.drsNo;

        return (
        <TouchableOpacity
            style={[styles.card, isActive && styles.activeCard]}
            activeOpacity={0.8}
            onPress={() => navigation.navigate('DrsDocketList', { drsId: item.drsId, drsNo: item.drsNo })}
        >
            {isActive && (
                <View style={styles.activeBanner}>
                    <Text style={styles.activeBannerText}>🧭 ONGOING TRIP</Text>
                </View>
            )}
            <View style={styles.cardHeader}>
                <View style={[styles.badge, isActive && styles.activeBadge]}>
                    <Text style={[styles.badgeText, isActive && styles.activeBadgeText]}>DRS</Text>
                </View>
                <Text style={styles.drsNo}>{item.drsNo}</Text>
                {item.drsDate && <Text style={styles.drsDate}>{new Date(item.drsDate).toLocaleDateString()}</Text>}
            </View>

            <View style={styles.cardBody}>
                <Row label="Vehicle" value={item.vehicleNo} />
                <Row label="Route" value={item.routeName} />
                <Row label="Driver" value={item.driverName} />
            </View>

            <View style={styles.cardFooter}>
                <Chip icon="list_alt" label={`${item.totalDocket ?? 0} dockets`} color="#16A085" />
                <Chip icon="inventory" label={`${item.totalPackages ?? 0} ${item.hasParts ? "boxes" : "pkgs"}`} color="#2980B9" />
                <Chip icon="fitness_center" label={`${item.totalActualWeight ?? 0} kg`} color="#8E44AD" />
                {item.drsDate && <Chip icon="calendar_today" label={new Date(item.drsDate).toLocaleDateString('en-IN', { day: '2-digit', month: 'short' })} color="#64748B" />}
            </View>

            <View style={styles.arrow}>
                <Icon name="chevron-right" size={24} color="#CBD5E1" />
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
                    <Text style={styles.headerTitle} numberOfLines={1}>DRS Delivery List</Text>
                    <Text style={styles.headerSub}>Tracking & updating</Text>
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

            {showSearch && (
                <View style={styles.searchRow}>
                    <View style={styles.searchContainer}>
                        <Icon name="search" size={18} color="#94A3B8" style={{ marginRight: 8 }} />
                        <TextInput
                            style={styles.searchInput}
                            placeholder="Quick search DRS No..."
                            placeholderTextColor="#94A3B8"
                            value={search}
                            onChangeText={handleSearch}
                            autoFocus
                        />
                    </View>
                </View>
            )}

            {showFilter && (
                <View style={styles.filterBar}>
                    <View style={styles.filterInputGroup}>
                        <Icon name="directions-car" size={16} color="#64748B" />
                        <TextInput
                            style={styles.filterInput}
                            placeholder="Vehicle No..."
                            placeholderTextColor="#94A3B8"
                            onChangeText={(t) => handleSearch(t)}
                        />
                    </View>
                    <View style={styles.filterInputGroup}>
                        <Icon name="person" size={16} color="#64748B" />
                        <TextInput
                            style={styles.filterInput}
                            placeholder="Driver..."
                            placeholderTextColor="#94A3B8"
                            onChangeText={(t) => handleSearch(t)}
                        />
                    </View>
                </View>
            )}

            {loading ? (
                <View style={styles.loadingCenter}>
                    <ActivityIndicator size="large" color="#16A085" />
                    <Text style={styles.loadingText}>Fetching your trips...</Text>
                </View>
            ) : (
                <FlatList
                    data={sortedFiltered}
                    keyExtractor={item => String(item.drsId)}
                    renderItem={renderItem}
                    contentContainerStyle={sortedFiltered.length === 0 ? styles.emptyContainer : { padding: 12, paddingBottom: 140 }}
                    refreshControl={<RefreshControl refreshing={refreshing} onRefresh={onRefresh} colors={['#16A085']} />}
                    ListEmptyComponent={
                        <View style={styles.emptyBox}>
                             <Icon name="inventory" size={48} color="#CBD5E1"  style={{ marginBottom: 12 }} />
                            <Text style={styles.emptyText}>No DRS tripsheets found</Text>
                            <Text style={styles.emptySubText}>Pull down to refresh</Text>
                        </View>
                    }
                />
            )}
            <AppFooter />
        </View>
    );
}

function Row({ label, value }: { label: string; value: string }) {
    return (
        <View style={styles.row}>
            <Text style={styles.rowLabel}>{label}:</Text>
            <Text style={styles.rowValue}>{value}</Text>
        </View>
    );
}

function Chip({ icon, label, color }: { icon?: string; label: string; color: string }) {
    return (
        <View style={[styles.chip, { backgroundColor: color + '15', borderColor: color + '40' }]}>
            <View style={{ flexDirection: 'row', alignItems: 'center', gap: 4 }}>
                {icon && <Icon name={icon.replace(/_/g, '-')} size={12} color={color} />}
                <Text style={[styles.chipText, { color }]}>{label}</Text>
            </View>
        </View>
    );
}

const styles = StyleSheet.create({
    safe: { flex: 1, backgroundColor: '#f6f6f8' },
    header: {
        backgroundColor: '#0F6B56',
        flexDirection: 'row',
        alignItems: 'center',
        paddingHorizontal: 16,
        paddingBottom: 14,
        paddingTop: 10,
    },
    backBtn: {
        width: 36,
        height: 36,
        marginRight: 12,
        borderRadius: 10,
        backgroundColor: 'rgba(255,255,255,0.15)',
        alignItems: 'center',
        justifyContent: 'center',
    },
    backBtnText: { color: '#ffffff', fontSize: 26, lineHeight: 28, fontWeight: '300' },
    headerTitle: { color: '#ffffff', fontSize: 17, fontWeight: '700' },
    headerSub: { color: 'rgba(255,255,255,0.72)', fontSize: 11, marginTop: 2 },
    headerIconBtn: { width: 36, height: 36, marginLeft: 8, borderRadius: 10, backgroundColor: 'rgba(255,255,255,0.15)', alignItems: 'center', justifyContent: 'center' },
    activeHeaderBtn: { backgroundColor: 'rgba(255,255,255,0.3)' },
    headerIcon: { color: '#fff' },
    searchRow: { backgroundColor: '#fff', paddingHorizontal: 12, paddingVertical: 8, borderBottomWidth: 1, borderBottomColor: '#E2E8F0' },
    filterBar: { flexDirection: 'row', backgroundColor: '#F8FAFC', paddingHorizontal: 12, paddingVertical: 10, borderBottomWidth: 1, borderBottomColor: '#E2E8F0', gap: 8 },
    filterInputGroup: { flex: 1, flexDirection: 'row', alignItems: 'center', backgroundColor: '#fff', borderColor: '#CBD5E1', borderWidth: 1, borderRadius: 8, paddingHorizontal: 8, height: 36 },
    filterInput: { flex: 1, fontSize: 12, color: '#1E293B', padding: 0, marginLeft: 6 },
    searchContainer: {
        flexDirection: 'row',
        alignItems: 'center',
        backgroundColor: '#F1F5F9',
        borderRadius: 12,
        paddingHorizontal: 12,
        height: 44,
    },
    searchInput: {
        flex: 1,
        fontSize: 14,
        color: '#1E293B',
        padding: 0,
    },
    loadingCenter: { flex: 1, alignItems: 'center', justifyContent: 'center', backgroundColor: '#f6f6f8' },
    loadingText: { marginTop: 12, color: '#64748B', fontSize: 13, fontWeight: '500' },
    card: {
        backgroundColor: '#fff',
        borderRadius: 14,
        marginBottom: 12,
        padding: 14,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 2 },
        shadowOpacity: 0.07,
        shadowRadius: 6,
        elevation: 3,
        position: 'relative',
    },
    activeCard: {
        borderWidth: 2,
        borderColor: '#F39C12',
        backgroundColor: '#FFFDF4',
        elevation: 6,
    },
    activeBanner: {
        backgroundColor: '#F39C12',
        borderRadius: 6,
        paddingHorizontal: 8,
        paddingVertical: 3,
        alignSelf: 'flex-start',
        marginBottom: 8,
    },
    activeBannerText: { color: '#fff', fontSize: 10, fontWeight: '800', letterSpacing: 0.5 },
    activeBadge: { backgroundColor: '#F39C1220', borderRadius: 6, borderWidth: 1, borderColor: '#F39C12' },
    activeBadgeText: { color: '#F39C12' },
    cardHeader: { flexDirection: 'row', alignItems: 'center', marginBottom: 10 },
    badge: { backgroundColor: '#16A08520', borderRadius: 6, paddingHorizontal: 8, paddingVertical: 2, marginRight: 8 },
    badgeText: { color: '#16A085', fontSize: 11, fontWeight: '700', letterSpacing: 0.5 },
    drsNo: { fontSize: 16, fontWeight: '700', color: '#1a1a2e', flex: 1 },
    drsDate: { fontSize: 12, color: '#888' },
    cardBody: { marginBottom: 10 },
    cardFooter: { flexDirection: 'row', gap: 8, flexWrap: 'wrap' },
    row: { flexDirection: 'row', marginBottom: 3 },
    rowLabel: { fontSize: 12, color: '#888', width: 58 },
    rowValue: { fontSize: 12, color: '#333', fontWeight: '600', flex: 1 },
    chip: {
        borderRadius: 20, paddingHorizontal: 10, paddingVertical: 4,
        borderWidth: 1,
    },
    chipText: { fontSize: 11, fontWeight: '700' },
    arrow: { position: 'absolute', right: 14, top: '50%', marginTop: -14 },
    emptyContainer: { flex: 1 },
    emptyBox: { flex: 1, alignItems: 'center', justifyContent: 'center', marginTop: 80 },
    emptyText: { fontSize: 16, fontWeight: '600', color: '#555', marginBottom: 4 },
    emptySubText: { fontSize: 13, color: '#aaa' },
});
