import React, { useEffect, useState } from 'react';
import { View, Text, TouchableOpacity, StyleSheet } from 'react-native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useNavigation, useRoute } from '@react-navigation/native';
import AsyncStorage from '@react-native-async-storage/async-storage';
import ScanPickerModal from './ScanPickerModal';
import { useActiveNav } from '../context/ActiveNavContext';

type TabDef = { name: string; label: string; icon: string; menuKey?: string; always?: boolean };

// All possible PRIMARY tabs in priority order (Home always first)
const PRIMARY_TABS: TabDef[] = [
    { name: 'Dashboard',       label: 'Home',      icon: 'home',             always: true },
    { name: 'DocketDelivery',  label: 'Deliveries', icon: 'inventory',       menuKey: 'docketDelivery' },
    { name: 'TrackDocketList', label: 'Track',      icon: 'local-shipping',  menuKey: 'trackDocket' },
    { name: 'ScanPodSearch',   label: 'Scan POD',   icon: 'qr-code-scanner', menuKey: 'scanPod' },
];

// Secondary fallback tabs used to fill remaining slots up to max 4
const SECONDARY_TABS: TabDef[] = [
    { name: 'DrsDeliveryList', label: 'DRS',         icon: 'route',           menuKey: 'drsDelivery' },
    { name: 'DocketEntry',    label: 'New Docket',  icon: 'add-circle',      menuKey: 'createDocket' },
    { name: 'PrintLabelPrinter', label: 'Labels',      icon: 'print',           menuKey: 'printLabels' },
    { name: 'SCAN_MODAL',     label: 'Scan',        icon: 'barcode-reader',  menuKey: 'scan' },
];

const isAllowed = (menuKey: string | undefined, menuAccess: any[]): boolean => {
    if (!menuKey) return true; // no gate = always allowed
    const item = menuAccess.find((a: any) => a.menuKey === menuKey || a.MenuKey === menuKey);
    if (!item) return false; // if not in list at all, not allowed
    return !!(item.isVisible || item.IsVisible);
};

const AppFooter = () => {
    const navigation = useNavigation<any>();
    const route = useRoute();
    const insets = useSafeAreaInsets();
    const currentRoute = route?.name || '';
    const { navMenuAccess } = useActiveNav();
    const [menuAccess, setMenuAccess] = useState<any[]>([]);
    const [scanModalVisible, setScanModalVisible] = useState(false);

    // Seed from AsyncStorage on first mount (handles already-logged-in users)
    useEffect(() => {
        if (navMenuAccess.length > 0) return; // context already has data, skip
        AsyncStorage.getItem('cachedMenuAccess').then(val => {
            if (val) { try { setMenuAccess(JSON.parse(val)); } catch { } }
        });
    }, []);

    // Sync from context whenever Dashboard pushes fresh data
    useEffect(() => {
        if (navMenuAccess.length > 0) setMenuAccess(navMenuAccess);
    }, [navMenuAccess]);

    const hiddenScreens = ['Login', 'Register'];
    if (hiddenScreens.includes(currentRoute)) return null;

    // Build tab list: Home always first, then allowed primary tabs, then fill with secondary
    const allowedPrimary = PRIMARY_TABS.filter(t => t.always || isAllowed(t.menuKey, menuAccess));
    const slotsLeft = Math.max(0, 4 - allowedPrimary.length);
    const allowedSecondary = SECONDARY_TABS
        .filter(t => isAllowed(t.menuKey, menuAccess))
        .slice(0, slotsLeft);
    const tabs = [...allowedPrimary, ...allowedSecondary];

    // If menuAccess not yet loaded (empty), show full 4 primary as default
    const visibleTabs = menuAccess.length === 0 ? PRIMARY_TABS : tabs;

    const handlePress = (target: string) => {
        // Scan opens a modal from any screen
        if (target === 'SCAN_MODAL') {
            setScanModalVisible(true);
            return;
        }
        if (currentRoute !== target) navigation.navigate(target);
    };

    return (
        <>
        <View style={[styles.container, { paddingBottom: Math.max(insets.bottom, 12) }]}>
            {visibleTabs.map((tab) => {
                const isActive = currentRoute === tab.name;
                return (
                    <TouchableOpacity
                        key={tab.name}
                        style={styles.tab}
                        onPress={() => handlePress(tab.name)}
                        activeOpacity={0.7}
                    >
                        <Icon
                            name={tab.icon}
                            size={24}
                            color={isActive ? '#16A085' : '#94A3B8'}
                        />
                        <Text style={[styles.label, isActive && styles.activeLabel]}>
                            {tab.label}
                        </Text>
                    </TouchableOpacity>
                );
            })}
        </View>
        <ScanPickerModal visible={scanModalVisible} onClose={() => setScanModalVisible(false)} />
        </>
    );
};

const styles = StyleSheet.create({
    container: {
        flexDirection: 'row',
        backgroundColor: '#ffffff',
        borderTopWidth: 1,
        borderTopColor: '#E2E8F0',
        paddingTop: 10,
        width: '100%',
        elevation: 10,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: -3 },
        shadowOpacity: 0.1,
        shadowRadius: 4,
    },
    tab: {
        flex: 1,
        alignItems: 'center',
        justifyContent: 'center',
        gap: 2,
    },
    label: {
        fontSize: 10,
        fontWeight: '700',
        color: '#94A3B8',
    },
    activeLabel: {
        color: '#16A085',
    }
});

export default AppFooter;
