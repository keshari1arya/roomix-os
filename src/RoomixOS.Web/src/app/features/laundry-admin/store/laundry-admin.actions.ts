import { createAction, props } from '@ngrx/store';

// Load processing queue
export const loadProcessingQueue = createAction(
  '[Laundry Admin] Load Processing Queue',
  props<{ hotelId: string; status?: number | null }>()
);

export const loadProcessingQueueSuccess = createAction(
  '[Laundry Admin] Load Processing Queue Success',
  props<{ requests: any[] }>()
);

export const loadProcessingQueueFailure = createAction(
  '[Laundry Admin] Load Processing Queue Failure',
  props<{ error: string }>()
);

// Load request details
export const loadRequestDetails = createAction(
  '[Laundry Admin] Load Request Details',
  props<{ hotelId: string; requestId: string }>()
);

export const loadRequestDetailsSuccess = createAction(
  '[Laundry Admin] Load Request Details Success',
  props<{ request: any }>()
);

export const loadRequestDetailsFailure = createAction(
  '[Laundry Admin] Load Request Details Failure',
  props<{ error: string }>()
);

// Assign staff
export const assignStaff = createAction(
  '[Laundry Admin] Assign Staff',
  props<{ hotelId: string; requestId: string; staffUserId: string }>()
);

export const assignStaffSuccess = createAction(
  '[Laundry Admin] Assign Staff Success',
  props<{ requestId: string }>()
);

export const assignStaffFailure = createAction(
  '[Laundry Admin] Assign Staff Failure',
  props<{ error: string }>()
);

// Accept request (staff self-assign)
export const acceptRequest = createAction(
  '[Laundry Admin] Accept Request',
  props<{ hotelId: string; requestId: string }>()
);

export const acceptRequestSuccess = createAction(
  '[Laundry Admin] Accept Request Success',
  props<{ requestId: string }>()
);

export const acceptRequestFailure = createAction(
  '[Laundry Admin] Accept Request Failure',
  props<{ error: string }>()
);

// Update request status
export const updateRequestStatus = createAction(
  '[Laundry Admin] Update Request Status',
  props<{ hotelId: string; requestId: string; status: number; notes?: string }>()
);

export const updateRequestStatusSuccess = createAction(
  '[Laundry Admin] Update Request Status Success',
  props<{ request: any }>()
);

export const updateRequestStatusFailure = createAction(
  '[Laundry Admin] Update Request Status Failure',
  props<{ error: string }>()
);

// Log processing stage
export const logProcessingStage = createAction(
  '[Laundry Admin] Log Processing Stage',
  props<{ hotelId: string; requestId: string; stage: number; notes?: string }>()
);

export const logProcessingStageSuccess = createAction(
  '[Laundry Admin] Log Processing Stage Success',
  props<{ requestId: string }>()
);

export const logProcessingStageFailure = createAction(
  '[Laundry Admin] Log Processing Stage Failure',
  props<{ error: string }>()
);

// Filters
export const setStatusFilter = createAction(
  '[Laundry Admin] Set Status Filter',
  props<{ status: number | null }>()
);

export const clearFilters = createAction(
  '[Laundry Admin] Clear Filters'
);

// Auto-refresh
export const startAutoRefresh = createAction(
  '[Laundry Admin] Start Auto Refresh',
  props<{ hotelId: string }>()
);

export const stopAutoRefresh = createAction(
  '[Laundry Admin] Stop Auto Refresh'
);

export const refreshRequests = createAction(
  '[Laundry Admin] Refresh Requests',
  props<{ hotelId: string }>()
);

// Clear error
export const clearError = createAction(
  '[Laundry Admin] Clear Error'
);

// Load assignable staff
export const loadAssignableStaff = createAction(
  '[Laundry Admin] Load Assignable Staff',
  props<{ hotelId: string; requestId: string }>()
);

export const loadAssignableStaffSuccess = createAction(
  '[Laundry Admin] Load Assignable Staff Success',
  props<{ staff: any[] }>()
);

export const loadAssignableStaffFailure = createAction(
  '[Laundry Admin] Load Assignable Staff Failure',
  props<{ error: string }>()
);

