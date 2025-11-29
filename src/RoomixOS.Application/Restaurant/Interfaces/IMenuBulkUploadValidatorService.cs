using RoomixOS.Application.Restaurant.Models;
using RoomixOS.Application.Restaurant.Response;

namespace RoomixOS.Application.Restaurant.Interfaces;

public interface IMenuBulkUploadValidatorService
{
    (List<BulkUploadError> Errors, List<BulkUploadWarning> Warnings) ValidateData(BulkMenuData data);
}
