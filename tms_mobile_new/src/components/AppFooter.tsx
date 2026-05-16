import React from 'react';
import { View, Text, TouchableOpacity, StyleSheet } from 'react-native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useNavigation, useRoute } from '@react-navigation/native';
import { useActiveNav } from '../context/ActiveNavContext';

const AppFooter = () => {
    const navigation = useNavigation<any>();
    const route = useRoute();
    const insets = useSafeAreaInsets();
    const { isMenuVisible } = useActiveNav();
    const currentRoute = route?.name || '';

    // List of screens where the footer should NOT be shown
    const hiddenScreens = ['Login', 'Register', 'UserProfile'];

    if (hiddenScreens.includes(currentRoute)) {
        return null;
    }

    const tabs = [
        { name: 'Dashboard', label: 'Home', icon: 'home', menuKey: 'dashboard' },
        { name: 'Deliveries', label: 'Deliveries', icon: 'inventory', menuKey: 'drsDelivery', altKey: 'docketDelivery' },
        { name: 'TrackDocketList', label: 'Track', icon: 'local-shipping', menuKey: 'trackDocket' },
        { name: 'ScanPodSearch', label: 'Scan POD', icon: 'qr-code-scanner', menuKey: 'scanPod' },
    ];

    const visibleTabs = tabs.filter(tab => {
        if (tab.name === 'Dashboard') return true;
        const mainVisible = isMenuVisible(tab.menuKey);
        const altVisible = tab.altKey ? isMenuVisible(tab.altKey) : false;
        return mainVisible || altVisible;
    });

    const handlePress = (tabName: string) => {
        if (currentRoute === tabName) return;

        if (tabName === 'Deliveries') {
            // Prioritize DRS if available, else Manual
            if (isMenuVisible('drsDelivery')) {
                navigation.navigate('DrsDeliveryList');
            } else if (isMenuVisible('docketDelivery')) {
                navigation.navigate('DocketDelivery');
            }
            return;
        }

        navigation.navigate(tabName);
    };

    return (
        <View style={[styles.container, { paddingBottom: Math.max(insets.bottom, 12) }]}>
            {visibleTabs.map((tab) => {
                const isActive = currentRoute === tab.name || (tab.name === 'Deliveries' && (currentRoute === 'DrsDeliveryList' || currentRoute === 'DocketDelivery'));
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
