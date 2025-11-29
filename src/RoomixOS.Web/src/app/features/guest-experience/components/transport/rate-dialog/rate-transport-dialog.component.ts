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
    selector: 'app-rate-transport-dialog',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatDialogModule,
        MaterialModule,
        TranslateModule
    ],
    template: `
        <h2 mat-dialog-title>{{ 'TRANSPORT.RATE_SERVICE' | translate }}</h2>

        <mat-dialog-content>
            <form [formGroup]="feedbackForm">
                <!-- Rating -->
                <div class="rating-container">
                    <label>{{ 'TRANSPORT.YOUR_RATING' | translate }}</label>
                    <div class="stars">
                        <button *ngFor="let star of [1,2,3,4,5]"
                                type="button"
                                mat-icon-button
                                (click)="setRating(star)"
                                [class.selected]="star <= (feedbackForm.get('rating')?.value || 0)">
                            <mat-icon>{{ star <= (feedbackForm.get('rating')?.value || 0) ? 'star' : 'star_border' }}</mat-icon>
                        </button>
                    </div>
                    <mat-error *ngIf="feedbackForm.get('rating')?.hasError('required') && feedbackForm.get('rating')?.touched">
                        {{ 'VALIDATION.REQUIRED' | translate }}
                    </mat-error>
                </div>

                <!-- Comments -->
                <mat-form-field appearance="outline" class="full-width">
                    <mat-label>{{ 'TRANSPORT.COMMENTS' | translate }} ({{ 'COMMON.OPTIONAL' | translate }})</mat-label>
                    <textarea matInput formControlName="comments" rows="4" maxlength="1000"></textarea>
                    <mat-hint align="end">{{ feedbackForm.get('comments')?.value?.length || 0 }}/1000</mat-hint>
                </mat-form-field>
            </form>
        </mat-dialog-content>

        <mat-dialog-actions align="end">
            <button mat-button (click)="onCancel()">{{ 'COMMON.CANCEL' | translate }}</button>
            <button mat-raised-button color="primary" (click)="onSubmit()" [disabled]="!feedbackForm.valid">
                {{ 'COMMON.SUBMIT' | translate }}
            </button>
        </mat-dialog-actions>
    `,
    styles: [`
        .rating-container {
            margin-bottom: 20px;

            label {
                display: block;
                margin-bottom: 8px;
                font-weight: 500;
            }

            .stars {
                display: flex;
                gap: 4px;

                button {
                    mat-icon {
                        color: #ccc;
                    }

                    &.selected mat-icon {
                        color: #ffd700;
                    }
                }
            }
        }

        .full-width {
            width: 100%;
        }
    `],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class RateTransportDialogComponent {
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<RateTransportDialogComponent>);

    feedbackForm: FormGroup;

    constructor(@Inject(MAT_DIALOG_DATA) public data: { request: TransportRequestResponse }) {
        this.feedbackForm = this.fb.group({
            rating: [null, [Validators.required, Validators.min(1), Validators.max(5)]],
            comments: ['', Validators.maxLength(1000)]
        });
    }

    setRating(rating: number): void {
        this.feedbackForm.patchValue({ rating });
    }

    onSubmit(): void {
        if (this.feedbackForm.valid) {
            const { rating, comments } = this.feedbackForm.value;
            this.store.dispatch(TransportActions.submitTransportFeedback({
                requestId: this.data.request.id!,
                rating,
                comments
            }));
            this.dialogRef.close(true);
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }
}
