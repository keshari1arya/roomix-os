import { Component, OnInit, OnDestroy, AfterViewInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTabsModule } from '@angular/material/tabs';
import { MatBadgeModule } from '@angular/material/badge';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Subject } from 'rxjs';
import { takeUntil, map } from 'rxjs/operators';

import * as HousekeepingActions from '../../store/housekeeping.actions';
import { AcceptRequestDialogComponent } from '../accept-request-dialog/accept-request-dialog.component';
import { RequestDetailsComponent } from '../request-details/request-details.component';
import * as HousekeepingSelectors from '../../store/housekeeping.selectors';
import { selectCurrentHotelId, selectHasHotels } from '../../../../store/app.selectors';
import { RequestType, RequestPriority, RequestStatus } from '../../store/housekeeping.state';
import { HousekeepingRequestResponse } from 'src/app/api-client';
import { NoHotelComponent } from '../../../../shared/components/no-hotel/no-hotel.component';

@Component({
    selector: 'app-housekeeping-dashboard',
    standalone: true,
    imports: [
        CommonModule,
        MatCardModule,
        MatButtonModule,
        MatIconModule,
        MatChipsModule,
        MatTableModule,
        MatPaginatorModule,
        MatFormFieldModule,
        MatInputModule,
        MatTabsModule,
        MatBadgeModule,
        MatProgressSpinnerModule,
        MatDialogModule,
        TablerIconsModule,
        NoHotelComponent
    ],
    templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit, AfterViewInit, OnDestroy {
    private store = inject(Store);
    private dialog = inject(MatDialog);
    private destroy$ = new Subject<void>();
    @ViewChild(MatPaginator) paginator!: MatPaginator;

    // Component state
    activeTabIndex = 0;

    // Table configs
    displayedColumns = ['type', 'room', 'priority', 'duration', 'assigned', 'action'];
    completedDisplayedColumns = ['type', 'room', 'priority', 'requested', 'completed', 'action'];
    allDisplayedColumns = ['type', 'room', 'priority', 'status', 'completed', 'action'];

    // Data sources
    dataSource = new MatTableDataSource<HousekeepingRequestResponse>([]);
    completedDataSource = new MatTableDataSource<HousekeepingRequestResponse>([]);
    allDataSource = new MatTableDataSource<HousekeepingRequestResponse>([]);

    // Observables
    loading$ = this.store.select(HousekeepingSelectors.selectHousekeepingLoading);
    autoRefreshEnabled$ = this.store.select(HousekeepingSelectors.selectAutoRefreshEnabled);
    updatingRequestId$ = this.store.select(HousekeepingSelectors.selectUpdatingRequestId);
    hasHotels$ = this.store.select(selectHasHotels);

    // Computed counts
    activeCount = 0;
    completedCount = 0;
    allCount = 0;
    autoRefreshEnabled = true;
    updatingRequestId: string | null = null;

    ngOnInit(): void {
        this.store.select(selectCurrentHotelId).pipe(
            takeUntil(this.destroy$)
        ).subscribe(hotelId => {
            if (hotelId) {
                this.store.dispatch(HousekeepingActions.loadRequests({ hotelId }));
                this.store.dispatch(HousekeepingActions.startAutoRefresh({ hotelId }));
            }
        });

        // Subscribe to data
        this.store.select(HousekeepingSelectors.selectActiveRequests).pipe(
            takeUntil(this.destroy$)
        ).subscribe(requests => {
            this.dataSource.data = requests;
            this.activeCount = requests.length;
        });

        this.store.select(HousekeepingSelectors.selectCompletedRequests).pipe(
            takeUntil(this.destroy$)
        ).subscribe(requests => {
            this.completedDataSource.data = requests;
            this.completedCount = requests.length;
        });

        this.store.select(HousekeepingSelectors.selectAllRequests).pipe(
            takeUntil(this.destroy$)
        ).subscribe(requests => {
            this.allDataSource.data = requests;
            this.allCount = requests.length;
        });

        this.autoRefreshEnabled$.pipe(takeUntil(this.destroy$)).subscribe(enabled => {
            this.autoRefreshEnabled = enabled;
        });

        this.updatingRequestId$.pipe(takeUntil(this.destroy$)).subscribe(id => {
            this.updatingRequestId = id;
        });
    }

    ngAfterViewInit(): void {
        this.dataSource.paginator = this.paginator;
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
        this.store.dispatch(HousekeepingActions.stopAutoRefresh());
    }

    applyFilter(event: Event | string): void {
        const filterValue = typeof event === 'string' ? event : (event.target as HTMLInputElement).value;
        this.dataSource.filter = filterValue.trim().toLowerCase();
        this.completedDataSource.filter = filterValue.trim().toLowerCase();
        this.allDataSource.filter = filterValue.trim().toLowerCase();
    }

    refreshRequests(): void {
        this.store.select(selectCurrentHotelId).pipe(
            takeUntil(this.destroy$)
        ).subscribe(hotelId => {
            if (hotelId) {
                this.store.dispatch(HousekeepingActions.refreshRequests({ hotelId }));
            }
        });
    }

    toggleAutoRefresh(): void {
        this.store.dispatch(HousekeepingActions.toggleAutoRefresh());
    }

    onTabChange(index: number): void {
        this.activeTabIndex = index;
        const tabs = ['active', 'completed', 'all'] as const;
        this.store.dispatch(HousekeepingActions.setActiveTab({ tab: tabs[index] }));
    }

    canAccept(request: HousekeepingRequestResponse): boolean {
        return request.status === RequestStatus.$1; // Pending
    }

    canComplete(request: HousekeepingRequestResponse): boolean {
        return request.status === RequestStatus.$3; // InProgress
    }

    acceptRequest(request: HousekeepingRequestResponse): void {
        const dialogRef = this.dialog.open(AcceptRequestDialogComponent, {
            width: '400px',
            data: {
                request,
                onAccept: () => {
                    this.store.select(selectCurrentHotelId).pipe(
                        takeUntil(this.destroy$)
                    ).subscribe(hotelId => {
                        if (hotelId) {
                            // TODO: Get current user ID from context
                            const staffId = 'current-user-id';
                            this.store.dispatch(HousekeepingActions.acceptRequest({
                                hotelId,
                                requestId: request.id!,
                                staffId
                            }));
                        }
                    });
                }
            }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                // Request accepted - already handled in onAccept
            }
        });
    }

    completeRequest(request: HousekeepingRequestResponse): void {
        this.store.select(selectCurrentHotelId).pipe(
            takeUntil(this.destroy$)
        ).subscribe(hotelId => {
            if (hotelId) {
                this.store.dispatch(HousekeepingActions.completeRequest({ hotelId, requestId: request.id! }));
            }
        });
    }

    viewRequest(request: HousekeepingRequestResponse): void {
        const dialogRef = this.dialog.open(RequestDetailsComponent, {
            width: '800px',
            maxWidth: '90vw',
            maxHeight: '90vh',
            data: {
                request
            }
        });

        dialogRef.afterClosed().subscribe(() => {
            // Dialog closed, no action needed
        });
    }

    getRequestTypeLabel(type: RequestType | undefined): string {
        switch (type) {
            case RequestType.$1: return 'Cleaning';
            case RequestType.$2: return 'Amenity';
            default: return 'Unknown';
        }
    }

    getRequestTypeColor(type: RequestType | undefined): string {
        switch (type) {
            case RequestType.$1: return 'primary';
            case RequestType.$2: return 'accent';
            default: return 'default';
        }
    }

    getPriorityLabel(priority: RequestPriority | undefined): string {
        switch (priority) {
            case RequestPriority.$1: return 'Low';
            case RequestPriority.$2: return 'Normal';
            case RequestPriority.$3: return 'High';
            case RequestPriority.$4: return 'Emergency';
            default: return 'Unknown';
        }
    }

    getPriorityColor(priority: RequestPriority | undefined): string {
        switch (priority) {
            case RequestPriority.$1: return 'default';
            case RequestPriority.$2: return 'primary';
            case RequestPriority.$3: return 'warn';
            case RequestPriority.$4: return 'warn';
            default: return 'default';
        }
    }

    getStatusLabel(status: RequestStatus | undefined): string {
        switch (status) {
            case RequestStatus.$1: return 'Pending';
            case RequestStatus.$2: return 'Assigned';
            case RequestStatus.$3: return 'In Progress';
            case RequestStatus.$4: return 'Completed';
            case RequestStatus.$5: return 'Cancelled';
            case RequestStatus.$6: return 'Escalated';
            default: return 'Unknown';
        }
    }

    getStatusColor(status: RequestStatus | undefined): string {
        switch (status) {
            case RequestStatus.$1: return 'warn';
            case RequestStatus.$2: return 'primary';
            case RequestStatus.$3: return 'accent';
            case RequestStatus.$4: return 'primary';
            case RequestStatus.$5: return 'default';
            case RequestStatus.$6: return 'warn';
            default: return 'default';
        }
    }

    getRequestDetails(request: HousekeepingRequestResponse): string {
        // Since the consolidated endpoint doesn't provide detailed fields,
        // we'll show the request type label or notes if available
        const typeLabel = this.getRequestTypeLabel(request.requestType);

        if (request.notes) {
            return `${typeLabel} - ${request.notes}`;
        }

        return typeLabel;
    }

    getCleaningTypeLabel(type: number): string {
        switch (type) {
            case 1: return 'Standard';
            case 2: return 'Deep';
            case 3: return 'Turn';
            case 4: return 'Checkout';
            default: return 'Unknown';
        }
    }

    // Helper to get room number from roomId (assuming format)
    getRoomNumber(roomId: string | undefined): string {
        return roomId || 'N/A';
    }
}

