import { Routes } from '@angular/router';
import { provideState } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { PERMISSIONS_FEATURE_KEY } from './store/permissions.state';
import { permissionsReducer } from './store/permissions.reducer';
import { PermissionsEffects } from './store/permissions.effects';
import { AuthGuard } from 'src/app/core/guards/auth.guard';
import { RoleGuard } from 'src/app/core/guards/role.guard';

export const PermissionsRoutes: Routes = [
  {
    path: '',
    canActivate: [AuthGuard, RoleGuard],
    data: {
      allowedRoles: ['System Administrator']
    },
    providers: [
      provideState(PERMISSIONS_FEATURE_KEY, permissionsReducer),
      provideEffects(PermissionsEffects)
    ],
    children: [
      {
        path: '',
        loadComponent: () => import('./components/permission-list/permission-list.component').then(m => m.PermissionListComponent)
      }
    ]
  }
];

