import { Injectable, inject } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { BehaviorSubject, Observable, combineLatest } from 'rxjs';
import { take } from 'rxjs/operators';
import { AudioService } from './audio.service';
import { NewOrderDetectionService } from './new-order-detection.service';
import { 
  OrderAcknowledgmentDialogComponent, 
  OrderAcknowledgmentData 
} from '../../features/kitchen-dashboard/components/order-acknowledgment-dialog/order-acknowledgment-dialog.component';
import * as KitchenActions from '../../features/kitchen-dashboard/store/kitchen.actions';
import { selectCurrentHotelId } from '../../store/app.selectors';
import { selectSelectedRestaurantId } from '../../features/kitchen-dashboard/store/kitchen.selectors';

interface QueuedOrder {
  order: any;
  timestamp: Date;
  attempts: number;
}

@Injectable({
  providedIn: 'root'
})
export class OrderAlertQueueService {
  private orderQueue: QueuedOrder[] = [];
  private currentDialogRef: MatDialogRef<OrderAcknowledgmentDialogComponent> | null = null;
  private isProcessingQueue = false;

  // Queue state observables
  private queueLengthSubject = new BehaviorSubject<number>(0);
  private isShowingDialogSubject = new BehaviorSubject<boolean>(false);

  public queueLength$: Observable<number> = this.queueLengthSubject.asObservable();
  public isShowingDialog$: Observable<boolean> = this.isShowingDialogSubject.asObservable();

  private store = inject(Store);

  constructor(
    private dialog: MatDialog,
    private audioService: AudioService,
    private newOrderDetectionService: NewOrderDetectionService
  ) {}

  /**
   * Add new orders to the queue
   */
  addOrdersToQueue(orders: any[]): void {
    if (!orders || orders.length === 0) return;

    const currentTime = new Date();
    
    // Add orders to queue with metadata
    orders.forEach(order => {
      // Check if order is already in queue
      const existsInQueue = this.orderQueue.some(queuedOrder => 
        queuedOrder.order.id === order.id
      );

      // Check if order is muted - don't add muted orders to queue
      const isMuted = this.newOrderDetectionService.isOrderMuted(order.id);
      
      if (!existsInQueue && !isMuted) {
        this.orderQueue.push({
          order,
          timestamp: currentTime,
          attempts: 0
        });
        
        console.log(`📥 Added order #${order.id?.substring(0, 8)} to acknowledgment queue`);
      }
    });

    this.updateQueueLength();
    this.processQueue();
  }

  /**
   * Process the queue - show one dialog at a time
   */
  private processQueue(): void {
    // Don't process if already processing or dialog is open
    if (this.isProcessingQueue || this.currentDialogRef) {
      return;
    }

    // Check if there are orders in queue
    if (this.orderQueue.length === 0) {
      this.stopBuzzerIfQueueEmpty();
      return;
    }

    this.isProcessingQueue = true;

    // Get next order from queue (FIFO - First In, First Out)
    const nextQueuedOrder = this.orderQueue[0];
    
    if (nextQueuedOrder) {
      // Use setTimeout with 0 delay to ensure dialog opens after current execution cycle
      // This ensures the dialog shows immediately when orders are added
      setTimeout(() => {
        this.showOrderAcknowledgmentDialog(nextQueuedOrder);
      }, 0);
    }
  }

  /**
   * Show acknowledgment dialog for a specific order
   */
  private showOrderAcknowledgmentDialog(queuedOrder: QueuedOrder): void {
    // Start buzzer if not already buzzing
    if (!this.audioService.isBuzzing) {
      this.audioService.startNewOrderAlert();
    }

    // Increment attempt counter
    queuedOrder.attempts++;

    // Create dialog data
    const dialogData: OrderAcknowledgmentData = {
      order: queuedOrder.order
    };

    // Open dialog with custom config
    this.currentDialogRef = this.dialog.open(OrderAcknowledgmentDialogComponent, {
      width: '600px',
      maxWidth: '90vw',
      maxHeight: '90vh',
      data: dialogData,
      disableClose: true, // Prevent closing without acknowledgment
      hasBackdrop: true,
      backdropClass: 'order-alert-backdrop'
    });

    this.isShowingDialogSubject.next(true);
    
    console.log(`🔔 Showing acknowledgment dialog for order #${queuedOrder.order.id?.substring(0, 8)} (Attempt: ${queuedOrder.attempts})`);

    // Handle dialog result
    this.currentDialogRef.afterClosed().subscribe(result => {
      this.onDialogClosed(queuedOrder, result);
    });
  }

