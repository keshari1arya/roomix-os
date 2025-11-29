// Hotel Management Models - Re-export from API Client

import { HotelStatus, HotelType, ServiceDepartments, RoomStatus, RoomType, RoomAmenity } from '../../../api-client/models';

// Re-export types from generated API client
export type {
  HotelResponse as Hotel,
  HotelStatsResponse as HotelStats,
  CreateHotelRequest,
  UpdateHotelRequest,
  RoomResponse as Room,
  // RoomAvailabilitySummaryResponse as RoomAvailabilitySummary, // Not available in API client
  CreateRoomRequest,
  UpdateRoomRequest
} from '../../../api-client/models';

// Local interfaces for missing API models
export interface RoomAvailabilitySummary {
  totalRooms: number;
  availableRooms: number;
  occupiedRooms: number;
  maintenanceRooms: number;
  outOfOrderRooms: number;
  cleaningRooms: number;
  dirtyRooms: number;
  occupancyRate: number;
  roomsByType: Record<string, number>;
}

// Re-export enums as values (not types)
export { HotelType, HotelStatus, ServiceDepartments, RoomType, RoomStatus, RoomAmenity } from '../../../api-client/models';

// Additional request types not in API client
export interface DeactivateHotelRequest {
  reason: string;
}

export interface DeactivateRoomRequest {
  reason: string;
}

export interface UpdateRoomStatusRequest {
  status: RoomStatus;
}

export interface SetMaintenanceRequest {
  requiresMaintenance: boolean;
  notes?: string;
}

export interface RecordCleaningRequest {
  cleanedAt?: string | null;
}

// Helper functions for working with numeric enums
export function getServiceDepartmentsList(services: ServiceDepartments): string[] {
  const departments: string[] = [];

  if (services & ServiceDepartments.$1) departments.push('Restaurant');
  if (services & ServiceDepartments.$2) departments.push('Spa');
  if (services & ServiceDepartments.$4) departments.push('Transport');
  if (services & ServiceDepartments.$8) departments.push('Housekeeping');
  if (services & ServiceDepartments.$16) departments.push('Maintenance');
  if (services & ServiceDepartments.$32) departments.push('Laundry');
  if (services & ServiceDepartments.$64) departments.push('Minibar');
  if (services & ServiceDepartments.$127) departments.push('Guest Services');

  return departments;
}

export function getHotelTypeDisplayName(type: HotelType): string {
  const displayNames: Record<HotelType, string> = {
    [HotelType.$0]: 'Hotel',
    [HotelType.$1]: 'Resort',
    [HotelType.$2]: 'Motel',
    [HotelType.$3]: 'Bed & Breakfast',
    [HotelType.$4]: 'Extended Stay',
    [HotelType.$5]: 'Boutique Hotel',
    [HotelType.$6]: 'Luxury Hotel',
    [HotelType.$7]: 'Business Hotel',
    [HotelType.$8]: 'Airport Hotel',
    [HotelType.$9]: 'Casino Hotel',
    [HotelType.$10]: 'Conference Hotel',
    [HotelType.$11]: 'Spa Hotel',
    [HotelType.$12]: 'All-Inclusive Resort'
  };

  return displayNames[type] || `Type ${type}`;
}

export function getHotelStatusDisplayName(status: HotelStatus): string {
  const displayNames: Record<HotelStatus, string> = {
    [HotelStatus.$0]: 'Draft',
    [HotelStatus.$1]: 'Pending Activation',
    [HotelStatus.$2]: 'Active',
    [HotelStatus.$3]: 'Maintenance',
    [HotelStatus.$4]: 'Suspended',
    [HotelStatus.$5]: 'Closed'
  };

  return displayNames[status] || `Status ${status}`;
}

export function getHotelStatusColor(status: HotelStatus): string {
  const colors: Record<HotelStatus, string> = {
    [HotelStatus.$0]: 'warn',        // Draft
    [HotelStatus.$1]: 'accent',      // Pending Activation
    [HotelStatus.$2]: 'primary',     // Active
    [HotelStatus.$3]: 'warn',        // Maintenance
    [HotelStatus.$4]: 'warn',        // Suspended
    [HotelStatus.$5]: 'warn'         // Closed
  };

  return colors[status] || 'default';
}

// Room helper functions
export function getRoomTypeDisplayName(type: RoomType): string {
  const displayNames: Record<RoomType, string> = {
    [RoomType.$0]: 'Standard',
    [RoomType.$1]: 'Deluxe',
    [RoomType.$2]: 'Suite',
    [RoomType.$3]: 'Executive Suite',
    [RoomType.$4]: 'Presidential Suite',
    [RoomType.$5]: 'Family Room',
    [RoomType.$6]: 'Twin Room',
    [RoomType.$7]: 'Single Room',
    [RoomType.$8]: 'Double Room',
    [RoomType.$9]: 'Triple Room'
  };

  return displayNames[type] || `Type ${type}`;
}

export function getRoomStatusDisplayName(status: RoomStatus): string {
  const displayNames: Record<RoomStatus, string> = {
    [RoomStatus.$0]: 'Available',
    [RoomStatus.$1]: 'Occupied',
    [RoomStatus.$2]: 'Out of Order',
    [RoomStatus.$3]: 'Maintenance',
    [RoomStatus.$4]: 'Cleaning',
    [RoomStatus.$5]: 'Reserved',
    [RoomStatus.$6]: 'Dirty',
    [RoomStatus.$7]: 'Inactive'
  };

  return displayNames[status] || `Status ${status}`;
}

