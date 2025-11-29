// Production configuration will be loaded at runtime from /assets/config/app-config.json
// This ensures URLs can be configured at deployment time without rebuilding
export const environment = {
    production: true,
    apiBaseUrl: '', // Will be loaded from runtime config
    swaggerUrl: '', // Will be loaded from runtime config  
    guestAppUrl: '', // Will be loaded from runtime config
    useRuntimeConfig: true // Enable runtime configuration loading
};
