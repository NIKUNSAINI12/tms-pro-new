declare module '@react-native-community/geolocation' {
    export interface GeolocationConfiguration {
        skipPermissionRequests?: boolean;
        authorizationLevel?: 'always' | 'whenInUse' | 'auto';
        locationProvider?: 'playServices' | 'android' | 'auto';
    }

    export interface GeolocationResponse {
        coords: {
            latitude: number;
            longitude: number;
            altitude: number | null;
            accuracy: number;
            altitudeAccuracy: number | null;
            heading: number | null;
            speed: number | null;
        };
        timestamp: number;
    }

    export interface GeolocationError {
        code: number;
        message: string;
        PERMISSION_DENIED: number;
        POSITION_UNAVAILABLE: number;
        TIMEOUT: number;
    }

    export interface GeolocationOptions {
        timeout?: number;
        maximumAge?: number;
        enableHighAccuracy?: boolean;
        distanceFilter?: number;
        showLocationDialog?: boolean;
        forceRequestLocation?: boolean;
    }

    const Geolocation: {
        setConfiguration: (config: GeolocationConfiguration) => void;
        getCurrentPosition: (
            success: (position: GeolocationResponse) => void,
            error?: (error: GeolocationError) => void,
            options?: GeolocationOptions
        ) => void;
        watchPosition: (
            success: (position: GeolocationResponse) => void,
            error?: (error: GeolocationError) => void,
            options?: GeolocationOptions
        ) => number;
        clearWatch: (watchID: number) => void;
        stopObserving: () => void;
        requestAuthorization: (
            success?: () => void,
            error?: (error: GeolocationError) => void
        ) => void;
    };

    export default Geolocation;
}
