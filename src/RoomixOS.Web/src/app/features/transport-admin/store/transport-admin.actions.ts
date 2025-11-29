import { createAction, props } from '@ngrx/store';
import { TransportRequestResponse, TransportRequestDetailsResponse, AssignableDriverResponse, TransportStatus, UpdateTransportStatusRequest, CompleteTransportRequest } from '../../../api-client/models';

// Load all requests
export const loadRequests = createAction(
  '[Transport Admin] Load Requests',
  props<{ hotelId: string }>()
);

export const loadRequestsSuccess = createAction(
  '[Transport Admin] Load Requests Success',
  props<{ requests: TransportRequestResponse[] }>()
);

export const loadRequestsFailure = createAction(
  '[Transport Admin] Load Requests Failure',
  props<{ error: string }>()
);

// Load pending requests
export const loadPendingRequests = createAction(
  '[Transport Admin] Load Pending Requests',
  props<{ hotelId: string }>()
);

export const loadPendingRequestsSuccess = createAction(
  '[Transport Admin] Load Pending Requests Success',
  props<{ requests: TransportRequestResponse[] }>()
);

// Load request details
export const loadRequestDetails = createAction(
  '[Transport Admin] Load Request Details',
  props<{ hotelId: string; requestId: string }>()
);

export const loadRequestDetailsSuccess = createAction(
  '[Transport Admin] Load Request Details Success',
  props<{ request: TransportRequestDetailsResponse }>()
);

export const loadRequestDetailsFailure = createAction(
  '[Transport Admin] Load Request Details Failure',
  props<{ error: string }>()
);

// Load assignable drivers
export const loadAssignableDrivers = createAction(
  '[Transport Admin] Load Assignable Drivers',
  props<{ hotelId: string; requestId: string }>()
);

export const loadAssignableDriversSuccess = createAction(
  '[Transport Admin] Load Assignable Drivers Success',
  props<{ drivers: AssignableDriverResponse[] }>()
);

export const loadAssignableDriversFailure = createAction(
  '[Transport Admin] Load Assignable Drivers Failure',
  props<{ error: string }>()
);

// Assign driver (manager action)
export const assignDriver = createAction(
  '[Transport Admin] Assign Driver',
  props<{ hotelId: string; requestId: string; driverUserId: string }>()
);

export const assignDriverSuccess = createAction(
  '[Transport Admin] Assign Driver Success',
  props<{ requestId: string }>()
);

export const assignDriverFailure = createAction(
  '[Transport Admin] Assign Driver Failure',
  props<{ error: string }>()
);

// Accept request (driver self-assign)
export const acceptRequest = createAction(
  '[Transport Admin] Accept Request',
  props<{ hotelId: string; requestId: string }>()
);

export const acceptRequestSuccess = createAction(
  '[Transport Admin] Accept Request Success',
  props<{ requestId: string }>()
);

export const acceptRequestFailure = createAction(
  '[Transport Admin] Accept Request Failure',
  props<{ error: string }>()
);

// Update request status
export const updateRequestStatus = createAction(
  '[Transport Admin] Update Request Status',
  props<{ hotelId: string; requestId: string; request: UpdateTransportStatusRequest }>()
);

export const updateRequestStatusSuccess = createAction(
  '[Transport Admin] Update Request Status Success',
  props<{ request: TransportRequestDetailsResponse }>()
);

export const updateRequestStatusFailure = createAction(
  '[Transport Admin] Update Request Status Failure',
  props<{ error: string }>()
);

// Complete request
export const completeRequest = createAction(
  '[Transport Admin] Complete Request',
  props<{ hotelId: string; requestId: string; request: CompleteTransportRequest }>()
);

export const completeRequestSuccess = createAction(
  '[Transport Admin] Complete Request Success',
  props<{ requestId: string }>()
);

export const completeRequestFailure = createAction(
  '[Transport Admin] Complete Request Failure',
  props<{ error: string }>()
);

// Filters
export const setStatusFilter = createAction(
  '[Transport Admin] Set Status Filter',
  props<{ status: TransportStatus | null }>()
);

export const setDriverFilter = createAction(
  '[Transport Admin] Set Driver Filter',
  props<{ driverId: string | null }>()
);

export const clearFilters = createAction(
  '[Transport Admin] Clear Filters'
);

// Auto-refresh
export const startAutoRefresh = createAction(
  '[Transport Admin] Start Auto Refresh',
  props<{ hotelId: string }>()
);

export const stopAutoRefresh = createAction(
  '[Transport Admin] Stop Auto Refresh'
);

export const refreshRequests = createAction(
  '[Transport Admin] Refresh Requests',
  props<{ hotelId: string }>()
);

// Clear error
export const clearError = createAction(
  '[Transport Admin] Clear Error'
);
