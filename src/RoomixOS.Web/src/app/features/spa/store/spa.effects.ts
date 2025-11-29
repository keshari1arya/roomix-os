import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { EMPTY, from, of } from 'rxjs';
import { catchError, map, mergeMap, withLatestFrom } from 'rxjs/operators';
import * as AppSelectors from '../../../store/app.selectors';
import * as SpaActions from './spa.actions';
import {
  TreatmentResponse,
  TherapistResponse,
  TimeSlotResponse,
  AppointmentResponse,
  BookAppointmentRequest,
  LoadTherapistsParams,
  LoadMyAppointmentsParams,
  LoadDashboardAppointmentsParams,
  RateAppointmentBody,
  UpdateTreatmentImagesBody
} from './spa.models';
import { SpaService } from '../../../api-client/services/spa.service';
import { SpaTreatmentsService } from '../../../api-client/services/spa-treatments.service';
import { SpaSettingsService } from '../../../api-client/services/spa-settings.service';
import { SpaTherapistsService } from '../../../api-client/services/spa-therapists.service';
import { SpaDayCapacityService } from '../../../api-client/services/spa-day-capacity.service';
import { SpaAdminAppointmentsService } from '../../../api-client/services/spa-admin-appointments.service';
import { NotificationService } from '../../../core/services/notification.service';
import * as SpaSelectors from './spa.selectors';

@Injectable()
export class SpaEffects {
  constructor(
    private actions$: Actions,
    private store: Store,
    private spaService: SpaService,
    private spaTreatmentsService: SpaTreatmentsService,
    private spaSettingsService: SpaSettingsService,
    private spaTherapistsService: SpaTherapistsService,
    private spaDayCapacityService: SpaDayCapacityService,
    private spaAdminAppointmentsService: SpaAdminAppointmentsService,
    private notificationService: NotificationService
  ) { }

