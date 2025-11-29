import { createAction, props } from '@ngrx/store';
import {
    TreatmentResponse,
    TherapistResponse,
    TimeSlotResponse,
    AppointmentResponse,
    BookAppointmentRequest,
    InstantBookAppointmentRequest,
    CreateTreatmentRequest,
    UpdateTreatmentRequest,
    CreateTreatmentVariantRequest,
    UpdateTreatmentVariantRequest,
    CreateTherapistRequest,
    UpdateTherapistRequest,
    UpdateAppointmentRequest,
    TreatmentVariantResponse,
    DashboardFilters
} from './spa.models';

export const loadTreatments = createAction('[Spa] Load Treatments', props<{ hotelId: string }>());
export const loadTreatmentsSuccess = createAction('[Spa] Load Treatments Success', props<{ treatments: TreatmentResponse[] }>());
export const loadTreatmentsFailure = createAction('[Spa] Load Treatments Failure', props<{ error: string }>());

export const loadTherapists = createAction('[Spa] Load Therapists', props<{ hotelId: string, treatmentId?: string }>());
export const loadTherapistsSuccess = createAction('[Spa] Load Therapists Success', props<{ therapists: TherapistResponse[] }>());
export const loadTherapistsFailure = createAction('[Spa] Load Therapists Failure', props<{ error: string }>());

export const loadAvailability = createAction('[Spa] Load Availability', props<{ hotelId: string, therapistId: string, date: string }>());
export const loadAvailabilitySuccess = createAction('[Spa] Load Availability Success', props<{ slots: TimeSlotResponse[] }>());
export const loadAvailabilityFailure = createAction('[Spa] Load Availability Failure', props<{ error: string }>());

export const bookAppointment = createAction('[Spa] Book Appointment', props<{ hotelId: string, request: BookAppointmentRequest }>());
export const bookAppointmentSuccess = createAction('[Spa] Book Appointment Success', props<{ appointment: AppointmentResponse }>());
export const bookAppointmentFailure = createAction('[Spa] Book Appointment Failure', props<{ error: string }>());

// Instant Booking (Admin)
export const loadInstantAvailability = createAction(
  '[Spa] Load Instant Availability',
  props<{ hotelId: string; treatmentId: string; date: string; therapistId?: string; variantId?: string }>()
);
export const loadInstantAvailabilitySuccess = createAction(
  '[Spa] Load Instant Availability Success',
  props<{ slots: TimeSlotResponse[] }>()
);
export const loadInstantAvailabilityFailure = createAction(
  '[Spa] Load Instant Availability Failure',
  props<{ error: string }>()
);

export const createInstantBooking = createAction(
  '[Spa] Create Instant Booking',
  props<{ hotelId: string; request: InstantBookAppointmentRequest }>()
);
export const createInstantBookingSuccess = createAction(
  '[Spa] Create Instant Booking Success',
  props<{ appointment: AppointmentResponse }>()
);
export const createInstantBookingFailure = createAction(
  '[Spa] Create Instant Booking Failure',
  props<{ error: string }>()
);
export const resetInstantBookingState = createAction('[Spa] Reset Instant Booking State');

// Treatment management actions
export const createTreatment = createAction('[Spa] Create Treatment', props<{ hotelId: string, treatmentData: CreateTreatmentRequest }>());
export const createTreatmentSuccess = createAction('[Spa] Create Treatment Success', props<{ treatment: TreatmentResponse }>());
export const createTreatmentFailure = createAction('[Spa] Create Treatment Failure', props<{ error: string }>());

export const updateTreatment = createAction('[Spa] Update Treatment', props<{ hotelId: string, treatmentId: string, treatmentData: UpdateTreatmentRequest }>());
export const updateTreatmentSuccess = createAction('[Spa] Update Treatment Success', props<{ treatment: TreatmentResponse }>());
export const updateTreatmentFailure = createAction('[Spa] Update Treatment Failure', props<{ error: string }>());

