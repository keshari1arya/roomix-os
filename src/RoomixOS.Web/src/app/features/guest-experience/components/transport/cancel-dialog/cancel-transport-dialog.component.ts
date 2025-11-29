import { Component, ChangeDetectionStrategy, Inject, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { AppState } from '../../../../../store/app.state';
import * as TransportActions from '../../../../transport/store/transport.actions';
import { TransportRequestResponse } from '../../../../../api-client/models';

@Component({
    selector: 'app-cancel-transport-dialog',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatDialogModule,
        MaterialModule,
        TranslateModule
    ],
    template: `
        <h2 mat-dialog-title>{{ 'TRANSPORT.CANCEL_REQUEST' | translate }}</h2>

        <mat-dialog-content>
            <p>{{ 'TRANSPORT.CANCEL_CONFIRMATION' | translate }}</p>
            <form [formGroup]="cancelForm">
                <mat-form-field appearance="outline" class="full-width">
                    <mat-label>{{ 'TRANSPORT.CANCELLATION_REASON' | translate }} ({{ 'COMMON.OPTIONAL' | translate }})</mat-label>
                    <textarea matInput formControlName="reason" rows="3" maxlength="500"></textarea>
                    <mat-hint align="end">{{ cancelForm.get('reason')?.value?.length || 0 }}/500</mat-hint>
                </mat-form-field>
            </form>
        </mat-dialog-content>

        <mat-dialog-actions align="end">
            <button mat-button (click)="onCancel()">{{ 'COMMON.NO' | translate }}</button>
            <button mat-raised-button color="warn" (click)="onConfirm()">{{ 'COMMON.YES_CANCEL' | translate }}</button>
        </mat-dialog-actions>
    `,
    styles: [`
        .full-width {
            width: 100%;
            margin-top: 16px;
        }
    `],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CancelTransportDialogComponent {
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<CancelTransportDialogComponent>);

    cancelForm: FormGroup;

    constructor(@Inject(MAT_DIALOG_DATA) public data: { request: TransportRequestResponse }) {
        this.cancelForm = this.fb.group({
            reason: ['', Validators.maxLength(500)]
        });
    }

    onConfirm(): void {
        const reason = this.cancelForm.get('reason')?.value;
        this.store.dispatch(TransportActions.cancelTransportRequest({
            requestId: this.data.request.id!,
            reason
        }));
        this.dialogRef.close(true);
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }
}
