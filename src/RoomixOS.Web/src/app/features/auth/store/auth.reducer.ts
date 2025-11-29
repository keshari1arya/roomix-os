import { createReducer, on } from '@ngrx/store';
import * as AuthActions from './auth.actions';
import { initialState } from './auth.state';

export const authReducer = createReducer(
    initialState,

    // Login
    on(AuthActions.login, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(AuthActions.loginSuccess, (state, { accessToken, refreshToken, userId, email, expiresAt }) => ({
        ...state,
        isAuthenticated: true,
        isLoading: false,
        error: null,
        accessToken,
        refreshToken,
        userId,
        email,
        expiresAt
    })),

    on(AuthActions.loginFailure, (state, { error }) => ({
        ...state,
        isAuthenticated: false,
        isLoading: false,
        error,
        accessToken: null,
        refreshToken: null,
        userId: null,
        email: null,
        expiresAt: null
    })),

    // Guest Login
    on(AuthActions.guestLogin, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(AuthActions.guestLoginSuccess, (state, { accessToken, refreshToken, userId, email, expiresAt }) => ({
        ...state,
        isAuthenticated: true,
        isLoading: false,
        error: null,
        accessToken,
        refreshToken,
        userId,
        email,
        expiresAt
    })),

    on(AuthActions.guestLoginFailure, (state, { error }) => ({
        ...state,
        isAuthenticated: false,
        isLoading: false,
        error,
        accessToken: null,
        refreshToken: null,
        userId: null,
        email: null,
        expiresAt: null
    })),

    // Forgot Password
    on(AuthActions.forgotPassword, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(AuthActions.forgotPasswordSuccess, (state) => ({
        ...state,
        isLoading: false,
        error: null
    })),

    on(AuthActions.forgotPasswordFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    // Token Refresh
    on(AuthActions.refreshToken, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(AuthActions.refreshTokenSuccess, (state, { accessToken, refreshToken, expiresAt }) => ({
        ...state,
        isLoading: false,
        error: null,
        accessToken,
        refreshToken,
        expiresAt
    })),

    on(AuthActions.refreshTokenFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error,
        accessToken: null,
        refreshToken: null,
        expiresAt: null
    })),

    // Logout
    on(AuthActions.logout, (state) => ({
        ...state,
        isLoading: true
    })),

    on(AuthActions.logoutSuccess, (state) => ({
        ...initialState
    })),

    // Navigation
    on(AuthActions.navigateAfterLogin, (state, { returnUrl }) => ({
        ...state,
        returnUrl: returnUrl || null
    })),

    // Clear Error
    on(AuthActions.clearError, (state) => ({
        ...state,
        error: null
    })),

    on(AuthActions.clearAuthError, (state) => ({
        ...state,
        error: null
    })),

    // Register
    on(AuthActions.register, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(AuthActions.registerSuccess, (state) => ({
        ...state,
        isLoading: false,
        error: null
    })),

    on(AuthActions.registerFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    // Auto Login
    on(AuthActions.autoLogin, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(AuthActions.autoLoginSuccess, (state, { accessToken, refreshToken, userId, email, expiresAt }) => ({
        ...state,
        isAuthenticated: true,
        isLoading: false,
        error: null,
        accessToken,
        refreshToken,
        userId,
        email,
        expiresAt
    })),

    on(AuthActions.autoLoginFailure, (state) => ({
        ...state,
        isAuthenticated: false,
        isLoading: false,
        accessToken: null,
        refreshToken: null,
        userId: null,
        email: null,
        expiresAt: null
    })),

      // Change Password
  on(AuthActions.changePassword, (state) => ({
    ...state,
    isLoading: true,
    error: null,
  })),

  on(AuthActions.changePasswordSuccess, (state, { message }) => ({
    ...state,
    isLoading: false,
    error: null,
  })),

  on(AuthActions.changePasswordFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error,
  }))
);
