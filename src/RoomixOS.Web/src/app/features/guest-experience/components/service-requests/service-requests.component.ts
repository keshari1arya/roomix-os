import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil, map } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';

import { AppState } from 'src/app/store/app.state';
import { ServiceRequestPriority, ServiceRequestResponse, ServiceRequestStatus, ServiceRequestType, GuestLoginSessionResponse } from 'src/app/api-client/models';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { DateTimeService } from 'src/app/core/services/date-time.service';
import { CreateServiceRequestDialogComponent, CreateServiceRequestDialogResult } from './create-service-request-dialog.component';

@Component({
  selector: 'app-service-requests',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatDialogModule,
    MatSnackBarModule,
    TranslateModule,
  ],
  templateUrl: './service-requests.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ServiceRequestsComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Enum constants for template access
  ServiceRequestStatus = {
    PENDING: 1,
    ASSIGNED: 2,
    IN_PROGRESS: 3,
    COMPLETED: 4,
    CANCELLED: 5,
    REJECTED: 6,
    ON_HOLD: 7
  };
  ServiceRequestPriority = {
    LOW: 1,
    NORMAL: 2,
    HIGH: 3,
    URGENT: 4,
    CRITICAL: 5
  };
  ServiceRequestType = {
    HOUSEKEEPING: 1,
    MAINTENANCE: 2,
    CONCIERGE: 3,
    SPA: 4,
    TRANSPORT: 5,
    LAUNDRY: 6,
    MINIBAR: 7
  };

  // Observables
  serviceRequests$: Observable<ServiceRequestResponse[]>;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;
  session$: Observable<GuestLoginSessionResponse | null>;

  // Component state
  selectedStatus?: string = 'all';
  selectedType?: string = 'all';
  pageTitle$: Observable<string>;

  // Request types and priorities
  requestTypes = [
    { value: 'all', label: 'GUEST.SERVICE_REQUESTS.ALL_TYPES' },
    { value: 'housekeeping', label: 'GUEST.SERVICE_REQUESTS.HOUSEKEEPING' },
    { value: 'maintenance', label: 'GUEST.SERVICE_REQUESTS.MAINTENANCE' },
    { value: 'concierge', label: 'GUEST.SERVICE_REQUESTS.CONCIERGE' },
    { value: 'spa', label: 'GUEST.SERVICE_REQUESTS.SPA' },
    { value: 'transport', label: 'GUEST.SERVICE_REQUESTS.TRANSPORT' },
    { value: 'laundry', label: 'GUEST.SERVICE_REQUESTS.LAUNDRY' },
    { value: 'minibar', label: 'GUEST.SERVICE_REQUESTS.MINIBAR' }
  ];

  statusOptions = [
    { value: 'all', label: 'GUEST.SERVICE_REQUESTS.ALL_STATUSES' },
    { value: 'Pending', label: 'GUEST.SERVICE_REQUESTS.PENDING' },
    { value: 'Assigned', label: 'GUEST.SERVICE_REQUESTS.ASSIGNED' },
    { value: 'InProgress', label: 'GUEST.SERVICE_REQUESTS.IN_PROGRESS' },
    { value: 'Completed', label: 'GUEST.SERVICE_REQUESTS.COMPLETED' },
    { value: 'Cancelled', label: 'GUEST.SERVICE_REQUESTS.CANCELLED' }
  ];

  priorityOptions = [
    { value: 1, label: 'GUEST.SERVICE_REQUESTS.LOW' },
    { value: 2, label: 'GUEST.SERVICE_REQUESTS.NORMAL' },
    { value: 3, label: 'GUEST.SERVICE_REQUESTS.HIGH' },
    { value: 4, label: 'GUEST.SERVICE_REQUESTS.URGENT' }
  ];

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private route: ActivatedRoute,
    private dialog: MatDialog,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef
  ) {
    this.serviceRequests$ = this.store.select(GuestExperienceSelectors.selectServiceRequests);
    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
    this.session$ = this.store.select(GuestExperienceSelectors.selectSession);
  }

  ngOnInit(): void {
    // Load service requests
    this.store.dispatch(GuestExperienceActions.loadServiceRequests({}));

    // Create dynamic page title based on type query param
    // Format: "Service Request - Maintenance" or just "Service Request"
    this.pageTitle$ = this.route.queryParams.pipe(
      map(params => {
        const type = params['type'];
        if (type && type !== 'all') {
          const typeLabels: { [key: string]: string } = {
            'housekeeping': 'GUEST.SERVICE_REQUESTS.HOUSEKEEPING',
            'maintenance': 'GUEST.SERVICE_REQUESTS.MAINTENANCE',
            'concierge': 'GUEST.SERVICE_REQUESTS.CONCIERGE',
            'spa': 'GUEST.SERVICE_REQUESTS.SPA',
            'transport': 'GUEST.SERVICE_REQUESTS.TRANSPORT',
            'laundry': 'GUEST.SERVICE_REQUESTS.LAUNDRY',
            'minibar': 'GUEST.SERVICE_REQUESTS.MINIBAR'
          };
          return typeLabels[type] ? `GUEST.SERVICE_REQUESTS.TITLE - ${typeLabels[type]}` : 'GUEST.SERVICE_REQUESTS.TITLE';
        }
        return 'GUEST.SERVICE_REQUESTS.TITLE';
      })
    );

    // Check for query parameters
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      if (params['type']) {
        const typeValue = params['type'];
        this.selectedType = typeValue;
      }
      if (params['status']) {
        this.selectedStatus = params['status'];
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onBackToDashboard(): void {
    this.router.navigate(['/guest/dashboard']);
  }

  onStatusFilterChange(status: string): void {
    this.selectedStatus = status;
  }

  onTypeFilterChange(type: string): void {
    this.selectedType = type;
  }

  onNewRequest(): void {
    // Open dialog with optional type pre-selected from query params
    const dialogData = this.selectedType && this.selectedType !== 'all' 
      ? { type: this.selectedType } 
      : {};

    const dialogRef = this.dialog.open(CreateServiceRequestDialogComponent, {
      width: '90%',
      maxWidth: '800px',
      data: dialogData,
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((result: CreateServiceRequestDialogResult | undefined) => {
      if (result?.success) {
        // Refresh the requests list after successful creation
        this.store.dispatch(GuestExperienceActions.loadServiceRequests({}));
        this.cdr.markForCheck();
      }
    });
  }

  onCancelRequest(requestId: string): void {
    this.store.dispatch(GuestExperienceActions.cancelServiceRequest({
      serviceRequestId: requestId,
      reason: 'Cancelled by guest'
    }));
  }

  onViewRequestDetails(request: ServiceRequestResponse): void {
    // TODO: Open request details dialog
    console.log('View request details:', request);
  }

  onRefreshRequests(): void {
    this.store.dispatch(GuestExperienceActions.loadServiceRequests({}));
  }

  onClearError(): void {
    this.store.dispatch(GuestExperienceActions.clearError());
  }

  getFilteredRequests(requests: ServiceRequestResponse[]): ServiceRequestResponse[] {
    return requests.filter(request => {
      const statusMatch = this.selectedStatus === 'all' || request.status?.toString() === this.selectedStatus;
      const typeMatch = this.selectedType === 'all' || request.type?.toString() === this.selectedType;
      return statusMatch && typeMatch;
    });
  }

  getStatusColor(status?: ServiceRequestStatus): { backgroundColor: string; color: string } {
    if (!status) {
      return { backgroundColor: 'transparent', color: 'inherit' };
    }
    
    const statusMap: { [key: number]: { backgroundColor: string; color: string } } = {
      1: { backgroundColor: 'rgb(255, 174, 31)', color: 'white' }, // Pending
      2: { backgroundColor: 'rgb(93, 135, 255)', color: 'white' }, // Assigned
      3: { backgroundColor: 'rgb(93, 135, 255)', color: 'white' }, // InProgress
      4: { backgroundColor: 'rgb(19, 222, 185)', color: 'white' }, // Completed
      5: { backgroundColor: 'rgb(239, 68, 68)', color: 'white' }, // Cancelled
      6: { backgroundColor: 'rgb(239, 68, 68)', color: 'white' }, // Rejected
      7: { backgroundColor: 'rgb(255, 174, 31)', color: 'white' }, // On Hold
    };
    
    return statusMap[status] || { backgroundColor: 'transparent', color: 'inherit' };
  }

  getPriorityColor(priority?: ServiceRequestPriority): 'primary' | 'accent' | 'warn' {
    switch (priority) {
      case 1: return 'primary'; // Low
      case 2: return 'accent'; // Normal
      case 3: return 'warn'; // High
      case 4: return 'warn'; // Urgent
      default: return 'primary';
    }
  }

  getTypeIcon(type?: ServiceRequestType): string {
    switch (type) {
      case 1: return 'cleaning_services'; // Housekeeping
      case 2: return 'build'; // Maintenance
      case 3: return 'concierge'; // Concierge
      case 4: return 'spa'; // Spa
      case 5: return 'directions_car'; // Transport
      case 6: return 'local_laundry_service'; // Laundry
      case 7: return 'local_drink'; // Minibar
      default: return 'help';
    }
  }

  private dateTimeService = inject(DateTimeService);

  formatDate(dateString: string): Observable<string> {
    if (!dateString) return new Observable(observer => observer.next(''));
    return this.dateTimeService.formatDateTime(dateString);
  }

  getDurationText(minutes: number): string {
    if (minutes < 60) {
      return `${minutes}m`;
    }
    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;
    return remainingMinutes > 0 ? `${hours}h ${remainingMinutes}m` : `${hours}h`;
  }
}
