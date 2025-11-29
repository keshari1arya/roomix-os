import { Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';
import { RoleGuard } from '../../core/guards/role.guard';
import { UsersEffects } from './store/users.effects';
import { usersReducer } from './store/users.reducer';
import { provideState } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { USERS_FEATURE_KEY } from './store/users.state';

export const UsersRoutes: Routes = [
    {
        path: '',
        // canActivate: [AuthGuard, RoleGuard],
        // data: { allowedRoles: ['Admin', 'Manager'] },
        providers: [
            provideState(USERS_FEATURE_KEY, usersReducer),
            provideEffects(UsersEffects)
        ],
        children: [
            {
                path: '',
                loadComponent: () => import('./components/user-list/user-list.component').then(m => m.UserListComponent)
            }
        ]
    }
];
