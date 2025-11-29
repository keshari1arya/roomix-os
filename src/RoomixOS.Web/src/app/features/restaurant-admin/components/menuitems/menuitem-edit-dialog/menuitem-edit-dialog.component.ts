import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { TranslateModule } from '@ngx-translate/core';
import { CreateMenuItemRequest } from '../../../../../api-client/models/create-menu-item-request';
import { MenuItemResponse } from '../../../../../api-client/models/menu-item-response';
import { TablerIconComponent } from 'angular-tabler-icons';
import { MenuCategoryResponse } from '../../../../../api-client/models/menu-category-response';
import { AssetUploadComponent, AssetUploadConfig } from '../../../../../shared/components/asset-upload/asset-upload.component';

export interface MenuItemEditData {
  initial?: Partial<CreateMenuItemRequest> | MenuItemResponse;
  categories?: MenuCategoryResponse[];
}

@Component({
  selector: 'rxos-menuitem-edit-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatCardModule,
    MatButtonModule,
    MatDividerModule,
    TranslateModule,
    TablerIconComponent,
    AssetUploadComponent
  ],
  templateUrl: './menuitem-edit-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuItemEditDialogComponent {
  // Asset Management
  imageAssetId?: string;
  thumbnailAssetId?: string;
  
  // Track if existing images were removed
  private imageRemoved = false;
  private thumbnailRemoved = false;

  // Asset upload configurations
  imageConfig: AssetUploadConfig = {
    category: 'restaurant',
    type: 'menu-item-image',
    accept: 'image/*',
    placeholder: 'Upload menu item image',
    maxSize: 10 * 1024 * 1024 // 10MB
  };

  thumbnailConfig: AssetUploadConfig = {
    category: 'restaurant',
    type: 'menu-item-thumbnail',
    accept: 'image/*',
    placeholder: 'Upload thumbnail image',
    maxSize: 5 * 1024 * 1024 // 5MB
  };

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(2000)]],
    menuCategoryId: ['', [Validators.required]],
    basePrice: [0, [Validators.min(0)]],
    roomServicePrice: [0, [Validators.min(0)]],
    isAvailable: [true],
    isFeatured: [false],
    isSpicy: [false],
    spicyLevel: [0, [Validators.min(0), Validators.max(5)]],
    preparationTimeMinutes: [0, [Validators.min(0)]],
    displayOrder: [0, [Validators.min(0)]],
    ingredients: ['', [Validators.maxLength(2000)]],
    dietaryRestrictions: [''],
    allergens: ['']
  });

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<MenuItemEditDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: MenuItemEditData
  ) {
    if (data?.initial) {
      this.form.patchValue(data.initial);
      
      // Handle existing asset IDs in edit mode
      const initial = data.initial as any;
      if (initial.imageAssetId) {
        this.imageAssetId = initial.imageAssetId;
      }
      if (initial.thumbnailAssetId) {
        this.thumbnailAssetId = initial.thumbnailAssetId;
      }
    }

    const categoryId = this.form.get('menuCategoryId');
    if ((!categoryId?.value || categoryId.value === '') && (data?.categories?.length ?? 0) > 0) {
      const firstCategoryId = data?.categories?.[0]?.id ?? '';
      if (firstCategoryId) {
        categoryId?.setValue(firstCategoryId);
      }
    }
  }

  submit(): void {
    if (this.form.valid) {
      const formValue = this.form.value;
      const request: CreateMenuItemRequest = {
        ...formValue,
        imageAssetId: this.imageAssetId,
        thumbnailAssetId: this.thumbnailAssetId
      } as CreateMenuItemRequest;
      this.dialogRef.close(request);
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }

  onImageUploaded(assetId: string): void {
    this.imageAssetId = assetId;
    this.imageRemoved = false; // Reset when new image uploaded
  }

  onImageRemoved(): void {
    this.imageAssetId = undefined;
    this.imageRemoved = true; // Mark as removed
  }

  onThumbnailUploaded(assetId: string): void {
    this.thumbnailAssetId = assetId;
    this.thumbnailRemoved = false; // Reset when new image uploaded
  }

  onThumbnailRemoved(): void {
    this.thumbnailAssetId = undefined;
    this.thumbnailRemoved = true; // Mark as removed
  }

  get initialItem(): MenuItemResponse | null {
    return (this.data?.initial && 'id' in this.data.initial) ? this.data.initial as MenuItemResponse : null;
  }
  
  // Get existing image URL only if not removed
  get existingImageUrl(): string | null {
    if (this.imageRemoved) return null;
    return this.initialItem?.imageUrl ?? null;
  }
  
  // Get existing thumbnail URL only if not removed
  get existingThumbnailUrl(): string | null {
    if (this.thumbnailRemoved) return null;
    return this.initialItem?.thumbnailUrl ?? null;
  }
}
