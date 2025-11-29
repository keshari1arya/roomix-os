import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { GuestCartResponse, GuestCartItemResponse } from 'src/app/api-client/models';

@Component({
  selector: 'app-cart-summary',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatDividerModule,
    RouterModule,
    TranslateModule
  ],
  templateUrl: './cart-summary.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CartSummaryComponent {
  @Input() cart: GuestCartItemResponse[] | null = null;
  @Input() total: number | null = 0;
  
  @Output() quantityChange = new EventEmitter<{itemId: string, quantity: number}>();
  @Output() clearCart = new EventEmitter<void>();
  @Output() proceedToCheckout = new EventEmitter<void>();

  onIncreaseQuantity(itemId: string, currentQuantity: number): void {
    this.quantityChange.emit({ itemId, quantity: currentQuantity + 1 });
  }

  onDecreaseQuantity(itemId: string, currentQuantity: number): void {
    this.quantityChange.emit({ itemId, quantity: Math.max(0, currentQuantity - 1) });
  }

  onClearAllItems(): void {
    this.clearCart.emit();
  }

  onCheckout(): void {
    this.proceedToCheckout.emit();
  }

  get hasItems(): boolean {
    return (this.cart?.length || 0) > 0;
  }

  get itemCount(): number {
    return this.cart?.reduce((sum: number, item: GuestCartItemResponse) => sum + (item.quantity || 0), 0) || 0;
  }
}
