import { createFeatureSelector, createSelector } from '@ngrx/store';
import { GuestSpaState } from './guest-spa.reducer';

export const selectGuestSpaState = createFeatureSelector<GuestSpaState>('guestSpa');

export const selectGuestSpaTreatments = createSelector(selectGuestSpaState, s => s.treatments);
export const selectGuestSpaAvailability = createSelector(selectGuestSpaState, s => s.availability);
export const selectGuestSpaLoading = createSelector(selectGuestSpaState, s => s.loading);
export const selectGuestSpaError = createSelector(selectGuestSpaState, s => s.error);
export const selectGuestSpaMyAppointments = createSelector(selectGuestSpaState, s => s.myAppointments);
export const selectGuestSpaStayWindow = createSelector(selectGuestSpaState, s => ({ checkInDate: s.stayCheckInDate, checkOutDate: s.stayCheckOutDate }));


