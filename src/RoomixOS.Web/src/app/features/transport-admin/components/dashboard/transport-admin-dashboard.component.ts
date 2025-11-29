import { Component, OnInit, OnDestroy, ChangeDetectionStrategy, AfterViewInit, ViewChildren, QueryList, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { takeUntil, map } from 'rxjs/operators';
import { MatDialog } from '@angular/material/dialog';
import { MaterialModule } from 'src/app/material.module';
import { TranslateModule } from '@ngx-translate/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { AppState } from 'src/app/store/app.state';
import { selectCurrentHotelId, selectHasHotels } from 'src/app/store/app.selectors';
import { AuthService } from 'src/app/core/services/auth.service';
import { TablerIconsModule } from 'angular-tabler-icons';
import { NoHotelComponent } from 'src/app/shared/components/no-hotel/no-hotel.component';
import * as TransportAdminActions from '../../store/transport-admin.actions';
import * as TransportAdminSelectors from '../../store/transport-admin.selectors';
import { TransportRequestResponse, TransportStatus } from 'src/app/api-client/models';
import { AssignDriverDialogComponent } from '../dialogs/assign-driver-dialog.component';
import { UpdateStatusDialogComponent } from '../dialogs/update-status-dialog.component';
import { CompleteRequestDialogComponent } from '../dialogs/complete-request-dialog.component';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-transport-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    TranslateModule,
    TablerIconsModule,
    NoHotelComponent
  ],
  templateUrl: './transport-admin-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransportAdminDashboardComponent implements OnInit, OnDestroy, AfterViewInit {
  private destroy$ = new Subject<void>();
  private currentHotelId: string | null = null;

  activeRequests$: Observable<TransportRequestResponse[]>;
  completedRequests$: Observable<TransportRequestResponse[]>;
  allRequests$: Observable<TransportRequestResponse[]>;
  loading$: Observable<boolean>;
  error$: Observable<string | null>;
  userRoles$: Observable<string[]>;
  isManager$: Observable<boolean>;
  isDriver$: Observable<boolean>;
  hasHotels$: Observable<boolean>;

  // Sync values for template usage
  isDriver = false;
  isManager = false;

  // TransportStatus enum for template
  TransportStatus = TransportStatus;

  // Table data sources
  activeDataSource = new MatTableDataSource<TransportRequestResponse>([]);
  completedDataSource = new MatTableDataSource<TransportRequestResponse>([]);
  allDataSource = new MatTableDataSource<TransportRequestResponse>([]);


  @ViewChildren(MatPaginator) paginators!: QueryList<MatPaginator>;

  constructor(
    private store: Store<AppState>,
    private dialog: MatDialog,
    private authService: AuthService,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef
  ) {
    this.activeRequests$ = this.store.select(TransportAdminSelectors.selectActiveRequests);
    this.completedRequests$ = this.store.select(TransportAdminSelectors.selectCompletedRequests);
    this.allRequests$ = this.store.select(TransportAdminSelectors.selectAllRequests);
    this.loading$ = this.store.select(TransportAdminSelectors.selectLoading);
    this.error$ = this.store.select(TransportAdminSelectors.selectError);
    this.userRoles$ = this.authService.currentUser$.pipe(
      map(user => user?.roles || [])
    );

    this.isManager$ = this.userRoles$.pipe(
      map(roles => roles.includes('Transport Manager') || roles.includes('Hotel Admin') || roles.includes('Tenant Admin'))
    );

    this.isDriver$ = this.userRoles$.pipe(
      map(roles => roles.includes('Driver'))
    );

    this.hasHotels$ = this.store.select(selectHasHotels);
  }

  ngOnInit(): void {
    // Subscribe to role observables to update sync values
    this.isDriver$.pipe(takeUntil(this.destroy$)).subscribe(isDriver => {
      this.isDriver = isDriver;
    });

    this.isManager$.pipe(takeUntil(this.destroy$)).subscribe(isManager => {
      this.isManager = isManager;
    });

    // Subscribe to data and update data sources
    this.activeRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
      this.activeDataSource.data = requests || [];
      // Re-assign paginator after data update to ensure it works
      setTimeout(() => this.assignPaginators(), 0);
    });

    this.completedRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
      this.completedDataSource.data = requests || [];
      // Re-assign paginator after data update to ensure it works
      setTimeout(() => this.assignPaginators(), 0);
    });

    this.allRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
      this.allDataSource.data = requests || [];
      // Re-assign paginator after data update to ensure it works
      setTimeout(() => this.assignPaginators(), 0);
    });

    this.store.select(selectCurrentHotelId).pipe(
      takeUntil(this.destroy$)
    ).subscribe(hotelId => {
      this.currentHotelId = hotelId;
      if (hotelId) {
        this.store.dispatch(TransportAdminActions.loadRequests({ hotelId }));
        this.store.dispatch(TransportAdminActions.startAutoRefresh({ hotelId }));
      }
    });
  }

  ngAfterViewInit(): void {
    // Assign paginators to data sources
    // Since tabs are lazy-loaded, we need to wait for them to be rendered
    this.paginators.changes.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.assignPaginators();
    });

    // Initial assignment with delay to account for lazy-loaded tabs
    setTimeout(() => {
      this.assignPaginators();
    }, 100);
  }

  private assignPaginators(): void {
    const paginatorsArray = this.paginators.toArray();
    // Assign paginators as they become available (tabs are lazy-loaded)
    // Always reassign to ensure they're connected, even if already assigned
    if (paginatorsArray.length > 0) {
      this.allDataSource.paginator = paginatorsArray[0];
    }
    if (paginatorsArray.length > 1) {
      this.activeDataSource.paginator = paginatorsArray[1];
    }
    if (paginatorsArray.length > 2) {
      this.completedDataSource.paginator = paginatorsArray[2];
    }
  }

  ngOnDestroy(): void {
    this.store.dispatch(TransportAdminActions.stopAutoRefresh());
    this.destroy$.next();
    this.destroy$.complete();
  }

  onRefresh(): void {
    if (this.currentHotelId) {
      this.store.dispatch(TransportAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
    }
  }

  onAssignDriver(request: TransportRequestResponse, isDriver: boolean): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(AssignDriverDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id,
        isDriver
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(TransportAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }


  canReassignDriver(request: TransportRequestResponse): boolean {
    // Only managers can reassign, and only for non-completed/cancelled requests
    return this.isManager && 
           request.status !== TransportStatus.$4 && 
           request.status !== TransportStatus.$5;
  }

  getDriverDisplayName(request: TransportRequestResponse): string {
    // Always return the driver name or "Unassigned"
    return request.assignedToDriverName || 'Unassigned';
  }

  onStartTrip(request: TransportRequestResponse): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(UpdateStatusDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id,
        currentStatus: request.status,
        action: 'start'
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(TransportAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  onCompleteRequest(request: TransportRequestResponse): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(CompleteRequestDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id!,
        estimatedDurationMinutes: 60 // Default value
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(TransportAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  canAssign(request: TransportRequestResponse): boolean {
    // Both drivers and managers can assign on Pending requests
    // Drivers can only assign to themselves, managers can assign to anyone
    return request.status === TransportStatus.$1; // Pending
  }

  canStart(request: TransportRequestResponse): boolean {
    return request.status === TransportStatus.$2; // Assigned
  }

  canComplete(request: TransportRequestResponse): boolean {
    return request.status === TransportStatus.$3; // InProgress
  }

  applyFilter(event: Event | string): void {
    const filterValue = typeof event === 'string' ? event : (event.target as HTMLInputElement).value;
    const trimmedValue = filterValue.trim().toLowerCase();
    
    this.activeDataSource.filter = trimmedValue;
    this.completedDataSource.filter = trimmedValue;
    this.allDataSource.filter = trimmedValue;

    // Custom filter predicate
    const filterPredicate = (request: TransportRequestResponse, filter: string) => {
      if (!filter) return true;
      const search = filter.toLowerCase();
      const transportTypeStr = request.transportType?.toString() || '';
      return (
        transportTypeStr.toLowerCase().includes(search) ||
        request.pickupLocation?.toLowerCase().includes(search) ||
        request.assignedToDriverName?.toLowerCase().includes(search) ||
        request.status?.toString().toLowerCase().includes(search) ||
        this.getStatusString(request.status).toLowerCase().includes(search)
      );
    };

    this.activeDataSource.filterPredicate = filterPredicate;
    this.completedDataSource.filterPredicate = filterPredicate;
    this.allDataSource.filterPredicate = filterPredicate;

    // Reset pagination for all data sources
    this.paginators?.forEach(paginator => {
      if (paginator) {
        paginator.firstPage();
      }
    });
  }

  getStatusString(status: TransportStatus | undefined): string {
    if (!status) return 'Unknown';
    switch (status) {
      case TransportStatus.$1: return 'Pending';
      case TransportStatus.$2: return 'Assigned';
      case TransportStatus.$3: return 'InProgress';
      case TransportStatus.$4: return 'Completed';
      case TransportStatus.$5: return 'Cancelled';
      default: return 'Unknown';
    }
  }

  getStatusColor(status: TransportStatus | undefined): string {
    if (!status) return 'default';
    switch (status) {
      case TransportStatus.$1: return 'warn';
      case TransportStatus.$2: return 'primary';
      case TransportStatus.$3: return 'accent';
      case TransportStatus.$4: return 'primary';
      case TransportStatus.$5: return 'default';
      default: return 'default';
    }
  }

  getStatusColorStyle(status: TransportStatus | undefined): { backgroundColor: string; color: string } {
    if (!status) {
      return { backgroundColor: '#e0e0e0', color: '#000' };
    }
    
    switch (status) {
      case TransportStatus.$1: // Pending
        return { backgroundColor: 'rgba(255, 152, 0, 0.1)', color: '#f57c00' };
      case TransportStatus.$2: // Assigned
        return { backgroundColor: 'rgba(25, 118, 210, 0.1)', color: '#1976d2' };
      case TransportStatus.$3: // InProgress
        return { backgroundColor: 'rgba(156, 39, 176, 0.1)', color: '#9c27b0' };
      case TransportStatus.$4: // Completed
        return { backgroundColor: 'rgba(76, 175, 80, 0.1)', color: '#388e3c' };
      case TransportStatus.$5: // Cancelled
        return { backgroundColor: 'rgba(158, 158, 158, 0.1)', color: '#616161' };
      default:
        return { backgroundColor: '#e0e0e0', color: '#000' };
    }
  }
}
