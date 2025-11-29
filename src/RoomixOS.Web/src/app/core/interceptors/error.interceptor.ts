import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { NotificationService } from '../services/notification.service';
import { extractApiErrorMessage, isNetworkError, isServerError, isClientError } from '../utils/error-handler.util';

export const ErrorInterceptor: HttpInterceptorFn = (req, next) => {
    const notificationService = inject(NotificationService);

    return next(req).pipe(
        catchError((error: HttpErrorResponse) => {
            // Extract meaningful error message using the utility
            const errorMessage = extractApiErrorMessage(error);

            // For non-auth errors, log them and show notification
            if (error.status !== 401) {
                console.error('API Error:', errorMessage, error);

                // Show error alert using notification service
                // Use different durations based on error type
                const duration = isServerError(error) ? 7000 : isClientError(error) ? 5000 : 4000;

                notificationService.error(errorMessage, {
                    duration: duration,
                    closeButton: true,
                    progressBar: true
                });
            } else {
                // For 401 errors, only show notification if token is expired and no refresh token
                // (Auth interceptor handles successful refresh silently)
                console.warn('Authentication error:', errorMessage, error);

                // Check if this is a token expiration case
                const hasRefreshToken = localStorage.getItem('roomix_refresh_token');
                const expiresAt = localStorage.getItem('roomix_expires_at');

                if (expiresAt) {
                    const expirationDate = new Date(expiresAt);
                    const now = new Date();
                    const isTokenExpired = expirationDate <= now;

                    if (isTokenExpired && !hasRefreshToken) {
                        notificationService.warning('Your session has expired. Please login again.', {
                            duration: 4000,
                            closeButton: true,
                            progressBar: true
                        });
                    }
                } else if (!hasRefreshToken) {
                    // No expiration time stored and no refresh token - likely invalid credentials
                    notificationService.warning('Authentication failed. Please login again.', {
                        duration: 4000,
                        closeButton: true,
                        progressBar: true
                    });
                }
                // If refresh token exists and token is expired, auth interceptor will handle it silently
            }

            return throwError(() => new Error(errorMessage));
        })
    );
};
