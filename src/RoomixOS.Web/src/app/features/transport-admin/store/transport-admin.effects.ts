import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of, timer } from 'rxjs';
import { map, catchError, switchMap, tap, takeUntil, withLatestFrom, filter } from 'rxjs/operators';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as TransportAdminActions from './transport-admin.actions';
import { TransportAdminService } from '../../../api-client/services';
import { selectAutoRefreshEnabled } from './transport-admin.selectors';

@Injectable()
export class TransportAdminEffects {
  private actions$ = inject(Actions);
  private store = inject(Store);
  private transportAdminService = inject(TransportAdminService);
  private snackBar = inject(MatSnackBar);

  // Load all requests
  loadRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.loadRequests, TransportAdminActions.refreshRequests),
      switchMap(({ hotelId }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsGet({ hotelId }).pipe(
          map((requests) => TransportAdminActions.loadRequestsSuccess({ requests })),
          catchError((error) => {
            this.snackBar.open('Failed to load requests', 'Close', { duration: 3000 });
            return of(TransportAdminActions.loadRequestsFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Load pending requests
  loadPendingRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.loadPendingRequests),
      switchMap(({ hotelId }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsPendingGet({ hotelId }).pipe(
          map((requests) => TransportAdminActions.loadPendingRequestsSuccess({ requests })),
          catchError((error) => {
            this.snackBar.open('Failed to load pending requests', 'Close', { duration: 3000 });
            return of(TransportAdminActions.loadRequestsFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Load request details
  loadRequestDetails$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.loadRequestDetails),
      switchMap(({ hotelId, requestId }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsRequestIdGet({ hotelId, requestId }).pipe(
          map((request) => TransportAdminActions.loadRequestDetailsSuccess({ request })),
          catchError((error) => {
            this.snackBar.open('Failed to load request details', 'Close', { duration: 3000 });
            return of(TransportAdminActions.loadRequestDetailsFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Load assignable drivers
  loadAssignableDrivers$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.loadAssignableDrivers),
      switchMap(({ hotelId, requestId }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsRequestIdAssignableDriversGet({
          hotelId,
          requestId
        }).pipe(
          map((drivers) => TransportAdminActions.loadAssignableDriversSuccess({ drivers })),
          catchError((error) => {
            this.snackBar.open('Failed to load assignable drivers', 'Close', { duration: 3000 });
            return of(TransportAdminActions.loadAssignableDriversFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Assign driver
  assignDriver$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.assignDriver),
      switchMap(({ hotelId, requestId, driverUserId }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsRequestIdAssignPost({
          hotelId,
          requestId,
          body: { driverUserId }
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Driver assigned successfully', 'Close', { duration: 3000 });
            return [
              TransportAdminActions.assignDriverSuccess({ requestId }),
              TransportAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to assign driver', 'Close', { duration: 3000 });
            return of(TransportAdminActions.assignDriverFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Accept request
  acceptRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.acceptRequest),
      switchMap(({ hotelId, requestId }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsRequestIdAcceptPost({
          hotelId,
          requestId
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Request accepted successfully', 'Close', { duration: 3000 });
            return [
              TransportAdminActions.acceptRequestSuccess({ requestId }),
              TransportAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to accept request', 'Close', { duration: 3000 });
            return of(TransportAdminActions.acceptRequestFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Update request status
  updateRequestStatus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.updateRequestStatus),
      switchMap(({ hotelId, requestId, request }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsRequestIdStatusPut({
          hotelId,
          requestId,
          body: request
        }).pipe(
          switchMap((updatedRequest) => {
            this.snackBar.open('Status updated successfully', 'Close', { duration: 3000 });
            return [
              TransportAdminActions.updateRequestStatusSuccess({ request: updatedRequest }),
              TransportAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to update status', 'Close', { duration: 3000 });
            return of(TransportAdminActions.updateRequestStatusFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Complete request
  completeRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.completeRequest),
      switchMap(({ hotelId, requestId, request }) =>
        this.transportAdminService.apiHotelsHotelIdTransportAdminRequestsRequestIdCompletePost({
          hotelId,
          requestId,
          body: request
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Request completed successfully', 'Close', { duration: 3000 });
            return [
              TransportAdminActions.completeRequestSuccess({ requestId }),
              TransportAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to complete request', 'Close', { duration: 3000 });
            return of(TransportAdminActions.completeRequestFailure({ error: error.message }));
          })
        )
      )
    )
  );

  // Auto-refresh timer (every 5 seconds)
  autoRefresh$ = createEffect(() =>
    this.actions$.pipe(
      ofType(TransportAdminActions.startAutoRefresh),
      switchMap(({ hotelId }) =>
        timer(5000, 5000).pipe(
          withLatestFrom(this.store.select(selectAutoRefreshEnabled)),
          filter(([, enabled]) => enabled),
          map(() => TransportAdminActions.refreshRequests({ hotelId })),
          takeUntil(
            this.actions$.pipe(ofType(TransportAdminActions.stopAutoRefresh))
          )
        )
      )
    )
  );
}
