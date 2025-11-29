import { createAction, props } from '@ngrx/store';
import { CreateServiceRequestRequest, CreateUserRequest, RoleResponse, UserResponse } from '../../../api-client/models';

// Load users actions
export const loadUsers = createAction(
    '[Users] Load Users'
);

export const loadUsersSuccess = createAction(
    '[Users] Load Users Success',
    props<{ users: UserResponse[]; totalCount: number }>()
);

export const loadUsersFailure = createAction(
    '[Users] Load Users Failure',
    props<{ error: string }>()
);

// Create user actions
export const createUser = createAction(
    '[Users] Create User',
    props<{ user: CreateUserRequest }>()
);

export const createUserSuccess = createAction(
    '[Users] Create User Success',
    props<{ user: UserResponse }>()
);

export const createUserFailure = createAction(
    '[Users] Create User Failure',
    props<{ error: string }>()
);

// Update user actions
export const updateUser = createAction(
    '[Users] Update User',
    props<{ id: string; user: UserResponse }>()
);

export const updateUserSuccess = createAction(
    '[Users] Update User Success',
    props<{ user: UserResponse }>()
);

export const updateUserFailure = createAction(
    '[Users] Update User Failure',
    props<{ error: string }>()
);

// Delete user actions
export const deleteUser = createAction(
    '[Users] Delete User',
    props<{ id: string }>()
);

export const deleteUserSuccess = createAction(
    '[Users] Delete User Success',
    props<{ id: string }>()
);

export const deleteUserFailure = createAction(
    '[Users] Delete User Failure',
    props<{ error: string }>()
);

// Select user actions
export const selectUser = createAction(
    '[Users] Select User',
    props<{ user: UserResponse | null }>()
);

// Clear error
export const clearUsersError = createAction('[Users] Clear Error');

// Load roles actions
export const loadRoles = createAction('[Users] Load Roles');

export const loadRolesSuccess = createAction(
    '[Users] Load Roles Success',
    props<{ roles: RoleResponse[] }>()
);

export const loadRolesFailure = createAction(
    '[Users] Load Roles Failure',
    props<{ error: string }>()
);

// Role assignment actions
export const assignRoleToUser = createAction(
    '[Users] Assign Role To User',
    props<{ userId: string; roleId: string }>()
);

export const assignRoleToUserSuccess = createAction(
    '[Users] Assign Role To User Success',
    props<{ userId: string; roleId: string }>()
);

export const assignRoleToUserFailure = createAction(
    '[Users] Assign Role To User Failure',
    props<{ error: string }>()
);

export const removeRoleFromUser = createAction(
    '[Users] Remove Role From User',
    props<{ userId: string; roleId: string }>()
);

export const removeRoleFromUserSuccess = createAction(
    '[Users] Remove Role From User Success',
    props<{ userId: string; roleId: string }>()
);

export const removeRoleFromUserFailure = createAction(
    '[Users] Remove Role From User Failure',
    props<{ error: string }>()
);

export const activateUser = createAction(
    '[Users] Activate User',
    props<{ userId: string }>()
);

export const activateUserSuccess = createAction(
    '[Users] Activate User Success',
);

export const activateUserFailure = createAction(
    '[Users] Activate User Failure',
    props<{ error: string }>()
);

export const deactivateUser = createAction(
    '[Users] Deactivate User',
    props<{ userId: string }>()
);

export const deactivateUserSuccess = createAction(
    '[Users] Deactivate User Success',
);

export const deactivateUserFailure = createAction(
    '[Users] Deactivate User Failure',
    props<{ error: string }>()
);