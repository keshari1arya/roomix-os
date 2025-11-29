import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import { ProcessingStage } from 'src/app/api-client/models';
import * as LaundryAdminActions from '../../store/laundry-admin.actions';
import * as LaundryAdminSelectors from '../../store/laundry-admin.selectors';

export interface LogProcessingStageDialogData {
  hotelId: string;
  requestId: string;
}

@Component({
  selector: 'app-log-processing-stage-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>Log Processing Stage</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Processing Stage</mat-label>
          <mat-select formControlName="stage" required>
            <mat-option [value]="1">Received</mat-option>
            <mat-option [value]="2">Washed</mat-option>
            <mat-option [value]="3">Dried</mat-option>
            <mat-option [value]="4">Ironed</mat-option>
            <mat-option [value]="5">Folded</mat-option>
            <mat-option [value]="6">Quality Checked</mat-option>
            <mat-option [value]="7">Packaged</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Notes (Optional)</mat-label>
          <textarea matInput formControlName="notes" rows="3"
                    placeholder="Add notes about this processing stage..."></textarea>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onLog()" [disabled]="form.invalid || (loading$ | async)">
        Log Stage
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
export class LogProcessingStageDialogComponent implements OnInit {
  form: FormGroup;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<LogProcessingStageDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: LogProcessingStageDialogData
  ) {
    this.form = this.fb.group({
      stage: [ProcessingStage.$1, []],
      notes: ['']
    });

    this.loading$ = this.store.select(LaundryAdminSelectors.selectLoading);
  }

  ngOnInit(): void {
  }

  onLog(): void {
    if (this.form.valid) {
      this.store.dispatch(LaundryAdminActions.logProcessingStage({
        hotelId: this.data.hotelId,
        requestId: this.data.requestId,
        stage: this.form.value.stage,
        notes: this.form.value.notes || undefined
      }));
      this.dialogRef.close(true);
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}

