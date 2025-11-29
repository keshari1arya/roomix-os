import { createReducer, on } from '@ngrx/store';
import { GuestExperienceState, initialGuestExperienceState } from './guest-experience.state';
import * as GuestExperienceActions from './guest-experience.actions';
import { MenuResponse } from 'src/app/api-client/models';

export const guestExperienceReducer = createReducer(
  initialGuestExperienceState,

  // PIN Validation Actions
  on(GuestExperienceActions.validatePIN, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.validatePINSuccess, (state, { session, requiresPinReset }) => ({
    ...state,
    session,
    isSessionValid: true,
    sessionExpiresAt: session.expiresAt,
    isQRCodeValid: true,
    isLoading: false,
    error: null,
    lastPinValidation: {
      isValid: true,
      session: session,
      requiresPinReset: requiresPinReset || false
    } as any
  })),

  on(GuestExperienceActions.validatePINFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error,
    isSessionValid: false,
    isQRCodeValid: false
  })),

  // Hotel and Room Information Actions
  on(GuestExperienceActions.getHotelAndRoom, (state) => ({
    ...state,
    isLoadingHotelAndRoom: true,
    error: null
  })),

  on(GuestExperienceActions.getHotelAndRoomSuccess, (state, { hotelAndRoom }) => ({
    ...state,
    hotelAndRoom,
    isLoadingHotelAndRoom: false,
    error: null
  })),

  on(GuestExperienceActions.getHotelAndRoomFailure, (state, { error }) => ({
    ...state,
    isLoadingHotelAndRoom: false,
    error,
    hotelAndRoom: null
  })),

  // Change PIN Actions
  on(GuestExperienceActions.changePIN, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.changePINSuccess, (state, { session }) => ({
    ...state,
    session,
    isSessionValid: true,
    sessionExpiresAt: session.expiresAt,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.changePINFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  // Reset PIN by Guest
  on(GuestExperienceActions.resetPinByGuest, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.resetPinByGuestSuccess, (state, { session }) => ({
    ...state,
    session,
    isSessionValid: true,
    sessionExpiresAt: session.expiresAt,
    isLoading: false,
    error: null,
    lastPinValidation: null // Clear PIN reset requirement
  })),

  on(GuestExperienceActions.resetPinByGuestFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  // Session Management Actions
  on(GuestExperienceActions.validateSession, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.validateSessionSuccess, (state, { session }) => ({
    ...state,
    session,
    isSessionValid: true,
    sessionExpiresAt: session.expiresAt,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.validateSessionFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error,
    isSessionValid: false
  })),

  on(GuestExperienceActions.extendSession, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.extendSessionSuccess, (state, { session }) => ({
    ...state,
    session,
    isSessionValid: true,
    sessionExpiresAt: session.expiresAt,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.extendSessionFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.terminateSession, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.terminateSessionSuccess, (state) => ({
    ...state,
    session: null,
    isSessionValid: false,
    sessionExpiresAt: '',
    qrCodeId: '',
    isQRCodeValid: false,
    serviceRequests: [],
    activeServiceRequests: [],
    completedServiceRequests: [],
    cart: [],
    cartTotal: 0,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.terminateSessionFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.clearSession, (state) => ({
    ...state,
    session: null,
    isSessionValid: false,
    sessionExpiresAt: '',
    qrCodeId: '',
    isQRCodeValid: false,
    serviceRequests: [],
    activeServiceRequests: [],
    completedServiceRequests: [],
    cart: [],
    cartTotal: 0,
    error: null
  })),

  // Service Request Actions
  on(GuestExperienceActions.loadServiceRequests, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadServiceRequestsSuccess, (state, { serviceRequests }) => {
    const activeRequests = serviceRequests.filter(req => req.isActive);
    const completedRequests = serviceRequests.filter(req => !req.isActive);

    return {
      ...state,
      serviceRequests,
      activeServiceRequests: activeRequests,
      completedServiceRequests: completedRequests,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.loadServiceRequestsFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.createServiceRequest, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.createServiceRequestSuccess, (state, { serviceRequest }) => {
    const updatedServiceRequests = [...state.serviceRequests, serviceRequest];
    const activeRequests = updatedServiceRequests.filter(req => req.isActive);
    const completedRequests = updatedServiceRequests.filter(req => !req.isActive);

    return {
      ...state,
      serviceRequests: updatedServiceRequests,
      activeServiceRequests: activeRequests,
      completedServiceRequests: completedRequests,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.createServiceRequestFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.updateServiceRequest, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.updateServiceRequestSuccess, (state, { serviceRequest }) => {
    const updatedServiceRequests = state.serviceRequests.map(req =>
      req.id === serviceRequest.id ? serviceRequest : req
    );
    const activeRequests = updatedServiceRequests.filter(req => req.isActive);
    const completedRequests = updatedServiceRequests.filter(req => !req.isActive);

    return {
      ...state,
      serviceRequests: updatedServiceRequests,
      activeServiceRequests: activeRequests,
      completedServiceRequests: completedRequests,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.updateServiceRequestFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.submitServiceRequestFeedback, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.submitServiceRequestFeedbackSuccess, (state, { serviceRequest }) => {
    const updatedServiceRequests = state.serviceRequests.map(req =>
      req.id === serviceRequest.id ? serviceRequest : req
    );
    const activeRequests = updatedServiceRequests.filter(req => req.isActive);
    const completedRequests = updatedServiceRequests.filter(req => !req.isActive);

    return {
      ...state,
      serviceRequests: updatedServiceRequests,
      activeServiceRequests: activeRequests,
      completedServiceRequests: completedRequests,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.submitServiceRequestFeedbackFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  // Restaurant Actions
  on(GuestExperienceActions.loadRestaurants, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadRestaurantsSuccess, (state, { restaurants }) => ({
    ...state,
    restaurants,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadRestaurantsFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.selectRestaurant, (state, { restaurantId }) => ({
    ...state,
    selectedRestaurantId: restaurantId,
    menus: [], // Clear menus when restaurant changes
    categories: [], // Clear categories when restaurant changes
    menuItems: [], // Clear menu items when restaurant changes
    selectedMenu: null // Clear selected menu when restaurant changes
  })),

  // Restaurant Menu Actions
  on(GuestExperienceActions.loadMenus, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadMenusSuccess, (state, { menus }) => ({
    ...state,
    menus,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadMenusFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.loadCategories, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadCategoriesSuccess, (state, { categories }) => ({
    ...state,
    categories,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadCategoriesFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.loadMenuItems, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadMenuItemsSuccess, (state, { menuItems }) => ({
    ...state,
    menuItems,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadMenuItemsFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.selectMenu, (state, { menu }) => ({
    ...state,
    selectedMenu: menu
  })),

  // Room Service Actions (Legacy)
  on(GuestExperienceActions.loadRoomServiceMenu, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadRoomServiceMenuSuccess, (state, { menu }) => ({
    ...state,
    roomServiceMenu: menu,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadRoomServiceMenuFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.addToCart, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.removeFromCart, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.clearCart, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.updateCartItem, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  // Cart Persistence Actions
  on(GuestExperienceActions.loadCart, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadCartSuccess, (state, { cart, specialInstructions, menuId }) => {
    const cartTotal = cart.reduce((total, cartItem) =>
      total + ((cartItem.price || 0) * (cartItem.quantity || 0)), 0
    );

    return {
      ...state,
      cart,
      cartTotal,
      specialInstructions: specialInstructions || state.specialInstructions,
      selectedMenu: menuId ? { id: menuId } as MenuResponse : state.selectedMenu,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.loadCartFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.addToCartSuccess, (state, { cart, specialInstructions }) => {
    const cartTotal = cart.reduce((total, cartItem) =>
      total + ((cartItem.price || 0) * (cartItem.quantity || 0)), 0
    );

    return {
      ...state,
      cart,
      cartTotal,
      specialInstructions: specialInstructions || state.specialInstructions,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.addToCartFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.updateCartItemSuccess, (state, { cart, specialInstructions }) => {
    const cartTotal = cart.reduce((total, cartItem) =>
      total + ((cartItem.price || 0) * (cartItem.quantity || 0)), 0
    );

    return {
      ...state,
      cart,
      cartTotal,
      specialInstructions: specialInstructions || state.specialInstructions,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.updateCartItemFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.removeFromCartSuccess, (state, { cart, specialInstructions }) => {
    const cartTotal = cart.reduce((total, cartItem) =>
      total + ((cartItem.price || 0) * (cartItem.quantity || 0)), 0
    );

    return {
      ...state,
      cart,
      cartTotal,
      specialInstructions: specialInstructions || state.specialInstructions,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.removeFromCartFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.clearCartSuccess, (state, { cart, specialInstructions }) => {
    const cartTotal = cart.reduce((total, cartItem) =>
      total + ((cartItem.price || 0) * (cartItem.quantity || 0)), 0
    );

    return {
      ...state,
      cart,
      cartTotal,
      specialInstructions: specialInstructions || state.specialInstructions,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.clearCartFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  on(GuestExperienceActions.updateSpecialInstructionsSuccess, (state, { specialInstructions }) => ({
    ...state,
    specialInstructions,
    error: null
  })),

  on(GuestExperienceActions.updateSpecialInstructionsFailure, (state, { error }) => ({
    ...state,
    error
  })),


  on(GuestExperienceActions.setCartMenuSuccess, (state, { menuId }) => ({
    ...state,
    selectedMenu: menuId ? { id: menuId } as MenuResponse : null,
    error: null
  })),

  on(GuestExperienceActions.setCartMenuFailure, (state, { error }) => ({
    ...state,
    error
  })),

  on(GuestExperienceActions.increaseCartItemQuantitySuccess, (state, { cart }) => ({
    ...state,
    cart,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.decreaseCartItemQuantitySuccess, (state, { cart }) => ({
    ...state,
    cart,
    isLoading: false,
    error: null
  })),

  on(GuestExperienceActions.placeOrder, (state) => ({
    ...state,
    isPlacingOrder: true,
    error: null
  })),

  on(GuestExperienceActions.placeOrderSuccess, (state, { order }) => ({
    ...state,
    cart: [],
    cartTotal: 0,
    currentOrder: order,
    isPlacingOrder: false,
    error: null
  })),

  on(GuestExperienceActions.placeOrderFailure, (state, { error }) => ({
    ...state,
    isPlacingOrder: false,
    error
  })),

  // Cart Item Quantity Actions
  on(GuestExperienceActions.updateCartItemQuantity, (state) => ({
    ...state,
    isLoading: true,
    error: null
  })),

  on(GuestExperienceActions.updateCartItemQuantitySuccess, (state, { cart }) => {
    const cartItems = cart?.items || state.cart;
    const cartTotal = cartItems.reduce((total, cartItem) =>
      total + ((cartItem.price || 0) * (cartItem.quantity || 0)), 0
    );

    return {
      ...state,
      cart: cartItems,
      cartTotal,
      isLoading: false,
      error: null
    };
  }),

  on(GuestExperienceActions.updateCartItemQuantityFailure, (state, { error }) => ({
    ...state,
    isLoading: false,
    error
  })),

  // Order History Actions
  on(GuestExperienceActions.loadOrderHistory, (state) => ({
    ...state,
    ordersLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadOrderHistorySuccess, (state, { orders }) => ({
    ...state,
    orderHistory: orders,
    ordersLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadOrderHistoryFailure, (state, { error }) => ({
    ...state,
    ordersLoading: false,
    error
  })),

  // Order Details Actions
  on(GuestExperienceActions.loadOrderDetails, (state) => ({
    ...state,
    orderDetailsLoading: true,
    error: null
  })),

  on(GuestExperienceActions.loadOrderDetailsSuccess, (state, { order }) => ({
    ...state,
    orderDetails: order,
    orderDetailsLoading: false,
    error: null
  })),

  on(GuestExperienceActions.loadOrderDetailsFailure, (state, { error }) => ({
    ...state,
    orderDetailsLoading: false,
    error
  })),

  on(GuestExperienceActions.clearOrderDetails, (state) => ({
    ...state,
    orderDetails: null,
    orderDetailsLoading: false,
    error: null
  })),

  // UI Actions
  on(GuestExperienceActions.setLoading, (state, { isLoading }) => ({
    ...state,
    isLoading
  })),

  on(GuestExperienceActions.setError, (state, { error }) => ({
    ...state,
    error
  })),

  on(GuestExperienceActions.clearError, (state) => ({
    ...state,
    error: null
  })),

  // Housekeeping Actions
  on(GuestExperienceActions.loadMyHousekeepingRequests, (state) => ({
    ...state,
    housekeepingLoading: true,
    housekeepingError: null
  })),

  on(GuestExperienceActions.loadMyHousekeepingRequestsSuccess, (state, { requests }) => ({
    ...state,
    housekeepingRequests: requests,
    housekeepingLoading: false,
    housekeepingError: null
  })),

  on(GuestExperienceActions.loadMyHousekeepingRequestsFailure, (state, { error }) => ({
    ...state,
    housekeepingLoading: false,
    housekeepingError: error
  })),

  on(GuestExperienceActions.createHousekeepingRequest, (state) => ({
    ...state,
    housekeepingLoading: true,
    housekeepingError: null
  })),

  on(GuestExperienceActions.createHousekeepingRequestSuccess, (state, { request }) => ({
    ...state,
    housekeepingRequests: [...state.housekeepingRequests, request],
    housekeepingLoading: false,
    housekeepingError: null
  })),

  on(GuestExperienceActions.createHousekeepingRequestFailure, (state, { error }) => ({
    ...state,
    housekeepingLoading: false,
    housekeepingError: error
  })),

  on(GuestExperienceActions.cancelHousekeepingRequest, (state) => ({
    ...state,
    housekeepingLoading: true,
    housekeepingError: null
  })),

  on(GuestExperienceActions.cancelHousekeepingRequestSuccess, (state, { requestId }) => ({
    ...state,
    housekeepingRequests: state.housekeepingRequests.map(req =>
      req.id === requestId ? { ...req, status: 4 } : req // Set status to Canceled
    ),
    housekeepingLoading: false,
    housekeepingError: null
  })),

  on(GuestExperienceActions.cancelHousekeepingRequestFailure, (state, { error }) => ({
    ...state,
    housekeepingLoading: false,
    housekeepingError: error
  })),

  on(GuestExperienceActions.submitHousekeepingFeedback, (state) => ({
    ...state,
    housekeepingLoading: true,
    housekeepingError: null
  })),

  on(GuestExperienceActions.submitHousekeepingFeedbackSuccess, (state, { requestId }) => ({
    ...state,
    housekeepingLoading: false,
    housekeepingError: null
  })),

  on(GuestExperienceActions.submitHousekeepingFeedbackFailure, (state, { error }) => ({
    ...state,
    housekeepingLoading: false,
    housekeepingError: error
  })),

  // Maintenance Actions
  on(GuestExperienceActions.loadMyMaintenanceRequests, (state) => ({
    ...state,
    maintenanceLoading: true,
    maintenanceError: null
  })),
  on(GuestExperienceActions.loadMyMaintenanceRequestsSuccess, (state, { requests }) => ({
    ...state,
    maintenanceRequests: requests,
    maintenanceLoading: false,
    maintenanceError: null
  })),
  on(GuestExperienceActions.loadMyMaintenanceRequestsFailure, (state, { error }) => ({
    ...state,
    maintenanceLoading: false,
    maintenanceError: error
  })),
  on(GuestExperienceActions.createMaintenanceRequest, (state) => ({
    ...state,
    maintenanceLoading: true,
    maintenanceError: null
  })),
  on(GuestExperienceActions.createMaintenanceRequestSuccess, (state, { request }) => ({
    ...state,
    maintenanceRequests: [...state.maintenanceRequests, request],
    maintenanceLoading: false,
    maintenanceError: null
  })),
  on(GuestExperienceActions.createMaintenanceRequestFailure, (state, { error }) => ({
    ...state,
    maintenanceLoading: false,
    maintenanceError: error
  })),
  on(GuestExperienceActions.cancelMaintenanceRequest, (state) => ({
    ...state,
    maintenanceLoading: true,
    maintenanceError: null
  })),
  on(GuestExperienceActions.cancelMaintenanceRequestSuccess, (state, { requestId }) => ({
    ...state,
    maintenanceRequests: state.maintenanceRequests.map(req =>
      req.id === requestId ? { ...req, status: 5 } : req), // Set status to Cancelled
    maintenanceLoading: false,
    maintenanceError: null
  })),
  on(GuestExperienceActions.cancelMaintenanceRequestFailure, (state, { error }) => ({
    ...state,
    maintenanceLoading: false,
    maintenanceError: error
  })),
  on(GuestExperienceActions.submitMaintenanceFeedback, (state) => ({
    ...state,
    maintenanceLoading: true,
    maintenanceError: null
  })),
  on(GuestExperienceActions.submitMaintenanceFeedbackSuccess, (state, { requestId }) => ({
    ...state,
    maintenanceLoading: false,
    maintenanceError: null
  })),
  on(GuestExperienceActions.submitMaintenanceFeedbackFailure, (state, { error }) => ({
    ...state,
    maintenanceLoading: false,
    maintenanceError: error
  })),

  // Token Refresh with PIN Actions
  on(GuestExperienceActions.requestTokenRefreshWithPin, (state) => ({
    ...state,
    showTokenRefreshDialog: true,
    tokenRefreshError: null
  })),

  on(GuestExperienceActions.refreshTokenWithPin, (state) => ({
    ...state,
    isRefreshingToken: true,
    tokenRefreshError: null
  })),

  on(GuestExperienceActions.refreshTokenWithPinSuccess, (state, { session }) => ({
    ...state,
    session,
    isSessionValid: true,
    sessionExpiresAt: session.expiresAt,
    isRefreshingToken: false,
    showTokenRefreshDialog: false,
    tokenRefreshError: null
  })),

  on(GuestExperienceActions.refreshTokenWithPinFailure, (state, { error }) => ({
    ...state,
    isRefreshingToken: false,
    tokenRefreshError: error
  })),

  on(GuestExperienceActions.dismissTokenRefreshDialog, (state) => ({
    ...state,
    showTokenRefreshDialog: false,
    tokenRefreshError: null
  }))
);


