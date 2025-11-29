import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, Observable, throwError, switchMap, of, BehaviorSubject, filter, take } from 'rxjs';
import { Store } from '@ngrx/store';
import { TokenService } from '../services/token.service';
import { AuthService } from '../services/auth.service';
import * as AuthActions from '../../features/auth/store/auth.actions';
import * as GuestExperienceActions from '../../features/guest-experience/store/guest-experience.actions';

// Global refresh token manager to prevent race conditions
let isRefreshing = false;
let refreshTokenSubject: BehaviorSubject<string | null> = new BehaviorSubject<string | null>(null);

// Token refresh buffer - refresh token if it expires in the next 5 minutes
const TOKEN_REFRESH_BUFFER_MS = 5 * 60 * 1000; // 5 minutes in milliseconds

/**
 * Check if token is expiring soon (within the buffer time)
 */
function isTokenExpiringSoon(tokenService: TokenService): boolean {
    const expiresAt = tokenService.getStoredTokens().expiresAt;
    if (!expiresAt) return true;

    const expirationDate = new Date(expiresAt);
    const now = new Date();
    const timeUntilExpiry = expirationDate.getTime() - now.getTime();

    // Return true if token expires in less than the buffer time or is already expired
    return timeUntilExpiry <= TOKEN_REFRESH_BUFFER_MS;
}

export const AuthInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> => {
    const tokenService = inject(TokenService);
    const store = inject(Store);
    const authService = inject(AuthService);

    // Skip token for auth endpoints
    if (req.url.includes('/auth/') && !req.url.includes('/auth/refresh')) {
        return next(req);
    }

    // Add token to request
    const addToken = (request: HttpRequest<unknown>, token: string): HttpRequest<unknown> => {
        return request.clone({
            setHeaders: {
                Authorization: `Bearer ${token}`
            }
        });
    };

    // Get current access token (unified for both staff and guest)
    const token = tokenService.getAccessToken();
    const refreshToken = tokenService.getRefreshToken();

    if (token) {
        // PROACTIVE TOKEN REFRESH: Check if token is expiring soon (within 5 minutes)
        // and refresh it BEFORE making the request to prevent 401 errors
        if (!tokenService.isGuestUser() && isTokenExpiringSoon(tokenService) && refreshToken && !isRefreshing) {
            isRefreshing = true;
            refreshTokenSubject.next(null);

            return authService.refreshToken().pipe(
                switchMap(tokens => {
                    isRefreshing = false;
                    refreshTokenSubject.next(tokens.accessToken);

                    // Now make the original request with the fresh token
                    const modifiedRequest = addToken(req, tokens.accessToken);
                    return next(modifiedRequest).pipe(
                        catchError((error: HttpErrorResponse) => handleRequestError(error, req, next, addToken, tokenService, store, authService))
                    );
                }),
                catchError(refreshError => {
                    isRefreshing = false;
                    refreshTokenSubject.next(null);
                    // Logout user if proactive refresh fails
                    store.dispatch(AuthActions.logout());
                    return throwError(() => refreshError);
                })
            );
        }

        // If token is still valid or refresh is already in progress, proceed with request
        if (isRefreshing && !isTokenExpiringSoon(tokenService)) {
            // Wait for ongoing refresh to complete
            return refreshTokenSubject.pipe(
                filter(token => token !== null),
                take(1),
                switchMap(token => {
                    const modifiedRequest = addToken(req, token!);
                    return next(modifiedRequest).pipe(
                        catchError((error: HttpErrorResponse) => handleRequestError(error, req, next, addToken, tokenService, store, authService))
                    );
                })
            );
        }

        const modifiedRequest = addToken(req, token);
        return next(modifiedRequest).pipe(
            catchError((error: HttpErrorResponse) => handleRequestError(error, req, next, addToken, tokenService, store, authService))
        );
    }

    return next(req);
};

/**
 * Handle request errors with improved 401 vs 403 distinction
 */
function handleRequestError(
    error: HttpErrorResponse,
    req: HttpRequest<unknown>,
    next: HttpHandlerFn,
    addToken: (request: HttpRequest<unknown>, token: string) => HttpRequest<unknown>,
    tokenService: TokenService,
    store: Store,
    authService: AuthService
): Observable<HttpEvent<unknown>> {
    // Handle 403 Forbidden - Permission denied, do NOT refresh token
    if (error.status === 403) {
        // Just pass through the error, don't try to refresh
        return throwError(() => error);
    }

    // Handle 401 Unauthorized - Could be token expiration or invalid credentials
    if (error.status === 401) {
        // For guest users, handle token expiration with PIN recovery
        if (tokenService.isGuestUser()) {
            const qrCodeData = localStorage.getItem('guest_qr_code_data');
            const isTokenExpired = tokenService.isTokenExpired();

            if (isTokenExpired && qrCodeData) {
                store.dispatch(GuestExperienceActions.requestTokenRefreshWithPin());
                return throwError(() => error);
            } else {
                store.dispatch(AuthActions.logout());
                return throwError(() => error);
            }
        }

        // For staff users, check if this is really a token expiration issue
        const isTokenExpired = tokenService.isTokenExpired();
        const refreshToken = tokenService.getRefreshToken();

        // IMPORTANT: Only attempt refresh if token is actually expired
        // If token is still valid but we got 401, it might be:
        // - Invalid credentials for a specific endpoint
        // - Permission issue that backend incorrectly returned as 401 instead of 403
        // In these cases, DO NOT refresh - just logout to avoid infinite loop
        if (!isTokenExpired) {
            store.dispatch(AuthActions.logout());
            return throwError(() => error);
        }

        // Token is expired and we have refresh token - attempt reactive refresh
        if (refreshToken) {
            if (isRefreshing) {
                // If already refreshing, wait for the new token
                return refreshTokenSubject.pipe(
                    filter(token => token !== null),
                    take(1),
                    switchMap(token => {
                        const newRequest = addToken(req, token!);
                        return next(newRequest);
                    })
                );
            } else {
                // Start refresh process
                isRefreshing = true;
                refreshTokenSubject.next(null);

                return authService.refreshToken().pipe(
                    switchMap(tokens => {
                        isRefreshing = false;
                        refreshTokenSubject.next(tokens.accessToken);

                        // Retry the original request
                        const newRequest = addToken(req, tokens.accessToken);
                        return next(newRequest);
                    }),
                    catchError(refreshError => {
                        isRefreshing = false;
                        refreshTokenSubject.next(null);

                        // Logout user and return original error
                        store.dispatch(AuthActions.logout());
                        return throwError(() => error);
                    })
                );
            }
        } else {
            // No refresh token available
            store.dispatch(AuthActions.logout());
            return throwError(() => error);
        }
    }

    // For all other errors, just pass through
    return throwError(() => error);
}
