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
import { HousekeepingRequestResponse, RequestStatus, RequestType } from '../../../../../api-client/models';
import { CreateHousekeepingRequestDialogComponent } from '../create-request-dialog/create-housekeeping-request-dialog.component';
import { RateRequestDialogComponent } from '../rate-request-dialog/rate-request-dialog.component';
import { CancelRequestDialogComponent } from '../cancel-request-dialog/cancel-request-dialog.component';
import { TokenService } from '../../../../../core/services/token.service';

@Component({
    selector: 'app-housekeeping-list',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule
    ],
    templateUrl: './housekeeping-list.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class HousekeepingListComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private activeTab$ = new BehaviorSubject<'active' | 'completed'>('active');
    private actions$ = inject(Actions);

    // Observables
    housekeepingRequests$: Observable<HousekeepingRequestResponse[]>;
    filteredRequests$: Observable<HousekeepingRequestResponse[]>;
    loading$: Observable<boolean>;
    error$: Observable<string | null>;

    // Component state
    activeTab: 'active' | 'completed' = 'active';

    constructor(
        private store: Store<AppState>,
        public router: Router,
        private dialog: MatDialog,
        private tokenService: TokenService
    ) {
        this.housekeepingRequests$ = this.store.select(GuestExperienceSelectors.selectHousekeepingRequests);
        this.loading$ = this.store.select(GuestExperienceSelectors.selectHousekeepingLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectHousekeepingError);

        // Create filtered requests observable that reacts to both requests and activeTab changes
        this.filteredRequests$ = combineLatest([
            this.housekeepingRequests$,
            this.activeTab$
        ]).pipe(
            map(([requests, activeTab]) => this.filterRequests(requests, activeTab))
        );
    }

    ngOnInit(): void {
        this.loadRequests();

        // Listen for cancel success to reload requests
        this.actions$.pipe(
            ofType(GuestExperienceActions.cancelHousekeepingRequestSuccess),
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
        this.store.dispatch(GuestExperienceActions.loadMyHousekeepingRequests());
    }

    onTabChange(tab: 'active' | 'completed'): void {
        this.activeTab = tab;
        this.activeTab$.next(tab);
    }

    onCreateRequest(): void {
        const dialogRef = this.dialog.open(CreateHousekeepingRequestDialogComponent, {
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

    onViewRequest(request: HousekeepingRequestResponse): void {
        // Navigate to request details page
        this.router.navigate(['/guest/housekeeping', request.id]);
    }

    onCancelRequest(request: HousekeepingRequestResponse): void {
        const dialogRef = this.dialog.open(CancelRequestDialogComponent, {
            width: '500px',
            maxWidth: '90vw',
            data: { request }
        });

        // Note: The dialog will close automatically on success via Actions listener in ngOnInit
        // We still handle the afterClosed in case user closes dialog manually
        dialogRef.afterClosed().pipe(
            takeUntil(this.destroy$)
        ).subscribe(result => {
            // If dialog closed manually (not via success action), no action needed
            // The success action listener in ngOnInit will handle reloading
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
                // Feedback was submitted successfully, reload the list
                this.loadRequests();
            }
        });
    }

    getRequestTypeLabel(type: RequestType | undefined): string {
        if (!type) return 'Unknown';
        switch (type) {
            case RequestType.$1: return 'Cleaning';
            case RequestType.$2: return 'Amenity';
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

    canCancelRequest(request: HousekeepingRequestResponse): boolean {
        return request.status === RequestStatus.$1; // Pending
    }

    canRateRequest(request: HousekeepingRequestResponse): boolean {
        return request.status === RequestStatus.$3; // Completed
    }

    private filterRequests(requests: HousekeepingRequestResponse[], activeTab: 'active' | 'completed'): HousekeepingRequestResponse[] {
        if (activeTab === 'active') {
            return requests.filter(r => r.status === RequestStatus.$1 || r.status === RequestStatus.$2);
        } else {
            return requests.filter(r => r.status === RequestStatus.$3 || r.status === RequestStatus.$4);
        }
    }
}
