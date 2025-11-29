/**
 * Shared utilities for order status handling
 * Uses unified configuration as single source of truth
 */

import { OrderStatus } from '../../api-client/models';
import { OrderStatusConfig, OrderStatusInfo } from '../config/order-status.config';

export class OrderStatusUtils {
  
  /**
   * Get Material Design color for order status
   */
  static getStatusColor(status: OrderStatus | string | null | undefined): string {
    const statusInfo = this.getStatusInfoSafe(status);
    return statusInfo?.color || '';
  }

  /**
   * Get Material Design icon for order status
   */
  static getStatusIcon(status: OrderStatus | string | null | undefined): string {
    const statusInfo = this.getStatusInfoSafe(status);
    return statusInfo?.icon || 'help';
  }

  /**
   * Get human-readable status label translation key
   */
  static getStatusLabel(status: OrderStatus | string | null | undefined): string {
    const statusInfo = this.getStatusInfoSafe(status);
    return statusInfo?.labelKey || 'KITCHEN.STATUS.UNKNOWN';
  }

  /**
   * Get priority color for order priority
   */
  static getPriorityColor(priority: string | null | undefined): string {
    switch (priority?.toLowerCase()) {
      case 'high':
      case 'urgent':
        return 'warn';
      case 'medium':
        return 'accent';
      case 'low':
      case 'normal':
        return '';
      default:
        return '';
    }
  }

  /**
   * Get priority icon for order priority
   */
  static getPriorityIcon(priority: string | null | undefined): string {
    switch (priority?.toLowerCase()) {
      case 'high':
      case 'urgent':
        return 'priority_high';
      case 'medium':
        return 'flag';
      case 'low':
        return 'low_priority';
      case 'normal':
      default:
        return '';
    }
  }

  /**
   * Get order type label for translation key
   */
  static getOrderTypeLabel(orderType: string | null | undefined): string {
    switch (orderType?.toLowerCase()) {
      case 'roomservice':
        return 'KITCHEN.ORDER_TYPE.ROOM_SERVICE';
      case 'dinein':
        return 'KITCHEN.ORDER_TYPE.DINE_IN';
      case 'takeout':
        return 'KITCHEN.ORDER_TYPE.TAKEOUT';
      default:
        return 'KITCHEN.ORDER_TYPE.UNKNOWN';
    }
  }

  /**
   * Calculate order age in minutes
   */
  static getOrderAge(orderTime: Date | string | null | undefined): number {
    if (!orderTime) return 0;
    const orderDate = new Date(orderTime);
    const now = new Date();
    return Math.floor((now.getTime() - orderDate.getTime()) / (1000 * 60));
  }

  /**
   * Format order age for display
   */
  static formatOrderAge(orderTime: Date | string | null | undefined): string {
    if (!orderTime) return '';
    
    const ageMinutes = this.getOrderAge(orderTime);
    
    if (ageMinutes < 1) return 'Just now';
    if (ageMinutes < 60) return `${ageMinutes}m ago`;
    
    const ageHours = Math.floor(ageMinutes / 60);
    if (ageHours < 24) return `${ageHours}h ${ageMinutes % 60}m ago`;
    
    return new Date(orderTime).toLocaleDateString();
  }

  /**
   * Format estimated completion time
   */
  static formatEstimatedTime(estimatedTime: Date | string | null | undefined): string {
    if (!estimatedTime) return '';
    
    const estimatedDate = new Date(estimatedTime);
    const now = new Date();
    const diffMinutes = Math.floor((estimatedDate.getTime() - now.getTime()) / (1000 * 60));
    
    if (diffMinutes <= 0) return 'Overdue';
    if (diffMinutes < 60) return `${diffMinutes} min`;
    
    const diffHours = Math.floor(diffMinutes / 60);
    return `${diffHours}h ${diffMinutes % 60}m`;
  }

  /**
   * Check if order is overdue (older than specified minutes)
   */
  static isOrderOverdue(orderTime: Date | string | null | undefined, thresholdMinutes: number = 30): boolean {
    return this.getOrderAge(orderTime) > thresholdMinutes;
  }

