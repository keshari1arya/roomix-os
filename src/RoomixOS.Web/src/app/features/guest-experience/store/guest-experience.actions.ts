import { createAction, props } from '@ngrx/store';
import { ApiGuestExperienceCartPlaceOrderPost$Params } from 'src/app/api-client/fn/guest-cart/api-guest-experience-cart-place-order-post';
import { GuestLoginSessionResponse, ServiceRequestResponse, ServiceRequestType, ServiceRequestPriority, MenuResponse, MenuCategoryResponse, MenuItemResponse, GuestCartItemResponse, UpdateCartItemRequest, PlaceOrderRequest, OrderPlacedResponse, GuestCartResponse, GuestOrderResponse, HotelAndRoomResponse, HousekeepingRequestResponse, CreateHousekeepingRequestRequest, MaintenanceRequestResponse, CreateMaintenanceRequestRequest, CancelMaintenanceRequestRequest, SubmitMaintenanceFeedbackRequest } from 'src/app/api-client/models';

// PIN Validation Actions
export const validatePIN = createAction(
  '[Guest Experience] Validate PIN',
  props<{
    qrCodeData: string;
    pinCode: string;
  }>()
);

export const validatePINSuccess = createAction(
  '[Guest Experience] Validate PIN Success',
  props<{ session: GuestLoginSessionResponse; requiresPinReset?: boolean }>()
);

export const validatePINFailure = createAction(
  '[Guest Experience] Validate PIN Failure',
  props<{ error: string }>()
);

// Hotel and Room Information Actions
export const getHotelAndRoom = createAction(
  '[Guest Experience] Get Hotel And Room',
  props<{ qrCodeData: string }>()
);

export const getHotelAndRoomSuccess = createAction(
  '[Guest Experience] Get Hotel And Room Success',
  props<{ hotelAndRoom: HotelAndRoomResponse }>()
);

export const getHotelAndRoomFailure = createAction(
  '[Guest Experience] Get Hotel And Room Failure',
  props<{ error: string }>()
);


// Change PIN Actions
export const changePIN = createAction(
  '[Guest Experience] Change PIN',
  props<{
    currentPin: string;
    newPin: string;
  }>()
);

export const changePINSuccess = createAction(
  '[Guest Experience] Change PIN Success',
  props<{ session: GuestLoginSessionResponse }>()
);

export const changePINFailure = createAction(
  '[Guest Experience] Change PIN Failure',
  props<{ error: string }>()
);

// Reset PIN by Guest Actions (for mandatory PIN reset)
export const resetPinByGuest = createAction(
  '[Guest Experience] Reset PIN By Guest',
  props<{
    newPin: string;
  }>()
);

export const resetPinByGuestSuccess = createAction(
  '[Guest Experience] Reset PIN By Guest Success',
  props<{ session: GuestLoginSessionResponse }>()
);

export const resetPinByGuestFailure = createAction(
  '[Guest Experience] Reset PIN By Guest Failure',
  props<{ error: string }>()
);

// Session Management Actions
export const validateSession = createAction(
  '[Guest Experience] Validate Session'
);

export const validateSessionSuccess = createAction(
  '[Guest Experience] Validate Session Success',
  props<{ session: GuestLoginSessionResponse }>()
);

export const validateSessionFailure = createAction(
  '[Guest Experience] Validate Session Failure',
  props<{ error: string }>()
);

export const extendSession = createAction(
  '[Guest Experience] Extend Session',
  props<{ additionalMinutes?: number }>()
);

export const extendSessionSuccess = createAction(
  '[Guest Experience] Extend Session Success',
  props<{ session: GuestLoginSessionResponse }>()
);

export const extendSessionFailure = createAction(
  '[Guest Experience] Extend Session Failure',
  props<{ error: string }>()
);

export const terminateSession = createAction(
  '[Guest Experience] Terminate Session',
  props<{ reason: string }>()
);

export const terminateSessionSuccess = createAction(
  '[Guest Experience] Terminate Session Success'
);

export const terminateSessionFailure = createAction(
  '[Guest Experience] Terminate Session Failure',
  props<{ error: string }>()
);

