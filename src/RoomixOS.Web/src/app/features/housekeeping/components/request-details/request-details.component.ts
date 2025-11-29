import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { Store } from '@ngrx/store';
import { Subject, Observable } from 'rxjs';
import { takeUntil, map } from 'rxjs/operators';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Actions, ofType } from '@ngrx/effects';

import * as HousekeepingActions from '../../store/housekeeping.actions';
import * as HousekeepingSelectors from '../../store/housekeeping.selectors';
import { selectCurrentHotelId } from '../../../../store/app.selectors';
import { RequestType, RequestPriority, RequestStatus } from '../../store/housekeeping.state';
import { HousekeepingRequestResponse, HousekeepingRequestDetailsResponse, AssignableStaffResponse } from 'src/app/api-client';
import { TokenService } from '../../../../core/services/token.service';

export interface RequestDetailsDialogData {
    request: HousekeepingRequestResponse;
}

@Component({
    selector: 'app-request-details',
    standalone: true,
    imports: [
        CommonModule,
        MatCardModule,
        MatButtonModule,
        MatIconModule,
        MatChipsModule,
        MatProgressSpinnerModule,
        MatDialogModule,
        MatDividerModule,
        MatFormFieldModule,
        MatSelectModule
    ],
    templateUrl: './request-details.component.html'
})
export class RequestDetailsComponent implements OnInit, OnDestroy {
    private store = inject(Store);
    private dialogRef = inject(MatDialogRef<RequestDetailsComponent>);
    private data = inject<RequestDetailsDialogData>(MAT_DIALOG_DATA);
    private destroy$ = new Subject<void>();
    private tokenService = inject(TokenService);
    private actions$ = inject(Actions);

    // Observables
    requestDetails$: Observable<HousekeepingRequestDetailsResponse | null>;
    loading$: Observable<boolean>;
    hotelId$: Observable<string | null>;
    assignableStaff$: Observable<AssignableStaffResponse[]>;

    // Component state
    request: HousekeepingRequestResponse;
    private pendingComplete = false;

    // Temporary array; will be populated via store when wired to backend
    assignableStaff: Array<{ userId: string; fullName: string }> = [];

    constructor() {
        this.request = this.data.request;
        this.requestDetails$ = this.store.select(HousekeepingSelectors.selectRequestDetails);
        this.loading$ = this.store.select(HousekeepingSelectors.selectLoadingRequestDetails);
        this.hotelId$ = this.store.select(selectCurrentHotelId);
        this.assignableStaff$ = this.store.select(HousekeepingSelectors.selectAssignableStaff);
    }

    onComplete(): void {
        this.hotelId$.pipe(takeUntil(this.destroy$)).subscribe(hotelId => {
            if (!hotelId) return;
            this.pendingComplete = true;
            this.store.dispatch(HousekeepingActions.completeRequest({
                hotelId,
                requestId: String(this.request.id)
            }));
        });
    }

    ngOnInit(): void {
        // Load request details when dialog opens
        this.hotelId$.pipe(
            takeUntil(this.destroy$)
        ).subscribe(hotelId => {
            if (hotelId && this.request.id) {
                this.store.dispatch(HousekeepingActions.loadRequestDetails({
                    hotelId,
                    requestId: this.request.id
                }));
                this.store.dispatch(HousekeepingActions.loadAssignableStaff({
                    hotelId,
                    requestId: String(this.request.id)
                }));
            }
        });

        // Close dialog after refresh triggered by a successful complete
        this.actions$.pipe(
            ofType(HousekeepingActions.refreshRequests),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            if (this.pendingComplete) {
                this.pendingComplete = false;
                this.dialogRef.close(true);
            }
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
        // Clear request details when dialog closes
        this.store.dispatch(HousekeepingActions.clearRequestDetails());
    }

    onClose(): void {
        this.dialogRef.close();
    }

    onAssignToMe(): void {
        this.hotelId$.pipe(takeUntil(this.destroy$)).subscribe(hotelId => {
            if (!hotelId) return;
            const currentUserId = this.tokenService.getCurrentUserId();
            if (!currentUserId) return;
            this.store.dispatch(HousekeepingActions.assignRequest({
                hotelId,
                requestId: String(this.request.id),
                staffId: currentUserId
            }));
        });
    }

    onAssign(value: string): void {
        if (!value) return;
        if (value === 'me') {
            this.onAssignToMe();
            return;
        }
        this.hotelId$.pipe(takeUntil(this.destroy$)).subscribe(hotelId => {
            if (!hotelId) return;
            this.store.dispatch(HousekeepingActions.assignRequest({
                hotelId,
                requestId: String(this.request.id),
                staffId: value
            }));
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

    getRequestTypeIcon(type: RequestType | undefined): string {
        switch (type) {
            case RequestType.$1: return 'cleaning_services';
            case RequestType.$2: return 'room_service';
            default: return 'help';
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

    getCleaningTypeLabel(type: any): string {
        // Assuming CleaningType enum values
        const typeStr = String(type);
        switch (typeStr) {
            case '1':
            case '$1': return 'Standard';
            case '2':
            case '$2': return 'Deep';
            case '3':
            case '$3': return 'Turn';
            case '4':
            case '$4': return 'Checkout';
            default: return 'Unknown';
        }
    }

    hasCleaningDetails(details: HousekeepingRequestDetailsResponse | null): boolean {
        return details?.cleaning !== undefined && details.cleaning !== null;
    }

    hasAmenityDetails(details: HousekeepingRequestDetailsResponse | null): boolean {
        return details?.amenity !== undefined && details.amenity !== null;
    }
}

