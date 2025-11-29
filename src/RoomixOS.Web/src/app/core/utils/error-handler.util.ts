/**
 * Utility functions for handling API errors and extracting meaningful error messages
 */

export interface ApiErrorResponse {
    error?: string;
    message?: string;
    detail?: string;
    title?: string;
    validationErrors?: string[];
    errorCode?: string;
    status?: number;
}

export interface ProblemDetails {
    type?: string;
    title?: string;
    status?: number;
    detail?: string;
    instance?: string;
    errors?: { [key: string]: string[] };
}

export interface HttpErrorResponse {
    error?: ApiErrorResponse | ProblemDetails | string;
    status?: number;
    message?: string;
}

export type ApiError = HttpErrorResponse | Error | string | null | undefined;

/**
 * Extracts a user-friendly error message from various API error response formats
 * @param error - The error object from HTTP response
 * @returns A user-friendly error message
 */
export function extractApiErrorMessage(error: ApiError): string {
    // Handle null/undefined error
    if (!error) {
        return 'An unexpected error occurred';
    }

    // Handle string errors
    if (typeof error === 'string') {
        return error;
    }

    // Handle Error objects
    if (error instanceof Error) {
        return error.message;
    }

    // Handle HTTP error responses
    if (error && typeof error === 'object' && 'error' in error && error.error) {
        const apiError = error.error as ApiErrorResponse | ProblemDetails;

        // Check for ProblemDetails format (ASP.NET Core standard)
        if ('detail' in apiError && apiError.detail) {
            return apiError.detail;
        }

        // Check for custom API error format (Result class)
        if ('error' in apiError && apiError.error) {
            return apiError.error;
        }

        // Check for standard message field (ApiErrorResponse)
        if ('message' in apiError && apiError.message) {
            return apiError.message;
        }

        // Check for title field (ProblemDetails)
        if ('title' in apiError && apiError.title) {
            return apiError.title;
        }

        // Check for validation errors (ApiErrorResponse)
        if ('validationErrors' in apiError && apiError.validationErrors && apiError.validationErrors.length > 0) {
            return apiError.validationErrors.join(', ');
        }

        // Check for errors object (ModelState validation)
        if ('errors' in apiError && apiError.errors) {
            const errorMessages: string[] = [];
            Object.values(apiError.errors).forEach(errors => {
                if (Array.isArray(errors)) {
                    errorMessages.push(...errors);
                }
            });
            if (errorMessages.length > 0) {
                return errorMessages.join(', ');
            }
        }
    }

    // Handle network errors
    if (error && typeof error === 'object' && 'status' in error && error.status === 0) {
        return 'Network error. Please check your internet connection and try again.';
    }

    // Handle HTTP status codes with generic messages
    if (error && typeof error === 'object' && 'status' in error && error.status) {
        const httpError = error as HttpErrorResponse;
        switch (httpError.status) {
            case 400:
                return 'Bad request. Please check your input and try again.';
            case 401:
                return 'Unauthorized access. Please login again.';
            case 403:
                return 'Access forbidden. You do not have permission to perform this action.';
            case 404:
                return 'Resource not found.';
            case 409:
                return 'Conflict occurred. The resource may have been modified by another user.';
            case 422:
                return 'Validation failed. Please check your input.';
            case 500:
                return 'Internal server error. Please try again later.';
            case 502:
                return 'Bad gateway. The server is temporarily unavailable.';
            case 503:
                return 'Service unavailable. Please try again later.';
            default:
                return `Error ${httpError.status}. Please try again.`;
        }
    }

    // Fallback to error message or generic message
    return (error && typeof error === 'object' && 'message' in error && error.message) || 'An unexpected error occurred';
}

/**
 * Extracts validation errors from API response
 * @param error - The error object from HTTP response
 * @returns Array of validation error messages
 */
export function extractValidationErrors(error: ApiError): string[] {
    if (!error || typeof error !== 'object' || !('error' in error) || !error.error) {
        return [];
    }

    const apiError = error.error as ApiErrorResponse | ProblemDetails;

    // Check for validation errors array (ApiErrorResponse)
    if ('validationErrors' in apiError && apiError.validationErrors && Array.isArray(apiError.validationErrors)) {
        return apiError.validationErrors;
    }

    // Check for errors object (ModelState validation)
    if ('errors' in apiError && apiError.errors) {
        const errorMessages: string[] = [];
        Object.entries(apiError.errors).forEach(([field, errors]) => {
            if (Array.isArray(errors)) {
                errors.forEach(errorMsg => {
                    errorMessages.push(`${field}: ${errorMsg}`);
                });
            }
        });
        return errorMessages;
    }

    return [];
}

/**
 * Determines if the error is a validation error
 * @param error - The error object from HTTP response
 * @returns True if the error is a validation error
 */
export function isValidationError(error: ApiError): boolean {
    if (!error || typeof error !== 'object') return false;
    
    const httpError = 'status' in error ? error as HttpErrorResponse : null;
    if (!httpError) return false;
    
    const status = httpError.status;
    if (!status) return false;
    
    if (status === 422) return true;
    
    if (status === 400) {
        const hasExtractedValidationErrors = extractValidationErrors(error).length > 0;
        const hasApiValidationErrors = httpError.error && 
                                      typeof httpError.error === 'object' && 
                                      'validationErrors' in httpError.error && 
                                      Array.isArray((httpError.error as ApiErrorResponse).validationErrors) && 
                                      (httpError.error as ApiErrorResponse).validationErrors!.length > 0;
        
        return hasExtractedValidationErrors || Boolean(hasApiValidationErrors);
    }
    
    return false;
}

/**
 * Determines if the error is a network error
 * @param error - The error object from HTTP response
 * @returns True if the error is a network error
 */
export function isNetworkError(error: ApiError): boolean {
    if (!error || typeof error !== 'object') return !navigator.onLine;
    
    const httpError = 'status' in error ? error as HttpErrorResponse : null;
    return (httpError?.status === 0) || !navigator.onLine;
}

/**
 * Determines if the error is a server error (5xx)
 * @param error - The error object from HTTP response
 * @returns True if the error is a server error
 */
export function isServerError(error: ApiError): boolean {
    if (!error || typeof error !== 'object') return false;
    
    const httpError = 'status' in error ? error as HttpErrorResponse : null;
    return (httpError?.status || 0) >= 500 && (httpError?.status || 0) < 600;
}

/**
 * Determines if the error is a client error (4xx)
 * @param error - The error object from HTTP response
 * @returns True if the error is a client error
 */
export function isClientError(error: ApiError): boolean {
    if (!error || typeof error !== 'object') return false;
    
    const httpError = 'status' in error ? error as HttpErrorResponse : null;
    return (httpError?.status || 0) >= 400 && (httpError?.status || 0) < 500;
}
