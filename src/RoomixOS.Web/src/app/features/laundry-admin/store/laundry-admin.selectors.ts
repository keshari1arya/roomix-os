import { createFeatureSelector, createSelector } from '@ngrx/store';
import { LaundryAdminState } from './laundry-admin.state';

export const selectLaundryAdminState = createFeatureSelector<LaundryAdminState>('laundryAdmin');

export const selectAllRequests = createSelector(
  selectLaundryAdminState,
  (state) => state.requests
);

export const selectSelectedRequest = createSelector(
  selectLaundryAdminState,
  (state) => state.selectedRequest
);

export const selectLoading = createSelector(
  selectLaundryAdminState,
  (state) => state.loading
);

export const selectError = createSelector(
  selectLaundryAdminState,
  (state) => state.error
);

export const selectFilters = createSelector(
  selectLaundryAdminState,
  (state) => state.filters
);

export const selectAutoRefreshEnabled = createSelector(
  selectLaundryAdminState,
  (state) => state.autoRefreshEnabled
);

export const selectLastRefresh = createSelector(
  selectLaundryAdminState,
  (state) => state.lastRefresh
);

// Select active requests (Pending, Scheduled, PickedUp, InProgress, ReadyForDelivery, OutForDelivery)
export const selectActiveRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r =>
    r.status === 1 ||  // Pending
    r.status === 2 ||  // Scheduled
    r.status === 3 ||  // PickedUp
    r.status === 4 ||  // InProgress
    r.status === 5 ||  // ReadyForDelivery
    r.status === 6     // OutForDelivery
  )
);

// Select completed requests (Delivered and Cancelled)
export const selectCompletedRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r => r.status === 7 || r.status === 8) // Delivered or Cancelled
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

    return filtered;
  }
);

// Select assignable staff
export const selectAssignableStaff = createSelector(
  selectLaundryAdminState,
  (state) => state.assignableStaff
);

