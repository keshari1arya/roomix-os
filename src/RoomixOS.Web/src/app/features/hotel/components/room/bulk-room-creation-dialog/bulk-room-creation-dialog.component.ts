import { Component, Inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatStepperModule, MatStepper } from '@angular/material/stepper';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { Store } from '@ngrx/store';
import { Subject, takeUntil, Observable } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';

import { AppState } from '../../../../../../store/app.state';
import * as HotelActions from '../../../../store/hotel.actions';
import * as HotelSelectors from '../../../../store/hotel.selectors';
import { RoomType, RoomStatus, RoomAmenity, getRoomTypeDisplayName, getRoomStatusDisplayName, getRoomAmenityDisplayName } from '../../../../models/hotel.models';
import { generateRoomNumbers, RoomNumberPattern, RoomNumberPatternFormat, formatRoomNumberPreview } from '../../../../utils/room-number-pattern.util';

export interface BulkRoomCreationDialogData {
  hotelId: string;
  hotelName: string;
}

@Component({
  selector: 'app-bulk-room-creation-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatStepperModule,
    MatCheckboxModule,
    MatProgressBarModule,
    MatTableModule,
    MatChipsModule,
    TranslateModule
  ],
  templateUrl: './bulk-room-creation-dialog.component.html',
  styleUrls: ['./bulk-room-creation-dialog.component.scss']
})
export class BulkRoomCreationDialogComponent implements OnInit, OnDestroy {
  // Form groups for each step
  commonPropertiesForm!: FormGroup;
  patternForm!: FormGroup;

  // Enums for template
  RoomType = RoomType;
  RoomStatus = RoomStatus;
  RoomAmenity = RoomAmenity;
  RoomNumberPatternFormat = RoomNumberPatternFormat;

  // Helper functions for template
  getRoomTypeDisplayName = getRoomTypeDisplayName;
  getRoomStatusDisplayName = getRoomStatusDisplayName;
  getRoomAmenityDisplayName = getRoomAmenityDisplayName;

  // Room type options
  roomTypeOptions = Object.values(RoomType).filter(v => typeof v === 'number') as RoomType[];
  roomStatusOptions = Object.values(RoomStatus).filter(v => typeof v === 'number') as RoomStatus[];
  roomAmenityOptions = Object.values(RoomAmenity).filter(v => typeof v === 'number') as RoomAmenity[];

  // Pattern preview
  generatedRoomNumbers: string[] = [];
  previewText: string = '';

  // Loading state
  loading$: Observable<boolean>;
  isSubmitting = false;

