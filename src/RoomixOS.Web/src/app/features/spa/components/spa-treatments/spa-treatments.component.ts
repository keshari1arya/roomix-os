import { ChangeDetectionStrategy, Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { TreatmentResponse } from '../../../../api-client/models';
import { Observable, Subject, firstValueFrom } from 'rxjs';
import { map, filter, takeUntil, take } from 'rxjs/operators';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId } from '../../../../store/app.selectors';

@Component({
  selector: 'app-spa-treatments',
  standalone: true,
  imports: [CommonModule, FormsModule, MaterialModule, IconModule],
  templateUrl: './spa-treatments.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SpaTreatmentsComponent implements OnInit, OnDestroy {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private store = inject(Store<AppState>);
  private spaFacade = inject(SpaFacade);
  private destroy$ = new Subject<void>();

  treatments$: Observable<TreatmentResponse[]> = this.spaFacade.treatments$;
  loading$: Observable<boolean> = this.spaFacade.loading$;
  hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);

  filteredTreatments$: Observable<TreatmentResponse[]>;
  searchText: string = '';

  displayedColumns: string[] = ['name', 'type', 'duration', 'price', 'variants', 'status', 'actions'];

  async ngOnInit(): Promise<void> {
    // Get hotelId from route or store
    const params = await firstValueFrom(this.route.paramMap.pipe(take(1)));
    const hotelIdFromRoute = params.get('hotelId');
    if (hotelIdFromRoute) {
      this.loadTreatments(hotelIdFromRoute);
    } else {
      // Fallback to store
      const hotelId = await firstValueFrom(this.hotelId$.pipe(
        filter(id => !!id),
        take(1)
      ));
      if (hotelId) {
        this.loadTreatments(hotelId);
      }
    }
    this.setupFiltering();
  }

  private setupFiltering() {
    this.filteredTreatments$ = this.treatments$.pipe(
      map(treatments => {
        if (!this.searchText.trim()) {
          return treatments;
        }

        const searchTerm = this.searchText.toLowerCase();
        return treatments.filter(treatment =>
          treatment.name?.toLowerCase().includes(searchTerm) ||
          treatment.description?.toLowerCase().includes(searchTerm) ||
          this.getTreatmentTypeName(treatment.treatmentType).toLowerCase().includes(searchTerm)
        );
      })
    );
  }

  loadTreatments(hotelId: string) {
    this.spaFacade.loadTreatments(hotelId);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  filterTreatments() {
    // Trigger the reactive filtering by updating the observable
    this.setupFiltering();
  }

  clearSearch() {
    this.searchText = '';
    this.filterTreatments();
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

  getTreatmentImageUrl(treatment: TreatmentResponse): string | null {
    // Return primary image URL or first image URL
    if (treatment.imageUrls && treatment.imageUrls.length > 0) {
      return treatment.imageUrls[0];
    }
    return null;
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

  viewTreatmentDetails(treatment: TreatmentResponse) {
    // Navigate to treatment details
    this.router.navigate(['/spa/treatments', treatment.id || '']);
  }

  editTreatment(treatment: TreatmentResponse) {
    // Navigate to edit treatment page
    this.router.navigate(['/spa/admin/treatments/edit', treatment.id || '']);
  }

  deleteTreatment(treatment: TreatmentResponse) {
    // TODO: Implement delete confirmation dialog
    // Show confirmation dialog and call delete API
  }

  addTreatment() {
    // Navigate to add treatment page
    this.router.navigate(['/spa/admin/treatments/add']);
  }
}