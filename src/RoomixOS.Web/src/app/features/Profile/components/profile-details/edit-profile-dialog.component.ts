import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MaterialModule } from 'src/app/material.module';
import { IconModule } from 'src/app/icon/icon.module';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ProfileDetailsResponse } from 'src/app/api-client';
import { phonePatternValidator } from 'src/app/shared/validators';

export interface EditProfileDialogData {
  profile: ProfileDetailsResponse;
}

@Component({
  selector: 'app-edit-profile-dialog',
  templateUrl: './edit-profile-dialog.component.html',
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MaterialModule,
    IconModule
  ],
  standalone: true
})
export class EditProfileDialogComponent {
  editForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<EditProfileDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: EditProfileDialogData
  ) {
    this.editForm = this.fb.group({
      name: [data.profile.name || '', [Validators.required, Validators.minLength(2)]],
      email: [data.profile.email || '', [Validators.required, Validators.email, Validators.maxLength(255)]],
      phoneNumber: [data.profile.phoneNumber || '', [
        phonePatternValidator(),
        Validators.maxLength(50)
      ]]
    });
  }

  onSave(): void {
    if (this.editForm.valid) {
      const updatedProfile = {
        ...this.data.profile,
        name: this.editForm.value.name,
        email: this.editForm.value.email,
        phoneNumber: this.editForm.value.phoneNumber
      };
      this.dialogRef.close(updatedProfile);
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
