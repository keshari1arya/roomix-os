import { createReducer, on } from '@ngrx/store';
import { initialLaundryAdminState } from './laundry-admin.state';
import * as LaundryAdminActions from './laundry-admin.actions';

export const laundryAdminReducer = createReducer(
  initialLaundryAdminState,

  // Load processing queue
  on(LaundryAdminActions.loadProcessingQueue, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.loadProcessingQueueSuccess, (state, { requests }) => ({
    ...state,
    requests,
    loading: false,
    error: null,
    lastRefresh: new Date()
  })),

  on(LaundryAdminActions.loadProcessingQueueFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load request details
  on(LaundryAdminActions.loadRequestDetails, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.loadRequestDetailsSuccess, (state, { request }) => ({
    ...state,
    selectedRequest: request,
    loading: false,
    error: null
  })),

  on(LaundryAdminActions.loadRequestDetailsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Assign staff
  on(LaundryAdminActions.assignStaff, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.assignStaffSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(LaundryAdminActions.assignStaffFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Accept request
  on(LaundryAdminActions.acceptRequest, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.acceptRequestSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(LaundryAdminActions.acceptRequestFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update request status
  on(LaundryAdminActions.updateRequestStatus, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.updateRequestStatusSuccess, (state, { request }) => ({
    ...state,
    selectedRequest: request,
    loading: false,
    error: null
  })),

  on(LaundryAdminActions.updateRequestStatusFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Log processing stage
  on(LaundryAdminActions.logProcessingStage, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.logProcessingStageSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  on(LaundryAdminActions.logProcessingStageFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Filters
  on(LaundryAdminActions.setStatusFilter, (state, { status }) => ({
    ...state,
    filters: {
      ...state.filters,
      status
    }
  })),

  on(LaundryAdminActions.clearFilters, (state) => ({
    ...state,
    filters: {
      status: null
    }
  })),

  // Auto-refresh
  on(LaundryAdminActions.startAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: true
  })),

  on(LaundryAdminActions.stopAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: false
  })),

  // Clear error
  on(LaundryAdminActions.clearError, (state) => ({
    ...state,
    error: null
  })),

  // Load assignable staff
  on(LaundryAdminActions.loadAssignableStaff, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(LaundryAdminActions.loadAssignableStaffSuccess, (state, { staff }) => ({
    ...state,
    assignableStaff: staff,
    loading: false,
    error: null
  })),

  on(LaundryAdminActions.loadAssignableStaffFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  }))
);

