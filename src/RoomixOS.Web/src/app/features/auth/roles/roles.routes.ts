import { Routes } from '@angular/router';
import { RoleListComponent } from './components/role-list/role-list.component';
import { AuthGuard } from 'src/app/core/guards/auth.guard';

export const rolesRoutes: Routes = [
  {
    path: '',
    component: RoleListComponent,
    title: 'Roles Management - RoomixOS'
  },
  {
    path: 'info/:id',
    loadComponent: () => import('./components/role-details/role-details.component').then(m => m.RoleDetailsComponent),
    canActivate: [AuthGuard]
  }
];
