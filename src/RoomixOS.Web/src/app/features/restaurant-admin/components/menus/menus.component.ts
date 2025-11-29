import { ChangeDetectionStrategy, Component, OnInit, signal, computed } from '@angular/core';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { selectMenusList, selectMenusLoading } from '../../store/menus/menus.selectors';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialog } from '@angular/material/dialog';
import { TranslateModule } from '@ngx-translate/core';
import { MenuEditDialogComponent } from '../menu-edit-dialog/menu-edit-dialog.component';
import { BulkUploadDialogComponent } from '../bulk-upload/bulk-upload-dialog/bulk-upload-dialog.component';
import { BulkUploadResultsDialogComponent } from '../bulk-upload/bulk-upload-results-dialog/bulk-upload-results-dialog.component';
import { MenusActions } from '../../store/menus/menus.actions';
import { AuthService } from '../../../../core/services/auth.service';
import { Actions, ofType } from '@ngrx/effects';
import * as AppSelectors from '../../../../store/app.selectors';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MenuTypeLabelPipe } from 'src/app/shared/pipes';
import { getMenuTypeBgClass, getMenuTypeLabel } from 'src/app/shared/utils';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MenuType } from 'src/app/api-client/models';
import { firstValueFrom } from 'rxjs';
import { take } from 'rxjs/operators';

