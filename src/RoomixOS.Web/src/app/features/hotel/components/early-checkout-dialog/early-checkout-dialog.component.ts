import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { TranslateModule } from '@ngx-translate/core';
import { GuestListResponse } from 'src/app/api-client/models';

export interface EarlyCheckoutDialogData {
  guest: GuestListResponse;
}

@Component({
  selector: 'app-early-checkout-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    TranslateModule
  ],
  templateUrl: './early-checkout-dialog.component.html'
})
export class EarlyCheckoutDialogComponent {
  earlyCheckoutForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<EarlyCheckoutDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: EarlyCheckoutDialogData
  ) {
    this.earlyCheckoutForm = this.fb.group({
      reason: ['', [Validators.maxLength(500)]]
    });
  }

  onSubmit(): void {
    this.dialogRef.close({ 
      confirmed: true, 
      reason: this.earlyCheckoutForm.get('reason')?.value || undefined 
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}

