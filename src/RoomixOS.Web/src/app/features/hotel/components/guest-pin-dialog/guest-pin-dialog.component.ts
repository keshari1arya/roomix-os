import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

export interface GuestPinDialogData {
  guestId: string;
  pinCode: string;
  hotelName: string;
  roomNumber: string;
  guestName: string;
}

@Component({
  selector: 'app-guest-pin-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatDividerModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './guest-pin-dialog.component.html',
  styleUrls: ['./guest-pin-dialog.component.scss']
})
export class GuestPinDialogComponent implements OnInit {

  constructor(
    private dialogRef: MatDialogRef<GuestPinDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: GuestPinDialogData,
    private translate: TranslateService
  ) {
    // Disable closing dialog by clicking outside or pressing escape
    dialogRef.disableClose = true;
  }

  ngOnInit(): void {
    // Auto-focus the dialog for accessibility
    setTimeout(() => {
      const okButton = document.querySelector('#pin-dialog-ok-button') as HTMLElement;
      if (okButton) {
        okButton.focus();
      }
    }, 100);
  }

  onCopyPin(): void {
    navigator.clipboard.writeText(this.data.pinCode).then(() => {
      // You could add a brief visual feedback here if needed
    }).catch(() => {
      // Fallback for older browsers - create a temporary input
      const textArea = document.createElement('textarea');
      textArea.value = this.data.pinCode;
      document.body.appendChild(textArea);
      textArea.select();
      document.execCommand('copy');
      document.body.removeChild(textArea);
    });
  }

  onPrintPin(): void {
    const printContent = `
      <div style="text-align: center; font-family: Arial, sans-serif; padding: 30px; max-width: 400px; margin: 0 auto;">
        <h2 style="color: #1976d2; margin-bottom: 20px;">${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_CONFIRMATION_TITLE')}</h2>
        
        <div style="background: #f5f5f5; padding: 20px; border-radius: 8px; margin: 20px 0;">
          <p><strong>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.HOTEL_LABEL')}:</strong> ${this.data.hotelName}</p>
          <p><strong>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.ROOM_LABEL')}:</strong> ${this.data.roomNumber}</p>
          <p><strong>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.GUEST_LABEL')}:</strong> ${this.data.guestName}</p>
        </div>

        <div style="border: 2px dashed #1976d2; padding: 20px; margin: 20px 0; border-radius: 8px;">
          <h3 style="color: #d32f2f; margin-bottom: 10px;">${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_PIN_TITLE')}</h3>
          <div style="font-size: 32px; font-weight: bold; color: #1976d2; margin: 15px 0; letter-spacing: 3px;">
            ${this.data.pinCode}
          </div>
          <p style="font-size: 12px; color: #666; font-style: italic;">
            ${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_PIN_NOTE')}
          </p>
        </div>

        <div style="margin-top: 25px; padding: 15px; background: #fff3cd; border-radius: 6px; font-size: 12px; color: #856404;">
          <p><strong>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_SECURITY_NOTICE')}</strong></p>
          <p>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_INSTRUCTION_1')}</p>
          <p>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_INSTRUCTION_2')}</p>
          <p>${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_INSTRUCTION_3')}</p>
        </div>
        
        <hr style="margin: 25px 0;">
        <p style="font-size: 10px; color: #999;">
          ${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_GENERATED')}: ${new Date().toLocaleString()}<br>
          ${this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_GUEST_ID')}: ${this.data.guestId}
        </p>
      </div>
    `;

    const printTitle = this.translate.instant('GUEST_CHECKIN.PIN_DIALOG.PRINT_TITLE');
    const printWindow = window.open('', '_blank', 'width=600,height=700');
    if (printWindow) {
      printWindow.document.write(`
        <html>
          <head>
            <title>${printTitle}</title>
            <style>
              @media print {
                body { margin: 0; }
                @page { margin: 1cm; }
              }
            </style>
          </head>
          <body>
            ${printContent}
          </body>
        </html>
      `);
      printWindow.document.close();
      printWindow.focus();
      setTimeout(() => {
        printWindow.print();
        printWindow.close();
      }, 250);
    }
  }

  onConfirmAndClose(): void {
    // Clear PIN from memory before closing
    this.data.pinCode = '';
    this.dialogRef.close({ confirmed: true });
  }
}