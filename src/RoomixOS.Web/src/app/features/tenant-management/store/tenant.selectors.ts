import { createSelector } from '@ngrx/store';
import { AppState } from '../../../store/app.state';
import { TenantState } from './tenant.reducer';

export const selectTenant = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.tenant
);

export const selectHasTenant = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.hasTenant
);

export const selectIsLoading = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.isLoading
);

export const selectIsCreating = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.isCreating
);

export const selectIsUpdating = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.isUpdating
);

export const selectError = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.error
);

export const selectCreateSuccess = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.createSuccess
);

export const selectUpdateSuccess = createSelector(
    (state: AppState) => state.tenant,
    (tenantState: TenantState) => tenantState.updateSuccess
);

export const selectTenantName = createSelector(
    selectTenant,
    (tenant) => tenant?.name || ''
);

export const selectTenantContactInfo = createSelector(
    selectTenant,
    (tenant) => ({
        email: tenant?.contactEmail || '',
        phone: tenant?.contactPhone || '',
        website: tenant?.website || ''
    })
);

export const selectTenantAddress = createSelector(
    selectTenant,
    (tenant) => ({
        address: tenant?.headquartersAddress || '',
        city: tenant?.headquartersCity || '',
        state: tenant?.headquartersState || '',
        country: tenant?.headquartersCountry || '',
        zipCode: tenant?.headquartersPostalCode || ''
    })
);
