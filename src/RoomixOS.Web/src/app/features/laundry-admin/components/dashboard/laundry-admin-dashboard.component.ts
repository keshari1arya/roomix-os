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
import * as LaundryAdminActions from '../../store/laundry-admin.actions';
import * as LaundryAdminSelectors from '../../store/laundry-admin.selectors';
import { AssignLaundryStaffDialogComponent } from '../dialogs/assign-laundry-staff-dialog.component';
import { UpdateLaundryStatusDialogComponent } from '../dialogs/update-laundry-status-dialog.component';
import { LogProcessingStageDialogComponent } from '../dialogs/log-processing-stage-dialog.component';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-laundry-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    TranslateModule,
    TablerIconsModule,
    NoHotelComponent
  ],
  templateUrl: './laundry-admin-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LaundryAdminDashboardComponent implements OnInit, OnDestroy, AfterViewInit {
  private destroy$ = new Subject<void>();
  private currentHotelId: string | null = null;

  activeRequests$: Observable<any[]>;
  completedRequests$: Observable<any[]>;
  allRequests$: Observable<any[]>;
  loading$: Observable<boolean>;
  error$: Observable<string | null>;
  userRoles$: Observable<string[]>;
  isManager$: Observable<boolean>;
  isStaff$: Observable<boolean>;
  hasHotels$: Observable<boolean>;

  // Sync values for template usage
  isStaff = false;
  isManager = false;

  // Table data sources
  activeDataSource = new MatTableDataSource<any>([]);
  completedDataSource = new MatTableDataSource<any>([]);
  allDataSource = new MatTableDataSource<any>([]);

  @ViewChildren(MatPaginator) paginators!: QueryList<MatPaginator>;

  displayedColumns: string[] = ['roomNumber', 'serviceType', 'expressOption', 'status', 'pickupScheduledFor', 'totalItems', 'assignedTo', 'actions'];

  constructor(
    private store: Store<AppState>,
    private dialog: MatDialog,
    private authService: AuthService,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef
  ) {
    this.activeRequests$ = this.store.select(LaundryAdminSelectors.selectActiveRequests);
    this.completedRequests$ = this.store.select(LaundryAdminSelectors.selectCompletedRequests);
    this.allRequests$ = this.store.select(LaundryAdminSelectors.selectAllRequests);
    this.loading$ = this.store.select(LaundryAdminSelectors.selectLoading);
    this.error$ = this.store.select(LaundryAdminSelectors.selectError);
    this.userRoles$ = this.authService.currentUser$.pipe(
      map(user => user?.roles || [])
    );

    this.isManager$ = this.userRoles$.pipe(
      map(roles => roles.includes('Laundry Manager') || roles.includes('Hotel Admin') || roles.includes('Tenant Admin'))
    );

    this.isStaff$ = this.userRoles$.pipe(
      map(roles => roles.includes('Laundry Staff') || roles.includes('Laundry Manager'))
    );

    this.hasHotels$ = this.store.select(selectHasHotels);
  }

  ngOnInit(): void {
    // Subscribe to role observables to update sync values
    this.isStaff$.pipe(takeUntil(this.destroy$)).subscribe(isStaff => {
      this.isStaff = isStaff;
    });

    this.isManager$.pipe(takeUntil(this.destroy$)).subscribe(isManager => {
      this.isManager = isManager;
    });

    // Subscribe to data and update data sources
    this.activeRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
      this.activeDataSource.data = requests || [];
      setTimeout(() => this.assignPaginators(), 0);
    });

    this.completedRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
      this.completedDataSource.data = requests || [];
      setTimeout(() => this.assignPaginators(), 0);
    });

    this.allRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
      this.allDataSource.data = requests || [];
      setTimeout(() => this.assignPaginators(), 0);
    });

    this.store.select(selectCurrentHotelId).pipe(
      takeUntil(this.destroy$)
    ).subscribe(hotelId => {
      this.currentHotelId = hotelId;
      if (hotelId) {
        this.store.dispatch(LaundryAdminActions.loadProcessingQueue({ hotelId }));
        this.store.dispatch(LaundryAdminActions.startAutoRefresh({ hotelId }));
      }
    });
  }

  ngAfterViewInit(): void {
    this.paginators.changes.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.assignPaginators();
    });

    setTimeout(() => {
      this.assignPaginators();
    }, 100);
  }

  private assignPaginators(): void {
    const paginatorsArray = this.paginators.toArray();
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
    this.store.dispatch(LaundryAdminActions.stopAutoRefresh());
    this.destroy$.next();
    this.destroy$.complete();
  }

  onRefresh(): void {
    if (this.currentHotelId) {
      this.store.dispatch(LaundryAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
    }
  }

  onAssignStaff(request: any, isStaff: boolean): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(AssignLaundryStaffDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id,
        isStaff
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(LaundryAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  canAssign(request: any): boolean {
    return request.status === 1; // Pending
  }

  canUpdateStatus(request: any): boolean {
    return request.status !== 7 && request.status !== 8; // Not Delivered or Cancelled
  }

  canLogStage(request: any): boolean {
    return request.status === 3 || request.status === 4; // PickedUp or InProgress
  }

  canReassignStaff(request: any): boolean {
    // Only managers can reassign, and only for non-delivered/cancelled requests
    return this.isManager && 
           request.status !== 7 && 
           request.status !== 8; // Not Delivered or Cancelled
  }

  getStaffDisplayName(request: any): string {
    return request.assignedToUserName || 'Unassigned';
  }

  onUpdateStatus(request: any): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(UpdateLaundryStatusDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id,
        currentStatus: request.status
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(LaundryAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  onLogProcessingStage(request: any): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(LogProcessingStageDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(LaundryAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  applyFilter(event: Event | string): void {
    const filterValue = typeof event === 'string' ? event : (event.target as HTMLInputElement).value;
    const trimmedValue = filterValue.trim().toLowerCase();
    
    this.activeDataSource.filter = trimmedValue;
    this.completedDataSource.filter = trimmedValue;
    this.allDataSource.filter = trimmedValue;

    const filterPredicate = (request: any, filter: string) => {
      if (!filter) return true;
      const search = filter.toLowerCase();
      return (
        request.roomNumber?.toLowerCase().includes(search) ||
        this.getServiceTypeString(request.serviceType)?.toLowerCase().includes(search) ||
        this.getExpressOptionString(request.expressOption)?.toLowerCase().includes(search) ||
        this.getStatusString(request.status)?.toLowerCase().includes(search) ||
        request.assignedToUserName?.toLowerCase().includes(search)
      );
    };

    this.activeDataSource.filterPredicate = filterPredicate;
    this.completedDataSource.filterPredicate = filterPredicate;
    this.allDataSource.filterPredicate = filterPredicate;

    this.paginators?.forEach(paginator => {
      if (paginator) {
        paginator.firstPage();
      }
    });
  }

  getStatusString(status: number | undefined): string {
    if (!status) return 'Unknown';
    switch (status) {
      case 1: return 'Pending';
      case 2: return 'Scheduled';
      case 3: return 'PickedUp';
      case 4: return 'InProgress';
      case 5: return 'ReadyForDelivery';
      case 6: return 'OutForDelivery';
      case 7: return 'Delivered';
      case 8: return 'Cancelled';
      default: return 'Unknown';
    }
  }

  getServiceTypeString(type: number | undefined): string {
    if (!type) return 'Unknown';
    switch (type) {
      case 1: return 'Wash Only';
      case 2: return 'Wash & Dry';
      case 3: return 'Wash & Iron';
      case 4: return 'Dry Clean';
      default: return 'Unknown';
    }
  }

  getExpressOptionString(option: number | undefined): string {
    if (!option) return 'Standard';
    switch (option) {
      case 1: return 'Standard';
      case 2: return '2-Hour Express';
      case 3: return 'Same Day';
      case 4: return 'Next Day';
      default: return 'Standard';
    }
  }

  getStatusColorStyle(status: number | undefined): { backgroundColor: string; color: string } {
    if (!status) {
      return { backgroundColor: '#e0e0e0', color: '#000' };
    }
    
    switch (status) {
      case 1: // Pending
        return { backgroundColor: 'rgba(255, 152, 0, 0.1)', color: '#f57c00' };
      case 2: // Scheduled
        return { backgroundColor: 'rgba(25, 118, 210, 0.1)', color: '#1976d2' };
      case 3: // PickedUp
        return { backgroundColor: 'rgba(156, 39, 176, 0.1)', color: '#9c27b0' };
      case 4: // InProgress
        return { backgroundColor: 'rgba(63, 81, 181, 0.1)', color: '#3f51b5' };
      case 5: // ReadyForDelivery
        return { backgroundColor: 'rgba(0, 150, 136, 0.1)', color: '#009688' };
      case 6: // OutForDelivery
        return { backgroundColor: 'rgba(255, 193, 7, 0.1)', color: '#ffc107' };
      case 7: // Delivered
        return { backgroundColor: 'rgba(76, 175, 80, 0.1)', color: '#388e3c' };
      case 8: // Cancelled
        return { backgroundColor: 'rgba(158, 158, 158, 0.1)', color: '#616161' };
      default:
        return { backgroundColor: '#e0e0e0', color: '#000' };
    }
  }

  getExpressColor(option: number | undefined): string {
    if (!option) return 'default';
    switch (option) {
      case 2: // TwoHour
      case 3: // SameDay
        return 'warn';
      case 4: // NextDay
        return 'accent';
      default:
        return 'primary';
    }
  }

  formatDate(date: string | Date | null | undefined): string {
    if (!date) return 'N/A';
    const d = new Date(date);
    return d.toLocaleString();
  }
}

