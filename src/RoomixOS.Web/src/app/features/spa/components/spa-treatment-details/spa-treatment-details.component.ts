import { ChangeDetectionStrategy, Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { TreatmentResponse, TherapistResponse, TimeSlotResponse } from '../../../../api-client/models';
import { Observable, combineLatest, map, filter, takeUntil, firstValueFrom } from 'rxjs';
import { take } from 'rxjs/operators';
import { Subject } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { SpaVariantDialogComponent, VariantDialogData } from '../spa-variant-dialog/spa-variant-dialog.component';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId } from '../../../../store/app.selectors';

@Component({
    selector: 'app-spa-treatment-details',
    standalone: true,
    imports: [CommonModule, FormsModule, MaterialModule, IconModule],
    templateUrl: './spa-treatment-details.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SpaTreatmentDetailsComponent implements OnInit, OnDestroy {
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private store = inject(Store<AppState>);
    private spaFacade = inject(SpaFacade);
    private dialog = inject(MatDialog);
    private destroy$ = new Subject<void>();
    hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
    hotelId: string | null = null;

    treatment: TreatmentResponse | null = null;
    selectedTabIndex = 0;
    loading = false;
    selectedImageIndex = 0;

    ratingBreakdown = [
        { stars: 5, count: 8, percentage: 80 },
        { stars: 4, count: 3, percentage: 30 },
        { stars: 3, count: 1, percentage: 10 },
        { stars: 2, count: 0, percentage: 0 },
        { stars: 1, count: 0, percentage: 0 }
    ];

    async ngOnInit(): Promise<void> {
        // Get hotelId first
        const hotelId = await firstValueFrom(this.hotelId$.pipe(
            filter((id): id is string => !!id),
            take(1)
        ));
        this.hotelId = hotelId;
        if (hotelId) {
            const params = await firstValueFrom(this.route.params.pipe(take(1))) as { [key: string]: any };
            const treatmentId = params['id'] as string;
            if (treatmentId) {
                await this.loadTreatmentDetails(treatmentId, hotelId);
            }
        }
    }

    async loadTreatmentDetails(treatmentId: string, hotelId: string): Promise<void> {
        this.loading = true;

        // Load treatments and find the specific one
        this.spaFacade.loadTreatments(hotelId);
        const treatments = await firstValueFrom(this.spaFacade.treatments$.pipe(
            filter((t): t is TreatmentResponse[] => t.length > 0),
            take(1)
        ));
        this.treatment = treatments.find((t: TreatmentResponse) => t.id === treatmentId) || null;
        this.loading = false;
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }


    editTreatment() {
        if (!this.treatment) return;

        // Navigate to edit treatment page
        this.router.navigate(['/spa/admin/treatments/edit', this.treatment.id]);
    }

    deleteTreatment() {
        if (!this.treatment) return;

        // TODO: Implement delete confirmation dialog
        // Show confirmation dialog and call delete API
    }

    toggleTreatmentStatus() {
        if (!this.treatment) return;

        // TODO: Implement status toggle API call
        // Call API to update treatment status
    }

    addVariant() {
        if (!this.treatment || !this.hotelId) return;

        const dialogData: VariantDialogData = {
            treatment: this.treatment,
            isEdit: false,
            hotelId: this.hotelId
        };

        const dialogRef = this.dialog.open(SpaVariantDialogComponent, {
            width: '600px',
            data: dialogData,
            disableClose: true
        });

        dialogRef.afterClosed().pipe(takeUntil(this.destroy$)).subscribe(async result => {
            if (result?.success && this.hotelId && this.treatment?.id) {
                await this.loadTreatmentDetails(this.treatment.id, this.hotelId);
            }
        });
    }

    editVariant(variant: any) {
        if (!this.treatment || !this.hotelId) return;

        const dialogData: VariantDialogData = {
            treatment: this.treatment,
            variant: variant,
            isEdit: true,
            hotelId: this.hotelId
        };

        const dialogRef = this.dialog.open(SpaVariantDialogComponent, {
            width: '600px',
            data: dialogData,
            disableClose: true
        });

        dialogRef.afterClosed().pipe(takeUntil(this.destroy$)).subscribe(async result => {
            if (result?.success && this.hotelId && this.treatment?.id) {
                await this.loadTreatmentDetails(this.treatment.id, this.hotelId);
            }
        });
    }

    deleteVariant(variant: any) {
        if (!this.treatment || !this.hotelId) return;

        // TODO: Show confirmation dialog
        const confirmed = confirm(`Are you sure you want to delete the variant "${variant.name}"?`);

        if (confirmed) {
            this.spaFacade.deleteTreatmentVariant(this.hotelId, this.treatment.id!, variant.id);
            // TODO: Refresh treatment data after successful deletion
            this.loadTreatmentDetails(this.treatment.id!, this.hotelId);
        }
    }

    viewTreatmentDetails(treatment: TreatmentResponse) {
        this.router.navigate(['/spa/treatments', treatment.id || '']);
    }

    goBack() {
        this.router.navigate(['/spa']);
    }

    getTreatmentImage(treatment: TreatmentResponse): string {
        // Return primary image URL or first image URL from treatment.imageUrls
        if (treatment.imageUrls && treatment.imageUrls.length > 0) {
            return treatment.imageUrls[this.selectedImageIndex] || treatment.imageUrls[0];
        }
        // Return null to use the icon fallback instead of missing placeholder
        return '';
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


    getStarClass(index: number, rating: number): string {
        if (index <= rating) {
            return 'fill-warning';
        } else if (index === Math.ceil(rating) && rating % 1 !== 0) {
            return 'text-warning';
        } else {
            return '';
        }
    }
}
