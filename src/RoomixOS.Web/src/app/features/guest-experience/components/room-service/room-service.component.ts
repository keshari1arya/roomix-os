import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatBadgeModule } from '@angular/material/badge';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatSelectModule } from '@angular/material/select';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil, combineLatest, map, of, async, first, firstValueFrom, take } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { MenuResponse, MenuCategoryResponse, MenuItemResponse, GuestCartItemResponse } from 'src/app/api-client/models';
import { TokenService } from 'src/app/core/services/token.service';
import {
  getMenuTypeLabel,
  getMenuTypeIcon,
  getMenuTypeColor,
  getMenuTypeBgClass,
  getMenuTypeCssClass,
  getMenuTypeI18nKey,
  getDietaryInfo as getSharedDietaryInfo,
  getAllergenText as getSharedAllergenText,
  getPreparationTimeText as getSharedPreparationTimeText
} from 'src/app/shared/utils';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { NgScrollbarModule } from 'ngx-scrollbar';
import { MenuItemCardComponent } from './menu-item-card/menu-item-card.component';

@Component({
  selector: 'app-room-service',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatToolbarModule,
    MatBadgeModule,
    MatTabsModule,
    MatSnackBarModule,
    MatSelectModule,
    MatFormFieldModule,
    MatInputModule,
    MatSidenavModule,
    MatListModule,
    NgScrollbarModule,
    TranslateModule,
    MenuItemCardComponent
  ],
  templateUrl: './room-service.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RoomServiceComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Observables
  restaurants$: Observable<any[]>;
  menus$: Observable<MenuResponse[]>;
  categories$: Observable<MenuCategoryResponse[]>;
  menuItems$: Observable<MenuItemResponse[]>;
  selectedMenu$: Observable<MenuResponse | null>;
  cart$: Observable<GuestCartItemResponse[]>;
  cartTotal$: Observable<number>;
  cartItemCount$: Observable<number>;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;

  // No order form needed - orders placed in cart management

  // Component state
  selectedCategory = 'all';
  searchQuery = '';
  selectedRestaurantId: string | null = null;
  selectedMenuId: string | null = null;
  activeFilters: Set<string> = new Set();
  sidebarOpen = false;
  sidePanelOpened = true;

  // Session data from local storage
  private hotelId: string | null = null;
  private roomId: string | null = null;
  private tenantId: string | null = null;
  private guestId: string | null = null;

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar,
    private tokenService: TokenService
  ) {
    this.restaurants$ = this.store.select(GuestExperienceSelectors.selectRestaurants);
    this.menus$ = this.store.select(GuestExperienceSelectors.selectMenus);
    this.categories$ = this.store.select(GuestExperienceSelectors.selectCategories);
    this.menuItems$ = this.store.select(GuestExperienceSelectors.selectMenuItems);
    this.selectedMenu$ = this.store.select(GuestExperienceSelectors.selectSelectedMenu);
    this.cart$ = this.store.select(GuestExperienceSelectors.selectCart);
    this.cartTotal$ = this.store.select(GuestExperienceSelectors.selectCartTotal);
    this.cartItemCount$ = this.store.select(GuestExperienceSelectors.selectCartItemCount);
    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);

    // No order form needed - orders placed in cart management
  }

  ngOnInit(): void {
    // Load session data from local storage
    this.loadSessionData();

    // Get restaurant ID from URL parameters
    this.route.params.pipe(takeUntil(this.destroy$)).subscribe(params => {
      const restaurantId = params['restaurantId'];
      if (restaurantId && this.hotelId) {
        this.selectedRestaurantId = restaurantId;
        this.onRestaurantChange(restaurantId);
      } else {
        // No restaurant ID in URL, redirect to restaurant selection
        this.router.navigate(['/guest/restaurants']);
        return;
      }
    });

    // Auto-select first menu if menus are available but no menu is selected
    // This handles cases where menus are already loaded or loaded after component init
    combineLatest([this.menus$, this.selectedMenu$]).pipe(
      takeUntil(this.destroy$)
    ).subscribe(([menus, selectedMenu]) => {
      // Only auto-select if:
      // 1. Menus are loaded
      // 2. No menu is currently selected
      // 3. Restaurant is selected
      // 4. Hotel ID is available
      // 5. There are active menus available
      if (menus.length > 0 && !this.selectedMenuId && this.selectedRestaurantId && this.hotelId) {
        const activeMenus = menus.filter(menu => menu.isActive);
        if (activeMenus.length > 0) {
          const firstMenu = activeMenus[0];
          // Only call onMenuChange if we haven't already selected this menu
          if (firstMenu.id !== this.selectedMenuId) {
            this.onMenuChange(firstMenu.id!);
          }
        }
      }
    });

    // Load cart from database if user is authenticated
    const accessToken = this.tokenService.getAccessToken();
    if (accessToken) {
      this.store.dispatch(GuestExperienceActions.loadCart());
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  isOver(): boolean {
    return window.innerWidth < 1199;
  }

  getMenuIcon(type: number | undefined): string {
    switch (type) {
      case 1: return 'wb_sunny'; // Breakfast
      case 2: return 'lunch_dining'; // Lunch
      case 3: return 'dinner_dining'; // Dinner
      case 4: return 'cake'; // Dessert
      case 5: return 'local_drink'; // Beverages
      default: return 'restaurant';
    }
  }

  getMenuLabel(type: number | undefined): string {
    return getMenuTypeLabel(type || 0);
  }

  getMenuTypeI18nKey(type: number | undefined): string {
    return getMenuTypeI18nKey(type || 0);
  }

  private loadSessionData(): void {
    try {
      // Load session data from local storage using the unified TokenService
      this.hotelId = this.tokenService.getHotelId();
      this.roomId = this.tokenService.getRoomId();
      this.tenantId = this.tokenService.getTenantId();
      this.guestId = this.tokenService.getGuestId();

      // Session data loaded successfully
    } catch (error) {
      // Error loading session data, redirect to login
      this.router.navigate(['/guest/pin']);
    }
  }

  onBackToDashboard(): void {
    this.router.navigate(['/guest/restaurants']);
  }

  onBackToRestaurants(): void {
    this.router.navigate(['/guest/restaurants']);
  }

  onRestaurantChange(restaurantId: string): void {
    this.selectedRestaurantId = restaurantId;
    this.selectedMenuId = null; // Clear menu selection

    if (!this.hotelId) {
      return;
    }

    // Load menus for selected restaurant
    this.store.dispatch(GuestExperienceActions.loadMenus({ hotelId: this.hotelId, restaurantId }));

    // Auto-select first menu when menus are loaded for the selected restaurant
    this.menus$.pipe(
      takeUntil(this.destroy$),
      map(menus => menus.filter(menu => menu.isActive)),
      map(activeMenus => activeMenus.length > 0 ? activeMenus[0] : null),
      take(1) // Only take the first emission after restaurant change
    ).subscribe(firstMenu => {
      if (firstMenu) {
        this.onMenuChange(firstMenu.id!);
      }
    });
  }

  onMenuChange(menuId: string): void {
    this.selectedMenuId = menuId;

    if (!this.hotelId || !this.selectedRestaurantId) {
      return;
    }

    // First, find the menu object from the loaded menus
    this.menus$.pipe(
      map(menus => menus.find(menu => menu.id === menuId)),
      take(1)
    ).subscribe(selectedMenu => {
      if (selectedMenu) {
        // Dispatch selectMenu action to update the store
        this.store.dispatch(GuestExperienceActions.selectMenu({ menu: selectedMenu }));

        // Also set the cart menu to ensure compatibility
        this.store.dispatch(GuestExperienceActions.setCartMenu({ menuId }));
      }
    });

    // Load categories and items for the selected menu
    this.store.dispatch(GuestExperienceActions.loadCategories({
      hotelId: this.hotelId,
      restaurantId: this.selectedRestaurantId,
      menuId
    }));
    this.store.dispatch(GuestExperienceActions.loadMenuItems({
      hotelId: this.hotelId,
      restaurantId: this.selectedRestaurantId,
      menuId
    }));
  }

  onCategoryChange(category: string): void {
    this.selectedCategory = category;
  }

  onSearchChange(query: string): void {
    this.searchQuery = query.toLowerCase();
  }

  getFilteredAndSortedMenuItems(menuItems: MenuItemResponse[]): MenuItemResponse[] {
    let filtered = [...menuItems];

    // Filter by category
    if (this.selectedCategory !== 'all') {
      filtered = filtered.filter(item => item.menuCategoryId === this.selectedCategory);
    }

    // Filter by search query
    if (this.searchQuery) {
      filtered = filtered.filter(item =>
        (item.name && item.name.toLowerCase().includes(this.searchQuery)) ||
        (item.description && item.description.toLowerCase().includes(this.searchQuery))
      );
    }

    // Filter by dietary restrictions and spicy
    if (this.activeFilters.size > 0) {
      filtered = filtered.filter(item => {
        // Check vegetarian filter
        if (this.activeFilters.has('vegetarian')) {
          const restrictions = item.dietaryRestrictions?.toLowerCase() || '';
          if (!restrictions.includes('vegetarian')) {
            return false;
          }
        }

        // Check vegan filter
        if (this.activeFilters.has('vegan')) {
          const restrictions = item.dietaryRestrictions?.toLowerCase() || '';
          if (!restrictions.includes('vegan')) {
            return false;
          }
        }

        // Check spicy filter
        if (this.activeFilters.has('spicy')) {
          if (!item.isSpicy) {
            return false;
          }
        }

        return true;
      });
    }

    return filtered;
  }

  // Keep old method for backward compatibility
  getFilteredMenuItems(menuItems: MenuItemResponse[]): MenuItemResponse[] {
    return this.getFilteredAndSortedMenuItems(menuItems);
  }

  onAddToCart(item: MenuItemResponse, specialInstructions?: string): void {
    this.store.dispatch(GuestExperienceActions.addToCart({
      item,
      quantity: 1,
      specialInstructions
    }));

    this.snackBar.open(
      `${item.name} added to cart`,
      'View Cart',
      { duration: 3000 }
    );
  }

  // Get current quantity of item in cart - returns Observable for template use
  getItemQuantity(itemId: string): Observable<number> {
    return this.cart$.pipe(
      map(cart => {
        const cartItem = cart.find(ci => ci.menuItemId === itemId);
        return cartItem ? (cartItem.quantity || 0) : 0;
      })
    );
  }

  // Get cart item ID for a menu item - returns Observable for template use
  getCartItemId(menuItemId: string): Observable<string> {
    return this.cart$.pipe(
      map(cart => {
        const cartItem = cart.find(ci => ci.menuItemId === menuItemId);
        return cartItem ? (cartItem.id || '') : '';
      })
    );
  }

  // Increase quantity - dispatch increase action
  onIncreaseQuantity(item: MenuItemResponse): void {
    // For increase, we can use the existing addToCart action
    // The effect will handle the logic of adding or increasing quantity
    this.store.dispatch(GuestExperienceActions.increaseCartItemQuantity({
      itemId: item.id || ''
    }));
  }

  // Decrease quantity - dispatch decrease action
  onDecreaseQuantity(item: MenuItemResponse): void {
    // Dispatch a new action that will handle finding the cart item ID in the effect
    this.store.dispatch(GuestExperienceActions.decreaseCartItemQuantityByMenuItem({
      menuItemId: item.id || ''
    }));
  }


  // Cart navigation - orders placed in cart management
  onNavigateToCart(): void {
    this.router.navigate(['/guest/cart']);
  }

  getCategoryIcon(categoryName: string): string {
    if (!categoryName) return 'restaurant';

    const name = categoryName.toLowerCase();
    if (name.includes('appetizer') || name.includes('starter')) return 'restaurant';
    if (name.includes('main') || name.includes('entree')) return 'lunch_dining';
    if (name.includes('salad')) return 'eco';
    if (name.includes('beverage') || name.includes('drink')) return 'local_drink';
    if (name.includes('dessert')) return 'cake';
    if (name.includes('soup')) return 'ramen_dining';
    if (name.includes('pizza')) return 'local_pizza';
    if (name.includes('burger')) return 'lunch_dining';

    return 'restaurant';
  }

  getPreparationTimeText(minutes: number): string {
    if (minutes < 5) return 'GUEST.ROOM_SERVICE.PREPARATION_TIME.READY_NOW';
    if (minutes < 15) return 'GUEST.ROOM_SERVICE.PREPARATION_TIME.MINUTES';
    return 'GUEST.ROOM_SERVICE.PREPARATION_TIME.MINUTES_LONG';
  }

  getPreparationTimeMinutes(minutes: number): number {
    return minutes;
  }

  getDietaryInfo(item: MenuItemResponse): string[] {
    const info = [];
    if (item.dietaryRestrictions) {
      const restrictions = item.dietaryRestrictions.toLowerCase();
      if (restrictions.includes('vegetarian')) info.push('GUEST.ROOM_SERVICE.VEGETARIAN');
      if (restrictions.includes('vegan')) info.push('GUEST.ROOM_SERVICE.VEGAN');
      if (restrictions.includes('gluten')) info.push('GUEST.ROOM_SERVICE.GLUTEN_FREE');
    }
    if (item.isSpicy) info.push('GUEST.ROOM_SERVICE.SPICY');
    return info;
  }

  getAllergenText(allergens: string | null): string {
    if (!allergens) return 'GUEST.ROOM_SERVICE.ALLERGENS.NO_ALLERGENS';
    return 'GUEST.ROOM_SERVICE.ALLERGENS.CONTAINS';
  }

  getAllergens(allergens: string | null): string | null {
    return allergens;
  }

  // Use shared utility functions
  getMenuTypeLabel = getMenuTypeLabel;
  getMenuTypeIcon = getMenuTypeIcon;
  getMenuTypeColor = getMenuTypeColor;
  getMenuTypeBgClass = getMenuTypeBgClass;
  getMenuTypeCssClass = getMenuTypeCssClass;

  // Navigate to cart management page instead of scrolling
  scrollToCart(): void {
    this.onNavigateToCart();
  }

  onClearError(): void {
    this.store.dispatch(GuestExperienceActions.clearError());
  }

  getCategoryHeaderIcon(): string {
    if (this.selectedCategory === 'all') {
      return 'restaurant_menu';
    }
    // This should be updated to get the actual category icon
    return 'restaurant';
  }

  getCategoryHeaderTitle(): string {
    if (this.selectedCategory === 'all') {
      return 'All Menu Items';
    }
    // This should be updated to get the actual category name
    return 'Menu Items';
  }

  clearFilters(): void {
    this.activeFilters.clear();
    this.searchQuery = '';
    this.selectedCategory = 'all';
  }

  onFilterToggle(filterId: string): void {
    if (this.activeFilters.has(filterId)) {
      this.activeFilters.delete(filterId);
    } else {
      this.activeFilters.add(filterId);
    }
  }

  trackByItemId(index: number, item: MenuItemResponse): string {
    return item.id || index.toString();
  }
}
