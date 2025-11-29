// Runtime configuration will be loaded from AppConfigService
// This file is kept for development fallback only
export const environment = {
    production: false,
    apiBaseUrl: 'http://localhost:5263',
    swaggerUrl: 'http://localhost:5263/swagger/v1/swagger.json',
    guestAppUrl: 'http://localhost:4200',
    useRuntimeConfig: false // Set to true in production builds
};
