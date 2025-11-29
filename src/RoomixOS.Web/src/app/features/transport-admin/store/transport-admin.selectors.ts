import { createFeatureSelector, createSelector } from '@ngrx/store';
import { TransportAdminState } from './transport-admin.state';
import { TransportStatus } from '../../../api-client/models';

export const selectTransportAdminState = createFeatureSelector<TransportAdminState>('transportAdmin');

export const selectAllRequests = createSelector(
  selectTransportAdminState,
  (state) => state.requests
);

export const selectSelectedRequest = createSelector(
  selectTransportAdminState,
  (state) => state.selectedRequest
);

export const selectAssignableDrivers = createSelector(
  selectTransportAdminState,
  (state) => state.assignableDrivers
);

export const selectLoading = createSelector(
  selectTransportAdminState,
  (state) => state.loading
);

export const selectError = createSelector(
  selectTransportAdminState,
  (state) => state.error
);

export const selectFilters = createSelector(
  selectTransportAdminState,
  (state) => state.filters
);

export const selectAutoRefreshEnabled = createSelector(
  selectTransportAdminState,
  (state) => state.autoRefreshEnabled
);

export const selectLastRefresh = createSelector(
  selectTransportAdminState,
  (state) => state.lastRefresh
);

// Select active requests (Pending, Assigned, InProgress)
export const selectActiveRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r =>
    r.status === TransportStatus.$1 ||  // Pending
    r.status === TransportStatus.$2 ||  // Assigned
    r.status === TransportStatus.$3     // InProgress
  )
);

// Select completed requests
export const selectCompletedRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r => r.status === TransportStatus.$4)
);

// Select cancelled requests
export const selectCancelledRequests = createSelector(
  selectAllRequests,
  (requests) => requests.filter(r => r.status === TransportStatus.$5)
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

    if (filters.assignedToDriverId !== null) {
      filtered = filtered.filter(r => r.assignedToDriverId === filters.assignedToDriverId);
    }

    return filtered;
  }
);
