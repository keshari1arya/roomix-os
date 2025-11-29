import { TransportRequestResponse, TransportRequestDetailsResponse, TransportType, TransportStatus } from '../../../api-client/models';

export interface TransportState {
    requests: TransportRequestResponse[];
    selectedRequest: TransportRequestDetailsResponse | null;
    loading: boolean;
    error: string | null;

    // Filters
    filters: {
        status: TransportStatus | null;
        type: TransportType | null;
    };
}

export const initialTransportState: TransportState = {
    requests: [],
    selectedRequest: null,
    loading: false,
    error: null,
    filters: {
        status: null,
        type: null
    }
};
