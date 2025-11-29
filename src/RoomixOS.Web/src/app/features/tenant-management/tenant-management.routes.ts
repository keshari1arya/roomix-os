import { Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';
import { TenantCreateGuard } from './guards/tenant-create.guard';

export const TenantManagementRoutes: Routes = [
    {
        path: '',
        loadComponent: () => import('./components/tenant-smart/tenant-smart.component').then(m => m.TenantSmartComponent),
        canActivate: [AuthGuard]
    },
    {
        path: 'details',
        loadComponent: () => import('./components/tenant-details/tenant-details.component').then(m => m.TenantDetailsComponent),
        canActivate: [AuthGuard]
    },
    {
        path: 'edit',
        loadComponent: () => import('./components/edit-tenant/edit-tenant.component').then(m => m.EditTenantComponent),
        canActivate: [AuthGuard]
    }
];