// Restaurant context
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
  selector: 'rxos-restaurant-menus',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    FormsModule,
    MatProgressSpinnerModule,
    MatListModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatTooltipModule,
    TranslateModule,
    MatCardModule,
    MatDividerModule,
    TablerIconsModule,
    MatSlideToggleModule,
    MenuTypeLabelPipe,
  ],
  templateUrl: './menus.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenusComponent implements OnInit {
  menus$ = this.store.select(selectMenusList);
  loading$ = this.store.select(selectMenusLoading);
  isAdmin$ = this.authService.isAuthenticated$; // placeholder; refine to permissions later
  currentHotel$ = this.store.select(AppSelectors.selectCurrentHotel);
  selectedRestaurant$ = this.store.select(selectSelectedRestaurant);

  // Current hotel ID from app state
  private currentHotelId$ = this.store.select(AppSelectors.selectCurrentHotelId);

  // Search functionality
  searchTerm = signal<string>('');

  // Computed filtered menus
  filteredMenus = computed(() => {
    const searchTermLower = this.searchTerm().toLowerCase();
    const allMenus = this.menuSignal();

    if (!searchTermLower.trim()) {
      return allMenus;
    }

    return allMenus.filter(menu =>
      menu?.name?.toLowerCase().includes(searchTermLower) ||
      menu?.description?.toLowerCase().includes(searchTermLower) ||
      (menu?.type !== null && menu?.type !== undefined && getMenuTypeLabel(menu.type).toLowerCase().includes(searchTermLower))
    );
  });

  // Convert observables to signals for reactivity
  private menuSignal = signal<any[]>([]);

  constructor(
    private store: Store,
    private dialog: MatDialog,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router,
    private actions$: Actions
  ) { }

  ngOnInit(): void {
    // Get restaurant ID from route and load restaurant context
    this.route.params.subscribe(params => {
      const restaurantId = params['restaurantId'];

      // Subscribe to current hotel ID and load data when available
      this.currentHotelId$.subscribe(hotelId => {
        if (restaurantId && hotelId) {
          // Load menus for this restaurant
          this.store.dispatch(MenusActions.loadMenus({ hotelId, restaurantId }));

          // Load restaurant details if not already selected
          this.store.dispatch(RestaurantsActions.loadRestaurants({ hotelId }));
        }
      });
    });

    // Subscribe to menu changes to update signal for reactivity
    this.menus$.subscribe(menus => {
      this.menuSignal.set(menus || []);
    });
  }

  async createMenu(): Promise<void> {
    const dialogRef = this.dialog.open(MenuEditDialogComponent);
    dialogRef.afterClosed().subscribe(async payload => {
      if (payload) {
        const hotelId = await this.getHotelId();
        const restaurantId = this.getRestaurantId();
        if (hotelId && restaurantId) {
          this.store.dispatch(MenusActions.createMenu({ hotelId, restaurantId, payload }));
        }
      }
    });
  }

  async refresh(): Promise<void> {
    const hotelId = await this.getHotelId();
    const restaurantId = this.getRestaurantId();
    if (hotelId && restaurantId) {
      this.store.dispatch(MenusActions.loadMenus({ hotelId, restaurantId }));
    }
  }

  async openEdit(m: any): Promise<void> {
    const dialogRef = this.dialog.open(MenuEditDialogComponent, { data: { initial: m } });
    dialogRef.afterClosed().subscribe(async payload => {
      if (payload) {
        const hotelId = await this.getHotelId();
        const restaurantId = this.getRestaurantId();
        if (hotelId && restaurantId && m?.id) {
          this.store.dispatch(MenusActions.updateMenu({ hotelId, restaurantId, menuId: m.id, payload }));
        }
      }
    });
  }

  async toggleActive(m: any): Promise<void> {
    const hotelId = await this.getHotelId();
    const restaurantId = this.getRestaurantId();
    if (hotelId && restaurantId && m?.id) {
      this.store.dispatch(MenusActions.toggleMenuActive({ hotelId, restaurantId, menuId: m.id }));
    }
  }

  goBackToRestaurants(): void {
    this.router.navigate(['/admin/restaurant']);
  }

  async openBulkUpload(): Promise<void> {
    const hotelId = await this.getHotelId();
    const restaurantId = this.getRestaurantId();

    if (!hotelId || !restaurantId) {
      return;
    }

    const dialogRef = this.dialog.open(BulkUploadDialogComponent, {
      width: '1000px',
      maxWidth: '95vw',
      data: { hotelId, restaurantId },
      disableClose: false
    });

    const dialogResult = await firstValueFrom(dialogRef.afterClosed().pipe(take(1)));

    if (dialogResult?.uploaded) {
      const { response } = await firstValueFrom(
        this.actions$.pipe(ofType(MenusActions.bulkUploadSuccess), take(1))
      );

      this.dialog.open(BulkUploadResultsDialogComponent, {
        width: '960px',
        maxWidth: '95vw',
        data: response,
        disableClose: false
      });

      if (response.success &&
        ((response.statistics?.menusCreated ?? 0) > 0 ||
          (response.statistics?.menusUpdated ?? 0) > 0)) {
        this.refresh();
      }
    }
  }

  // Use shared utility functions
  getMenuHeaderBgClass = getMenuTypeBgClass;
  getMenuTypeLabel = getMenuTypeLabel;

  // Tooltip methods
  getCategoriesToolTip(categoryCount: number): string {
    return `Categories and Items\nTotal number of categories is ${categoryCount}`;
  }

  getItemsToolTip(itemCount: number): string {
    return `Categories and Items\nTotal number of items is ${itemCount}`;
  }

  getToggleTooltip(isActive: boolean | undefined): string {
    return isActive ? 'Click to deactivate menu' : 'Click to activate menu';
  }

  // Helper methods for restaurant context
  getCuisineLabel = getCuisineTypeDisplayName;
  getRestaurantTypeLabel = getRestaurantTypeDisplayName;
  getCuisineIcon = getCuisineTypeIcon;
  getRestaurantTypeIcon = getRestaurantTypeIcon;
  getStatusColor = getRestaurantStatusColor;
  getStatusText = getRestaurantStatusText;
  formatHours = formatOperatingHours;

  private async getHotelId(): Promise<string | null> {
    // Get hotel ID from app state using firstValueFrom to convert observable to promise
    return firstValueFrom(this.currentHotelId$.pipe(take(1)));
  }

  private getRestaurantId(): string {
    return this.route.snapshot.params['restaurantId'];
  }
}
