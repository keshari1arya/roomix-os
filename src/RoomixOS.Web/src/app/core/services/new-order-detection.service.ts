import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { OrderStatus } from '../../api-client/models';

@Injectable({
  providedIn: 'root'
})
export class NewOrderDetectionService {
  private previousOrders: any[] = [];
  private acknowledgedOrderIds = new Set<string>();
  private mutedOrderIds = new Map<string, Date>(); // Store mute time
  private muteTimeouts = new Map<string, any>(); // Store timeout references
  private newOrdersSubject = new BehaviorSubject<any[]>([]);
  private isInitialized = false;
  private readonly MUTE_DURATION_MS = 60 * 1000; // 1 minute

  // Observable for components to subscribe to new orders
  public newOrders$: Observable<any[]> = this.newOrdersSubject.asObservable();

  constructor() {
    // No persistent storage initialization needed
  }

  /**
   * Process current orders and detect new ones
   * @param currentOrders Current list of orders from the API
   * @param forceDetection Force detection even on first run (useful for refresh)
   * @returns Array of new orders that need acknowledgment
   */
  processOrders(currentOrders: any[], forceDetection = false): any[] {
    if (!currentOrders || currentOrders.length === 0) {
      this.previousOrders = [];
      this.isInitialized = true;
      return [];
    }

    let ordersToAlert: any[] = [];

    if (!this.isInitialized || forceDetection) {
      // First run or forced detection - check all pending orders
      ordersToAlert = this.getPendingAcknowledgmentOrders(currentOrders);
      this.isInitialized = true;
      console.log(`🔔 Initial/Force detection found ${ordersToAlert.length} pending orders`);
    } else {
      // Normal detection - find new orders by comparison
      const newOrders = this.findNewOrders(currentOrders);
      ordersToAlert = newOrders.filter(order => 
        !this.acknowledgedOrderIds.has(order.id) && 
        !this.mutedOrderIds.has(order.id) &&
        this.isPendingOrder(order)
      );
      
      if (ordersToAlert.length > 0) {
        console.log(`🔔 Detected ${ordersToAlert.length} new orders:`, 
          ordersToAlert.map(o => `#${o.id?.substring(0, 8)}`));
      }
    }

    // Update previous orders for next comparison
    this.previousOrders = [...currentOrders];

    // Emit new orders for subscribers
    if (ordersToAlert.length > 0) {
      this.newOrdersSubject.next(ordersToAlert);
    }

    return ordersToAlert;
  }

  /**
   * Mark an order as acknowledged to prevent future alerts
   */
  markOrderAsAcknowledged(orderId: string): void {
    this.acknowledgedOrderIds.add(orderId);
    console.log(`✅ Order #${orderId?.substring(0, 8)} marked as acknowledged`);
  }

  /**
   * Mark an order as muted to stop audio alerts but still allow action
   * After 1 minute, the order will become unmuted and alert again
   */
  markOrderAsMuted(orderId: string): void {
    const muteTime = new Date();
    this.mutedOrderIds.set(orderId, muteTime);
    
    // Clear any existing timeout for this order
    const existingTimeout = this.muteTimeouts.get(orderId);
    if (existingTimeout) {
      clearTimeout(existingTimeout);
    }
    
    // Set new timeout to unmute after 1 minute
    const timeoutId = setTimeout(() => {
      this.unmuteOrder(orderId);
    }, this.MUTE_DURATION_MS);
    
    this.muteTimeouts.set(orderId, timeoutId);
    console.log(`🔇 Order #${orderId?.substring(0, 8)} marked as muted for 1 minute`);
  }

  /**
   * Check if an order is currently muted
   */
  isOrderMuted(orderId: string): boolean {
    return this.mutedOrderIds.has(orderId);
  }

  /**
   * Unmute an order (called automatically after timeout or manually)
   */
  private unmuteOrder(orderId: string): void {
    this.mutedOrderIds.delete(orderId);
    
    const timeoutId = this.muteTimeouts.get(orderId);
    if (timeoutId) {
      clearTimeout(timeoutId);
      this.muteTimeouts.delete(orderId);
    }
    
    console.log(`🔔 Order #${orderId?.substring(0, 8)} unmuted - will alert again if still pending`);
    
    // Trigger re-evaluation of this order if it's still pending
    this.checkUnmutedOrder(orderId);
  }

