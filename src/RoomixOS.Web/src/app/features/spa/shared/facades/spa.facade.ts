import { Injectable } from '@angular/core';
import { Store } from '@ngrx/store';
import * as SpaSelectors from '../../store/spa.selectors';
import * as SpaActions from '../../store/spa.actions';
import { BookAppointmentRequest, InstantBookAppointmentBody } from '../../store/spa.models';

@Injectable({ providedIn: 'root' })
export class SpaFacade {
  treatments$ = this.store.select(SpaSelectors.selectTreatments);
  therapists$ = this.store.select(SpaSelectors.selectTherapists);
  availability$ = this.store.select(SpaSelectors.selectAvailability);
  instantAvailability$ = this.store.select(SpaSelectors.selectInstantAvailability);
  instantAvailabilityLoading$ = this.store.select(SpaSelectors.selectInstantAvailabilityLoading);
  instantAvailabilityError$ = this.store.select(SpaSelectors.selectInstantAvailabilityError);
  appointments$ = this.store.select(SpaSelectors.selectAppointments);
  myAppointments$ = this.store.select(SpaSelectors.selectMyAppointments);
  dashboardAppointments$ = this.store.select(SpaSelectors.selectDashboardAppointments);
  availableAppointments$ = this.store.select(SpaSelectors.selectAvailableAppointments);
  spaSettings$ = this.store.select(SpaSelectors.selectSpaSettings);
  selectedDayCapacity$ = this.store.select(SpaSelectors.selectSelectedDayCapacity);
  loading$ = this.store.select(SpaSelectors.selectLoading);
  instantBookingSaving$ = this.store.select(SpaSelectors.selectInstantBookingSaving);
  instantBookingError$ = this.store.select(SpaSelectors.selectInstantBookingError);
  instantBookingSuccess$ = this.store.select(SpaSelectors.selectInstantBookingSuccess);
  error$ = this.store.select(SpaSelectors.selectError);

  constructor(private store: Store) { }

  loadTreatments(hotelId: string) { this.store.dispatch(SpaActions.loadTreatments({ hotelId })); }
  loadTherapists(hotelId: string, treatmentId?: string) { this.store.dispatch(SpaActions.loadTherapists({ hotelId, treatmentId })); }
  loadAvailability(hotelId: string, therapistId: string, date: string) { this.store.dispatch(SpaActions.loadAvailability({ hotelId, therapistId, date })); }
  bookAppointment(hotelId: string, request: BookAppointmentRequest) { this.store.dispatch(SpaActions.bookAppointment({ hotelId, request })); }
  loadInstantAvailability(params: { hotelId: string; treatmentId: string; date: string; therapistId?: string; variantId?: string }) {
    this.store.dispatch(SpaActions.loadInstantAvailability(params));
  }
  createInstantBooking(hotelId: string, request: InstantBookAppointmentBody) {
    this.store.dispatch(SpaActions.createInstantBooking({ hotelId, request }));
  }
  resetInstantBookingState() {
    this.store.dispatch(SpaActions.resetInstantBookingState());
  }

  // Treatment management methods
  createTreatment(hotelId: string, treatmentData: any) {
    this.store.dispatch(SpaActions.createTreatment({ hotelId, treatmentData }));
  }

  updateTreatment(hotelId: string, treatmentId: string, treatmentData: any) {
    this.store.dispatch(SpaActions.updateTreatment({ hotelId, treatmentId, treatmentData }));
  }

  deleteTreatment(hotelId: string, treatmentId: string) {
    this.store.dispatch(SpaActions.deleteTreatment({ hotelId, treatmentId }));
  }

  // Variant management methods
  createTreatmentVariant(hotelId: string, treatmentId: string, variantData: any) {
    this.store.dispatch(SpaActions.createTreatmentVariant({ hotelId, treatmentId, variantData }));
  }

  updateTreatmentVariant(hotelId: string, treatmentId: string, variantId: string, variantData: any) {
    this.store.dispatch(SpaActions.updateTreatmentVariant({ hotelId, treatmentId, variantId, variantData }));
  }

  deleteTreatmentVariant(hotelId: string, treatmentId: string, variantId: string) {
    this.store.dispatch(SpaActions.deleteTreatmentVariant({ hotelId, treatmentId, variantId }));
  }

  // Therapist Calendar & Dashboard
  loadMyAppointments(hotelId: string, dateFrom?: string, dateTo?: string) {
    this.store.dispatch(SpaActions.loadMyAppointments({ hotelId, dateFrom, dateTo }));
  }

  loadDashboardAppointments(hotelId: string, filters: any) {
    this.store.dispatch(SpaActions.loadDashboardAppointments({ hotelId, filters }));
  }

  loadAvailableAppointments(hotelId: string) {
    this.store.dispatch(SpaActions.loadAvailableAppointments({ hotelId }));
  }

  assignAppointments(hotelId: string, appointmentIds: string[], therapistId?: string) {
    this.store.dispatch(SpaActions.assignAppointments({ hotelId, appointmentIds, therapistId }));
  }

  // Appointment Management
  updateAppointment(hotelId: string, appointmentId: string, updateData: any) {
    this.store.dispatch(SpaActions.updateAppointment({ hotelId, appointmentId, updateData }));
  }

  rateAppointment(hotelId: string, appointmentId: string, rating: number, review?: string) {
    this.store.dispatch(SpaActions.rateAppointment({ hotelId, appointmentId, rating, review }));
  }

  cancelAppointment(hotelId: string, appointmentId: string, reason?: string) {
    this.store.dispatch(SpaActions.cancelAppointment({ hotelId, appointmentId, reason }));
  }

  // Treatment Images
  updateTreatmentImages(hotelId: string, treatmentId: string, primaryImageAssetId?: string, imageAssetIds: string[] = []) {
    this.store.dispatch(SpaActions.updateTreatmentImages({ hotelId, treatmentId, primaryImageAssetId, imageAssetIds }));
  }

  // Therapist management methods
  createTherapist(hotelId: string, therapistData: any) {
    this.store.dispatch(SpaActions.createTherapist({ hotelId, therapistData }));
  }

  updateTherapist(hotelId: string, therapistId: string, therapistData: any) {
    this.store.dispatch(SpaActions.updateTherapist({ hotelId, therapistId, therapistData }));
  }

  // Unified Spa Settings
  loadSpaSettings(hotelId: string) {
    this.store.dispatch(SpaActions.loadSpaSettings({ hotelId }));
  }

  updateSpaSettings(hotelId: string, request: SpaActions.UpdateSpaSettingsRequest) {
    this.store.dispatch(SpaActions.updateSpaSettings({ hotelId, request }));
  }

  // Day capacity management
  loadDayCapacity(hotelId: string, date: string) {
    this.store.dispatch(SpaActions.loadDayCapacity({ hotelId, date }));
  }

  upsertDayCapacity(hotelId: string, date: string, maxTherapists?: number, isClosed?: boolean) {
    this.store.dispatch(SpaActions.upsertDayCapacity({ hotelId, date, maxTherapists, isClosed }));
  }

  deleteDayCapacity(hotelId: string, date: string) {
    this.store.dispatch(SpaActions.deleteDayCapacity({ hotelId, date }));
  }
}
