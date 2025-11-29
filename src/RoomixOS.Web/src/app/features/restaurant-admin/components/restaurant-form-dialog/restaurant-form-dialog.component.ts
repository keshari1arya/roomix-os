import { Component, Inject, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';

// Angular Material
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

// Translation
import { TranslateModule } from '@ngx-translate/core';

// NgRx
import { Store } from '@ngrx/store';

// Models
import { 
  Restaurant, 
  CreateRestaurantRequest,
  UpdateRestaurantRequest,
  getAllCuisineTypes,
  getAllRestaurantTypes,
  CuisineType,
  RestaurantType
} from '../../../../core/models/restaurant.models';
import { RestaurantResponse } from '../../../../api-client/models';

// Store
import { RestaurantsActions } from '../../store/restaurants/restaurants.actions';
import { selectRestaurantsLoading } from '../../store/restaurants/restaurants.selectors';
import { operatingHoursValidator } from '../../../../shared/validators';
import { AssetUploadComponent, AssetUploadConfig } from '../../../../shared/components/asset-upload/asset-upload.component';

export interface RestaurantFormDialogData {
  isEditing: boolean;
  restaurant?: Restaurant;
  hotelId: string;
}

@Component({
  selector: 'app-restaurant-form-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatIconModule,
    MatProgressSpinnerModule,
    TranslateModule,
    AssetUploadComponent
  ],
  templateUrl: './restaurant-form-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RestaurantFormDialogComponent implements OnInit {
  restaurantForm: FormGroup;
  loading$ = this.store.select(selectRestaurantsLoading);

  // Form options
  cuisineTypes = getAllCuisineTypes();
  restaurantTypes = getAllRestaurantTypes();

  // Asset Management
  imageAssetId?: string;
  logoAssetId?: string;
  
  // Track if existing images were removed
  private imageRemoved = false;
  private logoRemoved = false;

  // Asset Upload Configurations
  imageConfig: AssetUploadConfig = {
    category: 'restaurant',
    type: 'image',
    accept: 'image/jpeg,image/png,image/webp',
    maxSize: 5 * 1024 * 1024, // 5MB in bytes
    placeholder: 'Upload restaurant image'
  };

  logoConfig: AssetUploadConfig = {
    category: 'restaurant',
    type: 'logo',
    accept: 'image/jpeg,image/png,image/svg+xml',
    maxSize: 2 * 1024 * 1024, // 2MB in bytes
    placeholder: 'Upload restaurant logo'
  };

  constructor(
    private dialogRef: MatDialogRef<RestaurantFormDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: RestaurantFormDialogData,
    private fb: FormBuilder,
    private store: Store
  ) {
    this.restaurantForm = this.buildForm();
  }

  ngOnInit(): void {
    if (this.data.isEditing && this.data.restaurant) {
      this.populateForm(this.data.restaurant);
    }
  }

  private buildForm(): FormGroup {
    return this.fb.group({
      // Basic Information
      name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(200)]],
      code: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(20), Validators.pattern(/^[A-Z0-9_-]+$/)]],
      description: ['', [Validators.maxLength(1000)]],
      
      // Classification
      type: [RestaurantType.$1, Validators.required],
      cuisineType: [CuisineType.$1, Validators.required],
      
      // Location & Capacity
      location: ['', [Validators.maxLength(200)]],
      seatingCapacity: [50, [Validators.required, Validators.min(1), Validators.max(1000)]],
      
      // Operating Hours
      openingTime: [''],
      closingTime: [''],
      
      // Contact Information
      contactPhone: ['', [Validators.maxLength(50), Validators.pattern(/^[\+]?[1-9][\d]{0,15}$/)]],
      contactEmail: ['', [Validators.email, Validators.maxLength(200)]],
      
      // Services
      acceptsReservations: [true],
      allowsRoomService: [true],
      
      // Display Order
      displayOrder: [1, [Validators.required, Validators.min(1), Validators.max(999)]]
    }, {
      validators: [operatingHoursValidator()]
    });
  }

  private populateForm(restaurant: Restaurant): void {
    this.restaurantForm.patchValue({
      name: restaurant.name || '',
      code: restaurant.code || '',
      description: restaurant.description || '',
      type: restaurant.type || RestaurantType.$1,
      cuisineType: restaurant.cuisineType || CuisineType.$1,
      location: restaurant.location || '',
      seatingCapacity: restaurant.seatingCapacity || 50,
      openingTime: restaurant.openingTime || '',
      closingTime: restaurant.closingTime || '',
      contactPhone: restaurant.contactPhone || '',
      contactEmail: restaurant.contactEmail || '',
      acceptsReservations: restaurant.acceptsReservations ?? true,
      allowsRoomService: restaurant.allowsRoomService ?? true,
      displayOrder: restaurant.displayOrder || 1
    });

    // Set asset IDs if editing
    const restaurantResponse = restaurant as RestaurantResponse;
    if (restaurantResponse.imageAssetId) {
      this.imageAssetId = restaurantResponse.imageAssetId;
    }
    if (restaurantResponse.logoAssetId) {
      this.logoAssetId = restaurantResponse.logoAssetId;
    }
  }

  // Asset upload handlers
  onImageUploaded(assetId: string): void {
    this.imageAssetId = assetId;
    this.imageRemoved = false;
  }

  onImageRemoved(): void {
    this.imageAssetId = undefined;
    this.imageRemoved = true;
  }

  onLogoUploaded(assetId: string): void {
    this.logoAssetId = assetId;
    this.logoRemoved = false;
  }

  onLogoRemoved(): void {
    this.logoAssetId = undefined;
    this.logoRemoved = true;
  }

  // Get existing image URLs only if not removed
  get existingImageUrl(): string | null {
    if (this.imageRemoved) return null;
    return this.data.restaurant?.imageUrl ?? null;
  }

  get existingLogoUrl(): string | null {
    if (this.logoRemoved) return null;
    return this.data.restaurant?.logoUrl ?? null;
  }

  onSubmit(): void {
    if (this.restaurantForm.valid) {
      const formValue = this.restaurantForm.value;
      
      if (this.data.isEditing && this.data.restaurant?.id) {
        // Update existing restaurant
        const updateRequest: UpdateRestaurantRequest = {
          name: formValue.name,
          code: formValue.code,
          description: formValue.description || null,
          type: formValue.type,
          cuisineType: formValue.cuisineType,
          location: formValue.location || null,
          seatingCapacity: formValue.seatingCapacity,
          openingTime: formValue.openingTime || null,
          closingTime: formValue.closingTime || null,
          contactPhone: formValue.contactPhone || null,
          contactEmail: formValue.contactEmail || null,
          imageAssetId: this.imageAssetId || null,
          logoAssetId: this.logoAssetId || null,
          acceptsReservations: formValue.acceptsReservations,
          allowsRoomService: formValue.allowsRoomService,
          displayOrder: formValue.displayOrder
        };

        this.store.dispatch(RestaurantsActions.updateRestaurant({
          hotelId: this.data.hotelId,
          restaurantId: this.data.restaurant.id,
          restaurant: updateRequest
        }));
      } else {
        // Create new restaurant
        const createRequest: CreateRestaurantRequest = {
          name: formValue.name,
          code: formValue.code,
          description: formValue.description || null,
          type: formValue.type,
          cuisineType: formValue.cuisineType,
          location: formValue.location || null,
          seatingCapacity: formValue.seatingCapacity,
          openingTime: formValue.openingTime || null,
          closingTime: formValue.closingTime || null,
          contactPhone: formValue.contactPhone || null,
          contactEmail: formValue.contactEmail || null,
          imageAssetId: this.imageAssetId || null,
          logoAssetId: this.logoAssetId || null,
          acceptsReservations: formValue.acceptsReservations,
          allowsRoomService: formValue.allowsRoomService,
          displayOrder: formValue.displayOrder
        };

        this.store.dispatch(RestaurantsActions.createRestaurant({
          hotelId: this.data.hotelId,
          restaurant: createRequest
        }));
      }

      this.dialogRef.close(true);
    } else {
      // Mark all fields as touched to show validation errors
      Object.keys(this.restaurantForm.controls).forEach(key => {
        const control = this.restaurantForm.get(key);
        if (control) {
          control.markAsTouched();
        }
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  // Helper methods for template
  getFieldError(fieldName: string): string {
    const field = this.restaurantForm.get(fieldName);
    if (field && field.invalid && field.touched) {
      if (field.errors?.['required']) {
        return `RESTAURANT.FORM.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
      }
      if (field.errors?.['minlength']) {
        return `RESTAURANT.FORM.VALIDATION.${fieldName.toUpperCase()}_MIN_LENGTH`;
      }
      if (field.errors?.['maxlength']) {
        return `RESTAURANT.FORM.VALIDATION.${fieldName.toUpperCase()}_MAX_LENGTH`;
      }
      if (field.errors?.['min']) {
        return `RESTAURANT.FORM.VALIDATION.${fieldName.toUpperCase()}_MIN`;
      }
      if (field.errors?.['max']) {
        return `RESTAURANT.FORM.VALIDATION.${fieldName.toUpperCase()}_MAX`;
      }
      if (field.errors?.['pattern']) {
        if (fieldName === 'code') {
          return 'RESTAURANT.FORM.VALIDATION.CODE_PATTERN';
        }
        if (fieldName === 'contactPhone') {
          return 'RESTAURANT.FORM.VALIDATION.PHONE_PATTERN';
        }
      }
      if (field.errors?.['email']) {
        return 'RESTAURANT.FORM.VALIDATION.EMAIL_INVALID';
      }
      if (field.errors?.['operatingHours']) {
        return 'VALIDATION.OPERATING_HOURS';
      }
    }
    return '';
  }

  private getFieldDisplayName(fieldName: string): string {
    const displayNames: Record<string, string> = {
      name: 'Restaurant name',
      code: 'Restaurant code',
      description: 'Description',
      type: 'Restaurant type',
      cuisineType: 'Cuisine type',
      location: 'Location',
      seatingCapacity: 'Seating capacity',
      openingTime: 'Opening time',
      closingTime: 'Closing time',
      contactPhone: 'Phone number',
      contactEmail: 'Email address',
      displayOrder: 'Display order'
    };
    return displayNames[fieldName] || fieldName;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.restaurantForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  // Format time for display
  formatTimeForDisplay(time: string): string {
    if (!time) return '';
    // Ensure time is in HH:MM format
    return time.length === 5 ? time : time + ':00';
  }
}