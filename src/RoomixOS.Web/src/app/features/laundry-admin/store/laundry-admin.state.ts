export interface LaundryAdminState {
  requests: any[];
  selectedRequest: any | null;
  assignableStaff: any[];
  loading: boolean;
  error: string | null;
  filters: {
    status: number | null;
  };
  autoRefreshEnabled: boolean;
  lastRefresh: Date | null;
}

export const initialLaundryAdminState: LaundryAdminState = {
  requests: [],
  selectedRequest: null,
  assignableStaff: [],
  loading: false,
  error: null,
  filters: {
    status: null
  },
  autoRefreshEnabled: true,
  lastRefresh: null
};

