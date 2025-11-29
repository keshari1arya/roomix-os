import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { provideState } from '@ngrx/store';
import { MenusEffects } from './store/menus/menus.effects';
import { menusReducer } from './store/menus/menus.reducer';
import { MENUS_FEATURE_KEY } from './store/menus/menus.models';
import { CategoriesEffects } from './store/categories/categories.effects';
import { categoriesReducer } from './store/categories/categories.reducer';
import { CATEGORIES_FEATURE_KEY } from './store/categories/categories.models';
import { MenuItemsEffects } from './store/menuitems/menuitems.effects';
import { menuitemsReducer } from './store/menuitems/menuitems.reducer';
import { MENUITEMS_FEATURE_KEY } from './store/menuitems/menuitems.models';
import { RestaurantsEffects } from './store/restaurants/restaurants.effects';
import { restaurantsReducer } from './store/restaurants/restaurants.reducer';
import { RESTAURANTS_FEATURE_KEY } from './store/restaurants/restaurants.models';
import { PermissionGuard } from '../../core/guards/permission.guard';
import { AuthGuard } from '../../core/guards/auth.guard';
import { RoleGuard } from '../../core/guards/role.guard';

export const RestaurantAdminRoutes: Routes = [
  {
    path: '',
    // canActivate: [AuthGuard, RoleGuard],
    // data: { allowedRoles: ['SystemAdministrator', 'TenantAdmin', 'HotelAdmin', 'RestaurantManager'] },
    providers: [
      provideState(RESTAURANTS_FEATURE_KEY, restaurantsReducer),
      provideState(MENUS_FEATURE_KEY, menusReducer),
      provideState(CATEGORIES_FEATURE_KEY, categoriesReducer),
      provideState(MENUITEMS_FEATURE_KEY, menuitemsReducer),
      provideEffects(RestaurantsEffects, MenusEffects, CategoriesEffects, MenuItemsEffects)
    ],
    children: [
      {
        path: '',
        // canActivate: [PermissionGuard],
        data: { requiredPermission: { resource: 'Restaurants', action: 'View' } },
        loadComponent: () => import('./components/restaurant-selection/restaurant-selection.component').then(m => m.RestaurantSelectionComponent)
      },
      {
        path: ':restaurantId',
        children: [
          {
            path: '',
            redirectTo: 'menus',
            pathMatch: 'full'
          },
          {
            path: 'menus',
            // canActivate: [PermissionGuard],
            data: { requiredPermission: { resource: 'Menus', action: 'View' } },
            loadComponent: () => import('./components/menus/menus.component').then(m => m.MenusComponent)
          },
          {
            path: 'menus/menu/:menuId',
            // canActivate: [PermissionGuard],
            data: { requiredPermission: { resource: 'Menus', action: 'View' } },
            loadComponent: () => import('./components/menu-details/menu-details.component').then(m => m.MenuDetailsComponent)
          },
          {
            path: 'menus/menu/:menuId/categories',
            // canActivate: [PermissionGuard],
            // data: { requiredPermission: { resource: 'MenuCategories', action: 'View' } },
            loadComponent: () => import('./components/categories/categories.component').then(m => m.CategoriesComponent)
          },
          {
            path: 'menus/menu/:menuId/menuitems',
            // canActivate: [PermissionGuard],
            // data: { requiredPermission: { resource: 'MenuItems', action: 'View' } },
            loadComponent: () => import('./components/menuitems/menuitems.component').then(m => m.MenuItemsComponent)
          }
        ]
      }
    ]
  }
];


