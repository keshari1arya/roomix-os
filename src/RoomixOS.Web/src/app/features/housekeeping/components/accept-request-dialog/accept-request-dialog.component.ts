import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { RequestType, RequestPriority } from '../../store/housekeeping.state';
import { HousekeepingRequestResponse } from 'src/app/api-client';

export interface AcceptRequestDialogData {
    request: HousekeepingRequestResponse;
    onAccept: () => void;
}

@Component({
    selector: 'app-accept-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MatButtonModule,
        MatIconModule,
        MatChipsModule,
        MatProgressSpinnerModule,
        MatDialogModule
    ],
    templateUrl: './accept-request-dialog.component.html'
})
export class AcceptRequestDialogComponent {
    dialogRef = inject(MatDialogRef<AcceptRequestDialogComponent>);
    data = inject<AcceptRequestDialogData>(<any>undefined);
    loading = false;

    constructor() {
        // Access data from dialog injection
    }

    onAccept(): void {
        this.loading = true;
        if (this.data?.onAccept) {
            this.data.onAccept();
        }
        this.dialogRef.close(true);
    }

    onDismiss(): void {
        this.dialogRef.close(false);
    }

    getRequestTypeLabel(type: RequestType | undefined): string {
        switch (type) {
            case RequestType.$1: return 'Cleaning';
            case RequestType.$2: return 'Amenity';
            default: return 'Unknown';
        }
    }

    getRequestTypeColor(type: RequestType | undefined): string {
        switch (type) {
            case RequestType.$1: return 'primary';
            case RequestType.$2: return 'accent';
            default: return 'default';
        }
    }

    getRequestIcon(type: RequestType | undefined): string {
        switch (type) {
            case RequestType.$1: return 'cleaning_services';
            case RequestType.$2: return 'room_service';
            default: return 'help';
        }
    }

    getPriorityLabel(priority: RequestPriority | undefined): string {
        switch (priority) {
            case RequestPriority.$1: return 'Low';
            case RequestPriority.$2: return 'Normal';
            case RequestPriority.$3: return 'High';
            case RequestPriority.$4: return 'Emergency';
            default: return 'Unknown';
        }
    }

    getPriorityColor(priority: RequestPriority | undefined): string {
        switch (priority) {
            case RequestPriority.$1: return 'default';
            case RequestPriority.$2: return 'primary';
            case RequestPriority.$3: return 'warn';
            case RequestPriority.$4: return 'warn';
            default: return 'default';
        }
    }

    getRequestDetails(request: HousekeepingRequestResponse): string {
        // Show notes if available, otherwise show type
        if (request.notes) {
            return request.notes;
        }
        return '';
    }
}

