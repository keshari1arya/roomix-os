import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { TranslateModule } from '@ngx-translate/core';
import { GuestListResponse } from 'src/app/api-client/models';

export interface ResetPinConfirmationDialogData {
  guest: GuestListResponse;
}

@Component({
  selector: 'app-reset-pin-confirmation-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule,
    MatButtonModule,
    MatCheckboxModule,
    TranslateModule
  ],
  templateUrl: './reset-pin-confirmation-dialog.component.html'
})
export class ResetPinConfirmationDialogComponent {
  isConfirmed: boolean = false;

  constructor(
    private dialogRef: MatDialogRef<ResetPinConfirmationDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: ResetPinConfirmationDialogData
  ) {}

  onConfirm(): void {
    if (this.isConfirmed) {
      this.dialogRef.close({ confirmed: true });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}

