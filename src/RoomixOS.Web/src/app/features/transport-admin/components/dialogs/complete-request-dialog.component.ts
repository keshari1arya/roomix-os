import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import { AuthService } from 'src/app/core/services/auth.service';
import * as TransportAdminActions from '../../store/transport-admin.actions';
import * as TransportAdminSelectors from '../../store/transport-admin.selectors';
import { map } from 'rxjs/operators';

export interface CompleteRequestDialogData {
  hotelId: string;
  requestId: string;
  estimatedDurationMinutes: number;
}

@Component({
  selector: 'app-complete-request-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>Complete Transport Request</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Actual Duration (minutes)</mat-label>
          <input matInput type="number" formControlName="actualDurationMinutes"
                 placeholder="e.g., 45" min="1">
          <mat-hint>Estimated: {{ data.estimatedDurationMinutes }} minutes</mat-hint>
        </mat-form-field>

        <mat-form-field class="full-width" *ngIf="isManager$ | async">
          <mat-label>Actual Price</mat-label>
          <input matInput type="number" formControlName="actualPrice"
                 placeholder="0.00" min="0" step="0.01">
          <span matPrefix>$&nbsp;</span>
          <mat-hint>Manager only field</mat-hint>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Driver Notes</mat-label>
          <textarea matInput formControlName="driverNotes" rows="4"
                    placeholder="Add completion notes, feedback, or any issues..."></textarea>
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
  isManager$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private authService: AuthService,
    private dialogRef: MatDialogRef<CompleteRequestDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: CompleteRequestDialogData
  ) {
    this.form = this.fb.group({
      actualDurationMinutes: [data.estimatedDurationMinutes],
      actualPrice: [null],
      driverNotes: ['']
    });

    this.loading$ = this.store.select(TransportAdminSelectors.selectLoading);
    this.isManager$ = this.authService.currentUser$.pipe(
      map(user => {
        const roles = user?.roles || [];
        return roles.includes('Transport Manager') || roles.includes('Hotel Admin') || roles.includes('Tenant Admin');
      })
    );
  }

  ngOnInit(): void {
    // If not a manager, remove actualPrice from form
    this.isManager$.subscribe(isManager => {
      if (!isManager) {
        this.form.removeControl('actualPrice');
      }
    });
  }

  onComplete(): void {
    const request: any = {
      actualDurationMinutes: this.form.value.actualDurationMinutes || null,
      driverNotes: this.form.value.driverNotes || null
    };

    // Only include actualPrice if user is a manager
    if (this.form.contains('actualPrice')) {
      request.actualPrice = this.form.value.actualPrice || null;
    }

    this.store.dispatch(TransportAdminActions.completeRequest({
      hotelId: this.data.hotelId,
      requestId: this.data.requestId,
      request
    }));
    this.dialogRef.close(true);
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
