import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';
import { MatSlideToggleModule, MatSlideToggleChange } from '@angular/material/slide-toggle';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { TranslateModule } from '@ngx-translate/core';
import { selectMenuItemsListForMenu, selectMenuItemsLoadingForMenu } from '../../store/menuitems/menuitems.selectors';
import { MenuItemsActions } from '../../store/menuitems/menuitems.actions';
import { MenuItem } from '../../store/menuitems/menuitems.models';
import { selectSelectedHotel } from '../../../hotel/store/hotel.selectors';
import { MatDialog } from '@angular/material/dialog';
import { MenuItemEditDialogComponent } from './menuitem-edit-dialog/menuitem-edit-dialog.component';
import { MenuItemDetailsDialogComponent, MenuItemDetailsDialogData } from './menuitem-details-dialog/menuitem-details-dialog.component';
import { ConfirmDeleteDialogComponent } from '../../../../shared/dialogs/confirm-delete/confirm-delete.dialog';
import { BehaviorSubject, combineLatest, firstValueFrom, map } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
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
  selector: 'rxos-restaurant-menuitems',
  standalone: true,
  imports: [
    CommonModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatButtonModule,
    MatDividerModule,
    MatSlideToggleModule,
    MatTableModule,
    MatPaginatorModule,
    MatIconModule,
    TranslateModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
  ],
  templateUrl: './menuitems.component.html',
  styleUrls: ['./menuitems.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuItemsComponent implements OnInit {
  menuId = this.route.snapshot.paramMap.get('menuId') as string;
  restaurantId = this.route.snapshot.paramMap.get('restaurantId') as string;
  items$ = this.store.select(selectMenuItemsListForMenu(this.menuId));
  loading$ = this.store.select(selectMenuItemsLoadingForMenu(this.menuId));
  selectedRestaurant$ = this.store.select(selectSelectedRestaurant);
  // categories$ removed due to filter removal
  columnsToDisplay: string[] = ['thumbnail', 'name', 'basePrice', 'available', 'actions'];
  columnsToDisplayWithExpand: string[] = this.columnsToDisplay; // no expand for now
  isAdmin$ = this.authService.isAuthenticated$; // placeholder; refine later
  pageSize = 10;
  pageState$ = new BehaviorSubject<{ index: number; size: number }>({ index: 0, size: this.pageSize });
  paginatedItems$ = combineLatest([this.items$, this.pageState$]).pipe(
    map(([items, state]) => {
      const start = state.index * state.size;
      return (items || []).slice(start, start + state.size);
    })
  );
  
  // Hotel context
  private currentHotelId$ = this.store.select(AppSelectors.selectCurrentHotelId);
  
  constructor(
    private route: ActivatedRoute, 
    private router: Router,
    private store: Store, 
    private dialog: MatDialog, 
    private authService: AuthService
  ) { }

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
        this.store.dispatch(MenuItemsActions.loadMenuItems({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId }));
      }
    }).unsubscribe();
  }

  async refresh(): Promise<void> {
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId && this.menuId && this.restaurantId) {
        this.store.dispatch(MenuItemsActions.loadMenuItems({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId }));
      }
    }).unsubscribe();
  }

  async createMenuItem(): Promise<void> {
    const dialogRef = this.dialog.open(MenuItemEditDialogComponent, { data: { categories: [] } });
    dialogRef.afterClosed().subscribe(async payload => {
      if (payload) {
        this.currentHotelId$.subscribe(hotelId => {
          if (hotelId && this.menuId && this.restaurantId) {
            this.store.dispatch(MenuItemsActions.createMenuItem({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, payload }));
          }
        }).unsubscribe();
      }
    });
  }

  viewDetails(item: MenuItem): void {
    const dialogData: MenuItemDetailsDialogData = {
      menuItem: item
    };
    this.dialog.open(MenuItemDetailsDialogComponent, {
      width: '600px',
      maxWidth: '90vw',
      data: dialogData
    });
  }

  async openEdit(it: MenuItem): Promise<void> {
    const dialogRef = this.dialog.open(MenuItemEditDialogComponent, { data: { initial: it, categories: [] } });
    dialogRef.afterClosed().subscribe(async payload => {
      if (payload) {
        this.currentHotelId$.subscribe(hotelId => {
          if (hotelId && this.menuId && this.restaurantId && it?.id) {
            this.store.dispatch(MenuItemsActions.updateMenuItem({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, itemId: it.id, payload }));
          }
        }).unsubscribe();
      }
    });
  }

  async deleteItem(it: MenuItem): Promise<void> {
    const dialogRef = this.dialog.open(ConfirmDeleteDialogComponent, {
      data: {
        titleKey: 'COMMON.DELETE',
        messageKey: 'RESTAURANT.ADMIN.MENUITEMS.MESSAGES.DELETE_CONFIRM',
        entityNameKey: 'RESTAURANT.ADMIN.MENUITEMS.TITLE',
        ids: [it?.id]
      }
    });
    dialogRef.afterClosed().subscribe(async (res) => {
      if (res === 'delete') {
        this.currentHotelId$.subscribe(hotelId => {
          if (hotelId && this.menuId && this.restaurantId && it?.id) {
            this.store.dispatch(MenuItemsActions.deleteMenuItem({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, itemId: it.id }));
          }
        }).unsubscribe();
      }
    });
  }

  async toggleAvailability(event: MatSlideToggleChange, it: MenuItem): Promise<void> {
    const isAvailable = event.checked;
    this.currentHotelId$.subscribe(hotelId => {
      if (hotelId && this.menuId && this.restaurantId && it?.id) {
        this.store.dispatch(MenuItemsActions.toggleMenuItemAvailability({ hotelId, restaurantId: this.restaurantId, menuId: this.menuId, itemId: it.id, isAvailable }));
      }
    }).unsubscribe();
  }

  // filter/search/sort removed per request

  onPage(event: PageEvent): void {
    this.pageSize = event.pageSize;
    this.pageState$.next({ index: event.pageIndex, size: event.pageSize });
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
