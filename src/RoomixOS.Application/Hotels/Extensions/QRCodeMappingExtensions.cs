using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Application.Hotels.Extensions;

/// <summary>
/// Extension methods for mapping QR code entities to DTOs
/// </summary>
public static class QRCodeMappingExtensions
{
    /// <summary>
    /// Converts QRAccess entity to QRCodeResponse
    /// </summary>
    public static QRCodeResponse ToResponse(this QRAccess qrAccess)
    {
        return new QRCodeResponse
        {
            QRCodeId = qrAccess.QRCodeId,
            QRCodeData = qrAccess.QRCodeData,
            QRCodeUrl = qrAccess.QRCodeUrl,
            RoomNumber = qrAccess.RoomNumber,
            RoomId = qrAccess.RoomId,
            Status = qrAccess.Status,
            GeneratedAt = qrAccess.GeneratedAt,
            ScanCount = qrAccess.ScanCount,
            SuccessfulScans = qrAccess.SuccessfulScans,
            FailedScans = qrAccess.FailedScans,
            PrintCount = qrAccess.PrintCount,
            LastPrintedAt = qrAccess.LastPrintedAt,
            Version = qrAccess.Version
        };
    }
}


