import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { TranslateModule } from '@ngx-translate/core';
import { provideNativeDateAdapter } from '@angular/material/core';
import { GuestListResponse } from 'src/app/api-client/models';
import { futureDateValidator } from '../../../../shared/validators';

export interface ExtendStayDialogData {
  guest: GuestListResponse;
  currentCheckOutDate: string | Date;
}

@Component({
  selector: 'app-extend-stay-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    TranslateModule
  ],
  providers: [provideNativeDateAdapter()],
  templateUrl: './extend-stay-dialog.component.html'
})
export class ExtendStayDialogComponent {
  extendStayForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<ExtendStayDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: ExtendStayDialogData
  ) {
    const currentDate = typeof data.currentCheckOutDate === 'string' 
      ? new Date(data.currentCheckOutDate) 
      : data.currentCheckOutDate;
    
    this.extendStayForm = this.fb.group({
      newCheckOutDate: [currentDate, [Validators.required, futureDateValidator()]]
    });
  }

  onSubmit(): void {
    if (this.extendStayForm.valid) {
      const newDate = this.extendStayForm.get('newCheckOutDate')?.value;
      this.dialogRef.close({ newCheckOutDate: newDate.toISOString() });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}

