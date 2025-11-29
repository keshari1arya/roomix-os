using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;

namespace RoomixOS.Application.Restaurant.Interfaces;

public interface IMenuBulkUploadService
{
    Task<Result<BulkMenuUploadResponse>> ProcessBulkUploadAsync(
        Guid hotelId,
        Guid restaurantId,
        BulkMenuUploadRequest request,
        CancellationToken cancellationToken = default);
}
