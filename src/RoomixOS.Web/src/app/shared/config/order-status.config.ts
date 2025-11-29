/**
 * Single source of truth for OrderStatus enum mappings
 * This configuration defines all display properties, workflows, and business logic for order statuses
 */

import { OrderStatus } from '../../api-client/models';

export interface OrderStatusInfo {
  /** Unique identifier matching the backend enum value */
  value: OrderStatus;
  /** Internal code name for the status */
  name: string;
  /** Display label translation key */
  labelKey: string;
  /** Material Design color theme */
  color: string;
  /** Material Design icon name */
  icon: string;
  /** Status description for tooltips/help */
  description: string;
  /** Whether this status allows updates */
  canUpdate: boolean;
  /** Workflow type this status belongs to */
  workflow: 'kitchen' | 'delivery' | 'both';
  /** Priority for sorting/display order */
  priority: number;
}

export interface StatusTransition {
  from: OrderStatus;
  to: OrderStatus[];
  actionKey: string;
  iconName: string;
  workflow: 'kitchen' | 'delivery' | 'both';
}

/**
 * Complete OrderStatus configuration mapping
 * Maps backend enum values to all frontend display properties
 */
export const ORDER_STATUS_CONFIG: Record<OrderStatus, OrderStatusInfo> = {
  [OrderStatus.$1]: {
    value: OrderStatus.$1,
    name: 'PENDING',
    labelKey: 'KITCHEN.STATUS.PENDING',
    color: 'warn',
    icon: 'schedule',
    description: 'Order is pending acceptance',
    canUpdate: true,
    workflow: 'kitchen',
    priority: 1
  },
  [OrderStatus.$2]: {
    value: OrderStatus.$2,
    name: 'ACCEPTED',
    labelKey: 'KITCHEN.STATUS.ACCEPTED',
    color: 'accent',
    icon: 'check_circle',
    description: 'Order has been accepted and will be prepared',
    canUpdate: true,
    workflow: 'kitchen',
    priority: 2
  },
  [OrderStatus.$3]: {
    value: OrderStatus.$3,
    name: 'PREPARING',
    labelKey: 'KITCHEN.STATUS.PREPARING',
    color: 'primary',
    icon: 'restaurant',
    description: 'Order is being prepared in the kitchen',
    canUpdate: true,
    workflow: 'kitchen',
    priority: 3
  },
  [OrderStatus.$4]: {
    value: OrderStatus.$4,
    name: 'READY',
    labelKey: 'KITCHEN.STATUS.READY',
    color: 'primary',
    icon: 'done_all',
    description: 'Order is ready for pickup/delivery',
    canUpdate: true,
    workflow: 'both',
    priority: 4
  },
  [OrderStatus.$5]: {
    value: OrderStatus.$5,
    name: 'PICKED_UP',
    labelKey: 'DELIVERY.STATUS.PICKED_UP',
    color: 'accent',
    icon: 'local_shipping',
    description: 'Order has been picked up by delivery staff',
    canUpdate: true,
    workflow: 'delivery',
    priority: 5
  },
  [OrderStatus.$6]: {
    value: OrderStatus.$6,
    name: 'OUT_FOR_DELIVERY',
    labelKey: 'DELIVERY.STATUS.OUT_FOR_DELIVERY',
    color: 'primary',
    icon: 'delivery_dining',
    description: 'Order is being delivered to the guest',
    canUpdate: true,
    workflow: 'delivery',
    priority: 6
  },
  [OrderStatus.$7]: {
    value: OrderStatus.$7,
    name: 'DELIVERED',
    labelKey: 'DELIVERY.STATUS.DELIVERED',
    color: 'success',
    icon: 'task_alt',
    description: 'Order has been successfully delivered',
    canUpdate: false,
    workflow: 'delivery',
    priority: 7
  },
  [OrderStatus.$8]: {
    value: OrderStatus.$8,
    name: 'REJECTED',
    labelKey: 'KITCHEN.STATUS.REJECTED',
    color: 'warn',
    icon: 'cancel',
    description: 'Order has been rejected',
    canUpdate: false,
    workflow: 'both',
    priority: 8
  },
  [OrderStatus.$9]: {
    value: OrderStatus.$9,
    name: 'CANCELLED',
    labelKey: 'KITCHEN.STATUS.CANCELLED',
    color: 'warn',
    icon: 'cancel',
    description: 'Order has been cancelled',
    canUpdate: false,
    workflow: 'both',
    priority: 9
  }
};

/**
 * Status transition rules for workflow management
 */
