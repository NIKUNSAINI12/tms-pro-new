// NEW DYNAMIC API CONFIGURATION - DISABLED
// This entire utility is commented out to restore the app to its original state.

/*
import AsyncStorage from '@react-native-async-storage/async-storage';
import { updateApiUrls, setCompanyName } from '../constants/api';

const DOMAIN_KEY = 'api_domain';
const COMPANY_NAME_KEY = 'company_name';

export const getSavedDomain = async (): Promise<string | null> => {
  return await AsyncStorage.getItem(DOMAIN_KEY);
};

export const getSavedCompanyName = async (): Promise<string | null> => {
  return await AsyncStorage.getItem(COMPANY_NAME_KEY);
};

export const saveConfig = async (domain: string, companyName: string): Promise<void> => {
  const cleanDomain = domain.replace(/^https?:\/\//, '').replace(/\/$/, '');
  await AsyncStorage.setItem(DOMAIN_KEY, cleanDomain);
  await AsyncStorage.setItem(COMPANY_NAME_KEY, companyName);
  
  updateApiUrls(cleanDomain);
  setCompanyName(companyName);
};

export const initApiConfig = async (): Promise<boolean> => {
  const domain = await getSavedDomain();
  const companyName = await getSavedCompanyName();
  
  if (domain) {
    updateApiUrls(domain);
  }
  if (companyName) {
    setCompanyName(companyName);
  }
  
  return !!domain;
};
*/

// DUMMY EXPORTS (To satisfy the compiler while features are disabled)
export const saveConfig = async (domain: string, companyName: string): Promise<void> => {
  // Logic disabled
};

export const initApiConfig = async (): Promise<boolean> => {
  return false; // No configuration exists while disabled
};

export {};
