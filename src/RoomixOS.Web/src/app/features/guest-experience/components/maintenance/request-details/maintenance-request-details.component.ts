import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, Subject, combineLatest } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialog } from '@angular/material/dialog';
import { map, takeUntil } from 'rxjs/operators';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { MaintenanceRequestResponse, MaintenanceStatus, MaintenanceRequestType, MaintenancePriority, MaintenanceUrgency } from '../../../../../api-client/models';

@Component({
    selector: 'app-maintenance-request-details',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule
    ],
    templateUrl: './maintenance-request-details.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class MaintenanceRequestDetailsComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();

    // Observables
    request$: Observable<MaintenanceRequestResponse | null>;
    loading$: Observable<boolean>;
    error$: Observable<string | null>;

    // Component state
    requestId: string | null = null;

    // Expose enums to template
    MaintenanceStatus = MaintenanceStatus;
    MaintenanceRequestType = MaintenanceRequestType;
    MaintenancePriority = MaintenancePriority;
    MaintenanceUrgency = MaintenanceUrgency;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private store: Store<AppState>,
        private dialog: MatDialog
    ) {
        this.loading$ = this.store.select(GuestExperienceSelectors.selectMaintenanceLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectMaintenanceError);

        // Get request by ID from the store
        this.request$ = combineLatest([
            this.route.params,
            this.store.select(GuestExperienceSelectors.selectMaintenanceRequests)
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
                this.store.dispatch(GuestExperienceActions.loadMyMaintenanceRequests());
            }
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    onBackToList(): void {
        this.router.navigate(['/guest/maintenance']);
    }

    loadRequests(): void {
        this.store.dispatch(GuestExperienceActions.loadMyMaintenanceRequests());
    }

    onCancelRequest(request: MaintenanceRequestResponse): void {
        // TODO: Implement CancelMaintenanceRequestDialogComponent
        // Dialog will be opened here for canceling pending requests
    }

    onRateRequest(request: MaintenanceRequestResponse): void {
        // TODO: Implement RateMaintenanceRequestDialogComponent
        // Dialog will be opened here for rating completed requests
    }

    // Helper methods for template
    getRequestTypeLabel(type: MaintenanceRequestType | undefined): string {
        if (!type) return 'Unknown';
        switch (type) {
            case MaintenanceRequestType.$1: return 'Equipment Malfunction';
            case MaintenanceRequestType.$2: return 'Preventive Maintenance';
            case MaintenanceRequestType.$3: return 'Safety Issue';
            case MaintenanceRequestType.$4: return 'Room Temperature Control';
            case MaintenanceRequestType.$5: return 'Lighting Control';
            case MaintenanceRequestType.$6: return 'General Repair';
            default: return 'Unknown';
        }
    }

    getRequestTypeIcon(type: MaintenanceRequestType | undefined): string {
        if (!type) return 'help';
        switch (type) {
            case MaintenanceRequestType.$1: return 'build';
            case MaintenanceRequestType.$2: return 'settings';
            case MaintenanceRequestType.$3: return 'warning';
            case MaintenanceRequestType.$4: return 'ac_unit';
            case MaintenanceRequestType.$5: return 'lightbulb';
            case MaintenanceRequestType.$6: return 'handyman';
            default: return 'help';
        }
    }

    getStatusLabel(status: MaintenanceStatus | undefined): string {
        if (!status) return 'Unknown';
        switch (status) {
            case MaintenanceStatus.$1: return 'Pending';
            case MaintenanceStatus.$2: return 'Assigned';
            case MaintenanceStatus.$3: return 'In Progress';
            case MaintenanceStatus.$4: return 'Completed';
            case MaintenanceStatus.$5: return 'Cancelled';
            case MaintenanceStatus.$6: return 'Escalated';
            default: return 'Unknown';
        }
    }

    getStatusColor(status: MaintenanceStatus | undefined): string {
        if (!status) return 'default';
        switch (status) {
            case MaintenanceStatus.$1: return 'warn';
            case MaintenanceStatus.$2: return 'primary';
            case MaintenanceStatus.$3: return 'primary';
            case MaintenanceStatus.$4: return 'accent';
            case MaintenanceStatus.$5: return 'default';
            case MaintenanceStatus.$6: return 'warn';
            default: return 'default';
        }
    }

    getStatusIcon(status: MaintenanceStatus | undefined): string {
        if (!status) return 'help';
        switch (status) {
            case MaintenanceStatus.$1: return 'schedule';
            case MaintenanceStatus.$2: return 'person';
            case MaintenanceStatus.$3: return 'play_circle';
            case MaintenanceStatus.$4: return 'check_circle';
            case MaintenanceStatus.$5: return 'cancel';
            case MaintenanceStatus.$6: return 'warning';
            default: return 'help';
        }
    }

    getPriorityLabel(priority: MaintenancePriority | undefined): string {
        if (!priority) return 'Unknown';
        switch (priority) {
            case MaintenancePriority.$1: return 'Low';
            case MaintenancePriority.$2: return 'Normal';
            case MaintenancePriority.$3: return 'High';
            case MaintenancePriority.$4: return 'Urgent';
            case MaintenancePriority.$5: return 'Critical';
            default: return 'Unknown';
        }
    }

    getPriorityColor(priority: MaintenancePriority | undefined): string {
        if (!priority) return 'default';
        switch (priority) {
            case MaintenancePriority.$1: return 'primary';
            case MaintenancePriority.$2: return 'accent';
            case MaintenancePriority.$3: return 'warn';
            case MaintenancePriority.$4: return 'error';
            case MaintenancePriority.$5: return 'error';
            default: return 'default';
        }
    }

    getUrgencyLabel(urgency: MaintenanceUrgency | undefined): string {
        if (!urgency) return 'Unknown';
        switch (urgency) {
            case MaintenanceUrgency.$1: return 'Immediate';
            case MaintenanceUrgency.$2: return 'Within 4 Hours';
            case MaintenanceUrgency.$3: return 'Next Day';
            case MaintenanceUrgency.$4: return 'Scheduled';
            default: return 'Unknown';
        }
    }

    canCancelRequest(request: MaintenanceRequestResponse): boolean {
        return request.status === MaintenanceStatus.$1; // Pending
    }

    canRateRequest(request: MaintenanceRequestResponse): boolean {
        return request.status === MaintenanceStatus.$4; // Completed (rating check would require additional field)
    }

    getStatusTimeline(request: MaintenanceRequestResponse): Array<{ label: string, date: Date | null, completed: boolean }> {
        const timeline = [
            {
                label: 'Request Created',
                date: request.requestedAt ? new Date(request.requestedAt) : null,
                completed: true
            }
        ];

        if (request.scheduledForUtc) {
            timeline.push({
                label: 'Scheduled',
                date: new Date(request.scheduledForUtc),
                completed: request.status !== MaintenanceStatus.$1
            });
        }

        if (request.assignedToUserId) {
            timeline.push({
                label: 'Assigned to Staff',
                date: null, // assignedAt is not available in MaintenanceRequestResponse
                completed: request.status !== MaintenanceStatus.$1
            });
        }

        if (request.status === MaintenanceStatus.$3) {
            timeline.push({
                label: 'In Progress',
                date: null, // startedAt might not be in the response
                completed: true
            });
        }

        if (request.status === MaintenanceStatus.$4 || request.status === MaintenanceStatus.$5) {
            timeline.push({
                label: request.status === MaintenanceStatus.$4 ? 'Completed' : 'Canceled',
                date: request.completedAt ? new Date(request.completedAt) : null,
                completed: true
            });
        }

        return timeline;
    }
}

