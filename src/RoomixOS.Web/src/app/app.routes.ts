import { Routes } from '@angular/router';
import { BlankComponent } from './layouts/blank/blank.component';
import { FullComponent } from './layouts/full/full.component';
import { AuthGuard } from './core/guards/auth.guard';

export const routes: Routes = [
    {
        path: '',
        component: FullComponent,
        children: [
            {
                path: '',
                redirectTo: '/dashboard',
                pathMatch: 'full',
            },
            {
                path: "dashboard",
                loadChildren: () =>
                    import("./features/dashboard/dashboard.routes").then((m) => m.DashboardRoutes),
            },
            {
                path: "tenant-management",
                loadChildren: () =>
                    import("./features/tenant-management/tenant-management.routes").then((m) => m.TenantManagementRoutes),
            },
            {
                path: "hotel",
                loadChildren: () =>
                    import("./features/hotel/hotel.routes").then((m) => m.HotelRoutes),
            },
            {
                path: 'users',
                loadChildren: () =>
                    import('./features/users/users.routes').then((m) => m.UsersRoutes),
            },
            {
                path: 'admin/restaurant',
                loadChildren: () =>
                    import('./features/restaurant-admin/restaurant-admin.routes').then(
                        (m) => m.RestaurantAdminRoutes
                    ),
            },
            {
                path: 'kitchen',
                loadChildren: () =>
                    import('./features/kitchen-dashboard/kitchen-dashboard.routes').then(
                        (m) => m.KitchenDashboardRoutes
                    ),
            },
            {
                path: 'delivery',
                loadChildren: () =>
                    import('./features/delivery-dashboard/delivery-dashboard.routes').then(
                        (m) => m.deliveryRoutes
                    ),
            },
            {
                path: 'roles',
                loadChildren: () =>
                    import('./features/auth/roles/roles.routes').then(
                        (m) => m.rolesRoutes
                    ),
                canActivate: [AuthGuard]
            },
            {
                path: 'permissions',
                loadChildren: () =>
                    import('./features/auth/permissions/permissions.routes').then(
                        (m) => m.PermissionsRoutes
                    ),
                canActivate: [AuthGuard]
            },
            {
                path: 'profile',
                loadChildren: () => import('./features/Profile/profile.routes').then(m => m.ProfileRoutes),
                canActivate: [AuthGuard]
            },
            {
                path: 'spa',
                loadChildren: () => import('./features/spa/spa.routes').then(m => m.SpaRoutes),
                canActivate: [AuthGuard]
            },
            {
                path: 'housekeeping',
                loadChildren: () => import('./features/housekeeping/housekeeping.routes').then(m => m.HousekeepingRoutes),
                canActivate: [AuthGuard]
            },
            {
                path: 'transport-admin',
                loadChildren: () => import('./features/transport-admin/transport-admin.routes').then(m => m.TransportAdminRoutes),
                canActivate: [AuthGuard]
            },
            {
                path: 'maintenance-admin',
                loadChildren: () => import('./features/maintenance-admin/maintenance-admin.routes').then(m => m.MaintenanceAdminRoutes),
                canActivate: [AuthGuard]
            },
            {
                path: 'laundry-admin',
                loadChildren: () => import('./features/laundry-admin/laundry-admin.routes').then(m => m.LaundryAdminRoutes),
                canActivate: [AuthGuard]
            }
        ],
    },
    {
        path: '',
        component: BlankComponent,
        children: [
            {
                path: 'auth',
                loadChildren: () =>
                    import('./features/auth/auth.routes').then(
                        (m) => m.AuthRoutes
                    ),
            },
            {
                path: 'guest',
                loadChildren: () =>
                    import('./features/guest-experience/guest-experience.routes').then(
                        (m) => m.GuestExperienceRoutes
                    ),
            },
        ],
    },
    {
        path: '**',
        redirectTo: 'auth/error',
    },
];
