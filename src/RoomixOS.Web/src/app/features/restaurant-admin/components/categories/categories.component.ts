import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { MatListModule } from '@angular/material/list';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslateModule } from '@ngx-translate/core';
import { selectCategoriesListForMenu, selectCategoriesLoadingForMenu } from '../../store/categories/categories.selectors';
import { CategoriesActions } from '../../store/categories/categories.actions';
import { selectSelectedHotel } from '../../../hotel/store/hotel.selectors';
import { MatButtonModule } from '@angular/material/button';
import { firstValueFrom } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { CategoryEditDialogComponent } from './category-edit-dialog/category-edit-dialog.component';
import { ConfirmDeleteDialogComponent } from 'src/app/shared/dialogs/confirm-delete/confirm-delete.dialog';
import { MatCardModule } from '@angular/material/card';
import * as AppSelectors from '../../../../store/app.selectors';

// Restaurant context imports
import { selectSelectedRestaurant } from '../../store/restaurants/restaurants.selectors';
import { RestaurantsActions } from '../../store/restaurants/restaurants.actions';
import { 
  getCuisineTypeDisplayName, 
  getRestaurantTypeDisplayName,
  getCuisineTypeIcon,
  getRestaurantTypeIcon,
  getRestaurantStatusColor,
  getRestaurantStatusText,
  formatOperatingHours
} from '../../../../core/models/restaurant.models';

@Component({
  selector: 'rxos-restaurant-categories',
  standalone: true,
  imports: [CommonModule, MatListModule, MatProgressSpinnerModule, MatButtonModule, MatTableModule, MatIconModule, TranslateModule, MatCardModule],
  templateUrl: './categories.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CategoriesComponent implements OnInit {
  menuId = this.route.snapshot.paramMap.get('menuId') as string;
  restaurantId = this.route.snapshot.paramMap.get('restaurantId') as string;
  categories$ = this.store.select(selectCategoriesListForMenu(this.menuId));
  loading$ = this.store.select(selectCategoriesLoadingForMenu(this.menuId));
  selectedRestaurant$ = this.store.select(selectSelectedRestaurant);
  
  // Hotel context
  private currentHotelId$ = this.store.select(AppSelectors.selectCurrentHotelId);

  constructor(private route: ActivatedRoute, private store: Store, private dialog: MatDialog, private router: Router) { }

  ngOnInit(): void {
    // Load restaurant context first if needed
    if (this.restaurantId) {
      this.currentHotelId$.subscribe(hotelId => {
        if (hotelId) {
          this.store.dispatch(RestaurantsActions.loadRestaurants({ hotelId }));
        }
      }).unsubscribe();
    }
    this.initLoad();
  }

  private async initLoad(): Promise<void> {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId && this.menuId && this.restaurantId) {
        this.store.dispatch(CategoriesActions.loadCategories({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId }));
      }
    }).unsubscribe();
  }

  async refresh(): Promise<void> {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId && this.menuId && this.restaurantId) {
        this.store.dispatch(CategoriesActions.loadCategories({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId }));
      }
    }).unsubscribe();
  }

  async createCategory(): Promise<void> {
    const dialogRef = this.dialog.open(CategoryEditDialogComponent);
    dialogRef.afterClosed().subscribe(async payload => {
      if (payload) {
        this.currentHotelId$.subscribe(hotelId => {
          if (hotelId && this.menuId && this.restaurantId) {
            this.store.dispatch(CategoriesActions.createCategory({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, payload }));
          }
        }).unsubscribe();
      }
    });
  }

  async openEdit(c: any): Promise<void> {
    const dialogRef = this.dialog.open(CategoryEditDialogComponent, { data: { initial: c } });
    dialogRef.afterClosed().subscribe(async payload => {
      if (payload) {
        this.currentHotelId$.subscribe(hotelId => {
          if (hotelId && this.menuId && this.restaurantId && c?.id) {
            this.store.dispatch(CategoriesActions.updateCategory({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, categoryId: c.id, payload }));
          }
        }).unsubscribe();
      }
    });
  }

  async deleteCategory(c: any): Promise<void> {
    const dialogRef = this.dialog.open(ConfirmDeleteDialogComponent, {
      data: {
        titleKey: 'COMMON.DELETE',
        messageKey: 'RESTAURANT.ADMIN.CATEGORIES.MESSAGES.DELETE_CONFIRM',
        entityNameKey: 'RESTAURANT.ADMIN.CATEGORIES.TITLE',
        ids: [c?.id]
      }
    });
    dialogRef.afterClosed().subscribe(async (res) => {
      if (res === 'delete') {
        this.currentHotelId$.subscribe(hotelId => {
          if (hotelId && this.menuId && this.restaurantId && c?.id) {
            this.store.dispatch(CategoriesActions.deleteCategory({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, categoryId: c.id }));
          }
        }).unsubscribe();
      }
    });
  }

  goBackToMenu(): void {
    this.router.navigate(['../..'], { relativeTo: this.route });
  }

  goBackToRestaurants(): void {
    this.router.navigate(['/admin/restaurant']);
  }

  // Restaurant context helper methods
  getCuisineLabel = getCuisineTypeDisplayName;
  getRestaurantTypeLabel = getRestaurantTypeDisplayName;
  getCuisineIcon = getCuisineTypeIcon;
  getRestaurantTypeIcon = getRestaurantTypeIcon;
  getStatusColor = getRestaurantStatusColor;
  getStatusText = getRestaurantStatusText;
  formatHours = formatOperatingHours;

  // getHotelId method removed - now using reactive currentHotelId$ selector
}


