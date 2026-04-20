/**
 * @format
 */

import { AppRegistry } from 'react-native';
import App from './App';
import { name as appName } from './app.json';

// Global API Endpoints
export const API_BASE = 'http://103.205.64.110/TMSAPI/api/v1/TmsReactApp';
export const API_BASE_USER = 'http://103.205.64.110/TMSAPI/api/v1/User';

AppRegistry.registerComponent(appName, () => App);
