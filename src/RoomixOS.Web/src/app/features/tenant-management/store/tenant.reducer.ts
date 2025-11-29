import { createReducer, on } from '@ngrx/store';
import { TenantResponse } from '../../../api-client/models';
import * as TenantActions from './tenant.actions';

export interface TenantState {
    tenant: TenantResponse | null;
    hasTenant: boolean;
    isLoading: boolean;
    error: string | null;
    isCreating: boolean;
    isUpdating: boolean;
    createSuccess: boolean;
    updateSuccess: boolean;
}

export const initialState: TenantState = {
    tenant: null,
    hasTenant: false,
    isLoading: false,
    error: null,
    isCreating: false,
    isUpdating: false,
    createSuccess: false,
    updateSuccess: false
};

export const tenantReducer = createReducer(
    initialState,

    // Load My Tenant
    on(TenantActions.loadMyTenant, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),
    on(TenantActions.loadMyTenantSuccess, (state, { tenant }) => ({
        ...state,
        tenant,
        hasTenant: true,
        isLoading: false,
        error: null
    })),
    on(TenantActions.loadMyTenantFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    // Check Tenant Exists
    on(TenantActions.checkMyTenantExists, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),
    on(TenantActions.checkMyTenantExistsSuccess, (state, { hasTenant, tenant }) => ({
        ...state,
        hasTenant,
        tenant: tenant || state.tenant,
        isLoading: false,
        error: null
    })),
    on(TenantActions.checkMyTenantExistsFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    // Update Tenant
    on(TenantActions.updateTenant, (state) => ({
        ...state,
        isUpdating: true,
        error: null,
        updateSuccess: false
    })),
    on(TenantActions.updateTenantSuccess, (state, { tenant }) => ({
        ...state,
        tenant,
        isUpdating: false,
        updateSuccess: true,
        error: null
    })),
    on(TenantActions.updateTenantFailure, (state, { error }) => ({
        ...state,
        isUpdating: false,
        updateSuccess: false,
        error
    })),

    // Clear Actions
    on(TenantActions.clearTenantError, (state) => ({
        ...state,
        error: null
    })),
    on(TenantActions.clearTenantState, () => initialState)
);
