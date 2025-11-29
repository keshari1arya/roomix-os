using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Restaurant;

/// <summary>
/// Controller for bulk menu upload operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/restaurants/{restaurantId:guid}/menus/bulk-upload")]
[Authorize(Policy = "RestaurantServices")]
[Produces("application/json")]
public class MenuBulkUploadController : ControllerBase
{
    private readonly IMenuBulkUploadService _bulkUploadService;
    private readonly IMenuExcelTemplateService _templateService;

    public MenuBulkUploadController(
        IMenuBulkUploadService bulkUploadService,
        IMenuExcelTemplateService templateService)
    {
        _bulkUploadService = bulkUploadService;
        _templateService = templateService;
    }

    /// <summary>
    /// Download Excel template for bulk menu upload
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <returns>Excel template file with sample data and instructions</returns>
    [HttpGet("template")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(FileContentResult), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public ActionResult DownloadTemplate([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId)
    {
        var templateBytes = _templateService.GenerateTemplate();
        var fileName = $"MenuBulkUpload_Template_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";
        return File(templateBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Bulk upload menus, categories, and items from Excel file
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="request">Bulk upload request with Excel file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Upload result with statistics and errors</returns>
    /// <remarks>
    /// This endpoint allows you to upload multiple menus, categories, and items in one operation.
    ///
    /// **Upload Modes:**
    /// - **Create (0)**: Only create new records, skip duplicates
    /// - **Update (1)**: Update existing records by name, create new ones
    /// - **Replace (2)**: Delete all existing menus and create fresh
    ///
    /// **ValidateOnly:**
    /// - Set to `true` for dry-run validation without importing data
    /// - Set to `false` to actually import the data
    ///
    /// **Process:**
    /// 1. Download the template using the `/template` endpoint
    /// 2. Fill in your menu data following the examples and instructions
    /// 3. Upload the completed file using this endpoint
    /// 4. Review the response for statistics and any errors
    ///
    /// **File Requirements:**
    /// - Format: Excel (.xlsx or .xls)
    /// - Max size: 10MB
    /// - Structure: Must follow the template format with 3 sheets (Menus, Categories, Items)
    /// </remarks>
    [HttpPost]
    [RequirePermission("Menus", "Create")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(BulkMenuUploadResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(BulkMenuUploadResponse), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10MB
    public async Task<ActionResult<BulkMenuUploadResponse>> BulkUpload(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid restaurantId,
        [FromForm] BulkMenuUploadRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _bulkUploadService.ProcessBulkUploadAsync(hotelId, restaurantId, request, cancellationToken);

        // Return the response with appropriate status code
        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        // Even if result is success, the response might contain errors
        if (result.Value!.Success)
        {
            return Ok(result.Value);
        }
        else
        {
            return BadRequest(result.Value);
        }
    }
}
