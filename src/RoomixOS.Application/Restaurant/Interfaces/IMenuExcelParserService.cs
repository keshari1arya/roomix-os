using RoomixOS.Application.Restaurant.Models;
using RoomixOS.Application.Restaurant.Response;

namespace RoomixOS.Application.Restaurant.Interfaces;

public interface IMenuExcelParserService
{
    (BulkMenuData Data, List<BulkUploadError> Errors) ParseExcelFile(Stream fileStream);
}
