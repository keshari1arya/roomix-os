import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { AppState } from '../../../../../store/app.state';
import * as TransportActions from '../../../../transport/store/transport.actions';
import { TransportType } from '../../../../../api-client/models';

@Component({
    selector: 'app-create-transport-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatDialogModule,
        MaterialModule,
        TranslateModule
    ],
    templateUrl: './create-transport-request-dialog.component.html',
    styleUrls: ['./create-transport-request-dialog.component.scss'],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateTransportRequestDialogComponent {
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<CreateTransportRequestDialogComponent>);

    transportForm: FormGroup;
    transportTypes = [
        { value: TransportType.$1, labelKey: 'TRANSPORT.TYPE.AIRPORT_TRANSFER', icon: 'flight' },
        { value: TransportType.$2, labelKey: 'TRANSPORT.TYPE.LOCAL_TRANSPORTATION', icon: 'local_taxi' },
        { value: TransportType.$3, labelKey: 'TRANSPORT.TYPE.CAR_RENTAL', icon: 'directions_car' },
        { value: TransportType.$4, labelKey: 'TRANSPORT.TYPE.TOUR_EXCURSION', icon: 'tour' }
    ];

    constructor() {
        this.transportForm = this.fb.group({
            transportType: [null, Validators.required],
            pickupLocation: ['', [Validators.required, Validators.maxLength(200)]],
            pickupDateTime: [null, Validators.required],
            dropoffLocation: ['', Validators.maxLength(200)],
            passengerCount: [1, [Validators.required, Validators.min(1), Validators.max(20)]],
            specialRequests: ['', Validators.maxLength(500)]
        });
    }

    onSubmit(): void {
        if (this.transportForm.valid) {
            const formValue = this.transportForm.value;

            // Convert pickupDateTime to ISO string if it's a Date object
            const pickupDateTime = formValue.pickupDateTime instanceof Date
                ? formValue.pickupDateTime.toISOString()
                : formValue.pickupDateTime;

            this.store.dispatch(TransportActions.createTransportRequest({
                request: {
                    ...formValue,
                    pickupDateTime
                }
            }));
            this.dialogRef.close(true);
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }
}
