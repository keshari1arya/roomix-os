import { Routes } from '@angular/router';

export const TransportAdminRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/dashboard/transport-admin-dashboard.component')
      .then(m => m.TransportAdminDashboardComponent)
  }
];
