import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router, RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { take, filter } from 'rxjs/operators';
import { firstValueFrom } from 'rxjs';

// Asset Upload Component
import { AssetUploadComponent, AssetUploadConfig } from '../../../../shared/components/asset-upload/asset-upload.component';

import { AppState } from '../../../../store/app.state';
import * as HotelActions from '../../store/hotel.actions';
import * as HotelSelectors from '../../store/hotel.selectors';
import {
    HotelType,
    ServiceDepartments,
    CreateHotelRequest,
    UpdateHotelRequest
} from '../../models/hotel.models';
import { HotelResponse } from 'src/app/api-client/models';

@Component({
    selector: 'app-hotel-form',
    standalone: true,
    imports: [
        CommonModule,
        TablerIconsModule,
        MatFormFieldModule,
        MatInputModule,
        MatSelectModule,
        MatButtonModule,
        MatCardModule,
        MatIconModule,
        MatProgressSpinnerModule,
        MatSnackBarModule,
        MatChipsModule,
        MatDividerModule,
        MatTooltipModule,
        MatRadioModule,
        MatCheckboxModule,
        MatDatepickerModule,

        ReactiveFormsModule,
        TranslateModule,
        RouterModule,

        // Asset Upload
        AssetUploadComponent,
    ],
    templateUrl: './hotel-form.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HotelFormComponent implements OnInit {
    @Input() mode: 'create' | 'edit';
    @Input() hotelId?: string;
    @Output() formSubmit = new EventEmitter<any>();
    @Output() formCancel = new EventEmitter<void>();

    hotelForm: FormGroup;
    hotel$ = this.store.select(HotelSelectors.selectSelectedHotel);
    isCreating$ = this.store.select(HotelSelectors.selectLoading);
    isUpdating$ = this.store.select(HotelSelectors.selectLoading);
    error$ = this.store.select(HotelSelectors.selectError);
    createSuccess$ = this.store.select(HotelSelectors.selectLoading);
    updateSuccess$ = this.store.select(HotelSelectors.selectLoading);

    // Enums for template
    hotelTypes = Object.values(HotelType).filter(value => typeof value === 'number') as HotelType[];
    serviceDepartments = Object.values(ServiceDepartments).filter(value => typeof value === 'number') as ServiceDepartments[];
    selectedServices: ServiceDepartments = ServiceDepartments.$0;


    // Time picker options
    hours = Array.from({ length: 12 }, (_, i) => i + 1);
    minutes = Array.from({ length: 60 }, (_, i) => i.toString().padStart(2, '0'));
    amPmOptions = ['AM', 'PM'];

    // Form population tracking
    formPopulated = false;

    // Asset Management
    logoAssetId?: string;
    backgroundAssetId?: string;

    // Asset upload configurations
    logoConfig: AssetUploadConfig = {
        category: 'hotel',
        type: 'logo',
        accept: 'image/*',
        placeholder: 'Upload hotel logo',
        maxSize: 5 * 1024 * 1024 // 5MB
    };

    backgroundConfig: AssetUploadConfig = {
        category: 'hotel',
        type: 'background',
        accept: 'image/*',
        placeholder: 'Upload background image',
        maxSize: 10 * 1024 * 1024 // 10MB
    };

    constructor(
        private fb: FormBuilder,
        private store: Store<AppState>,
        private router: Router
    ) {
        this.hotelForm = this.fb.group({
            // Basic Information
            name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(200)]],
            code: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(20), Validators.pattern(/^[A-Z0-9_]+$/)]],
            description: ['', [Validators.maxLength(1000)]],
            type: [HotelType.$0, Validators.required],
            starRating: [3, [Validators.required, Validators.min(1), Validators.max(5)]],

            // Address Information
            addressLine1: ['', [Validators.required, Validators.maxLength(200)]],
            addressLine2: ['', [Validators.maxLength(200)]],
            city: ['', [Validators.required, Validators.maxLength(100)]],
            state: ['', [Validators.required, Validators.maxLength(100)]],
            country: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
            postalCode: ['', [Validators.required, Validators.maxLength(20)]],

            // Contact Information
            phone: ['', [Validators.required, Validators.pattern(/^\+?[1-9]\d{6,14}$/)]],
            email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
            website: ['', [Validators.pattern(/^https?:\/\/.+/)]],

            // Operations - Time picker fields
            checkInHour: [12, [Validators.required]],
            checkInMinute: ['00', [Validators.required]],
            checkInAmPm: ['PM', [Validators.required]],
            checkOutHour: [11, [Validators.required]],
            checkOutMinute: ['00', [Validators.required]],
            checkOutAmPm: ['AM', [Validators.required]],
            currency: ['INR', [Validators.required, Validators.minLength(3), Validators.maxLength(3), Validators.pattern(/^[A-Z]{3}$/)]],
            timeZone: ['Asia/Kolkata', [Validators.required, Validators.maxLength(50)]]
        });

        // Transform code input to uppercase
        this.hotelForm.get('code')?.valueChanges.subscribe(value => {
            if (value && value !== value.toUpperCase()) {
                this.hotelForm.get('code')?.setValue(value.toUpperCase(), { emitEvent: false });
            }
        });
    }

    ngOnInit(): void {
        // Clear any previous errors
        this.store.dispatch(HotelActions.clearHotelError());

        if (this.mode === 'edit' && this.hotelId) {
            // Load hotel data for editing
            this.store.dispatch(HotelActions.loadHotel({ hotelId: this.hotelId }));
            
            // Subscribe to hotel data and populate form when available
            this.hotel$.pipe(
                filter(hotel => hotel !== null), // Wait for actual hotel data
                take(1) // Take only the first emission with data
            ).subscribe(hotel => {
                if (hotel && !this.formPopulated) {
                    this.populateForm(hotel);
                }
            });
        }
    }

    get f() {
        return this.hotelForm.controls;
    }


    populateForm(hotel: HotelResponse): string {
        // Only populate if not already done and hotel data is available
        if (!this.formPopulated && hotel) {
            // Populate basic information
            this.hotelForm.patchValue({
                name: hotel.name,
                code: hotel.code,
                description: hotel.description,
                type: hotel.type,
                starRating: hotel.starRating,

                // Address information
                addressLine1: hotel.addressLine1,
                addressLine2: hotel.addressLine2,
                city: hotel.city,
                state: hotel.state,
                country: hotel.country,
                postalCode: hotel.postalCode,

                // Contact information
                phone: hotel.phone,
                email: hotel.email,
                website: hotel.website,

                // Operations - Parse time strings
                ...this.parseTimeFields(hotel.checkInTime, 'checkIn'),
                ...this.parseTimeFields(hotel.checkOutTime, 'checkOut'),
                currency: hotel.currency,
                timeZone: hotel.timeZone
            });

            // Set selected services
            if (hotel.services !== undefined && hotel.services !== null) {
                this.selectedServices = hotel.services;
            }

            // Set existing asset IDs for edit mode
            this.logoAssetId = hotel.logoAssetId || undefined;
            this.backgroundAssetId = hotel.backgroundAssetId || undefined;

            // Mark form as populated
            this.formPopulated = true;
        }

        return '';
    }

    onSubmit(): void {
        if (this.hotelForm.valid) {
            const formValue = this.hotelForm.value;

            if (this.mode === 'create') {
                const createRequest: CreateHotelRequest = {
                    ...formValue,
                    checkInTime: this.checkInTime,
                    checkOutTime: this.checkOutTime,
                    services: this.selectedServices,
                    logoAssetId: this.logoAssetId,
                    backgroundAssetId: this.backgroundAssetId
                };
                this.store.dispatch(HotelActions.createHotel({ request: createRequest }));
            } else if (this.mode === 'edit' && this.hotelId) {
                // Get hotel from store for update
                this.updateHotelAsync(formValue);
            }
        } else {
            // Mark all fields as touched to show validation errors
            Object.keys(this.hotelForm.controls).forEach(key => {
                const control = this.hotelForm.get(key);
                control?.markAsTouched();
            });
        }
    }

    private async updateHotelAsync(formValue: any): Promise<void> {
        try {
            const hotel = await firstValueFrom(this.hotel$.pipe(take(1)));
            if (hotel && hotel.id) {
                const updateRequest: UpdateHotelRequest = {
                    ...formValue,
                    checkInTime: this.checkInTime,
                    checkOutTime: this.checkOutTime,
                    services: this.selectedServices,
                    logoAssetId: this.logoAssetId,
                    backgroundAssetId: this.backgroundAssetId
                };
                this.store.dispatch(HotelActions.updateHotel({
                    hotelId: hotel.id,
                    request: updateRequest
                }));
            }
        } catch (error) {
            console.error('Error getting hotel data:', error);
        }
    }

    onCancel(): void {
        if (this.mode === 'create') {
            this.router.navigate(['/hotel']);
        } else {
            this.router.navigate(['/hotel']);
        }
    }

    // Helper methods for validation
    hasError(fieldName: string): boolean {
        const field = this.hotelForm.get(fieldName);
        return !!(field && field.touched && field.errors);
    }

    getErrorMessage(fieldName: string): string {
        const field = this.hotelForm.get(fieldName);
        if (field && field.touched && field.errors) {
            if (field.errors['required']) {
                return `HOTEL.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
            }
            if (field.errors['email']) {
                return 'HOTEL.VALIDATION.INVALID_EMAIL';
            }
            if (field.errors['minlength']) {
                return `HOTEL.VALIDATION.${fieldName.toUpperCase()}_MIN_LENGTH`;
            }
            if (field.errors['maxlength']) {
                return `HOTEL.VALIDATION.${fieldName.toUpperCase()}_MAX_LENGTH`;
            }
            if (field.errors['pattern']) {
                return `HOTEL.VALIDATION.${fieldName.toUpperCase()}_PATTERN`;
            }
        }
        return '';
    }

    // Service selection methods
    toggleService(service: ServiceDepartments): void {
        if (this.selectedServices & service) {
            this.selectedServices = this.selectedServices & ~service;
        } else {
            this.selectedServices = this.selectedServices | service;
        }
    }

    isServiceSelected(service: ServiceDepartments): boolean {
        return (this.selectedServices & service) !== 0;
    }



    getServiceDepartmentName(service: ServiceDepartments): string {
        const nameMap: Record<ServiceDepartments, string> = {
            [ServiceDepartments.$0]: 'None',
            [ServiceDepartments.$1]: 'Restaurant',
            [ServiceDepartments.$2]: 'Spa',
            [ServiceDepartments.$4]: 'Transport',
            [ServiceDepartments.$8]: 'Housekeeping',
            [ServiceDepartments.$16]: 'Maintenance',
            [ServiceDepartments.$32]: 'Laundry',
            [ServiceDepartments.$64]: 'Minibar',
            [ServiceDepartments.$127]: 'Guest Services'
        };
        return nameMap[service] || 'Unknown';
    }

    getHotelTypeDisplayName(type: HotelType): string {
        const typeMap: Record<HotelType, string> = {
            [HotelType.$0]: 'Hotel',
            [HotelType.$1]: 'Resort',
            [HotelType.$2]: 'Motel',
            [HotelType.$3]: 'Bed & Breakfast',
            [HotelType.$4]: 'Extended Stay',
            [HotelType.$5]: 'Boutique Hotel',
            [HotelType.$6]: 'Luxury Hotel',
            [HotelType.$7]: 'Business Hotel',
            [HotelType.$8]: 'Airport Hotel',
            [HotelType.$9]: 'Casino Hotel',
            [HotelType.$10]: 'Conference Hotel',
            [HotelType.$11]: 'Spa Hotel',
            [HotelType.$12]: 'All-Inclusive Resort'
        };
        return typeMap[type] || 'Hotel';
    }

    get submitButtonText(): string {
        return this.mode === 'create' ? 'HOTEL.CREATE.CREATE_BUTTON' : 'HOTEL.EDIT.UPDATE_BUTTON';
    }

    get pageTitle(): string {
        return this.mode === 'create' ? 'HOTEL.CREATE.TITLE' : 'HOTEL.EDIT.TITLE';
    }

    get pageSubtitle(): string {
        return this.mode === 'create' ? 'HOTEL.CREATE.SUBTITLE' : 'HOTEL.EDIT.SUBTITLE';
    }

    // Helper methods for time conversion
    private parseTimeFields(timeString: string, prefix: string): any {
        const parsed = this.parseTimeString(timeString);
        return {
            [`${prefix}Hour`]: parsed.hour,
            [`${prefix}Minute`]: parsed.minute,
            [`${prefix}AmPm`]: parsed.amPm
        };
    }

    private parseTimeString(timeString: string): { hour: number, minute: string, amPm: string } {
        if (!timeString) return { hour: 12, minute: '00', amPm: 'PM' };

        const match = timeString.match(/(\d{1,2}):(\d{2})\s*(AM|PM)/i);
        if (match) {
            return {
                hour: parseInt(match[1]),
                minute: match[2],
                amPm: match[3].toUpperCase()
            };
        }

        // Fallback for 24-hour format
        const match24 = timeString.match(/(\d{1,2}):(\d{2})/);
        if (match24) {
            let hour = parseInt(match24[1]);
            const minute = match24[2];
            const amPm = hour >= 12 ? 'PM' : 'AM';
            if (hour === 0) hour = 12;
            else if (hour > 12) hour = hour - 12;
            return { hour, minute, amPm };
        }

        return { hour: 12, minute: '00', amPm: 'PM' };
    }

    private formatTimeString(hour: number, minute: string, amPm: string): string {
        return `${hour}:${minute} ${amPm}`;
    }

    // Getter methods for form values
    get checkInTime(): string {
        const hour = this.hotelForm.get('checkInHour')?.value || 12;
        const minute = this.hotelForm.get('checkInMinute')?.value || '00';
        const amPm = this.hotelForm.get('checkInAmPm')?.value || 'PM';
        return this.formatTimeString(hour, minute, amPm);
    }

    get checkOutTime(): string {
        const hour = this.hotelForm.get('checkOutHour')?.value || 11;
        const minute = this.hotelForm.get('checkOutMinute')?.value || '00';
        const amPm = this.hotelForm.get('checkOutAmPm')?.value || 'AM';
        return this.formatTimeString(hour, minute, amPm);
    }

    // Asset upload event handlers
    onLogoUploaded(assetId: string): void {
        console.log('Logo uploaded:', assetId);
        this.logoAssetId = assetId;
    }

    onLogoRemoved(): void {
        console.log('Logo removed');
        this.logoAssetId = undefined;
    }

    onBackgroundUploaded(assetId: string): void {
        console.log('Background uploaded:', assetId);
        this.backgroundAssetId = assetId;
    }

    onBackgroundRemoved(): void {
        console.log('Background removed');
        this.backgroundAssetId = undefined;
    }

}
