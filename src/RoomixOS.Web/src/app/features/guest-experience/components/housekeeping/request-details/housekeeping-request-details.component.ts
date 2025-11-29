import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, Subject, combineLatest } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialog } from '@angular/material/dialog';
import { map, filter, takeUntil } from 'rxjs/operators';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { HousekeepingRequestResponse, RequestStatus, RequestType, RequestPriority } from '../../../../../api-client/models';
import { RateRequestDialogComponent } from '../rate-request-dialog/rate-request-dialog.component';
import { CancelRequestDialogComponent } from '../cancel-request-dialog/cancel-request-dialog.component';

@Component({
    selector: 'app-housekeeping-request-details',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule
    ],
    templateUrl: './housekeeping-request-details.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class HousekeepingRequestDetailsComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();

    // Observables
    request$: Observable<HousekeepingRequestResponse | null>;
    loading$: Observable<boolean>;
    error$: Observable<string | null>;

    // Component state
    requestId: string | null = null;

    // Expose enums to template
    RequestStatus = RequestStatus;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private store: Store<AppState>,
        private dialog: MatDialog
    ) {
        this.loading$ = this.store.select(GuestExperienceSelectors.selectHousekeepingLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectHousekeepingError);

        // Get request by ID from the store
        this.request$ = combineLatest([
            this.route.params,
            this.store.select(GuestExperienceSelectors.selectHousekeepingRequests)
        ]).pipe(
            map(([params, requests]) => {
                const requestId = params['id'];
                return requests.find(r => r.id === requestId) || null;
            })
        );
    }

    ngOnInit(): void {
        // Get request ID from route
        this.route.params.pipe(
            takeUntil(this.destroy$)
        ).subscribe(params => {
            this.requestId = params['id'];
            if (this.requestId) {
                // Load requests if not already loaded
                this.store.dispatch(GuestExperienceActions.loadMyHousekeepingRequests());
            }
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    onBackToList(): void {
        this.router.navigate(['/guest/housekeeping']);
    }

    loadRequests(): void {
        this.store.dispatch(GuestExperienceActions.loadMyHousekeepingRequests());
    }

    onCancelRequest(request: HousekeepingRequestResponse): void {
        const dialogRef = this.dialog.open(CancelRequestDialogComponent, {
            width: '500px',
            maxWidth: '90vw',
            data: { request }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                // Request was canceled successfully, reload the requests
                this.loadRequests();
            }
        });
    }

    onRateRequest(request: HousekeepingRequestResponse): void {
        const dialogRef = this.dialog.open(RateRequestDialogComponent, {
            width: '500px',
            maxWidth: '90vw',
            data: { request }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                // Feedback was submitted successfully, reload the requests
                this.loadRequests();
            }
        });
    }

    // Helper methods for template
    getRequestTypeLabel(type: RequestType | undefined): string {
        if (!type) return 'Unknown';
        switch (type) {
            case RequestType.$1: return 'Cleaning Request';
            case RequestType.$2: return 'Amenity Request';
            default: return 'Unknown';
        }
    }

    getRequestTypeIcon(type: RequestType | undefined): string {
        if (!type) return 'help';
        switch (type) {
            case RequestType.$1: return 'cleaning_services';
            case RequestType.$2: return 'room_service';
            default: return 'help';
        }
    }

    getStatusLabel(status: RequestStatus | undefined): string {
        if (!status) return 'Unknown';
        switch (status) {
            case RequestStatus.$1: return 'Pending';
            case RequestStatus.$2: return 'In Progress';
            case RequestStatus.$3: return 'Completed';
            case RequestStatus.$4: return 'Canceled';
            default: return 'Unknown';
        }
    }

    getStatusColor(status: RequestStatus | undefined): string {
        if (!status) return 'default';
        switch (status) {
            case RequestStatus.$1: return 'warn';
            case RequestStatus.$2: return 'primary';
            case RequestStatus.$3: return 'accent';
            case RequestStatus.$4: return 'default';
            default: return 'default';
        }
    }

    getStatusIcon(status: RequestStatus | undefined): string {
        if (!status) return 'help';
        switch (status) {
            case RequestStatus.$1: return 'schedule';
            case RequestStatus.$2: return 'play_circle';
            case RequestStatus.$3: return 'check_circle';
            case RequestStatus.$4: return 'cancel';
            default: return 'help';
        }
    }

    getPriorityLabel(priority: RequestPriority | undefined): string {
        if (!priority) return 'Unknown';
        switch (priority) {
            case RequestPriority.$1: return 'Low';
            case RequestPriority.$2: return 'Normal';
            case RequestPriority.$3: return 'High';
            case RequestPriority.$4: return 'Emergency';
            default: return 'Unknown';
        }
    }

    getPriorityColor(priority: RequestPriority | undefined): string {
        if (!priority) return 'default';
        switch (priority) {
            case RequestPriority.$1: return 'default';
            case RequestPriority.$2: return 'primary';
            case RequestPriority.$3: return 'warn';
            case RequestPriority.$4: return 'warn';
            default: return 'default';
        }
    }

    canCancelRequest(request: HousekeepingRequestResponse): boolean {
        return request.status === RequestStatus.$1; // Pending
    }

    canRateRequest(request: HousekeepingRequestResponse): boolean {
        return request.status === RequestStatus.$3; // Completed
    }

    getStatusTimeline(request: HousekeepingRequestResponse): Array<{ label: string, date: Date | null, completed: boolean }> {
        const timeline = [
            {
                label: 'Request Created',
                date: request.requestedUtc ? new Date(request.requestedUtc) : null,
                completed: true
            }
        ];

        if (request.scheduledForUtc) {
            timeline.push({
                label: 'Scheduled',
                date: new Date(request.scheduledForUtc),
                completed: request.status !== RequestStatus.$1
            });
        }

        if (request.assignedToUserId) {
            timeline.push({
                label: 'Assigned to Staff',
                date: null, // We don't have assignment date in the response
                completed: request.status !== RequestStatus.$1
            });
        }

        if (request.status === RequestStatus.$3 || request.status === RequestStatus.$4) {
            timeline.push({
                label: request.status === RequestStatus.$3 ? 'Completed' : 'Canceled',
                date: request.completedAtUtc ? new Date(request.completedAtUtc) : null,
                completed: true
            });
        }

        return timeline;
    }
}
