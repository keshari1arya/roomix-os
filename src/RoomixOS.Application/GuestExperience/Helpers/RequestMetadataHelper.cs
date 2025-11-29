using Microsoft.AspNetCore.Http;

namespace RoomixOS.Application.GuestExperience.Helpers;

/// <summary>
/// Helper class for extracting request metadata from HttpContext
/// </summary>
public static class RequestMetadataHelper
{
    /// <summary>
    /// Extracts client IP address from HttpContext
    /// Handles X-Forwarded-For header for reverse proxy scenarios
    /// </summary>
    public static string? GetClientIpAddress(HttpContext? httpContext)
    {
        if (httpContext == null)
            return null;

        // Check for X-Forwarded-For header (for reverse proxy/load balancer scenarios)
        var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            // X-Forwarded-For can contain multiple IPs, take the first one
            var firstIp = forwardedFor.Split(',')[0].Trim();
            if (!string.IsNullOrEmpty(firstIp))
                return firstIp;
        }

        // Fallback to direct connection IP
        return httpContext.Connection.RemoteIpAddress?.ToString();
    }

    /// <summary>
    /// Extracts User-Agent header from HttpContext
    /// </summary>
    public static string? GetUserAgent(HttpContext? httpContext)
    {
        if (httpContext == null)
            return null;

        return httpContext.Request.Headers["User-Agent"].FirstOrDefault();
    }

    /// <summary>
    /// Determines device type from User-Agent string
    /// Basic detection for mobile, tablet, and desktop
    /// </summary>
    public static string? GetDeviceType(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
            return null;

        var ua = userAgent.ToLowerInvariant();

        // Mobile detection
        if (ua.Contains("mobile") || ua.Contains("android") || ua.Contains("iphone") || ua.Contains("ipod"))
        {
            // Check if it's a tablet
            if (ua.Contains("ipad") || (ua.Contains("android") && !ua.Contains("mobile")))
                return "tablet";
            
            return "mobile";
        }

        // Tablet detection
        if (ua.Contains("tablet") || ua.Contains("ipad"))
            return "tablet";

        // Default to desktop
        return "desktop";
    }

    /// <summary>
    /// Gets all request metadata as a dictionary
    /// </summary>
    public static Dictionary<string, object> GetRequestMetadata(HttpContext? httpContext)
    {
        var metadata = new Dictionary<string, object>();

        var ipAddress = GetClientIpAddress(httpContext);
        if (!string.IsNullOrEmpty(ipAddress))
            metadata["IpAddress"] = ipAddress;

        var userAgent = GetUserAgent(httpContext);
        if (!string.IsNullOrEmpty(userAgent))
        {
            metadata["UserAgent"] = userAgent;
            
            var deviceType = GetDeviceType(userAgent);
            if (!string.IsNullOrEmpty(deviceType))
                metadata["DeviceType"] = deviceType;
        }

        // Add other useful headers
        if (httpContext != null)
        {
            var referer = httpContext.Request.Headers["Referer"].FirstOrDefault();
            if (!string.IsNullOrEmpty(referer))
                metadata["Referer"] = referer;

            var acceptLanguage = httpContext.Request.Headers["Accept-Language"].FirstOrDefault();
            if (!string.IsNullOrEmpty(acceptLanguage))
                metadata["AcceptLanguage"] = acceptLanguage;
        }

        return metadata;
    }
}

