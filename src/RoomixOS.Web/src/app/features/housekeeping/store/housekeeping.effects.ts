import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of, timer, EMPTY } from 'rxjs';
import {
    map,
    catchError,
    switchMap,
    takeUntil,
    withLatestFrom,
    filter
} from 'rxjs/operators';
import * as HousekeepingActions from './housekeeping.actions';
import { selectAutoRefreshEnabled } from './housekeeping.selectors';
import { HousekeepingAdminService } from '../../../api-client/services/housekeeping-admin.service';
import { NotificationService } from '../../../core/services/notification.service';

@Injectable()
export class HousekeepingEffects {
    private actions$ = inject(Actions);
    private store = inject(Store);
    private housekeepingAdminService = inject(HousekeepingAdminService);
    private notificationService = inject(NotificationService);

    // Load All Requests using consolidated endpoint
    loadRequests$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.loadRequests),
            switchMap(({ hotelId, requestType }) => {
                return this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsGet({
                    hotelId,
                    status: requestType as any
                }).pipe(
                    map((requests) => {
                        return HousekeepingActions.loadRequestsSuccess({ requests });
                    }),
                    catchError(error => {
                        return of(HousekeepingActions.loadRequestsFailure({
                            error: error.message || 'Failed to load housekeeping requests'
                        }));
                    })
                );
            })
        )
    );

    // Refresh Requests (background refresh)
    refreshRequests$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.refreshRequests),
            switchMap(({ hotelId }) => {
                return this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsGet({
                    hotelId
                }).pipe(
                    map((requests) => {
                        return HousekeepingActions.loadRequestsSuccess({ requests });
                    }),
                    catchError(error =>
                        of(HousekeepingActions.setError({
                            error: 'Failed to refresh housekeeping requests'
                        }))
                    )
                );
            })
        )
    );

    // Auto Refresh Timer (5 seconds)
    autoRefresh$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.startAutoRefresh),
            switchMap(({ hotelId }) =>
                timer(0, 5000).pipe( // Refresh every 5 seconds
                    withLatestFrom(this.store.select(selectAutoRefreshEnabled)),
                    filter(([, autoRefreshEnabled]) => autoRefreshEnabled),
                    map(() => HousekeepingActions.refreshRequests({ hotelId })),
                    takeUntil(
                        this.actions$.pipe(
                            ofType(HousekeepingActions.stopAutoRefresh)
                        )
                    )
                )
            )
        )
    );

    // Assign Request
    assignRequest$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.assignRequest),
            switchMap(({ hotelId, requestId, staffId, estimatedDuration }) =>
                this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsRequestIdAssignPost({
                    hotelId,
                    requestId,
                    body: { staffUserId: staffId }
                }).pipe(
                    switchMap(() => {
                        this.notificationService.success('Request assigned successfully');
                        // Refresh requests to get updated data
                        return of(HousekeepingActions.refreshRequests({ hotelId }));
                    }),
                    catchError(error => {
                        this.notificationService.error('Failed to assign request');
                        return of(HousekeepingActions.assignRequestFailure({
                            error: error.message || 'Failed to assign request',
                            requestId
                        }));
                    })
                )
            )
        )
    );

    // Load Assignable Staff
    loadAssignableStaff$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.loadAssignableStaff),
            switchMap(({ hotelId, requestId }) =>
                this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsRequestIdAssignableStaffGet({
                    hotelId,
                    requestId
                }).pipe(
                    map((staff) => HousekeepingActions.loadAssignableStaffSuccess({ staff })),
                    catchError(error => of(HousekeepingActions.loadAssignableStaffFailure({
                        error: error.message || 'Failed to load staff'
                    })))
                )
            )
        )
    );

    // Complete Request
    completeRequest$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.completeRequest),
            switchMap(({ hotelId, requestId, notes, actualDuration }) =>
                this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsRequestIdCompletePost({
                    hotelId,
                    requestId,
                    body: { completionNotes: notes || undefined }
                }).pipe(
                    switchMap(() => {
                        this.notificationService.success('Request completed successfully');
                        // Refresh requests to get updated data
                        return of(HousekeepingActions.refreshRequests({ hotelId }));
                    }),
                    catchError(error => {
                        this.notificationService.error('Failed to complete request');
                        return of(HousekeepingActions.completeRequestFailure({
                            error: error.message || 'Failed to complete request',
                            requestId
                        }));
                    })
                )
            )
        )
    );

    // Accept Request
    acceptRequest$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.acceptRequest),
            switchMap(({ hotelId, requestId, staffId }) =>
                this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsRequestIdAssignPost({
                    hotelId,
                    requestId,
                    body: { staffUserId: staffId }
                }).pipe(
                    switchMap(() => {
                        this.notificationService.success('Request accepted successfully');
                        // Refresh requests to get updated data
                        return of(HousekeepingActions.refreshRequests({ hotelId }));
                    }),
                    catchError(error => {
                        this.notificationService.error('Failed to accept request');
                        return of(HousekeepingActions.acceptRequestFailure({
                            error: error.message || 'Failed to accept request'
                        }));
                    })
                )
            )
        )
    );

    // Update Request Status
    updateRequestStatus$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.updateRequestStatus),
            switchMap(({ hotelId, requestId, status }) => {
                // TODO: Implement status update endpoint
                // For now, just show notification
                this.notificationService.success('Request status updated');
                return of(HousekeepingActions.refreshRequests({ hotelId }));
            })
        )
    );

    // Load Request Details
    loadRequestDetails$ = createEffect(() =>
        this.actions$.pipe(
            ofType(HousekeepingActions.loadRequestDetails),
            switchMap(({ hotelId, requestId }) =>
                this.housekeepingAdminService.apiHotelsHotelIdHousekeepingAdminRequestsRequestIdGet({
                    hotelId,
                    requestId
                }).pipe(
                    map((requestDetails) => {
                        return HousekeepingActions.loadRequestDetailsSuccess({ requestDetails });
                    }),
                    catchError(error => {
                        this.notificationService.error('Failed to load request details');
                        return of(HousekeepingActions.loadRequestDetailsFailure({
                            error: error.message || 'Failed to load request details'
                        }));
                    })
                )
            )
        )
    );

    // Show Error Notifications
    showErrorNotification$ = createEffect(() =>
        this.actions$.pipe(
            ofType(
                HousekeepingActions.loadRequestsFailure,
                HousekeepingActions.assignRequestFailure,
                HousekeepingActions.completeRequestFailure,
                HousekeepingActions.acceptRequestFailure,
                HousekeepingActions.updateRequestStatusFailure,
                HousekeepingActions.loadRequestDetailsFailure,
                HousekeepingActions.setError
            ),
            map(({ error }) => {
                this.notificationService.error(error);
                return EMPTY;
            })
        ),
        { dispatch: false }
    );
}
