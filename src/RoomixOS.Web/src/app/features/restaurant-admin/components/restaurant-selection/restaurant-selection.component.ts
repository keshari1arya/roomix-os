import { Component, OnInit, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';

// Angular Material
import { MatCardModule } from '@angular/material/card';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatButtonModule } from '@angular/material/button';
import * as AppSelectors from '../../../../store/app.selectors';
import { MatMenuModule } from '@angular/material/menu';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';

// Translation
import { TranslateModule } from '@ngx-translate/core';

// NgRx
import { Store } from '@ngrx/store';

// Shared Components
import { NoHotelComponent } from '../../../../shared/components/no-hotel/no-hotel.component';

// Models and Services
import { Restaurant } from '../../../../core/models/restaurant.models';
import {
  getCuisineTypeDisplayName,
  getRestaurantTypeDisplayName,
  getCuisineTypeIcon,
  getRestaurantTypeIcon,
  getRestaurantStatusColor,
  getRestaurantStatusText,
  formatOperatingHours
} from '../../../../core/models/restaurant.models';

// Store
import { RestaurantsActions } from '../../store/restaurants/restaurants.actions';
import {
  selectFilteredRestaurants,
  selectRestaurantsLoading,
  selectRestaurantsError,
  selectRestaurantFilter,
  selectShowInactiveRestaurants,
  selectRestaurantStats
} from '../../store/restaurants/restaurants.selectors';

// Components
import { RestaurantFormDialogComponent, RestaurantFormDialogData } from '../restaurant-form-dialog/restaurant-form-dialog.component';

@Component({
  selector: 'app-restaurant-selection',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSlideToggleModule,
    MatProgressSpinnerModule,
    MatMenuModule,
    MatChipsModule,
    MatDialogModule,
    MatDividerModule,
    MatTooltipModule,
    TranslateModule,
    NoHotelComponent
  ],
  templateUrl: './restaurant-selection.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RestaurantSelectionComponent implements OnInit {
  private readonly store = inject(Store);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);

  // Selectors - following NgRx pattern, no direct subscriptions
  filteredRestaurants$ = this.store.select(selectFilteredRestaurants);
  loading$ = this.store.select(selectRestaurantsLoading);
  error$ = this.store.select(selectRestaurantsError);
  searchTerm$ = this.store.select(selectRestaurantFilter);
  showInactive$ = this.store.select(selectShowInactiveRestaurants);
  stats$ = this.store.select(selectRestaurantStats);

  // Hotel context
  private currentHotelId$ = this.store.select(AppSelectors.selectCurrentHotelId);
  hasHotels$ = this.store.select(AppSelectors.selectHasHotels);

  ngOnInit(): void {
    this.loadRestaurants();
  }

  loadRestaurants(): void {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId) {
        this.store.dispatch(RestaurantsActions.loadRestaurants({ hotelId }));
      }
    }).unsubscribe();
  }

  onSearchChange(searchTerm: string): void {
    this.store.dispatch(RestaurantsActions.setRestaurantFilter({ filter: searchTerm }));
  }

  onShowInactiveToggle(show: boolean): void {
    this.store.dispatch(RestaurantsActions.setShowInactiveRestaurants({ show }));
  }

  /**
   * Handles restaurant selection and navigates to the menu component
   * Route: /admin/restaurant/:restaurantId/menus
   */
  selectRestaurant(restaurant: Restaurant): void {
    if (!restaurant?.id) {
      console.error('Cannot select restaurant: Invalid restaurant or missing ID');
      return;
    }

    // Update the selected restaurant in the store
    this.store.dispatch(RestaurantsActions.selectRestaurant({ restaurant }));

    // Navigate to the restaurant's menu component using absolute path
    this.router.navigate(['/admin/restaurant', restaurant.id, 'menus']).catch(error => {
      console.error('Navigation to restaurant menus failed:', error);
    });
  }

  openMenus(restaurant: Restaurant, event?: Event): void {
    if (event) {
      event.stopPropagation(); // Prevent card click from also triggering
    }

    if (!restaurant?.id) {
      console.error('Cannot open menus: Invalid restaurant or missing ID');
      return;
    }

    // Update the selected restaurant in the store
    this.store.dispatch(RestaurantsActions.selectRestaurant({ restaurant }));

    // Navigate to the restaurant's menu component using absolute path
    this.router.navigate(['/admin/restaurant', restaurant.id, 'menus']).catch(error => {
      console.error('Navigation to restaurant menus failed:', error);
    });
  }

  createRestaurant(): void {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId) {
        const dialogRef = this.dialog.open(RestaurantFormDialogComponent, {
          width: '700px',
          maxWidth: '90vw',
          disableClose: true,
          data: {
            isEditing: false,
            hotelId: hotelId
          } as RestaurantFormDialogData
        });

        dialogRef.afterClosed().subscribe(result => {
          if (result) {
            // Form was submitted successfully, restaurant was created via NgRx
            console.log('Restaurant created successfully');
          }
        });
      }
    }).unsubscribe();
  }

  editRestaurant(restaurant: Restaurant, event: Event): void {
    event.stopPropagation();

    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId) {
        const dialogRef = this.dialog.open(RestaurantFormDialogComponent, {
          width: '700px',
          maxWidth: '90vw',
          disableClose: true,
          data: {
            isEditing: true,
            restaurant,
            hotelId: hotelId
          } as RestaurantFormDialogData
        });

        dialogRef.afterClosed().subscribe(result => {
          if (result) {
            // Form was submitted successfully, restaurant was updated via NgRx
            console.log('Restaurant updated successfully');
          }
        });
      }
    }).unsubscribe();
  }

  deleteRestaurant(restaurant: Restaurant): void {
    if (confirm(`Are you sure you want to delete "${restaurant.name}"?`)) {
      this.currentHotelId$.subscribe(hotelId => {
        if (hotelId && restaurant.id) {
          this.store.dispatch(RestaurantsActions.deleteRestaurant({
            hotelId,
            restaurantId: restaurant.id
          }));
        }
      }).unsubscribe();
    }
  }

  toggleStatus(restaurant: Restaurant): void {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId && restaurant.id) {
        this.store.dispatch(RestaurantsActions.toggleRestaurantStatus({
          hotelId,
          restaurantId: restaurant.id,
          isActive: !restaurant.isActive
        }));
      }
    }).unsubscribe();
  }

  // Utility methods for templates
  getCuisineLabel = getCuisineTypeDisplayName;
  getRestaurantTypeLabel = getRestaurantTypeDisplayName;
  getCuisineIcon = getCuisineTypeIcon;
  getRestaurantTypeIcon = getRestaurantTypeIcon;
  getStatusColor = getRestaurantStatusColor;
  getStatusText = getRestaurantStatusText;
  formatHours = formatOperatingHours;

  trackByRestaurant(index: number, restaurant: Restaurant): string {
    return restaurant.id || index.toString();
  }

  // getHotelId method removed - now using reactive currentHotelId$ selector
}