  loadTreatments$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadTreatments),
    mergeMap(({ hotelId }) => this.spaService.apiHotelsHotelIdSpaTreatmentsGet({ hotelId }).pipe(
      map((data: TreatmentResponse[]) => SpaActions.loadTreatmentsSuccess({ treatments: data || [] })),
      catchError(err => of(SpaActions.loadTreatmentsFailure({ error: err.message || 'Failed to load treatments' })))
    ))
  ));

  // Unified Spa Settings
  loadSpaSettings$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadSpaSettings),
    mergeMap(({ hotelId }) => this.spaSettingsService.apiHotelsHotelIdSpaAdminSettingsGet({ hotelId }).pipe(
      map((data: any) => SpaActions.loadSpaSettingsSuccess({ 
        settings: {
          defaultMaxTherapists: data.defaultMaxTherapists,
          bookingLeadTimeHours: data.bookingLeadTimeHours,
          cancellationWindowHours: data.cancellationWindowHours
        }
      })),
      catchError(err => of(SpaActions.loadSpaSettingsFailure({ error: err.message || 'Failed to load spa settings' })))
    ))
  ));

  updateSpaSettings$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.updateSpaSettings),
    mergeMap(({ hotelId, request }) => this.spaSettingsService.apiHotelsHotelIdSpaAdminSettingsPut({ hotelId, body: request }).pipe(
      map((data: any) => {
        this.notificationService.success('SPA.SETTINGS_SAVED');
        return SpaActions.updateSpaSettingsSuccess({ 
          settings: {
            defaultMaxTherapists: data.defaultMaxTherapists,
            bookingLeadTimeHours: data.bookingLeadTimeHours,
            cancellationWindowHours: data.cancellationWindowHours
          }
        });
      }),
      catchError(err => {
        this.notificationService.error('SPA.SETTINGS_SAVE_FAILED');
        return of(SpaActions.updateSpaSettingsFailure({ error: err.message || 'Failed to update spa settings' }));
      })
    ))
  ));

  // Day capacity management
  loadDayCapacity$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadDayCapacity),
    mergeMap(({ hotelId, date }) => {
      return this.spaDayCapacityService.apiHotelsHotelIdSpaAdminDayCapacityGet({ hotelId, date }).pipe(
        map((dto) => {
          const capacity = {
            date: dto.date || date,
            maxTherapists: dto.maxTherapists ?? null,
            isClosed: dto.isClosed ?? false,
            effectiveCap: dto.effectiveCap ?? 4,
            isOverride: dto.isOverride ?? false
          };
          return SpaActions.loadDayCapacitySuccess({ capacity });
        }),
        catchError(err => of(SpaActions.loadDayCapacityFailure({ error: err.message || 'Failed to load day capacity' })))
      );
    })
  ));

  upsertDayCapacity$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.upsertDayCapacity),
    mergeMap(({ hotelId, date, maxTherapists, isClosed }) => {
      return this.spaDayCapacityService.apiHotelsHotelIdSpaAdminDayCapacityPut({
        hotelId,
        body: {
          date,
          maxTherapists: maxTherapists ?? null,
          isClosed: isClosed ?? null
        }
      }).pipe(
        map((dto) => {
          const capacity = {
            date: dto.date || date,
            maxTherapists: dto.maxTherapists ?? null,
            isClosed: dto.isClosed ?? false,
            effectiveCap: dto.effectiveCap ?? 4,
            isOverride: dto.isOverride ?? false
          };
          return SpaActions.upsertDayCapacitySuccess({ capacity });
        }),
        catchError(err => of(SpaActions.upsertDayCapacityFailure({ error: err.message || 'Failed to update day capacity' })))
      );
    })
  ));

  deleteDayCapacity$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.deleteDayCapacity),
    mergeMap(({ hotelId, date }) => {
      return this.spaDayCapacityService.apiHotelsHotelIdSpaAdminDayCapacityDelete({ hotelId, date }).pipe(
        map(() => SpaActions.deleteDayCapacitySuccess()),
        catchError(err => of(SpaActions.deleteDayCapacityFailure({ error: err.message || 'Failed to delete day capacity' })))
      );
    })
  ));

  loadTherapists$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadTherapists),
    mergeMap(({ hotelId, treatmentId }) => {
      const params: LoadTherapistsParams = { hotelId };
      if (treatmentId) params.treatmentId = treatmentId;
      return this.spaTherapistsService.apiHotelsHotelIdSpaAdminTherapistsGet(params).pipe(
        map((data: TherapistResponse[]) => SpaActions.loadTherapistsSuccess({ therapists: data || [] })),
        catchError(err => of(SpaActions.loadTherapistsFailure({ error: err.message || 'Failed to load therapists' })))
      );
    })
  ));

  loadAvailability$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadAvailability),
    mergeMap(({ hotelId, therapistId, date }) => this.spaService.apiHotelsHotelIdSpaAvailabilityGet({ hotelId, therapistId, date }).pipe(
      map((data: TimeSlotResponse[]) => SpaActions.loadAvailabilitySuccess({ slots: data || [] })),
      catchError(err => of(SpaActions.loadAvailabilityFailure({ error: err.message || 'Failed to load availability' })))
    ))
  ));

  loadInstantAvailability$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadInstantAvailability),
    mergeMap(({ hotelId, treatmentId, date, therapistId, variantId }) =>
      this.spaAdminAppointmentsService.apiHotelsHotelIdSpaAdminAppointmentsAvailabilityGet({
        hotelId,
        treatmentId,
        date,
        therapistId,
        variantId
      }).pipe(
        map((slots: TimeSlotResponse[]) => SpaActions.loadInstantAvailabilitySuccess({ slots: slots || [] })),
        catchError(err => {
          const message = err?.error?.title || err?.message || 'Failed to load instant availability';
          this.notificationService.error(message);
          return of(SpaActions.loadInstantAvailabilityFailure({ error: message }));
        })
      )
    )
  ));

  createInstantBooking$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.createInstantBooking),
    mergeMap(({ hotelId, request }) =>
      this.spaAdminAppointmentsService.apiHotelsHotelIdSpaAdminAppointmentsInstantPost({
        hotelId,
        body: request
      }).pipe(
        map((appointment: AppointmentResponse) => {
          this.notificationService.success('Instant spa booking created successfully');
          return SpaActions.createInstantBookingSuccess({ appointment });
        }),
        catchError(err => {
          const message = err?.error?.title || err?.message || 'Failed to create instant spa booking';
          this.notificationService.error(message);
          return of(SpaActions.createInstantBookingFailure({ error: message }));
        })
      )
    )
  ));

  createInstantBookingRefresh$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.createInstantBookingSuccess),
    withLatestFrom(
      this.store.select(AppSelectors.selectCurrentHotelId),
      this.store.select(SpaSelectors.selectDashboardFilters)
    ),
    mergeMap(([_, hotelId, filters]) => {
      if (!hotelId) {
        return EMPTY;
      }
      const actions = [
        SpaActions.loadDashboardAppointments({ hotelId, filters: filters || {} }),
        SpaActions.loadAvailableAppointments({ hotelId })
      ];
      return from(actions);
    })
  ));

  bookAppointment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.bookAppointment),
    mergeMap(({ hotelId, request }) => {
      // Ensure hotelId is set in the request (it should already be, but ensure it)
      const requestWithHotelId = { ...request as BookAppointmentRequest, hotelId };
      return this.spaService.apiHotelsHotelIdSpaAppointmentsPost({ hotelId, body: requestWithHotelId }).pipe(
        map((appt: AppointmentResponse) => {
          this.notificationService.success('SPA.APPOINTMENT_BOOK_SUCCESS');
          return SpaActions.bookAppointmentSuccess({ appointment: appt! });
        }),
        catchError(err => {
          this.notificationService.error('SPA.APPOINTMENT_BOOK_FAILED');
          return of(SpaActions.bookAppointmentFailure({ error: err.message || 'Failed to book appointment' }));
        })
      );
    })
  ));


  // Treatment management effects
  createTreatment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.createTreatment),
    mergeMap(({ hotelId, treatmentData }) => {
      // Ensure hotelId is set in treatmentData
      const dataWithHotelId = { ...treatmentData, hotelId };
      return this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsPost({ hotelId, body: dataWithHotelId }).pipe(
        map((treatment: TreatmentResponse) => {
          this.notificationService.success('Treatment created successfully');
          return SpaActions.createTreatmentSuccess({ treatment });
        }),
        catchError(err => {
          this.notificationService.error('Failed to create treatment');
          return of(SpaActions.createTreatmentFailure({ error: err.message || 'Failed to create treatment' }));
        })
      );
    })
  ));

  updateTreatment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.updateTreatment),
    mergeMap(({ hotelId, treatmentId, treatmentData }) => this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsIdPut({ hotelId, id: treatmentId, body: treatmentData }).pipe(
      map((treatment: TreatmentResponse) => {
        this.notificationService.success('Treatment updated successfully');
        return SpaActions.updateTreatmentSuccess({ treatment });
      }),
      catchError(err => {
        this.notificationService.error('Failed to update treatment');
        return of(SpaActions.updateTreatmentFailure({ error: err.message || 'Failed to update treatment' }));
      })
    ))
  ));

  deleteTreatment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.deleteTreatment),
    mergeMap(({ hotelId, treatmentId }) => this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsIdDelete({ hotelId, id: treatmentId }).pipe(
      map(() => {
        this.notificationService.success('Treatment deleted successfully');
        return SpaActions.deleteTreatmentSuccess({ treatmentId });
      }),
      catchError(err => {
        this.notificationService.error('Failed to delete treatment');
        return of(SpaActions.deleteTreatmentFailure({ error: err.message || 'Failed to delete treatment' }));
      })
    ))
  ));

  // Variant management effects
  createTreatmentVariant$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.createTreatmentVariant),
    mergeMap(({ hotelId, treatmentId, variantData }) => this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsTreatmentIdVariantsPost({ hotelId, treatmentId, body: variantData }).pipe(
      map((variant: any) => {
        this.notificationService.success('Variant created successfully');
        return SpaActions.createTreatmentVariantSuccess({ treatmentId, variant });
      }),
      catchError(err => {
        this.notificationService.error('Failed to create variant');
        return of(SpaActions.createTreatmentVariantFailure({ error: err.message || 'Failed to create variant' }));
      })
    ))
  ));

  updateTreatmentVariant$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.updateTreatmentVariant),
    mergeMap(({ hotelId, treatmentId, variantId, variantData }) => this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsTreatmentIdVariantsVariantIdPut({ hotelId, treatmentId, variantId, body: variantData }).pipe(
      map((variant: any) => {
        this.notificationService.success('Variant updated successfully');
        return SpaActions.updateTreatmentVariantSuccess({ treatmentId, variant });
      }),
      catchError(err => {
        this.notificationService.error('Failed to update variant');
        return of(SpaActions.updateTreatmentVariantFailure({ error: err.message || 'Failed to update variant' }));
      })
    ))
  ));

  deleteTreatmentVariant$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.deleteTreatmentVariant),
    mergeMap(({ hotelId, treatmentId, variantId }) => this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsTreatmentIdVariantsVariantIdDelete({ hotelId, treatmentId, variantId }).pipe(
      map(() => {
        this.notificationService.success('Variant deleted successfully');
        return SpaActions.deleteTreatmentVariantSuccess({ treatmentId, variantId });
      }),
      catchError(err => {
        this.notificationService.error('Failed to delete variant');
        return of(SpaActions.deleteTreatmentVariantFailure({ error: err.message || 'Failed to delete variant' }));
      })
    ))
  ));

  // My Appointments (Therapist Calendar)
  loadMyAppointments$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadMyAppointments),
    mergeMap(({ hotelId, dateFrom, dateTo }) => {
      const params: LoadMyAppointmentsParams = { hotelId };
      if (dateFrom) params.dateFrom = dateFrom;
      if (dateTo) params.dateTo = dateTo;
      return this.spaService.apiHotelsHotelIdSpaAppointmentsMyGet(params).pipe(
        map((data: AppointmentResponse[]) => SpaActions.loadMyAppointmentsSuccess({ appointments: data || [] })),
        catchError(err => of(SpaActions.loadMyAppointmentsFailure({ error: err.message || 'Failed to load my appointments' })))
      );
    })
  ));

  // Dashboard Appointments
  loadDashboardAppointments$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadDashboardAppointments),
    mergeMap(({ hotelId, filters }) => {
      const params: LoadDashboardAppointmentsParams = { hotelId };
      if (filters.dateFrom) params.DateFrom = filters.dateFrom instanceof Date ? filters.dateFrom.toISOString() : filters.dateFrom;
      if (filters.dateTo) params.DateTo = filters.dateTo instanceof Date ? filters.dateTo.toISOString() : filters.dateTo;
      if (filters.status !== undefined && filters.status !== null) params.Status = filters.status;
      if (filters.therapistId) params.TherapistId = filters.therapistId;
      if (filters.myAppointmentsOnly) params.MyAppointmentsOnly = filters.myAppointmentsOnly;
      return this.spaService.apiHotelsHotelIdSpaAppointmentsDashboardGet(params).pipe(
        map((data: AppointmentResponse[]) => SpaActions.loadDashboardAppointmentsSuccess({ appointments: data || [] })),
        catchError(err => of(SpaActions.loadDashboardAppointmentsFailure({ error: err.message || 'Failed to load dashboard appointments' })))
      );
    })
  ));

  // Available Appointments
  loadAvailableAppointments$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.loadAvailableAppointments),
    mergeMap(({ hotelId }) => this.spaService.apiHotelsHotelIdSpaAppointmentsAvailableGet({ hotelId }).pipe(
      map((data: AppointmentResponse[]) => SpaActions.loadAvailableAppointmentsSuccess({ appointments: data || [] })),
      catchError(err => of(SpaActions.loadAvailableAppointmentsFailure({ error: err.message || 'Failed to load available appointments' })))
    ))
  ));

  // Assign Appointments
  assignAppointments$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.assignAppointments),
    mergeMap(({ hotelId, appointmentIds, therapistId }) => {
      const body: { appointmentIds: string[], therapistId?: string } = { appointmentIds };
      if (therapistId) {
        body.therapistId = therapistId;
      }
      return this.spaService.apiHotelsHotelIdSpaAppointmentsAssignPost({ hotelId, body }).pipe(
        map(() => {
          this.notificationService.success('Appointments assigned successfully');
          return SpaActions.assignAppointmentsSuccess();
        }),
        catchError(err => {
          this.notificationService.error(err.message || 'Failed to assign appointments');
          return of(SpaActions.assignAppointmentsFailure({ error: err.message || 'Failed to assign appointments' }));
        })
      );
    })
  ));

  // Update Appointment
  updateAppointment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.updateAppointment),
    mergeMap(({ hotelId, appointmentId, updateData }) => this.spaService.apiHotelsHotelIdSpaAppointmentsIdPut({ hotelId, id: appointmentId, body: updateData }).pipe(
      map((appointment: AppointmentResponse) => {
        this.notificationService.success('Appointment updated successfully');
        return SpaActions.updateAppointmentSuccess({ appointment });
      }),
      catchError(err => {
        this.notificationService.error(err.message || 'Failed to update appointment');
        return of(SpaActions.updateAppointmentFailure({ error: err.message || 'Failed to update appointment' }));
      })
    ))
  ));

  // Rate Appointment
  rateAppointment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.rateAppointment),
    mergeMap(({ hotelId, appointmentId, rating, review }) => {
      const body: RateAppointmentBody = { rating };
      if (review) body.review = review;
      return this.spaService.apiHotelsHotelIdSpaAppointmentsIdRatePost({ hotelId, id: appointmentId, body }).pipe(
        map(() => {
          // The endpoint returns void, so we need to reload the appointment
          // For now, dispatch success and the component can reload if needed
          this.notificationService.success('Appointment rated successfully');
          return SpaActions.rateAppointmentSuccess({ appointment: { id: appointmentId } as AppointmentResponse });
        }),
        catchError(err => {
          this.notificationService.error(err.message || 'Failed to rate appointment');
          return of(SpaActions.rateAppointmentFailure({ error: err.message || 'Failed to rate appointment' }));
        })
      );
    })
  ));

  // Cancel Appointment (Guest)
  cancelAppointment$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.cancelAppointment),
    mergeMap(({ hotelId, appointmentId, reason }) => {
      const body = reason ? { reason } : undefined;
      return this.spaService.apiHotelsHotelIdSpaAppointmentsIdCancelPost({ hotelId, id: appointmentId, body }).pipe(
        map(() => {
          this.notificationService.success('Appointment cancelled successfully');
          return SpaActions.cancelAppointmentSuccess({ appointmentId });
        }),
        catchError(err => {
          this.notificationService.error(err.message || 'Failed to cancel appointment');
          return of(SpaActions.cancelAppointmentFailure({ error: err.message || 'Failed to cancel appointment' }));
        })
      );
    })
  ));


  // Update Treatment Images
  updateTreatmentImages$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.updateTreatmentImages),
    mergeMap(({ hotelId, treatmentId, primaryImageAssetId, imageAssetIds }) => {
      const body: UpdateTreatmentImagesBody = { imageAssetIds };
      if (primaryImageAssetId) body.primaryImageAssetId = primaryImageAssetId;
      return this.spaTreatmentsService.apiHotelsHotelIdSpaAdminTreatmentsIdImagesPut({ hotelId, id: treatmentId, body }).pipe(
        map((treatment: TreatmentResponse) => {
          this.notificationService.success('Treatment images updated successfully');
          return SpaActions.updateTreatmentImagesSuccess({ treatment });
        }),
        catchError(err => {
          this.notificationService.error(err.message || 'Failed to update treatment images');
          return of(SpaActions.updateTreatmentImagesFailure({ error: err.message || 'Failed to update treatment images' }));
        })
      );
    })
  ));

  // Therapist management effects
  createTherapist$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.createTherapist),
    mergeMap(({ hotelId, therapistData }) => {
      const dataWithHotelId = { ...therapistData, hotelId };
      return this.spaTherapistsService.apiHotelsHotelIdSpaAdminTherapistsPost({ hotelId, body: dataWithHotelId }).pipe(
        map((therapist: TherapistResponse) => {
          this.notificationService.success('Therapist created successfully');
          return SpaActions.createTherapistSuccess({ therapist });
        }),
        catchError(err => {
          this.notificationService.error('Failed to create therapist');
          return of(SpaActions.createTherapistFailure({ error: err.message || 'Failed to create therapist' }));
        })
      );
    })
  ));

  updateTherapist$ = createEffect(() => this.actions$.pipe(
    ofType(SpaActions.updateTherapist),
    mergeMap(({ hotelId, therapistId, therapistData }) =>
      this.spaTherapistsService.apiHotelsHotelIdSpaAdminTherapistsIdPut({ hotelId, id: therapistId, body: therapistData }).pipe(
        map((therapist: TherapistResponse) => {
          this.notificationService.success('Therapist updated successfully');
          return SpaActions.updateTherapistSuccess({ therapist });
        }),
        catchError(err => {
          this.notificationService.error('Failed to update therapist');
          return of(SpaActions.updateTherapistFailure({ error: err.message || 'Failed to update therapist' }));
        })
      )
    )
  ));
}
