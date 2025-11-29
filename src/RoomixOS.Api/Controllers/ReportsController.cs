using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Infrastructure.Authorization;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Api.Extensions;

namespace RoomixOS.Api.Controllers;

/// <summary>
/// Reports controller for generating and exporting reports
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ReportsController : ControllerBase
{
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(
        ICurrentUserContext currentUserContext,
        ILogger<ReportsController> logger)
    {
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get available reports list
    /// </summary>
    /// <returns>List of available reports</returns>
    [HttpGet]
    [RequirePermission("Reports", "View")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<object> GetAvailableReports()
    {
        try
        {
            _logger.LogInformation("Getting available reports for user: {UserId}", _currentUserContext.UserId);

            var reports = new
            {
                AvailableReports = new[]
                {
                    new { Id = "user-activity", Name = "User Activity Report", Description = "User login and activity statistics" },
                    new { Id = "hotel-occupancy", Name = "Hotel Occupancy Report", Description = "Hotel and room occupancy analytics" },
                    new { Id = "revenue-summary", Name = "Revenue Summary", Description = "Financial performance overview" },
                    new { Id = "maintenance-log", Name = "Maintenance Log", Description = "Room maintenance and cleaning records" }
                }
            };

            var result = Result<object>.Success(reports);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available reports for user: {UserId}", _currentUserContext.UserId);
            var result = Result<object>.Failure("Failed to retrieve available reports");
            return result.ToActionResult();
        }
    }

    /// <summary>
    /// Get user activity report
    /// </summary>
    /// <param name="startDate">Report start date</param>
    /// <param name="endDate">Report end date</param>
    /// <returns>User activity report data</returns>
    [HttpGet("user-activity")]
    [RequirePermission("Reports", "View")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<object> GetUserActivityReport(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            startDate ??= DateTime.UtcNow.AddDays(-30);
            endDate ??= DateTime.UtcNow;

            _logger.LogInformation("Generating user activity report for period {StartDate} to {EndDate}", startDate, endDate);

            var report = new
            {
                ReportType = "User Activity",
                Period = new { Start = startDate, End = endDate },
                GeneratedBy = _currentUserContext.FullName,
                GeneratedAt = DateTime.UtcNow,
                Data = new
                {
                    TotalLogins = 1,
                    UniqueUsers = 1,
                    AverageSessionDuration = "45 minutes",
                    MostActiveUser = "System Administrator",
                    ActivityByRole = new[]
                    {
                        new { Role = "System Administrator", LoginCount = 1, PercentageOfTotal = 100.0 }
                    }
                }
            };

            var result = Result<object>.Success(report);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating user activity report for user: {UserId}", _currentUserContext.UserId);
            var result = Result<object>.Failure("Failed to generate user activity report");
            return result.ToActionResult();
        }
    }

    /// <summary>
    /// Export report to specified format
    /// </summary>
    /// <param name="reportType">Type of report to export</param>
    /// <param name="format">Export format (pdf, excel, csv)</param>
    /// <param name="startDate">Report start date</param>
    /// <param name="endDate">Report end date</param>
    /// <returns>Exported report file</returns>
    [HttpPost("export")]
    [RequirePermission("Reports", "Export")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult ExportReport(
        [FromQuery] string reportType,
        [FromQuery] string format = "pdf",
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            if (string.IsNullOrEmpty(reportType))
            {
                var result = Result.BadRequest("Report type is required");
                return result.ToActionResult();
            }

            _logger.LogInformation("Exporting report {ReportType} in {Format} format for user: {UserId}", 
                reportType, format, _currentUserContext.UserId);

            // In real implementation, this would generate the actual report file
            var sampleContent = $"Sample {reportType} report exported at {DateTime.UtcNow} by {_currentUserContext.FullName}";
            var bytes = System.Text.Encoding.UTF8.GetBytes(sampleContent);
            
            var fileName = $"{reportType}-{DateTime.UtcNow:yyyyMMdd}.{format}";
            var contentType = format.ToLower() switch
            {
                "pdf" => "application/pdf",
                "excel" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "csv" => "text/csv",
                _ => "text/plain"
            };

            return File(bytes, contentType, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting report {ReportType} for user: {UserId}", reportType, _currentUserContext.UserId);
            var result = Result.Failure("Failed to export report");
            return result.ToActionResult();
        }
    }

    /// <summary>
    /// Get report generation status
    /// </summary>
    /// <param name="reportId">Report generation job ID</param>
    /// <returns>Report generation status</returns>
    [HttpGet("status/{reportId}")]
    [RequirePermission("Reports", "View")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<object> GetReportStatus([FromRoute] string reportId)
    {
        try
        {
            _logger.LogInformation("Checking status for report: {ReportId}", reportId);

            var status = new
            {
                ReportId = reportId,
                Status = "Completed",
                Progress = 100,
                StartedAt = DateTime.UtcNow.AddMinutes(-2),
                CompletedAt = DateTime.UtcNow,
                DownloadUrl = $"/api/reports/download/{reportId}",
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            var result = Result<object>.Success(status);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking status for report: {ReportId}", reportId);
            var result = Result<object>.Failure("Failed to retrieve report status");
            return result.ToActionResult();
        }
    }
}
