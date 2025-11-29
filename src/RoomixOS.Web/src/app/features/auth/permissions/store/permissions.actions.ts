import { createAction, props } from '@ngrx/store';
import { 
  PermissionDetailResponse, 
  PermissionSummaryResponse,
  CreatePermissionRequest,
  UpdatePermissionRequest
} from 'src/app/api-client/models';

// Load Permissions
export const loadPermissions = createAction(
  '[Permissions] Load Permissions'
);

export const loadPermissionsSuccess = createAction(
  '[Permissions] Load Permissions Success',
  props<{ permissions: PermissionSummaryResponse[] }>()
);

export const loadPermissionsFailure = createAction(
  '[Permissions] Load Permissions Failure',
  props<{ error: string }>()
);

// Load Permission By ID
export const loadPermissionById = createAction(
  '[Permissions] Load Permission By ID',
  props<{ id: string }>()
);

export const loadPermissionByIdSuccess = createAction(
  '[Permissions] Load Permission By ID Success',
  props<{ permission: PermissionDetailResponse }>()
);

export const loadPermissionByIdFailure = createAction(
  '[Permissions] Load Permission By ID Failure',
  props<{ error: string }>()
);

// Create Permission
export const createPermission = createAction(
  '[Permissions] Create Permission',
  props<{ request: CreatePermissionRequest }>()
);

export const createPermissionSuccess = createAction(
  '[Permissions] Create Permission Success',
  props<{ permission: PermissionDetailResponse }>()
);

export const createPermissionFailure = createAction(
  '[Permissions] Create Permission Failure',
  props<{ error: string }>()
);

// Update Permission
export const updatePermission = createAction(
  '[Permissions] Update Permission',
  props<{ id: string; request: UpdatePermissionRequest }>()
);

export const updatePermissionSuccess = createAction(
  '[Permissions] Update Permission Success',
  props<{ permission: PermissionDetailResponse }>()
);

export const updatePermissionFailure = createAction(
  '[Permissions] Update Permission Failure',
  props<{ error: string }>()
);

// Delete Permission
export const deletePermission = createAction(
  '[Permissions] Delete Permission',
  props<{ id: string }>()
);

export const deletePermissionSuccess = createAction(
  '[Permissions] Delete Permission Success',
  props<{ id: string }>()
);

export const deletePermissionFailure = createAction(
  '[Permissions] Delete Permission Failure',
  props<{ error: string }>()
);

// Reset State
export const resetPermissionsState = createAction(
  '[Permissions] Reset State'
);

