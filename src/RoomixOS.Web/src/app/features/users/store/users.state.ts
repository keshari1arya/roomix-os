import { RoleResponse, UserResponse } from '../../../api-client/models';

// Using UserResponse directly from API client models

export interface UsersState {
    users: UserResponse[];
    selectedUser: UserResponse | null;
    roles: RoleResponse[];
    isLoading: boolean;
    isLoadingRoles: boolean;
    error: string | null;
    totalCount: number;
    currentPage: number;
    pageSize: number;
}

export const initialState: UsersState = {
    users: [],
    selectedUser: null,
    roles: [],
    isLoading: false,
    isLoadingRoles: false,
    error: null,
    totalCount: 0,
    currentPage: 1,
    pageSize: 10
};

export const USERS_FEATURE_KEY = 'users';