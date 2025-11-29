import { Component, Inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { OrderStatus, OrderType, KitchenOrderResponse } from '../../../../api-client/models';
import { OrderStatusUtils } from '../../../../shared/utils';

export interface OrderAcknowledgmentData {
  order: KitchenOrderResponse;
}

@Component({
  selector: 'app-order-acknowledgment-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TranslateModule,
    MatDialogModule,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatDividerModule,
    MatFormFieldModule,
    MatInputModule,
    MatListModule,
    MatProgressSpinnerModule,
    TablerIconsModule
  ],
  templateUrl: './order-acknowledgment-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderAcknowledgmentDialogComponent {
  isProcessing = false;
  selectedAction: 'mute' | 'accept' | 'reject' | null = null;
  rejectionMessage = '';
  showRejectionError = false;

  constructor(
    public dialogRef: MatDialogRef<OrderAcknowledgmentDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: OrderAcknowledgmentData
  ) {
    // Prevent dialog from closing on backdrop click or ESC key
    dialogRef.disableClose = true;
  }

  /**
   * Handle mute (stop beeping for this order for 1 minute)
   */
  onMute(): void {
    this.selectedAction = 'mute';
    this.isProcessing = true;

    setTimeout(() => {
      this.dialogRef.close({
        action: 'mute',
        acknowledged: false,
        order: this.data.order
      });
    }, 300); // Small delay to show loading state
  }

  /**
   * Handle accept order (take responsibility)
   */
  onAccept(): void {
    this.selectedAction = 'accept';
    this.isProcessing = true;

    // Close dialog and return accept result
    setTimeout(() => {
      this.dialogRef.close({
        action: 'accept',
        acknowledged: true,
        order: this.data.order,
        newStatus: OrderStatus.$2 // Change to Accepted status
      });
    }, 500); // Small delay to show loading state
  }

  /**
   * Handle reject order (decline)
   */
  onReject(): void {
    // Validate rejection message
    if (!this.rejectionMessage?.trim()) {
      this.showRejectionError = true;
      return;
    }

    this.showRejectionError = false;
    this.selectedAction = 'reject';
    this.isProcessing = true;

    // Close dialog and return reject result
    setTimeout(() => {
      this.dialogRef.close({
        action: 'reject',
        acknowledged: true,
        order: this.data.order,
        newStatus: OrderStatus.$8, // Change to Rejected status (OrderStatus.$8 = Rejected)
        rejectionMessage: this.rejectionMessage?.trim()
      });
    }, 500); // Small delay to show loading state
  }


  /**
   * Clear rejection error when user starts typing
   */
  onRejectionMessageChange(): void {
    if (this.showRejectionError && this.rejectionMessage?.trim()) {
      this.showRejectionError = false;
    }
  }

  /**
   * Get order age in minutes
   */
  getOrderAge(): number {
    return OrderStatusUtils.getOrderAge(this.data.order.placedAt);
  }

  /**
   * Get formatted order placement time
   */
  getFormattedOrderTime(): string {
    if (!this.data.order.placedAt) return '';
    
    const orderTime = new Date(this.data.order.placedAt);
    return orderTime.toLocaleTimeString('en-US', { 
      hour: '2-digit', 
      minute: '2-digit',
      hour12: true 
    });
  }

  /**
   * Get total estimated prep time
   */
  getTotalPrepTime(): number {
    return OrderStatusUtils.calculateTotalPrepTime(this.data.order.items);
  }

  /**
   * Get order type label for translation
   */
  getOrderTypeLabel(): string {
    switch (this.data.order.orderType) {
      case OrderType.$0:
        return 'KITCHEN.ORDER_TYPE.ROOM_SERVICE';
      case OrderType.$1:
        return 'KITCHEN.ORDER_TYPE.DINE_IN';
      case OrderType.$2:
        return 'KITCHEN.ORDER_TYPE.TAKEOUT';
      default:
        return 'KITCHEN.ORDER_TYPE.UNKNOWN';
    }
  }

  /**
   * Get order type icon
   */
  getOrderTypeIcon(): string {
    switch (this.data.order.orderType) {
      case OrderType.$0:
        return 'home';
      case OrderType.$1:
        return 'utensils';
      case OrderType.$2:
        return 'package';
      default:
        return 'help-circle';
    }
  }

  /**
   * Get order type color
   */
  getOrderTypeColor(): string {
    switch (this.data.order.orderType) {
      case OrderType.$0:
        return 'primary';
      case OrderType.$1:
        return 'accent';
      case OrderType.$2:
        return 'warn';
      default:
        return '';
    }
  }

  /**
   * Get priority color based on order priority
   */
  getPriorityColor(): string {
    switch (this.data.order.priority) {
      case 0:
        return '';
      case 1:
        return 'accent';
      case 2:
        return 'warn';
      default:
        return '';
    }
  }

  /**
   * Get priority label for translation
   */
  getPriorityLabel(): string {
    switch (this.data.order.priority) {
      case 0:
        return 'KITCHEN.PRIORITY.NORMAL';
      case 1:
        return 'KITCHEN.PRIORITY.MEDIUM';
      case 2:
        return 'KITCHEN.PRIORITY.HIGH';
      default:
        return 'KITCHEN.PRIORITY.NORMAL';
    }
  }
}