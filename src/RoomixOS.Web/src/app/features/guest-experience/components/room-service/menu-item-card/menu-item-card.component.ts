import { Component, ChangeDetectionStrategy, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatBadgeModule } from '@angular/material/badge';
import { TranslateModule } from '@ngx-translate/core';
import { MenuItemResponse } from 'src/app/api-client/models';

@Component({
  selector: 'app-menu-item-card',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatChipsModule,
    MatBadgeModule,
    TranslateModule
  ],
  templateUrl: './menu-item-card.component.html',
  styleUrls: ['./menu-item-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuItemCardComponent {
  @Input() menuItem!: MenuItemResponse;
  @Input() quantity: number = 0;

  @Output() addToCart = new EventEmitter<MenuItemResponse>();
  @Output() increaseQuantity = new EventEmitter<MenuItemResponse>();
  @Output() decreaseQuantity = new EventEmitter<MenuItemResponse>();


  onAddToCart(): void {
    this.addToCart.emit(this.menuItem);
  }

  onIncreaseQuantity(): void {
    this.increaseQuantity.emit(this.menuItem);
  }

  onDecreaseQuantity(): void {
    this.decreaseQuantity.emit(this.menuItem);
  }

  getItemImage(): string | null {
    // First priority: use imageUrl if available
    if (this.menuItem.imageUrl) {
      return this.menuItem.imageUrl;
    }
    
    // Second priority: use thumbnailUrl if available
    if (this.menuItem.thumbnailUrl) {
      return this.menuItem.thumbnailUrl;
    }
    
    // No image available
    return null;
  }

  onImageError(event: any): void {
    // Hide the image if it fails to load
    event.target.style.display = 'none';
  }

  getPrice(): number {
    return this.menuItem.roomServicePrice || this.menuItem.basePrice || 0;
  }

  getDietaryInfo(): string[] {
    const info: string[] = [];

    if (this.menuItem.dietaryRestrictions) {
      const restrictions = this.menuItem.dietaryRestrictions.toLowerCase();
      if (restrictions.includes('vegetarian')) info.push('GUEST.ROOM_SERVICE.VEGETARIAN');
      if (restrictions.includes('vegan')) info.push('GUEST.ROOM_SERVICE.VEGAN');
      if (restrictions.includes('gluten')) info.push('GUEST.ROOM_SERVICE.GLUTEN_FREE');
    }

    if (this.menuItem.isSpicy) info.push('GUEST.ROOM_SERVICE.SPICY');

    return info;
  }

  getDietaryChipColor(info: string): string {
    switch (info.toLowerCase()) {
      case 'spicy': return 'warn';
      case 'vegan': return 'accent';
      case 'vegetarian': return 'accent';
      default: return 'primary';
    }
  }

  getDietaryIcon(info: string): string {
    switch (info.toLowerCase()) {
      case 'vegetarian': return 'eco';
      case 'vegan': return 'nature';
      case 'gluten-free': return 'no_meals';
      case 'spicy': return 'local_fire_department';
      default: return 'info';
    }
  }

  isChefSpecial(): boolean {
    // This could be based on a property or business logic
    return this.menuItem.description?.toLowerCase().includes("chef's special") || false;
  }

  getPreparationTimeText(): string {
    const minutes = this.menuItem.preparationTimeMinutes || 0;
    if (minutes < 5) return 'Ready now';
    if (minutes < 15) return `${minutes} min`;
    return `${minutes} minutes`;
  }

  getAllergenText(): string {
    if (!this.menuItem.allergens) return 'No allergens';
    return `Contains: ${this.menuItem.allergens}`;
  }
}