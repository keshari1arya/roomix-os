import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import * as MaintenanceAdminActions from '../../store/maintenance-admin.actions';
import * as MaintenanceAdminSelectors from '../../store/maintenance-admin.selectors';

export interface UpdateStatusDialogData {
  hotelId: string;
  requestId: string;
  currentStatus: number;
  action: 'start' | 'update';
}

@Component({
  selector: 'app-update-status-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>{{ data.action === 'start' ? 'Start Maintenance' : 'Update Status' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width" *ngIf="data.action === 'update'">
          <mat-label>New Status</mat-label>
          <mat-select formControlName="status" required>
            <mat-option [value]="1">Pending</mat-option>
            <mat-option [value]="2">Assigned</mat-option>
            <mat-option [value]="3">In Progress</mat-option>
            <mat-option [value]="4">Completed</mat-option>
            <mat-option [value]="5">Cancelled</mat-option>
            <mat-option [value]="6">Escalated</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Notes (Optional)</mat-label>
          <textarea matInput formControlName="notes" rows="3"
                    placeholder="Add notes about the status change..."></textarea>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onUpdate()" [disabled]="form.invalid || (loading$ | async)">
        {{ data.action === 'start' ? 'Start' : 'Update' }}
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
export class UpdateStatusDialogComponent implements OnInit {
  form: FormGroup;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<UpdateStatusDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: UpdateStatusDialogData
  ) {
    this.form = this.fb.group({
      status: [data.action === 'start' ? 3 : data.currentStatus], // InProgress for start
      notes: ['']
    });

    this.loading$ = this.store.select(MaintenanceAdminSelectors.selectLoading);
  }

  ngOnInit(): void {
  }

  onUpdate(): void {
    if (this.form.valid) {
      this.store.dispatch(MaintenanceAdminActions.updateRequestStatus({
        hotelId: this.data.hotelId,
        requestId: this.data.requestId,
        status: this.form.value.status,
        notes: this.form.value.notes || undefined
      }));
      this.dialogRef.close(true);
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}

