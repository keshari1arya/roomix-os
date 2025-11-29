import { Injectable } from '@angular/core';
import { AppointmentStatus } from 'src/app/api-client';

@Injectable({
    providedIn: 'root'
})
export class SpaStatusService {
    /**
     * Gets the display string for an appointment status
     */
    getStatusString(status: AppointmentStatus | undefined): string {
        if (status === undefined) return 'Unknown';
        const statusMap: { [key: number]: string } = {
            [AppointmentStatus.$0]: 'Pending',
            [AppointmentStatus.$1]: 'Confirmed',
            [AppointmentStatus.$2]: 'In Progress',
            [AppointmentStatus.$3]: 'Completed',
            [AppointmentStatus.$4]: 'Cancelled',
        };
        return statusMap[status] || 'Unknown';
    }

    /**
     * Gets the Material color name for an appointment status (for mat-chip)
     */
    getStatusColor(status: AppointmentStatus | undefined): string {
        if (status === undefined) return '';
        if (status === AppointmentStatus.$0) return 'primary'; // Pending
        if (status === AppointmentStatus.$1) return 'accent'; // Confirmed
        if (status === AppointmentStatus.$2) return 'warn'; // InProgress
        if (status === AppointmentStatus.$3) return 'primary'; // Completed
        if (status === AppointmentStatus.$4) return 'warn'; // Cancelled
        return '';
    }

    /**
     * Gets the style object for an appointment status (for custom styling)
     */
    getStatusColorStyle(status: AppointmentStatus | undefined): { backgroundColor: string; color: string } {
        if (status === undefined) {
            return { backgroundColor: 'transparent', color: 'inherit' };
        }
        if (status === AppointmentStatus.$1) { // Confirmed
            return { backgroundColor: 'rgb(93, 135, 255)', color: 'white' };
        } else if (status === AppointmentStatus.$3) { // Completed
            return { backgroundColor: 'rgb(19, 222, 185)', color: 'white' };
        } else if (status === AppointmentStatus.$0) { // Pending
            return { backgroundColor: 'rgb(255, 174, 31)', color: 'white' };
        } else if (status === AppointmentStatus.$4) { // Cancelled
            return { backgroundColor: 'rgb(239, 68, 68)', color: 'white' };
        }
        return { backgroundColor: 'transparent', color: 'inherit' };
    }

    /**
     * Converts a status string to AppointmentStatus enum
     */
    getStatusFromString(statusString: string): AppointmentStatus | undefined {
        switch (statusString) {
            case 'Pending': return AppointmentStatus.$0;
            case 'Confirmed': return AppointmentStatus.$1;
            case 'Completed': return AppointmentStatus.$3;
            case 'Cancelled': return AppointmentStatus.$4;
            default: return undefined;
        }
    }

    /**
     * Gets therapist name or translated "Unassigned" text
     */
    getTherapistName(therapistName: string | undefined): string {
        return therapistName || 'SPA.UNASSIGNED';
    }
}

