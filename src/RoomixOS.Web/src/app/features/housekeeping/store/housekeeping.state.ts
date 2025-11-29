import { HousekeepingRequestResponse, RequestType, RequestPriority, RequestStatus, HousekeepingRequestDetailsResponse, AssignableStaffResponse } from '../../../api-client/models';

export const HOUSEKEEPING_FEATURE_KEY = 'housekeeping';



// Re-export the enums for convenience
export { RequestType, RequestPriority, RequestStatus } from '../../../api-client/models';

export interface HousekeepingState {
    requests: HousekeepingRequestResponse[];
    selectedRequest: HousekeepingRequestResponse | null;
    requestDetails: HousekeepingRequestDetailsResponse | null;
    loadingRequestDetails: boolean;
    assignableStaff: AssignableStaffResponse[];
    loadingAssignableStaff: boolean;
    activeTab: 'active' | 'completed' | 'all';
    loading: boolean;
    updatingRequestId: string | null;
    error: string | null;
    lastRefresh: Date | null;
    autoRefreshEnabled: boolean;
    selectedType: RequestType | null;
    selectedPriority: RequestPriority | null;
    selectedStatus: RequestStatus | null;
}

export const initialHousekeepingState: HousekeepingState = {
    requests: [],
    selectedRequest: null,
    requestDetails: null,
    loadingRequestDetails: false,
    assignableStaff: [],
    loadingAssignableStaff: false,
    activeTab: 'active',
    loading: false,
    updatingRequestId: null,
    error: null,
    lastRefresh: null,
    autoRefreshEnabled: true,
    selectedType: null,
    selectedPriority: null,
    selectedStatus: null
};
