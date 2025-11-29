import { createFeatureSelector, createSelector } from '@ngrx/store';
import { USERS_FEATURE_KEY, UsersState } from './users.state';

export const selectUsersState = createFeatureSelector<UsersState>(USERS_FEATURE_KEY);

export const selectAllUsers = createSelector(
    selectUsersState,
    (state: UsersState) => state.users
);

export const selectSelectedUser = createSelector(
    selectUsersState,
    (state: UsersState) => state.selectedUser
);

export const selectUsersLoading = createSelector(
    selectUsersState,
    (state: UsersState) => state.isLoading
);

export const selectUsersError = createSelector(
    selectUsersState,
    (state: UsersState) => state.error
);

export const selectUsersTotalCount = createSelector(
    selectUsersState,
    (state: UsersState) => state.totalCount
);

export const selectAllRoles = createSelector(
    selectUsersState,
    (state: UsersState) => state.roles
);

export const selectRolesLoading = createSelector(
    selectUsersState,
    (state: UsersState) => state.isLoadingRoles
);
