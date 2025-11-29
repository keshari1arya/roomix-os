import { ChangeDetectionStrategy, Component, inject, Inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { filter, takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { TreatmentResponse } from '../../../../api-client/models';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId } from '../../../../store/app.selectors';
import { spaDurationAlignmentValidator } from '../../../../shared/validators/business.validators';
import { SPA_CONSTANTS } from '../../constants/spa.constants';

export interface VariantDialogData {
    treatment: TreatmentResponse;
    variant?: any; // For edit mode
    isEdit: boolean;
    hotelId?: string;
}

@Component({
    selector: 'app-spa-variant-dialog',
    standalone: true,
    imports: [CommonModule, MaterialModule, IconModule, ReactiveFormsModule],
    templateUrl: './spa-variant-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SpaVariantDialogComponent implements OnInit, OnDestroy {
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private spaFacade = inject(SpaFacade);
    private dialogRef = inject(MatDialogRef<SpaVariantDialogComponent>);
    private data = inject<VariantDialogData>(MAT_DIALOG_DATA);
    private destroy$ = new Subject<void>();

    variantForm!: FormGroup;
    isEditMode = false;
    loading = false;
    hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
    hotelId: string | null = null;

    constructor() {
        this.variantForm = this.createForm();
    }

    ngOnInit(): void {
        this.isEditMode = this.data.isEdit;

        // Get hotelId from data or store
        if (this.data.hotelId) {
            this.hotelId = this.data.hotelId;
        } else {
            this.hotelId$.pipe(
                filter(id => !!id),
                takeUntil(this.destroy$)
            ).subscribe(hotelId => {
                this.hotelId = hotelId;
            });
        }

        if (this.isEditMode && this.data.variant) {
            this.populateForm(this.data.variant);
        }
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    createForm(): FormGroup {
        return this.fb.group({
            name: ['', [Validators.minLength(2), Validators.maxLength(50)]], // Remove required, API doesn't require it
            durationMinutes: [
                '', 
                [
                    Validators.required, 
                    Validators.min(SPA_CONSTANTS.SLOT_ALIGNMENT_MINUTES), // Min 15 minutes
                    Validators.max(SPA_CONSTANTS.MAX_SLOT_DURATION_MINUTES), // Max 180 minutes (3 hours)
                    spaDurationAlignmentValidator(SPA_CONSTANTS.SLOT_ALIGNMENT_MINUTES) // Must be multiple of 15
                ]
            ],
            variantPrice: ['', [Validators.min(0), Validators.max(10000)]], // Remove required, add max(10000)
            isDefault: [false],
        });
    }

    populateForm(variant: any): void {
        this.variantForm.patchValue({
            name: variant.name,
            durationMinutes: variant.durationMinutes,
            variantPrice: variant.variantPrice,
            isDefault: variant.isDefault || false,
        });
    }

    onSubmit(): void {
        if (this.variantForm.valid) {
            this.loading = true;
            const formData = this.variantForm.value;

            if (this.isEditMode) {
                // Update existing variant
                this.updateVariant(formData);
            } else {
                // Create new variant
                this.createVariant(formData);
            }
        }
    }

    createVariant(formData: any): void {
        if (!this.hotelId || !this.data.treatment.id) return;

        this.spaFacade.createTreatmentVariant(this.hotelId, this.data.treatment.id, formData);

        // Close dialog after API call
        setTimeout(() => {
            this.loading = false;
            this.dialogRef.close({ success: true, action: 'create', data: formData });
        }, 1000);
    }

    updateVariant(formData: any): void {
        if (!this.hotelId || !this.data.treatment.id || !this.data.variant?.id) return;

        this.spaFacade.updateTreatmentVariant(this.hotelId, this.data.treatment.id, this.data.variant.id, formData);

        // Close dialog after API call
        setTimeout(() => {
            this.loading = false;
            this.dialogRef.close({ success: true, action: 'update', data: formData });
        }, 1000);
    }

    onCancel(): void {
        this.dialogRef.close({ success: false });
    }

    getTitle(): string {
        return this.isEditMode ? 'Edit Variant' : 'Add New Variant';
    }

    getSubmitButtonText(): string {
        return this.isEditMode ? 'Update Variant' : 'Create Variant';
    }
}