export const STATUS_TRANSITIONS: StatusTransition[] = [
  // Kitchen workflow transitions
  {
    from: OrderStatus.$1,
    to: [OrderStatus.$2, OrderStatus.$8],
    actionKey: 'KITCHEN.ACTIONS.ACCEPT_ORDER',
    iconName: 'thumb_up',
    workflow: 'kitchen'
  },
  {
    from: OrderStatus.$2,
    to: [OrderStatus.$3, OrderStatus.$8],
    actionKey: 'KITCHEN.ACTIONS.START_PREPARING',
    iconName: 'restaurant',
    workflow: 'kitchen'
  },
  {
    from: OrderStatus.$3,
    to: [OrderStatus.$4],
    actionKey: 'KITCHEN.ACTIONS.MARK_READY',
    iconName: 'done',
    workflow: 'kitchen'
  },
  // READY status transitions (available in both workflows)
  {
    from: OrderStatus.$4,
    to: [OrderStatus.$5, OrderStatus.$7], // Can go to picked up or directly to delivered
    actionKey: 'DELIVERY.ACTIONS.MARK_PICKED_UP',
    iconName: 'local_shipping',
    workflow: 'delivery'
  },
  {
    from: OrderStatus.$4,
    to: [OrderStatus.$7], // Kitchen staff can mark directly as delivered
    actionKey: 'KITCHEN.ACTIONS.MARK_DELIVERED',
    iconName: 'task_alt',
    workflow: 'kitchen'
  },
  {
    from: OrderStatus.$5,
    to: [OrderStatus.$6],
    actionKey: 'DELIVERY.ACTIONS.START_DELIVERY',
    iconName: 'delivery_dining',
    workflow: 'delivery'
  },
  {
    from: OrderStatus.$6,
    to: [OrderStatus.$7],
    actionKey: 'DELIVERY.ACTIONS.MARK_DELIVERED',
    iconName: 'task_alt',
    workflow: 'delivery'
  }
];

/**
 * Workflow-specific status groups
 */
export const KITCHEN_STATUSES = [
  OrderStatus.$1, // Pending
  OrderStatus.$2, // Accepted
  OrderStatus.$3, // Preparing
  OrderStatus.$4  // Ready
];

export const DELIVERY_STATUSES = [
  OrderStatus.$4, // Ready
  OrderStatus.$5, // PickedUp
  OrderStatus.$6, // OutForDelivery
  OrderStatus.$7  // Delivered
];

export const FINAL_STATUSES = [
  OrderStatus.$7, // Delivered
  OrderStatus.$8, // Rejected
  OrderStatus.$9  // Cancelled
];

/**
 * Helper functions for status configuration
 */
export class OrderStatusConfig {
  
  /**
   * Get status configuration by enum value
   */
  static getStatusInfo(status: OrderStatus | null | undefined): OrderStatusInfo | null {
    if (status === null || status === undefined) return null;
    return ORDER_STATUS_CONFIG[status] || null;
  }

  /**
   * Get all statuses for a specific workflow
   */
  static getStatusesForWorkflow(workflow: 'kitchen' | 'delivery'): OrderStatus[] {
    return workflow === 'kitchen' ? KITCHEN_STATUSES : DELIVERY_STATUSES;
  }

  /**
   * Get available transitions from current status
   */
  static getAvailableTransitions(currentStatus: OrderStatus, workflow?: 'kitchen' | 'delivery'): StatusTransition[] {
    return STATUS_TRANSITIONS.filter(transition => 
      transition.from === currentStatus && 
      (!workflow || transition.workflow === workflow || transition.workflow === 'both')
    );
  }

  /**
   * Check if a status belongs to a workflow
   */
  static isStatusInWorkflow(status: OrderStatus, workflow: 'kitchen' | 'delivery'): boolean {
    const statusInfo = this.getStatusInfo(status);
    return statusInfo ? (statusInfo.workflow === workflow || statusInfo.workflow === 'both') : false;
  }

  /**
   * Get next status in workflow
   */
  static getNextStatus(currentStatus: OrderStatus, workflow?: 'kitchen' | 'delivery'): OrderStatus | null {
    const transitions = this.getAvailableTransitions(currentStatus, workflow);
    return transitions.length > 0 ? transitions[0].to[0] : null;
  }

  /**
   * Check if status is final (cannot be updated further)
   */
  static isFinalStatus(status: OrderStatus): boolean {
    return FINAL_STATUSES.includes(status);
  }

  /**
   * Get all statuses sorted by priority
   */
  static getAllStatusesSorted(): OrderStatusInfo[] {
    return Object.values(ORDER_STATUS_CONFIG).sort((a, b) => a.priority - b.priority);
  }
}