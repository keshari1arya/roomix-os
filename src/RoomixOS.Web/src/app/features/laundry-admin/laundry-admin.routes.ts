import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { provideState } from '@ngrx/store';
import { laundryAdminReducer } from './store/laundry-admin.reducer';
import { LaundryAdminEffects } from './store/laundry-admin.effects';

export const LaundryAdminRoutes: Routes = [
  {
    path: '',
    providers: [
      provideState('laundryAdmin', laundryAdminReducer),
      provideEffects(LaundryAdminEffects)
    ],
    loadComponent: () => import('./components/dashboard/laundry-admin-dashboard.component')
      .then(m => m.LaundryAdminDashboardComponent)
  }
];