  private destroy$ = new Subject<void>();

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: BulkRoomCreationDialogData,
    private dialogRef: MatDialogRef<BulkRoomCreationDialogComponent>,
    private fb: FormBuilder,
    private store: Store<AppState>
  ) {
    this.loading$ = this.store.select(HotelSelectors.selectLoading);
    this.createForms();
  }

  ngOnInit(): void {
    // Watch for pattern changes to update preview
    this.patternForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.updatePreview();
      });

    // Watch for bulk create success
    this.store.select(HotelSelectors.selectError)
      .pipe(takeUntil(this.destroy$))
      .subscribe(error => {
        if (error && this.isSubmitting) {
          this.isSubmitting = false;
        }
      });

    // Initial preview update
    this.updatePreview();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private createForms(): void {
    // Step 1: Common Properties
    this.commonPropertiesForm = this.fb.group({
      type: [RoomType.Standard, Validators.required],
      status: [RoomStatus.Available, Validators.required],
      maxOccupancy: [2, [Validators.required, Validators.min(1), Validators.max(20)]],
      baseRate: [0, [Validators.required, Validators.min(0)]],
      floor: [1, [Validators.required, Validators.min(0), Validators.max(100)]],
      description: ['', Validators.maxLength(500)],
      size: [null, Validators.min(0)],
      amenities: [[]],
      isSmokingAllowed: [false],
      hasBalcony: [false],
      hasView: [false],
      specialInstructions: ['', Validators.maxLength(1000)]
    });

    // Step 2: Room Number Pattern
    this.patternForm = this.fb.group({
      format: [RoomNumberPatternFormat.Numeric, Validators.required],
      prefix: ['', [Validators.required, Validators.maxLength(10)]],
      start: [1, [Validators.required, Validators.min(0)]],
      end: [50, [Validators.required, Validators.min(1)]],
      suffix: ['']
    }, { validators: this.patternValidator });

    // Add conditional validator for suffix
    this.patternForm.get('format')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(format => {
        const suffixControl = this.patternForm.get('suffix');
        if (format === RoomNumberPatternFormat.Alphanumeric) {
          suffixControl?.setValidators([Validators.required, Validators.maxLength(5)]);
        } else {
          suffixControl?.clearValidators();
        }
        suffixControl?.updateValueAndValidity();
      });
  }

  private patternValidator(control: AbstractControl): { [key: string]: any } | null {
    const start = control.get('start')?.value;
    const end = control.get('end')?.value;

    if (start != null && end != null && end < start) {
      return { endLessThanStart: true };
    }

    const totalRooms = end - start + 1;
    if (totalRooms > 1000) {
      return { maxBatchSizeExceeded: true };
    }

    return null;
  }

  private updatePreview(): void {
    if (this.patternForm.valid) {
      const pattern: RoomNumberPattern = {
        prefix: this.patternForm.get('prefix')?.value || '',
        start: this.patternForm.get('start')?.value || 1,
        end: this.patternForm.get('end')?.value || 1,
        suffix: this.patternForm.get('suffix')?.value || null,
        format: this.patternForm.get('format')?.value || RoomNumberPatternFormat.Numeric
      };

      this.generatedRoomNumbers = generateRoomNumbers(pattern);
      this.previewText = formatRoomNumberPreview(this.generatedRoomNumbers, 10);
    } else {
      this.generatedRoomNumbers = [];
      this.previewText = '';
    }
  }

  onStepChange(stepper: MatStepper, stepIndex: number): void {
    // Validate current step before allowing navigation
    if (stepIndex === 0 && this.commonPropertiesForm.invalid) {
      this.markFormGroupTouched(this.commonPropertiesForm);
      stepper.selectedIndex = 0;
      return;
    }
    if (stepIndex === 1 && this.patternForm.invalid) {
      this.markFormGroupTouched(this.patternForm);
      stepper.selectedIndex = 1;
      return;
    }
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      }
    });
  }

  onSubmit(stepper: MatStepper): void {
    if (this.commonPropertiesForm.invalid || this.patternForm.invalid) {
      this.markFormGroupTouched(this.commonPropertiesForm);
      this.markFormGroupTouched(this.patternForm);
      return;
    }

    this.isSubmitting = true;

    // Build request
    const request = {
      commonProperties: {
        type: this.commonPropertiesForm.get('type')?.value,
        status: this.commonPropertiesForm.get('status')?.value,
        maxOccupancy: this.commonPropertiesForm.get('maxOccupancy')?.value,
        baseRate: this.commonPropertiesForm.get('baseRate')?.value,
        floor: this.commonPropertiesForm.get('floor')?.value,
        description: this.commonPropertiesForm.get('description')?.value || '',
        size: this.commonPropertiesForm.get('size')?.value,
        amenities: this.commonPropertiesForm.get('amenities')?.value || [],
        isSmokingAllowed: this.commonPropertiesForm.get('isSmokingAllowed')?.value || false,
        hasBalcony: this.commonPropertiesForm.get('hasBalcony')?.value || false,
        hasView: this.commonPropertiesForm.get('hasView')?.value || false,
        specialInstructions: this.commonPropertiesForm.get('specialInstructions')?.value || null,
        currency: 'USD'
      },
      roomNumberPattern: {
        prefix: this.patternForm.get('prefix')?.value,
        start: this.patternForm.get('start')?.value,
        end: this.patternForm.get('end')?.value,
        suffix: this.patternForm.get('suffix')?.value || null,
        format: this.patternForm.get('format')?.value
      }
    };

    // Dispatch action
    this.store.dispatch(HotelActions.bulkCreateRooms({
      hotelId: this.data.hotelId,
      request
    }));

    // Watch for success
    this.store.select(HotelSelectors.selectLoading)
      .pipe(takeUntil(this.destroy$))
      .subscribe(loading => {
        if (!loading && this.isSubmitting) {
          // Check if there's an error
          this.store.select(HotelSelectors.selectError)
            .pipe(takeUntil(this.destroy$))
            .subscribe(error => {
              if (!error) {
                // Success - close dialog
                this.dialogRef.close(true);
              }
              this.isSubmitting = false;
            });
        }
      });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  get totalRooms(): number {
    return this.generatedRoomNumbers.length;
  }

  onAmenityChange(amenity: RoomAmenity, checked: boolean): void {
    const currentAmenities = this.commonPropertiesForm.get('amenities')?.value || [];
    if (checked) {
      if (!currentAmenities.includes(amenity)) {
        this.commonPropertiesForm.patchValue({
          amenities: [...currentAmenities, amenity]
        });
      }
    } else {
      this.commonPropertiesForm.patchValue({
        amenities: currentAmenities.filter((a: RoomAmenity) => a !== amenity)
      });
    }
  }
}

