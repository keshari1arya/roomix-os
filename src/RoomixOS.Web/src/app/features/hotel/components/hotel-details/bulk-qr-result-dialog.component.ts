import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { BulkQrCodeOperationResponse } from '../../../../api-client/models';

export interface BulkQrResultDialogData {
  result: BulkQrCodeOperationResponse;
}

@Component({
  selector: 'app-bulk-qr-result-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title class="f-s-18 f-w-600">Bulk QR Operation Summary</h2>
    <mat-dialog-content class="d-flex flex-column gap-16">
      <div class="d-flex flex-wrap gap-16">
        <div>
          <span class="f-w-600">Operation:</span>
          <span class="text-capitalize">{{ data.result.operation }}</span>
        </div>
        <div>
          <span class="f-w-600">Processed:</span>
          <span>{{ data.result.processedRooms || 0 }}/{{ data.result.totalRooms || 0 }}</span>
        </div>
        <div>
          <span class="f-w-600 text-success">Successful:</span>
          <span>{{ data.result.successful || 0 }}</span>
        </div>
        <div>
          <span class="f-w-600 text-accent">Skipped:</span>
          <span>{{ data.result.skipped || 0 }}</span>
        </div>
        <div>
          <span class="f-w-600 text-warn">Failed:</span>
          <span>{{ data.result.failed || 0 }}</span>
        </div>
      </div>

      <div class="result-table">
        <div class="table-header">
          <div>Room</div>
          <div>Action</div>
          <div>Status</div>
          <div>Message</div>
        </div>
        <div class="table-row" *ngFor="let row of data.result.rooms ?? []">
          <div>{{ row.roomNumber || row.roomId }}</div>
          <div class="text-capitalize">{{ row.action || 'N/A' }}</div>
          <div [ngClass]="{
                'text-success': row.success && !row.skipped,
                'text-accent': row.skipped,
                'text-warn': !row.success && !row.skipped
              }">
            @if (row.skipped) {Skipped} @else { {{ row.success ? 'Success' : 'Failed' }} }
          </div>
          <div>{{ row.message || '-' }}</div>
        </div>
      </div>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-flat-button color="primary" mat-dialog-close>Close</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .result-table {
      display: flex;
      flex-direction: column;
      gap: 8px;
      max-height: 400px;
      overflow: auto;
      border: 1px solid rgba(0,0,0,0.08);
      border-radius: 4px;
    }
    .table-header, .table-row {
      display: grid;
      grid-template-columns: 1fr 1fr 1fr 2fr;
      gap: 8px;
      padding: 8px 12px;
    }
    .table-header {
      background: rgba(0,0,0,0.04);
      font-weight: 600;
    }
    .table-row:nth-child(even) {
      background: rgba(0,0,0,0.02);
    }
  `]
})
export class BulkQrResultDialogComponent {
  constructor(@Inject(MAT_DIALOG_DATA) public data: BulkQrResultDialogData) {}
}

