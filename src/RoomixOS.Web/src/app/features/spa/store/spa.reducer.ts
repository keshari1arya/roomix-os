import { createReducer, on } from '@ngrx/store';
import * as SpaActions from './spa.actions';
import { TreatmentResponse, TherapistResponse, TimeSlotResponse, AppointmentResponse } from './spa.models';

export interface SpaState {
  treatments: TreatmentResponse[];
  therapists: TherapistResponse[];
  availability: TimeSlotResponse[];
  instantAvailability: TimeSlotResponse[];
  appointments: AppointmentResponse[];
  myAppointments: AppointmentResponse[];
  dashboardAppointments: AppointmentResponse[];
  availableAppointments: AppointmentResponse[];
  spaSettings?: { defaultMaxTherapists: number; bookingLeadTimeHours: number; cancellationWindowHours: number };
  selectedDayCapacity?: { date: string, maxTherapists: number | null, isClosed: boolean, effectiveCap: number, isOverride: boolean };
  dashboardFilters: any;
  loading: boolean;
  instantAvailabilityLoading: boolean;
  instantAvailabilityError?: string;
  instantBookingSaving: boolean;
  instantBookingError?: string;
  instantBookingSuccess?: AppointmentResponse | null;
  error?: string;
  lastUpdated?: string | null;
}

export const initialState: SpaState = {
  treatments: [],
  therapists: [],
  availability: [],
  instantAvailability: [],
  appointments: [],
  myAppointments: [],
  dashboardAppointments: [],
  availableAppointments: [],
  dashboardFilters: {},
  loading: false,
  instantAvailabilityLoading: false,
  instantBookingSaving: false,
  instantBookingSuccess: null,
  lastUpdated: null,
};

