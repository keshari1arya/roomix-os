import { createReducer, on } from '@ngrx/store';
import { RoleSummaryResponse, RoleDetailResponse, PermissionSummaryResponse } from 'src/app/api-client/models';
import * as RoleActions from './role.actions';

export interface RoleState {
  roles: RoleSummaryResponse[];
  loading: boolean;
  error: string | null;
  creating: boolean;
  createError: string | null;
  permissions: PermissionSummaryResponse[];
  allPermissions: PermissionSummaryResponse[];
  currentRole: RoleDetailResponse | null;
  loadingCurrentRole: boolean;
  currentRoleError: string | null;
}

export const initialState: RoleState = {
  roles: [],
  loading: false,
  error: null,
  creating: false,
  createError: null,
  permissions: [],
  allPermissions: [],
  currentRole: null,
  loadingCurrentRole: false,
  currentRoleError: null,
};

export const roleReducer = createReducer(
  initialState,

  // Load Roles
  on(RoleActions.loadRoles, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(RoleActions.loadRolesSuccess, (state, { roles }) => ({
    ...state,
    roles,
    loading: false,
    error: null,
  })),

  on(RoleActions.loadRolesFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Create Role
  on(RoleActions.createRole, (state) => ({
    ...state,
    creating: true,
    createError: null
  })),

  on(RoleActions.createRoleSuccess, (state, { role }) => ({
    ...state,
    roles: [...state.roles, {
      id: role.id,
      name: role.name || '',
      description: role.description,
      isActive: role.isActive || false,
      hotelId: role.hotelId || '',
      createdAt: role.createdAt || ''
    }],
    creating: false,
    createError: null
  })),

  on(RoleActions.createRoleFailure, (state, { error }) => ({
    ...state,
    creating: false,
    createError: error
  })),

  // Load Permissions
  on(RoleActions.loadPermissions, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(RoleActions.loadPermissionsSuccess, (state, { permissions }) => ({
    ...state,
    permissions,
    loading: false,
    error: null
  })),

  on(RoleActions.loadPermissionsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Role By ID
  on(RoleActions.loadRoleById, (state) => ({
    ...state,
    loadingCurrentRole: true,
    currentRoleError: null
  })),

  on(RoleActions.loadRoleByIdSuccess, (state, { role }) => ({
    ...state,
    currentRole: role,
    loadingCurrentRole: false,
    currentRoleError: null
  })),

  on(RoleActions.loadRoleByIdFailure, (state, { error }) => ({
    ...state,
    loadingCurrentRole: false,
    currentRoleError: error
  })),

  // Load All Permissions
  on(RoleActions.loadAllPermissions, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(RoleActions.loadAllPermissionsSuccess, (state, { permissions }) => ({
    ...state,
    allPermissions: permissions,
    loading: false,
    error: null
  })),

  on(RoleActions.loadAllPermissionsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Assign Permissions To Role
  on(RoleActions.assignPermissionsToRole, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(RoleActions.assignPermissionsToRoleSuccess, (state, { role }) => ({
    ...state,
    loading: false,
    error: null,
    currentRole: role,
    // Update the role in the roles list by converting RoleDetailResponse to RoleSummaryResponse
    roles: state.roles.map(r => r.id === role.id ? {
      id: role.id,
      name: role.name || '',
      description: role.description,
      isActive: role.isActive || false,
      hotelId: role.hotelId || '',
      createdAt: role.createdAt || ''
    } : r)
  })),

  on(RoleActions.assignPermissionsToRoleFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Remove Permissions From Role
  on(RoleActions.removePermissionsFromRole, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(RoleActions.removePermissionsFromRoleSuccess, (state, { role }) => ({
    ...state,
    loading: false,
    error: null,
    currentRole: role,
    // Update the role in the roles list by converting RoleDetailResponse to RoleSummaryResponse
    roles: state.roles.map(r => r.id === role.id ? {
      id: role.id,
      name: role.name || '',
      description: role.description,
      isActive: role.isActive || false,
      hotelId: role.hotelId || '',
      createdAt: role.createdAt || ''
    } : r)
  })),

  on(RoleActions.removePermissionsFromRoleFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),
);
