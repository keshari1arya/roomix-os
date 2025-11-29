import { createAction, props } from '@ngrx/store';
import { Hotel, HotelStats, CreateHotelRequest, UpdateHotelRequest, DeactivateHotelRequest, Room, CreateRoomRequest, UpdateRoomRequest, DeactivateRoomRequest, UpdateRoomStatusRequest, SetMaintenanceRequest, RecordCleaningRequest, RoomAvailabilitySummary, GetPinResetLogsRequest, PagedPinResetLogResponse, PinResetLogResponse } from '../models/hotel.models';
import { CheckInGuestRequest, QrCodeResponse, GuestListResponse, GuestResponse } from 'src/app/api-client/models';

// Load Hotels
export const loadHotels = createAction(
  '[Hotel] Load Hotels',
  props<{ page?: number; pageSize?: number }>()
);

export const loadHotelsSuccess = createAction(
  '[Hotel] Load Hotels Success',
  props<{ hotels: Hotel[] }>()
);

export const loadHotelsFailure = createAction(
  '[Hotel] Load Hotels Failure',
  props<{ error: string }>()
);

// Load Single Hotel
export const loadHotel = createAction(
  '[Hotel] Load Hotel',
  props<{ hotelId: string }>()
);

export const loadHotelSuccess = createAction(
  '[Hotel] Load Hotel Success',
  props<{ hotel: Hotel }>()
);

export const loadHotelFailure = createAction(
  '[Hotel] Load Hotel Failure',
  props<{ error: string }>()
);

// Create Hotel
export const createHotel = createAction(
  '[Hotel] Create Hotel',
  props<{ request: CreateHotelRequest }>()
);

export const createHotelSuccess = createAction(
  '[Hotel] Create Hotel Success',
  props<{ hotel: Hotel }>()
);

export const createHotelFailure = createAction(
  '[Hotel] Create Hotel Failure',
  props<{ error: string }>()
);

// Update Hotel
export const updateHotel = createAction(
  '[Hotel] Update Hotel',
  props<{ hotelId: string; request: UpdateHotelRequest }>()
);

export const updateHotelSuccess = createAction(
  '[Hotel] Update Hotel Success',
  props<{ hotel: Hotel }>()
);

export const updateHotelFailure = createAction(
  '[Hotel] Update Hotel Failure',
  props<{ error: string }>()
);

// Delete Hotel
export const deleteHotel = createAction(
  '[Hotel] Delete Hotel',
  props<{ hotelId: string }>()
);

export const deleteHotelSuccess = createAction(
  '[Hotel] Delete Hotel Success',
  props<{ hotelId: string }>()
);

export const deleteHotelFailure = createAction(
  '[Hotel] Delete Hotel Failure',
  props<{ error: string }>()
);

// Activate Hotel
export const activateHotel = createAction(
  '[Hotel] Activate Hotel',
  props<{ hotelId: string }>()
);

export const activateHotelSuccess = createAction(
  '[Hotel] Activate Hotel Success',
  props<{ hotel: Hotel }>()
);

export const activateHotelFailure = createAction(
  '[Hotel] Activate Hotel Failure',
  props<{ error: string }>()
);

// Deactivate Hotel
export const deactivateHotel = createAction(
  '[Hotel] Deactivate Hotel',
  props<{ hotelId: string; request: DeactivateHotelRequest }>()
);

export const deactivateHotelSuccess = createAction(
  '[Hotel] Deactivate Hotel Success',
  props<{ hotel: Hotel }>()
);

export const deactivateHotelFailure = createAction(
  '[Hotel] Deactivate Hotel Failure',
  props<{ error: string }>()
);

// Load Hotel Stats
export const loadHotelStats = createAction(
  '[Hotel] Load Hotel Stats',
  props<{ hotelId: string }>()
);

export const loadHotelStatsSuccess = createAction(
  '[Hotel] Load Hotel Stats Success',
  props<{ hotelId: string; stats: HotelStats }>()
);

