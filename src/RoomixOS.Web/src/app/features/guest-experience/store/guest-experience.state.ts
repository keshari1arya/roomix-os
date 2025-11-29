import { GuestLoginSessionResponse, ServiceRequestResponse, MenuResponse, MenuCategoryResponse, MenuItemResponse, GuestCartItemResponse, OrderPlacedResponse, GuestOrderResponse, RestaurantResponse, HotelAndRoomResponse, HousekeepingRequestResponse, PinValidationResponse, MaintenanceRequestResponse } from 'src/app/api-client/models';

export interface GuestExperienceState {
  // Session Management
  session: GuestLoginSessionResponse | null;
  isSessionValid: boolean;
  sessionExpiresAt?: string;

  // QR Code
  qrCodeId?: string;
  isQRCodeValid: boolean;

  // Hotel and Room Information
  hotelAndRoom: HotelAndRoomResponse | null;
  isLoadingHotelAndRoom: boolean;

  // Service Requests
  serviceRequests: ServiceRequestResponse[];
  activeServiceRequests: ServiceRequestResponse[];
  completedServiceRequests: ServiceRequestResponse[];

  // UI State
  isLoading: boolean;
  error: string | null;

  // Restaurant Data
  restaurants: RestaurantResponse[];
  selectedRestaurantId: string | null;

  // Restaurant Menu Data
  menus: MenuResponse[];
  categories: MenuCategoryResponse[];
  menuItems: MenuItemResponse[];
  selectedMenu: MenuResponse | null;

  // Cart
  cart: GuestCartItemResponse[];
  cartTotal: number;
  specialInstructions?: string | null;
  isPlacingOrder: boolean;

  // Orders
  currentOrder: OrderPlacedResponse | null;
  orderHistory: GuestOrderResponse[];
  ordersLoading: boolean;
  orderDetails: GuestOrderResponse | null;
  orderDetailsLoading: boolean;

  // Housekeeping
  housekeepingRequests: HousekeepingRequestResponse[];
  housekeepingLoading: boolean;
  housekeepingError: string | null;

  // Maintenance
  maintenanceRequests: MaintenanceRequestResponse[];
  maintenanceLoading: boolean;
  maintenanceError: string | null;

  // PIN Validation
  lastPinValidation: PinValidationResponse | null;

  // Token Refresh
  showTokenRefreshDialog: boolean;
  isRefreshingToken: boolean;
  tokenRefreshError: string | null;
}

export const initialGuestExperienceState: GuestExperienceState = {
  session: null,
  isSessionValid: false,
  sessionExpiresAt: '',
  qrCodeId: '',
  isQRCodeValid: false,
  hotelAndRoom: null,
  isLoadingHotelAndRoom: false,
  serviceRequests: [],
  activeServiceRequests: [],
  completedServiceRequests: [],
  isLoading: false,
  error: null,
  restaurants: [],
  selectedRestaurantId: null,
  menus: [],
  categories: [],
  menuItems: [],
  selectedMenu: null,
  cart: [],
  cartTotal: 0,
  specialInstructions: null,
  isPlacingOrder: false,
  currentOrder: null,
  orderHistory: [],
  ordersLoading: false,
  orderDetails: null,
  orderDetailsLoading: false,
  housekeepingRequests: [],
  housekeepingLoading: false,
  housekeepingError: null,
  maintenanceRequests: [],
  maintenanceLoading: false,
  maintenanceError: null,
  lastPinValidation: null,
  showTokenRefreshDialog: false,
  isRefreshingToken: false,
  tokenRefreshError: null
};
