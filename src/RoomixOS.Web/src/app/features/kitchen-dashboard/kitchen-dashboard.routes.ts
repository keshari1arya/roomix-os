import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { provideState } from '@ngrx/store';
import { KitchenEffects } from './store/kitchen.effects';
import { kitchenReducer } from './store/kitchen.reducer';
import { KITCHEN_FEATURE_KEY } from './store/kitchen.state';
import { RestaurantsEffects } from '../restaurant-admin/store/restaurants/restaurants.effects';
import { restaurantsReducer } from '../restaurant-admin/store/restaurants/restaurants.reducer';
import { RESTAURANTS_FEATURE_KEY } from '../restaurant-admin/store/restaurants/restaurants.models';
import { AuthGuard } from '../../core/guards/auth.guard';
import { RoleGuard } from '../../core/guards/role.guard';

export const KitchenDashboardRoutes: Routes = [
  {
    path: '',
    canActivate: [RoleGuard],
    data: { 
      roles: ['Kitchen Staff', 'Restaurant Manager', 'Hotel Admin', 'Tenant Admin'],
      dashboardType: 'kitchen'
    },
    providers: [
      provideState(KITCHEN_FEATURE_KEY, kitchenReducer),
      provideEffects(KitchenEffects),
      provideState(RESTAURANTS_FEATURE_KEY, restaurantsReducer),
      provideEffects(RestaurantsEffects)
    ],
    loadComponent: () => import('./components/kitchen-dashboard/kitchen-dashboard.component').then(m => m.KitchenDashboardComponent)
  }
];
