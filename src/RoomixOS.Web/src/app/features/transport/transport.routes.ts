import { Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';

export const TransportRoutes: Routes = [
    {
        path: '',
        loadComponent: () => import('../guest-experience/components/transport/list/transport-list.component')
            .then(m => m.TransportListComponent),
        canActivate: [AuthGuard]
    }
];
