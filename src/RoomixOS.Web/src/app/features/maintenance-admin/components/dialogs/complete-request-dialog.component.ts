import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import * as MaintenanceAdminActions from '../../store/maintenance-admin.actions';
import * as MaintenanceAdminSelectors from '../../store/maintenance-admin.selectors';

export interface CompleteRequestDialogData {
  hotelId: string;
  requestId: string;
  estimatedDurationMinutes?: number;
}

@Component({
  selector: 'app-complete-request-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>Complete Maintenance Request</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Actual Duration (minutes)</mat-label>
          <input matInput type="number" formControlName="actualDurationMinutes"
                 placeholder="e.g., 45" min="1">
          <mat-hint *ngIf="data.estimatedDurationMinutes">
            Estimated: {{ data.estimatedDurationMinutes }} minutes
          </mat-hint>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Completion Notes</mat-label>
          <textarea matInput formControlName="completionNotes" rows="3"
                    placeholder="What was done to fix the issue..."></textarea>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Resolution Details</mat-label>
          <textarea matInput formControlName="resolutionDetails" rows="3"
                    placeholder="How the issue was resolved..."></textarea>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onComplete()" [disabled]="loading$ | async">
        Complete Request
      </button>
    </mat-dialog-actions>

    <style>
      .full-width {
        width: 100%;
        margin-bottom: 16px;
      }

      mat-dialog-content {
        min-width: 400px;
        padding-top: 16px;
      }
    </style>
  `
})
export class CompleteRequestDialogComponent implements OnInit {
  form: FormGroup;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<CompleteRequestDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: CompleteRequestDialogData
  ) {
    this.form = this.fb.group({
      actualDurationMinutes: [data.estimatedDurationMinutes || null],
      completionNotes: [''],
      resolutionDetails: ['']
    });

    this.loading$ = this.store.select(MaintenanceAdminSelectors.selectLoading);
  }

  ngOnInit(): void {
  }

  onComplete(): void {
    this.store.dispatch(MaintenanceAdminActions.completeRequest({
      hotelId: this.data.hotelId,
      requestId: this.data.requestId,
      completionNotes: this.form.value.completionNotes || null,
      resolutionDetails: this.form.value.resolutionDetails || null,
      actualDurationMinutes: this.form.value.actualDurationMinutes || null
    }));
    this.dialogRef.close(true);
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}

