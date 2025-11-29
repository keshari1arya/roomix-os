import { createFeatureSelector, createSelector } from '@ngrx/store';
import { TransportState } from './transport.state';
import { TransportStatus } from '../../../api-client/models';

export const selectTransportState = createFeatureSelector<TransportState>('transport');

export const selectAllTransportRequests = createSelector(
    selectTransportState,
    (state) => state.requests
);

export const selectTransportLoading = createSelector(
    selectTransportState,
    (state) => state.loading
);

export const selectTransportError = createSelector(
    selectTransportState,
    (state) => state.error
);

export const selectSelectedTransportRequest = createSelector(
    selectTransportState,
    (state) => state.selectedRequest
);

export const selectTransportFilters = createSelector(
    selectTransportState,
    (state) => state.filters
);

export const selectActiveTransportRequests = createSelector(
    selectAllTransportRequests,
    (requests) => requests.filter(r =>
        r.status === TransportStatus.$1 ||  // Pending
        r.status === TransportStatus.$2 ||  // Confirmed
        r.status === TransportStatus.$3      // InProgress
    )
);

export const selectCompletedTransportRequests = createSelector(
    selectAllTransportRequests,
    (requests) => requests.filter(r =>
        r.status === TransportStatus.$4 ||  // Completed
        r.status === TransportStatus.$5      // Cancelled
    )
);

export const selectFilteredTransportRequests = createSelector(
    selectAllTransportRequests,
    selectTransportFilters,
    (requests, filters) => {
        let filtered = requests;

        if (filters.status !== null) {
            filtered = filtered.filter(r => r.status === filters.status);
        }

        if (filters.type !== null) {
            filtered = filtered.filter(r => r.transportType === filters.type);
        }

        return filtered;
    }
);