export function getRoomStatusColor(status: RoomStatus): string {
  const colors: Record<RoomStatus, string> = {
    [RoomStatus.$0]: 'primary',     // Available
    [RoomStatus.$1]: 'warn',        // Occupied
    [RoomStatus.$2]: 'warn',        // Out of Order
    [RoomStatus.$3]: 'accent',      // Maintenance
    [RoomStatus.$4]: 'accent',      // Cleaning
    [RoomStatus.$5]: 'primary',     // Reserved
    [RoomStatus.$6]: 'warn',        // Dirty
    [RoomStatus.$7]: 'default'      // Inactive
  };

  return colors[status] || 'default';
}

export function getRoomAmenityDisplayName(amenity: RoomAmenity): string {
  const displayNames: Record<RoomAmenity, string> = {
    [RoomAmenity.$0]: 'None',
    [RoomAmenity.$1]: 'Air Conditioning',
    [RoomAmenity.$2]: 'WiFi',
    [RoomAmenity.$4]: 'Television',
    [RoomAmenity.$8]: 'Minibar',
    [RoomAmenity.$16]: 'Coffee Maker',
    [RoomAmenity.$32]: 'Hair Dryer',
    [RoomAmenity.$64]: 'Safe',
    [RoomAmenity.$128]: 'Balcony',
    [RoomAmenity.$256]: 'Sea View',
    [RoomAmenity.$512]: 'Mountain View',
    [RoomAmenity.$1024]: 'City View',
    [RoomAmenity.$2048]: 'Garden View',
    [RoomAmenity.$4096]: 'Bathtub',
    [RoomAmenity.$8192]: 'Jacuzzi',
    [RoomAmenity.$16384]: 'Living Area',
    [RoomAmenity.$32768]: 'Kitchen',
    [RoomAmenity.$65536]: 'Washing Machine',
    [RoomAmenity.$131072]: 'Fitness',
    [RoomAmenity.$262144]: 'Business Desk',
    [RoomAmenity.$524288]: 'High Speed Internet',
    [RoomAmenity.$1048576]: '24h Room Service',
    [RoomAmenity.$2097152]: 'Pet Friendly',
    [RoomAmenity.$4194304]: 'Wheelchair Accessible',
    [RoomAmenity.$8388608]: 'Sound Proof'
  };

  return displayNames[amenity] || `Amenity ${amenity}`;
}

export function getRoomAmenityIcon(amenity: RoomAmenity): string {
  const icons: Record<RoomAmenity, string> = {
    [RoomAmenity.$0]: 'help',
    [RoomAmenity.$1]: 'ac_unit',
    [RoomAmenity.$2]: 'wifi',
    [RoomAmenity.$4]: 'tv',
    [RoomAmenity.$8]: 'local_bar',
    [RoomAmenity.$16]: 'local_cafe',
    [RoomAmenity.$32]: 'content_cut',
    [RoomAmenity.$64]: 'security',
    [RoomAmenity.$128]: 'balcony',
    [RoomAmenity.$256]: 'beach_access',
    [RoomAmenity.$512]: 'landscape',
    [RoomAmenity.$1024]: 'location_city',
    [RoomAmenity.$2048]: 'park',
    [RoomAmenity.$4096]: 'bathtub',
    [RoomAmenity.$8192]: 'hot_tub',
    [RoomAmenity.$16384]: 'weekend',
    [RoomAmenity.$32768]: 'kitchen',
    [RoomAmenity.$65536]: 'local_laundry_service',
    [RoomAmenity.$131072]: 'fitness_center',
    [RoomAmenity.$262144]: 'work',
    [RoomAmenity.$524288]: 'speed',
    [RoomAmenity.$1048576]: 'room_service',
    [RoomAmenity.$2097152]: 'pets',
    [RoomAmenity.$4194304]: 'accessible',
    [RoomAmenity.$8388608]: 'volume_off'
  };

  return icons[amenity] || 'help';
}

// PIN Reset Log Models
export enum PinResetType {
  StaffInitiated = 1,
  GuestInitiated = 2,
  TemporaryPinGenerated = 3
}

export type { PinResetLogResponse } from 'src/app/api-client/models/pin-reset-log-response';
export type { PagedPinResetLogResponse } from 'src/app/api-client/models/paged-pin-reset-log-response';

export interface GetPinResetLogsRequest {
  guestId?: string | null;
  resetType?: PinResetType | null;
  resetByUserId?: string | null;
  dateFrom?: string | null;
  dateTo?: string | null;
  success?: boolean | null;
  pageNumber?: number;
  pageSize?: number;
}

export function getPinResetTypeDisplayName(type: PinResetType): string {
  const displayNames: Record<PinResetType, string> = {
    [PinResetType.StaffInitiated]: 'Staff Initiated',
    [PinResetType.GuestInitiated]: 'Guest Initiated',
    [PinResetType.TemporaryPinGenerated]: 'Temporary PIN Generated'
  };
  return displayNames[type] || `Type ${type}`;
}

export function getPinResetTypeColor(type: PinResetType): string {
  const colors: Record<PinResetType, string> = {
    [PinResetType.StaffInitiated]: 'primary',
    [PinResetType.GuestInitiated]: 'accent',
    [PinResetType.TemporaryPinGenerated]: 'warn'
  };
  return colors[type] || 'default';
}
