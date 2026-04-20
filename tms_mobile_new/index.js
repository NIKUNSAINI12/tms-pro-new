/**
 * @format
 */

import { AppRegistry } from 'react-native';
import App from './App';
import { name as appName } from './app.json';

// Global constants moved to src/constants/api.ts to prevent circular dependencies

// Notifee Background Handler
import notifee, { EventType } from '@notifee/react-native';
import { navigateToTripDestination } from './src/utils/navigationHelper';
import AsyncStorage from '@react-native-async-storage/async-storage';

notifee.onBackgroundEvent(async ({ type, detail }) => {
  if (type === EventType.ACTION_PRESS && detail.pressAction?.id === 'navigate') {
    // 1. Try to get trip from notification data first (fastest)
    let tripData = detail.notification.data?.trip;

    // 2. Fallback: Maintain cache - fetch from AsyncStorage
    if (!tripData) {
      const userId = await AsyncStorage.getItem('userId');
      if (userId) {
        tripData = await AsyncStorage.getItem(`@active_trip_${userId}`);
      }
    }

    if (tripData) {
      const trip = typeof tripData === 'string' ? JSON.parse(tripData) : tripData;
      await navigateToTripDestination(trip);
    }
  }
});

// Endpoints are in src/constants/api.ts

AppRegistry.registerComponent(appName, () => App);
