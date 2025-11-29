import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of, timer } from 'rxjs';
import { map, catchError, switchMap, takeUntil, withLatestFrom, filter } from 'rxjs/operators';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as MaintenanceAdminActions from './maintenance-admin.actions';
import { MaintenanceAdminService } from '../../../api-client/services';
import { selectAutoRefreshEnabled } from './maintenance-admin.selectors';
import { AppState } from 'src/app/store/app.state';

@Injectable()
export class MaintenanceAdminEffects {
  private actions$ = inject(Actions);
  private store = inject(Store<AppState>);
  private maintenanceAdminService = inject(MaintenanceAdminService);
  private snackBar = inject(MatSnackBar);

  // Load all requests
  loadRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.loadRequests, MaintenanceAdminActions.refreshRequests),
      switchMap(({ hotelId }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsGet({ hotelId }).pipe(
          map((requests) => MaintenanceAdminActions.loadRequestsSuccess({ requests })),
          catchError((error) => {
            this.snackBar.open('Failed to load requests', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.loadRequestsFailure({ error: error.message || 'Failed to load requests' }));
          })
        )
      )
    )
  );

  // Load pending requests
  loadPendingRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.loadPendingRequests),
      switchMap(({ hotelId }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsPendingGet({ hotelId }).pipe(
          map((requests) => MaintenanceAdminActions.loadPendingRequestsSuccess({ requests })),
          catchError((error) => {
            this.snackBar.open('Failed to load pending requests', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.loadRequestsFailure({ error: error.message || 'Failed to load pending requests' }));
          })
        )
      )
    )
  );

  // Load request details
  loadRequestDetails$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.loadRequestDetails),
      switchMap(({ hotelId, requestId }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsRequestIdGet({ hotelId, requestId }).pipe(
          map((request) => MaintenanceAdminActions.loadRequestDetailsSuccess({ request })),
          catchError((error) => {
            this.snackBar.open('Failed to load request details', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.loadRequestDetailsFailure({ error: error.message || 'Failed to load request details' }));
          })
        )
      )
    )
  );

  // Load assignable staff
  loadAssignableStaff$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.loadAssignableStaff),
      switchMap(({ hotelId, requestId }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsRequestIdAssignableStaffGet({
          hotelId,
          requestId
        }).pipe(
          map((staff) => MaintenanceAdminActions.loadAssignableStaffSuccess({ staff })),
          catchError((error) => {
            this.snackBar.open('Failed to load assignable staff', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.loadAssignableStaffFailure({ error: error.message || 'Failed to load assignable staff' }));
          })
        )
      )
    )
  );

  // Assign staff
  assignStaff$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.assignStaff),
      switchMap(({ hotelId, requestId, staffUserId }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsRequestIdAssignPost({
          hotelId,
          requestId,
          body: { staffUserId }
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Staff assigned successfully', 'Close', { duration: 3000 });
            return [
              MaintenanceAdminActions.assignStaffSuccess({ requestId }),
              MaintenanceAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to assign staff', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.assignStaffFailure({ error: error.message || 'Failed to assign staff' }));
          })
        )
      )
    )
  );

  // Accept request (self-assign)
  acceptRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.acceptRequest),
      switchMap(({ hotelId, requestId }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsRequestIdAcceptPost({
          hotelId,
          requestId
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Request accepted successfully', 'Close', { duration: 3000 });
            return [
              MaintenanceAdminActions.acceptRequestSuccess({ requestId }),
              MaintenanceAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to accept request', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.acceptRequestFailure({ error: error.message || 'Failed to accept request' }));
          })
        )
      )
    )
  );

  // Update request status
  updateRequestStatus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.updateRequestStatus),
      switchMap(({ hotelId, requestId, status, notes }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsRequestIdStatusPut({
          hotelId,
          requestId,
          body: {
            newStatus: status,
            notes: notes || null
          }
        }).pipe(
          switchMap((updatedRequest) => {
            this.snackBar.open('Status updated successfully', 'Close', { duration: 3000 });
            return [
              MaintenanceAdminActions.updateRequestStatusSuccess({ request: updatedRequest }),
              MaintenanceAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to update status', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.updateRequestStatusFailure({ error: error.message || 'Failed to update status' }));
          })
        )
      )
    )
  );

  // Complete request
  completeRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.completeRequest),
      switchMap(({ hotelId, requestId, completionNotes, resolutionDetails, actualDurationMinutes }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsRequestIdCompletePost({
          hotelId,
          requestId,
          body: {
            completionNotes: completionNotes || '',
            resolutionDetails: resolutionDetails || '',
            actualDurationMinutes: actualDurationMinutes || null
          }
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Request completed successfully', 'Close', { duration: 3000 });
            return [
              MaintenanceAdminActions.completeRequestSuccess({ requestId }),
              MaintenanceAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to complete request', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.completeRequestFailure({ error: error.message || 'Failed to complete request' }));
          })
        )
      )
    )
  );

  // Create request
  createRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.createRequest),
      switchMap(({ hotelId, request }) =>
        this.maintenanceAdminService.apiHotelsHotelIdMaintenanceAdminRequestsPost({
          hotelId,
          body: request
        }).pipe(
          switchMap((createdRequest) => {
            this.snackBar.open('Maintenance request created successfully', 'Close', { duration: 3000 });
            return [
              MaintenanceAdminActions.createRequestSuccess({ request: createdRequest }),
              MaintenanceAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to create request', 'Close', { duration: 3000 });
            return of(MaintenanceAdminActions.createRequestFailure({ error: error.message || 'Failed to create request' }));
          })
        )
      )
    )
  );

  // Auto-refresh timer (every 5 seconds)
  autoRefresh$ = createEffect(() =>
    this.actions$.pipe(
      ofType(MaintenanceAdminActions.startAutoRefresh),
      switchMap(({ hotelId }) =>
        timer(5000, 5000).pipe(
          withLatestFrom(this.store.select(selectAutoRefreshEnabled)),
          filter(([, enabled]) => enabled),
          map(() => MaintenanceAdminActions.refreshRequests({ hotelId })),
          takeUntil(
            this.actions$.pipe(ofType(MaintenanceAdminActions.stopAutoRefresh))
          )
        )
      )
    )
  );
}

