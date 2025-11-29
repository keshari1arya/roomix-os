import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { of } from 'rxjs';
import { catchError, map, mergeMap, tap, switchMap } from 'rxjs/operators';
import { Router } from '@angular/router';
import * as ActionsSet from './guest-spa.actions';
import { GuestSpaService } from 'src/app/api-client/services/guest-spa.service';
import { GuestProfileService } from 'src/app/api-client/services/guest-profile.service';
import { NotificationService } from 'src/app/core/services/notification.service';

@Injectable()
export class GuestSpaEffects {
    constructor(
        private actions$: Actions,
        private guestSpaService: GuestSpaService,
        private guestProfileService: GuestProfileService,
        private notificationService: NotificationService,
        private router: Router
    ) { }

    loadTreatments$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.loadTreatments),
        mergeMap(({ hotelId }) => this.guestSpaService.apiGuestSpaTreatmentsGet({ hotelId }).pipe(
            map(treatments => ActionsSet.loadTreatmentsSuccess({ treatments: treatments || [] })),
            catchError(err => of(ActionsSet.loadTreatmentsFailure({ error: err.message || 'Failed to load treatments' })))
        ))
    ));

    loadMyAppointments$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.loadMyAppointments),
        mergeMap(({ hotelId }) => this.guestSpaService.apiGuestSpaAppointmentsGet({ hotelId }).pipe(
            map(list => ActionsSet.loadMyAppointmentsSuccess({ appointments: list || [] })),
            catchError(err => of(ActionsSet.loadMyAppointmentsFailure({ error: err.message || 'Failed to load appointments' })))
        ))
    ));

    cancelAppointment$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.cancelAppointment),
        mergeMap(({ hotelId, appointmentId, reason }) => this.guestSpaService.apiGuestSpaAppointmentsIdCancelPost({ id: appointmentId, hotelId, body: { reason } }).pipe(
            map(() => {
                this.notificationService.success('GUEST.SPA.CANCEL_SUCCESS');
                return ActionsSet.cancelAppointmentSuccess({ appointmentId });
            }),
            catchError(err => {
                this.notificationService.error('GUEST.SPA.CANCEL_FAILED');
                return of(ActionsSet.cancelAppointmentFailure({ error: err.message || 'Failed to cancel appointment' }));
            })
        ))
    ));

    rateAppointment$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.rateAppointment),
        mergeMap(({ hotelId, appointmentId, rating, review }) => {
            return this.guestSpaService.apiGuestSpaAppointmentsIdRatePost({
                id: appointmentId,
                hotelId,
                body: { appointmentId, rating, review }
            }).pipe(
                switchMap(() => {
                    this.notificationService.success('SPA.RATE_SUCCESS');
                    // Reload appointments to get updated rating
                    return [
                        ActionsSet.rateAppointmentSuccess({ appointmentId }),
                        ActionsSet.loadMyAppointments({ hotelId })
                    ];
                }),
                catchError(err => {
                    this.notificationService.error('SPA.RATE_FAILED');
                    return of(ActionsSet.rateAppointmentFailure({ error: err.message || 'Failed to rate appointment' }));
                })
            );
        })
    ));

    loadStayWindow$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.loadStayWindow),
        mergeMap(({ hotelId, roomId }) => this.guestProfileService.apiGuestProfileStayWindowGet({ hotelId, roomId }).pipe(
            map((win) => ActionsSet.loadStayWindowSuccess({ checkInDate: (win as any).checkInDate!, checkOutDate: (win as any).checkOutDate! })),
            catchError(err => of(ActionsSet.loadStayWindowFailure({ error: err.message || 'Failed to load stay window' })))
        ))
    ));
    loadAvailability$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.loadAvailability),
        mergeMap(({ hotelId, date, treatmentId, variantId }) => {
            const params: any = { hotelId, date };
            if (treatmentId) {
                params.treatmentId = treatmentId;
            }
            if (variantId) {
                params.variantId = variantId;
            }
            return this.guestSpaService.apiGuestSpaAvailabilityGet(params).pipe(
                map(slots => ActionsSet.loadAvailabilitySuccess({ slots: slots || [] })),
                catchError(err => of(ActionsSet.loadAvailabilityFailure({ error: err.message || 'Failed to load availability' })))
            );
        })
    ));

    bookAppointment$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.bookAppointment),
        mergeMap(({ hotelId, request }) => this.guestSpaService.apiGuestSpaAppointmentsPost({ hotelId, body: request }).pipe(
            map(appt => {
                this.notificationService.success('GUEST.SPA.BOOK_SUCCESS');
                return ActionsSet.bookAppointmentSuccess({ appointment: appt });
            }),
            catchError(err => {
                this.notificationService.error('GUEST.SPA.BOOK_FAILED');
                return of(ActionsSet.bookAppointmentFailure({ error: err.message || 'Failed to book appointment' }));
            })
        ))
    ));

    bookAppointmentSuccessNavigate$ = createEffect(() => this.actions$.pipe(
        ofType(ActionsSet.bookAppointmentSuccess),
        tap(({ appointment }) => {
            if (appointment?.id) {
                this.router.navigate(['/guest/spa/appointments'], { queryParams: { appointmentId: appointment.id } });
            } else {
                this.router.navigate(['/guest/spa/appointments']);
            }
        })
    ), { dispatch: false });
}


