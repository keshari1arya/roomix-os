import { PermissionDetailResponse, PermissionSummaryResponse } from 'src/app/api-client/models';

export const PERMISSIONS_FEATURE_KEY = 'permissions';

export interface PermissionsState {
  permissions: PermissionSummaryResponse[];
  loading: boolean;
  error: string | null;
  creating: boolean;
  createError: string | null;
  updating: boolean;
  updateError: string | null;
  deleting: boolean;
  deleteError: string | null;
  currentPermission: PermissionDetailResponse | null;
  loadingCurrentPermission: boolean;
  currentPermissionError: string | null;
  totalCount: number;
  page: number;
  pageSize: number;
}

export const initialState: PermissionsState = {
  permissions: [],
  loading: false,
  error: null,
  creating: false,
  createError: null,
  updating: false,
  updateError: null,
  deleting: false,
  deleteError: null,
  currentPermission: null,
  loadingCurrentPermission: false,
  currentPermissionError: null,
  totalCount: 0,
  page: 1,
  pageSize: 10,
};

