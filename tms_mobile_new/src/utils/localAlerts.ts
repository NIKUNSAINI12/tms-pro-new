import AsyncStorage from '@react-native-async-storage/async-storage';

export interface LocalAlert {
  DocketNo: string;
  StatusDesc: string;
  AlertTime: string;
  Location: string;
  Remark: string;
  IsDelivered: number;
  StatusId: number;
}

const STORAGE_KEY = 'local_alerts_cache';

export const addLocalAlert = async (alert: LocalAlert) => {
  try {
    const existing = await getLocalAlerts();
    const updated = [alert, ...existing].slice(0, 10); // Keep last 10
    await AsyncStorage.setItem(STORAGE_KEY, JSON.stringify(updated));
  } catch (e) {
    console.warn('Failed to add local alert', e);
  }
};

export const getLocalAlerts = async (): Promise<LocalAlert[]> => {
  try {
    const stored = await AsyncStorage.getItem(STORAGE_KEY);
    return stored ? JSON.parse(stored) : [];
  } catch (e) {
    return [];
  }
};

export const clearLocalAlerts = async () => {
  await AsyncStorage.removeItem(STORAGE_KEY);
};
