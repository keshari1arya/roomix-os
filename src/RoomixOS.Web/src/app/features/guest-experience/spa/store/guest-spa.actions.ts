import { createAction, props } from '@ngrx/store';
import { TreatmentResponse, TimeSlotResponse, AppointmentResponse, BookAppointmentRequest } from 'src/app/api-client/models';

export const loadTreatments = createAction('[GuestSpa] Load Treatments', props<{ hotelId: string }>());
export const loadTreatmentsSuccess = createAction('[GuestSpa] Load Treatments Success', props<{ treatments: TreatmentResponse[] }>());
export const loadTreatmentsFailure = createAction('[GuestSpa] Load Treatments Failure', props<{ error: string }>());

export const loadAvailability = createAction('[GuestSpa] Load Availability', props<{ hotelId: string, date: string, treatmentId?: string, variantId?: string }>());
export const loadAvailabilitySuccess = createAction('[GuestSpa] Load Availability Success', props<{ slots: TimeSlotResponse[] }>());
export const loadAvailabilityFailure = createAction('[GuestSpa] Load Availability Failure', props<{ error: string }>());

export const bookAppointment = createAction('[GuestSpa] Book Appointment', props<{ hotelId: string, request: BookAppointmentRequest }>());
export const bookAppointmentSuccess = createAction('[GuestSpa] Book Appointment Success', props<{ appointment: AppointmentResponse }>());
export const bookAppointmentFailure = createAction('[GuestSpa] Book Appointment Failure', props<{ error: string }>());

// Appointment history
export const loadMyAppointments = createAction('[GuestSpa] Load My Appointments', props<{ hotelId: string }>());
export const loadMyAppointmentsSuccess = createAction('[GuestSpa] Load My Appointments Success', props<{ appointments: AppointmentResponse[] }>());
export const loadMyAppointmentsFailure = createAction('[GuestSpa] Load My Appointments Failure', props<{ error: string }>());

export const cancelAppointment = createAction('[GuestSpa] Cancel Appointment', props<{ hotelId: string, appointmentId: string, reason?: string }>());
export const cancelAppointmentSuccess = createAction('[GuestSpa] Cancel Appointment Success', props<{ appointmentId: string }>());
export const cancelAppointmentFailure = createAction('[GuestSpa] Cancel Appointment Failure', props<{ error: string }>());

// Rating
export const rateAppointment = createAction('[GuestSpa] Rate Appointment', props<{ hotelId: string, appointmentId: string, rating: number, review?: string }>());
export const rateAppointmentSuccess = createAction('[GuestSpa] Rate Appointment Success', props<{ appointmentId: string }>());
export const rateAppointmentFailure = createAction('[GuestSpa] Rate Appointment Failure', props<{ error: string }>());

// Stay window (guest)
export const loadStayWindow = createAction('[GuestSpa] Load Stay Window', props<{ hotelId: string, roomId: string }>());
export const loadStayWindowSuccess = createAction('[GuestSpa] Load Stay Window Success', props<{ checkInDate: string, checkOutDate: string }>());
export const loadStayWindowFailure = createAction('[GuestSpa] Load Stay Window Failure', props<{ error: string }>());