  /**
   * Handle dialog close result
   */
  private onDialogClosed(queuedOrder: QueuedOrder, result: any): void {
    this.currentDialogRef = null;
    this.isProcessingQueue = false;
    this.isShowingDialogSubject.next(false);

    if (result && result.action) {
      if (result.action === 'mute') {
        // Order was muted - handle differently
        this.onOrderMuted(queuedOrder.order);
        
        // Remove from queue (will be re-added when unmuted)
        this.removeOrderFromQueue(queuedOrder.order.id);
        
        console.log(`🔇 Order #${queuedOrder.order.id?.substring(0, 8)} muted for 1 minute and removed from queue`);
      } else if (result.acknowledged) {
        // Order was acknowledged with accept/reject action
        this.onOrderActionTaken(queuedOrder.order, result);
        
        // Remove from queue permanently
        this.removeOrderFromQueue(queuedOrder.order.id);
        
        console.log(`✅ Order #${queuedOrder.order.id?.substring(0, 8)} ${result.action} and removed from queue`);
      }
    } else {
      // Dialog was closed without acknowledgment (shouldn't happen with disableClose)
      console.warn(`⚠️ Order #${queuedOrder.order.id?.substring(0, 8)} dialog closed without acknowledgment`);
      
      // Keep in queue for retry (optional: add max retry logic)
      if (queuedOrder.attempts >= 3) {
        console.warn(`❌ Max attempts reached for order #${queuedOrder.order.id?.substring(0, 8)}, removing from queue`);
        this.removeOrderFromQueue(queuedOrder.order.id);
      }
    }

    // Process next order in queue after a brief delay
    setTimeout(() => {
      this.processQueue();
    }, 500);
  }

  /**
   * Handle order muted (temporarily silenced)
   */
  private onOrderMuted(order: any): void {
    // Mark as muted in detection service (will auto-unmute after 1 minute)
    this.newOrderDetectionService.markOrderAsMuted(order.id);

    // Remove order from queue if it exists (in case it's queued multiple times)
    this.removeOrderFromQueue(order.id);

    // Stop buzzer if no more orders in queue
    if (this.orderQueue.length === 0) {
      this.audioService.stopNewOrderAlert();
      console.log('🔇 Stopped buzzer - no more orders in queue');
    }
  }

  /**
   * Handle order action taken (accept or reject)
   */
  private onOrderActionTaken(order: any, result: any): void {
    // Mark as acknowledged in detection service
    this.newOrderDetectionService.markOrderAsAcknowledged(order.id);

    // Emit action event for dashboard to handle status update
    this.emitOrderActionTaken(order, result.action, result.newStatus);

    // Stop buzzer if no more orders in queue
    if (this.orderQueue.length <= 1) { // <= 1 because current order will be removed
      this.audioService.stopNewOrderAlert();
      console.log('🔇 Stopped buzzer - no more orders in queue');
    }
  }

  /**
   * Remove order from queue
   */
  private removeOrderFromQueue(orderId: string): void {
    this.orderQueue = this.orderQueue.filter(queuedOrder => 
      queuedOrder.order.id !== orderId
    );
    this.updateQueueLength();
  }

  /**
   * Stop buzzer if queue is empty
   */
  private stopBuzzerIfQueueEmpty(): void {
    if (this.orderQueue.length === 0 && this.audioService.isBuzzing) {
      this.audioService.stopNewOrderAlert();
      console.log('🔇 Stopped buzzer - queue is empty');
    }
  }

  /**
   * Update queue length subject
   */
  private updateQueueLength(): void {
    this.queueLengthSubject.next(this.orderQueue.length);
  }

  /**
   * Emit order action taken event and dispatch status update action
   */
  private emitOrderActionTaken(order: any, action: string, newStatus: any): void {    
    // Get current hotel and restaurant from store
    combineLatest([
      this.store.select(selectCurrentHotelId),
      this.store.select(selectSelectedRestaurantId)
    ]).pipe(
      take(1)
    ).subscribe(([hotelId, restaurantId]) => {
      if (hotelId && restaurantId && order.id && newStatus) {
        // Dispatch status update action
        this.store.dispatch(KitchenActions.updateOrderStatus({
          hotelId: hotelId,
          restaurantId: restaurantId,
          orderId: order.id,
          status: newStatus,
          reason: action === 'accept' 
            ? 'Order acknowledged by kitchen staff' 
            : action === 'reject' 
            ? 'Order rejected by kitchen staff' 
            : 'Order status updated'
        }));
        
      }  
    });
  }

  /**
   * Get current queue status
   */
  getQueueStatus(): {
    queueLength: number;
    isProcessing: boolean;
    isShowingDialog: boolean;
    isBuzzing: boolean;
    nextOrderId?: string;
  } {
    return {
      queueLength: this.orderQueue.length,
      isProcessing: this.isProcessingQueue,
      isShowingDialog: !!this.currentDialogRef,
      isBuzzing: this.audioService.isBuzzing,
      nextOrderId: this.orderQueue[0]?.order.id
    };
  }

  /**
   * Force stop all alerts (emergency stop)
   */
  stopAllAlerts(): void {
    // Stop buzzer
    this.audioService.stopNewOrderAlert();
    
    // Close current dialog if open
    if (this.currentDialogRef) {
      this.currentDialogRef.close();
    }
    
    // Clear queue
    this.orderQueue = [];
    this.updateQueueLength();
    
    this.isProcessingQueue = false;
    this.isShowingDialogSubject.next(false);
    
    console.log('🛑 Emergency stop - all alerts stopped and queue cleared');
  }

  /**
   * Reset queue service (useful for testing)
   */
  reset(): void {
    this.stopAllAlerts();
    console.log('🔄 Order alert queue service reset');
  }

  /**
   * Get debug information
   */
  getDebugInfo(): any {
    return {
      queueLength: this.orderQueue.length,
      queuedOrders: this.orderQueue.map(q => ({
        orderId: q.order.id?.substring(0, 8),
        timestamp: q.timestamp,
        attempts: q.attempts
      })),
      isProcessing: this.isProcessingQueue,
      hasDialog: !!this.currentDialogRef,
      isBuzzing: this.audioService.isBuzzing
    };
  }
}