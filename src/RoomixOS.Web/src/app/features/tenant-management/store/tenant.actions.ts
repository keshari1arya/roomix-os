import { createAction, props } from '@ngrx/store';
import { TenantResponse, UpdateTenantRequest } from '../../../api-client/models';


// Load Tenant Actions
export const loadMyTenant = createAction('[Tenant] Load My Tenant');

export const loadMyTenantSuccess = createAction(
    '[Tenant] Load My Tenant Success',
    props<{ tenant: TenantResponse }>()
);

export const loadMyTenantFailure = createAction(
    '[Tenant] Load My Tenant Failure',
    props<{ error: string }>()
);

// Check Tenant Actions
export const checkMyTenantExists = createAction('[Tenant] Check My Tenant Exists');

export const checkMyTenantExistsSuccess = createAction(
    '[Tenant] Check My Tenant Exists Success',
    props<{ hasTenant: boolean; tenant?: TenantResponse | null }>()
);

export const checkMyTenantExistsFailure = createAction(
    '[Tenant] Check My Tenant Exists Failure',
    props<{ error: string }>()
);

// Update Tenant Actions
export const updateTenant = createAction(
    '[Tenant] Update Tenant',
    props<UpdateTenantRequest & { tenantId: string }>()
);

export const updateTenantSuccess = createAction(
    '[Tenant] Update Tenant Success',
    props<{ tenant: TenantResponse }>()
);

export const updateTenantFailure = createAction(
    '[Tenant] Update Tenant Failure',
    props<{ error: string }>()
);

// Clear Actions
export const clearTenantError = createAction('[Tenant] Clear Error');
export const clearTenantState = createAction('[Tenant] Clear State');
