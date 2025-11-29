import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

// Material imports
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule } from '@angular/forms';

import { AppState } from '../../../../store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { GuestRestaurantResponse, CuisineType, RestaurantType } from '../../../../api-client/models';
import { TokenService } from '../../../../core/services/token.service';

@Component({
  selector: 'app-guest-restaurant-selection',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatTooltipModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './guest-restaurant-selection.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class GuestRestaurantSelectionComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Observables
  restaurants$: Observable<GuestRestaurantResponse[]>;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;

  // Filter state
  searchQuery = '';
  selectedCuisineType: CuisineType | null = null;
  selectedRestaurantType: RestaurantType | null = null;
  showOnlyOpen = false;

  // Session data
  private hotelId: string | null = null;

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private tokenService: TokenService
  ) {
    this.restaurants$ = this.store.select(GuestExperienceSelectors.selectRestaurants);
    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
  }

  ngOnInit(): void {
    this.loadSessionData();
    this.loadRestaurants();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadSessionData(): void {
    try {
      this.hotelId = this.tokenService.getHotelId();
      if (!this.hotelId) {
        // Redirect to login if no session
        this.router.navigate(['/guest/pin']);
      }
    } catch (error) {
      this.router.navigate(['/guest/pin']);
    }
  }

  private loadRestaurants(): void {
    if (this.hotelId) {
      this.store.dispatch(GuestExperienceActions.loadRestaurants({ hotelId: this.hotelId }));
    }
  }

  onSelectRestaurant(restaurant: GuestRestaurantResponse): void {
    if (restaurant.restaurantId) {
      this.router.navigate(['/guest/restaurants', restaurant.restaurantId, 'menu']);
    }
  }

  onBackToDashboard(): void {
    this.router.navigate(['/guest/dashboard']);
  }

  onSearchChange(query: string): void {
    this.searchQuery = query.toLowerCase();
  }

  onCuisineFilterChange(cuisineType: CuisineType | null): void {
    this.selectedCuisineType = cuisineType;
  }

  onRestaurantTypeFilterChange(restaurantType: RestaurantType | null): void {
    this.selectedRestaurantType = restaurantType;
  }

  onOpenFilterToggle(): void {
    this.showOnlyOpen = !this.showOnlyOpen;
  }

  clearFilters(): void {
    this.searchQuery = '';
    this.selectedCuisineType = null;
    this.selectedRestaurantType = null;
    this.showOnlyOpen = false;
  }

  getFilteredRestaurants(restaurants: GuestRestaurantResponse[]): GuestRestaurantResponse[] {
    if (!restaurants) return [];

    return restaurants.filter(restaurant => {
      // Search query filter
      if (this.searchQuery) {
        const searchMatch = 
          restaurant.name?.toLowerCase().includes(this.searchQuery) ||
          restaurant.description?.toLowerCase().includes(this.searchQuery) ||
          restaurant.location?.toLowerCase().includes(this.searchQuery);
        if (!searchMatch) return false;
      }

      // Cuisine type filter
      if (this.selectedCuisineType && restaurant.cuisineType !== this.selectedCuisineType) {
        return false;
      }

      // Restaurant type filter
      if (this.selectedRestaurantType && restaurant.type !== this.selectedRestaurantType) {
        return false;
      }

      // Open filter
      if (this.showOnlyOpen && !restaurant.isOpenNow) {
        return false;
      }

      return true;
    });
  }

  getAvailableCuisineTypes(restaurants: GuestRestaurantResponse[]): CuisineType[] {
    if (!restaurants) return [];
    const cuisineTypes = new Set(restaurants.map(r => r.cuisineType).filter(Boolean));
    return Array.from(cuisineTypes) as CuisineType[];
  }

  getAvailableRestaurantTypes(restaurants: GuestRestaurantResponse[]): RestaurantType[] {
    if (!restaurants) return [];
    const restaurantTypes = new Set(restaurants.map(r => r.type).filter(Boolean));
    return Array.from(restaurantTypes) as RestaurantType[];
  }

  getCuisineIcon(cuisineType: CuisineType): string {
    switch (cuisineType) {
      case 1: return 'public'; // International
      case 2: return 'ramen_dining'; // Chinese
      case 3: return 'restaurant'; // Continental
      case 4: return 'curry'; // Indian
      case 5: return 'local_pizza'; // Italian
      case 6: return 'rice_bowl'; // Japanese
      case 7: return 'emoji_food_beverage'; // Mexican
      case 8: return 'outdoor_grill'; // Mediterranean
      case 9: return 'soup_kitchen'; // Thai
      case 10: return 'bakery_dining'; // French
      case 11: return 'lunch_dining'; // American
      default: return 'restaurant';
    }
  }

  getCuisineLabel(cuisineType: CuisineType): string {
    switch (cuisineType) {
      case 1: return 'International';
      case 2: return 'Chinese';
      case 3: return 'Continental';
      case 4: return 'Indian';
      case 5: return 'Italian';
      case 6: return 'Japanese';
      case 7: return 'Mexican';
      case 8: return 'Mediterranean';
      case 9: return 'Thai';
      case 10: return 'French';
      case 11: return 'American';
      default: return 'Mixed';
    }
  }

  getRestaurantTypeIcon(restaurantType: RestaurantType): string {
    switch (restaurantType) {
      case 1: return 'restaurant'; // MainDining
      case 2: return 'star'; // Specialty
      case 3: return 'room_service'; // RoomService
      case 4: return 'local_bar'; // BarAndLounge
      case 5: return 'local_cafe'; // Cafe
      case 6: return 'restaurant_menu'; // Buffet
      default: return 'restaurant';
    }
  }

  getRestaurantTypeLabel(restaurantType: RestaurantType): string {
    switch (restaurantType) {
      case 1: return 'Main Dining';
      case 2: return 'Specialty Restaurant';
      case 3: return 'Room Service';
      case 4: return 'Bar & Lounge';
      case 5: return 'Café';
      case 6: return 'Buffet';
      default: return 'Restaurant';
    }
  }

  getStatusBadgeClass(isOpenNow: boolean): string {
    return isOpenNow ? 'badge-success' : 'badge-secondary';
  }

  onClearError(): void {
    this.store.dispatch(GuestExperienceActions.clearError());
  }

  trackByRestaurantId(index: number, restaurant: GuestRestaurantResponse): string {
    return restaurant.restaurantId || index.toString();
  }
}