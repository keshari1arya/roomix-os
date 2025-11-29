using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace RoomixOS.Application.Common.Helpers;

/// <summary>
/// Helper class for guest experience operations
/// </summary>
public static class GuestExperienceHelper
{
    /// <summary>
    /// Generates a random PIN code of specified length
    /// </summary>
    /// <param name="length">Length of the PIN code (default: 4)</param>
    /// <returns>Random PIN code as string</returns>
    public static string GeneratePinCode(int length = 4)
    {
        var random = new Random();
        return random.Next((int)Math.Pow(10, length - 1), (int)Math.Pow(10, length)).ToString();
    }

    /// <summary>
    /// Generates a unique QR code ID
    /// </summary>
    /// <returns>16 character alphanumeric QR code ID</returns>
    public static string GenerateQRCodeId()
    {
        return Guid.NewGuid().ToString("N")[..16]; // 16 character alphanumeric ID
    }

    /// <summary>
    /// Generate QR code data
    /// DON'T CHANGE THIS METHOD. It WILL BREAK THE EXISTING QR CODE SCANNING.
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="tenantId">Tenant ID</param>
    /// <returns>QR code data</returns>
    public static string GenerateQRCodeData(Guid hotelId, Guid roomId, Guid tenantId)
    {
        var data = $"{tenantId}:{hotelId}:{roomId}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(data));
    }

    /// <summary>
    /// Generates a secure secret key for QR code operations
    /// </summary>
    /// <returns>Base64 encoded secret key</returns>
    public static string GenerateSecretKey()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[32];
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Decode QR code data
    /// DON'T CHANGE THIS METHOD. It WILL BREAK THE EXISTING QR CODE SCANNING.
    /// </summary>
    /// <param name="qrCodeData">Base64 encoded QR code data</param>
    /// <returns>Tenant ID, Hotel ID, and Room ID</returns>
    public static (Guid tenantId, Guid hotelId, Guid roomId) DecodeQRCodeData(string qrCodeData)
    {
        //--------------------------- DONT CHANGE THIS METHOD. It WILL BREAK THE EXISTING QR CODE SCANNING.-------------------
        // URL decode the QR code data first to handle URL-encoded Base64 strings
        var urlDecodedData = HttpUtility.UrlDecode(qrCodeData);
        var decodedBytes = Convert.FromBase64String(urlDecodedData);
        var decodedString = Encoding.UTF8.GetString(decodedBytes);
        var parts = decodedString.Split(':');

        if (parts.Length != 3)
        {
            return (Guid.Empty, Guid.Empty, Guid.Empty);
        }

        var tenantId = Guid.TryParse(parts[0], out var t) ? t : Guid.Empty;
        var hotelId = Guid.TryParse(parts[1], out var h) ? h : Guid.Empty;
        var roomId = Guid.TryParse(parts[2], out var r) ? r : Guid.Empty;

        return (tenantId, hotelId, roomId);
    }
}
