using RoomixOS.Application.Common;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Interfaces;

public interface IRoomService
{
    Task<Result<RoomResponse>> CreateRoomAsync(CreateRoomRequest request);
    Task<Result<RoomResponse>> UpdateRoomAsync(Guid hotelId, Guid roomId, UpdateRoomRequest request);
    Task<Result<RoomResponse>> GetRoomAsync(Guid hotelId, Guid roomId);
    Task<Result<List<RoomResponse>>> GetRoomsByHotelAsync(Guid hotelId, int page = 1, int pageSize = 10);
    Task<Result> DeleteRoomAsync(Guid hotelId, Guid roomId);
    Task<Result<RoomResponse>> ActivateRoomAsync(Guid hotelId, Guid roomId);
    Task<Result<RoomResponse>> DeactivateRoomAsync(Guid hotelId, Guid roomId, string reason);
    Task<Result<List<RoomResponse>>> GetRoomsByTypeAsync(Guid hotelId, int roomType);
    Task<Result<List<RoomResponse>>> GetAvailableRoomsAsync(Guid hotelId);
    Task<Result<RoomResponse>> GetRoomByNumberAsync(Guid hotelId, string roomNumber);
    Task<Result<RoomResponse>> UpdateRoomStatusAsync(Guid hotelId, Guid roomId, RoomStatus status);
    Task<Result<RoomResponse>> SetRoomMaintenanceAsync(Guid hotelId, Guid roomId, SetMaintenanceRequest request);
    Task<Result<RoomResponse>> RecordRoomCleaningAsync(Guid hotelId, Guid roomId, RecordCleaningRequest request);
    Task<Result<BulkCreateRoomsResponse>> BulkCreateRoomsAsync(BulkCreateRoomsRequest request, Guid hotelId, CancellationToken cancellationToken = default);
}
