import { Component, ChangeDetectionStrategy, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';

import { AppState } from 'src/app/store/app.state';
import { ServiceRequestPriority, ServiceRequestType } from 'src/app/api-client/models';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';

export interface CreateServiceRequestDialogData {
  type?: string;
}

export interface CreateServiceRequestDialogResult {
  success: boolean;
}

@Component({
  selector: 'app-create-service-request-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatIconModule,
    TranslateModule,
  ],
  templateUrl: './create-service-request-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateServiceRequestDialogComponent implements OnInit {
  private fb = inject(FormBuilder);
  private store = inject(Store<AppState>);
  private dialogRef = inject(MatDialogRef<CreateServiceRequestDialogComponent>);
  private cdr = inject(ChangeDetectorRef);
  public data = inject<CreateServiceRequestDialogData>(MAT_DIALOG_DATA);

  // Observables
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;

  // Form
  requestForm: FormGroup;

  // Request types and priorities
  requestTypes = [
    { value: 'housekeeping', label: 'GUEST.SERVICE_REQUESTS.HOUSEKEEPING' },
    { value: 'maintenance', label: 'GUEST.SERVICE_REQUESTS.MAINTENANCE' },
    { value: 'concierge', label: 'GUEST.SERVICE_REQUESTS.CONCIERGE' },
    { value: 'spa', label: 'GUEST.SERVICE_REQUESTS.SPA' },
    { value: 'transport', label: 'GUEST.SERVICE_REQUESTS.TRANSPORT' },
    { value: 'laundry', label: 'GUEST.SERVICE_REQUESTS.LAUNDRY' },
    { value: 'minibar', label: 'GUEST.SERVICE_REQUESTS.MINIBAR' }
  ];

  priorityOptions = [
    { value: 1, label: 'GUEST.SERVICE_REQUESTS.LOW' },
    { value: 2, label: 'GUEST.SERVICE_REQUESTS.NORMAL' },
    { value: 3, label: 'GUEST.SERVICE_REQUESTS.HIGH' },
    { value: 4, label: 'GUEST.SERVICE_REQUESTS.URGENT' }
  ];

  constructor() {
    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);

    this.requestForm = this.fb.group({
      type: ['', Validators.required],
      title: ['', [Validators.required, Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.maxLength(500)]],
      priority: [2, Validators.required],
      isUrgent: [false],
      isConfidential: [false],
      expectedCompletionAt: [''],
      estimatedDurationMinutes: [null, [Validators.min(1), Validators.max(480)]],
      requiresFollowUp: [false],
      followUpDate: ['']
    });

    // Set conditional validators
    this.requestForm.get('expectedCompletionAt')?.setValidators([
      Validators.required,
      this.futureDateValidator.bind(this)
    ]);

    this.requestForm.get('followUpDate')?.setValidators([
      this.futureDateValidator.bind(this)
    ]);
  }

  ngOnInit(): void {
    // Pre-fill type if provided in dialog data
    if (this.data?.type) {
      this.requestForm.patchValue({ type: this.data.type });
    }

    // Subscribe to success to close dialog
    this.store.select(GuestExperienceSelectors.selectServiceRequests).subscribe(() => {
      // Dialog will close after successful submission
    });
  }

  onSubmit(): void {
    if (this.requestForm.valid) {
      const formValue = this.requestForm.value;

      // Map string type to numeric ServiceRequestType enum
      const typeMapping: { [key: string]: ServiceRequestType } = {
        'housekeeping': ServiceRequestType.$1,
        'maintenance': ServiceRequestType.$2,
        'concierge': ServiceRequestType.$3,
        'spa': ServiceRequestType.$4,
        'transport': ServiceRequestType.$5,
        'laundry': ServiceRequestType.$6,
        'minibar': ServiceRequestType.$7
      };

      this.store.dispatch(GuestExperienceActions.createServiceRequest({
        serviceRequestType: typeMapping[formValue.type] || ServiceRequestType.$1,
        title: formValue.title,
        description: formValue.description,
        priority: formValue.priority,
        isUrgent: formValue.isUrgent,
        isConfidential: formValue.isConfidential,
        expectedCompletionAt: formValue.expectedCompletionAt,
        estimatedDurationMinutes: formValue.estimatedDurationMinutes,
        requiresFollowUp: formValue.requiresFollowUp,
        followUpDate: formValue.followUpDate
      }));

      // Close dialog after submission
      this.dialogRef.close({ success: true });
    }
  }

  onCancel(): void {
    this.dialogRef.close({ success: false });
  }

  private futureDateValidator(control: AbstractControl) {
    if (!control.value) return null;

    const selectedDate = new Date(control.value);
    const now = new Date();

    if (selectedDate <= now) {
      return { pastDate: true };
    }

    return null;
  }
}

