import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';

import { OrderStatus, OrderType, KitchenOrderResponse, KitchenOrderItemResponse } from '../../../../api-client/models';
import { selectIsOrderUpdating } from '../../store/kitchen.selectors';
import { OrderStatusUtils } from '../../../../shared/utils';
import { MatBadgeModule } from '@angular/material/badge';

@Component({
  selector: 'app-order-card',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    TablerIconsModule,
    MatBadgeModule
  ],
  templateUrl: './order-card.component.html',
  styleUrls: ['./order-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderCardComponent {
  @Input() order!: KitchenOrderResponse;
  @Input() workflow: 'kitchen' | 'delivery' = 'kitchen';
  @Output() statusUpdate = new EventEmitter<KitchenOrderResponse>();
  @Output() orderSelect = new EventEmitter<KitchenOrderResponse>();

  // Expose enums to template
  OrderStatus = OrderStatus;
  OrderType = OrderType;

  // Expandable state
  isExpanded = false;

  constructor(private store: Store) { }

  get isUpdating$(): Observable<boolean> {
    return this.store.select(selectIsOrderUpdating(this.order.id || ''));
  }

  get orderAge(): number {
    return OrderStatusUtils.getOrderAge(this.order.placedAt);
  }

  get isOverdue(): boolean {
    return OrderStatusUtils.isOrderOverdue(this.order.placedAt, 30);
  }

  get estimatedTotalPrepTime(): number {
    return OrderStatusUtils.calculateTotalPrepTime(this.order.items);
  }

  onStatusUpdate(): void {
    this.statusUpdate.emit(this.order);
  }

  onSelectOrder(): void {
    this.orderSelect.emit(this.order);
  }

  getStatusColor(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusColor(status);
  }

  getStatusIcon(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusIcon(status);
  }


  canUpdateStatus(currentStatus: OrderStatus | undefined): boolean {
    // First check basic canUpdate property
    if (!OrderStatusUtils.canUpdateStatus(currentStatus)) {
      return false;
    }
    
    // Then check if there are available transitions for this workflow
    const transitions = OrderStatusUtils.getAvailableStatusTransitions(currentStatus, this.workflow);
    return transitions.length > 0;
  }

  getNextStatusAction(currentStatus: OrderStatus | undefined): string {
    return OrderStatusUtils.getActionText(currentStatus, this.workflow);
  }

  getHeaderColorTheme(): string {
    // Priority 1: If order is overdue/timed out - RED
    if (this.isOrderTimedOut()) {
      return 'error'; // Red for timed out orders
    }
    
    // Priority 2: If order is overdue by age - DANGER
    if (this.isOverdue) {
      return 'warn'; // Orange-red for overdue orders
    }
    
    // Priority 3: Status-based colors using configuration
    const statusColor = OrderStatusUtils.getStatusColor(this.order.status);
    switch (statusColor) {
      case 'warn':
        return 'warning';
      case 'accent':
        return 'primary';
      case 'primary':
        return 'secondary';
      case '':
        return 'success';
      default:
        return 'primary';
    }
  }

  isOrderTimedOut(): boolean {
    // Check if order has exceeded expected prep time based on items
    if (!this.order.placedAt || this.estimatedTotalPrepTime === 0) {
      return false;
    }
    
    const placedTime = new Date(this.order.placedAt).getTime();
    const currentTime = Date.now();
    const elapsedMinutes = (currentTime - placedTime) / (1000 * 60);
    
    // Consider timed out if elapsed time is 1.5x the estimated prep time
    // This gives some buffer but flags truly late orders
    const timeoutThreshold = this.estimatedTotalPrepTime * 1.5;
    
    return elapsedMinutes > timeoutThreshold;
  }

  getDisplayItems() {
    // Show max 3 items to keep card clean
    return this.order.items?.slice(0, 3) || [];
  }

  hasMoreItems(): boolean {
    return Boolean(this.order.items && this.order.items.length > 3);
  }

  shouldShowExpandButton(): boolean {
    // Only show expand button when there are 3 or more additional items (6+ total items)
    return Boolean(this.order.items && this.order.items.length >= 6);
  }

  getRemainingItems() {
    return this.order.items?.slice(3) || [];
  }

  getRemainingItemsCount(): number {
    return this.hasMoreItems() && this.order.items ? this.order.items.length - 3 : 0;
  }

  toggleExpanded(): void {
    this.isExpanded = !this.isExpanded;
  }

  getCategorySummary(): string {
    if (!this.shouldShowExpandButton()) return '';
    
    const remainingItems = this.getRemainingItems();
    const categories = this.categorizeItems(remainingItems);
    
    const summary: string[] = [];
    if (categories.mains > 0) summary.push(`${categories.mains} mains`);
    if (categories.sides > 0) summary.push(`${categories.sides} sides`);
    if (categories.drinks > 0) summary.push(`${categories.drinks} drinks`);
    if (categories.desserts > 0) summary.push(`${categories.desserts} desserts`);
    if (categories.others > 0) summary.push(`${categories.others} others`);
    
    return summary.join(', ') || 'items';
  }

  private categorizeItems(items: KitchenOrderItemResponse[]): { mains: number, sides: number, drinks: number, desserts: number, others: number } {
    const categories = { mains: 0, sides: 0, drinks: 0, desserts: 0, others: 0 };
    
    items.forEach(item => {
      const name = item.name?.toLowerCase() || '';
      
      // Simple categorization based on item names
      const quantity = item.quantity ?? 1;
      if (this.isMainCourse(name)) {
        categories.mains += quantity;
      } else if (this.isDrink(name)) {
        categories.drinks += quantity;
      } else if (this.isDessert(name)) {
        categories.desserts += quantity;
      } else if (this.isSide(name)) {
        categories.sides += quantity;
      } else {
        categories.others += quantity;
      }
    });
    
    return categories;
  }

  private isMainCourse(name: string): boolean {
    const mainKeywords = ['steak', 'chicken', 'beef', 'pork', 'lamb', 'fish', 'salmon', 'burger', 'pizza', 'pasta', 'curry', 'lobster', 'shrimp'];
    return mainKeywords.some(keyword => name.includes(keyword));
  }

  private isDrink(name: string): boolean {
    const drinkKeywords = ['water', 'juice', 'soda', 'cola', 'wine', 'beer', 'coffee', 'tea', 'latte', 'cappuccino', 'smoothie', 'shake', 'cocktail', 'whiskey', 'vodka', 'rum'];
    return drinkKeywords.some(keyword => name.includes(keyword));
  }

  private isDessert(name: string): boolean {
    const dessertKeywords = ['cake', 'ice cream', 'chocolate', 'tiramisu', 'pudding', 'pie', 'tart', 'mousse', 'parfait', 'sundae', 'brownie', 'cookie', 'cheesecake'];
    return dessertKeywords.some(keyword => name.includes(keyword));
  }

  private isSide(name: string): boolean {
    const sideKeywords = ['fries', 'salad', 'rice', 'potato', 'bread', 'soup', 'wings', 'chips', 'naan', 'asparagus', 'vegetables', 'beans', 'peas'];
    return sideKeywords.some(keyword => name.includes(keyword));
  }
}