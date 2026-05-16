import React, { useEffect, useState } from 'react';
import { StatusBar, useColorScheme, Platform, PermissionsAndroid } from 'react-native';
import { SafeAreaProvider } from 'react-native-safe-area-context';
import { NavigationContainer } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { session } from './src/screens/LoginScreen';
import './global.css';

import DocketDeliveryScreen from './src/screens/DocketDeliveryScreen';
import DocketTrackingScreen from './src/screens/DocketTrackingScreen';
import TrackDocketListScreen from './src/screens/TrackDocketListScreen';
import TrackDocketDetailScreen from './src/screens/TrackDocketDetailScreen';
import ScanPodScreen from './src/screens/ScanPodScreen';
import LoginScreen from './src/screens/LoginScreen';
import RegisterScreen from './src/screens/RegisterScreen';
import SetupScreen from './src/screens/SetupScreen';
import DashboardScreen from './src/screens/DashboardScreen';
import DocketEntryScreen from './src/screens/DocketEntryScreen';
import UpdateDocketScreen from './src/screens/UpdateDocketScreen';
import UpdateDocketListScreen from './src/screens/UpdateDocketListScreen';
import ScanPodSearchScreen from './src/screens/ScanPodSearchScreen';
import UserProfileScreen from './src/screens/UserProfileScreen';
import DrsDeliveryListScreen from './src/screens/DrsDeliveryListScreen';
import DrsDocketListScreen from './src/screens/DrsDocketListScreen';
import DrsUpdateStatusScreen from './src/screens/DrsUpdateStatusScreen';
import PdfViewerScreen from './src/screens/PdfViewerScreen';
import LabelPrinterScreen from './src/screens/LabelPrinterScreen';
import PrsDrsScanScreen from './src/screens/PrsDrsScanScreen';
import CbuCheckSheetScreen from './src/screens/CbuCheckSheetScreen';
import DocketBarcodesScreen from './src/screens/DocketBarcodesScreen';
import { API_BASE_USER } from './src/constants/api';
import { initApiConfig } from './src/utils/apiConfig';
import { ActiveNavProvider, useActiveNav } from './src/context/ActiveNavContext';
import { GlobalActiveTripUI } from './src/components/GlobalActiveTripUI';
import AppFooter from './src/components/AppFooter';
import ReactNativeFloatingBubble from '@zaininijar/react-native-floating-bubble';

// Safe Fetch Monkey-patch (Idempotent for HMR)
const ANY_GLOBAL = globalThis as any;
if (!ANY_GLOBAL.__originalFetch) {
  ANY_GLOBAL.__originalFetch = globalThis.fetch;
  globalThis.fetch = async (url: any, config?: any) => {
    let response = await ANY_GLOBAL.__originalFetch(url, config);

    if (response.status === 401 && typeof url === 'string' && !url.includes('/RefreshToken') && !url.includes('/Login') && !url.includes('/Logout')) {
      const refreshToken = await AsyncStorage.getItem('refreshToken');
      const userId = session.userId || await AsyncStorage.getItem('userId');

      if (refreshToken && userId) {
        try {
          const reqHeaders: Record<string, string> = { 'Content-Type': 'application/json' };
          if (session.accessToken) reqHeaders['Authorization'] = `Bearer ${session.accessToken}`;
          
          const refreshResponse = await ANY_GLOBAL.__originalFetch(`${API_BASE_USER}/RefreshToken`, {
            method: 'POST',
            headers: reqHeaders,
            body: JSON.stringify({ refreshToken, userId })
          });

          const data = await refreshResponse.json();
          if (data.isSuccess && data.data) {
            const newAccess = data.data.accessToken || data.data.AccessToken || '';
            const newRefresh = data.data.refreshToken || data.data.RefreshToken || '';

            if (newAccess && newRefresh) {
              session.accessToken = newAccess;
              session.refreshToken = newRefresh;
              await AsyncStorage.setItem('accessToken', newAccess);
              await AsyncStorage.setItem('refreshToken', newRefresh);

              // Replay the original request with the new token
              let newConfig: RequestInit = { ...config };
              let newHeaders: Record<string, string> = {};
              
              if (newConfig.headers) {
                if (newConfig.headers instanceof Headers) {
                  newConfig.headers.forEach((value, key) => { newHeaders[key] = value; });
                } else if (Array.isArray(newConfig.headers)) {
                  newConfig.headers.forEach(([key, value]) => { newHeaders[key] = value; });
                } else {
                  newHeaders = { ...newConfig.headers as Record<string, string> };
                }
              }
              newHeaders['Authorization'] = `Bearer ${newAccess}`;
              newConfig.headers = newHeaders;

              return ANY_GLOBAL.__originalFetch(url, newConfig);
            }
          }
        } catch (err) {
          console.log('Auto-refresh failed', err);
        }
      }
    }
    return response;
  };
}

