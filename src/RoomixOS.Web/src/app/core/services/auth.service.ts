import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, throwError, of } from 'rxjs';
import { catchError, map, tap, take } from 'rxjs/operators';

import { AuthService as ApiAuthService } from '../../api-client/services/auth.service';
import { NotificationService } from './notification.service';
import { TokenService } from './token.service';
// Removed unused service imports
import { LoginRequest, LoginResponse, RegisterUserRequest } from 'src/app/api-client/models';

export interface User {
    id: string;
    email: string;
    roles: string[];
    tenantId: string;
}

export interface AuthTokens {
    accessToken: string;
    refreshToken: string;
    expiresAt: string;
}

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private currentUserSubject = new BehaviorSubject<User | null>(null);
    private accessTokenSubject = new BehaviorSubject<string | null>(null);
    private refreshTokenSubject = new BehaviorSubject<string | null>(null);

    public currentUser$ = this.currentUserSubject.asObservable();
    public accessToken$ = this.accessTokenSubject.asObservable();
    public refreshToken$ = this.refreshTokenSubject.asObservable();
    public isAuthenticated$ = this.accessTokenSubject.asObservable().pipe(
        map(token => !!token && !!this.currentUserSubject.value)
    );

    constructor(
        private apiAuthService: ApiAuthService,
        private notificationService: NotificationService,
        private tokenService: TokenService,
        // Removed unused service dependencies
    ) {
        this.initializeFromStorage();
    }

    // Change password
    changePassword(currentPassword: string, newPassword: string, confirmNewPassword: string): Observable<void> {
        return this.apiAuthService.apiAuthChangePasswordPost({
            body: {
                currentPassword,
                newPassword,
                confirmNewPassword
            }
        }).pipe(
            catchError(error => {
                this.notificationService.showApiError(error);
                return throwError(() => error);
            })
        );
    }

    // Initialize service from localStorage
    private initializeFromStorage(): void {
        const storedTokens = this.tokenService.getStoredTokens();

        if (storedTokens.accessToken && storedTokens.refreshToken && storedTokens.userId && storedTokens.email && storedTokens.expiresAt) {
            // Check if token is still valid
            const expirationDate = new Date(storedTokens.expiresAt);
            const now = new Date();

            if (expirationDate > now) {
                this.accessTokenSubject.next(storedTokens.accessToken);
                this.refreshTokenSubject.next(storedTokens.refreshToken);
                this.currentUserSubject.next({
                    id: storedTokens.userId,
                    email: storedTokens.email,
                    roles: storedTokens.userRoles || ['User'], // Use stored roles or default
                    tenantId: storedTokens.tenantId || 'default'
                });
            } else {
                // Token expired, clear storage
                this.tokenService.clearTokens();
            }
        }
    }

    // Login method
    login(email: string, password: string, tenantId?: string): Observable<LoginResponse> {
        const request: LoginRequest = {
            email,
            password
        };

        return this.apiAuthService.apiAuthLoginPost({ body: request }).pipe(
            map(response => {
                // Handle successful login to store tokens and update state
                this.handleSuccessfulLogin(response);
                return response;
            }),
            catchError(error => {
                this.notificationService.showApiError(error);
                return throwError(() => error);
            })
        );
    }

    // Guest login method
    guestLogin(email: string, tenantId?: string): Observable<LoginResponse> {
        // For guest login, we might need a different endpoint or use the same login endpoint
        // This is a placeholder - adjust based on your API
        const request: LoginRequest = {
            email,
            password: 'guest' // Placeholder
        };

        return this.apiAuthService.apiAuthLoginPost({ body: request }).pipe(
            tap(response => {
                // Check if we have the essential tokens and email
                if (response.accessToken && response.refreshToken && response.user?.email) {
                    this.handleSuccessfulLogin(response);
                } else {
                    throw new Error('Guest login failed');
                }
            }),
            catchError(error => {
                this.notificationService.showApiError(error);
                return throwError(() => error);
            })
        );
    }

    // Handle successful login
    private handleSuccessfulLogin(response: LoginResponse): void {
        if (response.accessToken && response.refreshToken && response.user?.email) {
            // Generate userId from email if not provided by API
            const userId = response.user.id || this.generateUserIdFromEmail(response.user.email);

            // Extract roles from response
            const userRoles = response.user.roles?.map(role => role.name).filter((name): name is string => name !== null) || ['User'];
            const tenantId = response.user.tenantId || 'default';

            // Store tokens and user data using TokenService
            this.tokenService.storeAuthData({
                accessToken: response.accessToken,
                refreshToken: response.refreshToken,
                userId: userId,
                email: response.user.email,
                expiresAt: response.expiresAt || this.generateDefaultExpiry(),
                userRoles: userRoles,
                tenantId: tenantId
            });

            // Update subjects
            this.accessTokenSubject.next(response.accessToken);
            this.refreshTokenSubject.next(response.refreshToken);
            this.currentUserSubject.next({
                id: userId,
                email: response.user.email,
                roles: userRoles,
                tenantId: tenantId
            });

            console.log('Auth Service: Login successful, stored roles:', userRoles);

            // User preferences and hotels will be loaded by app initialization

            // Show success notification
            this.notificationService.success('NOTIFICATIONS.LOGIN_SUCCESS');
        }
    }

    // Generate default expiry if not provided by API
    private generateDefaultExpiry(): string {
        const expiryDate = new Date();
        expiryDate.setHours(expiryDate.getHours() + 24); // 24 hours from now
        return expiryDate.toISOString();
    }

    // Generate userId from email if not provided by API
    private generateUserIdFromEmail(email: string): string {
        // Create a simple hash-based ID from email
        let hash = 0;
        for (let i = 0; i < email.length; i++) {
            const char = email.charCodeAt(i);
            hash = ((hash << 5) - hash) + char;
            hash = hash & hash; // Convert to 32-bit integer
        }
        return Math.abs(hash).toString();
    }

    // Refresh token
    refreshToken(): Observable<AuthTokens> {
        const refreshToken = this.tokenService.getRefreshToken();

        if (!refreshToken) {
            return throwError(() => new Error('No refresh token available'));
        }

        return this.apiAuthService.apiAuthRefreshPost({ body: { refreshToken } }).pipe(
            map(response => {
                if (response.accessToken && response.refreshToken && response.expiresAt) {
                    // Update stored tokens using TokenService
                    this.tokenService.storeAuthData({
                        accessToken: response.accessToken,
                        refreshToken: response.refreshToken,
                        userId: this.currentUserSubject.value?.id || '',
                        email: this.currentUserSubject.value?.email || '',
                        expiresAt: response.expiresAt,
                        userRoles: this.currentUserSubject.value?.roles,
                        tenantId: this.currentUserSubject.value?.tenantId
                    });

                    // Update subjects
                    this.accessTokenSubject.next(response.accessToken);
                    this.refreshTokenSubject.next(response.refreshToken);

                    return {
                        accessToken: response.accessToken,
                        refreshToken: response.refreshToken,
                        expiresAt: response.expiresAt
                    };
                } else {
                    throw new Error('Invalid refresh response');
                }
            }),
            catchError(error => {
                // If refresh fails, logout user
                this.logout();
                return throwError(() => error);
            })
        );
    }

    // App initialization will handle loading user preferences and hotels

    // Check authentication status
    checkAuthStatus(): Observable<boolean> {
        return of(this.isAuthenticated);
    }

    // Logout
    logout(): void {
        // Clear all localStorage data
        this.tokenService.clearAllLocalStorage();

        // Clear subjects
        this.currentUserSubject.next(null);
        this.accessTokenSubject.next(null);
        this.refreshTokenSubject.next(null);

        // Show logout notification
        this.notificationService.info('NOTIFICATIONS.LOGOUT_SUCCESS');
    }

    // Check if user is authenticated
    get isAuthenticated(): boolean {
        return !!this.accessTokenSubject.value && !!this.currentUserSubject.value;
    }

    // Get current user
    get currentUser(): User | null {
        return this.currentUserSubject.value;
    }

    // Get access token
    get accessToken(): string | null {
        return this.accessTokenSubject.value;
    }

    // Get refresh token value
    get refreshTokenValue(): string | null {
        return this.refreshTokenSubject.value;
    }

    // Check if user has specific role
    hasRole(role: string): boolean {
        const user = this.currentUserSubject.value;
        return user ? user.roles.includes(role) : false;
    }

    // Check if user has any of the specified roles
    hasAnyRole(roles: string[]): boolean {
        const user = this.currentUserSubject.value;
        return user ? roles.some(role => user.roles.includes(role)) : false;
    }

    // Get stored tokens for auto-login check
    getStoredTokens(): { accessToken: string | null; refreshToken: string | null; userId: string | null; email: string | null; expiresAt: string | null } {
        return this.tokenService.getStoredTokens();
    }

    /**
     * Register a new user
     */
    register(email: string, firstName: string, lastName: string, password: string): Observable<any> {
        const request: RegisterUserRequest = {
            email,
            firstName,
            lastName,
            password,
            confirmPassword: password
        };

        return this.apiAuthService.apiAuthRegisterPost({ body: request }).pipe(
            map(() => ({ success: true })),
            catchError((error) => {
                console.error('Registration failed:', error);
                throw error;
            })
        );
    }
}
