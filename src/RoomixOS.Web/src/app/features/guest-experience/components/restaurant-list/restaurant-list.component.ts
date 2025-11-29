import { ChangeDetectionStrategy, Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { AppState } from '../../../../store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { GuestRestaurantResponse, CuisineType, RestaurantType } from '../../../../api-client/models';
import { TokenService } from '../../../../core/services/token.service';

@Component({
  selector: 'rxos-guest-restaurant-list',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    FormsModule,
    TranslateModule
  ],
  templateUrl: './restaurant-list.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RestaurantListComponent implements OnInit {
  restaurants$ = this.store.select(GuestExperienceSelectors.selectRestaurants);
  loading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);

  // Filter signals
  searchTerm = signal<string>('');
  selectedCuisineType = signal<CuisineType | null>(null);
  selectedRestaurantType = signal<RestaurantType | null>(null);
  showOnlyOpen = signal<boolean>(false);

  // Convert observables to signals for reactivity
  private restaurantSignal = signal<GuestRestaurantResponse[]>([]);

  // Computed filtered restaurants
  filteredRestaurants = computed(() => {
    const searchTermLower = this.searchTerm().toLowerCase();
    const cuisineFilter = this.selectedCuisineType();
    const typeFilter = this.selectedRestaurantType();
    const openOnly = this.showOnlyOpen();
    const restaurants = this.restaurantSignal();

    if (!searchTermLower && !cuisineFilter && !typeFilter && !openOnly) {
      return restaurants.filter(r => r.isActive);
    }

    return restaurants.filter(restaurant => {
      // Only show active restaurants
      if (!restaurant.isActive) return false;

      // Only show open restaurants if filter is enabled
      if (openOnly && !restaurant.isOpenNow) return false;

      // Search term filter
      if (searchTermLower && !restaurant.name.toLowerCase().includes(searchTermLower) && 
          !restaurant.description?.toLowerCase().includes(searchTermLower) &&
          !restaurant.location?.toLowerCase().includes(searchTermLower)) {
        return false;
      }

      // Cuisine type filter
      if (cuisineFilter && restaurant.cuisineType !== cuisineFilter) {
        return false;
      }

      // Restaurant type filter
      if (typeFilter && restaurant.type !== typeFilter) {
        return false;
      }

      return true;
    });
  });

  // Available filter options (computed from all restaurants)
  availableCuisineTypes = computed(() => {
    const restaurants = this.restaurantSignal();
    const cuisineTypes = new Set(restaurants.map(r => r.cuisineType).filter(Boolean));
    return Array.from(cuisineTypes);
  });

  availableRestaurantTypes = computed(() => {
    const restaurants = this.restaurantSignal();
    const restaurantTypes = new Set(restaurants.map(r => r.type).filter(Boolean));
    return Array.from(restaurantTypes);
  });

  constructor(
    private store: Store,
    private router: Router
  ) { }

  ngOnInit(): void {
    // Load restaurants data
    this.loadRestaurants();
    
    // Subscribe to restaurant changes to update signal for reactivity
    this.restaurants$.subscribe(restaurants => {
      this.restaurantSignal.set(restaurants || []);
    });
  }

  private loadRestaurants(): void {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId) {
        this.store.dispatch(RestaurantsActions.loadRestaurants({ hotelId }));
      }
    }).unsubscribe();
  }

  onSearchChange(searchTerm: string): void {
    this.searchTerm.set(searchTerm);
  }

  onCuisineFilterChange(cuisineType: CuisineType | null): void {
    this.selectedCuisineType.set(cuisineType);
  }

  onTypeFilterChange(restaurantType: RestaurantType | null): void {
    this.selectedRestaurantType.set(restaurantType);
  }

  onOpenFilterToggle(): void {
    this.showOnlyOpen.set(!this.showOnlyOpen());
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedCuisineType.set(null);
    this.selectedRestaurantType.set(null);
    this.showOnlyOpen.set(false);
  }

  viewRestaurant(restaurant: Restaurant): void {
    this.router.navigate(['/guest-experience/restaurant', restaurant.id]);
  }

  // Helper methods for template
  getCuisineLabel = getCuisineTypeDisplayName;
  getCuisineIcon = getCuisineTypeIcon;
  getRestaurantTypeLabel = getRestaurantTypeDisplayName;
  getRestaurantTypeIcon = getRestaurantTypeIcon;
  getStatusColor = getRestaurantStatusColor;
  formatHours = formatOperatingHours;

  // getHotelId method removed - now using reactive currentHotelId$ selector
}