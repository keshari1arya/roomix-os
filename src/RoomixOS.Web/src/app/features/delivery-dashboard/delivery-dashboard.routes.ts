import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { provideState } from '@ngrx/store';
import { RoleGuard } from '../../core/guards/role.guard';
import { KitchenDashboardComponent } from '../kitchen-dashboard/components/kitchen-dashboard/kitchen-dashboard.component';
import { KitchenEffects } from '../kitchen-dashboard/store/kitchen.effects';
import { kitchenReducer } from '../kitchen-dashboard/store/kitchen.reducer';
import { KITCHEN_FEATURE_KEY } from '../kitchen-dashboard/store/kitchen.state';
import { RestaurantsEffects } from '../restaurant-admin/store/restaurants/restaurants.effects';
import { restaurantsReducer } from '../restaurant-admin/store/restaurants/restaurants.reducer';
import { RESTAURANTS_FEATURE_KEY } from '../restaurant-admin/store/restaurants/restaurants.models';

export const deliveryRoutes: Routes = [
  {
    path: '',
    component: KitchenDashboardComponent, // REUSE existing component
    canActivate: [RoleGuard],
    data: { 
      roles: ['Delivery Staff', 'Restaurant Manager', 'Hotel Admin', 'Tenant Admin'],
      dashboardType: 'delivery' // Pass context to component
    },
    providers: [
      provideState(KITCHEN_FEATURE_KEY, kitchenReducer),
      provideEffects(KitchenEffects),
      provideState(RESTAURANTS_FEATURE_KEY, restaurantsReducer),
      provideEffects(RestaurantsEffects)
    ]
  }
];
