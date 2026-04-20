import { Linking, Alert } from 'react-native';
import AsyncStorage from '@react-native-async-storage/async-storage';

export const navigateToTripDestination = async (activeTrip: any) => {
    if (!activeTrip) return;
    const { address, pincode, city } = activeTrip;
    const query = encodeURIComponent(`${address} ${pincode} ${city}`.trim());
    const url = `https://www.google.com/maps/dir/?api=1&destination=${query}`;
    
    try {
        await Linking.openURL(url);
    } catch (e) {
        // In background, alert might not work or might be invisible, but we try
        console.error('Failed to open maps', e);
    }
};

export const handleGlobalNavigationAction = async (userId: string) => {
    if (!userId) return;
    const saved = await AsyncStorage.getItem(`@active_trip_${userId}`);
    if (saved) {
        const trip = JSON.parse(saved);
        await navigateToTripDestination(trip);
    }
};
