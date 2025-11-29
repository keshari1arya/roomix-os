import { createReducer, on } from '@ngrx/store';
import { Hotel, HotelStats, Room, RoomAvailabilitySummary, PinResetLogResponse } from '../models/hotel.models';
import * as HotelActions from './hotel.actions';
import { QrCodeResponse, RoomResponse, GuestListResponse, GuestResponse } from 'src/app/api-client/models';

export interface HotelState {
  hotels: Hotel[];
  selectedHotel: Hotel | null;
  hotelStats: Record<string, HotelStats>;
  rooms: RoomResponse[]; // Only rooms for selected hotel
  selectedRoom: RoomResponse | null;
  roomAvailabilitySummary: RoomAvailabilitySummary | null; // Only summary for selected hotel
  qrCodes: Record<string, QrCodeResponse | null>; // QR codes by roomId (null means no QR code exists)
  qrCodeLoading: boolean;
  loading: boolean;
  error: string | null;
  lastUpdated: Date | null;
  // Guest Check-in state (PIN not stored for security)
  checkInGuestSuccess: boolean;
  checkInGuestFailure: string | null;
  checkInGuestLoading: boolean;
  // Guest Management state
  guests: GuestListResponse[];
  guestsLoading: boolean;
  guestsError: string | null;
  guestsPagination: {
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
  } | null;
  // PIN Reset Log state
  pinResetLogs: PinResetLogResponse[];
  pinResetLogsLoading: boolean;
  pinResetLogsError: string | null;
  pinResetLogsPagination: {
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
  } | null;
}

export const initialState: HotelState = {
  hotels: [],
  selectedHotel: null,
  hotelStats: {},
  rooms: [],
  selectedRoom: null,
  roomAvailabilitySummary: null,
  qrCodes: {},
  qrCodeLoading: false,
  loading: false,
  error: null,
  lastUpdated: null,
  // Guest Check-in initial state
  checkInGuestSuccess: false,
  checkInGuestFailure: null,
  checkInGuestLoading: false,
  // Guest Management initial state
  guests: [],
  guestsLoading: false,
  guestsError: null,
  guestsPagination: null,
  // PIN Reset Log initial state
  pinResetLogs: [],
  pinResetLogsLoading: false,
  pinResetLogsError: null,
  pinResetLogsPagination: null
};

