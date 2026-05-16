

// export const API_BASE = 'http://192.168.1.39:5128/api/v1/TmsReactApp';
// export const API_BASE_USER = 'http://192.168.1.39:5128/api/v1/User';
// export const POD_BASE_URL = 'http://192.168.1.39:5128/pod-images/';

/*
// DYNAMIC API CONFIGURATION (Disabled for now)
export let API_BASE = 'https://mkfoodsapi.empowerlogics.com/api/v1/TmsReactApp';
export let API_BASE_USER = 'https://mkfoodsapi.empowerlogics.com/api/v1/User';
export let POD_BASE_URL = 'https://mkfoodsapi.empowerlogics.com/pod-images/';

export const updateApiUrls = (domain: string) => {
  const cleanDomain = domain.replace(/^https?:\/\//, '').replace(/\/$/, '');
  API_BASE = `https://${cleanDomain}/api/v1/TmsReactApp`;
  API_BASE_USER = `https://${cleanDomain}/api/v1/User`;
  POD_BASE_URL = `https://${cleanDomain}/pod-images/`;
  DELETE_STATUS_API = `${API_BASE}/delete-history-status`;
  DELETE_POD_API = `${API_BASE}/delete-pod`;
};
*/

// RESTORED ORIGINAL CONSTANTS
export const API_BASE = 'https://mkfoodsapi.empowerlogics.com/api/v1/TmsReactApp';
export const API_BASE_USER = 'https://mkfoodsapi.empowerlogics.com/api/v1/User';
export const POD_BASE_URL = 'https://mkfoodsapi.empowerlogics.com/pod-images/';

// Application configuration
/*
export let APP_COMPANY_NAME = 'MK FOODS';
export const setCompanyName = (name: string) => {
  APP_COMPANY_NAME = name;
};
*/
export const APP_COMPANY_NAME = 'MK FOODS';
export const APP_VERSION = 'v2.0.1'; 

// Deletion Endpoints
/*
export let DELETE_STATUS_API = `${API_BASE}/delete-history-status`;
export let DELETE_POD_API = `${API_BASE}/delete-pod`;
*/
export const DELETE_STATUS_API = `${API_BASE}/delete-history-status`;
export const DELETE_POD_API = `${API_BASE}/delete-pod`;
