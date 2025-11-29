import { createReducer, on } from '@ngrx/store';
import { initialTransportAdminState } from './transport-admin.state';
import * as TransportAdminActions from './transport-admin.actions';

export const transportAdminReducer = createReducer(
  initialTransportAdminState,

  // Load requests
  on(TransportAdminActions.loadRequests, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.loadRequestsSuccess, (state, { requests }) => ({
    ...state,
    requests,
    loading: false,
    error: null,
    lastRefresh: new Date()
  })),

  on(TransportAdminActions.loadRequestsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load pending requests
  on(TransportAdminActions.loadPendingRequests, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.loadPendingRequestsSuccess, (state, { requests }) => ({
    ...state,
    requests,
    loading: false,
    error: null,
    lastRefresh: new Date()
  })),

  // Load request details
  on(TransportAdminActions.loadRequestDetails, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.loadRequestDetailsSuccess, (state, { request }) => ({
    ...state,
    selectedRequest: request,
    loading: false,
    error: null
  })),

  on(TransportAdminActions.loadRequestDetailsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load assignable drivers
  on(TransportAdminActions.loadAssignableDrivers, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.loadAssignableDriversSuccess, (state, { drivers }) => ({
    ...state,
    assignableDrivers: drivers,
    loading: false,
    error: null
  })),

  on(TransportAdminActions.loadAssignableDriversFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Assign driver
  on(TransportAdminActions.assignDriver, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.assignDriverSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(TransportAdminActions.assignDriverFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Accept request
  on(TransportAdminActions.acceptRequest, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.acceptRequestSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(TransportAdminActions.acceptRequestFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update request status
  on(TransportAdminActions.updateRequestStatus, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.updateRequestStatusSuccess, (state, { request }) => ({
    ...state,
    selectedRequest: request,
    loading: false,
    error: null
  })),

  on(TransportAdminActions.updateRequestStatusFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Complete request
  on(TransportAdminActions.completeRequest, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(TransportAdminActions.completeRequestSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(TransportAdminActions.completeRequestFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Filters
  on(TransportAdminActions.setStatusFilter, (state, { status }) => ({
    ...state,
    filters: {
      ...state.filters,
      status
    }
  })),

  on(TransportAdminActions.setDriverFilter, (state, { driverId }) => ({
    ...state,
    filters: {
      ...state.filters,
      assignedToDriverId: driverId
    }
  })),

  on(TransportAdminActions.clearFilters, (state) => ({
    ...state,
    filters: {
      status: null,
      assignedToDriverId: null
    }
  })),

  // Auto-refresh
  on(TransportAdminActions.startAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: true
  })),

  on(TransportAdminActions.stopAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: false
  })),

  // Clear error
  on(TransportAdminActions.clearError, (state) => ({
    ...state,
    error: null
  }))
);
