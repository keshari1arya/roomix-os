export interface MaintenanceAdminState {
  requests: any[];
  selectedRequest: any | null;
  assignableStaff: any[];
  loading: boolean;
  error: string | null;
  filters: {
    status: number | null;
    assignedToUserId: string | null;
  };
  autoRefreshEnabled: boolean;
  lastRefresh: Date | null;
}

export const initialMaintenanceAdminState: MaintenanceAdminState = {
  requests: [],
  selectedRequest: null,
  assignableStaff: [],
  loading: false,
  error: null,
  filters: {
    status: null,
    assignedToUserId: null
  },
  autoRefreshEnabled: true,
  lastRefresh: null
};

