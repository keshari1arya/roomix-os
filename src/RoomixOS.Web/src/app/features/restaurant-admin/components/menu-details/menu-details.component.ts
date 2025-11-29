import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Store } from '@ngrx/store';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatTabsModule, MatTabChangeEvent } from '@angular/material/tabs';
import { MatListModule } from '@angular/material/list';
import { MatDialog } from '@angular/material/dialog';
import { TranslateModule } from '@ngx-translate/core';
import { combineLatest, firstValueFrom, map, Observable } from 'rxjs';
import { MenuResponse } from '../../../../api-client/models/menu-response';
import { selectMenuById } from '../../store/menus/menus.selectors';
import { selectCategoriesListForMenu } from '../../store/categories/categories.selectors';
import { selectMenuItemsListForMenu } from '../../store/menuitems/menuitems.selectors';
import { CategoriesActions } from '../../store/categories/categories.actions';
import { MenuItemsActions } from '../../store/menuitems/menuitems.actions';
import * as HotelSelectors from '../../../hotel/store/hotel.selectors';
import * as AppSelectors from '../../../../store/app.selectors';
import { MenuCategoryResponse } from '../../../../api-client/models/menu-category-response';
import { MenuItemResponse } from '../../../../api-client/models/menu-item-response';
import { MenuItemsComponent } from '../menuitems/menuitems.component';
import { CategoriesComponent } from '../categories/categories.component';
import { CategoryEditDialogComponent } from '../categories/category-edit-dialog/category-edit-dialog.component';
import { MenuItemEditDialogComponent } from '../menuitems/menuitem-edit-dialog/menuitem-edit-dialog.component';
import { TablerIconComponent } from 'angular-tabler-icons';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';

type MenuDetailsViewModel = {
  menu: MenuResponse | null | undefined;
  categoriesCount: number;
  itemsCount: number;
  activeItemsCount: number;
};

@Component({
  selector: 'rxos-restaurant-menu-details',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatTabsModule, MatListModule, TranslateModule, MenuItemsComponent, CategoriesComponent, MatFormFieldModule, MatInputModule, MatIconModule, TablerIconComponent],
  templateUrl: './menu-details.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuDetailsComponent implements OnInit {
  menuId: string | null = null;
  restaurantId: string | null = null;
  vm$!: Observable<MenuDetailsViewModel>;
  categories$!: Observable<MenuCategoryResponse[]>;
  items$!: Observable<MenuItemResponse[]>;
  private itemsLoaded = false;
  private categoriesLoaded = false;

  constructor(private store: Store, private route: ActivatedRoute, private dialog: MatDialog) {}

  ngOnInit(): void {
    this.menuId = this.route.snapshot.paramMap.get('menuId');
    this.restaurantId = this.route.snapshot.paramMap.get('restaurantId');
    if (!this.menuId || !this.restaurantId) return;
    // Load only items by default (first tab)
    this.loadForTab('items');
    this.categories$ = this.store.select(selectCategoriesListForMenu(this.menuId));
    this.items$ = this.store.select(selectMenuItemsListForMenu(this.menuId));
    this.vm$ = combineLatest([
      this.store.select(selectMenuById(this.menuId)),
      this.store.select(selectCategoriesListForMenu(this.menuId)),
      this.store.select(selectMenuItemsListForMenu(this.menuId))
    ]).pipe(
      map(([menu, categories, items]) => ({
        menu,
        categoriesCount: categories.length,
        itemsCount: items.length,
        activeItemsCount: items.filter(i => i?.isAvailable).length
      }))
    );
  }

  private async loadForTab(tab: 'items' | 'categories'): Promise<void> {
    if (!this.menuId) return;
    const h = await firstValueFrom(this.store.select(AppSelectors.selectCurrentHotel));
    if (h?.id) {
      if (tab === 'items' && !this.itemsLoaded && this.restaurantId) {
        this.store.dispatch(MenuItemsActions.loadMenuItems({ 
          hotelId: h.id, 
          restaurantId: this.restaurantId, 
          menuId: this.menuId 
        }));
        this.itemsLoaded = true;
      }
      if (tab === 'categories' && !this.categoriesLoaded && this.restaurantId) {
        this.store.dispatch(CategoriesActions.loadCategories({ 
          hotelId: h.id, 
          restaurantId: this.restaurantId, 
          menuId: this.menuId 
        }));
        this.categoriesLoaded = true;
      }
    }
  }

  async onTabChange(event: MatTabChangeEvent): Promise<void> {
    // index 0: Items, index 1: Categories
    const tab = event.index === 0 ? 'items' : 'categories';
    await this.loadForTab(tab);
  }

  async addCategory(): Promise<void> {
    if (!this.menuId) return;
    const dialogRef = this.dialog.open(CategoryEditDialogComponent);
    const payload = await firstValueFrom(dialogRef.afterClosed());
    if (!payload) return;
    const h = await firstValueFrom(this.store.select(AppSelectors.selectCurrentHotel));
    if (h?.id && this.restaurantId) {
      this.store.dispatch(CategoriesActions.createCategory({ 
        hotelId: h.id, 
        restaurantId: this.restaurantId, 
        menuId: this.menuId, 
        payload 
      }));
      await this.loadForTab('categories');
    }
  }

  async addMenuItem(): Promise<void> {
    if (!this.menuId) return;
    const categories = await firstValueFrom(this.store.select(selectCategoriesListForMenu(this.menuId)));
    const dialogRef = this.dialog.open(MenuItemEditDialogComponent, { data: { categories: categories || [] } });
    const payload = await firstValueFrom(dialogRef.afterClosed());
    if (!payload) return;
    const h = await firstValueFrom(this.store.select(AppSelectors.selectCurrentHotel));
    if (h?.id && this.restaurantId) {
      this.store.dispatch(MenuItemsActions.createMenuItem({ 
        hotelId: h.id, 
        restaurantId: this.restaurantId, 
        menuId: this.menuId, 
        payload 
      }));
      await this.loadForTab('items');
    }
  }
}
