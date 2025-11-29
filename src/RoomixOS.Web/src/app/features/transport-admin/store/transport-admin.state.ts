import { TransportRequestResponse, TransportRequestDetailsResponse, AssignableDriverResponse, TransportStatus } from '../../../api-client/models';

export interface TransportAdminState {
  requests: TransportRequestResponse[];
  selectedRequest: TransportRequestDetailsResponse | null;
  assignableDrivers: AssignableDriverResponse[];
  loading: boolean;
  error: string | null;
  filters: {
    status: TransportStatus | null;
    assignedToDriverId: string | null;
  };
  autoRefreshEnabled: boolean;
  lastRefresh: Date | null;
}

export const initialTransportAdminState: TransportAdminState = {
  requests: [],
  selectedRequest: null,
  assignableDrivers: [],
  loading: false,
  error: null,
  filters: {
    status: null,
    assignedToDriverId: null
  },
  autoRefreshEnabled: true,
  lastRefresh: null
};
