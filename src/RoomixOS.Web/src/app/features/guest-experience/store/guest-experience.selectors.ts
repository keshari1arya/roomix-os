import { createFeatureSelector, createSelector } from '@ngrx/store';
import { GuestExperienceState } from './guest-experience.state';
import { ServiceRequestStatus, ServiceRequestType } from 'src/app/api-client/models';

export const selectGuestExperienceState = createFeatureSelector<GuestExperienceState>('guestExperience');

// Session Selectors
export const selectSession = createSelector(
  selectGuestExperienceState,
  (state) => state.session
);

export const selectIsSessionValid = createSelector(
  selectGuestExperienceState,
  (state) => state.isSessionValid
);

export const selectSessionExpiresAt = createSelector(
  selectGuestExperienceState,
  (state) => state.sessionExpiresAt
);

export const selectIsSessionExpired = createSelector(
  selectSessionExpiresAt,
  (expiresAt) => {
    if (!expiresAt) return false;
    return new Date(expiresAt) < new Date();
  }
);

export const selectSessionTimeRemaining = createSelector(
  selectSessionExpiresAt,
  (expiresAt) => {
    if (!expiresAt) return 0;
    const now = new Date();
    const expiry = new Date(expiresAt);
    const diff = expiry.getTime() - now.getTime();
    return Math.max(0, Math.floor(diff / 1000 / 60)); // minutes remaining
  }
);

// QR Code Selectors
export const selectQRCodeId = createSelector(
  selectGuestExperienceState,
  (state) => state.qrCodeId
);

export const selectIsQRCodeValid = createSelector(
  selectGuestExperienceState,
  (state) => state.isQRCodeValid
);

// Hotel and Room Selectors
export const selectHotelAndRoom = createSelector(
  selectGuestExperienceState,
  (state) => state.hotelAndRoom
);

export const selectIsLoadingHotelAndRoom = createSelector(
  selectGuestExperienceState,
  (state) => state.isLoadingHotelAndRoom
);

export const selectHotelName = createSelector(
  selectHotelAndRoom,
  (hotelAndRoom) => hotelAndRoom?.hotelName || ''
);

export const selectRoomNumber = createSelector(
  selectHotelAndRoom,
  (hotelAndRoom) => hotelAndRoom?.roomNumber || ''
);

// Service Request Selectors
export const selectServiceRequests = createSelector(
  selectGuestExperienceState,
  (state) => state.serviceRequests
);

export const selectActiveServiceRequests = createSelector(
  selectGuestExperienceState,
  (state) => state.activeServiceRequests
);

export const selectCompletedServiceRequests = createSelector(
  selectGuestExperienceState,
  (state) => state.completedServiceRequests
);

export const selectServiceRequestById = (id: string) => createSelector(
  selectServiceRequests,
  (serviceRequests) => serviceRequests.find(req => req.id === id)
);

export const selectServiceRequestsByStatus = (status: ServiceRequestStatus) => createSelector(
  selectServiceRequests,
  (serviceRequests) => serviceRequests.filter(req => req.status === status)
);

export const selectServiceRequestsByType = (type: ServiceRequestType) => createSelector(
  selectServiceRequests,
  (serviceRequests) => serviceRequests.filter(req => req.type === type)
);

export const selectUrgentServiceRequests = createSelector(
  selectServiceRequests,
  (serviceRequests) => serviceRequests.filter(req => req.isUrgent)
);

export const selectOverdueServiceRequests = createSelector(
  selectServiceRequests,
  (serviceRequests) => serviceRequests.filter(req => req.isOverdue)
);

// Restaurant Selectors
export const selectRestaurants = createSelector(
  selectGuestExperienceState,
  (state) => state.restaurants
);

export const selectActiveRestaurants = createSelector(
  selectRestaurants,
  (restaurants) => restaurants.filter(restaurant => restaurant.isActive)
);

export const selectSelectedRestaurant = createSelector(
  selectGuestExperienceState,
  (state) => state.selectedRestaurantId
);

// Restaurant Menu Selectors
export const selectMenus = createSelector(
  selectGuestExperienceState,
  (state) => state.menus
);

export const selectCategories = createSelector(
  selectGuestExperienceState,
  (state) => state.categories
);

export const selectMenuItems = createSelector(
  selectGuestExperienceState,
  (state) => state.menuItems
);

export const selectSelectedMenu = createSelector(
  selectGuestExperienceState,
  (state) => state.selectedMenu
);

export const selectActiveMenus = createSelector(
  selectMenus,
  (menus) => menus.filter(menu => menu.isActive)
);

export const selectMenuById = (menuId: string) => createSelector(
  selectMenus,
  (menus) => menus.find(menu => menu.id === menuId)
);

export const selectMenuItemsByCategory = (categoryId: string) => createSelector(
  selectMenuItems,
  (menuItems) => menuItems.filter(item => item.menuCategoryId === categoryId)
);

export const selectMenuItemsByMenu = (menuId: string) => createSelector(
  selectMenuItems,
  (menuItems) => menuItems.filter(item => item.menuId === menuId)
);

