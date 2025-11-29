import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { APP_INITIALIZER, ApplicationConfig, importProvidersFrom } from '@angular/core';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideRouter } from '@angular/router';
import { provideNativeDateAdapter } from '@angular/material/core';
import { provideEffects } from '@ngrx/effects';
import { provideStore } from '@ngrx/store';
import { provideStoreDevtools } from '@ngrx/store-devtools';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';

import { routes } from './app.routes';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';
import { ErrorInterceptor } from './core/interceptors/error.interceptor';
import { TenantInterceptor } from './core/interceptors/tenant.interceptor';
import { AuthEffects } from './features/auth/store/auth.effects';
import { authReducer } from './features/auth/store/auth.reducer';
import { DashboardEffects } from './features/dashboard/store/dashboard.effects';
import { dashboardReducer } from './features/dashboard/store/dashboard.reducer';
import { TenantEffects } from './features/tenant-management/store/tenant.effects';
import { tenantReducer } from './features/tenant-management/store/tenant.reducer';
import { HotelEffects } from './features/hotel/store/hotel.effects';
import { hotelReducer } from './features/hotel/store/hotel.reducer';
import { GuestExperienceEffects } from './features/guest-experience/store/guest-experience.effects';
import { guestExperienceReducer } from './features/guest-experience/store/guest-experience.reducer';
import { SubscriptionEffects } from './features/subscription/store/subscription.effects';
import { subscriptionReducer } from './features/subscription/store/subscription.reducer';
import { RoleEffects } from './features/auth/roles/store/role.effects';
import { roleReducer } from './features/auth/roles/store/role.reducer';
import { KitchenEffects } from './features/kitchen-dashboard/store/kitchen.effects';
import { kitchenReducer } from './features/kitchen-dashboard/store/kitchen.reducer';
import { ProfileEffects } from './features/Profile/store/profile.effects';
import { profileReducer } from './features/Profile/store/profile.reducer';
import { SpaEffects } from './features/spa/store/spa.effects';
import { spaReducer } from './features/spa/store/spa.reducer';
import { HousekeepingEffects } from './features/housekeeping/store/housekeeping.effects';
import { housekeepingReducer } from './features/housekeeping/store/housekeeping.reducer';
import { TransportEffects } from './features/transport/store/transport.effects';
import { transportReducer } from './features/transport/store/transport.reducer';
import { TransportAdminEffects } from './features/transport-admin/store/transport-admin.effects';
import { transportAdminReducer } from './features/transport-admin/store/transport-admin.reducer';
import { MaintenanceAdminEffects } from './features/maintenance-admin/store/maintenance-admin.effects';
import { maintenanceAdminReducer } from './features/maintenance-admin/store/maintenance-admin.reducer';
import { GuestSpaEffects } from './features/guest-experience/spa/store/guest-spa.effects';
import { guestSpaReducer } from './features/guest-experience/spa/store/guest-spa.reducer';
import { AppEffects } from './store/app.effects';
import { appReducer } from './store/app.reducer';
import { AppState } from './store/app.state';

// Tabler Icons
import { TablerIconsModule } from 'angular-tabler-icons';
import * as TablerIcons from 'angular-tabler-icons/icons';

// Toastr
import { ToastrModule } from 'ngx-toastr';

// Highlight.js
import { HIGHLIGHT_OPTIONS } from 'ngx-highlightjs';
import { environment } from '../environments/environment';
import { ApiConfiguration } from './api-client/api-configuration';
import { AppConfigService } from './core/services/app-config.service';
import { ApiConfigInitializer } from './core/config/api-config-initializer.service';

// Highlight.js

// AoT requires an exported function for factories
export function HttpLoaderFactory(http: HttpClient) {
    return new TranslateHttpLoader(http, './assets/i18n/', '.json');
}



export const appConfig: ApplicationConfig = {
    providers: [
        provideRouter(routes),
        provideHttpClient(
            withInterceptors([
                TenantInterceptor,
                AuthInterceptor,
                ErrorInterceptor
            ])
        ),
        provideAnimations(),
        provideNativeDateAdapter(),
        importProvidersFrom(
            TablerIconsModule.pick(TablerIcons),
            ToastrModule.forRoot({

            }),
            TranslateModule.forRoot({
                defaultLanguage: 'en',
                loader: {
                    provide: TranslateLoader,
                    useFactory: HttpLoaderFactory,
                    deps: [HttpClient]
                }
            })
        ),
        provideStore<AppState>({
            auth: authReducer,
            dashboard: dashboardReducer,
            tenant: tenantReducer,
            hotel: hotelReducer,
            guestExperience: guestExperienceReducer,
            guestSpa: guestSpaReducer,
            subscription: subscriptionReducer,
            roles: roleReducer,
            kitchen: kitchenReducer,
            profile: profileReducer,
            spa: spaReducer,
            housekeeping: housekeepingReducer,
            transport: transportReducer,
            transportAdmin: transportAdminReducer,
            maintenanceAdmin: maintenanceAdminReducer,
            app: appReducer
        }),
        provideEffects([
            AuthEffects,
            DashboardEffects,
            TenantEffects,
            HotelEffects,
            GuestExperienceEffects,
            GuestSpaEffects,
            SubscriptionEffects,
            RoleEffects,
            KitchenEffects,
            ProfileEffects,
            SpaEffects,
            HousekeepingEffects,
            TransportEffects,
            TransportAdminEffects,
            MaintenanceAdminEffects,
            AppEffects
        ]),
        provideStoreDevtools({
            maxAge: 25,
            logOnly: false,
            autoPause: true,
            trace: false,
            traceLimit: 75,
        }),

        // App Config and API Initializer - Load runtime configuration and update API config
        {
            provide: APP_INITIALIZER,
            useFactory: (apiConfigInitializer: ApiConfigInitializer) => {
                return () => apiConfigInitializer.initializeApiConfig();
            },
            deps: [ApiConfigInitializer],
            multi: true
        },

        // API Configuration - provided as class instance (singleton), initialized by APP_INITIALIZER
        // Start with empty string (API client paths already include /api)
        // The ApiConfigInitializer will update it from runtime config
        {
            provide: ApiConfiguration,
            useFactory: () => {
                const config = new ApiConfiguration();
                config.rootUrl = environment.apiBaseUrl || ''; // Fallback to empty string
                return config;
            }
        },

        // Highlight.js configuration
        {
            provide: HIGHLIGHT_OPTIONS,
            useValue: {
                coreLibraryLoader: () => import('highlight.js/lib/core'),
                languages: {
                    typescript: () => import('highlight.js/lib/languages/typescript'),
                    javascript: () => import('highlight.js/lib/languages/javascript'),
                    html: () => import('highlight.js/lib/languages/xml'),
                    css: () => import('highlight.js/lib/languages/css'),
                    scss: () => import('highlight.js/lib/languages/scss'),
                    json: () => import('highlight.js/lib/languages/json')
                }
            }
        }
    ]
};
