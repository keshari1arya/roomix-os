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
import * as MaintenanceAdminActions from '../../store/maintenance-admin.actions';
import * as MaintenanceAdminSelectors from '../../store/maintenance-admin.selectors';
import { AssignStaffDialogComponent } from '../dialogs/assign-staff-dialog.component';
import { UpdateStatusDialogComponent } from '../dialogs/update-status-dialog.component';
import { CompleteRequestDialogComponent } from '../dialogs/complete-request-dialog.component';
import { CreateRequestDialogComponent } from '../dialogs/create-request-dialog.component';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-maintenance-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    TranslateModule,
    TablerIconsModule,
    NoHotelComponent
  ],
  templateUrl: './maintenance-admin-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MaintenanceAdminDashboardComponent implements OnInit, OnDestroy, AfterViewInit {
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

  constructor(
    private store: Store<AppState>,
    private dialog: MatDialog,
    private authService: AuthService,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef
  ) {
    this.activeRequests$ = this.store.select(MaintenanceAdminSelectors.selectActiveRequests);
    this.completedRequests$ = this.store.select(MaintenanceAdminSelectors.selectCompletedRequests);
    this.allRequests$ = this.store.select(MaintenanceAdminSelectors.selectAllRequests);
    this.loading$ = this.store.select(MaintenanceAdminSelectors.selectLoading);
    this.error$ = this.store.select(MaintenanceAdminSelectors.selectError);
    this.userRoles$ = this.authService.currentUser$.pipe(
      map(user => user?.roles || [])
    );

    this.isManager$ = this.userRoles$.pipe(
      map(roles => roles.includes('Maintenance Manager') || roles.includes('Hotel Admin') || roles.includes('Tenant Admin'))
    );

    this.isStaff$ = this.userRoles$.pipe(
      map(roles => roles.includes('Maintenance Staff'))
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
        this.store.dispatch(MaintenanceAdminActions.loadRequests({ hotelId }));
        this.store.dispatch(MaintenanceAdminActions.startAutoRefresh({ hotelId }));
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
    this.store.dispatch(MaintenanceAdminActions.stopAutoRefresh());
    this.destroy$.next();
    this.destroy$.complete();
  }

  onRefresh(): void {
    if (this.currentHotelId) {
      this.store.dispatch(MaintenanceAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
    }
  }

  onCreateRequest(): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(CreateRequestDialogComponent, {
      width: '600px',
      data: {
        hotelId: this.currentHotelId
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(MaintenanceAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  onAssignStaff(request: any, isStaff: boolean): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(AssignStaffDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id,
        isStaff
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(MaintenanceAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  canReassignStaff(request: any): boolean {
    return this.isManager && 
           request.status !== 4 && 
           request.status !== 5;
  }

  getStaffDisplayName(request: any): string {
    return request.assignedToUserName || 'Unassigned';
  }

  onStartWork(request: any): void {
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
        this.store.dispatch(MaintenanceAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  onCompleteRequest(request: any): void {
    if (!this.currentHotelId) return;

    const dialogRef = this.dialog.open(CompleteRequestDialogComponent, {
      width: '500px',
      data: {
        hotelId: this.currentHotelId,
        requestId: request.id,
        estimatedDurationMinutes: request.estimatedDurationMinutes || 60
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.currentHotelId) {
        this.store.dispatch(MaintenanceAdminActions.refreshRequests({ hotelId: this.currentHotelId }));
      }
    });
  }

  canAssign(request: any): boolean {
    return request.status === 1; // Pending
  }

  canStart(request: any): boolean {
    return request.status === 2; // Assigned
  }

  canComplete(request: any): boolean {
    return request.status === 3; // InProgress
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
        request.title?.toLowerCase().includes(search) ||
        request.description?.toLowerCase().includes(search) ||
        request.roomNumber?.toLowerCase().includes(search) ||
        request.locationDescription?.toLowerCase().includes(search) ||
        request.assignedToUserName?.toLowerCase().includes(search) ||
        this.getStatusString(request.status).toLowerCase().includes(search) ||
        this.getRequestTypeString(request.requestType).toLowerCase().includes(search)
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
      case 2: return 'Assigned';
      case 3: return 'InProgress';
      case 4: return 'Completed';
      case 5: return 'Cancelled';
      case 6: return 'Escalated';
      default: return 'Unknown';
    }
  }

  getRequestTypeString(type: number | undefined): string {
    if (!type) return 'Unknown';
    switch (type) {
      case 1: return 'Equipment Malfunction';
      case 2: return 'Preventive Maintenance';
      case 3: return 'Safety Issue';
      case 4: return 'Room Temperature Control';
      case 5: return 'Lighting Control';
      case 6: return 'General Repair';
      default: return 'Unknown';
    }
  }

  getStatusColorStyle(status: number | undefined): { backgroundColor: string; color: string } {
    if (!status) {
      return { backgroundColor: '#e0e0e0', color: '#000' };
    }
    
    switch (status) {
      case 1: // Pending
        return { backgroundColor: 'rgba(255, 152, 0, 0.1)', color: '#f57c00' };
      case 2: // Assigned
        return { backgroundColor: 'rgba(25, 118, 210, 0.1)', color: '#1976d2' };
      case 3: // InProgress
        return { backgroundColor: 'rgba(156, 39, 176, 0.1)', color: '#9c27b0' };
      case 4: // Completed
        return { backgroundColor: 'rgba(76, 175, 80, 0.1)', color: '#388e3c' };
      case 5: // Cancelled
        return { backgroundColor: 'rgba(158, 158, 158, 0.1)', color: '#616161' };
      case 6: // Escalated
        return { backgroundColor: 'rgba(244, 67, 54, 0.1)', color: '#d32f2f' };
      default:
        return { backgroundColor: '#e0e0e0', color: '#000' };
    }
  }

  getPriorityColor(priority: number | undefined): string {
    if (!priority) return 'default';
    switch (priority) {
      case 1: return 'default'; // Low
      case 2: return 'primary'; // Normal
      case 3: return 'accent'; // High
      case 4: return 'warn'; // Urgent
      case 5: return 'warn'; // Critical
      default: return 'default';
    }
  }
}

