import { createFeatureSelector, createSelector } from '@ngrx/store';
import { HotelState } from './hotel.reducer';
import { GuestStatus } from 'src/app/api-client/models/guest-status';

// Feature selector
export const selectHotelState = createFeatureSelector<HotelState>('hotel');

// Basic selectors
export const selectHotels = createSelector(
  selectHotelState,
  (state) => state.hotels
);

export const selectSelectedHotel = createSelector(
  selectHotelState,
  (state) => state.selectedHotel
);

export const selectHotelStats = createSelector(
  selectHotelState,
  (state) => state.hotelStats
);

export const selectRooms = createSelector(
  selectHotelState,
  (state) => state.rooms
);

export const selectSelectedRoom = createSelector(
  selectHotelState,
  (state) => state.selectedRoom
);

export const selectRoomAvailabilitySummary = createSelector(
  selectHotelState,
  (state) => state.roomAvailabilitySummary
);

export const selectLoading = createSelector(
  selectHotelState,
  (state) => state.loading
);

export const selectError = createSelector(
  selectHotelState,
  (state) => state.error
);

export const selectLastUpdated = createSelector(
  selectHotelState,
  (state) => state.lastUpdated
);

// Computed selectors
export const selectActiveHotels = createSelector(
  selectHotels,
  (hotels) => hotels.filter(hotel => hotel.isActive)
);

export const selectDraftHotels = createSelector(
  selectHotels,
  (hotels) => hotels.filter(hotel => hotel.status === 0) // Draft status
);

export const selectHotelsByStatus = createSelector(
  selectHotels,
  (hotels) => {
    const grouped = hotels.reduce((acc, hotel) => {
      const status = hotel.status;
      if (!acc[status]) {
        acc[status] = [];
      }
      acc[status].push(hotel);
      return acc;
    }, {} as Record<number, typeof hotels>);

    return grouped;
  }
);

export const selectHotelsByType = createSelector(
  selectHotels,
  (hotels) => {
    const grouped = hotels.reduce((acc, hotel) => {
      const type = hotel.type;
      if (!acc[type]) {
        acc[type] = [];
      }
      acc[type].push(hotel);
      return acc;
    }, {} as Record<number, typeof hotels>);

    return grouped;
  }
);

export const selectHotelById = (hotelId: string) => createSelector(
  selectHotels,
  (hotels) => hotels.find(hotel => hotel.id === hotelId)
);

export const selectHotelStatsById = (hotelId: string) => createSelector(
  selectHotelStats,
  (stats) => stats[hotelId]
);

export const selectHotelsCount = createSelector(
  selectHotels,
  (hotels) => hotels.length
);

export const selectActiveHotelsCount = createSelector(
  selectActiveHotels,
  (hotels) => hotels.length
);

export const selectDraftHotelsCount = createSelector(
  selectDraftHotels,
  (hotels) => hotels.length
);

// Search and filter selectors
export const selectHotelsBySearch = (searchTerm: string) => createSelector(
  selectHotels,
  (hotels) => {
    if (!searchTerm) return hotels;

    const term = searchTerm.toLowerCase();
    return hotels.filter(hotel =>
      hotel.name?.toLowerCase().includes(term) ||
      hotel.code?.toLowerCase().includes(term) ||
      hotel.city?.toLowerCase().includes(term) ||
      hotel.state?.toLowerCase().includes(term) ||
      hotel.country?.toLowerCase().includes(term)
    );
  }
);

export const selectHotelsByStatusFilter = (status: number | null) => createSelector(
  selectHotels,
  (hotels) => {
    if (status === null) return hotels;
    return hotels.filter(hotel => hotel.status === status);
  }
);

export const selectHotelsByTypeFilter = (type: number | null) => createSelector(
  selectHotels,
  (hotels) => {
    if (type === null) return hotels;
    return hotels.filter(hotel => hotel.type === type);
  }
);

export const selectHotelsByActiveFilter = (activeOnly: boolean) => createSelector(
  selectHotels,
  (hotels) => {
    if (!activeOnly) return hotels;
    return hotels.filter(hotel => hotel.isActive);
  }
);

// Combined filter selector
export const selectFilteredHotels = (
  searchTerm: string,
  status: number | null,
  type: number | null,
  activeOnly: boolean
) => createSelector(
  selectHotelsBySearch(searchTerm),
  selectHotelsByStatusFilter(status),
  selectHotelsByTypeFilter(type),
  selectHotelsByActiveFilter(activeOnly),
  (searchResults, statusResults, typeResults, activeResults) => {
    // Find intersection of all filters
    return searchResults.filter(hotel =>
      statusResults.includes(hotel) &&
      typeResults.includes(hotel) &&
      activeResults.includes(hotel)
    );
  }
);

// Room-specific selectors
// No longer needed - rooms are directly available
// export const selectRoomsByHotelId = (hotelId: string) => createSelector(
//   selectRooms,
//   (rooms) => rooms[hotelId] || []
// );

export const selectRoomById = (roomId: string) => createSelector(
  selectRooms,
  (rooms) => rooms.find(room => room.id === roomId)
);

