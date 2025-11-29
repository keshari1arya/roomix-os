import { Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';

export const HousekeepingRoutes: Routes = [
    {
        path: '',
        loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent),
        canActivate: [AuthGuard]
    }
];