export const clearSession = createAction(
  '[Guest Experience] Clear Session'
);

// Service Request Actions
export const loadServiceRequests = createAction(
  '[Guest Experience] Load Service Requests',
  props<{ guestId?: string; status?: string }>()
);

export const loadServiceRequestsSuccess = createAction(
  '[Guest Experience] Load Service Requests Success',
  props<{ serviceRequests: ServiceRequestResponse[] }>()
);

export const loadServiceRequestsFailure = createAction(
  '[Guest Experience] Load Service Requests Failure',
  props<{ error: string }>()
);

export const createServiceRequest = createAction(
  '[Guest Experience] Create Service Request',
  props<{
    serviceRequestType: ServiceRequestType;
    title: string;
    description: string;
    priority: ServiceRequestPriority;
    isUrgent: boolean;
    isConfidential: boolean;
    expectedCompletionAt?: string;
    estimatedDurationMinutes?: number;
    requiresFollowUp: boolean;
    followUpDate?: string;
  }>()
);

export const createServiceRequestSuccess = createAction(
  '[Guest Experience] Create Service Request Success',
  props<{ serviceRequest: ServiceRequestResponse }>()
);

export const createServiceRequestFailure = createAction(
  '[Guest Experience] Create Service Request Failure',
  props<{ error: string }>()
);

export const updateServiceRequest = createAction(
  '[Guest Experience] Update Service Request',
  props<{
    serviceRequestId: string;
    status?: string;
    priority?: ServiceRequestPriority;
    assignedToStaffId?: string;
    staffNotes?: string;
    expectedCompletionAt?: string;
    estimatedDurationMinutes?: number;
    requiresFollowUp?: boolean;
    followUpDate?: string;
    isUrgent?: boolean;
    isConfidential?: boolean;
    comments?: string;
  }>()
);

export const updateServiceRequestSuccess = createAction(
  '[Guest Experience] Update Service Request Success',
  props<{ serviceRequest: ServiceRequestResponse }>()
);

export const updateServiceRequestFailure = createAction(
  '[Guest Experience] Update Service Request Failure',
  props<{ error: string }>()
);

export const submitServiceRequestFeedback = createAction(
  '[Guest Experience] Submit Service Request Feedback',
  props<{
    serviceRequestId: string;
    satisfactionRating: number;
    guestFeedback?: string;
  }>()
);

export const submitServiceRequestFeedbackSuccess = createAction(
  '[Guest Experience] Submit Service Request Feedback Success',
  props<{ serviceRequest: ServiceRequestResponse }>()
);

export const submitServiceRequestFeedbackFailure = createAction(
  '[Guest Experience] Submit Service Request Feedback Failure',
  props<{ error: string }>()
);

// Restaurant Actions
export const loadRestaurants = createAction(
  '[Guest Experience] Load Restaurants',
  props<{ hotelId: string }>()
);

export const loadRestaurantsSuccess = createAction(
  '[Guest Experience] Load Restaurants Success',
  props<{ restaurants: any[] }>()
);

export const loadRestaurantsFailure = createAction(
  '[Guest Experience] Load Restaurants Failure',
  props<{ error: string }>()
);

export const selectRestaurant = createAction(
  '[Guest Experience] Select Restaurant',
  props<{ restaurantId: string }>()
);

// Restaurant Menu Actions
export const loadMenus = createAction(
  '[Guest Experience] Load Menus',
  props<{ hotelId: string; restaurantId: string }>()
);

export const loadMenusSuccess = createAction(
  '[Guest Experience] Load Menus Success',
  props<{ menus: MenuResponse[] }>()
);

export const loadMenusFailure = createAction(
  '[Guest Experience] Load Menus Failure',
  props<{ error: string }>()
);

export const loadCategories = createAction(
  '[Guest Experience] Load Categories',
  props<{ hotelId: string; restaurantId: string; menuId: string }>()
);

export const loadCategoriesSuccess = createAction(
  '[Guest Experience] Load Categories Success',
  props<{ categories: MenuCategoryResponse[] }>()
);

export const loadCategoriesFailure = createAction(
  '[Guest Experience] Load Categories Failure',
  props<{ error: string }>()
);

