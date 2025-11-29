import { createFeatureSelector, createSelector } from '@ngrx/store';
import { MaintenanceAdminState } from './maintenance-admin.state';

export const selectMaintenanceAdminState = createFeatureSelector<MaintenanceAdminState>('maintenanceAdmin');

export const selectAllRequests = createSelector(
  selectMaintenanceAdminState,
  (state) => state.requests
);

export const selectSelectedRequest = createSelector(
  selectMaintenanceAdminState,
  (state) => state.selectedRequest
);

export const selectAssignableStaff = createSelector(
  selectMaintenanceAdminState,
  (state) => state.assignableStaff
);

export const selectLoading = createSelector(
  selectMaintenanceAdminState,
  (state) => state.loading
);

export const selectError = createSelector(
  selectMaintenanceAdminState,
  (state) => state.error
);

export const selectFilters = createSelector(
  selectMaintenanceAdminState,
  (state) => state.filters
);

export const selectAutoRefreshEnabled = createSelector(
  selectMaintenanceAdminState,
  (state) => state.autoRefreshEnabled
);

export const selectLastRefresh = createSelector(
  selectMaintenanceAdminState,
  (state) => state.lastRefresh
);

// Select active requests (Pending, Assigned, InProgress)
export const selectActiveRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r =>
    r.status === 1 ||  // Pending
    r.status === 2 ||  // Assigned
    r.status === 3     // InProgress
  )
);

// Select completed requests
export const selectCompletedRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r => r.status === 4) // Completed
);

// Select pending requests
export const selectPendingRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r => r.status === 1) // Pending
);

// Select filtered requests
export const selectFilteredRequests = createSelector(
  selectAllRequests,
  selectFilters,
  (requests, filters) => {
    let filtered = [...requests];

    if (filters.status !== null) {
      filtered = filtered.filter(r => r.status === filters.status);
    }

    if (filters.assignedToUserId !== null) {
      filtered = filtered.filter(r => r.assignedToUserId === filters.assignedToUserId);
    }

    return filtered;
  }
);

