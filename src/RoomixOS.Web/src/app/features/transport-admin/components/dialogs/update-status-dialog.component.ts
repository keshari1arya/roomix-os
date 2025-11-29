import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import * as TransportAdminActions from '../../store/transport-admin.actions';
import * as TransportAdminSelectors from '../../store/transport-admin.selectors';
import { TransportStatus } from 'src/app/api-client/models';

export interface UpdateStatusDialogData {
  hotelId: string;
  requestId: string;
  currentStatus: TransportStatus;
  action: 'start' | 'update';
}

@Component({
  selector: 'app-update-status-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>{{ getTitle() }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Vehicle Type</mat-label>
          <mat-select formControlName="vehicleType">
            <mat-option value="Sedan">Sedan</mat-option>
            <mat-option value="SUV">SUV</mat-option>
            <mat-option value="Van">Van</mat-option>
            <mat-option value="Limousine">Limousine</mat-option>
            <mat-option value="Bus">Bus</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Vehicle Number</mat-label>
          <input matInput formControlName="vehicleNumber" placeholder="e.g., ABC-1234">
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Driver Notes</mat-label>
          <textarea matInput formControlName="driverNotes" rows="3"
                    placeholder="Add any notes about the trip..."></textarea>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onUpdate()" [disabled]="loading$ | async">
        {{ data.action === 'start' ? 'Start Trip' : 'Update' }}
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
export class UpdateStatusDialogComponent {
  form: FormGroup;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<UpdateStatusDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: UpdateStatusDialogData
  ) {
    this.form = this.fb.group({
      vehicleType: [''],
      vehicleNumber: [''],
      driverNotes: ['']
    });

    this.loading$ = this.store.select(TransportAdminSelectors.selectLoading);
  }

  getTitle(): string {
    return this.data.action === 'start' ? 'Start Trip' : 'Update Status';
  }

  onUpdate(): void {
    const newStatus = this.data.action === 'start'
      ? TransportStatus.$3  // InProgress
      : this.data.currentStatus;

    this.store.dispatch(TransportAdminActions.updateRequestStatus({
      hotelId: this.data.hotelId,
      requestId: this.data.requestId,
      request: {
        status: newStatus,
        vehicleType: this.form.value.vehicleType || null,
        vehicleNumber: this.form.value.vehicleNumber || null,
        driverNotes: this.form.value.driverNotes || null
      }
    }));
    this.dialogRef.close(true);
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