export const loadMenuItems = createAction(
  '[Guest Experience] Load Menu Items',
  props<{ hotelId: string; restaurantId: string; menuId: string }>()
);

export const loadMenuItemsSuccess = createAction(
  '[Guest Experience] Load Menu Items Success',
  props<{ menuItems: MenuItemResponse[] }>()
);

export const loadMenuItemsFailure = createAction(
  '[Guest Experience] Load Menu Items Failure',
  props<{ error: string }>()
);

export const selectMenu = createAction(
  '[Guest Experience] Select Menu',
  props<{ menu: MenuResponse }>()
);

// Room Service Actions (Legacy - keeping for backward compatibility)
export const loadRoomServiceMenu = createAction(
  '[Guest Experience] Load Room Service Menu'
);

export const loadRoomServiceMenuSuccess = createAction(
  '[Guest Experience] Load Room Service Menu Success',
  props<{ menu: MenuItemResponse[] }>()
);

export const loadRoomServiceMenuFailure = createAction(
  '[Guest Experience] Load Room Service Menu Failure',
  props<{ error: string }>()
);

export const addToCart = createAction(
  '[Guest Experience] Add To Cart',
  props<{ item: MenuItemResponse; quantity: number; specialInstructions?: string }>()
);

export const removeFromCart = createAction(
  '[Guest Experience] Remove From Cart',
  props<{ itemId: string }>()
);


export const clearCart = createAction(
  '[Guest Experience] Clear Cart'
);

// Cart Persistence Actions
export const loadCart = createAction(
  '[Guest Experience] Load Cart'
);

export const loadCartSuccess = createAction(
  '[Guest Experience] Load Cart Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null; menuId?: string | null }>()
);

export const loadCartFailure = createAction(
  '[Guest Experience] Load Cart Failure',
  props<{ error: string }>()
);

export const addToCartSuccess = createAction(
  '[Guest Experience] Add To Cart Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null }>()
);

export const addToCartFailure = createAction(
  '[Guest Experience] Add To Cart Failure',
  props<{ error: string }>()
);

export const updateCartItem = createAction(
  '[Guest Experience] Update Cart Item',
  props<{ itemId: string; quantity: number; specialInstructions?: string | null }>()
);

export const updateCartItemSuccess = createAction(
  '[Guest Experience] Update Cart Item Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null }>()
);

export const updateCartItemFailure = createAction(
  '[Guest Experience] Update Cart Item Failure',
  props<{ error: string }>()
);

export const increaseCartItemQuantity = createAction(
  '[Guest Experience] Increase Cart Item Quantity',
  props<{ itemId: string }>()
);

export const increaseCartItemQuantitySuccess = createAction(
  '[Guest Experience] Increase Cart Item Quantity Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null }>()
);

export const increaseCartItemQuantityFailure = createAction(
  '[Guest Experience] Increase Cart Item Quantity Failure',
  props<{ error: string }>()
);

export const decreaseCartItemQuantity = createAction(
  '[Guest Experience] Decrease Cart Item Quantity',
  props<{ itemId: string }>()
);

export const decreaseCartItemQuantitySuccess = createAction(
  '[Guest Experience] Decrease Cart Item Quantity Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null }>()
);

export const decreaseCartItemQuantityFailure = createAction(
  '[Guest Experience] Decrease Cart Item Quantity Failure',
  props<{ error: string }>()
);

export const decreaseCartItemQuantityByMenuItem = createAction(
  '[Guest Experience] Decrease Cart Item Quantity By Menu Item',
  props<{ menuItemId: string }>()
);

export const removeFromCartSuccess = createAction(
  '[Guest Experience] Remove From Cart Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null }>()
);

export const removeFromCartFailure = createAction(
  '[Guest Experience] Remove From Cart Failure',
  props<{ error: string }>()
);

export const clearCartSuccess = createAction(
  '[Guest Experience] Clear Cart Success',
  props<{ cart: GuestCartItemResponse[]; specialInstructions?: string | null }>()
);

export const clearCartFailure = createAction(
  '[Guest Experience] Clear Cart Failure',
  props<{ error: string }>()
);

