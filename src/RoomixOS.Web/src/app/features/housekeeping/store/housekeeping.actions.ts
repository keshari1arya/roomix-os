import { createAction, props } from '@ngrx/store';
import { RequestType, RequestPriority, RequestStatus } from './housekeeping.state';
import { HousekeepingRequestResponse, HousekeepingRequestDetailsResponse, AssignableStaffResponse } from 'src/app/api-client';

// Load Requests
export const loadRequests = createAction(
    '[Housekeeping] Load Requests',
    props<{ hotelId: string; requestType?: RequestType }>()
);

export const loadRequestsSuccess = createAction(
    '[Housekeeping] Load Requests Success',
    props<{ requests: HousekeepingRequestResponse[] }>()
);

export const loadRequestsFailure = createAction(
    '[Housekeeping] Load Requests Failure',
    props<{ error: string }>()
);

// Refresh Requests
export const refreshRequests = createAction(
    '[Housekeeping] Refresh Requests',
    props<{ hotelId: string; requestType?: RequestType }>()
);

// Auto Refresh
export const startAutoRefresh = createAction(
    '[Housekeeping] Start Auto Refresh',
    props<{ hotelId: string; requestType?: RequestType }>()
);

export const stopAutoRefresh = createAction('[Housekeeping] Stop Auto Refresh');
export const toggleAutoRefresh = createAction('[Housekeeping] Toggle Auto Refresh');

// Request Management
export const selectRequest = createAction(
    '[Housekeeping] Select Request',
    props<{ request: HousekeepingRequestResponse | null }>()
);

export const assignRequest = createAction(
    '[Housekeeping] Assign Request',
    props<{
        hotelId: string;
        requestId: string;
        staffId: string;
        estimatedDuration?: number;
    }>()
);

export const assignRequestSuccess = createAction(
    '[Housekeeping] Assign Request Success',
    props<{ request: HousekeepingRequestResponse }>()
);

export const assignRequestFailure = createAction(
    '[Housekeeping] Assign Request Failure',
    props<{ error: string; requestId: string }>()
);

// Load Assignable Staff
export const loadAssignableStaff = createAction(
    '[Housekeeping] Load Assignable Staff',
    props<{ hotelId: string; requestId: string }>()
);

export const loadAssignableStaffSuccess = createAction(
    '[Housekeeping] Load Assignable Staff Success',
    props<{ staff: AssignableStaffResponse[] }>()
);

export const loadAssignableStaffFailure = createAction(
    '[Housekeeping] Load Assignable Staff Failure',
    props<{ error: string }>()
);

export const completeRequest = createAction(
    '[Housekeeping] Complete Request',
    props<{
        hotelId: string;
        requestId: string;
        notes?: string;
        actualDuration?: number;
    }>()
);

export const completeRequestSuccess = createAction(
    '[Housekeeping] Complete Request Success',
    props<{ request: HousekeepingRequestResponse }>()
);

export const completeRequestFailure = createAction(
    '[Housekeeping] Complete Request Failure',
    props<{ error: string; requestId: string }>()
);

// Filters
export const setTypeFilter = createAction(
    '[Housekeeping] Set Type Filter',
    props<{ requestType: RequestType | null }>()
);

export const setPriorityFilter = createAction(
    '[Housekeeping] Set Priority Filter',
    props<{ priority: RequestPriority | null }>()
);

export const setStatusFilter = createAction(
    '[Housekeeping] Set Status Filter',
    props<{ status: RequestStatus | null }>()
);

export const clearFilters = createAction('[Housekeeping] Clear Filters');

// Tab Management
export const setActiveTab = createAction(
    '[Housekeeping] Set Active Tab',
    props<{ tab: 'active' | 'completed' | 'all' }>()
);

// Acceptance Workflow
export const acceptRequest = createAction(
    '[Housekeeping] Accept Request',
    props<{ hotelId: string; requestId: string; staffId: string }>()
);

export const acceptRequestSuccess = createAction(
    '[Housekeeping] Accept Request Success',
    props<{ request: HousekeepingRequestResponse }>()
);

export const acceptRequestFailure = createAction(
    '[Housekeeping] Accept Request Failure',
    props<{ error: string }>()
);

// Update Request Status
export const updateRequestStatus = createAction(
    '[Housekeeping] Update Request Status',
    props<{ hotelId: string; requestId: string; status: RequestStatus }>()
);

export const updateRequestStatusSuccess = createAction(
    '[Housekeeping] Update Request Status Success',
    props<{ request: HousekeepingRequestResponse }>()
);

export const updateRequestStatusFailure = createAction(
    '[Housekeeping] Update Request Status Failure',
    props<{ error: string }>()
);

// Error Management
export const clearError = createAction('[Housekeeping] Clear Error');
export const setError = createAction(
    '[Housekeeping] Set Error',
    props<{ error: string }>()
);

// Load Request Details
export const loadRequestDetails = createAction(
    '[Housekeeping] Load Request Details',
    props<{ hotelId: string; requestId: string }>()
);

export const loadRequestDetailsSuccess = createAction(
    '[Housekeeping] Load Request Details Success',
    props<{ requestDetails: HousekeepingRequestDetailsResponse }>()
);

export const loadRequestDetailsFailure = createAction(
    '[Housekeeping] Load Request Details Failure',
    props<{ error: string }>()
);

export const clearRequestDetails = createAction('[Housekeeping] Clear Request Details');