  /**
   * Get next possible status for order workflow
   */
  static getNextStatus(currentStatus: OrderStatus | string | null | undefined, workflow?: 'kitchen' | 'delivery'): OrderStatus | null {
    const status = this.parseStatus(currentStatus);
    if (!status) return null;
    return OrderStatusConfig.getNextStatus(status, workflow);
  }

  /**
   * Get available status transitions for current status
   */
  static getAvailableStatusTransitions(currentStatus: OrderStatus | string | null | undefined, workflow?: 'kitchen' | 'delivery'): OrderStatus[] {
    const status = this.parseStatus(currentStatus);
    if (!status) return [];
    const transitions = OrderStatusConfig.getAvailableTransitions(status, workflow);
    return transitions.flatMap(t => t.to);
  }

  /**
   * Calculate total estimated preparation time from order items
   */
  static calculateTotalPrepTime(items: Array<{ estimatedPrepMinutes?: number }> | null | undefined): number {
    if (!items || items.length === 0) return 0;
    return items.reduce((total, item) => total + (item.estimatedPrepMinutes || 0), 0);
  }

  /**
   * Get action button text for next status
   */
  static getActionText(currentStatus: OrderStatus | string | null | undefined, workflow?: 'kitchen' | 'delivery'): string {
    const status = this.parseStatus(currentStatus);
    if (!status) return 'KITCHEN.ACTIONS.UPDATE_STATUS';
    const transitions = OrderStatusConfig.getAvailableTransitions(status, workflow);
    return transitions.length > 0 ? transitions[0].actionKey : 'KITCHEN.ACTIONS.UPDATE_STATUS';
  }

  /**
   * Get action button icon for next status
   */
  static getActionIcon(currentStatus: OrderStatus | string | null | undefined, workflow?: 'kitchen' | 'delivery'): string {
    const status = this.parseStatus(currentStatus);
    if (!status) return 'update';
    const transitions = OrderStatusConfig.getAvailableTransitions(status, workflow);
    return transitions.length > 0 ? transitions[0].iconName : 'update';
  }

  /**
   * Check if status allows updates
   */
  static canUpdateStatus(currentStatus: OrderStatus | string | null | undefined): boolean {
    const statusInfo = this.getStatusInfoSafe(currentStatus);
    return statusInfo?.canUpdate || false;
  }

  /**
   * Check if status belongs to a specific workflow
   */
  static isStatusInWorkflow(status: OrderStatus | string | null | undefined, workflow: 'kitchen' | 'delivery'): boolean {
    const orderStatus = this.parseStatus(status);
    return orderStatus ? OrderStatusConfig.isStatusInWorkflow(orderStatus, workflow) : false;
  }

  /**
   * Get all statuses for a specific workflow with labels
   */
  static getStatusOptionsForWorkflow(workflow: 'kitchen' | 'delivery'): Array<{ value: OrderStatus | null; label: string }> {
    const statuses = OrderStatusConfig.getStatusesForWorkflow(workflow);
    return [
      { value: null, label: 'KITCHEN.FILTERS.ALL_ORDERS' },
      ...statuses.map(status => ({
        value: status,
        label: this.getStatusLabel(status)
      }))
    ];
  }

  /**
   * Check if status is final (cannot be updated further)
   */
  static isFinalStatus(status: OrderStatus | string | null | undefined): boolean {
    const orderStatus = this.parseStatus(status);
    return orderStatus ? OrderStatusConfig.isFinalStatus(orderStatus) : false;
  }

  // Helper methods
  
  /**
   * Parse status from various input types
   */
  private static parseStatus(status: OrderStatus | string | null | undefined): OrderStatus | null {
    if (status === null || status === undefined) return null;
    
    if (typeof status === 'number') {
      return status as OrderStatus;
    }
    
    if (typeof status === 'string') {
      const numStatus = parseInt(status, 10);
      if (!isNaN(numStatus) && numStatus >= 1 && numStatus <= 9) {
        return numStatus as OrderStatus;
      }
      return null; // Invalid string
    }
    
    return status as OrderStatus;
  }
  
  /**
   * Safely get status info with fallback
   */
  private static getStatusInfoSafe(status: OrderStatus | string | null | undefined): OrderStatusInfo | null {
    const orderStatus = this.parseStatus(status);
    return orderStatus ? OrderStatusConfig.getStatusInfo(orderStatus) : null;
  }
}
