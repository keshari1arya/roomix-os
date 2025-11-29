import { createFeatureSelector, createSelector } from '@ngrx/store';
import { HousekeepingState, HOUSEKEEPING_FEATURE_KEY } from './housekeeping.state';
import { RequestStatus } from '../../../api-client/models';

export const selectHousekeepingState = createFeatureSelector<HousekeepingState>(
    HOUSEKEEPING_FEATURE_KEY
);

export const selectAllRequests = createSelector(
    selectHousekeepingState,
    (state) => state.requests
);

export const selectActiveRequests = createSelector(
    selectAllRequests,
    (requests) => requests.filter(r =>
        r.status === RequestStatus.$1 || r.status === RequestStatus.$2 // Pending or Assigned
    )
);

export const selectCompletedRequests = createSelector(
    selectAllRequests,
    (requests) => requests.filter(r => r.status === RequestStatus.$4) // Completed
);

export const selectFilteredRequests = createSelector(
    selectAllRequests,
    (state: HousekeepingState) => state.selectedType,
    (state: HousekeepingState) => state.selectedPriority,
    (state: HousekeepingState) => state.selectedStatus,
    (state: HousekeepingState) => state.activeTab,
    (requests, typeFilter, priorityFilter, statusFilter, activeTab) => {
        let filtered = requests;

        // Apply type filter
        if (typeFilter) {
            filtered = filtered.filter(r => r.requestType === typeFilter);
        }

        // Apply priority filter
        if (priorityFilter) {
            filtered = filtered.filter(r => r.priority === priorityFilter);
        }

        // Apply status filter
        if (statusFilter) {
            filtered = filtered.filter(r => r.status === statusFilter);
        }

        // Apply tab filter
        if (activeTab === 'active') {
            filtered = filtered.filter(r => r.status === RequestStatus.$1 || r.status === RequestStatus.$2);
        } else if (activeTab === 'completed') {
            filtered = filtered.filter(r => r.status === RequestStatus.$4);
        }

        return filtered;
    }
);

export const selectSelectedRequest = createSelector(
    selectHousekeepingState,
    (state) => state.selectedRequest
);

export const selectHousekeepingLoading = createSelector(
    selectHousekeepingState,
    (state) => state.loading
);

export const selectAutoRefreshEnabled = createSelector(
    selectHousekeepingState,
    (state) => state.autoRefreshEnabled
);

export const selectLastRefresh = createSelector(
    selectHousekeepingState,
    (state) => state.lastRefresh
);

export const selectHousekeepingError = createSelector(
    selectHousekeepingState,
    (state) => state.error
);

export const selectUpdatingRequestId = createSelector(
    selectHousekeepingState,
    (state) => state.updatingRequestId
);

export const selectActiveTab = createSelector(
    selectHousekeepingState,
    (state) => state.activeTab
);

export const selectSelectedType = createSelector(
    selectHousekeepingState,
    (state) => state.selectedType
);

export const selectSelectedPriority = createSelector(
    selectHousekeepingState,
    (state) => state.selectedPriority
);

export const selectSelectedStatus = createSelector(
    selectHousekeepingState,
    (state) => state.selectedStatus
);

export const selectRequestDetails = createSelector(
    selectHousekeepingState,
    (state) => state.requestDetails
);

export const selectLoadingRequestDetails = createSelector(
    selectHousekeepingState,
    (state) => state.loadingRequestDetails
);

export const selectAssignableStaff = createSelector(
    selectHousekeepingState,
    (state) => state.assignableStaff
);

export const selectLoadingAssignableStaff = createSelector(
    selectHousekeepingState,
    (state) => state.loadingAssignableStaff
);
