import React from 'react';
import { View, Text, TouchableOpacity, StyleSheet } from 'react-native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useNavigation, useRoute } from '@react-navigation/native';

const AppFooter = () => {
    const navigation = useNavigation<any>();
    const route = useRoute();
    const insets = useSafeAreaInsets();
    const currentRoute = route?.name || '';

    // List of screens where the footer should NOT be shown
    const hiddenScreens = ['Login', 'Register', 'UserProfile'];

    if (hiddenScreens.includes(currentRoute)) {
        return null;
    }

    const tabs = [
        { name: 'Dashboard', label: 'Home', icon: 'home' },
        { name: 'DocketDelivery', label: 'Deliveries', icon: 'inventory' },
        { name: 'TrackDocketList', label: 'Track', icon: 'local-shipping' },
        { name: 'ScanPodSearch', label: 'Scan POD', icon: 'qr-code-scanner' },
    ];

    const handlePress = (target: string) => {
        if (currentRoute !== target) {
            navigation.navigate(target);
        }
    };

    return (
        <View style={[styles.container, { paddingBottom: Math.max(insets.bottom, 12) }]}>
            {tabs.map((tab) => {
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
