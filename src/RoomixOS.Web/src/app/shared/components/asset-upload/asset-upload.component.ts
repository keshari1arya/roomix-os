import {
  Component,
  Input,
  Output,
  EventEmitter,
  ChangeDetectionStrategy,
  ViewChild,
  ElementRef,
  OnDestroy
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetService } from '../../../api-client/services/asset.service';
import { AssetResponse } from '../../../api-client/models/asset-response';

export interface AssetUploadConfig {
  category: string;
  type: string;
  accept: string;
  maxSize?: number;
  placeholder?: string;
  processImage?: boolean; // Enable image processing (resize, optimize, thumbnails)
}

@Component({
  selector: 'app-asset-upload',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './asset-upload.component.html',
  styleUrls: ['./asset-upload.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AssetUploadComponent implements OnDestroy {
  @Input() config: AssetUploadConfig = {
    category: 'hotel',
    type: 'image',
    accept: 'image/*',
    placeholder: 'Click to upload image'
  };

  @Input() disabled = false;
  @Input() existingImageUrl?: string | null; // URL of existing image to display

  @Output() assetUploaded = new EventEmitter<string>(); // Emits asset ID
  @Output() assetRemoved = new EventEmitter<void>();
  @Output() uploadError = new EventEmitter<string>();

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  isUploading = false;
  hasAsset = false;
  previewUrl?: string;
  errorMessage?: string;
  currentAssetId?: string;

  constructor(private assetService: AssetService) { }

  openFileDialog(): void {
    if (this.disabled || this.isUploading) return;
    this.fileInput.nativeElement.click();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.handleFile(input.files[0]);
    }
  }

  private handleFile(file: File): void {
    this.clearError();

    // Validate file
    const error = this.validateFile(file);
    if (error) {
      this.setError(error);
      return;
    }

    // Create preview
    this.previewUrl = URL.createObjectURL(file);
    this.hasAsset = true;
    this.isUploading = true;

    // Upload to API
    this.assetService.apiAssetTempPost$Json({
      body: {
        File: file,
        Category: this.config.category,
        Type: this.config.type,
        ProcessImage: false // this.config.processImage ?? false // Default to false for image optimization
      }
    }).subscribe({
      next: (response: AssetResponse) => {
        this.isUploading = false;
        this.currentAssetId = response.id;
        this.assetUploaded.emit(response.id);
        this.clearError();
      },
      error: (error) => {
        this.isUploading = false;
        this.hasAsset = false;
        this.cleanupPreview();
        const errorMessage = error.error?.detail || error.message || 'Upload failed';
        this.setError(errorMessage);
        this.uploadError.emit(errorMessage);
      }
    });
  }

  removeAsset(event: Event): void {
    event.stopPropagation();

    this.hasAsset = false;
    this.currentAssetId = undefined;
    this.cleanupPreview();
    this.clearError();

    // Reset file input
    this.fileInput.nativeElement.value = '';

    // Note: We don't clear existingImageUrl here as it's an input
    // The parent component should handle clearing it when assetRemoved is emitted
    this.assetRemoved.emit();
  }

  private validateFile(file: File): string | null {
    const maxSize = this.config.maxSize || 10 * 1024 * 1024; // 10MB default

    // Validate file size
    if (file.size > maxSize) {
      return `File size must be less than ${(maxSize / 1024 / 1024).toFixed(1)}MB`;
    }

    // Validate file type
    if (!file.type.startsWith('image/')) {
      return 'Only image files are allowed';
    }

    // Validate specific image types
    const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/webp', 'image/gif'];
    if (!allowedTypes.includes(file.type.toLowerCase())) {
      return 'Supported formats: JPEG, PNG, WebP, GIF';
    }

    // Validate minimum file size (prevent empty files)
    if (file.size === 0) {
      return 'File is empty';
    }

    return null;
  }

  private setError(message: string): void {
    this.errorMessage = message;
  }

  private clearError(): void {
    this.errorMessage = undefined;
  }

  private cleanupPreview(): void {
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
      this.previewUrl = undefined;
    }
  }

  ngOnDestroy(): void {
    this.cleanupPreview();
  }
}