import { Injectable } from '@angular/core';
import { IndividualConfig, ToastrService } from 'ngx-toastr';
import { ProblemDetails } from '../../api-client/models/problem-details';

export interface NotificationOptions {
    duration?: number;
    enableHtml?: boolean;
    closeButton?: boolean;
    progressBar?: boolean;
}

@Injectable({
    providedIn: 'root'
})
export class NotificationService {
    constructor(
        private toastr: ToastrService
    ) { }

    success(message: string, options: NotificationOptions = {}): void {
        const defaultOptions: NotificationOptions = {
            duration: 3000,
            enableHtml: true,
            closeButton: true,
            progressBar: true
        };

        this.showSuccess(message, { ...defaultOptions, ...options });
    }

    error(message: string, options: NotificationOptions = {}): void {
        const defaultOptions: NotificationOptions = {
            duration: 5000,
            enableHtml: true,
            closeButton: true,
            progressBar: true
        };

        this.showError(message, { ...defaultOptions, ...options });
    }

    warning(message: string, options: NotificationOptions = {}): void {
        const defaultOptions: NotificationOptions = {
            duration: 4000,
            enableHtml: true,
            closeButton: true,
            progressBar: true
        };

        this.showWarning(message, { ...defaultOptions, ...options });
    }

    info(message: string, options: NotificationOptions = {}): void {
        const defaultOptions: NotificationOptions = {
            duration: 3000,
            enableHtml: true,
            closeButton: true,
            progressBar: true
        };

        this.showInfo(message, { ...defaultOptions, ...options });
    }

    private showSuccess(message: string, options: NotificationOptions): void {
        const config: Partial<IndividualConfig> = {
            timeOut: options.duration,
            enableHtml: options.enableHtml,
            closeButton: options.closeButton,
            progressBar: options.progressBar
        };
        this.toastr.success(message, 'Success', config);
    }

    private showError(message: string, options: NotificationOptions): void {
        const config: Partial<IndividualConfig> = {
            timeOut: options.duration,
            enableHtml: options.enableHtml,
            closeButton: options.closeButton,
            progressBar: options.progressBar
        };
        this.toastr.error(message, 'Error', config);
    }

    private showWarning(message: string, options: NotificationOptions): void {
        const config: Partial<IndividualConfig> = {
            timeOut: options.duration,
            enableHtml: options.enableHtml,
            closeButton: options.closeButton,
            progressBar: options.progressBar
        };
        this.toastr.warning(message, 'Warning', config);
    }

    private showInfo(message: string, options: NotificationOptions): void {
        const config: Partial<IndividualConfig> = {
            timeOut: options.duration,
            enableHtml: options.enableHtml,
            closeButton: options.closeButton,
            progressBar: options.progressBar
        };
        this.toastr.info(message, 'Info', config);
    }

    // Method to show API error messages
    showApiError(error: ProblemDetails | string | { errorMessage?: string; message?: string }): void {
        let message = 'COMMON.ERRORS.UNKNOWN_ERROR';

        if (typeof error === 'object' && error?.errorMessage) {
            message = error.errorMessage;
        } else if (typeof error === 'object' && error?.message) {
            message = error.message;
        } else if (typeof error === 'string') {
            message = error;
        }

        this.error(message);
    }
}
