import { createReducer, on } from '@ngrx/store';
import * as UsersActions from './users.actions';
import { initialState } from './users.state';

export const usersReducer = createReducer(
    initialState,

    on(UsersActions.loadUsers, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(UsersActions.loadUsersSuccess, (state, { users, totalCount }) => ({
        ...state,
        users,
        totalCount,
        isLoading: false,
        error: null
    })),

    on(UsersActions.loadUsersFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(UsersActions.createUser, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(UsersActions.createUserSuccess, (state, { user }) => ({
        ...state,
        users: [...state.users, user],
        totalCount: state.totalCount + 1,
        isLoading: false,
        error: null
    })),

    on(UsersActions.createUserFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(UsersActions.updateUser, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(UsersActions.updateUserSuccess, (state, { user }) => ({
        ...state,
        users: state.users.map(u => u.id === user.id ? user : u),
        selectedUser: state.selectedUser?.id === user.id ? user : state.selectedUser,
        isLoading: false,
        error: null
    })),

    on(UsersActions.updateUserFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(UsersActions.deleteUser, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(UsersActions.deleteUserSuccess, (state, { id }) => ({
        ...state,
        users: state.users.filter(u => u.id !== id),
        totalCount: state.totalCount - 1,
        selectedUser: state.selectedUser?.id === id ? null : state.selectedUser,
        isLoading: false,
        error: null
    })),

    on(UsersActions.deleteUserFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(UsersActions.selectUser, (state, { user }) => ({
        ...state,
        selectedUser: user
    })),

    on(UsersActions.clearUsersError, (state) => ({
        ...state,
        error: null
    })),

    // Role loading reducers
    on(UsersActions.loadRoles, (state) => ({
        ...state,
        isLoadingRoles: true,
        error: null
    })),

    on(UsersActions.loadRolesSuccess, (state, { roles }) => ({
        ...state,
        roles,
        isLoadingRoles: false,
        error: null
    })),

    on(UsersActions.loadRolesFailure, (state, { error }) => ({
        ...state,
        isLoadingRoles: false,
        error
    })),

    // Role assignment reducers
    on(UsersActions.assignRoleToUser, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(UsersActions.assignRoleToUserSuccess, (state, { userId, roleId }) => {
        const role = state.roles.find(r => r.id === roleId);
        return {
            ...state,
            users: state.users.map(user => {
                if (user.id === userId && role) {
                    // Role is already in RoleResponse format, no conversion needed
                    return {
                        ...user,
                        roles: user.roles ? [...user.roles, role] : [role]
                    };
                }
                return user;
            }),
            isLoading: false,
            error: null
        };
    }),

    on(UsersActions.assignRoleToUserFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(UsersActions.removeRoleFromUser, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(UsersActions.removeRoleFromUserSuccess, (state, { userId, roleId }) => ({
        ...state,
        users: state.users.map(user => {
            if (user.id === userId) {
                return {
                    ...user,
                    roles: user.roles ? user.roles.filter(role => role.id !== roleId) : []
                };
            }
            return user;
        }),
        isLoading: false,
        error: null
    })),

    on(UsersActions.removeRoleFromUserFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    }))
);

