import { Component, Inject, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { TablerIconsModule } from 'angular-tabler-icons';
import { TranslateModule } from '@ngx-translate/core';
import { AppointmentResponse } from '../../store/spa.models';
import { AppointmentStatus } from '../../../../api-client/models/appointment-status';
import { SpaStatusService } from '../../services/spa-status.service';
import { HotelDatePipe } from '../../../../pipe/hotel-date.pipe';
import { HotelTimePipe } from '../../../../pipe/hotel-time.pipe';
import { HotelDateTimePipe } from '../../../../pipe/hotel-date-time.pipe';

export interface AppointmentDetailsDialogData {
    appointment: AppointmentResponse;
}

@Component({
    selector: 'app-appointment-details-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        IconModule,
        TablerIconsModule,
        TranslateModule,
        MatDialogModule,
        HotelDatePipe,
        HotelTimePipe,
        HotelDateTimePipe
    ],
    templateUrl: './appointment-details-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppointmentDetailsDialogComponent {
    AppointmentStatus = AppointmentStatus;
    private spaStatusService = inject(SpaStatusService);

    constructor(
        public dialogRef: MatDialogRef<AppointmentDetailsDialogComponent>,
        @Inject(MAT_DIALOG_DATA) public data: AppointmentDetailsDialogData
    ) { }

    get appointment(): AppointmentResponse {
        return this.data.appointment;
    }

    getStatusColor(status: number | undefined): string {
        return this.spaStatusService.getStatusColor(status as AppointmentStatus);
    }

    getStatusText(status: number | undefined): string {
        return this.spaStatusService.getStatusString(status as AppointmentStatus);
    }

    close(): void {
        this.dialogRef.close();
    }
}


