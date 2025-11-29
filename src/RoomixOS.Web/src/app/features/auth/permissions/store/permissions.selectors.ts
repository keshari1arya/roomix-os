import { createFeatureSelector, createSelector } from '@ngrx/store';
import { PermissionsState } from './permissions.state';

export const selectPermissionsState = createFeatureSelector<PermissionsState>('permissions');

export const selectPermissions = createSelector(
  selectPermissionsState,
  (state) => state.permissions
);

export const selectPermissionsLoading = createSelector(
  selectPermissionsState,
  (state) => state.loading
);

export const selectPermissionsError = createSelector(
  selectPermissionsState,
  (state) => state.error
);

export const selectPermissionsTotalCount = createSelector(
  selectPermissionsState,
  (state) => state.totalCount
);

export const selectPermissionsPage = createSelector(
  selectPermissionsState,
  (state) => state.page
);

export const selectPermissionsPageSize = createSelector(
  selectPermissionsState,
  (state) => state.pageSize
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

export const selectPermissionsByAction = (action: string) => createSelector(
  selectPermissions,
  (permissions) => permissions.filter(permission => 
    permission.action?.toLowerCase() === action.toLowerCase()
  )
);

export const selectCreatingPermission = createSelector(
  selectPermissionsState,
  (state) => state.creating
);

export const selectCreatePermissionError = createSelector(
  selectPermissionsState,
  (state) => state.createError
);

export const selectUpdatingPermission = createSelector(
  selectPermissionsState,
  (state) => state.updating
);

export const selectUpdatePermissionError = createSelector(
  selectPermissionsState,
  (state) => state.updateError
);

export const selectDeletingPermission = createSelector(
  selectPermissionsState,
  (state) => state.deleting
);

export const selectDeletePermissionError = createSelector(
  selectPermissionsState,
  (state) => state.deleteError
);

export const selectCurrentPermission = createSelector(
  selectPermissionsState,
  (state) => state.currentPermission
);

export const selectCurrentPermissionLoading = createSelector(
  selectPermissionsState,
  (state) => state.loadingCurrentPermission
);

export const selectCurrentPermissionError = createSelector(
  selectPermissionsState,
  (state) => state.currentPermissionError
);

