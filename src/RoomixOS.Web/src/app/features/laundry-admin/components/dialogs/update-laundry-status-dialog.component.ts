import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import * as LaundryAdminActions from '../../store/laundry-admin.actions';
import * as LaundryAdminSelectors from '../../store/laundry-admin.selectors';

export interface UpdateLaundryStatusDialogData {
  hotelId: string;
  requestId: string;
  currentStatus: number;
}

@Component({
  selector: 'app-update-laundry-status-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>Update Laundry Request Status</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>New Status</mat-label>
          <mat-select formControlName="status" required>
            <mat-option [value]="1">Pending</mat-option>
            <mat-option [value]="2">Scheduled</mat-option>
            <mat-option [value]="3">PickedUp</mat-option>
            <mat-option [value]="4">InProgress</mat-option>
            <mat-option [value]="5">ReadyForDelivery</mat-option>
            <mat-option [value]="6">OutForDelivery</mat-option>
            <mat-option [value]="7">Delivered</mat-option>
            <mat-option [value]="8">Cancelled</mat-option>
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
        Update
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
export class UpdateLaundryStatusDialogComponent implements OnInit {
  form: FormGroup;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<UpdateLaundryStatusDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: UpdateLaundryStatusDialogData
  ) {
    this.form = this.fb.group({
      status: [data.currentStatus],
      notes: ['']
    });

    this.loading$ = this.store.select(LaundryAdminSelectors.selectLoading);
  }

  ngOnInit(): void {
  }

  onUpdate(): void {
    if (this.form.valid) {
      this.store.dispatch(LaundryAdminActions.updateRequestStatus({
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

