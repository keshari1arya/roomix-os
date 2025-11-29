using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Response for QR code operations
/// </summary>
public class QRCodeResponse
{
    /// <summary>
    /// QR code ID
    /// </summary>
    public string QRCodeId { get; set; } = string.Empty;

    /// <summary>
    /// QR code data (base64 encoded)
    /// </summary>
    public string QRCodeData { get; set; } = string.Empty;

    /// <summary>
    /// QR code URL
    /// </summary>
    public string QRCodeUrl { get; set; } = string.Empty;

    /// <summary>
    /// Room number
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;

    /// <summary>
    /// Room ID
    /// </summary>
    public Guid RoomId { get; set; } = Guid.Empty;

    /// <summary>
    /// QR code status
    /// </summary>
    public QRCodeStatus Status { get; set; }

    /// <summary>
    /// When the QR code was generated
    /// </summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>
    /// Number of times the QR code has been scanned
    /// </summary>
    public int ScanCount { get; set; }

    /// <summary>
    /// Number of successful scans
    /// </summary>
    public int SuccessfulScans { get; set; }

    /// <summary>
    /// Number of failed scans
    /// </summary>
    public int FailedScans { get; set; }

    /// <summary>
    /// Number of times the QR code has been printed
    /// </summary>
    public int PrintCount { get; set; }

    /// <summary>
    /// When the QR code was last printed
    /// </summary>
    public DateTime? LastPrintedAt { get; set; }

    /// <summary>
    /// QR code version
    /// </summary>
    public int Version { get; set; }
}

