import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { provideState } from '@ngrx/store';
import { guestSpaReducer } from './spa/store/guest-spa.reducer';
import { GuestSpaEffects } from './spa/store/guest-spa.effects';
import { GuestAuthGuard } from 'src/app/core/guards/guest-auth.guard';

export const GuestExperienceRoutes: Routes = [
  {
    path: '',
    redirectTo: 'pin',
    pathMatch: 'full'
  },
  {
    path: 'verify-pin',
    loadComponent: () => import('./components/pin-entry/pin-entry.component').then(m => m.PinEntryComponent)
  },
  {
    path: 'reset-pin',
    loadComponent: () => import('./components/pin-reset/pin-reset.component').then(m => m.PinResetComponent)
  },
  {
    path: 'change-pin',
    loadComponent: () => import('./components/pin-change/pin-change.component').then(m => m.PinChangeComponent)
  },
  {
    path: 'dashboard',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/guest-dashboard/guest-dashboard.component').then(m => m.GuestDashboardComponent)
  },
  {
    path: 'restaurants',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/guest-restaurant-selection/guest-restaurant-selection.component').then(m => m.GuestRestaurantSelectionComponent)
  },
  {
    path: 'restaurants/:restaurantId/menu',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/room-service/room-service.component').then(m => m.RoomServiceComponent)
  },
  {
    path: 'room-service',
    redirectTo: 'restaurants',
    pathMatch: 'full'
  },
  {
    path: 'service-requests',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/service-requests/service-requests.component').then(m => m.ServiceRequestsComponent)
  },
  {
    path: 'maintenance/:id',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/maintenance/request-details/maintenance-request-details.component').then(m => m.MaintenanceRequestDetailsComponent)
  },
  {
    path: 'maintenance',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/maintenance/list/maintenance-list.component').then(m => m.MaintenanceListComponent)
  },
  {
    path: 'laundry/:id',
    loadComponent: () => import('./components/laundry/request-details/laundry-request-details.component').then(m => m.LaundryRequestDetailsComponent)
  },
  {
    path: 'laundry',
    loadComponent: () => import('./components/laundry/list/laundry-list.component').then(m => m.LaundryListComponent)
  },
  {
    path: 'cart',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/cart-management/cart-management.component').then(m => m.CartManagementComponent)
  },
  {
    path: 'orders',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/order-history/order-history.component').then(m => m.OrderHistoryComponent)
  },
  {
    path: 'orders/:orderId',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/order-details/order-details.component').then(m => m.OrderDetailsComponent)
  },
  {
    path: 'orders/:orderId/track',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/cart-management/order-tracking/order-tracking.component').then(m => m.OrderTrackingComponent)
  },
  {
    path: 'housekeeping',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/housekeeping/list/housekeeping-list.component').then(m => m.HousekeepingListComponent)
  },
  {
    path: 'housekeeping/:id',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/housekeeping/request-details/housekeeping-request-details.component').then(m => m.HousekeepingRequestDetailsComponent)
  },
  {
    path: 'transport',
    canActivate: [GuestAuthGuard],
    loadComponent: () => import('./components/transport/list/transport-list.component').then(m => m.TransportListComponent)
  },
  {
    path: 'spa',
    canActivate: [GuestAuthGuard],
    providers: [provideState('guestSpa', guestSpaReducer), provideEffects(GuestSpaEffects)],
    loadComponent: () => import('./components/guest-spa/selection/guest-spa-selection.component').then(m => m.GuestSpaSelectionComponent)
  },
  {
    path: 'spa/treatments/:id',
    canActivate: [GuestAuthGuard],
    providers: [provideState('guestSpa', guestSpaReducer), provideEffects(GuestSpaEffects)],
    loadComponent: () => import('./components/guest-spa/treatment-details/guest-spa-treatment-details.component').then(m => m.GuestSpaTreatmentDetailsComponent)
  },
  {
    path: 'spa/booking',
    canActivate: [GuestAuthGuard],
    providers: [provideState('guestSpa', guestSpaReducer), provideEffects(GuestSpaEffects)],
    loadComponent: () => import('./components/guest-spa/booking/guest-spa-booking.component').then(m => m.GuestSpaBookingComponent)
  },
  {
    path: 'spa/appointments',
    canActivate: [GuestAuthGuard],
    providers: [provideState('guestSpa', guestSpaReducer), provideEffects(GuestSpaEffects)],
    loadComponent: () => import('./components/guest-spa/appointments/guest-spa-appointments.component').then(m => m.GuestSpaAppointmentsComponent)
  }
];
