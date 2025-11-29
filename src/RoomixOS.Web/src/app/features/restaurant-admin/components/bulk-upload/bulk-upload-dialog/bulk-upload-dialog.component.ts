import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatRadioModule } from '@angular/material/radio';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { FormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { MenusActions } from '../../../store/menus/menus.actions';
import { BulkUploadMode } from '../../../../../api-client/models';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NotificationService } from '../../../../../core/services/notification.service';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';

interface BulkUploadDialogData {
  hotelId: string;
  restaurantId: string;
}

@Component({
  selector: 'app-bulk-upload-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    MatRadioModule,
    MatCheckboxModule,
    MatDividerModule,
    FormsModule,
    TranslateModule,
    MatTooltipModule,
    MatCardModule
  ],
  templateUrl: './bulk-upload-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BulkUploadDialogComponent {
  private dialogRef = inject(MatDialogRef<BulkUploadDialogComponent>);
  private data = inject<BulkUploadDialogData>(MAT_DIALOG_DATA);
  private store = inject(Store);
  private notificationService = inject(NotificationService);
  private translate = inject(TranslateService);

  // Signals for reactive state
  selectedFile = signal<File | null>(null);
  uploadMode = signal<BulkUploadMode>(BulkUploadMode.$0); // Create mode
  validateOnly = signal<boolean>(false);
  uploading = signal<boolean>(false);
  dragOver = signal<boolean>(false);

  // Upload modes enum
  readonly BulkUploadMode = BulkUploadMode;

  // Upload mode options
  readonly uploadModeOptions = [
    {
      value: BulkUploadMode.$0,
      labelKey: 'RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.MODES.CREATE.TITLE',
      descriptionKey: 'RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.MODES.CREATE.DESCRIPTION'
    },
    {
      value: BulkUploadMode.$1,
      labelKey: 'RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.MODES.UPDATE.TITLE',
      descriptionKey: 'RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.MODES.UPDATE.DESCRIPTION'
    },
    {
      value: BulkUploadMode.$2,
      labelKey: 'RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.MODES.REPLACE.TITLE',
      descriptionKey: 'RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.MODES.REPLACE.DESCRIPTION'
    }
  ];

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.validateAndSetFile(file);
    }
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.dragOver.set(true);
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.dragOver.set(false);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.dragOver.set(false);

    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      this.validateAndSetFile(files[0]);
    }
  }

  private validateAndSetFile(file: File): void {
    // Validate file type
    const allowedTypes = [
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      'application/vnd.ms-excel'
    ];
    const allowedExtensions = ['.xlsx', '.xls'];

    const fileExtension = file.name.substring(file.name.lastIndexOf('.')).toLowerCase();

    if (!allowedTypes.includes(file.type) && !allowedExtensions.includes(fileExtension)) {
      this.notificationService.warning(this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.ERRORS.INVALID_FILE_TYPE'));
      return;
    }

    // Validate file size (max 10MB)
    const maxSize = 10 * 1024 * 1024;
    if (file.size > maxSize) {
      this.notificationService.warning(this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.ERRORS.INVALID_FILE_SIZE'));
      return;
    }

    this.selectedFile.set(file);
  }

  clearFile(): void {
    this.selectedFile.set(null);
  }

  downloadTemplate(): void {
    this.store.dispatch(MenusActions.downloadTemplate({
      hotelId: this.data.hotelId,
      restaurantId: this.data.restaurantId
    }));
  }

  upload(): void {
    const file = this.selectedFile();
    if (!file) {
      return;
    }

    this.uploading.set(true);

    this.store.dispatch(MenusActions.bulkUpload({
      hotelId: this.data.hotelId,
      restaurantId: this.data.restaurantId,
      file: file,
      mode: this.uploadMode(),
      validateOnly: this.validateOnly()
    }));

    // Close dialog and let the parent component handle the results
    this.dialogRef.close({ uploaded: true });
  }

  cancel(): void {
    this.dialogRef.close();
  }

  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
  }
}
