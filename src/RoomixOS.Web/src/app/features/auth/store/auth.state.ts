export interface AuthState {
    // User authentication state
    isAuthenticated: boolean;
    isLoading: boolean;
    error: string | null;

    // User data
    userId: string | null;
    email: string | null;

    // Tokens
    accessToken: string | null;
    refreshToken: string | null;
    expiresAt: string | null;

    // Session management
    returnUrl: string | null;
}

export const initialState: AuthState = {
    isAuthenticated: false,
    isLoading: false,
    error: null,
    userId: null,
    email: null,
    accessToken: null,
    refreshToken: null,
    expiresAt: null,
    returnUrl: null
};
