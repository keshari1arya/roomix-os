import { createReducer, on } from '@ngrx/store';
import { PermissionSummaryResponse, PermissionDetailResponse } from 'src/app/api-client/models';
import * as PermissionsActions from './permissions.actions';
import { initialState } from './permissions.state';

export const permissionsReducer = createReducer(
  initialState,

  // Load Permissions
  on(PermissionsActions.loadPermissions, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(PermissionsActions.loadPermissionsSuccess, (state, { permissions }) => ({
    ...state,
    permissions: permissions || [],
    totalCount: permissions?.length || 0,
    loading: false,
    error: null
  })),

  on(PermissionsActions.loadPermissionsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Permission By ID
  on(PermissionsActions.loadPermissionById, (state) => ({
    ...state,
    loadingCurrentPermission: true,
    currentPermissionError: null
  })),

  on(PermissionsActions.loadPermissionByIdSuccess, (state, { permission }) => ({
    ...state,
    currentPermission: permission,
    loadingCurrentPermission: false,
    currentPermissionError: null
  })),

  on(PermissionsActions.loadPermissionByIdFailure, (state, { error }) => ({
    ...state,
    loadingCurrentPermission: false,
    currentPermissionError: error
  })),

  // Create Permission
  on(PermissionsActions.createPermission, (state) => ({
    ...state,
    creating: true,
    createError: null
  })),

  on(PermissionsActions.createPermissionSuccess, (state, { permission }) => ({
    ...state,
    permissions: [...state.permissions, {
      id: permission.id,
      name: permission.name,
      description: permission.description,
      resource: permission.resource,
      action: permission.action
    }],
    totalCount: state.totalCount + 1,
    creating: false,
    createError: null
  })),

  on(PermissionsActions.createPermissionFailure, (state, { error }) => ({
    ...state,
    creating: false,
    createError: error
  })),

  // Update Permission
  on(PermissionsActions.updatePermission, (state) => ({
    ...state,
    updating: true,
    updateError: null
  })),

  on(PermissionsActions.updatePermissionSuccess, (state, { permission }) => ({
    ...state,
    permissions: state.permissions.map(p => 
      p.id === permission.id 
        ? {
            id: permission.id,
            name: permission.name,
            description: permission.description,
            resource: permission.resource,
            action: permission.action
          }
        : p
    ),
    currentPermission: state.currentPermission?.id === permission.id 
      ? permission 
      : state.currentPermission,
    updating: false,
    updateError: null
  })),

  on(PermissionsActions.updatePermissionFailure, (state, { error }) => ({
    ...state,
    updating: false,
    updateError: error
  })),

  // Delete Permission
  on(PermissionsActions.deletePermission, (state) => ({
    ...state,
    deleting: true,
    deleteError: null
  })),

  on(PermissionsActions.deletePermissionSuccess, (state, { id }) => ({
    ...state,
    permissions: state.permissions.filter(p => p.id !== id),
    totalCount: Math.max(0, state.totalCount - 1),
    currentPermission: state.currentPermission?.id === id 
      ? null 
      : state.currentPermission,
    deleting: false,
    deleteError: null
  })),

  on(PermissionsActions.deletePermissionFailure, (state, { error }) => ({
    ...state,
    deleting: false,
    deleteError: error
  })),

  // Reset State
  on(PermissionsActions.resetPermissionsState, () => initialState)
);

