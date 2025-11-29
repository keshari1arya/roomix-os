import { createSelector } from '@ngrx/store';
import { AppState } from '../../../store/app.state';
import { AuthState } from './auth.state';

// Basic state selectors
export const selectIsAuthenticated = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.isAuthenticated
);

export const selectIsLoading = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.isLoading
);

export const selectError = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.error
);

// User data selectors
export const selectUserId = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.userId
);

export const selectEmail = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.email
);

// Token selectors
export const selectAccessToken = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.accessToken
);

export const selectRefreshToken = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.refreshToken
);

export const selectExpiresAt = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.expiresAt
);

// Navigation selectors
export const selectReturnUrl = createSelector(
    (state: AppState) => state.auth,
    (authState: AuthState) => authState.returnUrl
);

// Computed selectors
export const selectHasValidToken = createSelector(
    selectAccessToken,
    selectExpiresAt,
    (token, expiresAt) => {
        if (!token || !expiresAt) return false;

        const expirationDate = new Date(expiresAt);
        const now = new Date();

        return expirationDate > now;
    }
);

export const selectIsTokenExpired = createSelector(
    selectHasValidToken,
    (hasValidToken) => !hasValidToken
);

// User object selector (for backward compatibility)
export const selectCurrentUser = createSelector(
    selectUserId,
    selectEmail,
    (userId, email) => userId && email ? { id: userId, email } : null
);
