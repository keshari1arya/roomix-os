import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, Subject, BehaviorSubject, combineLatest } from 'rxjs';
import { map, filter, takeUntil } from 'rxjs/operators';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialog } from '@angular/material/dialog';
import { Actions, ofType } from '@ngrx/effects';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { MaintenanceRequestResponse, MaintenanceStatus, MaintenanceRequestType } from '../../../../../api-client/models';
import { CreateMaintenanceRequestDialogComponent } from '../create-request-dialog/create-maintenance-request-dialog.component';
import { CancelMaintenanceRequestDialogComponent } from '../cancel-request-dialog/cancel-maintenance-request-dialog.component';
import { TokenService } from '../../../../../core/services/token.service';

@Component({
    selector: 'app-maintenance-list',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule
    ],
    templateUrl: './maintenance-list.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class MaintenanceListComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private activeTab$ = new BehaviorSubject<'active' | 'completed'>('active');
    private actions$ = inject(Actions);

    // Observables
    maintenanceRequests$: Observable<MaintenanceRequestResponse[]>;
    filteredRequests$: Observable<MaintenanceRequestResponse[]>;
    loading$: Observable<boolean>;
    error$: Observable<string | null>;

    // Component state
    activeTab: 'active' | 'completed' = 'active';

    // Enums for template
    MaintenanceStatus = MaintenanceStatus;
    MaintenanceRequestType = MaintenanceRequestType;

    constructor(
        private store: Store<AppState>,
        public router: Router,
        private dialog: MatDialog,
        private tokenService: TokenService
    ) {
        this.maintenanceRequests$ = this.store.select(GuestExperienceSelectors.selectMaintenanceRequests);
        this.loading$ = this.store.select(GuestExperienceSelectors.selectMaintenanceLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectMaintenanceError);

        // Create filtered requests observable that reacts to both requests and activeTab changes
        this.filteredRequests$ = combineLatest([
            this.maintenanceRequests$,
            this.activeTab$
        ]).pipe(
            map(([requests, activeTab]) => this.filterRequests(requests, activeTab))
        );
    }

    ngOnInit(): void {
        this.loadRequests();

        // Listen for cancel success to reload requests
        this.actions$.pipe(
            ofType(GuestExperienceActions.cancelMaintenanceRequestSuccess),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            // Reload requests to get updated status
            this.loadRequests();
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
        this.activeTab$.complete();
    }

    loadRequests(): void {
        this.store.dispatch(GuestExperienceActions.loadMyMaintenanceRequests());
    }

    onTabChange(tab: 'active' | 'completed'): void {
        this.activeTab = tab;
        this.activeTab$.next(tab);
    }

    onCreateRequest(): void {
        const dialogRef = this.dialog.open(CreateMaintenanceRequestDialogComponent, {
            width: '600px',
            maxWidth: '90vw'
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                // Request was created successfully, reload the list
                this.loadRequests();
            }
        });
    }

    onViewRequest(request: MaintenanceRequestResponse): void {
        if (request.id) {
            this.router.navigate(['/guest/maintenance', request.id]);
        }
    }

    onCancelRequest(request: MaintenanceRequestResponse): void {
        const dialogRef = this.dialog.open(CancelMaintenanceRequestDialogComponent, {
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

    onRateRequest(request: MaintenanceRequestResponse): void {
        // TODO: Implement RateMaintenanceRequestDialogComponent
        // Dialog will be opened here for rating completed requests
    }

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

    canCancelRequest(request: MaintenanceRequestResponse): boolean {
        return request.status === MaintenanceStatus.$1; // Pending
    }

    canRateRequest(request: MaintenanceRequestResponse): boolean {
        return request.status === MaintenanceStatus.$4; // Completed
    }

    private filterRequests(requests: MaintenanceRequestResponse[], activeTab: 'active' | 'completed'): MaintenanceRequestResponse[] {
        if (activeTab === 'active') {
            return requests.filter(r => r.status === MaintenanceStatus.$1 || r.status === MaintenanceStatus.$2 || r.status === MaintenanceStatus.$3);
        } else {
            return requests.filter(r => r.status === MaintenanceStatus.$4 || r.status === MaintenanceStatus.$5);
        }
    }
}

