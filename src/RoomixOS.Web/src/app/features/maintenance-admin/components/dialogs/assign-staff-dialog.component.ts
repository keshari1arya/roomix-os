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
import * as MaintenanceAdminActions from '../../store/maintenance-admin.actions';
import * as MaintenanceAdminSelectors from '../../store/maintenance-admin.selectors';

export interface AssignStaffDialogData {
  hotelId: string;
  requestId: string;
  isStaff: boolean;
}

@Component({
  selector: 'app-assign-staff-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>{{ data.isStaff ? 'Accept Request' : 'Assign Staff' }}</h2>
    <mat-dialog-content>
      <p *ngIf="data.isStaff" class="info-message">
        You will be assigned to this maintenance request.
      </p>

      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>{{ data.isStaff ? 'Staff' : 'Select Staff' }}</mat-label>
          <mat-select formControlName="staffUserId" required [disabled]="data.isStaff">
            <mat-option *ngFor="let staff of filteredStaff$ | async" [value]="staff.userId">
              {{ staff.fullName }}
              <span *ngIf="staff.isSelf" class="self-badge">(You)</span>
            </mat-option>
          </mat-select>
          <mat-error *ngIf="form.get('staffUserId')?.hasError('required')">
            Please select a staff member
          </mat-error>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onAssign()" [disabled]="form.invalid || (loading$ | async)">
        {{ data.isStaff ? 'Accept & Assign' : 'Assign' }}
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
export class AssignStaffDialogComponent implements OnInit {
  form: FormGroup;
  staff$: Observable<any[]>;
  filteredStaff$: Observable<any[]>;
  loading$: Observable<boolean>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private authService: AuthService,
    private dialogRef: MatDialogRef<AssignStaffDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: AssignStaffDialogData
  ) {
    this.form = this.fb.group({
      staffUserId: ['', Validators.required]
    });

    this.staff$ = this.store.select(MaintenanceAdminSelectors.selectAssignableStaff);
    this.loading$ = this.store.select(MaintenanceAdminSelectors.selectLoading);

    // Filter staff based on user role
    this.filteredStaff$ = this.staff$.pipe(
      map(staff => {
        if (this.data.isStaff) {
          // Only show the current user (marked with isSelf = true)
          return staff.filter(s => s.isSelf);
        }
        return staff;
      })
    );
  }

  ngOnInit(): void {
    this.store.dispatch(MaintenanceAdminActions.loadAssignableStaff({
      hotelId: this.data.hotelId,
      requestId: this.data.requestId
    }));

    // If user is staff, auto-select themselves
    if (this.data.isStaff) {
      this.filteredStaff$.subscribe(staff => {
        if (staff.length > 0) {
          this.form.patchValue({ staffUserId: staff[0].userId });
        }
      });
    }
  }

  onAssign(): void {
    if (this.form.valid) {
      const staffUserId = this.form.value.staffUserId;
      this.store.dispatch(MaintenanceAdminActions.assignStaff({
        hotelId: this.data.hotelId,
        requestId: this.data.requestId,
        staffUserId
      }));
      this.dialogRef.close(true);
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}

