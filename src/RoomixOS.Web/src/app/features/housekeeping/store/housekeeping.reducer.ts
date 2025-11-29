import { createReducer, on } from '@ngrx/store';
import * as HousekeepingActions from './housekeeping.actions';
import { initialHousekeepingState } from './housekeeping.state';

export const housekeepingReducer = createReducer(
    initialHousekeepingState,

    // Load Requests
    on(HousekeepingActions.loadRequests, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(HousekeepingActions.loadRequestsSuccess, (state, { requests }) => ({
        ...state,
        requests,
        loading: false,
        lastRefresh: new Date(),
        error: null
    })),

    on(HousekeepingActions.loadRequestsFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    // Refresh Requests
    on(HousekeepingActions.refreshRequests, (state) => ({
        ...state,
        loading: false, // Don't show loading for background refresh
        error: null
    })),

    // Auto Refresh
    on(HousekeepingActions.toggleAutoRefresh, (state) => ({
        ...state,
        autoRefreshEnabled: !state.autoRefreshEnabled
    })),

    on(HousekeepingActions.stopAutoRefresh, (state) => ({
        ...state,
        autoRefreshEnabled: false
    })),

    // Request Management
    on(HousekeepingActions.selectRequest, (state, { request }) => ({
        ...state,
        selectedRequest: request
    })),

    // Assignable Staff
    on(HousekeepingActions.loadAssignableStaff, (state) => ({
        ...state,
        loadingAssignableStaff: true
    })),
    on(HousekeepingActions.loadAssignableStaffSuccess, (state, { staff }) => ({
        ...state,
        loadingAssignableStaff: false,
        assignableStaff: staff
    })),
    on(HousekeepingActions.loadAssignableStaffFailure, (state, { error }) => ({
        ...state,
        loadingAssignableStaff: false,
        error
    })),

    on(HousekeepingActions.assignRequest, (state, { requestId }) => ({
        ...state,
        updatingRequestId: requestId,
        error: null
    })),

    on(HousekeepingActions.assignRequestSuccess, (state, { request }) => ({
        ...state,
        updatingRequestId: null,
        requests: state.requests.map(r => r.id === request.id ? request : r),
        selectedRequest: state.selectedRequest?.id === request.id ? request : state.selectedRequest
    })),

    on(HousekeepingActions.assignRequestFailure, (state, { error }) => ({
        ...state,
        updatingRequestId: null,
        error
    })),

    on(HousekeepingActions.completeRequest, (state, { requestId }) => ({
        ...state,
        updatingRequestId: requestId,
        error: null
    })),

    on(HousekeepingActions.completeRequestSuccess, (state, { request }) => ({
        ...state,
        updatingRequestId: null,
        requests: state.requests.map(r => r.id === request.id ? request : r),
        selectedRequest: state.selectedRequest?.id === request.id ? request : state.selectedRequest
    })),

    on(HousekeepingActions.completeRequestFailure, (state, { error }) => ({
        ...state,
        updatingRequestId: null,
        error
    })),

    // Filters
    on(HousekeepingActions.setTypeFilter, (state, { requestType }) => ({
        ...state,
        selectedType: requestType
    })),

    on(HousekeepingActions.setPriorityFilter, (state, { priority }) => ({
        ...state,
        selectedPriority: priority
    })),

    on(HousekeepingActions.setStatusFilter, (state, { status }) => ({
        ...state,
        selectedStatus: status
    })),

    on(HousekeepingActions.clearFilters, (state) => ({
        ...state,
        selectedType: null,
        selectedPriority: null,
        selectedStatus: null
    })),

    // Tab Management
    on(HousekeepingActions.setActiveTab, (state, { tab }) => ({
        ...state,
        activeTab: tab
    })),

    // Error Management
    on(HousekeepingActions.clearError, (state) => ({
        ...state,
        error: null
    })),

    on(HousekeepingActions.setError, (state, { error }) => ({
        ...state,
        error
    })),

    // Accept Request
    on(HousekeepingActions.acceptRequest, (state, { requestId }) => ({
        ...state,
        updatingRequestId: requestId,
        error: null
    })),

    on(HousekeepingActions.acceptRequestSuccess, (state, { request }) => ({
        ...state,
        updatingRequestId: null,
        requests: state.requests.map(r => r.id === request.id ? request : r),
        selectedRequest: state.selectedRequest?.id === request.id ? request : state.selectedRequest
    })),

    on(HousekeepingActions.acceptRequestFailure, (state, { error }) => ({
        ...state,
        updatingRequestId: null,
        error
    })),

    // Update Request Status
    on(HousekeepingActions.updateRequestStatus, (state, { requestId }) => ({
        ...state,
        updatingRequestId: requestId,
        error: null
    })),

    on(HousekeepingActions.updateRequestStatusSuccess, (state, { request }) => ({
        ...state,
        updatingRequestId: null,
        requests: state.requests.map(r => r.id === request.id ? request : r),
        selectedRequest: state.selectedRequest?.id === request.id ? request : state.selectedRequest
    })),

    on(HousekeepingActions.updateRequestStatusFailure, (state, { error }) => ({
        ...state,
        updatingRequestId: null,
        error
    })),

    // Load Request Details
    on(HousekeepingActions.loadRequestDetails, (state) => ({
        ...state,
        loadingRequestDetails: true,
        error: null
    })),

    on(HousekeepingActions.loadRequestDetailsSuccess, (state, { requestDetails }) => ({
        ...state,
        requestDetails,
        loadingRequestDetails: false,
        error: null
    })),

    on(HousekeepingActions.loadRequestDetailsFailure, (state, { error }) => ({
        ...state,
        loadingRequestDetails: false,
        error
    })),

    on(HousekeepingActions.clearRequestDetails, (state) => ({
        ...state,
        requestDetails: null
    }))
);



