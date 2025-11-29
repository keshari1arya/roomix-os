import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { RequestType, RequestPriority, CleaningType, CreateHousekeepingRequestRequest } from '../../../../../api-client/models';
import { TokenService } from '../../../../../core/services/token.service';
import { housekeepingItemsListValidator } from '../../../../../shared/validators';

@Component({
    selector: 'app-create-housekeeping-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule,
        ReactiveFormsModule
    ],
    templateUrl: './create-housekeeping-request-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateHousekeepingRequestDialogComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<CreateHousekeepingRequestDialogComponent>);
    private tokenService = inject(TokenService);
    private cdr = inject(ChangeDetectorRef);

    // Component state
    selectedType: RequestType | null = null;
    loading$: Observable<boolean>;
    error$: Observable<string | null>;
    createSuccess$: Observable<boolean>;

    // Forms
    cleaningForm: FormGroup;
    amenityForm: FormGroup;

    // Enums for template
    RequestType = RequestType;
    RequestPriority = RequestPriority;
    CleaningType = CleaningType;

    constructor() {
        this.loading$ = this.store.select(GuestExperienceSelectors.selectHousekeepingLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectHousekeepingError);

        // Initialize forms
        this.cleaningForm = this.fb.group({
            cleaningType: [CleaningType.$1, Validators.required],
            priority: [RequestPriority.$2, Validators.required],
            scheduledForUtc: [null],
            specialRequests: ['', [Validators.maxLength(500)]],
            notes: ['', [Validators.maxLength(1000)]],
            isRecurring: [false],
            recurrencePattern: ['']
        });

        this.amenityForm = this.fb.group({
            requestedItems: ['', [Validators.required, housekeepingItemsListValidator()]],
            notes: ['', [Validators.maxLength(500)]]
        });
    }

    ngOnInit(): void {
        // Subscribe to success actions to close dialog
        this.store.select(GuestExperienceSelectors.selectHousekeepingLoading).subscribe(loading => {
            if (!loading) {
                // Check if we just completed a successful action
                // This is a simplified approach - in a real app you'd track success state
            }
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    onTypeSelect(type: RequestType): void {
        this.selectedType = type;
        this.cdr.markForCheck();
    }

    onBackToTypeSelection(): void {
        this.selectedType = null;
        this.cdr.markForCheck();
    }

    onSubmit(): void {
        if (!this.selectedType) return;

        if (this.selectedType === RequestType.$1) {
            this.submitCleaningRequest();
        } else if (this.selectedType === RequestType.$2) {
            this.submitAmenityRequest();
        }
    }

    private submitCleaningRequest(): void {
        if (this.cleaningForm.valid) {
            const formValue = this.cleaningForm.value;
            const roomId = this.tokenService.getRoomId() || '';
            const request: CreateHousekeepingRequestRequest = {
                roomId: roomId,
                requestType: RequestType.$1,
                priority: formValue.priority,
                notes: formValue.notes,
                cleaning: {
                    cleaningType: formValue.cleaningType,
                    scheduledForUtc: formValue.scheduledForUtc,
                    specialRequests: formValue.specialRequests
                },
                amenity: undefined
            };

            this.store.dispatch(GuestExperienceActions.createHousekeepingRequest({ request }));
            this.dialogRef.close(true);
        }
    }

    private submitAmenityRequest(): void {
        if (this.amenityForm.valid) {
            const formValue = this.amenityForm.value;
            const roomId = this.tokenService.getRoomId() || '';
            const requestedItems = formValue.requestedItems.split(',').map((item: string) => item.trim()).filter((item: string) => item.length > 0);

            const request: CreateHousekeepingRequestRequest = {
                roomId: roomId,
                requestType: RequestType.$2,
                priority: formValue.priority || RequestPriority.$2,
                notes: formValue.notes,
                cleaning: undefined,
                amenity: {
                    requestedItems: requestedItems,
                    notes: formValue.notes
                }
            };

            this.store.dispatch(GuestExperienceActions.createHousekeepingRequest({ request }));
            this.dialogRef.close(true);
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }

    // Helper methods for template
    getCleaningTypeLabel(type: CleaningType): string {
        switch (type) {
            case CleaningType.$1: return 'Standard';
            case CleaningType.$2: return 'Deep';
            case CleaningType.$3: return 'Turn';
            case CleaningType.$4: return 'Checkout';
            default: return 'Unknown';
        }
    }

    getPriorityLabel(priority: RequestPriority): string {
        switch (priority) {
            case RequestPriority.$1: return 'Low';
            case RequestPriority.$2: return 'Normal';
            case RequestPriority.$3: return 'High';
            case RequestPriority.$4: return 'Emergency';
            default: return 'Unknown';
        }
    }

    getPriorityColor(priority: RequestPriority): string {
        switch (priority) {
            case RequestPriority.$1: return 'default';
            case RequestPriority.$2: return 'primary';
            case RequestPriority.$3: return 'warn';
            case RequestPriority.$4: return 'warn';
            default: return 'default';
        }
    }

    isFormValid(): boolean {
        if (!this.selectedType) return false;

        if (this.selectedType === RequestType.$1) {
            return this.cleaningForm.valid;
        } else if (this.selectedType === RequestType.$2) {
            return this.amenityForm.valid;
        }

        return false;
    }

    getFormErrors(form: FormGroup, fieldName: string): string[] {
        const field = form.get(fieldName);
        if (!field || !field.errors || !field.touched) return [];

        const errors = field.errors;
        return Object.keys(errors).map(key => {
            switch (key) {
                case 'required': return `GUEST.HOUSEKEEPING.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
                case 'maxlength': return `GUEST.HOUSEKEEPING.VALIDATION.${fieldName.toUpperCase()}_TOO_LONG`;
                case 'housekeepingItemsList': {
                    const error = errors['housekeepingItemsList'];
                    if (error?.minItems) return 'GUEST.HOUSEKEEPING.VALIDATION.REQUESTED_ITEMS_MIN';
                    if (error?.maxItems) return 'GUEST.HOUSEKEEPING.VALIDATION.REQUESTED_ITEMS_MAX';
                    if (error?.emptyItems) return 'GUEST.HOUSEKEEPING.VALIDATION.REQUESTED_ITEMS_EMPTY';
                    if (error?.invalidFormat) return 'GUEST.HOUSEKEEPING.VALIDATION.REQUESTED_ITEMS_INVALID_FORMAT';
                    return 'GUEST.HOUSEKEEPING.VALIDATION.REQUESTED_ITEMS_INVALID_FORMAT';
                }
                default: return `GUEST.HOUSEKEEPING.VALIDATION.${fieldName.toUpperCase()}_INVALID`;
            }
        });
    }
}