export const deleteTreatment = createAction('[Spa] Delete Treatment', props<{ hotelId: string, treatmentId: string }>());
export const deleteTreatmentSuccess = createAction('[Spa] Delete Treatment Success', props<{ treatmentId: string }>());
export const deleteTreatmentFailure = createAction('[Spa] Delete Treatment Failure', props<{ error: string }>());

// Variant management actions
export const createTreatmentVariant = createAction('[Spa] Create Treatment Variant', props<{ hotelId: string, treatmentId: string, variantData: CreateTreatmentVariantRequest }>());
export const createTreatmentVariantSuccess = createAction('[Spa] Create Treatment Variant Success', props<{ treatmentId: string, variant: TreatmentVariantResponse }>());
export const createTreatmentVariantFailure = createAction('[Spa] Create Treatment Variant Failure', props<{ error: string }>());

export const updateTreatmentVariant = createAction('[Spa] Update Treatment Variant', props<{ hotelId: string, treatmentId: string, variantId: string, variantData: UpdateTreatmentVariantRequest }>());
export const updateTreatmentVariantSuccess = createAction('[Spa] Update Treatment Variant Success', props<{ treatmentId: string, variant: TreatmentVariantResponse }>());
export const updateTreatmentVariantFailure = createAction('[Spa] Update Treatment Variant Failure', props<{ error: string }>());

export const deleteTreatmentVariant = createAction('[Spa] Delete Treatment Variant', props<{ hotelId: string, treatmentId: string, variantId: string }>());
export const deleteTreatmentVariantSuccess = createAction('[Spa] Delete Treatment Variant Success', props<{ treatmentId: string, variantId: string }>());
export const deleteTreatmentVariantFailure = createAction('[Spa] Delete Treatment Variant Failure', props<{ error: string }>());

// Therapist Calendar & Dashboard
export const loadMyAppointments = createAction('[Spa] Load My Appointments', props<{ hotelId: string, dateFrom?: string, dateTo?: string }>());
export const loadMyAppointmentsSuccess = createAction('[Spa] Load My Appointments Success', props<{ appointments: AppointmentResponse[] }>());
export const loadMyAppointmentsFailure = createAction('[Spa] Load My Appointments Failure', props<{ error: string }>());

export const loadDashboardAppointments = createAction('[Spa] Load Dashboard Appointments', props<{ hotelId: string, filters: DashboardFilters }>());
export const loadDashboardAppointmentsSuccess = createAction('[Spa] Load Dashboard Appointments Success', props<{ appointments: AppointmentResponse[] }>());
export const loadDashboardAppointmentsFailure = createAction('[Spa] Load Dashboard Appointments Failure', props<{ error: string }>());

export const loadAvailableAppointments = createAction('[Spa] Load Available Appointments', props<{ hotelId: string }>());
export const loadAvailableAppointmentsSuccess = createAction('[Spa] Load Available Appointments Success', props<{ appointments: AppointmentResponse[] }>());
export const loadAvailableAppointmentsFailure = createAction('[Spa] Load Available Appointments Failure', props<{ error: string }>());

export const assignAppointments = createAction('[Spa] Assign Appointments', props<{ hotelId: string, appointmentIds: string[], therapistId?: string }>());
export const assignAppointmentsSuccess = createAction('[Spa] Assign Appointments Success');
export const assignAppointmentsFailure = createAction('[Spa] Assign Appointments Failure', props<{ error: string }>());

// Appointment Management
export const updateAppointment = createAction('[Spa] Update Appointment', props<{ hotelId: string, appointmentId: string, updateData: UpdateAppointmentRequest }>());
export const updateAppointmentSuccess = createAction('[Spa] Update Appointment Success', props<{ appointment: AppointmentResponse }>());
export const updateAppointmentFailure = createAction('[Spa] Update Appointment Failure', props<{ error: string }>());

export const rateAppointment = createAction('[Spa] Rate Appointment', props<{ hotelId: string, appointmentId: string, rating: number, review?: string }>());
export const rateAppointmentSuccess = createAction('[Spa] Rate Appointment Success', props<{ appointment: AppointmentResponse }>());
export const rateAppointmentFailure = createAction('[Spa] Rate Appointment Failure', props<{ error: string }>());

