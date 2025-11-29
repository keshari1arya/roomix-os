import { createReducer, on } from '@ngrx/store';
import { initialTransportState } from './transport.state';
import * as TransportActions from './transport.actions';

export const transportReducer = createReducer(
    initialTransportState,

    // Load Requests
    on(TransportActions.loadTransportRequests, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(TransportActions.loadTransportRequestsSuccess, (state, { requests }) => ({
        ...state,
        requests,
        loading: false,
        error: null
    })),

    on(TransportActions.loadTransportRequestsFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    // Load Request Details
    on(TransportActions.loadTransportRequestDetails, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(TransportActions.loadTransportRequestDetailsSuccess, (state, { request }) => ({
        ...state,
        selectedRequest: request,
        loading: false,
        error: null
    })),

    on(TransportActions.loadTransportRequestDetailsFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    // Create Request
    on(TransportActions.createTransportRequest, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(TransportActions.createTransportRequestSuccess, (state, { request }) => ({
        ...state,
        selectedRequest: request,
        loading: false,
        error: null
    })),

    on(TransportActions.createTransportRequestFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    // Cancel Request
    on(TransportActions.cancelTransportRequest, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(TransportActions.cancelTransportRequestSuccess, (state, { requestId }) => ({
        ...state,
        requests: state.requests.filter(r => r.id !== requestId),
        loading: false,
        error: null
    })),

    on(TransportActions.cancelTransportRequestFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    // Submit Feedback
    on(TransportActions.submitTransportFeedback, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(TransportActions.submitTransportFeedbackSuccess, (state) => ({
        ...state,
        loading: false,
        error: null
    })),

    on(TransportActions.submitTransportFeedbackFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    // Filters
    on(TransportActions.setTransportStatusFilter, (state, { status }) => ({
        ...state,
        filters: {
            ...state.filters,
            status
        }
    })),

    on(TransportActions.setTransportTypeFilter, (state, { transportType }) => ({
        ...state,
        filters: {
            ...state.filters,
            type: transportType
        }
    })),

    on(TransportActions.clearTransportFilters, (state) => ({
        ...state,
        filters: {
            status: null,
            type: null
        }
    })),

    // Clear Selected Request
    on(TransportActions.clearSelectedTransportRequest, (state) => ({
        ...state,
        selectedRequest: null
    })),

    // Clear Error
    on(TransportActions.clearTransportError, (state) => ({
        ...state,
        error: null
    }))
);
