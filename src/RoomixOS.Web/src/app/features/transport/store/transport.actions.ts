import { createAction, props } from '@ngrx/store';
import { TransportRequestResponse, TransportRequestDetailsResponse, TransportType, TransportStatus, CreateTransportRequestRequest } from '../../../api-client/models';

// Load Requests
export const loadTransportRequests = createAction(
    '[Transport] Load Requests'
);

export const loadTransportRequestsSuccess = createAction(
    '[Transport] Load Requests Success',
    props<{ requests: TransportRequestResponse[] }>()
);

export const loadTransportRequestsFailure = createAction(
    '[Transport] Load Requests Failure',
    props<{ error: string }>()
);

// Load Request Details
export const loadTransportRequestDetails = createAction(
    '[Transport] Load Request Details',
    props<{ requestId: string }>()
);

export const loadTransportRequestDetailsSuccess = createAction(
    '[Transport] Load Request Details Success',
    props<{ request: TransportRequestDetailsResponse }>()
);

export const loadTransportRequestDetailsFailure = createAction(
    '[Transport] Load Request Details Failure',
    props<{ error: string }>()
);

// Create Request
export const createTransportRequest = createAction(
    '[Transport] Create Request',
    props<{ request: CreateTransportRequestRequest }>()
);

export const createTransportRequestSuccess = createAction(
    '[Transport] Create Request Success',
    props<{ request: TransportRequestDetailsResponse }>()
);

export const createTransportRequestFailure = createAction(
    '[Transport] Create Request Failure',
    props<{ error: string }>()
);

// Cancel Request
export const cancelTransportRequest = createAction(
    '[Transport] Cancel Request',
    props<{ requestId: string; reason?: string }>()
);

export const cancelTransportRequestSuccess = createAction(
    '[Transport] Cancel Request Success',
    props<{ requestId: string }>()
);

export const cancelTransportRequestFailure = createAction(
    '[Transport] Cancel Request Failure',
    props<{ error: string }>()
);

// Submit Feedback
export const submitTransportFeedback = createAction(
    '[Transport] Submit Feedback',
    props<{ requestId: string; rating: number; comments?: string }>()
);

export const submitTransportFeedbackSuccess = createAction(
    '[Transport] Submit Feedback Success',
    props<{ requestId: string }>()
);

export const submitTransportFeedbackFailure = createAction(
    '[Transport] Submit Feedback Failure',
    props<{ error: string }>()
);

// Filters
export const setTransportStatusFilter = createAction(
    '[Transport] Set Status Filter',
    props<{ status: TransportStatus | null }>()
);

export const setTransportTypeFilter = createAction(
    '[Transport] Set Type Filter',
    props<{ transportType: TransportType | null }>()
);

export const clearTransportFilters = createAction(
    '[Transport] Clear Filters'
);

// Clear Selected Request
export const clearSelectedTransportRequest = createAction(
    '[Transport] Clear Selected Request'
);

// Clear Error
export const clearTransportError = createAction(
    '[Transport] Clear Error'
);
