import { createReducer, on } from '@ngrx/store';
import { initialMaintenanceAdminState } from './maintenance-admin.state';
import * as MaintenanceAdminActions from './maintenance-admin.actions';

export const maintenanceAdminReducer = createReducer(
  initialMaintenanceAdminState,

  // Load requests
  on(MaintenanceAdminActions.loadRequests, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.loadRequestsSuccess, (state, { requests }) => ({
    ...state,
    requests,
    loading: false,
    error: null,
    lastRefresh: new Date()
  })),

  on(MaintenanceAdminActions.loadRequestsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load pending requests
  on(MaintenanceAdminActions.loadPendingRequests, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.loadPendingRequestsSuccess, (state, { requests }) => ({
    ...state,
    requests,
    loading: false,
    error: null,
    lastRefresh: new Date()
  })),

  // Load request details
  on(MaintenanceAdminActions.loadRequestDetails, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.loadRequestDetailsSuccess, (state, { request }) => ({
    ...state,
    selectedRequest: request,
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.loadRequestDetailsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load assignable staff
  on(MaintenanceAdminActions.loadAssignableStaff, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.loadAssignableStaffSuccess, (state, { staff }) => ({
    ...state,
    assignableStaff: staff,
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.loadAssignableStaffFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Assign staff
  on(MaintenanceAdminActions.assignStaff, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.assignStaffSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.assignStaffFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Accept request
  on(MaintenanceAdminActions.acceptRequest, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.acceptRequestSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.acceptRequestFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update request status
  on(MaintenanceAdminActions.updateRequestStatus, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.updateRequestStatusSuccess, (state, { request }) => ({
    ...state,
    selectedRequest: request,
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.updateRequestStatusFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Complete request
  on(MaintenanceAdminActions.completeRequest, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.completeRequestSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.completeRequestFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Create request
  on(MaintenanceAdminActions.createRequest, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MaintenanceAdminActions.createRequestSuccess, (state, { request }) => ({
    ...state,
    requests: [...state.requests, request],
    loading: false,
    error: null
  })),

  on(MaintenanceAdminActions.createRequestFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Filters
  on(MaintenanceAdminActions.setStatusFilter, (state, { status }) => ({
    ...state,
    filters: {
      ...state.filters,
      status
    }
  })),

  on(MaintenanceAdminActions.setStaffFilter, (state, { staffId }) => ({
    ...state,
    filters: {
      ...state.filters,
      assignedToUserId: staffId
    }
  })),

  on(MaintenanceAdminActions.clearFilters, (state) => ({
    ...state,
    filters: {
      status: null,
      assignedToUserId: null
    }
  })),

  // Auto-refresh
  on(MaintenanceAdminActions.startAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: true
  })),

  on(MaintenanceAdminActions.stopAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: false
  })),

  // Clear error
  on(MaintenanceAdminActions.clearError, (state) => ({
    ...state,
    error: null
  }))
);

