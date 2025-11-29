import { Component, ChangeDetectionStrategy, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MaterialModule } from '../../../../../material.module';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { LaundryService } from '../../../../../api-client/services';
import { LaundryRequestResponse, CancelLaundryRequestRequest } from '../../../../../api-client/models';
import { TokenService } from '../../../../../core/services/token.service';
import { NotificationService } from '../../../../../core/services/notification.service';

export interface CancelLaundryRequestDialogData {
    request: LaundryRequestResponse;
}

@Component({
    selector: 'app-cancel-laundry-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        ReactiveFormsModule
    ],
    template: `
        <h2 mat-dialog-title>Cancel Laundry Request</h2>
        <mat-dialog-content>
            <p class="m-b-16">Are you sure you want to cancel this laundry request?</p>
            <form [formGroup]="cancelForm">
                <mat-form-field appearance="outline" class="w-100">
                    <mat-label>Reason for Cancellation</mat-label>
                    <textarea matInput formControlName="reason" rows="3" required></textarea>
                    <mat-error *ngIf="cancelForm.get('reason')?.hasError('required')">
                        Reason is required
                    </mat-error>
                </mat-form-field>
            </form>
        </mat-dialog-content>
        <mat-dialog-actions align="end">
            <button mat-button (click)="onCancel()" [disabled]="loading">Cancel</button>
            <button mat-raised-button color="warn" (click)="onSubmit()" [disabled]="cancelForm.invalid || loading">
                <mat-spinner diameter="20" *ngIf="loading" class="m-r-8"></mat-spinner>
                Cancel Request
            </button>
        </mat-dialog-actions>
    `
})
export class CancelLaundryRequestDialogComponent {
    cancelForm: FormGroup;
    loading = false;

    constructor(
        private fb: FormBuilder,
        private dialogRef: MatDialogRef<CancelLaundryRequestDialogComponent>,
        @Inject(MAT_DIALOG_DATA) public data: CancelLaundryRequestDialogData,
        private tokenService: TokenService,
        private laundryService: LaundryService,
        private notificationService: NotificationService
    ) {
        this.cancelForm = this.fb.group({
            reason: ['', [Validators.required, Validators.maxLength(500)]]
        });
    }

    onSubmit(): void {
        if (this.cancelForm.valid && this.data?.request) {
            const hotelId = this.tokenService.getHotelId();
            if (!hotelId) {
                this.notificationService.error('Guest session not found. Please log in again.');
                return;
            }

            this.loading = true;
            const cancelRequest: CancelLaundryRequestRequest = {
                reason: this.cancelForm.value.reason
            };

            this.laundryService.apiHotelsHotelIdLaundryRequestsRequestIdCancelPost({
                hotelId: hotelId,
                requestId: String(this.data.request.id),
                body: cancelRequest
            }).subscribe({
                next: () => {
                    this.notificationService.success('Laundry request cancelled successfully');
                    this.dialogRef.close(true);
                },
                error: (error) => {
                    this.notificationService.error(error.message || 'Failed to cancel request');
                    this.loading = false;
                }
            });
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }
}