export const updateSpecialInstructions = createAction(
  '[Guest Experience] Update Special Instructions',
  props<{ specialInstructions: string }>()
);

export const updateSpecialInstructionsSuccess = createAction(
  '[Guest Experience] Update Special Instructions Success',
  props<{ specialInstructions: string | null }>()
);

export const updateSpecialInstructionsFailure = createAction(
  '[Guest Experience] Update Special Instructions Failure',
  props<{ error: string }>()
);

export const setCartMenu = createAction(
  '[Guest Experience] Set Cart Menu',
  props<{ menuId: string }>()
);

export const setCartMenuSuccess = createAction(
  '[Guest Experience] Set Cart Menu Success',
  props<{ menuId: string | null }>()
);

export const setCartMenuFailure = createAction(
  '[Guest Experience] Set Cart Menu Failure',
  props<{ error: string }>()
);

export const placeOrder = createAction(
  '[Guest Experience] Place Order',
  props<{ request: PlaceOrderRequest }>()
);

export const placeOrderSuccess = createAction(
  '[Guest Experience] Place Order Success',
  props<{ order: OrderPlacedResponse }>()
);

export const placeOrderFailure = createAction(
  '[Guest Experience] Place Order Failure',
  props<{ error: string }>()
);

// Cart Item Quantity Actions
export const updateCartItemQuantity = createAction(
  '[Guest Experience] Update Cart Item Quantity',
  props<{ itemId: string; quantity: number }>()
);

export const updateCartItemQuantitySuccess = createAction(
  '[Guest Experience] Update Cart Item Quantity Success',
  props<{ cart: GuestCartResponse }>()
);

export const updateCartItemQuantityFailure = createAction(
  '[Guest Experience] Update Cart Item Quantity Failure',
  props<{ error: string }>()
);

// Order History Actions
export const loadOrderHistory = createAction(
  '[Guest Experience] Load Order History'
);

export const loadOrderHistorySuccess = createAction(
  '[Guest Experience] Load Order History Success',
  props<{ orders: GuestOrderResponse[] }>()
);

export const loadOrderHistoryFailure = createAction(
  '[Guest Experience] Load Order History Failure',
  props<{ error: string }>()
);

// Order Details Actions
export const loadOrderDetails = createAction(
  '[Guest Experience] Load Order Details',
  props<{ orderId: string }>()
);

export const loadOrderDetailsSuccess = createAction(
  '[Guest Experience] Load Order Details Success',
  props<{ order: GuestOrderResponse }>()
);

export const loadOrderDetailsFailure = createAction(
  '[Guest Experience] Load Order Details Failure',
  props<{ error: string }>()
);

export const clearOrderDetails = createAction(
  '[Guest Experience] Clear Order Details'
);

// UI Actions
export const setLoading = createAction(
  '[Guest Experience] Set Loading',
  props<{ isLoading: boolean }>()
);

export const setError = createAction(
  '[Guest Experience] Set Error',
  props<{ error: string | null }>()
);

export const clearError = createAction(
  '[Guest Experience] Clear Error'
);

// Service Request Management Actions
export const cancelServiceRequest = createAction(
  '[Guest Experience] Cancel Service Request',
  props<{ serviceRequestId: string; reason: string }>()
);

export const cancelServiceRequestSuccess = createAction(
  '[Guest Experience] Cancel Service Request Success',
  props<{ serviceRequest: ServiceRequestResponse }>()
);

export const cancelServiceRequestFailure = createAction(
  '[Guest Experience] Cancel Service Request Failure',
  props<{ error: string }>()
);

// Housekeeping Actions
export const loadMyHousekeepingRequests = createAction(
  '[Guest Experience] Load My Housekeeping Requests'
);

export const loadMyHousekeepingRequestsSuccess = createAction(
  '[Guest Experience] Load My Housekeeping Requests Success',
  props<{ requests: HousekeepingRequestResponse[] }>()
);

export const loadMyHousekeepingRequestsFailure = createAction(
  '[Guest Experience] Load My Housekeeping Requests Failure',
  props<{ error: string }>()
);

export const createHousekeepingRequest = createAction(
  '[Guest Experience] Create Housekeeping Request',
  props<{ request: CreateHousekeepingRequestRequest }>()
);

