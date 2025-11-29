import { createAction, props } from '@ngrx/store';

// Login Actions
export const login = createAction(
    '[Auth] Login',
    props<{ email: string; password: string; tenantId?: string }>()
);

export const loginSuccess = createAction(
    '[Auth] Login Success',
    props<{
        accessToken: string;
        refreshToken: string;
        userId: string;
        email: string;
        expiresAt: string;
    }>()
);

export const loginFailure = createAction(
    '[Auth] Login Failure',
    props<{ error: string }>()
);

// Guest Login Actions
export const guestLogin = createAction(
    '[Auth] Guest Login',
    props<{ email: string; tenantId?: string }>()
);

export const guestLoginSuccess = createAction(
    '[Auth] Guest Login Success',
    props<{
        accessToken: string;
        refreshToken: string;
        userId: string;
        email: string;
        expiresAt: string;
    }>()
);

export const guestLoginFailure = createAction(
    '[Auth] Guest Login Failure',
    props<{ error: string }>()
);

// Forgot Password Actions
export const forgotPassword = createAction(
    '[Auth] Forgot Password',
    props<{ email: string; tenantId?: string }>()
);

export const forgotPasswordSuccess = createAction(
    '[Auth] Forgot Password Success'
);

export const forgotPasswordFailure = createAction(
    '[Auth] Forgot Password Failure',
    props<{ error: string }>()
);

// Token Refresh Actions
export const refreshToken = createAction('[Auth] Refresh Token');

export const refreshTokenSuccess = createAction(
    '[Auth] Refresh Token Success',
    props<{
        accessToken: string;
        refreshToken: string;
        expiresAt: string;
    }>()
);

export const refreshTokenFailure = createAction(
    '[Auth] Refresh Token Failure',
    props<{ error: string }>()
);

// Logout Actions
export const logout = createAction('[Auth] Logout');

export const logoutSuccess = createAction('[Auth] Logout Success');

// Navigation Actions
export const navigateAfterLogin = createAction(
    '[Auth] Navigate After Login',
    props<{ returnUrl?: string }>()
);

// Clear Error Action
export const clearError = createAction('[Auth] Clear Error');
export const clearAuthError = createAction('[Auth] Clear Auth Error');

// Register Actions
export const register = createAction(
    '[Auth] Register',
    props<{ email: string; firstName: string; lastName: string; password: string }>()
);

export const registerSuccess = createAction(
    '[Auth] Register Success',
    props<{ message: string }>()
);

export const registerFailure = createAction(
    '[Auth] Register Failure',
    props<{ error: string }>()
);

// Auto Login Actions (for session persistence)
export const autoLogin = createAction('[Auth] Auto Login');

export const autoLoginSuccess = createAction(
    '[Auth] Auto Login Success',
    props<{
        accessToken: string;
        refreshToken: string;
        userId: string;
        email: string;
        expiresAt: string;
    }>()
);

export const autoLoginFailure = createAction('[Auth] Auto Login Failure');

//change password

// Change Password Actions
export const changePassword = createAction(
    "[Auth] Change Password",
    props<{
      currentPassword: string;
      newPassword: string;
      confirmNewPassword: string;
    }>()
  );
  
  export const changePasswordSuccess = createAction(
    "[Auth] Change Password Success",
    props<{ message: string }>()
  );
  
  export const changePasswordFailure = createAction(
    "[Auth] Change Password Failure",
    props<{ error: string }>()
  );