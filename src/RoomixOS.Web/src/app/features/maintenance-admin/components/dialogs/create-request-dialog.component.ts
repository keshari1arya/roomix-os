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
import { selectRooms } from 'src/app/features/hotel/store/hotel.selectors';

export interface CreateRequestDialogData {
  hotelId: string;
}

@Component({
  selector: 'app-create-request-dialog',
  standalone: true,
  imports: [CommonModule, MaterialModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>Create Maintenance Request</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Title</mat-label>
          <input matInput formControlName="title" placeholder="e.g., AC not working" required>
          <mat-error *ngIf="form.get('title')?.hasError('required')">Title is required</mat-error>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Description</mat-label>
          <textarea matInput formControlName="description" rows="4" 
                    placeholder="Describe the maintenance issue..." required></textarea>
          <mat-error *ngIf="form.get('description')?.hasError('required')">Description is required</mat-error>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Request Type</mat-label>
          <mat-select formControlName="requestType" required>
            <mat-option [value]="1">Equipment Malfunction</mat-option>
            <mat-option [value]="2">Preventive Maintenance</mat-option>
            <mat-option [value]="3">Safety Issue</mat-option>
            <mat-option [value]="4">Room Temperature Control</mat-option>
            <mat-option [value]="5">Lighting Control</mat-option>
            <mat-option [value]="6">General Repair</mat-option>
          </mat-select>
          <mat-error *ngIf="form.get('requestType')?.hasError('required')">Request type is required</mat-error>
        </mat-form-field>

        <div class="row">
          <div class="col-md-6">
            <mat-form-field class="full-width">
              <mat-label>Room (Optional)</mat-label>
              <mat-select formControlName="roomId">
                <mat-option [value]="null">None (Common Area)</mat-option>
                <mat-option *ngFor="let room of rooms$ | async" [value]="room.id">
                  {{ room.number }}
                </mat-option>
              </mat-select>
            </mat-form-field>
          </div>
          <div class="col-md-6">
            <mat-form-field class="full-width" *ngIf="!form.get('roomId')?.value">
              <mat-label>Location Description</mat-label>
              <input matInput formControlName="locationDescription" 
                     placeholder="e.g., Lobby, Elevator 2, Pool Area">
              <mat-hint>Required when Room is not selected</mat-hint>
            </mat-form-field>
          </div>
        </div>

        <div class="row">
          <div class="col-md-6">
            <mat-form-field class="full-width">
              <mat-label>Priority</mat-label>
              <mat-select formControlName="priority">
                <mat-option [value]="1">Low</mat-option>
                <mat-option [value]="2">Normal</mat-option>
                <mat-option [value]="3">High</mat-option>
                <mat-option [value]="4">Urgent</mat-option>
                <mat-option [value]="5">Critical</mat-option>
              </mat-select>
            </mat-form-field>
          </div>
          <div class="col-md-6">
            <mat-form-field class="full-width">
              <mat-label>Urgency</mat-label>
              <mat-select formControlName="urgency">
                <mat-option [value]="1">Immediate</mat-option>
                <mat-option [value]="2">Within 4 Hours</mat-option>
                <mat-option [value]="3">Next Day</mat-option>
                <mat-option [value]="4">Scheduled</mat-option>
              </mat-select>
            </mat-form-field>
          </div>
        </div>

        <mat-form-field class="full-width">
          <mat-label>Notes (Optional)</mat-label>
          <textarea matInput formControlName="notes" rows="3" 
                    placeholder="Additional notes..."></textarea>
        </mat-form-field>
      </form>

      <mat-progress-bar *ngIf="loading$ | async" mode="indeterminate"></mat-progress-bar>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onCreate()" [disabled]="form.invalid || (loading$ | async)">
        Create Request
      </button>
    </mat-dialog-actions>

    <style>
      .full-width {
        width: 100%;
        margin-bottom: 16px;
      }

      mat-dialog-content {
        min-width: 500px;
        padding-top: 16px;
      }

      .row {
        display: flex;
        gap: 16px;
      }

      .col-md-6 {
        flex: 1;
      }
    </style>
  `
})
export class CreateRequestDialogComponent implements OnInit {
  form: FormGroup;
  loading$: Observable<boolean>;
  rooms$: Observable<any[]>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<CreateRequestDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: CreateRequestDialogData
  ) {
    this.form = this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      requestType: [1, Validators.required],
      roomId: [null],
      locationDescription: [''],
      priority: [2],
      urgency: [3],
      notes: ['']
    });

    this.loading$ = this.store.select(MaintenanceAdminSelectors.selectLoading);
    this.rooms$ = this.store.select(selectRooms);

    // Validation: If roomId is null, locationDescription is required
    this.form.get('roomId')?.valueChanges.subscribe(roomId => {
      const locationDescControl = this.form.get('locationDescription');
      if (!roomId) {
        locationDescControl?.setValidators([Validators.required]);
      } else {
        locationDescControl?.clearValidators();
        locationDescControl?.setValue('');
      }
      locationDescControl?.updateValueAndValidity();
    });
  }

  ngOnInit(): void {
    // Auto-set priority for safety issues
    this.form.get('requestType')?.valueChanges.subscribe(type => {
      if (type === 3) { // Safety Issue (value 3 in backend enum)
        this.form.patchValue({
          priority: 5, // Critical
          urgency: 1   // Immediate
        });
      }
    });
  }

  onCreate(): void {
    if (this.form.valid) {
      const formValue = this.form.value;
      const request = {
        title: formValue.title,
        description: formValue.description,
        requestType: formValue.requestType,
        roomId: formValue.roomId || null,
        locationDescription: formValue.roomId ? null : formValue.locationDescription,
        priority: formValue.priority,
        urgency: formValue.urgency,
        notes: formValue.notes || null,
        photoAssetIds: null
      };

      this.store.dispatch(MaintenanceAdminActions.createRequest({
        hotelId: this.data.hotelId,
        request
      }));
      this.dialogRef.close(true);
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}