export const hotelReducer = createReducer(
  initialState,

  // Load Hotels
  on(HotelActions.loadHotels, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.loadHotelsSuccess, (state, { hotels }) => ({
    ...state,
    hotels,
    loading: false,
    error: null,
    lastUpdated: new Date()
  })),

  on(HotelActions.loadHotelsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Single Hotel
  on(HotelActions.loadHotel, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.loadHotelSuccess, (state, { hotel }) => ({
    ...state,
    selectedHotel: hotel,
    loading: false,
    error: null
  })),

  on(HotelActions.loadHotelFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Create Hotel
  on(HotelActions.createHotel, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.createHotelSuccess, (state, { hotel }) => ({
    ...state,
    hotels: [...state.hotels, hotel],
    selectedHotel: hotel,
    loading: false,
    error: null
  })),

  on(HotelActions.createHotelFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update Hotel
  on(HotelActions.updateHotel, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.updateHotelSuccess, (state, { hotel }) => ({
    ...state,
    hotels: state.hotels.map(h => h.id === hotel.id ? hotel : h),
    selectedHotel: state.selectedHotel?.id === hotel.id ? hotel : state.selectedHotel,
    loading: false,
    error: null
  })),

  on(HotelActions.updateHotelFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Delete Hotel
  on(HotelActions.deleteHotel, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.deleteHotelSuccess, (state, { hotelId }) => ({
    ...state,
    hotels: state.hotels.filter(h => h.id !== hotelId),
    selectedHotel: state.selectedHotel?.id === hotelId ? null : state.selectedHotel,
    hotelStats: Object.fromEntries(
      Object.entries(state.hotelStats).filter(([id]) => id !== hotelId)
    ),
    loading: false,
    error: null
  })),

  on(HotelActions.deleteHotelFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Activate Hotel
  on(HotelActions.activateHotel, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.activateHotelSuccess, (state, { hotel }) => ({
    ...state,
    hotels: state.hotels.map(h => h.id === hotel.id ? hotel : h),
    selectedHotel: state.selectedHotel?.id === hotel.id ? hotel : state.selectedHotel,
    loading: false,
    error: null
  })),

  on(HotelActions.activateHotelFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Deactivate Hotel
  on(HotelActions.deactivateHotel, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.deactivateHotelSuccess, (state, { hotel }) => ({
    ...state,
    hotels: state.hotels.map(h => h.id === hotel.id ? hotel : h),
    selectedHotel: state.selectedHotel?.id === hotel.id ? hotel : state.selectedHotel,
    loading: false,
    error: null
  })),

  on(HotelActions.deactivateHotelFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Room Management Reducers

  // Load Rooms
  on(HotelActions.loadRooms, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.loadRoomsSuccess, (state, { rooms }) => ({
    ...state,
    rooms: rooms,
    loading: false,
    error: null,
    lastUpdated: new Date()
  })),

  on(HotelActions.loadRoomsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Single Room
  on(HotelActions.loadRoom, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.loadRoomSuccess, (state, { room }) => ({
    ...state,
    selectedRoom: room,
    loading: false,
    error: null
  })),

  on(HotelActions.loadRoomFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Rooms for Current Hotel
  on(HotelActions.loadCurrentHotelRooms, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.loadCurrentHotelRoomsSuccess, (state, { rooms }) => ({
    ...state,
    rooms,
    loading: false,
    error: null,
    lastUpdated: new Date()
  })),

  on(HotelActions.loadCurrentHotelRoomsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Create Room
  on(HotelActions.createRoom, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.createRoomSuccess, (state, { room }) => ({
    ...state,
    rooms: [...state.rooms, room],
    selectedRoom: room,
    loading: false,
    error: null
  })),

  on(HotelActions.createRoomFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update Room
  on(HotelActions.updateRoom, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.updateRoomSuccess, (state, { room }) => ({
    ...state,
    rooms: state.rooms.map(r => r.id === room.id ? room : r),
    selectedRoom: state.selectedRoom?.id === room.id ? room : state.selectedRoom,
    loading: false,
    error: null
  })),

  on(HotelActions.updateRoomFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Delete Room
  on(HotelActions.deleteRoom, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.deleteRoomSuccess, (state, { roomId }) => ({
    ...state,
    rooms: state.rooms.filter(r => r.id !== roomId),
    selectedRoom: state.selectedRoom?.id === roomId ? null : state.selectedRoom,
    loading: false,
    error: null
  })),

  on(HotelActions.deleteRoomFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update Room Status
  on(HotelActions.updateRoomStatus, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.updateRoomStatusSuccess, (state, { room }) => ({
    ...state,
    rooms: state.rooms.map(r => r.id === room.id ? room : r),
    selectedRoom: state.selectedRoom?.id === room.id ? room : state.selectedRoom,
    loading: false,
    error: null
  })),

  on(HotelActions.updateRoomStatusFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Set Room Maintenance
  on(HotelActions.setRoomMaintenance, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.setRoomMaintenanceSuccess, (state, { room }) => ({
    ...state,
    rooms: state.rooms.map(r => r.id === room.id ? room : r),
    selectedRoom: state.selectedRoom?.id === room.id ? room : state.selectedRoom,
    loading: false,
    error: null
  })),

  on(HotelActions.setRoomMaintenanceFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Record Room Cleaning
  on(HotelActions.recordRoomCleaning, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.recordRoomCleaningSuccess, (state, { room }) => ({
    ...state,
    rooms: state.rooms.map(r => r.id === room.id ? room : r),
    selectedRoom: state.selectedRoom?.id === room.id ? room : state.selectedRoom,
    loading: false,
    error: null
  })),

  on(HotelActions.recordRoomCleaningFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Room Availability Summary
  on(HotelActions.loadRoomAvailabilitySummary, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.loadRoomAvailabilitySummarySuccess, (state, { summary }) => ({
    ...state,
    roomAvailabilitySummary: summary,
    loading: false,
    error: null
  })),

  on(HotelActions.loadRoomAvailabilitySummaryFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Clear State
  on(HotelActions.clearRooms, (state) => ({
    ...state,
    rooms: [],
    selectedRoom: null
  })),

  on(HotelActions.clearSelectedRoom, (state) => ({
    ...state,
    selectedRoom: null
  })),

  on(HotelActions.clearRoomAvailabilitySummary, (state) => ({
    ...state,
    roomAvailabilitySummary: null
  })),

  on(HotelActions.clearHotelError, (state) => ({
    ...state,
    error: null
  })),

  // QR Code Management
  on(HotelActions.generateQRCode, (state) => ({
    ...state,
    qrCodeLoading: true,
    error: null
  })),

  on(HotelActions.generateQRCodeSuccess, (state, { qrCode }) => ({
    ...state,
    qrCodes: {
      ...state.qrCodes,
      [qrCode.roomId || 'unknown']: qrCode
    },
    qrCodeLoading: false,
    error: null
  })),

  on(HotelActions.generateQRCodeFailure, (state, { error }) => ({
    ...state,
    qrCodeLoading: false,
    error
  })),

  on(HotelActions.loadQRCode, (state) => ({
    ...state,
    qrCodeLoading: true,
    error: null
  })),

  on(HotelActions.loadQRCodeSuccess, (state, { qrCode, roomId }) => ({
    ...state,
    qrCodes: {
      ...state.qrCodes,
      [roomId]: qrCode
    },
    qrCodeLoading: false,
    error: null
  })),

  on(HotelActions.loadQRCodeFailure, (state, { error }) => ({
    ...state,
    qrCodeLoading: false,
    error
  })),

  on(HotelActions.regenerateQRCode, (state) => ({
    ...state,
    qrCodeLoading: true,
    error: null
  })),

  on(HotelActions.regenerateQRCodeSuccess, (state, { qrCode }) => ({
    ...state,
    qrCodes: {
      ...state.qrCodes,
      [qrCode.roomId || 'unknown']: qrCode
    },
    qrCodeLoading: false,
    error: null
  })),

  on(HotelActions.regenerateQRCodeFailure, (state, { error }) => ({
    ...state,
    qrCodeLoading: false,
    error
  })),

  on(HotelActions.activateQRCode, (state) => ({
    ...state,
    qrCodeLoading: true,
    error: null
  })),

  on(HotelActions.activateQRCodeSuccess, (state, { qrCode }) => ({
    ...state,
    qrCodeLoading: false,
    qrCodes: {
      ...state.qrCodes,
      [qrCode.roomId || 'unknown']: qrCode
    },
    error: null
  })),

  on(HotelActions.activateQRCodeFailure, (state, { error }) => ({
    ...state,
    qrCodeLoading: false,
    error
  })),

  on(HotelActions.deactivateQRCode, (state) => ({
    ...state,
    qrCodeLoading: true,
    error: null
  })),

  on(HotelActions.deactivateQRCodeSuccess, (state, { roomId }) => ({
    ...state,
    qrCodeLoading: false,
    qrCodes: {
      ...state.qrCodes,
      [roomId || 'unknown']: {
        status: 3,
      }
    },
    error: null
  })),

  on(HotelActions.deactivateQRCodeFailure, (state, { error }) => ({
    ...state,
    qrCodeLoading: false,
    error
  })),

  // Guest Check-in reducers
  on(HotelActions.checkInGuest, (state) => ({
    ...state,
    checkInGuestLoading: true,
    checkInGuestSuccess: false,
    checkInGuestFailure: null
  })),

  on(HotelActions.showGuestPinDialog, (state) => ({
    ...state,
    checkInGuestLoading: false,
    checkInGuestSuccess: true,
    checkInGuestFailure: null
  })),

  on(HotelActions.checkInGuestFailure, (state, { error }) => ({
    ...state,
    checkInGuestLoading: false,
    checkInGuestSuccess: false,
    checkInGuestFailure: error
  })),

  // Guest Management reducers
  on(HotelActions.loadGuests, (state) => ({
    ...state,
    guestsLoading: true,
    guestsError: null
  })),

  on(HotelActions.loadGuestsSuccess, (state, { guests, totalCount, pageNumber, pageSize }) => ({
    ...state,
    guests,
    guestsLoading: false,
    guestsError: null,
    guestsPagination: {
      totalCount,
      pageNumber,
      pageSize,
      totalPages: Math.ceil(totalCount / pageSize)
    }
  })),

  on(HotelActions.loadGuestsFailure, (state, { error }) => ({
    ...state,
    guestsLoading: false,
    guestsError: error
  })),

  on(HotelActions.resetGuestPin, (state) => ({
    ...state,
    guestsLoading: true,
    guestsError: null
  })),

  on(HotelActions.resetGuestPinSuccess, (state, { guestId }) => {
    // Update guest in list if present
    const updatedGuests = state.guests.map(guest =>
      guest.id === guestId ? { ...guest, isTemporaryPin: true } : guest
    );
    return {
      ...state,
      guests: updatedGuests,
      guestsLoading: false,
      guestsError: null
    };
  }),

  on(HotelActions.resetGuestPinFailure, (state, { error }) => ({
    ...state,
    guestsLoading: false,
    guestsError: error
  })),

  on(HotelActions.extendGuestStaySuccess, (state, { guest }) => {
    // Update guest in list if present
    const updatedGuests = state.guests.map(g =>
      g.id === guest.id ? guest : g
    );
    return {
      ...state,
      guests: updatedGuests,
      guestsLoading: false,
      guestsError: null
    };
  }),

  on(HotelActions.extendGuestStayFailure, (state, { error }) => ({
    ...state,
    guestsLoading: false,
    guestsError: error
  })),

  on(HotelActions.earlyCheckoutGuestSuccess, (state, { guest }) => {
    // Remove guest from list or update status
    const updatedGuests = state.guests.map(g =>
      g.id === guest.id ? guest : g
    );
    return {
      ...state,
      guests: updatedGuests,
      guestsLoading: false,
      guestsError: null
    };
  }),

  on(HotelActions.earlyCheckoutGuestFailure, (state, { error }) => ({
    ...state,
    guestsLoading: false,
    guestsError: error
  })),

  // PIN Reset Log reducers
  on(HotelActions.loadPinResetLogs, (state) => ({
    ...state,
    pinResetLogsLoading: true,
    pinResetLogsError: null
  })),

  on(HotelActions.loadPinResetLogsSuccess, (state, { response }) => ({
    ...state,
    pinResetLogs: response.items ?? [],
    pinResetLogsLoading: false,
    pinResetLogsError: null,
    pinResetLogsPagination: {
      totalCount: response.totalCount ?? state.pinResetLogsPagination?.totalCount ?? 0,
      pageNumber: response.pageNumber ?? state.pinResetLogsPagination?.pageNumber ?? 1,
      pageSize: response.pageSize ?? state.pinResetLogsPagination?.pageSize ?? 10,
      totalPages: response.totalPages ?? state.pinResetLogsPagination?.totalPages ?? 0
    }
  })),

  on(HotelActions.loadPinResetLogsFailure, (state, { error }) => ({
    ...state,
    pinResetLogsLoading: false,
    pinResetLogsError: error
  })),

  on(HotelActions.loadGuestPinResetLogs, (state) => ({
    ...state,
    pinResetLogsLoading: true,
    pinResetLogsError: null
  })),

  // Bulk Create Rooms
  on(HotelActions.bulkCreateRooms, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(HotelActions.bulkCreateRoomsSuccess, (state, { response }) => ({
    ...state,
    loading: false,
    error: null,
    lastUpdated: new Date()
    // Rooms will be refreshed by the component or effect
  })),

  on(HotelActions.bulkCreateRoomsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  }))
);


