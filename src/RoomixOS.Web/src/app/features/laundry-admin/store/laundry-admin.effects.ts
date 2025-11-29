import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of, timer } from 'rxjs';
import { map, catchError, switchMap, takeUntil, withLatestFrom, filter } from 'rxjs/operators';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as LaundryAdminActions from './laundry-admin.actions';
import { LaundryStaffService, LaundryService } from '../../../api-client/services';
import { selectAutoRefreshEnabled } from './laundry-admin.selectors';
import { AppState } from 'src/app/store/app.state';

@Injectable()
export class LaundryAdminEffects {
  private actions$ = inject(Actions);
  private store = inject(Store<AppState>);
  private laundryStaffService = inject(LaundryStaffService);
  private laundryService = inject(LaundryService);
  private snackBar = inject(MatSnackBar);

  // Load processing queue
  loadProcessingQueue$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.loadProcessingQueue, LaundryAdminActions.refreshRequests),
      switchMap((action) => {
        const hotelId = 'hotelId' in action ? action.hotelId : '';
        const status = 'status' in action ? action.status : undefined;
        return this.laundryStaffService.apiHotelsHotelIdLaundryStaffQueueGet({ 
          hotelId,
          status: status ?? undefined
        }).pipe(
          map((requests) => LaundryAdminActions.loadProcessingQueueSuccess({ requests })),
          catchError((error) => {
            this.snackBar.open('Failed to load processing queue', 'Close', { duration: 3000 });
            return of(LaundryAdminActions.loadProcessingQueueFailure({ error: error.message || 'Failed to load processing queue' }));
          })
        );
      })
    )
  );

  // Load request details
  loadRequestDetails$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.loadRequestDetails),
      switchMap(({ hotelId, requestId }) =>
        this.laundryService.apiHotelsHotelIdLaundryRequestsRequestIdGet({ hotelId, requestId }).pipe(
          map((request) => LaundryAdminActions.loadRequestDetailsSuccess({ request })),
          catchError((error) => {
            this.snackBar.open('Failed to load request details', 'Close', { duration: 3000 });
            return of(LaundryAdminActions.loadRequestDetailsFailure({ error: error.message || 'Failed to load request details' }));
          })
        )
      )
    )
  );

  // Assign staff
  assignStaff$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.assignStaff),
      switchMap(({ hotelId, requestId, staffUserId }) =>
        this.laundryStaffService.apiHotelsHotelIdLaundryStaffRequestsRequestIdAssignPost({
          hotelId,
          requestId,
          body: { staffUserId }
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Staff assigned successfully', 'Close', { duration: 3000 });
            return [
              LaundryAdminActions.assignStaffSuccess({ requestId }),
              LaundryAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to assign staff', 'Close', { duration: 3000 });
            return of(LaundryAdminActions.assignStaffFailure({ error: error.message || 'Failed to assign staff' }));
          })
        )
      )
    )
  );

  // Accept request (self-assign) - handled in component with current user ID

  // Update request status
  updateRequestStatus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.updateRequestStatus),
      switchMap(({ hotelId, requestId, status, notes }) =>
        this.laundryStaffService.apiHotelsHotelIdLaundryStaffRequestsRequestIdStatusPost({
          hotelId,
          requestId,
          body: {
            status,
            notes: notes || null
          }
        }).pipe(
          switchMap((updatedRequest) => {
            this.snackBar.open('Status updated successfully', 'Close', { duration: 3000 });
            return [
              LaundryAdminActions.updateRequestStatusSuccess({ request: updatedRequest }),
              LaundryAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to update status', 'Close', { duration: 3000 });
            return of(LaundryAdminActions.updateRequestStatusFailure({ error: error.message || 'Failed to update status' }));
          })
        )
      )
    )
  );

  // Log processing stage
  logProcessingStage$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.logProcessingStage),
      switchMap(({ hotelId, requestId, stage, notes }) =>
        this.laundryStaffService.apiHotelsHotelIdLaundryStaffRequestsRequestIdProcessingLogPost({
          hotelId,
          requestId,
          body: {
            stage,
            notes: notes || null
          }
        }).pipe(
          switchMap(() => {
            this.snackBar.open('Processing stage logged successfully', 'Close', { duration: 3000 });
            return [
              LaundryAdminActions.logProcessingStageSuccess({ requestId }),
              LaundryAdminActions.refreshRequests({ hotelId })
            ];
          }),
          catchError((error) => {
            this.snackBar.open('Failed to log processing stage', 'Close', { duration: 3000 });
            return of(LaundryAdminActions.logProcessingStageFailure({ error: error.message || 'Failed to log processing stage' }));
          })
        )
      )
    )
  );

  // Load assignable staff
  loadAssignableStaff$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.loadAssignableStaff),
      switchMap(({ hotelId, requestId }) =>
        this.laundryStaffService.apiHotelsHotelIdLaundryStaffRequestsRequestIdAssignableStaffGet({
          hotelId,
          requestId
        }).pipe(
          map((staff) => LaundryAdminActions.loadAssignableStaffSuccess({ staff })),
          catchError((error) => {
            this.snackBar.open('Failed to load assignable staff', 'Close', { duration: 3000 });
            return of(LaundryAdminActions.loadAssignableStaffFailure({ error: error.message || 'Failed to load assignable staff' }));
          })
        )
      )
    )
  );

  // Auto-refresh timer (every 5 seconds)
  autoRefresh$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LaundryAdminActions.startAutoRefresh),
      switchMap(({ hotelId }) =>
        timer(5000, 5000).pipe(
          withLatestFrom(this.store.select(selectAutoRefreshEnabled)),
          filter(([, enabled]) => enabled),
          map(() => LaundryAdminActions.refreshRequests({ hotelId })),
          takeUntil(
            this.actions$.pipe(ofType(LaundryAdminActions.stopAutoRefresh))
          )
        )
      )
    )
  );
}

