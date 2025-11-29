import { createFeatureSelector, createSelector } from '@ngrx/store';
import { RoleState } from './role.reducer';

// Role selectors

export const selectRoleState = createFeatureSelector<RoleState>('roles');

export const selectRoles = createSelector(
  selectRoleState,
  (state) => state.roles
);

export const selectRolesLoading = createSelector(
  selectRoleState,
  (state) => state.loading
);

export const selectRolesError = createSelector(
  selectRoleState,
  (state) => state.error
);

export const selectRolesCount = createSelector(
  selectRoles,
  (roles) => roles?.length || 0
);

export const selectRoleById = (id: string) => createSelector(
  selectRoles,
  (roles) => roles.find(role => role.id === id)
);

export const selectRolesByName = (name: string) => createSelector(
  selectRoles,
  (roles) => roles.filter(role => 
    role.name?.toLowerCase().includes(name.toLowerCase()) ?? false
  )
);

// Note: RoleSummaryResponse doesn't have permissions, only permissionCount
// This selector should be used with the currentRole selector instead
// which provides RoleDetailResponse with permissions
export const selectRolesByPermission = (permissionName: string) => createSelector(
  selectRoles,
  (roles) => roles.filter(role => 
    // RoleSummaryResponse doesn't have permissions property
    // This selector may need to be redesigned to work with the available data
    false // Placeholder - needs to be implemented differently
  )
);

export const selectActiveRoles = createSelector(
  selectRoles,
  (roles) => roles.filter(role => role.isActive)
);

export const selectRolesCreating = createSelector(
  selectRoleState,
  (state) => state.creating
);

export const selectRolesCreateError = createSelector(
  selectRoleState,
  (state) => state.createError
);

export const selectPermissions = createSelector(
  selectRoleState,
  (state) => state.permissions
);

export const selectPermissionsCount = createSelector(
  selectPermissions,
  (permissions) => permissions?.length || 0
);

export const selectPermissionById = (id: string) => createSelector(
  selectPermissions,
  (permissions) => permissions.find(permission => permission.id === id)
);

export const selectPermissionsByResource = (resource: string) => createSelector(
  selectPermissions,
  (permissions) => permissions.filter(permission => 
    permission.resource?.toLowerCase() === resource.toLowerCase()
  )
);

export const selectCurrentRole = createSelector(
  selectRoleState,
  (state) => state.currentRole
);

export const selectCurrentRoleLoading = createSelector(
  selectRoleState,
  (state) => state.loadingCurrentRole
);

export const selectCurrentRoleError = createSelector(
  selectRoleState,
  (state) => state.currentRoleError
);

export const selectAllPermissions = createSelector(
  selectRoleState,
  (state) => state.allPermissions
);

export const selectAllPermissionsCount = createSelector(
  selectAllPermissions,
  (permissions) => permissions?.length || 0
);

export const selectAllPermissionById = (id: string) => createSelector(
  selectAllPermissions,
  (permissions) => permissions.find(permission => permission.id === id)
);

export const selectAllPermissionsByResource = (resource: string) => createSelector(
  selectAllPermissions,
  (permissions) => permissions.filter(permission => 
    permission.resource?.toLowerCase() === resource.toLowerCase()
  )
);

export const selectAllPermissionsByAction = (action: string) => createSelector(
  selectAllPermissions,
  (permissions) => permissions.filter(permission => 
    permission.action?.toLowerCase() === action.toLowerCase()
  )
);

// Permission Assignment Selectors (reusing existing loading and error states)
export const selectAssigningPermissions = createSelector(
  selectRoleState,
  (state) => state.loading
);

export const selectAssignPermissionsError = createSelector(
  selectRoleState,
  (state) => state.error
);

export const selectRemovingPermissions = createSelector(
  selectRoleState,
  (state) => state.loading
);

export const selectRemovePermissionsError = createSelector(
  selectRoleState,
  (state) => state.error
);
