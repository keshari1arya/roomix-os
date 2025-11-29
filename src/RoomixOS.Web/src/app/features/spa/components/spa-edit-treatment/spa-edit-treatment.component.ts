import { ChangeDetectionStrategy, ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { TreatmentResponse } from '../../../../api-client/models';
import { Observable, of, firstValueFrom } from 'rxjs';
import { filter, map, switchMap, take, skip, shareReplay } from 'rxjs/operators';
import { AssetUploadComponent, AssetUploadConfig } from '../../../../shared/components/asset-upload/asset-upload.component';
import { TablerIconsModule } from 'angular-tabler-icons';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId, selectCurrentHotel } from '../../../../store/app.selectors';
import * as SpaActions from '../../store/spa.actions';
import { AssetService } from '../../../../api-client/services/asset.service';
import { spaDurationAlignmentValidator } from '../../../../shared/validators/business.validators';
import { SPA_CONSTANTS } from '../../constants/spa.constants';

@Component({
    selector: 'app-spa-edit-treatment',
    standalone: true,
    imports: [CommonModule, MaterialModule, IconModule, ReactiveFormsModule, AssetUploadComponent, TablerIconsModule],
    templateUrl: './spa-edit-treatment.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SpaEditTreatmentComponent implements OnInit {
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private fb = inject(FormBuilder);
    private spaFacade = inject(SpaFacade);
    private store = inject(Store<AppState>);
    private actions$ = inject(Actions);
    private assetService = inject(AssetService);
    private cdr = inject(ChangeDetectorRef);

    treatmentForm!: FormGroup;
    isEditMode = false;
    treatmentId: string | null = null;
    currentTreatment: TreatmentResponse | null = null;
    loading = false;
    hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
    hotelId: string | null = null;

    // Image management
    primaryImageAssetId?: string;
    uploadedImageAssetIds: string[] = [];
    existingImages: Array<{ id: string; url?: string; isPrimary: boolean }> = [];

    get primaryImageUrl(): string | null {
        if (this.isEditMode && this.currentTreatment?.imageUrls && this.currentTreatment.imageUrls.length > 0) {
            return this.currentTreatment.imageUrls[0] ?? null;
        }
        return null;
    }

    // Asset upload configuration
    primaryImageConfig: AssetUploadConfig = {
        category: 'spa',
        type: 'treatment-primary',
        accept: 'image/*',
        placeholder: 'Upload primary image',
        maxSize: 10 * 1024 * 1024, // 10MB
        processImage: true // Enable image optimization
    };

    additionalImageConfig: AssetUploadConfig = {
        category: 'spa',
        type: 'treatment-image',
        accept: 'image/*',
        placeholder: 'Upload additional image',
        maxSize: 10 * 1024 * 1024, // 10MB
        processImage: true // Enable image optimization
    };

    treatmentTypes = [
        { value: 0, label: 'Massage' },
        { value: 1, label: 'Facial' },
        { value: 2, label: 'Body Treatment' },
        { value: 3, label: 'Wellness' },
        { value: 4, label: 'Aromatherapy' },
        { value: 5, label: 'Hydrotherapy' },
    ];

    treatmentStatuses = [
        { label: 'Active', value: true },
        { label: 'Inactive', value: false },
    ];

    hotelCurrency$: Observable<string> = this.store.select(selectCurrentHotel).pipe(
        map(hotel => hotel?.currency || 'USD'),
        shareReplay(1)
    );

    constructor() {
        this.treatmentForm = this.createForm();
    }

    ngOnInit(): void {
        // Get hotelId first
        this.hotelId$.pipe(
            filter(id => !!id),
            take(1)
        ).subscribe(hotelId => {
            this.hotelId = hotelId;

            // Then load treatment data
            this.route.paramMap.pipe(
                map(params => params.get('id')),
                switchMap(id => {
                    if (id) {
                        this.isEditMode = true;
                        this.treatmentId = id;
                        this.loading = true;
                        if (hotelId) {
                            this.spaFacade.loadTreatments(hotelId); // Ensure treatments are loaded
                        }
                        return this.spaFacade.treatments$.pipe(
                            map(treatments => treatments.find(t => t.id === id)),
                            filter(treatment => !!treatment), // Only proceed if treatment is found
                            take(1) // Take only the first emission after finding the treatment
                        );
                    }
                    return of(null);
                })
            ).subscribe(treatment => {
                if (treatment) {
                    this.currentTreatment = treatment;
                    this.populateForm(treatment);
                }
                this.loading = false;
            });
        });
    }

    createForm(): FormGroup {
        return this.fb.group({
            name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
            description: ['', [Validators.minLength(10), Validators.maxLength(500)]], // Remove required, API doesn't require it
            durationMinutes: [
                '', 
                [
                    Validators.required, 
                    Validators.min(SPA_CONSTANTS.SLOT_ALIGNMENT_MINUTES), // Min 15 minutes
                    Validators.max(SPA_CONSTANTS.MAX_SLOT_DURATION_MINUTES), // Max 180 minutes (3 hours)
                    spaDurationAlignmentValidator(SPA_CONSTANTS.SLOT_ALIGNMENT_MINUTES) // Must be multiple of 15
                ]
            ],
            basePrice: ['', [Validators.required, Validators.min(0), Validators.max(10000)]], // Add max(10000)
            treatmentType: [0, Validators.required],
            isActive: [true],
        });
    }

    populateForm(treatment: TreatmentResponse): void {
        this.treatmentForm.patchValue({
            name: treatment.name,
            description: treatment.description,
            durationMinutes: treatment.durationMinutes,
            basePrice: treatment.basePrice,
            treatmentType: treatment.treatmentType,
            isActive: true, // Assuming active by default for admin view
        });

        // Load existing images
        if (treatment.imageAssetIds && treatment.imageAssetIds.length > 0) {
            this.uploadedImageAssetIds = [...treatment.imageAssetIds];
            this.existingImages = treatment.imageAssetIds.map(id => ({
                id: id,
                url: treatment.imageUrls?.find((_, index) => treatment.imageAssetIds?.[index] === id),
                isPrimary: treatment.primaryImageAssetId === id
            }));
        }

        if (treatment.primaryImageAssetId) {
            this.primaryImageAssetId = treatment.primaryImageAssetId;
        }
    }

    onSubmit(): void {
        if (this.treatmentForm.valid) {
            this.loading = true;
            const formData = this.treatmentForm.value;

            if (!this.hotelId) {
                return;
            }

            if (this.isEditMode && this.treatmentId) {
                // Update existing treatment
                this.spaFacade.updateTreatment(this.hotelId, this.treatmentId, formData);

                // Wait a moment for the update to complete, then check if we need to save images
                setTimeout(() => {
                    if (this.uploadedImageAssetIds.length > 0 || this.primaryImageAssetId) {
                        this.saveImages();
                    } else {
                        this.navigateBack();
                    }
                }, 500);
            } else {
                // Create new treatment
                this.spaFacade.createTreatment(this.hotelId, formData);

                // Wait for create success, then find the new treatment
                this.actions$.pipe(
                    ofType(SpaActions.createTreatmentSuccess),
                    take(1),
                    switchMap(() => {
                        // Reload treatments to get the new one
                        if (!this.hotelId) return of([]);
                        this.spaFacade.loadTreatments(this.hotelId);
                        return this.spaFacade.treatments$.pipe(
                            filter(treatments => treatments.length > 0),
                            take(1)
                        );
                    })
                ).subscribe(treatments => {
                    // Find the newly created treatment by name match
                    const newTreatment = treatments.find(t => t.name === formData.name);
                    if (newTreatment?.id) {
                        this.treatmentId = newTreatment.id;
                        if (this.uploadedImageAssetIds.length > 0 || this.primaryImageAssetId) {
                            this.saveImages();
                        } else {
                            this.navigateBack();
                        }
                    } else {
                        this.navigateBack();
                    }
                });
            }
        }
    }

    private navigateBack(): void {
        setTimeout(() => {
            this.loading = false;
            this.router.navigate(['/spa/catalog']);
        }, 1000);
    }

    saveImages(): void {
        if (!this.treatmentId || !this.hotelId) {
            this.navigateBack();
            return;
        }

        // Combine all image asset IDs (include existing images)
        const existingIds = this.existingImages.map(img => img.id);
        const allImageIds = [...new Set([...this.uploadedImageAssetIds, ...existingIds])];

        this.spaFacade.updateTreatmentImages(
            this.hotelId,
            this.treatmentId,
            this.primaryImageAssetId,
            allImageIds
        );

        // Wait a moment for images to be saved, then navigate
        setTimeout(() => {
            this.navigateBack();
        }, 1000);
    }

    // Image upload handlers
    onPrimaryImageUploaded(assetId: string): void {
        this.primaryImageAssetId = assetId;
        // Add to uploaded images if not already there
        if (!this.uploadedImageAssetIds.includes(assetId)) {
            this.uploadedImageAssetIds.push(assetId);
        }
        // Fetch presigned URL and add to existingImages for immediate display
        this.fetchAndAddImageUrl(assetId, true);
    }

    onPrimaryImageRemoved(): void {
        // Remove from uploaded images
        this.uploadedImageAssetIds = this.uploadedImageAssetIds.filter(id => id !== this.primaryImageAssetId);
        this.existingImages = this.existingImages.filter(img => img.id !== this.primaryImageAssetId);
        this.primaryImageAssetId = undefined;
        this.cdr.markForCheck();
    }

    onAdditionalImageUploaded(assetId: string): void {
        if (!this.uploadedImageAssetIds.includes(assetId)) {
            this.uploadedImageAssetIds.push(assetId);
        }
        // Fetch presigned URL and add to existingImages for immediate display
        this.fetchAndAddImageUrl(assetId, false);
    }

    /**
     * Fetch presigned URL for an asset and add it to existingImages for display
     */
    private fetchAndAddImageUrl(assetId: string, isPrimary: boolean): void {
        this.assetService.apiAssetAssetIdUrlGet$Json({ assetId }).subscribe({
            next: (url: string) => {
                // Check if image already exists in existingImages
                const existingIndex = this.existingImages.findIndex(img => img.id === assetId);
                if (existingIndex >= 0) {
                    // Update existing entry
                    this.existingImages[existingIndex] = {
                        ...this.existingImages[existingIndex],
                        url: url,
                        isPrimary: isPrimary
                    };
                } else {
                    // Add new entry
                    this.existingImages.push({
                        id: assetId,
                        url: url,
                        isPrimary: isPrimary
                    });
                }
                // If this is the primary image, mark others as not primary
                if (isPrimary) {
                    this.existingImages = this.existingImages.map(img => ({
                        ...img,
                        isPrimary: img.id === assetId
                    }));
                }
                this.cdr.markForCheck();
            },
            error: (error) => {
                console.error('Failed to fetch presigned URL for asset:', assetId, error);
                // Still add to existingImages without URL - will use API endpoint as fallback
                if (!this.existingImages.find(img => img.id === assetId)) {
                    this.existingImages.push({
                        id: assetId,
                        url: undefined,
                        isPrimary: isPrimary
                    });
                    this.cdr.markForCheck();
                }
            }
        });
    }

    onAdditionalImageRemoved(assetId: string): void {
        this.uploadedImageAssetIds = this.uploadedImageAssetIds.filter(id => id !== assetId);
        this.existingImages = this.existingImages.filter(img => img.id !== assetId);
        // If this was the primary image, clear primary
        if (this.primaryImageAssetId === assetId) {
            this.primaryImageAssetId = undefined;
        }
        this.cdr.markForCheck();
    }

    removeLastUploadedImage(): void {
        // Track which asset was just removed - we'll use a simple approach
        // Since asset-upload emits void, we track the current asset ID
        // This is a limitation - we might want to enhance asset-upload to emit the asset ID on remove
    }

    addAdditionalImageUpload(): void {
        // This will be handled by the template - multiple upload components
        // For now, we keep it simple with one additional upload component
        // Users can upload, see it in the list, and add more
    }

    setPrimaryImage(assetId: string): void {
        if (this.uploadedImageAssetIds.includes(assetId)) {
            this.primaryImageAssetId = assetId;
            // Update existing images list
            this.existingImages = this.existingImages.map(img => ({
                ...img,
                isPrimary: img.id === assetId
            }));
            this.cdr.markForCheck();
        }
    }

    removeImage(assetId: string): void {
        this.onAdditionalImageRemoved(assetId);
        this.existingImages = this.existingImages.filter(img => img.id !== assetId);
        this.cdr.markForCheck();
    }

    getTreatmentTypeName(type?: number): string {
        const typeMap: { [key: number]: string } = {
            0: 'Massage',
            1: 'Facial',
            2: 'Body Treatment',
            3: 'Wellness',
            4: 'Aromatherapy',
            5: 'Hydrotherapy'
        };
        return typeMap[type || 0] || 'Unknown';
    }

    handleImageError(event: Event): void {
        const img = event.target as HTMLImageElement;
        // Prevent infinite loop: only set placeholder if not already set
        if (!img.src.includes('placeholder') && !img.src.includes('data:image')) {
            // Use a transparent 1x1 pixel as final fallback to prevent infinite loop
            img.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMSIgaGVpZ2h0PSIxIiB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPjxyZWN0IHdpZHRoPSIxIiBoZWlnaHQ9IjEiIGZpbGw9InRyYW5zcGFyZW50Ii8+PC9zdmc+';
            img.style.display = 'none';
        }
    }

    onCancel(): void {
        this.router.navigate(['/spa/catalog']);
    }
}