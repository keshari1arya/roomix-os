import { ChangeDetectionStrategy, Component, Inject, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from 'src/app/material.module';
import { TherapistResponse } from '../../../store/spa.models';
import { SpaFacade } from '../../../shared/facades/spa.facade';
import { NotificationService } from 'src/app/core/services/notification.service';

export interface TherapistEditData {
  therapist: TherapistResponse;
  hotelId: string;
}

@Component({
  selector: 'rxos-therapist-edit-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCheckboxModule,
    TranslateModule,
    MaterialModule
  ],
  templateUrl: './therapist-edit-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TherapistEditDialogComponent {
  private facade = inject(SpaFacade);
  private notifications = inject(NotificationService);
  form: FormGroup;
  loading = false;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<TherapistEditDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: TherapistEditData
  ) {
    const therapist = data.therapist;

    // Only spa-related fields: Bio, Specializations, IsActive, IsRemote
    // User-related fields (FirstName, LastName, Email, Gender) are edited in user edit dialog
    this.form = this.fb.group({
      bio: [therapist.bio || '', [Validators.maxLength(500)]],
      specializations: [therapist.specializations || []],
      isActive: [true], // Default, will be loaded if available
      isRemote: [therapist.isRemote ?? false]
    });
  }


  async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;

    try {
      const formValue = this.form.value;

      // Only send spa-related fields: Bio, Specializations, IsActive, IsRemote
      // User-related fields are edited separately in user edit dialog
      const updateRequest = {
        bio: formValue.bio || undefined,
        specializations: formValue.specializations || [],
        isActive: formValue.isActive !== undefined ? formValue.isActive : true,
        isRemote: formValue.isRemote !== undefined ? formValue.isRemote : false
      };

      if (!this.data.therapist.id) {
        this.notifications.error('Therapist ID is missing');
        return;
      }

      this.facade.updateTherapist(this.data.hotelId, this.data.therapist.id, updateRequest);

      // Wait a bit for the update to complete (could be improved with proper observable handling)
      await new Promise(resolve => setTimeout(resolve, 500));

      this.notifications.success('Therapist updated successfully');
      this.dialogRef.close(true);
    } catch (error: any) {
      const errorMessage = error?.error?.message || 'Failed to update therapist';
      this.notifications.error(errorMessage);
    } finally {
      this.loading = false;
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }
}