export const loadHotelStatsFailure = createAction(
  '[Hotel] Load Hotel Stats Failure',
  props<{ error: string }>()
);

// Room Management Actions

// Load Rooms
export const loadRooms = createAction(
  '[Hotel] Load Rooms',
  props<{ hotelId: string }>()
);

export const loadRoomsSuccess = createAction(
  '[Hotel] Load Rooms Success',
  props<{ rooms: Room[] }>()
);

export const loadRoomsFailure = createAction(
  '[Hotel] Load Rooms Failure',
  props<{ error: string }>()
);

export const loadCurrentHotelRooms = createAction(
  '[Hotel] Load Current Hotel Rooms'
);

export const loadCurrentHotelRoomsSuccess = createAction(
  '[Hotel] Load Current Hotel Rooms Success',
  props<{ rooms: Room[] }>()
);

export const loadCurrentHotelRoomsFailure = createAction(
  '[Hotel] Load Current Hotel Rooms Failure',
  props<{ error: string }>()
);

// Load Single Room
export const loadRoom = createAction(
  '[Hotel] Load Room',
  props<{ hotelId: string; roomId: string }>()
);

export const loadRoomSuccess = createAction(
  '[Hotel] Load Room Success',
  props<{ room: Room }>()
);

export const loadRoomFailure = createAction(
  '[Hotel] Load Room Failure',
  props<{ error: string }>()
);

// Create Room
export const createRoom = createAction(
  '[Hotel] Create Room',
  props<{ hotelId: string; request: CreateRoomRequest }>()
);

export const createRoomSuccess = createAction(
  '[Hotel] Create Room Success',
  props<{ room: Room }>()
);

export const createRoomFailure = createAction(
  '[Hotel] Create Room Failure',
  props<{ error: string }>()
);

// Update Room
export const updateRoom = createAction(
  '[Hotel] Update Room',
  props<{ hotelId: string; roomId: string; request: UpdateRoomRequest }>()
);

export const updateRoomSuccess = createAction(
  '[Hotel] Update Room Success',
  props<{ room: Room }>()
);

export const updateRoomFailure = createAction(
  '[Hotel] Update Room Failure',
  props<{ error: string }>()
);

// Delete Room
export const deleteRoom = createAction(
  '[Hotel] Delete Room',
  props<{ hotelId: string; roomId: string }>()
);

export const deleteRoomSuccess = createAction(
  '[Hotel] Delete Room Success',
  props<{ roomId: string }>()
);

export const deleteRoomFailure = createAction(
  '[Hotel] Delete Room Failure',
  props<{ error: string }>()
);

// Update Room Status
export const updateRoomStatus = createAction(
  '[Hotel] Update Room Status',
  props<{ hotelId: string; roomId: string; request: UpdateRoomStatusRequest }>()
);

export const updateRoomStatusSuccess = createAction(
  '[Hotel] Update Room Status Success',
  props<{ room: Room }>()
);

export const updateRoomStatusFailure = createAction(
  '[Hotel] Update Room Status Failure',
  props<{ error: string }>()
);

// Set Maintenance
export const setRoomMaintenance = createAction(
  '[Hotel] Set Room Maintenance',
  props<{ hotelId: string; roomId: string; request: SetMaintenanceRequest }>()
);

export const setRoomMaintenanceSuccess = createAction(
  '[Hotel] Set Room Maintenance Success',
  props<{ room: Room }>()
);

export const setRoomMaintenanceFailure = createAction(
  '[Hotel] Set Room Maintenance Failure',
  props<{ error: string }>()
);

// Record Cleaning
export const recordRoomCleaning = createAction(
  '[Hotel] Record Room Cleaning',
  props<{ hotelId: string; roomId: string; request: RecordCleaningRequest }>()
);

export const recordRoomCleaningSuccess = createAction(
  '[Hotel] Record Room Cleaning Success',
  props<{ room: Room }>()
);

