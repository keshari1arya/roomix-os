import { Component, Inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialogRef, MatDialogTitle, MatDialogContent, MatDialogActions, MatDialogClose, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';

import { AppState } from '../../../../../store/app.state';
import * as HotelActions from '../../../store/hotel.actions';
import * as HotelSelectors from '../../../store/hotel.selectors';
import { Room, RoomType, RoomStatus, RoomAmenity, CreateRoomRequest, UpdateRoomRequest, getRoomTypeDisplayName, getRoomStatusDisplayName, getRoomAmenityDisplayName, getRoomAmenityIcon } from '../../../models/hotel.models';

export interface RoomDialogData {
  mode: 'create' | 'edit';
  hotelId: string;
  room?: Room;
}

@Component({
  selector: 'app-room-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatChipsModule,
    MatCheckboxModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDialogTitle,
    MatDialogContent,
    MatDialogActions,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './room-dialog.component.html'
})
export class RoomDialogComponent {
  roomForm!: FormGroup;
  isEditMode = false;
  formPopulated = false;

  // Observables for template
  loading$: Observable<boolean> = this.store.select(HotelSelectors.selectLoading);

  // Enum references for template
  RoomType = RoomType;
  RoomStatus = RoomStatus;
  RoomAmenity = RoomAmenity;

  // Helper methods for template
  getRoomTypeDisplayName = getRoomTypeDisplayName;
  getRoomStatusDisplayName = getRoomStatusDisplayName;
  getRoomAmenityDisplayName = getRoomAmenityDisplayName;
  getRoomAmenityIcon = getRoomAmenityIcon;

  // Available options for dropdowns
  availableTypes = [
    { value: RoomType.$0, label: 'Standard' },
    { value: RoomType.$1, label: 'Deluxe' },
    { value: RoomType.$2, label: 'Suite' },
    { value: RoomType.$3, label: 'Executive' },
    { value: RoomType.$4, label: 'Presidential' }
  ];

  availableStatuses = [
    { value: RoomStatus.$0, label: 'Available' },
    { value: RoomStatus.$1, label: 'Occupied' },
    { value: RoomStatus.$2, label: 'Out of Order' },
    { value: RoomStatus.$3, label: 'Maintenance' },
    { value: RoomStatus.$4, label: 'Cleaning' }
  ];

  availableAmenities = [
    { value: RoomAmenity.$0, label: 'WiFi', icon: 'wifi' },
    { value: RoomAmenity.$1, label: 'TV', icon: 'tv' },
    { value: RoomAmenity.$2, label: 'Mini Bar', icon: 'glass' },
    { value: RoomAmenity.$4, label: 'Safe', icon: 'lock' },
    { value: RoomAmenity.$8, label: 'Balcony', icon: 'home' },
    { value: RoomAmenity.$16, label: 'Ocean View', icon: 'eye' },
    { value: RoomAmenity.$32, label: 'Air Conditioning', icon: 'snowflake' },
    { value: RoomAmenity.$64, label: 'Room Service', icon: 'bell' }
  ];

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<RoomDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: RoomDialogData
  ) {
    this.isEditMode = data.mode === 'edit';
    this.initializeForm();
    
    if (this.isEditMode && data.room) {
      this.populateForm(data.room);
    }
  }

  private initializeForm(): void {
    this.roomForm = this.fb.group({
      roomNumber: ['', [Validators.required, Validators.maxLength(10)]],
      type: [RoomType.$0, Validators.required],
      status: [RoomStatus.$0, Validators.required],
      floor: [1, [Validators.required, Validators.min(0), Validators.max(100)]],
      maxOccupancy: [2, [Validators.required, Validators.min(1), Validators.max(20)]],
      amenities: [[], this.amenitiesCountValidator],
      isSmokingAllowed: [false],
      hasBalcony: [false],
      hasView: [false]
    });
  }

  private amenitiesCountValidator(control: any) {
    const amenities = control.value;
    if (Array.isArray(amenities) && amenities.length > 20) {
      return { maxAmenities: { message: 'Cannot have more than 20 amenities' } };
    }
    return null;
  }

  private populateForm(room: Room): void {
    this.roomForm.patchValue({
      roomNumber: room.roomNumber,
      type: room.type,
      status: room.status,
      floor: room.floor,
      maxOccupancy: room.maxOccupancy,
      amenities: room.amenities || [],
      isSmokingAllowed: room.isSmokingAllowed,
      hasBalcony: room.hasBalcony,
      hasView: room.hasView
    });
    this.formPopulated = true;
  }

  onSubmit(): void {
    if (this.roomForm.valid) {
      const formValue = this.roomForm.value;

      if (this.isEditMode && this.data.room) {
        const updateRequest: UpdateRoomRequest = {
          roomNumber: formValue.roomNumber,
          type: formValue.type,
          status: formValue.status,
          floor: formValue.floor,
          maxOccupancy: formValue.maxOccupancy,
          amenities: formValue.amenities,
          isSmokingAllowed: formValue.isSmokingAllowed,
          hasBalcony: formValue.hasBalcony,
          hasView: formValue.hasView
        };

        this.store.dispatch(HotelActions.updateRoom({ 
          hotelId: this.data.hotelId, 
          roomId: this.data.room!.id!, 
          request: updateRequest 
        }));
      } else {
        const createRequest: CreateRoomRequest = {
          hotelId: this.data.hotelId,
          roomNumber: formValue.roomNumber,
          type: formValue.type,
          status: formValue.status,
          floor: formValue.floor,
          maxOccupancy: formValue.maxOccupancy,
          amenities: formValue.amenities,
          isSmokingAllowed: formValue.isSmokingAllowed,
          hasBalcony: formValue.hasBalcony,
          hasView: formValue.hasView
        };

        this.store.dispatch(HotelActions.createRoom({ 
          hotelId: this.data.hotelId, 
          request: createRequest 
        }));
      }

      // Close dialog after action
      this.dialogRef.close(true);
    } else {
      this.markFormGroupTouched();
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  private markFormGroupTouched(): void {
    Object.keys(this.roomForm.controls).forEach(key => {
      const control = this.roomForm.get(key);
      control?.markAsTouched();
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.roomForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.roomForm.get(fieldName);
    if (field && field.errors && field.touched) {
      const errors = field.errors;
      if (errors['required']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
      if (errors['maxlength']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_MAX_LENGTH`;
      if (errors['min']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_MIN`;
      if (errors['max']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_MAX`;
      if (errors['amenitiesCount']) return 'ROOM.FORM.VALIDATION.AMENITIES_COUNT';
    }
    return '';
  }
}
