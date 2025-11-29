// Import types for local usage and re-export for consumers
import type {
  TreatmentResponse,
  TreatmentVariantResponse,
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
  RateAppointmentRequest,
  UpdateTreatmentImagesRequest
} from '../../../api-client/models';
import type {
  ApiHotelsHotelIdSpaAppointmentsMyGet$Params
} from '../../../api-client/fn/spa/api-hotels-hotel-id-spa-appointments-my-get';
import type {
  ApiHotelsHotelIdSpaAppointmentsDashboardGet$Params as DashboardParams
} from '../../../api-client/fn/spa/api-hotels-hotel-id-spa-appointments-dashboard-get';

export type {
  TreatmentResponse,
  TreatmentVariantResponse,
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
  RateAppointmentRequest,
  UpdateTreatmentImagesRequest
} from '../../../api-client/models';

// Domain-specific interfaces
export interface SpaBookingState {
  selectedTreatment?: TreatmentResponse;
  selectedTherapist?: TherapistResponse;
  selectedDate?: string;
  selectedTimeSlot?: TimeSlotResponse;
}

export interface DashboardFilters {
  dateFrom?: Date;
  dateTo?: Date;
  status?: number;
  therapistId?: string;
  myAppointmentsOnly?: boolean;
}

export interface SpaAppointmentWithRating extends AppointmentResponse {
  canEdit?: boolean;
  canCancel?: boolean;
}

// API Request parameter interfaces
export interface LoadTherapistsParams {
  hotelId: string;
  treatmentId?: string;
}

// Use API client types directly
export type LoadMyAppointmentsParams = ApiHotelsHotelIdSpaAppointmentsMyGet$Params;
export type LoadDashboardAppointmentsParams = DashboardParams;

// Use API client request types directly (pick only needed fields)
export type RateAppointmentBody = Pick<RateAppointmentRequest, 'rating' | 'review'>;
export type UpdateTreatmentImagesBody = UpdateTreatmentImagesRequest;
export type InstantBookAppointmentBody = InstantBookAppointmentRequest;