  /**
   * Check if an unmuted order should trigger an alert again
   * Only re-alert if order is still pending (not acknowledged or status changed)
   */
  private checkUnmutedOrder(orderId: string): void {
    // Find the order in previous orders to check if it's still pending
    const order = this.previousOrders.find(o => o.id === orderId);
    if (order && this.isPendingOrder(order) && !this.acknowledgedOrderIds.has(orderId)) {
      // Small delay before re-alerting to ensure mute period has fully elapsed
      setTimeout(() => {
        // Double-check order is still pending and not acknowledged
        const currentOrder = this.previousOrders.find(o => o.id === orderId);
        if (currentOrder && this.isPendingOrder(currentOrder) && !this.acknowledgedOrderIds.has(orderId)) {
          // Re-emit as new order to trigger alert
          this.newOrdersSubject.next([currentOrder]);
          console.log(`🔊 Order #${orderId?.substring(0, 8)} re-alerting after mute timeout`);
        }
      }, 100);
    }
  }

  /**
   * Check if current order list has been processed before
   */
  isFirstRun(): boolean {
    return this.previousOrders.length === 0;
  }

  /**
   * Clear acknowledged orders (useful for testing or reset)
   */
  clearAcknowledgedOrders(): void {
    this.acknowledgedOrderIds.clear();
    
    // Clear all mute timeouts
    this.muteTimeouts.forEach((timeoutId) => clearTimeout(timeoutId));
    this.mutedOrderIds.clear();
    this.muteTimeouts.clear();
    
    console.log('🔄 Cleared acknowledged and muted orders list');
  }

  /**
   * Get count of acknowledged orders
   */
  getAcknowledgedOrdersCount(): number {
    return this.acknowledgedOrderIds.size;
  }

  /**
   * Find new orders by comparing current orders with previous orders
   */
  private findNewOrders(currentOrders: any[]): any[] {
    // If this is the first run, don't treat existing orders as new
    if (this.isFirstRun()) {
      return [];
    }

    const previousOrderIds = new Set(this.previousOrders.map(order => order.id));
    
    // Find orders that exist in current but not in previous
    return currentOrders.filter(order => 
      order.id && !previousOrderIds.has(order.id)
    );
  }

  /**
   * Check if order is in pending status (needs acknowledgment)
   */
  private isPendingOrder(order: any): boolean {
    // Only Pending orders (status 1) need acknowledgment
    // Accepted orders (status 2) and above should not trigger alerts
    return order.status === OrderStatus.$1; // Pending status
  }

  /**
   * Get orders that are currently pending acknowledgment (not muted or acknowledged)
   */
  getPendingAcknowledgmentOrders(currentOrders: any[]): any[] {
    return currentOrders.filter(order => 
      this.isPendingOrder(order) && 
      !this.acknowledgedOrderIds.has(order.id) &&
      !this.mutedOrderIds.has(order.id)
    );
  }

  /**
   * Reset detection state (useful for component resets)
   */
  reset(): void {
    this.previousOrders = [];
    this.acknowledgedOrderIds.clear();
    
    // Clear all mute timeouts
    this.muteTimeouts.forEach((timeoutId) => clearTimeout(timeoutId));
    this.mutedOrderIds.clear();
    this.muteTimeouts.clear();
    
    this.newOrdersSubject.next([]);
    this.isInitialized = false;
    console.log('🔄 New order detection service reset');
  }

  /**
   * Check if an order was acknowledged recently
   */
  isOrderRecentlyAcknowledged(orderId: string): boolean {
    return this.acknowledgedOrderIds.has(orderId);
  }

  /**
   * Debug method to get current state
   */
  getDebugInfo(): {
    previousOrdersCount: number;
    acknowledgedOrdersCount: number;
    acknowledgedOrderIds: string[];
    mutedOrdersCount: number;
    mutedOrderIds: { orderId: string; mutedAt: string; timeRemaining: number }[];
  } {
    const now = new Date();
    const mutedOrdersInfo = Array.from(this.mutedOrderIds.entries()).map(([orderId, muteTime]) => ({
      orderId,
      mutedAt: muteTime.toISOString(),
      timeRemaining: Math.max(0, this.MUTE_DURATION_MS - (now.getTime() - muteTime.getTime()))
    }));
    
    return {
      previousOrdersCount: this.previousOrders.length,
      acknowledgedOrdersCount: this.acknowledgedOrderIds.size,
      acknowledgedOrderIds: Array.from(this.acknowledgedOrderIds),
      mutedOrdersCount: this.mutedOrderIds.size,
      mutedOrderIds: mutedOrdersInfo
    };
  }
}