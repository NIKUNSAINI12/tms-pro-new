import { Linking, Alert, Platform, AppState } from 'react-native';
import React, { createContext, useContext, useState, useEffect } from 'react';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { API_BASE } from '../constants/api';
import ReactNativeFloatingBubble from '@zaininijar/react-native-floating-bubble';

export interface ActiveTrip {
    drsNo: string;
    docketNo: string;
    docketId: number;
    address: string;
    pincode: string;
    city: string;
    latitude?: string;
    longitude?: string;
    userId: string; // User who started the trip
}

export type TmsStatus = { codeId: number; codeDesc: string };
export type ReasonItem = { codeTypeId: number; reasonId: number; reasonLabel: string; };

interface ActiveNavContextType {
    activeTrip: ActiveTrip | null;
    statuses: TmsStatus[];
    reasons: ReasonItem[];
    userData: any;
    navMenuAccess: any[];
    setNavMenuAccess: (m: any[]) => void;
    loadingGlobalData: boolean;
    startTrip: (trip: Omit<ActiveTrip, 'userId'>, userId: string) => void;
    stopTrip: (userId: string) => void;
    initForUser: (userId: string, token: string) => Promise<void>;
    clearSession: () => void;
    navigateToDestination: () => void;
    hasOverlayPermission: boolean;
    isPermissionGuideVisible: boolean;
    setIsPermissionGuideVisible: (v: boolean) => void;
    checkOverlayPermission: () => Promise<boolean>;
}

const ActiveNavContext = createContext<ActiveNavContextType | undefined>(undefined);

export const ActiveNavProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [activeTrip, setActiveTrip] = useState<ActiveTrip | null>(null);
    const [statuses, setStatuses] = useState<TmsStatus[]>([]);
    const [reasons, setReasons] = useState<ReasonItem[]>([]);
    const [userData, setUserData] = useState<any>(null);
    const [navMenuAccess, setNavMenuAccess] = useState<any[]>([]);
    const [loadingGlobalData, setLoadingGlobalData] = useState(false);
    const [hasOverlayPermission, setHasOverlayPermission] = useState(true); // Default to true to avoid flicker
    const [isPermissionGuideVisible, setIsPermissionGuideVisible] = useState(false);

    const getStorageKey = (userId: string) => `@active_trip_${userId}`;

    // Re-check permission whenever the app comes to foreground
    useEffect(() => {
        const subscription = AppState.addEventListener('change', (nextAppState) => {
            if (nextAppState === 'active') {
                checkOverlayPermission();
            }
        });
        return () => subscription.remove();
    }, []);

    const checkOverlayPermission = async () => {
        if (Platform.OS !== 'android') return true;
        try {
            const has = await ReactNativeFloatingBubble.hasOverlayPermission();
            setHasOverlayPermission(has);
            // If permission was granted, dismiss the guide automatically
            if (has) {
                setIsPermissionGuideVisible(false);
            }
            return has;
        } catch (e) {
            console.log('[ActiveNavContext] Overlay check error:', e);
            return false;
        }
    };

    const initForUser = async (userId: string, token: string) => {
        if (!userId) {
            setActiveTrip(null);
            return;
        }

        // 0. Check overlay permission
        checkOverlayPermission();

        // 1. Load active trip
        try {
            const saved = await AsyncStorage.getItem(getStorageKey(userId));
            if (saved) {
                setActiveTrip(JSON.parse(saved));
            } else {
                setActiveTrip(null);
            }
        } catch (e) {
            setActiveTrip(null);
        }

        // 2. Pre-fetch global data (statuses & reasons)
        if (token) {
            setLoadingGlobalData(true);
            try {
                const [sRes, rRes] = await Promise.all([
                    fetch(`${API_BASE}/statuses`, { headers: { 'Authorization': `Bearer ${token}` } }),
                    fetch(`${API_BASE}/drs/reasons`, { headers: { 'Authorization': `Bearer ${token}` } })
                ]);

                if (sRes.ok) {
                    const sJson = await sRes.json();
                    setStatuses(sJson?.Data || sJson?.data || []);
                }
                if (rRes.ok) {
                    const rJson = await rRes.json();
                    setReasons(rJson?.Data || rJson?.data || []);
                }

                // 3. Fetch User Profile
                const uRes = await fetch(`${API_BASE}/user/profile`, { headers: { 'Authorization': `Bearer ${token}` } });
                if (uRes.ok) {
                    const uJson = await uRes.json();
                    setUserData(uJson?.Data || uJson?.data || { userId });
                } else {
                    setUserData({ userId });
                }
            } catch (e) {
                console.log('[ActiveNavContext] Pre-fetch error:', e);
            } finally {
                setLoadingGlobalData(false);
            }
        }
    };

    const startTrip = async (tripData: Omit<ActiveTrip, 'userId'>, userId: string) => {
        if (!userId) return;
        const trip: ActiveTrip = { ...tripData, userId };
        setActiveTrip(trip);
        await AsyncStorage.setItem(getStorageKey(userId), JSON.stringify(trip));
        
        // After starting a trip, proactively check for overlay permission
        const has = await checkOverlayPermission();
        if (!has) {
            setIsPermissionGuideVisible(true);
        }
    };

    const stopTrip = async (userId: string) => {
        if (!userId) return;
        setActiveTrip(null);
        await AsyncStorage.removeItem(getStorageKey(userId));
    };

    const clearSession = () => {
        setActiveTrip(null);
    };

    const navigateToDestination = () => {
        if (!activeTrip) return;

        let destinationQuery = "";
        if (activeTrip.latitude && activeTrip.longitude && activeTrip.latitude !== "0" && activeTrip.longitude !== "0") {
            destinationQuery = `${activeTrip.latitude},${activeTrip.longitude}`;
        } else {
            destinationQuery = encodeURIComponent(`${activeTrip.address} ${activeTrip.pincode} ${activeTrip.city}`.trim());
        }

        const url = `https://www.google.com/maps/dir/?api=1&destination=${destinationQuery}`;
        Linking.openURL(url).catch(() => Alert.alert('Error', 'Could not open Google Maps'));
    };

    return (
        <ActiveNavContext.Provider value={{ 
            activeTrip, statuses, reasons, userData, navMenuAccess, setNavMenuAccess, loadingGlobalData,
            startTrip, stopTrip, initForUser, clearSession, navigateToDestination,
            hasOverlayPermission, isPermissionGuideVisible, setIsPermissionGuideVisible,
            checkOverlayPermission
        }}>
            {children}
        </ActiveNavContext.Provider>
    );
};

export const useActiveNav = () => {
    const context = useContext(ActiveNavContext);
    if (!context) throw new Error('useActiveNav must be used within an ActiveNavProvider');
    return context;
};
