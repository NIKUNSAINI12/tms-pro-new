/**
 * DYNAMIC API CONFIGURATION
 * These variables are changed to 'let' so they can be updated at runtime 
 * when the user configures their company domain during setup.
 */
export let API_BASE = 'https://mkfoodsapi.empowerlogics.com/api/v1/TmsReactApp';
export let API_BASE_USER = 'https://mkfoodsapi.empowerlogics.com/api/v1/User';
export let POD_BASE_URL = 'https://mkfoodsapi.empowerlogics.com/pod-images/';

/**
 * Dynamically update the API base URLs based on user input.
 * All modules importing these variables will see the updated values immediately 
 * due to ES6 live bindings.
 */
export const updateApiUrls = (domain: string) => {
    const cleanDomain = domain.replace(/^https?:\/\//, '').replace(/\/$/, '');
    const protocol = (cleanDomain.includes('localhost') || 
                      cleanDomain.includes('192.168.') || 
                      cleanDomain.includes('10.') || 
                      cleanDomain.includes('172.') || 
                      cleanDomain.match(/:\d+$/)) ? 'http' : 'https';

    API_BASE = `${protocol}://${cleanDomain}/api/v1/TmsReactApp`;
    API_BASE_USER = `${protocol}://${cleanDomain}/api/v1/User`;
    POD_BASE_URL = `${protocol}://${cleanDomain}/pod-images/`;

    // Update dependent endpoints
    DELETE_STATUS_API = `${API_BASE}/delete-history-status`;
    DELETE_POD_API = `${API_BASE}/delete-pod`;
};

// Application configuration
/** 
 * This is updated dynamically from the server during Login/Setup 
 * using the setCompanyName function.
 */
export let APP_COMPANY_NAME = 'MK FOODS';
export const APP_VERSION = 'v3.0.1'; // Update this manually on build

/**
 * Updates the global company name displayed throughout the app.
 */
export const setCompanyName = (name: string) => {
    APP_COMPANY_NAME = name;
};

// Deletion Endpoints
export let DELETE_STATUS_API = `${API_BASE}/delete-history-status`;
export let DELETE_POD_API = `${API_BASE}/delete-pod`;
