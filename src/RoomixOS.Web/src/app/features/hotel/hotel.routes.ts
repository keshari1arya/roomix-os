import { Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';
import { HotelListComponent } from './components/hotel-list/hotel-list.component';

export const HotelRoutes: Routes = [
  {
    path: '',
    component: HotelListComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'create',
    loadComponent: () => import('./components/create-hotel/create-hotel.component').then(m => m.CreateHotelComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'guest-checkin',
    loadComponent: () => import('./components/guest-checkin/guest-checkin.component').then(m => m.GuestCheckInComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'rooms',
    loadComponent: () => import('./components/room/room-list/room-list.component').then(m => m.RoomListComponent),
    canActivate: [AuthGuard]
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./components/edit-hotel/edit-hotel.component').then(m => m.EditHotelComponent),
    canActivate: [AuthGuard]
  },
  {
    path: ':id/rooms',
    loadComponent: () => import('./components/room/room-list/room-list.component').then(m => m.RoomListComponent),
    canActivate: [AuthGuard]
  },
  {
    path: ':id',
    loadComponent: () => import('./components/hotel-details/hotel-details.component').then(m => m.HotelDetailsComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'pin-reset-logs',
    loadComponent: () => import('./components/pin-reset-logs/pin-reset-logs.component').then(m => m.PinResetLogsComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'pin-reset-logs/guests/:guestId',
    loadComponent: () => import('./components/pin-reset-logs/pin-reset-logs.component').then(m => m.PinResetLogsComponent),
    canActivate: [AuthGuard]
  }
];