export const recordRoomCleaningFailure = createAction(
  '[Hotel] Record Room Cleaning Failure',
  props<{ error: string }>()
);

// Load Room Availability Summary
export const loadRoomAvailabilitySummary = createAction(
  '[Hotel] Load Room Availability Summary',
  props<{ hotelId: string }>()
);

export const loadRoomAvailabilitySummarySuccess = createAction(
  '[Hotel] Load Room Availability Summary Success',
  props<{ summary: RoomAvailabilitySummary }>()
);

export const loadRoomAvailabilitySummaryFailure = createAction(
  '[Hotel] Load Room Availability Summary Failure',
  props<{ error: string }>()
);

// QR Code Management Actions

// Generate QR Code
export const generateQRCode = createAction(
  '[Hotel] Generate QR Code',
  props<{ hotelId: string; roomId: string; roomNumber: string }>()
);

export const generateQRCodeSuccess = createAction(
  '[Hotel] Generate QR Code Success',
  props<{ qrCode: any }>()
);

export const generateQRCodeFailure = createAction(
  '[Hotel] Generate QR Code Failure',
  props<{ error: string }>()
);

// Load QR Code
export const loadQRCode = createAction(
  '[Hotel] Load QR Code',
  props<{ hotelId: string; roomId: string }>()
);

export const loadQRCodeSuccess = createAction(
  '[Hotel] Load QR Code Success',
  props<{ qrCode: QrCodeResponse | null; roomId: string }>()
);

export const loadQRCodeFailure = createAction(
  '[Hotel] Load QR Code Failure',
  props<{ error: string }>()
);

// Regenerate QR Code
export const regenerateQRCode = createAction(
  '[Hotel] Regenerate QR Code',
  props<{ hotelId: string; roomId: string; roomNumber: string }>()
);

export const regenerateQRCodeSuccess = createAction(
  '[Hotel] Regenerate QR Code Success',
  props<{ qrCode: QrCodeResponse }>()
);

export const regenerateQRCodeFailure = createAction(
  '[Hotel] Regenerate QR Code Failure',
  props<{ error: string }>()
);

// Activate QR Code
export const activateQRCode = createAction(
  '[Hotel] Activate QR Code',
  props<{ hotelId: string; roomId: string }>()
);

export const activateQRCodeSuccess = createAction(
  '[Hotel] Activate QR Code Success',
  props<{ qrCode: any }>()
);

export const activateQRCodeFailure = createAction(
  '[Hotel] Activate QR Code Failure',
  props<{ error: string }>()
);

// Clear State
export const clearHotels = createAction('[Hotel] Clear Hotels');
export const clearSelectedHotel = createAction('[Hotel] Clear Selected Hotel');
export const clearHotelStats = createAction('[Hotel] Clear Hotel Stats');
export const clearHotelError = createAction('[Hotel] Clear Hotel Error');
export const clearRooms = createAction('[Hotel] Clear Rooms');
export const clearSelectedRoom = createAction('[Hotel] Clear Selected Room');
export const clearRoomAvailabilitySummary = createAction('[Hotel] Clear Room Availability Summary');

// Guest Check-in Actions
export const checkInGuest = createAction(
  '[Hotel] Check In Guest',
  props<{
    hotelId: string;
    data: CheckInGuestRequest
  }>()
);

// checkInGuestSuccess removed - replaced by showGuestPinDialog for security

export const checkInGuestFailure = createAction(
  '[Hotel] Check In Guest Failure',
  props<{ error: string }>()
);

// Show Guest PIN Dialog (for security - doesn't store PIN in state)
export const showGuestPinDialog = createAction(
  '[Hotel] Show Guest PIN Dialog',
  props<{ 
    guestId: string; 
    pinCode: string;
    hotelName: string;
    roomNumber: string;
    guestName: string;
  }>()
);