// No longer needed - summary is directly available
// export const selectRoomAvailabilitySummaryByHotelId = (hotelId: string) => createSelector(
//   selectRoomAvailabilitySummary,
//   (summaries) => summaries[hotelId]
// );

export const selectAvailableRooms = createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.status === 0 && room.isActive) // Available status
);

export const selectOccupiedRooms = createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.status === 1) // Occupied status
);

export const selectMaintenanceRooms = createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.status === 3) // Maintenance status
);

export const selectRoomsByType = (roomType: number) => createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.type === roomType)
);

export const selectRoomsByStatus = (status: number) => createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.status === status)
);

export const selectRoomsByFloor = (floor: number) => createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.floor === floor)
);

export const selectActiveRooms = createSelector(
  selectRooms,
  (rooms) => rooms.filter(room => room.isActive)
);

export const selectRoomsCount = createSelector(
  selectRooms,
  (rooms) => rooms.length
);

export const selectAvailableRoomsCount = createSelector(
  selectAvailableRooms,
  (rooms) => rooms.length
);

export const selectOccupiedRoomsCount = createSelector(
  selectOccupiedRooms,
  (rooms) => rooms.length
);

export const selectMaintenanceRoomsCount = createSelector(
  selectMaintenanceRooms,
  (rooms) => rooms.length
);

// Room search and filter selectors
export const selectRoomsBySearch = (searchTerm: string) => createSelector(
  selectRooms,
  (rooms) => {
    if (!searchTerm) return rooms;

    const term = searchTerm.toLowerCase();
    return rooms.filter(room =>
      room.roomNumber?.toLowerCase().includes(term) ||
      room.description?.toLowerCase().includes(term) ||
      room.specialInstructions?.toLowerCase().includes(term)
    );
  }
);

export const selectFilteredRooms = (
  searchTerm: string,
  status: number | null,
  type: number | null,
  floor: number | null,
  activeOnly: boolean
) => createSelector(
  selectRoomsBySearch(searchTerm),
  selectRoomsByStatus(status || -1),
  selectRoomsByType(type || -1),
  selectRoomsByFloor(floor || -1),
  selectActiveRooms,
  (searchResults, statusResults, typeResults, floorResults, activeResults) => {
    // Find intersection of all filters
    return searchResults.filter(room => {
      const statusMatch = status === null || statusResults.includes(room);
      const typeMatch = type === null || typeResults.includes(room);
      const floorMatch = floor === null || floorResults.includes(room);
      const activeMatch = !activeOnly || activeResults.includes(room);

      return statusMatch && typeMatch && floorMatch && activeMatch;
    });
  }
);

// QR Code selectors
export const selectQRCodes = createSelector(
  selectHotelState,
  (state) => state.qrCodes
);

export const selectQRCodeLoading = createSelector(
  selectHotelState,
  (state) => state.qrCodeLoading
);

export const selectQRCodeByRoomId = (roomId: string) => createSelector(
  selectQRCodes,
  (qrCodes) => {
    // Explicitly check if roomId exists in the dictionary
    // If it exists but is null, that means "no QR code exists" (404 was handled)
    // If it doesn't exist, return null (not loaded yet)
    return roomId in qrCodes ? qrCodes[roomId] : null;
  }
);

export const selectQRCodeStatus = (roomId: string) => createSelector(
  selectQRCodeByRoomId(roomId),
  (qrCode) => qrCode ? {
    isActive: qrCode.status === 1, // Assuming status 1 means active
    generatedAt: qrCode.generatedAt,
    scanCount: qrCode.scanCount
  } : null
);

// Guest Check-in selectors
// selectCheckInGuestSuccess removed - PIN handled securely via dialog action

export const selectCheckInGuestFailure = createSelector(
  selectHotelState,
  (state) => state.checkInGuestFailure
);

export const selectCheckInGuestLoading = createSelector(
  selectHotelState,
  (state) => state.checkInGuestLoading
);

// Guest Management selectors
export const selectGuests = createSelector(
  selectHotelState,
  (state) => state.guests
);

export const selectGuestsLoading = createSelector(
  selectHotelState,
  (state) => state.guestsLoading
);

export const selectGuestsError = createSelector(
  selectHotelState,
  (state) => state.guestsError
);

export const selectGuestsPagination = createSelector(
  selectHotelState,
  (state) => state.guestsPagination
);

export const selectCheckedInGuestsCount = createSelector(
  selectGuests,
  (guests) => guests.filter(g => g.isCheckedIn && g.status === GuestStatus.$1).length // GuestStatus.$1 = CheckedIn
);

export const selectTotalGuestsCount = createSelector(
  selectGuests,
  (guests) => guests.length
);

// PIN Reset Log selectors
export const selectPinResetLogs = createSelector(
  selectHotelState,
  (state) => state.pinResetLogs
);

export const selectPinResetLogsLoading = createSelector(
  selectHotelState,
  (state) => state.pinResetLogsLoading
);

export const selectPinResetLogsError = createSelector(
  selectHotelState,
  (state) => state.pinResetLogsError
);

export const selectPinResetLogsPagination = createSelector(
  selectHotelState,
  (state) => state.pinResetLogsPagination
);