// Room Service Selectors (Legacy) - Removed as we now use restaurant menu data

export const selectCart = createSelector(
  selectGuestExperienceState,
  (state) => state.cart
);

export const selectCartTotal = createSelector(
  selectGuestExperienceState,
  (state) => state.cartTotal
);

export const selectCartItemCount = createSelector(
  selectCart,
  (cart) => cart.reduce((total, item) => total + (item.quantity || 0), 0)
);

export const selectCartItemById = (itemId: string) => createSelector(
  selectCart,
  (cart) => cart.find(item => item.id === itemId)
);

// Cart Management Selectors
export const selectIsPlacingOrder = createSelector(
  selectGuestExperienceState,
  (state) => state.isPlacingOrder
);

export const selectCurrentOrder = createSelector(
  selectGuestExperienceState,
  (state) => state.currentOrder
);

export const selectOrderHistory = createSelector(
  selectGuestExperienceState,
  (state) => state.orderHistory
);

export const selectOrdersLoading = createSelector(
  selectGuestExperienceState,
  (state) => state.ordersLoading
);

export const selectOrderDetails = createSelector(
  selectGuestExperienceState,
  (state) => state.orderDetails
);

export const selectOrderDetailsLoading = createSelector(
  selectGuestExperienceState,
  (state) => state.orderDetailsLoading
);

// UI Selectors
export const selectIsLoading = createSelector(
  selectGuestExperienceState,
  (state) => state.isLoading
);

export const selectError = createSelector(
  selectGuestExperienceState,
  (state) => state.error
);

export const selectHasError = createSelector(
  selectError,
  (error) => !!error
);

// Combined Selectors
export const selectGuestDashboardData = createSelector(
  selectSession,
  selectActiveServiceRequests,
  selectCompletedServiceRequests,
  selectCartItemCount,
  selectIsSessionExpired,
  (session, activeRequests, completedRequests, cartItemCount, isExpired) => ({
    session,
    activeRequests,
    completedRequests,
    cartItemCount,
    isExpired
  })
);

export const selectRoomServiceData = createSelector(
  selectMenus,
  selectCart,
  selectCartTotal,
  selectCartItemCount,
  selectIsLoading,
  (menus, cart, total, itemCount, isLoading) => ({
    menu: menus, // Using menus instead of the old roomServiceMenu
    cart,
    total,
    itemCount,
    isLoading
  })
);

export const selectServiceRequestsData = createSelector(
  selectServiceRequests,
  selectActiveServiceRequests,
  selectCompletedServiceRequests,
  selectIsLoading,
  (allRequests, activeRequests, completedRequests, isLoading) => ({
    allRequests,
    activeRequests,
    completedRequests,
    isLoading
  })
);

// Housekeeping Selectors
export const selectHousekeepingRequests = createSelector(
  selectGuestExperienceState,
  (state) => state.housekeepingRequests
);

export const selectHousekeepingLoading = createSelector(
  selectGuestExperienceState,
  (state) => state.housekeepingLoading
);

export const selectHousekeepingError = createSelector(
  selectGuestExperienceState,
  (state) => state.housekeepingError
);

export const selectActiveHousekeepingRequests = createSelector(
  selectHousekeepingRequests,
  (requests) => requests.filter(r => r.status === 1 || r.status === 2) // Pending or In Progress
);

export const selectCompletedHousekeepingRequests = createSelector(
  selectHousekeepingRequests,
  (requests) => requests.filter(r => r.status === 3 || r.status === 4) // Completed or Canceled
);

// Maintenance Selectors
export const selectMaintenanceRequests = createSelector(
  selectGuestExperienceState,
  (state) => state.maintenanceRequests
);

export const selectMaintenanceLoading = createSelector(
  selectGuestExperienceState,
  (state) => state.maintenanceLoading
);

export const selectMaintenanceError = createSelector(
  selectGuestExperienceState,
  (state) => state.maintenanceError
);

export const selectActiveMaintenanceRequests = createSelector(
  selectMaintenanceRequests,
  (requests) => requests.filter(r => r.status === 1 || r.status === 2 || r.status === 3) // Pending, Assigned, or InProgress
);

export const selectCompletedMaintenanceRequests = createSelector(
  selectMaintenanceRequests,
  (requests) => requests.filter(r => r.status === 4 || r.status === 5) // Completed or Cancelled
);

// PIN Validation Selectors
export const selectLastPinValidation = createSelector(
  selectGuestExperienceState,
  (state) => state.lastPinValidation
);

// Token Refresh Selectors
export const selectShowTokenRefreshDialog = createSelector(
  selectGuestExperienceState,
  (state) => state.showTokenRefreshDialog
);

export const selectIsRefreshingToken = createSelector(
  selectGuestExperienceState,
  (state) => state.isRefreshingToken
);

export const selectTokenRefreshError = createSelector(
  selectGuestExperienceState,
  (state) => state.tokenRefreshError
);