// Guest Management Actions
export const loadGuests = createAction(
  '[Hotel] Load Guests',
  props<{
    hotelId: string;
    status?: string;
    roomId?: string;
    searchTerm?: string;
    pageNumber?: number;
    pageSize?: number;
  }>()
);

export const loadGuestsSuccess = createAction(
  '[Hotel] Load Guests Success',
  props<{
    guests: GuestListResponse[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
  }>()
);

export const loadGuestsFailure = createAction(
  '[Hotel] Load Guests Failure',
  props<{ error: string }>()
);

export const resetGuestPin = createAction(
  '[Hotel] Reset Guest PIN',
  props<{
    hotelId: string;
    guestId: string;
    reason?: string;
  }>()
);

export const resetGuestPinSuccess = createAction(
  '[Hotel] Reset Guest PIN Success',
  props<{
    guestId: string;
    newPinCode: string;
    isTemporaryPin: boolean;
  }>()
);

export const resetGuestPinFailure = createAction(
  '[Hotel] Reset Guest PIN Failure',
  props<{ error: string }>()
);

// showGuestPinResetDialog removed - now using showGuestPinDialog (same UI as check-in)

export const extendGuestStay = createAction(
  '[Hotel] Extend Guest Stay',
  props<{
    hotelId: string;
    guestId: string;
    newCheckOutDate: string;
  }>()
);

export const extendGuestStaySuccess = createAction(
  '[Hotel] Extend Guest Stay Success',
  props<{ guest: GuestResponse }>()
);

export const extendGuestStayFailure = createAction(
  '[Hotel] Extend Guest Stay Failure',
  props<{ error: string }>()
);

export const earlyCheckoutGuest = createAction(
  '[Hotel] Early Checkout Guest',
  props<{
    hotelId: string;
    guestId: string;
    reason?: string;
  }>()
);

export const earlyCheckoutGuestSuccess = createAction(
  '[Hotel] Early Checkout Guest Success',
  props<{ guest: GuestResponse }>()
);

export const earlyCheckoutGuestFailure = createAction(
  '[Hotel] Early Checkout Guest Failure',
  props<{ error: string }>()
);

// Deactivate QR Code
export const deactivateQRCode = createAction(
  '[Hotel] Deactivate QR Code',
  props<{ hotelId: string; roomId: string }>()
);

export const deactivateQRCodeSuccess = createAction(
  '[Hotel] Deactivate QR Code Success',
  props<{ roomId: string }>()
);

export const deactivateQRCodeFailure = createAction(
  '[Hotel] Deactivate QR Code Failure',
  props<{ error: string }>()
);

// PIN Reset Log Actions
export const loadPinResetLogs = createAction(
  '[Hotel] Load PIN Reset Logs',
  props<{
    hotelId: string;
    request: GetPinResetLogsRequest;
  }>()
);

export const loadPinResetLogsSuccess = createAction(
  '[Hotel] Load PIN Reset Logs Success',
  props<{
    response: PagedPinResetLogResponse;
  }>()
);

export const loadPinResetLogsFailure = createAction(
  '[Hotel] Load PIN Reset Logs Failure',
  props<{ error: string }>()
);

export const loadGuestPinResetLogs = createAction(
  '[Hotel] Load Guest PIN Reset Logs',
  props<{
    hotelId: string;
    guestId: string;
    request: GetPinResetLogsRequest;
  }>()
);

// Bulk Create Rooms Actions
export const bulkCreateRooms = createAction(
  '[Hotel] Bulk Create Rooms',
  props<{ hotelId: string; request: any }>() // Will use generated type after API client regeneration
);

export const bulkCreateRoomsSuccess = createAction(
  '[Hotel] Bulk Create Rooms Success',
  props<{ response: any }>() // Will use generated type after API client regeneration
);

export const bulkCreateRoomsFailure = createAction(
  '[Hotel] Bulk Create Rooms Failure',
  props<{ error: string }>()
);