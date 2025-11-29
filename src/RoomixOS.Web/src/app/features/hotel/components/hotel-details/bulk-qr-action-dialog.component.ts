import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
export type BulkQrActionType = 'generate' | 'regenerate' | 'revoke';

export interface BulkQrActionDialogData {
  hotelName: string;
  action: BulkQrActionType;
}

export interface BulkQrActionDialogResult {
  confirmed: boolean;
  reason?: string | null;
}

@Component({
  selector: 'app-bulk-qr-action-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule
  ],
  template: `
    <h2 mat-dialog-title class="f-s-18 f-w-600 m-b-8">
      {{ dialogTitle }}
    </h2>

    <mat-dialog-content class="d-flex flex-column gap-16">
      <p class="text-muted m-0">
        {{ dialogDescription }}
      </p>

      @if (requiresReason) {
      <form [formGroup]="reasonForm" class="d-flex flex-column gap-8">
        <mat-form-field appearance="outline">
          <mat-label>Reason</mat-label>
          <textarea matInput rows="3" formControlName="reason" placeholder="Provide a reason for this action"></textarea>
          <mat-error *ngIf="reasonForm.controls.reason.hasError('required')">
            Reason is required for this action.
          </mat-error>
        </mat-form-field>
      </form>
      }
    </mat-dialog-content>

    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-flat-button color="primary" (click)="onConfirm()" [disabled]="requiresReason && reasonForm.invalid">
        Confirm
      </button>
    </mat-dialog-actions>
  `
})
export class BulkQrActionDialogComponent {
  readonly reasonForm = this.fb.group({
    reason: ['']
  });

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: BulkQrActionDialogData,
    private readonly dialogRef: MatDialogRef<BulkQrActionDialogComponent, BulkQrActionDialogResult>,
    private readonly fb: FormBuilder
  ) {
    if (this.requiresReason) {
      this.reasonForm.controls.reason.addValidators([Validators.required, Validators.maxLength(500)]);
    }
  }

  get requiresReason(): boolean {
    return this.data.action === 'regenerate' || this.data.action === 'revoke';
  }

  get dialogTitle(): string {
    switch (this.data.action) {
      case 'generate':
        return `Generate QR Codes for ${this.data.hotelName}`;
      case 'regenerate':
        return `Regenerate QR Codes for ${this.data.hotelName}`;
      case 'revoke':
        return `Revoke QR Codes for ${this.data.hotelName}`;
      default:
        return 'Bulk QR Operation';
    }
  }

  get dialogDescription(): string {
    switch (this.data.action) {
      case 'generate':
        return 'This will generate QR codes for all rooms that do not currently have an active QR code.';
      case 'regenerate':
        return 'This will regenerate and rotate QR codes for all rooms that currently have guest access.';
      case 'revoke':
        return 'This will revoke all existing QR codes, immediately disabling guest access via QR.';
      default:
        return '';
    }
  }

  onCancel(): void {
    this.dialogRef.close({ confirmed: false });
  }

  onConfirm(): void {
    if (this.requiresReason && this.reasonForm.invalid) {
      this.reasonForm.markAllAsTouched();
      return;
    }

    this.dialogRef.close({
      confirmed: true,
      reason: this.reasonForm.value.reason
    });
  }
}

