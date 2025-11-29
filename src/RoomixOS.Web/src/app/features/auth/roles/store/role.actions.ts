import { createAction, props } from '@ngrx/store';
import { RoleResponse } from 'src/app/api-client/models/role-response';
import { CreateRoleRequest } from 'src/app/api-client/models/create-role-request';
import { PermissionResponse } from 'src/app/api-client/models/permission-response';
import { PermissionSummaryResponse, RoleDetailResponse, RoleSummaryResponse } from 'src/app/api-client/models';

export const loadRoles = createAction(
  '[Roles] Load Roles',
);

export const loadRolesSuccess = createAction(
  '[Roles] Load Roles Success',
  props<{ roles: RoleSummaryResponse[] }>()
);

export const loadRolesFailure = createAction(
  '[Roles] Load Roles Failure',
  props<{ error: string }>()
);

export const loadRoleById = createAction(
  '[Roles] Load Role By ID',
  props<{ id: string }>()
);

export const loadRoleByIdSuccess = createAction(
  '[Roles] Load Role By ID Success',
  props<{ role: RoleDetailResponse }>()
);

export const loadRoleByIdFailure = createAction(
  '[Roles] Load Role By ID Failure',
  props<{ error: string }>()
);

export const createRole = createAction(
  '[Roles] Create Role',
  props<{ request: CreateRoleRequest }>()
);

export const createRoleSuccess = createAction(
  '[Roles] Create Role Success',
  props<{ role: RoleDetailResponse }>()
);

export const createRoleFailure = createAction(
  '[Roles] Create Role Failure',
  props<{ error: string }>()
);

export const loadPermissions = createAction(
  '[Roles] Load Permissions'
);

export const loadPermissionsSuccess = createAction(
  '[Roles] Load Permissions Success',
  props<{ permissions: PermissionSummaryResponse[] }>()
);

export const loadPermissionsFailure = createAction(
  '[Roles] Load Permissions Failure',
  props<{ error: string }>()
);

export const loadAllPermissions = createAction(
  '[Roles] Load All Permissions'
);

export const loadAllPermissionsSuccess = createAction(
  '[Roles] Load All Permissions Success',
  props<{ permissions: PermissionSummaryResponse[] }>()
);

export const loadAllPermissionsFailure = createAction(
  '[Roles] Load All Permissions Failure',
  props<{ error: string }>()
);

export const assignPermissionsToRole = createAction(
  '[Roles] Assign Permissions To Role',
  props<{ roleId: string; permissionIds: string[] }>()
);

export const assignPermissionsToRoleSuccess = createAction(
  '[Roles] Assign Permissions To Role Success',
  props<{ role: RoleDetailResponse }>()
);

export const assignPermissionsToRoleFailure = createAction(
  '[Roles] Assign Permissions To Role Failure',
  props<{ error: string }>()
);

export const removePermissionsFromRole = createAction(
  '[Roles] Remove Permissions From Role',
  props<{ roleId: string; permissionIds: string[] }>()
);

export const removePermissionsFromRoleSuccess = createAction(
  '[Roles] Remove Permissions From Role Success',
  props<{ role: RoleDetailResponse }>()
);

export const removePermissionsFromRoleFailure = createAction(
  '[Roles] Remove Permissions From Role Failure',
  props<{ error: string }>()
);