export const cancelAppointment = createAction('[Spa] Cancel Appointment', props<{ hotelId: string, appointmentId: string, reason?: string }>());
export const cancelAppointmentSuccess = createAction('[Spa] Cancel Appointment Success', props<{ appointmentId: string }>());
export const cancelAppointmentFailure = createAction('[Spa] Cancel Appointment Failure', props<{ error: string }>());

// Treatment Images
export const updateTreatmentImages = createAction('[Spa] Update Treatment Images', props<{ hotelId: string, treatmentId: string, primaryImageAssetId?: string, imageAssetIds: string[] }>());
export const updateTreatmentImagesSuccess = createAction('[Spa] Update Treatment Images Success', props<{ treatment: TreatmentResponse }>());
export const updateTreatmentImagesFailure = createAction('[Spa] Update Treatment Images Failure', props<{ error: string }>());

// Unified Spa Settings
export interface SpaSettings {
  defaultMaxTherapists: number;
  bookingLeadTimeHours: number;
  cancellationWindowHours: number;
}

export interface UpdateSpaSettingsRequest {
  defaultMaxTherapists?: number;
  bookingLeadTimeHours?: number;
  cancellationWindowHours?: number;
}

export const loadSpaSettings = createAction('[Spa] Load Spa Settings', props<{ hotelId: string }>());
export const loadSpaSettingsSuccess = createAction('[Spa] Load Spa Settings Success', props<{ settings: SpaSettings }>());
export const loadSpaSettingsFailure = createAction('[Spa] Load Spa Settings Failure', props<{ error: string }>());

export const updateSpaSettings = createAction('[Spa] Update Spa Settings', props<{ hotelId: string, request: UpdateSpaSettingsRequest }>());
export const updateSpaSettingsSuccess = createAction('[Spa] Update Spa Settings Success', props<{ settings: SpaSettings }>());
export const updateSpaSettingsFailure = createAction('[Spa] Update Spa Settings Failure', props<{ error: string }>());

// Day capacity management
export const loadDayCapacity = createAction('[Spa] Load Day Capacity', props<{ hotelId: string, date: string }>());
export const loadDayCapacitySuccess = createAction('[Spa] Load Day Capacity Success', props<{ capacity: { date: string, maxTherapists: number | null, isClosed: boolean, effectiveCap: number, isOverride: boolean } }>());
export const loadDayCapacityFailure = createAction('[Spa] Load Day Capacity Failure', props<{ error: string }>());

export const upsertDayCapacity = createAction('[Spa] Upsert Day Capacity', props<{ hotelId: string, date: string, maxTherapists?: number, isClosed?: boolean }>());
export const upsertDayCapacitySuccess = createAction('[Spa] Upsert Day Capacity Success', props<{ capacity: { date: string, maxTherapists: number | null, isClosed: boolean, effectiveCap: number, isOverride: boolean } }>());
export const upsertDayCapacityFailure = createAction('[Spa] Upsert Day Capacity Failure', props<{ error: string }>());

export const deleteDayCapacity = createAction('[Spa] Delete Day Capacity', props<{ hotelId: string, date: string }>());
export const deleteDayCapacitySuccess = createAction('[Spa] Delete Day Capacity Success');
export const deleteDayCapacityFailure = createAction('[Spa] Delete Day Capacity Failure', props<{ error: string }>());

// Therapist management actions
export const createTherapist = createAction('[Spa] Create Therapist', props<{ hotelId: string, therapistData: CreateTherapistRequest }>());
export const createTherapistSuccess = createAction('[Spa] Create Therapist Success', props<{ therapist: TherapistResponse }>());
export const createTherapistFailure = createAction('[Spa] Create Therapist Failure', props<{ error: string }>());

export const updateTherapist = createAction('[Spa] Update Therapist', props<{ hotelId: string, therapistId: string, therapistData: UpdateTherapistRequest }>());
export const updateTherapistSuccess = createAction('[Spa] Update Therapist Success', props<{ therapist: TherapistResponse }>());
export const updateTherapistFailure = createAction('[Spa] Update Therapist Failure', props<{ error: string }>());
