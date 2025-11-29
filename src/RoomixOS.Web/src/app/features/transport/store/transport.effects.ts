import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { of } from 'rxjs';
import { map, catchError, switchMap, tap } from 'rxjs/operators';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import * as TransportActions from './transport.actions';
import { TransportService } from '../../../api-client/services';
import { TokenService } from '../../../core/services/token.service';

@Injectable()
export class TransportEffects {
    private actions$ = inject(Actions);
    private transportService = inject(TransportService);
    private tokenService = inject(TokenService);
    private snackBar = inject(MatSnackBar);
    private router = inject(Router);

    loadTransportRequests$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.loadTransportRequests),
            switchMap(() => {
                const hotelId = this.tokenService.getHotelId();
                if (!hotelId) {
                    return of(TransportActions.loadTransportRequestsFailure({ error: 'Hotel ID not found' }));
                }

                return this.transportService.apiHotelsHotelIdTransportRequestsGet({ hotelId }).pipe(
                    map((requests) => TransportActions.loadTransportRequestsSuccess({ requests })),
                    catchError((error) => of(TransportActions.loadTransportRequestsFailure({ error: error.message })))
                );
            })
        )
    );

    loadTransportRequestDetails$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.loadTransportRequestDetails),
            switchMap(({ requestId }) => {
                const hotelId = this.tokenService.getHotelId();
                if (!hotelId) {
                    return of(TransportActions.loadTransportRequestDetailsFailure({ error: 'Hotel ID not found' }));
                }

                return this.transportService.apiHotelsHotelIdTransportRequestsRequestIdGet({ hotelId, requestId }).pipe(
                    map((request) => TransportActions.loadTransportRequestDetailsSuccess({ request })),
                    catchError((error) => of(TransportActions.loadTransportRequestDetailsFailure({ error: error.message })))
                );
            })
        )
    );

    createTransportRequest$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.createTransportRequest),
            switchMap(({ request }) => {
                const hotelId = this.tokenService.getHotelId();
                if (!hotelId) {
                    return of(TransportActions.createTransportRequestFailure({ error: 'Hotel ID not found' }));
                }

                return this.transportService.apiHotelsHotelIdTransportRequestsPost({ hotelId, body: request }).pipe(
                    map((createdRequest) => TransportActions.createTransportRequestSuccess({ request: createdRequest })),
                    catchError((error) => of(TransportActions.createTransportRequestFailure({ error: error.message })))
                );
            })
        )
    );

    createTransportRequestSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.createTransportRequestSuccess),
            tap(() => {
                this.snackBar.open('Transport request created successfully', 'Close', { duration: 3000 });
                this.router.navigate(['/guest/transport']);
            })
        ),
        { dispatch: false }
    );

    cancelTransportRequest$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.cancelTransportRequest),
            switchMap(({ requestId, reason }) => {
                const hotelId = this.tokenService.getHotelId();
                if (!hotelId) {
                    return of(TransportActions.cancelTransportRequestFailure({ error: 'Hotel ID not found' }));
                }

                return this.transportService.apiHotelsHotelIdTransportRequestsRequestIdCancelPost({ hotelId, requestId, body: { reason } }).pipe(
                    map(() => TransportActions.cancelTransportRequestSuccess({ requestId })),
                    catchError((error) => of(TransportActions.cancelTransportRequestFailure({ error: error.message })))
                );
            })
        )
    );

    cancelTransportRequestSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.cancelTransportRequestSuccess),
            tap(() => {
                this.snackBar.open('Transport request cancelled successfully', 'Close', { duration: 3000 });
            })
        ),
        { dispatch: false }
    );

    submitTransportFeedback$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.submitTransportFeedback),
            switchMap(({ requestId, rating, comments }) => {
                const hotelId = this.tokenService.getHotelId();
                if (!hotelId) {
                    return of(TransportActions.submitTransportFeedbackFailure({ error: 'Hotel ID not found' }));
                }

                return this.transportService.apiHotelsHotelIdTransportRequestsRequestIdFeedbackPost({ hotelId, requestId, body: { rating, comments } }).pipe(
                    map(() => TransportActions.submitTransportFeedbackSuccess({ requestId })),
                    catchError((error) => of(TransportActions.submitTransportFeedbackFailure({ error: error.message })))
                );
            })
        )
    );

    submitTransportFeedbackSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TransportActions.submitTransportFeedbackSuccess),
            tap(() => {
                this.snackBar.open('Feedback submitted successfully', 'Close', { duration: 3000 });
            })
        ),
        { dispatch: false }
    );

    // Error handling
    handleError$ = createEffect(() =>
        this.actions$.pipe(
            ofType(
                TransportActions.loadTransportRequestsFailure,
                TransportActions.loadTransportRequestDetailsFailure,
                TransportActions.createTransportRequestFailure,
                TransportActions.cancelTransportRequestFailure,
                TransportActions.submitTransportFeedbackFailure
            ),
            tap(({ error }) => {
                this.snackBar.open(`Error: ${error}`, 'Close', { duration: 5000 });
            })
        ),
        { dispatch: false }
    );
}
