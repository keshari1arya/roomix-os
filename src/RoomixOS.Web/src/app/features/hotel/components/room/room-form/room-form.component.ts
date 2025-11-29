import { Component, OnInit, Input, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../../store/app.state';
import * as HotelActions from '../../../store/hotel.actions';
import * as HotelSelectors from '../../../store/hotel.selectors';
import { Room, RoomType, RoomStatus, RoomAmenity, CreateRoomRequest, UpdateRoomRequest, getRoomTypeDisplayName, getRoomStatusDisplayName, getRoomAmenityDisplayName, getRoomAmenityIcon } from '../../../models/hotel.models';

@Component({
  selector: 'app-room-form',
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
    TranslateModule,
    TablerIconsModule,
  ],
  templateUrl: './room-form.component.html'
})
export class RoomFormComponent implements OnInit {
  @Input() hotelId!: string;
  @Input() roomId?: string; // If provided, we're editing

  roomForm!: FormGroup;
  isEditMode = false;
  formPopulated = false;

  // Observables for template
  loading$: Observable<boolean> = this.store.select(HotelSelectors.selectLoading);
  selectedRoom$: Observable<Room | null> = this.store.select(HotelSelectors.selectSelectedRoom);

  // Enum references for template
  RoomType = RoomType;
  RoomStatus = RoomStatus;
  RoomAmenity = RoomAmenity;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar
  ) {
    this.initializeForm();
  }

  ngOnInit(): void {
    this.isEditMode = !!this.roomId;
    
    if (this.isEditMode && this.roomId) {
      this.store.dispatch(HotelActions.loadRoom({ hotelId: this.hotelId, roomId: this.roomId }));
    }
  }

  // Getter to handle form population in edit mode
  get currentRoom() {
    return this.selectedRoom$;
  }

  populateForm(room: Room): string {
    if (!this.formPopulated) {
      this.roomForm.patchValue({
        roomNumber: room.roomNumber,
        type: room.type,
        status: room.status,
        floor: room.floor,
        baseRate: room.baseRate,
        maxOccupancy: room.maxOccupancy,
        size: room.size,
        description: room.description,
        amenities: room.amenities || [],
        isSmokingAllowed: room.isSmokingAllowed,
        hasBalcony: room.hasBalcony,
        hasView: room.hasView,
        specialInstructions: room.specialInstructions,
      });

      this.formPopulated = true;
    }
    return '';
  }

  private initializeForm(): void {
    this.roomForm = this.fb.group({
      roomNumber: ['', [Validators.required, Validators.maxLength(10)]],
      type: [RoomType.$0, Validators.required],
      status: [RoomStatus.$0, Validators.required],
      floor: [1, [Validators.required, Validators.min(0), Validators.max(100)]],
      baseRate: [0, [Validators.required, Validators.min(0), Validators.max(10000)]],
      maxOccupancy: [2, [Validators.required, Validators.min(1), Validators.max(20)]],
      size: [0, [Validators.required, Validators.min(0), Validators.max(10000)]],
      description: ['', Validators.maxLength(500)],
      amenities: [[], this.amenitiesCountValidator],
      isSmokingAllowed: [false],
      hasBalcony: [false],
      hasView: [false],
      specialInstructions: ['', Validators.maxLength(1000)]
    });
  }

  private amenitiesCountValidator(control: any) {
    const amenities = control.value;
    if (Array.isArray(amenities) && amenities.length > 20) {
      return { maxAmenities: { message: 'Cannot have more than 20 amenities' } };
    }
    return null;
  }



  onSubmit(): void {
    if (this.roomForm.valid) {
      const formValue = this.roomForm.value;

      if (this.isEditMode && this.roomId) {
        const updateRequest: UpdateRoomRequest = {
          roomNumber: formValue.roomNumber,
          type: formValue.type,
          status: formValue.status,
          floor: formValue.floor,
          baseRate: formValue.baseRate,
          maxOccupancy: formValue.maxOccupancy,
          size: formValue.size,
          description: formValue.description,
          amenities: formValue.amenities,
          isSmokingAllowed: formValue.isSmokingAllowed,
          hasBalcony: formValue.hasBalcony,
          hasView: formValue.hasView,
          specialInstructions: formValue.specialInstructions
        };

        this.store.dispatch(HotelActions.updateRoom({ 
          hotelId: this.hotelId, 
          roomId: this.roomId, 
          request: updateRequest 
        }));
      } else {
        const createRequest: CreateRoomRequest = {
          hotelId: this.hotelId,
          roomNumber: formValue.roomNumber,
          type: formValue.type,
          status: formValue.status,
          floor: formValue.floor,
          baseRate: formValue.baseRate,
          maxOccupancy: formValue.maxOccupancy,
          size: formValue.size,
          description: formValue.description,
          amenities: formValue.amenities,
          isSmokingAllowed: formValue.isSmokingAllowed,
          hasBalcony: formValue.hasBalcony,
          hasView: formValue.hasView,
          specialInstructions: formValue.specialInstructions
        };

        this.store.dispatch(HotelActions.createRoom({ 
          hotelId: this.hotelId, 
          request: createRequest 
        }));
      }
    } else {
      this.markFormGroupTouched();
    }
  }

  onCancel(): void {
    this.router.navigate(['/hotel', this.hotelId, 'rooms']);
  }

  private markFormGroupTouched(): void {
    Object.keys(this.roomForm.controls).forEach(key => {
      const control = this.roomForm.get(key);
      control?.markAsTouched();
    });
  }

  // Helper methods for template
  getRoomTypeDisplayName = getRoomTypeDisplayName;
  getRoomStatusDisplayName = getRoomStatusDisplayName;
  getRoomAmenityDisplayName = getRoomAmenityDisplayName;
  getRoomAmenityIcon = getRoomAmenityIcon;

  // Get available room types for dropdown
  get availableTypes(): { value: RoomType; label: string }[] {
    return Object.values(RoomType)
      .filter(value => typeof value === 'number')
      .map(value => ({
        value: value as RoomType,
        label: getRoomTypeDisplayName(value as RoomType)
      }));
  }

  // Get available room statuses for dropdown
  get availableStatuses(): { value: RoomStatus; label: string }[] {
    return Object.values(RoomStatus)
      .filter(value => typeof value === 'number')
      .map(value => ({
        value: value as RoomStatus,
        label: getRoomStatusDisplayName(value as RoomStatus)
      }));
  }

  // Get available amenities for selection
  get availableAmenities(): { value: RoomAmenity; label: string; icon: string }[] {
    return Object.values(RoomAmenity)
              .filter(value => typeof value === 'number' && value !== RoomAmenity.$0)
      .map(value => ({
        value: value as RoomAmenity,
        label: getRoomAmenityDisplayName(value as RoomAmenity),
        icon: getRoomAmenityIcon(value as RoomAmenity)
      }));
  }

  // Form validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.roomForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.roomForm.get(fieldName);
    if (field && field.errors && field.touched) {
      if (field.errors['required']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
      if (field.errors['min']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_MIN`;
      if (field.errors['max']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_MAX`;
      if (field.errors['maxlength']) return `ROOM.FORM.VALIDATION.${fieldName.toUpperCase()}_MAX_LENGTH`;
      if (field.errors['amenitiesCount']) return 'ROOM.FORM.VALIDATION.AMENITIES_COUNT';
    }
    return '';
  }
}
