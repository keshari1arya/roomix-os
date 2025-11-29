import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatTableModule } from '@angular/material/table';
import { MatDividerModule } from '@angular/material/divider';
import { BulkMenuUploadResponse } from '../../../../../api-client/models';
import { TranslateModule } from '@ngx-translate/core';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-bulk-upload-results-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatExpansionModule,
    MatTableModule,
    MatDividerModule,
    TranslateModule,
    MatCardModule
  ],
  templateUrl: './bulk-upload-results-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BulkUploadResultsDialogComponent {
  private dialogRef = inject(MatDialogRef<BulkUploadResultsDialogComponent>);
  data = inject<BulkMenuUploadResponse>(MAT_DIALOG_DATA);

  // Column definitions for errors and warnings tables
  errorColumns = ['rowNumber', 'sheetName', 'field', 'errorMessage', 'value'];
  warningColumns = ['rowNumber', 'sheetName', 'field', 'warningMessage'];

  close(): void {
    this.dialogRef.close();
  }

  get hasErrors(): boolean {
    return (this.data.errors?.length ?? 0) > 0;
  }

  get hasWarnings(): boolean {
    return (this.data.warnings?.length ?? 0) > 0;
  }

  get isSuccess(): boolean {
    return this.data.success === true;
  }
}
