import { Component, ChangeDetectionStrategy, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatListModule } from '@angular/material/list';
import { MatDividerModule } from '@angular/material/divider';
import { TranslateModule } from '@ngx-translate/core';
import { MenuResponse, MenuCategoryResponse } from 'src/app/api-client/models';

export interface FilterOption {
  id: string;
  label: string;
  icon: string;
  active: boolean;
}

@Component({
  selector: 'app-menu-sidebar',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatListModule,
    MatDividerModule,
    TranslateModule
  ],
  templateUrl: './menu-sidebar.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuSidebarComponent {
  @Input() menus: MenuResponse[] = [];
  @Input() categories: MenuCategoryResponse[] = [];
  @Input() selectedMenuId: string | null = null;
  @Input() selectedCategory: string = 'all';
  @Output() menuSelected = new EventEmitter<string>();
  @Output() categorySelected = new EventEmitter<string>();
  @Output() filterToggled = new EventEmitter<string>();

  filters: FilterOption[] = [
    { id: 'vegetarian', label: 'Vegetarian', icon: 'eco', active: false },
    { id: 'vegan', label: 'Vegan', icon: 'nature', active: false },
    { id: 'glutenFree', label: 'Gluten Free', icon: 'no_meals', active: false },
    { id: 'spicy', label: 'Spicy', icon: 'local_fire_department', active: false },
    { id: 'chefSpecial', label: "Chef's Special", icon: 'star', active: false }
  ];

  onMenuSelect(menuId: string): void {
    this.menuSelected.emit(menuId);
  }

  onCategorySelect(categoryId: string): void {
    this.categorySelected.emit(categoryId);
  }

  onFilterToggle(filterId: string): void {
    const filter = this.filters.find(f => f.id === filterId);
    if (filter) {
      filter.active = !filter.active;
    }
    this.filterToggled.emit(filterId);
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
    switch (type) {
      case 1: return 'Breakfast';
      case 2: return 'Lunch';
      case 3: return 'Dinner';
      case 4: return 'Desserts';
      case 5: return 'Beverages';
      default: return 'Menu';
    }
  }

  getCategoryIcon(categoryName: string | undefined): string {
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
}