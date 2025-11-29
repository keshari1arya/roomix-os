import { Routes } from '@angular/router';
import { AuthGuard } from 'src/app/core/guards/auth.guard';

export const ProfileRoutes: Routes = [
    {
        path: '',
        loadComponent: () => import('./components/staff-profile/staff-profile.component').then(m => m.StaffProfileComponent),
        canActivate: [AuthGuard]
    },
];