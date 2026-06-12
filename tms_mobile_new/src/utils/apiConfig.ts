import AsyncStorage from '@react-native-async-storage/async-storage';
import { updateApiUrls, setCompanyName } from '../constants/api';

const DOMAIN_KEY = 'api_domain';
const COMPANY_NAME_KEY = 'company_name';

/**
 * Gets the saved API domain from local storage.
 */
export const getSavedDomain = async (): Promise<string | null> => {
  return await AsyncStorage.getItem(DOMAIN_KEY);
};

/**
 * Gets the saved company name from local storage.
 */
export const getSavedCompanyName = async (): Promise<string | null> => {
  return await AsyncStorage.getItem(COMPANY_NAME_KEY);
};

/**
 * Persists both the API Domain and Company Name to local storage 
 * and updates the global API constants.
 */
export const saveConfig = async (domain: string, companyName: string): Promise<void> => {
  const cleanDomain = domain.replace(/^https?:\/\//, '').replace(/\/$/, '');
  await AsyncStorage.setItem(DOMAIN_KEY, cleanDomain);
  await AsyncStorage.setItem(COMPANY_NAME_KEY, companyName);
  
  updateApiUrls(cleanDomain);
  setCompanyName(companyName);
};

/**
 * Loads the saved configuration from storage and initializes the app's 
 * API constants. Returns true if a configuration exists.
 */
export const initApiConfig = async (): Promise<boolean> => {
  const domain = await getSavedDomain();
  const companyName = await getSavedCompanyName();
  
  if (domain) {
    updateApiUrls(domain);
    if (companyName) {
      setCompanyName(companyName);
    }
    return true;
  }
  return false;
};
