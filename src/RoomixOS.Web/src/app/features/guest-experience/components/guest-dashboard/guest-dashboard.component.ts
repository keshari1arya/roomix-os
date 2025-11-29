import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, ChangeDetectorRef, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from 'src/app/material.module';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { GuestLoginSessionResponse, HotelAndRoomResponse, ServiceRequestPriority, ServiceRequestResponse, ServiceRequestStatus, ServiceRequestType } from 'src/app/api-client/models';
import { CoreService } from 'src/app/services/core.service';
import { TablerIconsModule } from 'angular-tabler-icons';
import { AppSettings } from 'src/app/config';
import { TokenRefreshPinDialogComponent } from '../token-refresh-pin-dialog/token-refresh-pin-dialog.component';

// TODO: move to shared folder
interface QuickAction {
  id: string;
  title: string;
  description: string;
  icon: string;
  color: string;
  imgSrc: string;
  route?: string;
  queryParams?: any;
  action?: string;
}

interface DashboardData {
  session: GuestLoginSessionResponse | null;
  activeRequests: ServiceRequestResponse[];
  completedRequests: ServiceRequestResponse[];
  cartItemCount: number;
  isExpired: boolean;
}

@Component({
  selector: 'app-guest-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    TranslateModule,
    TablerIconsModule,
    MatDialogModule
  ],
  templateUrl: './guest-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class GuestDashboardComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Observables
  dashboardData$: Observable<DashboardData>;
  sessionTimeRemaining$: Observable<number>;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;
  hotelAndRoom$: Observable<HotelAndRoomResponse | null>;
  showTokenRefreshDialog$: Observable<boolean>;
  // Quick actions
  quickActions: QuickAction[] = [
    {
      id: 'room-service',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.ROOM_SERVICE',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.ROOM_SERVICE_DESC',
      icon: 'room_service',
      color: 'primary',
      imgSrc: 'assets/images/restaurants/room-service.jpeg',
      route: '/guest/restaurants'
    },
    {
      id: 'spa',
      title: 'HOTEL.SERVICES.SPA',
      description: 'GUEST.SPA.BOOK_TITLE',
      icon: 'spa',
      color: 'primary',
      imgSrc: 'assets/images/spa/spa-selection-dashboard.jpeg',
      route: '/guest/spa'
    },
    {
      id: 'order-history',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.ORDER_HISTORY',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.ORDER_HISTORY_DESC',
      icon: 'receipt_long',
      color: 'primary',
      imgSrc: 'assets/images/orders/order-history.jpeg',
      route: '/guest/orders'
    },
    {
      id: 'housekeeping',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.HOUSEKEEPING',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.HOUSEKEEPING_DESC',
      icon: 'cleaning_services',
      color: 'accent',
      imgSrc: 'assets/images/house-keeping/house-keeping.jpeg',
      route: '/guest/housekeeping'
    },
    {
      id: 'transport',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.TRANSPORT',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.TRANSPORT_DESC',
      icon: 'local_taxi',
      color: 'primary',
      imgSrc: 'assets/images/transport/hotel-transport.jpeg',
      route: '/guest/transport'
    },
    {
      id: 'maintenance',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.MAINTENANCE',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.MAINTENANCE_DESC',
      icon: 'build',
      color: 'warn',
      imgSrc: 'assets/images/maintenance/maintenance.jpeg',
      route: '/guest/maintenance'
    },
    {
      id: 'laundry',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.LAUNDRY',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.LAUNDRY_DESC',
      icon: 'local_laundry_service',
      color: 'primary',
      imgSrc: 'assets/images/laundry/laundry.png',
      route: '/guest/laundry'
    },
    {
      id: 'concierge',
      title: 'GUEST.DASHBOARD.QUICK_ACTIONS.CONCIERGE',
      description: 'GUEST.DASHBOARD.QUICK_ACTIONS.CONCIERGE_DESC',
      icon: 'concierge',
      color: 'primary',
      imgSrc: 'assets/images/concierge/concierge-guest-interface.jpeg',
      route: '/guest/service-requests',
      queryParams: { type: 'concierge' }
    }
  ];
  ServiceRequestPriority: any;

  // Theme options
  options: AppSettings;

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private coreService: CoreService,
    private cdr: ChangeDetectorRef,
    private dialog: MatDialog
  ) {
    this.dashboardData$ = this.store.select(GuestExperienceSelectors.selectGuestDashboardData);
    this.sessionTimeRemaining$ = this.store.select(GuestExperienceSelectors.selectSessionTimeRemaining);
    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
    this.hotelAndRoom$ = this.store.select(GuestExperienceSelectors.selectHotelAndRoom);
    this.showTokenRefreshDialog$ = this.store.select(GuestExperienceSelectors.selectShowTokenRefreshDialog);

    // Initialize theme options
    this.options = this.coreService.getOptions();

    // Create an effect to listen to CoreService changes and trigger change detection
    effect(() => {
      const currentOptions = this.coreService.getOptions();
      this.options = currentOptions;
      this.cdr.markForCheck(); // Trigger change detection for OnPush strategy
    });
  }

  ngOnInit(): void {
    // Load hotel and room data from local storage (if available)
    const hotelName = localStorage.getItem('guest_hotel_name');
    const roomNumber = localStorage.getItem('guest_room_number');

    if (hotelName && roomNumber) {
      // Create a mock HotelAndRoomResponse from local storage data
      const hotelAndRoom: HotelAndRoomResponse = {
        hotelName: hotelName,
        roomNumber: roomNumber
      };

      // Dispatch success action to update the store with stored data
      this.store.dispatch(GuestExperienceActions.getHotelAndRoomSuccess({ hotelAndRoom }));
    }

    // Load service requests on dashboard load
    this.store.dispatch(GuestExperienceActions.loadServiceRequests({}));

    // Subscribe to token refresh dialog state
    let dialogRef: MatDialogRef<TokenRefreshPinDialogComponent> | null = null;
    this.showTokenRefreshDialog$
      .pipe(takeUntil(this.destroy$))
      .subscribe(show => {
        if (show && !dialogRef) {
          // Open the PIN dialog only if not already open
          dialogRef = this.dialog.open(TokenRefreshPinDialogComponent, {
            width: '400px',
            disableClose: true,
            autoFocus: true
          });

          // When dialog closes, dismiss the refresh request and reset dialogRef
          dialogRef.afterClosed()
            .pipe(takeUntil(this.destroy$))
            .subscribe(() => {
              dialogRef = null;
              this.store.dispatch(GuestExperienceActions.dismissTokenRefreshDialog());
            });
        } else if (!show && dialogRef) {
          // If state changed to false and dialog is still open, close it
          dialogRef.close();
          dialogRef = null;
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onQuickAction(action: QuickAction): void {
    if (action.queryParams) {
      this.router.navigate([action.route], { queryParams: action.queryParams });
    } else {
      this.router.navigate([action.route]);
    }
  }

  onViewAllRequests(): void {
    this.router.navigate(['/guest/service-requests']);
  }

  onExtendSession(): void {
    this.store.dispatch(GuestExperienceActions.extendSession({}));
  }

  onLogout(): void {
    this.store.dispatch(GuestExperienceActions.terminateSession({
      reason: 'Guest logout'
    }));

    // Navigate back to PIN entry
    this.router.navigate(['/guest/pin']);
  }

  onClearError(): void {
    this.store.dispatch(GuestExperienceActions.clearError());
  }

  onChangePin(): void {
    // Navigate to PIN change page or open dialog
    this.router.navigate(['/guest/change-pin']);
  }

  onChangePIN(): void {
    // Keep the old method for backward compatibility
    this.onChangePin();
  }

  onScanQRAgain(): void {
    // Navigate back to PIN entry page
    this.router.navigate(['/guest/pin']);
  }

  // Session expiry is now handled by NgRx effects

  getStatusColor(status: ServiceRequestStatus): string {
    switch (status) {
      case 1: return 'warn'; // Pending
      case 2: return 'accent'; // Assigned
      case 3: return 'primary'; // In Progress
      case 4: return 'primary'; // Completed
      case 5: return 'warn'; // Cancelled
      default: return 'primary';
    }
  }

  getPriorityColor(priority: ServiceRequestPriority): string {
    switch (priority) {
      case 1: return 'primary'; // Low
      case 2: return 'accent'; // Normal
      case 3: return 'warn'; // High
      case 4: return 'warn'; // Urgent
      default: return 'primary';
    }
  }

  getRequestImage(requestType: ServiceRequestType | undefined): string {
    // Map request types to images - cycling through available product images
    const imageMap: { [key: string]: string } = {
      'housekeeping': 'assets/images/products/s7.jpg',
      'maintenance': 'assets/images/products/s8.jpg',
      'concierge': 'assets/images/products/s9.jpg',
      'room-service': 'assets/images/restaurants/room-service.jpeg',
      'spa': 'assets/images/products/s1.jpg',
      'transport': 'assets/images/products/s2.jpg'
    };
    const typeKey = requestType ? requestType.toString().toLowerCase() : '';
    return imageMap[typeKey] || 'assets/images/products/s5.jpg';
  }

  // Theme toggle functionality
  setlightDark(theme: string): void {
    this.coreService.setOptions({ theme });
  }

}

