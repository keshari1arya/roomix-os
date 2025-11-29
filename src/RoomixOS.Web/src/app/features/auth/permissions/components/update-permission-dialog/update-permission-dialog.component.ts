import { Component, OnInit, ChangeDetectionStrategy, OnDestroy, inject, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MatDialogModule, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { IconModule } from 'src/app/icon/icon.module';
import { MaterialModule } from 'src/app/material.module';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil } from 'rxjs';
import * as PermissionsActions from '../../store/permissions.actions';
import * as PermissionsSelectors from '../../store/permissions.selectors';
import { UpdatePermissionRequest, PermissionSummaryResponse } from 'src/app/api-client/models';

export interface UpdatePermissionDialogData {
  permission: PermissionSummaryResponse;
}

@Component({
  selector: 'app-update-permission-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatIconModule,
    IconModule,
    MaterialModule
  ],
  templateUrl: './update-permission-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UpdatePermissionDialogComponent implements OnInit, OnDestroy {
  permissionForm: FormGroup;
  updateLoading$: Observable<boolean>;
  private destroy$ = new Subject<void>();

  private readonly fb = inject(FormBuilder);
  private readonly store = inject(Store);
  public readonly dialogRef = inject(MatDialogRef<UpdatePermissionDialogComponent>);

  constructor(@Inject(MAT_DIALOG_DATA) public data: UpdatePermissionDialogData) {
    this.permissionForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
      description: ['', [Validators.maxLength(500)]],
      resource: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
      action: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]]
    });

    this.updateLoading$ = this.store.select(PermissionsSelectors.selectUpdatingPermission);

    // Populate form with existing permission data
    if (this.data?.permission) {
      this.permissionForm.patchValue({
        name: this.data.permission.name,
        description: this.data.permission.description || '',
        resource: this.data.permission.resource,
        action: this.data.permission.action
      });
    }
  }

  ngOnInit(): void {
    // Subscribe to update success - only close when we've actually attempted to update
    let hasAttemptedUpdate = false;
    
    this.store.select(PermissionsSelectors.selectUpdatingPermission)
      .pipe(takeUntil(this.destroy$))
      .subscribe(updating => {
        if (updating) {
          hasAttemptedUpdate = true;
        } else if (hasAttemptedUpdate) {
          // Updating finished, check if it was successful
          this.store.select(PermissionsSelectors.selectUpdatePermissionError)
            .pipe(takeUntil(this.destroy$))
            .subscribe(error => {
              if (!error) {
                // No error means success, close dialog
                this.dialogRef.close(true);
              }
            });
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSubmit(): void {
    if (this.permissionForm.valid && this.data?.permission) {
      const request: UpdatePermissionRequest = {
        name: this.permissionForm.value.name,
        description: this.permissionForm.value.description || undefined,
        resource: this.permissionForm.value.resource,
        action: this.permissionForm.value.action
      };

      this.store.dispatch(PermissionsActions.updatePermission({ 
        id: this.data.permission.id, 
        request 
      }));
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  getFieldError(fieldName: string): string {
    const field = this.permissionForm.get(fieldName);
    if (field?.hasError('required')) {
      return `${fieldName} is required`;
    }
    if (field?.hasError('minlength')) {
      return `${fieldName} must be at least ${field.errors?.['minlength'].requiredLength} characters`;
    }
    if (field?.hasError('maxlength')) {
      return `${fieldName} cannot exceed ${field.errors?.['maxlength'].requiredLength} characters`;
    }
    return '';
  }
}

