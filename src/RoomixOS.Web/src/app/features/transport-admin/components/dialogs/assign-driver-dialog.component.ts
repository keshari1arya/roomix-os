import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { MaterialModule } from 'src/app/material.module';
import { AppState } from 'src/app/store/app.state';
import { AuthService } from 'src/app/core/services/auth.service';
import * as TransportAdminActions from '../../store/transport-admin.actions';
import * as TransportAdminSelectors from '../../store/transport-admin.selectors';
import { AssignableDriverResponse } from 'src/app/api-client/models';

export interface AssignDriverDialogData {
  hotelId: string;
  requestId: string;
  isDriver: boolean;
}

@Component({
  selector: 'app-assign-driver-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>{{ data.isDriver ? 'Accept Request' : 'Assign Driver' }}</h2>
    <mat-dialog-content>
      <p *ngIf="data.isDriver" class="info-message">
        You will be assigned to this transport request.
      </p>

      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>{{ data.isDriver ? 'Driver' : 'Select Driver' }}</mat-label>
          <mat-select formControlName="driverUserId" required [disabled]="data.isDriver">
            <mat-option *ngFor="let driver of filteredDrivers$ | async" [value]="driver.userId">
              {{ driver.fullName }}
              <span *ngIf="driver.isSelf" class="self-badge">(You)</span>
              <span *ngIf="driver.activeAssignmentsCount && !data.isDriver" class="assignment-count">
                ({{ driver.activeAssignmentsCount }} active)
              </span>
            </mat-option>
          </mat-select>
          <mat-error *ngIf="form.get('driverUserId')?.hasError('required')">
            Please select a driver
          </mat-error>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onAssign()" [disabled]="form.invalid || (loading$ | async)">
        {{ data.isDriver ? 'Accept & Assign' : 'Assign' }}
      </button>
    </mat-dialog-actions>

    <style>
      .full-width {
        width: 100%;
        margin-bottom: 16px;
      }

      .self-badge {
        color: #1976d2;
        font-weight: 500;
        margin-left: 4px;
      }

      .assignment-count {
        color: #666;
        font-size: 0.9em;
        margin-left: 4px;
      }

      .info-message {
        color: #666;
        margin-bottom: 16px;
        font-size: 0.95em;
      }

      mat-dialog-content {
        min-width: 400px;
      }
    </style>
  `
})
export class AssignDriverDialogComponent implements OnInit {
  form: FormGroup;
  drivers$: Observable<AssignableDriverResponse[]>;
  filteredDrivers$: Observable<AssignableDriverResponse[]>;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private authService: AuthService,
    private dialogRef: MatDialogRef<AssignDriverDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: AssignDriverDialogData
  ) {
    this.form = this.fb.group({
      driverUserId: ['', Validators.required]
    });

    this.drivers$ = this.store.select(TransportAdminSelectors.selectAssignableDrivers);
    this.loading$ = this.store.select(TransportAdminSelectors.selectLoading);

    // Filter drivers based on user role
    // If user is a driver, only show themselves
    // If user is a manager, show all drivers
    this.filteredDrivers$ = this.drivers$.pipe(
      map(drivers => {
        if (this.data.isDriver) {
          // Only show the current user (marked with isSelf = true)
          return drivers.filter(d => d.isSelf);
        }
        return drivers;
      })
    );
  }

  ngOnInit(): void {
    this.store.dispatch(TransportAdminActions.loadAssignableDrivers({
      hotelId: this.data.hotelId,
      requestId: this.data.requestId
    }));

    // If user is a driver, auto-select themselves
    if (this.data.isDriver) {
      this.filteredDrivers$.subscribe(drivers => {
        if (drivers.length > 0) {
          this.form.patchValue({ driverUserId: drivers[0].userId });
        }
      });
    }
  }

  onAssign(): void {
    if (this.form.valid) {
      const driverUserId = this.form.value.driverUserId;
      this.store.dispatch(TransportAdminActions.assignDriver({
        hotelId: this.data.hotelId,
        requestId: this.data.requestId,
        driverUserId
      }));
      this.dialogRef.close(true);
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
