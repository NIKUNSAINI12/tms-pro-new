import React, { useEffect, useState } from 'react';
import { StatusBar, useColorScheme } from 'react-native';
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
import DashboardScreen from './src/screens/DashboardScreen';
import DocketEntryScreen from './src/screens/DocketEntryScreen';
import UpdateDocketScreen from './src/screens/UpdateDocketScreen';
import UpdateDocketListScreen from './src/screens/UpdateDocketListScreen';
import ScanPodSearchScreen from './src/screens/ScanPodSearchScreen';
import UserProfileScreen from './src/screens/UserProfileScreen';

const Stack = createNativeStackNavigator();

export default function App() {
  const isDarkMode = useColorScheme() === 'dark';
  const [isReady, setIsReady] = useState(false);
  const [initialRoute, setInitialRoute] = useState('Login');

  useEffect(() => {
    const checkLogin = async () => {
      try {
        const token = await AsyncStorage.getItem('accessToken');
        const userId = await AsyncStorage.getItem('userId');
        const userName = await AsyncStorage.getItem('userName');
        if (userId) {
          session.accessToken = token || '';
          session.userId = userId;
          if (userName) session.userName = userName;
          setInitialRoute('Dashboard');
        }
      } catch (e) { }
      setIsReady(true);
    };
    checkLogin();
  }, []);

  if (!isReady) return null;

  return (
    <SafeAreaProvider>
      <StatusBar barStyle={isDarkMode ? 'light-content' : 'dark-content'} />
      <NavigationContainer>
        <Stack.Navigator screenOptions={{ headerShown: false }} initialRouteName={initialRoute}>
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
        </Stack.Navigator>
      </NavigationContainer>
    </SafeAreaProvider>
  );
}