const Stack = createNativeStackNavigator();

function AppContent({ isDarkMode, initialRoute, isReady }: { isDarkMode: boolean, initialRoute: string, isReady: boolean }) {
  // We use ActiveNavContext to handle global trip states.
  // This hook call is safe because App wraps AppContent in ActiveNavProvider.
  const { initForUser } = useActiveNav();

  useEffect(() => {
    if (isReady && session.userId) {
      initForUser(session.userId, session.accessToken);
    }
  }, [isReady, session.userId]);

  if (!isReady) return null;

  return (
    <SafeAreaProvider>
      <StatusBar barStyle={isDarkMode ? 'light-content' : 'dark-content'} />
      <NavigationContainer>
        <Stack.Navigator screenOptions={{ headerShown: false }} initialRouteName={initialRoute}>
          <Stack.Screen name="Setup" component={SetupScreen} />
          <Stack.Screen name="Login" component={LoginScreen} />
          <Stack.Screen name="Register" component={RegisterScreen} />
          <Stack.Screen name="Dashboard" component={DashboardScreen} />
          <Stack.Screen name="DocketEntry" component={DocketEntryScreen} />
          <Stack.Screen name="UpdateDocketList" component={UpdateDocketListScreen} />
          <Stack.Screen name="UpdateDocket" component={UpdateDocketScreen} />
          <Stack.Screen name="DocketDelivery" component={DocketDeliveryScreen} />
          <Stack.Screen name="DocketTracking" component={DocketTrackingScreen} />
          <Stack.Screen name="TrackDocketList" component={TrackDocketListScreen} />
          <Stack.Screen name="TrackDocketDetail" component={TrackDocketDetailScreen} />
          <Stack.Screen name="ScanPod" component={ScanPodScreen} />
          <Stack.Screen name="ScanPodSearch" component={ScanPodSearchScreen} />
          <Stack.Screen name="UserProfile" component={UserProfileScreen} />
          <Stack.Screen name="DrsDeliveryList" component={DrsDeliveryListScreen} />
          <Stack.Screen name="DrsDocketList" component={DrsDocketListScreen} />
          <Stack.Screen name="DrsUpdateStatus" component={DrsUpdateStatusScreen} />
          <Stack.Screen name="PrintLabelPrinter" component={LabelPrinterScreen} />
          <Stack.Screen name="PrsDrsScan" component={PrsDrsScanScreen} />
          <Stack.Screen 
            name="CbuCheckSheet" 
            component={CbuCheckSheetScreen} 
          />
          <Stack.Screen name="DocketBarcodesScreen" component={DocketBarcodesScreen} />
          <Stack.Screen name="PdfViewer" component={PdfViewerScreen} options={{ headerShown: true }} />
        </Stack.Navigator>
        <GlobalActiveTripUI />
      </NavigationContainer>
    </SafeAreaProvider>
  );
}

/**
 * MAIN APP ENTRY POINT
 * Handles initial routing, API configuration, and authentication state.
 */
export default function App() {
  const isDarkMode = useColorScheme() === 'dark';
  const [isReady, setIsReady] = useState(false);
  const [initialRoute, setInitialRoute] = useState('Login');

  useEffect(() => {
    // Initializing dynamic API configuration before showing the app
    const checkLogin = async () => {
      try {
        /*
        // 1. Initialize API Domain & Company Name (Disabled for now)
        const configExists = await initApiConfig();
        if (!configExists) {
          setInitialRoute('Setup');
          setIsReady(true);
          return;
        }
        */

        // 2. Check Auth Session
        const token = await AsyncStorage.getItem('accessToken');
        const userId = await AsyncStorage.getItem('userId');
        const userName = await AsyncStorage.getItem('userName');
        const companyId = await AsyncStorage.getItem('companyId');
        if (userId) {
          session.accessToken = token || '';
          session.userId = userId;
          if (userName) session.userName = userName;
          if (companyId) session.companyId = companyId;
          setInitialRoute('Dashboard');
        }
      } catch (e) { }
      setIsReady(true);
    };
    const requestPermissions = async () => {
      if (Platform.OS === 'android') {
        try {
          // Standard permissions (requested at launch for core features)
          await PermissionsAndroid.requestMultiple([
            PermissionsAndroid.PERMISSIONS.ACCESS_FINE_LOCATION,
            PermissionsAndroid.PERMISSIONS.CAMERA,
          ]);

        } catch (err) {
          console.warn(err);
        }
      }
    };

    checkLogin();
    requestPermissions();
  }, []);

  return (
    <ActiveNavProvider>
      <AppContent isDarkMode={isDarkMode} initialRoute={initialRoute} isReady={isReady} />
    </ActiveNavProvider>
  );
}
