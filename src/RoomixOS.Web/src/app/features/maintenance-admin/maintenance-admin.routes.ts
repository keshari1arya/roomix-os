import { Routes } from '@angular/router';

export const MaintenanceAdminRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/dashboard/maintenance-admin-dashboard.component')
      .then(m => m.MaintenanceAdminDashboardComponent)
  }
];

