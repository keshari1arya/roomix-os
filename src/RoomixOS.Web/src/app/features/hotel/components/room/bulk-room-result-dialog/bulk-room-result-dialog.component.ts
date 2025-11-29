import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';

// Will use generated type after API client regeneration
export interface BulkCreateRoomsResponse {
  totalRequested: number;
  successful: number;
  failed: number;
  results: BulkCreateRoomResult[];
}

export interface BulkCreateRoomResult {
  roomNumber: string;
  success: boolean;
  roomId?: string;
  error?: string;
}

export interface BulkRoomResultDialogData {
  result: BulkCreateRoomsResponse;
}

@Component({
  selector: 'app-bulk-room-result-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule, MatTableModule],
  template: `
    <h2 mat-dialog-title class="f-s-18 f-w-600">Bulk Room Creation Summary</h2>
    <mat-dialog-content class="d-flex flex-column gap-16">
      <div class="d-flex flex-wrap gap-16">
        <div>
          <span class="f-w-600">Total Requested:</span>
          <span>{{ data.result.totalRequested || 0 }}</span>
        </div>
        <div>
          <span class="f-w-600 text-success">Successful:</span>
          <span>{{ data.result.successful || 0 }}</span>
        </div>
        <div>
          <span class="f-w-600 text-warn">Failed:</span>
          <span>{{ data.result.failed || 0 }}</span>
        </div>
      </div>

      <div class="result-table" *ngIf="data.result.results && data.result.results.length > 0">
        <div class="table-header">
          <div>Room Number</div>
          <div>Status</div>
          <div>Room ID</div>
          <div>Error</div>
        </div>
        <div class="table-row" *ngFor="let row of data.result.results">
          <div>{{ row.roomNumber }}</div>
          <div [ngClass]="{
                'text-success': row.success,
                'text-warn': !row.success
              }">
            {{ row.success ? 'Success' : 'Failed' }}
          </div>
          <div>{{ row.roomId || '-' }}</div>
          <div>{{ row.error || '-' }}</div>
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
      grid-template-columns: 1fr 1fr 2fr 2fr;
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
    .text-success {
      color: #4caf50;
    }
    .text-warn {
      color: #ff9800;
    }
    .f-w-600 {
      font-weight: 600;
    }
    .f-s-18 {
      font-size: 18px;
    }
    .gap-16 {
      gap: 16px;
    }
    .d-flex {
      display: flex;
      &.flex-column {
        flex-direction: column;
      }
      &.flex-wrap {
        flex-wrap: wrap;
      }
    }
  `]
})
export class BulkRoomResultDialogComponent {
  constructor(@Inject(MAT_DIALOG_DATA) public data: BulkRoomResultDialogData) {}
}

