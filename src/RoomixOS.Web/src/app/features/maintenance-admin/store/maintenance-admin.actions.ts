import { createAction, props } from '@ngrx/store';

// Load all requests
export const loadRequests = createAction(
  '[Maintenance Admin] Load Requests',
  props<{ hotelId: string }>()
);

export const loadRequestsSuccess = createAction(
  '[Maintenance Admin] Load Requests Success',
  props<{ requests: any[] }>()
);

export const loadRequestsFailure = createAction(
  '[Maintenance Admin] Load Requests Failure',
  props<{ error: string }>()
);

// Load pending requests
export const loadPendingRequests = createAction(
  '[Maintenance Admin] Load Pending Requests',
  props<{ hotelId: string }>()
);

export const loadPendingRequestsSuccess = createAction(
  '[Maintenance Admin] Load Pending Requests Success',
  props<{ requests: any[] }>()
);

// Load request details
export const loadRequestDetails = createAction(
  '[Maintenance Admin] Load Request Details',
  props<{ hotelId: string; requestId: string }>()
);

export const loadRequestDetailsSuccess = createAction(
  '[Maintenance Admin] Load Request Details Success',
  props<{ request: any }>()
);

export const loadRequestDetailsFailure = createAction(
  '[Maintenance Admin] Load Request Details Failure',
  props<{ error: string }>()
);

// Load assignable staff
export const loadAssignableStaff = createAction(
  '[Maintenance Admin] Load Assignable Staff',
  props<{ hotelId: string; requestId: string }>()
);

export const loadAssignableStaffSuccess = createAction(
  '[Maintenance Admin] Load Assignable Staff Success',
  props<{ staff: any[] }>()
);

export const loadAssignableStaffFailure = createAction(
  '[Maintenance Admin] Load Assignable Staff Failure',
  props<{ error: string }>()
);

// Assign staff (manager action)
export const assignStaff = createAction(
  '[Maintenance Admin] Assign Staff',
  props<{ hotelId: string; requestId: string; staffUserId: string }>()
);

export const assignStaffSuccess = createAction(
  '[Maintenance Admin] Assign Staff Success',
  props<{ requestId: string }>()
);

export const assignStaffFailure = createAction(
  '[Maintenance Admin] Assign Staff Failure',
  props<{ error: string }>()
);

// Accept request (staff self-assign)
export const acceptRequest = createAction(
  '[Maintenance Admin] Accept Request',
  props<{ hotelId: string; requestId: string }>()
);

export const acceptRequestSuccess = createAction(
  '[Maintenance Admin] Accept Request Success',
  props<{ requestId: string }>()
);

export const acceptRequestFailure = createAction(
  '[Maintenance Admin] Accept Request Failure',
  props<{ error: string }>()
);

// Update request status
export const updateRequestStatus = createAction(
  '[Maintenance Admin] Update Request Status',
  props<{ hotelId: string; requestId: string; status: number; notes?: string }>()
);

export const updateRequestStatusSuccess = createAction(
  '[Maintenance Admin] Update Request Status Success',
  props<{ request: any }>()
);

export const updateRequestStatusFailure = createAction(
  '[Maintenance Admin] Update Request Status Failure',
  props<{ error: string }>()
);

// Complete request
export const completeRequest = createAction(
  '[Maintenance Admin] Complete Request',
  props<{ hotelId: string; requestId: string; completionNotes?: string; resolutionDetails?: string; actualDurationMinutes?: number }>()
);

export const completeRequestSuccess = createAction(
  '[Maintenance Admin] Complete Request Success',
  props<{ requestId: string }>()
);

export const completeRequestFailure = createAction(
  '[Maintenance Admin] Complete Request Failure',
  props<{ error: string }>()
);

// Create request
export const createRequest = createAction(
  '[Maintenance Admin] Create Request',
  props<{ hotelId: string; request: any }>()
);

export const createRequestSuccess = createAction(
  '[Maintenance Admin] Create Request Success',
  props<{ request: any }>()
);

export const createRequestFailure = createAction(
  '[Maintenance Admin] Create Request Failure',
  props<{ error: string }>()
);

// Filters
export const setStatusFilter = createAction(
  '[Maintenance Admin] Set Status Filter',
  props<{ status: number | null }>()
);

export const setStaffFilter = createAction(
  '[Maintenance Admin] Set Staff Filter',
  props<{ staffId: string | null }>()
);

export const clearFilters = createAction(
  '[Maintenance Admin] Clear Filters'
);

// Auto-refresh
export const startAutoRefresh = createAction(
  '[Maintenance Admin] Start Auto Refresh',
  props<{ hotelId: string }>()
);

export const stopAutoRefresh = createAction(
  '[Maintenance Admin] Stop Auto Refresh'
);

export const refreshRequests = createAction(
  '[Maintenance Admin] Refresh Requests',
  props<{ hotelId: string }>()
);

// Clear error
export const clearError = createAction(
  '[Maintenance Admin] Clear Error'
);