export const spaReducer = createReducer(
  initialState,
  on(SpaActions.loadTreatments, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadTreatmentsSuccess, (state, { treatments }) => ({ ...state, loading: false, treatments, lastUpdated: new Date().toISOString() })),
  on(SpaActions.loadTreatmentsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(SpaActions.loadTherapists, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadTherapistsSuccess, (state, { therapists }) => ({ ...state, loading: false, therapists, lastUpdated: new Date().toISOString() })),
  on(SpaActions.loadTherapistsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(SpaActions.loadAvailability, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadAvailabilitySuccess, (state, { slots }) => ({ ...state, loading: false, availability: slots, lastUpdated: new Date().toISOString() })),
  on(SpaActions.loadAvailabilityFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(SpaActions.loadInstantAvailability, (state) => ({
    ...state,
    instantAvailabilityLoading: true,
    instantAvailabilityError: undefined,
  })),
  on(SpaActions.loadInstantAvailabilitySuccess, (state, { slots }) => ({
    ...state,
    instantAvailabilityLoading: false,
    instantAvailability: slots,
  })),
  on(SpaActions.loadInstantAvailabilityFailure, (state, { error }) => ({
    ...state,
    instantAvailabilityLoading: false,
    instantAvailabilityError: error,
  })),

  on(SpaActions.createInstantBooking, (state) => ({
    ...state,
    instantBookingSaving: true,
    instantBookingError: undefined,
  })),
  on(SpaActions.createInstantBookingSuccess, (state, { appointment }) => ({
    ...state,
    instantBookingSaving: false,
    instantBookingSuccess: appointment,
    lastUpdated: new Date().toISOString(),
  })),
  on(SpaActions.createInstantBookingFailure, (state, { error }) => ({
    ...state,
    instantBookingSaving: false,
    instantBookingError: error,
  })),
  on(SpaActions.resetInstantBookingState, (state) => ({
    ...state,
    instantAvailability: [],
    instantAvailabilityLoading: false,
    instantAvailabilityError: undefined,
    instantBookingSaving: false,
    instantBookingError: undefined,
    instantBookingSuccess: null,
  })),

  // My Appointments (Therapist Calendar)
  on(SpaActions.loadMyAppointments, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadMyAppointmentsSuccess, (state, { appointments }) => ({ ...state, loading: false, myAppointments: appointments, lastUpdated: new Date().toISOString() })),
  on(SpaActions.loadMyAppointmentsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Dashboard Appointments
  on(SpaActions.loadDashboardAppointments, (state, { filters }) => ({ ...state, loading: true, error: undefined, dashboardFilters: filters })),
  on(SpaActions.loadDashboardAppointmentsSuccess, (state, { appointments }) => ({ ...state, loading: false, dashboardAppointments: appointments, lastUpdated: new Date().toISOString() })),
  on(SpaActions.loadDashboardAppointmentsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Available Appointments
  on(SpaActions.loadAvailableAppointments, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadAvailableAppointmentsSuccess, (state, { appointments }) => ({ ...state, loading: false, availableAppointments: appointments, lastUpdated: new Date().toISOString() })),
  on(SpaActions.loadAvailableAppointmentsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Assign Appointments
  on(SpaActions.assignAppointments, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.assignAppointmentsSuccess, (state) => ({ ...state, loading: false, lastUpdated: new Date().toISOString() })),
  on(SpaActions.assignAppointmentsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Update Appointment
  on(SpaActions.updateAppointment, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.updateAppointmentSuccess, (state, { appointment }) => ({
    ...state,
    loading: false,
    appointments: state.appointments.map(a => a.id === appointment.id ? appointment : a),
    myAppointments: state.myAppointments.map(a => a.id === appointment.id ? appointment : a),
    dashboardAppointments: state.dashboardAppointments.map(a => a.id === appointment.id ? appointment : a),
    lastUpdated: new Date().toISOString()
  })),
  on(SpaActions.updateAppointmentFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Rate Appointment
  on(SpaActions.rateAppointment, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.rateAppointmentSuccess, (state, { appointment }) => ({
    ...state,
    loading: false,
    appointments: state.appointments.map(a => a.id === appointment.id ? appointment : a),
    myAppointments: state.myAppointments.map(a => a.id === appointment.id ? appointment : a),
    dashboardAppointments: state.dashboardAppointments.map(a => a.id === appointment.id ? appointment : a),
    lastUpdated: new Date().toISOString()
  })),
  on(SpaActions.rateAppointmentFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Cancel Appointment (Guest)
  on(SpaActions.cancelAppointment, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.cancelAppointmentSuccess, (state, { appointmentId }) => ({
    ...state,
    loading: false,
    appointments: state.appointments.filter(a => a.id !== appointmentId),
    myAppointments: state.myAppointments.filter(a => a.id !== appointmentId),
    dashboardAppointments: state.dashboardAppointments.filter(a => a.id !== appointmentId),
    lastUpdated: new Date().toISOString()
  })),
  on(SpaActions.cancelAppointmentFailure, (state, { error }) => ({ ...state, loading: false, error })),


  // Update Treatment Images
  on(SpaActions.updateTreatmentImages, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.updateTreatmentImagesSuccess, (state, { treatment }) => ({
    ...state,
    loading: false,
    treatments: state.treatments.map(t => t.id === treatment.id ? treatment : t),
    lastUpdated: new Date().toISOString()
  })),
  on(SpaActions.updateTreatmentImagesFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Day capacity
  on(SpaActions.loadDayCapacity, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadDayCapacitySuccess, (state, { capacity }) => ({
    ...state,
    loading: false,
    selectedDayCapacity: capacity
  })),
  on(SpaActions.loadDayCapacityFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(SpaActions.upsertDayCapacity, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.upsertDayCapacitySuccess, (state, { capacity }) => ({
    ...state,
    loading: false,
    selectedDayCapacity: capacity,
    lastUpdated: new Date().toISOString()
  })),
  on(SpaActions.upsertDayCapacityFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(SpaActions.deleteDayCapacity, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.deleteDayCapacitySuccess, (state) => ({
    ...state,
    loading: false,
    selectedDayCapacity: undefined,
    lastUpdated: new Date().toISOString()
  })),
  on(SpaActions.deleteDayCapacityFailure, (state, { error }) => ({ ...state, loading: false, error })),

  // Unified Spa Settings
  on(SpaActions.loadSpaSettings, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.loadSpaSettingsSuccess, (state, { settings }) => ({ 
    ...state, 
    loading: false, 
    spaSettings: settings
  })),
  on(SpaActions.loadSpaSettingsFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(SpaActions.updateSpaSettings, (state) => ({ ...state, loading: true, error: undefined })),
  on(SpaActions.updateSpaSettingsSuccess, (state, { settings }) => ({ 
    ...state, 
    loading: false, 
    spaSettings: settings
  })),
  on(SpaActions.updateSpaSettingsFailure, (state, { error }) => ({ ...state, loading: false, error })),
);