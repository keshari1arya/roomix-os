import { createReducer, on } from '@ngrx/store';
import * as GuestSpaActions from './guest-spa.actions';
import { TreatmentResponse, TimeSlotResponse, AppointmentResponse } from 'src/app/api-client/models';

export interface GuestSpaState {
    treatments: TreatmentResponse[];
    availability: TimeSlotResponse[];
    lastAppointment?: AppointmentResponse | null;
    loading: boolean;
    error?: string | null;
    myAppointments: AppointmentResponse[];
    stayCheckInDate?: string | null;
    stayCheckOutDate?: string | null;
}

export const initialState: GuestSpaState = {
    treatments: [],
    availability: [],
    lastAppointment: null,
    loading: false,
    error: null,
    myAppointments: [],
    stayCheckInDate: null,
    stayCheckOutDate: null,
};

export const guestSpaReducer = createReducer(
    initialState,
    on(GuestSpaActions.loadTreatments, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.loadTreatmentsSuccess, (s, { treatments }) => ({ ...s, loading: false, treatments })),
    on(GuestSpaActions.loadTreatmentsFailure, (s, { error }) => ({ ...s, loading: false, error })),

    on(GuestSpaActions.loadAvailability, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.loadAvailabilitySuccess, (s, { slots }) => ({ ...s, loading: false, availability: slots })),
    on(GuestSpaActions.loadAvailabilityFailure, (s, { error }) => ({ ...s, loading: false, error })),

    on(GuestSpaActions.bookAppointment, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.bookAppointmentSuccess, (s, { appointment }) => ({ ...s, loading: false, lastAppointment: appointment })),
    on(GuestSpaActions.bookAppointmentFailure, (s, { error }) => ({ ...s, loading: false, error })),

    // History
    on(GuestSpaActions.loadMyAppointments, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.loadMyAppointmentsSuccess, (s, { appointments }) => ({ ...s, loading: false, myAppointments: appointments })),
    on(GuestSpaActions.loadMyAppointmentsFailure, (s, { error }) => ({ ...s, loading: false, error })),

    // Cancel
    on(GuestSpaActions.cancelAppointment, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.cancelAppointmentSuccess, (s, { appointmentId }) => ({ 
        ...s, 
        loading: false, 
        myAppointments: s.myAppointments.filter(a => a.id !== appointmentId) 
    })),
    on(GuestSpaActions.cancelAppointmentFailure, (s, { error }) => ({ ...s, loading: false, error })),

    // Rating
    on(GuestSpaActions.rateAppointment, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.rateAppointmentSuccess, (s, { appointmentId }) => ({ 
        ...s, 
        loading: false,
        // Trigger reload of appointments to get updated rating
        myAppointments: s.myAppointments.map(a => a.id === appointmentId ? { ...a } : a)
    })),
    on(GuestSpaActions.rateAppointmentFailure, (s, { error }) => ({ ...s, loading: false, error })),

    // Stay window
    on(GuestSpaActions.loadStayWindow, (s) => ({ ...s, loading: true, error: null })),
    on(GuestSpaActions.loadStayWindowSuccess, (s, { checkInDate, checkOutDate }) => ({ ...s, loading: false, stayCheckInDate: checkInDate, stayCheckOutDate: checkOutDate })),
    on(GuestSpaActions.loadStayWindowFailure, (s, { error }) => ({ ...s, loading: false, error }))
);


