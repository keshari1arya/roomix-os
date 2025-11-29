import { createFeatureSelector, createSelector } from '@ngrx/store';
import { SpaState } from './spa.reducer';

export const selectSpaState = createFeatureSelector<SpaState>('spa');

export const selectTreatments = createSelector(selectSpaState, s => s.treatments);
export const selectTherapists = createSelector(selectSpaState, s => s.therapists);
export const selectAvailability = createSelector(selectSpaState, s => s.availability);
export const selectAppointments = createSelector(selectSpaState, s => s.appointments);
export const selectMyAppointments = createSelector(selectSpaState, s => s.myAppointments);
export const selectDashboardAppointments = createSelector(selectSpaState, s => s.dashboardAppointments);
export const selectAvailableAppointments = createSelector(selectSpaState, s => s.availableAppointments);
export const selectSpaSettings = createSelector(selectSpaState, s => s.spaSettings);
export const selectSelectedDayCapacity = createSelector(selectSpaState, s => s.selectedDayCapacity);
export const selectDashboardFilters = createSelector(selectSpaState, s => s.dashboardFilters);
export const selectLoading = createSelector(selectSpaState, s => s.loading);
export const selectError = createSelector(selectSpaState, s => s.error);
export const selectLastUpdated = createSelector(selectSpaState, s => s.lastUpdated);
export const selectInstantAvailability = createSelector(selectSpaState, s => s.instantAvailability);
export const selectInstantAvailabilityLoading = createSelector(selectSpaState, s => s.instantAvailabilityLoading);
export const selectInstantAvailabilityError = createSelector(selectSpaState, s => s.instantAvailabilityError);
export const selectInstantBookingSaving = createSelector(selectSpaState, s => s.instantBookingSaving);
export const selectInstantBookingError = createSelector(selectSpaState, s => s.instantBookingError);
export const selectInstantBookingSuccess = createSelector(selectSpaState, s => s.instantBookingSuccess);