export const createHousekeepingRequestSuccess = createAction(
  '[Guest Experience] Create Housekeeping Request Success',
  props<{ request: HousekeepingRequestResponse }>()
);

export const createHousekeepingRequestFailure = createAction(
  '[Guest Experience] Create Housekeeping Request Failure',
  props<{ error: string }>()
);

export const cancelHousekeepingRequest = createAction(
  '[Guest Experience] Cancel Housekeeping Request',
  props<{ requestId: string; reason?: string }>()
);

export const cancelHousekeepingRequestSuccess = createAction(
  '[Guest Experience] Cancel Housekeeping Request Success',
  props<{ requestId: string }>()
);

export const cancelHousekeepingRequestFailure = createAction(
  '[Guest Experience] Cancel Housekeeping Request Failure',
  props<{ error: string }>()
);

export const submitHousekeepingFeedback = createAction(
  '[Guest Experience] Submit Housekeeping Feedback',
  props<{ requestId: string; rating: number; comments?: string }>()
);

export const submitHousekeepingFeedbackSuccess = createAction(
  '[Guest Experience] Submit Housekeeping Feedback Success',
  props<{ requestId: string }>()
);

export const submitHousekeepingFeedbackFailure = createAction(
  '[Guest Experience] Submit Housekeeping Feedback Failure',
  props<{ error: string }>()
);

// Maintenance Actions
export const loadMyMaintenanceRequests = createAction(
  '[Guest Experience] Load My Maintenance Requests'
);

export const loadMyMaintenanceRequestsSuccess = createAction(
  '[Guest Experience] Load My Maintenance Requests Success',
  props<{ requests: MaintenanceRequestResponse[] }>()
);

export const loadMyMaintenanceRequestsFailure = createAction(
  '[Guest Experience] Load My Maintenance Requests Failure',
  props<{ error: string }>()
);

export const createMaintenanceRequest = createAction(
  '[Guest Experience] Create Maintenance Request',
  props<{ request: CreateMaintenanceRequestRequest }>()
);

export const createMaintenanceRequestSuccess = createAction(
  '[Guest Experience] Create Maintenance Request Success',
  props<{ request: MaintenanceRequestResponse }>()
);

export const createMaintenanceRequestFailure = createAction(
  '[Guest Experience] Create Maintenance Request Failure',
  props<{ error: string }>()
);

export const cancelMaintenanceRequest = createAction(
  '[Guest Experience] Cancel Maintenance Request',
  props<{ requestId: string; reason: string }>()
);

export const cancelMaintenanceRequestSuccess = createAction(
  '[Guest Experience] Cancel Maintenance Request Success',
  props<{ requestId: string }>()
);

export const cancelMaintenanceRequestFailure = createAction(
  '[Guest Experience] Cancel Maintenance Request Failure',
  props<{ error: string }>()
);

export const submitMaintenanceFeedback = createAction(
  '[Guest Experience] Submit Maintenance Feedback',
  props<{ requestId: string; rating: number; comments?: string }>()
);

export const submitMaintenanceFeedbackSuccess = createAction(
  '[Guest Experience] Submit Maintenance Feedback Success',
  props<{ requestId: string }>()
);

export const submitMaintenanceFeedbackFailure = createAction(
  '[Guest Experience] Submit Maintenance Feedback Failure',
  props<{ error: string }>()
);

// Token Refresh with PIN Actions
export const requestTokenRefreshWithPin = createAction(
  '[Guest Experience] Request Token Refresh With PIN'
);

export const refreshTokenWithPin = createAction(
  '[Guest Experience] Refresh Token With PIN',
  props<{ pinCode: string }>()
);

export const refreshTokenWithPinSuccess = createAction(
  '[Guest Experience] Refresh Token With PIN Success',
  props<{ session: GuestLoginSessionResponse }>()
);

export const refreshTokenWithPinFailure = createAction(
  '[Guest Experience] Refresh Token With PIN Failure',
  props<{ error: string }>()
);

export const dismissTokenRefreshDialog = createAction(
  '[Guest Experience] Dismiss Token Refresh Dialog'
);
