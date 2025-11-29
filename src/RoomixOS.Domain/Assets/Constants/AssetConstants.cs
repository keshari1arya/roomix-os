namespace RoomixOS.Domain.Assets.Constants;

/// <summary>
/// Constants for asset management to avoid magic strings
/// </summary>
public static class AssetConstants
{
    /// <summary>
    /// Asset type constants
    /// </summary>
    public static class Types
    {
        // Tenant-level assets
        public const string TenantLogo = "tenant-logo";
        public const string TenantBanner = "tenant-banner";

        // Hotel-level assets
        public const string HotelLogo = "hotel-logo";
        public const string HotelBackground = "hotel-background";
        public const string HotelGallery = "hotel-gallery";

        // User-level assets
        public const string UserProfile = "user-profile";

        // Restaurant-level assets
        public const string MenuItem = "menu-item";
        public const string MenuCategory = "menu-category";

        // Room-level assets
        public const string RoomImage = "room-image";

        // Service-level assets
        public const string ServiceIcon = "service-icon";

        // Spa-level assets
        public const string TreatmentPrimary = "treatment-primary";
        public const string TreatmentImage = "treatment-image";
    }

    /// <summary>
    /// Asset category constants
    /// </summary>
    public static class Categories
    {
        public const string Tenant = "tenant";
        public const string Hotel = "hotel";
        public const string Room = "room";
        public const string User = "user";
        public const string Restaurant = "restaurant";
        public const string Service = "service";
        public const string Spa = "spa";
        public const string System = "system";
    }

    /// <summary>
    /// Asset status constants
    /// </summary>
    public static class Status
    {
        public const string Uploading = "uploading";
        public const string Processing = "processing";
        public const string Active = "active";
        public const string Archived = "archived";
        public const string Failed = "failed";
        public const string Expired = "expired";
    }

    /// <summary>
    /// Supported content types
    /// </summary>
    public static class ContentTypes
    {
        // Image types
        public const string ImageJpeg = "image/jpeg";
        public const string ImagePng = "image/png";
        public const string ImageWebp = "image/webp";
        public const string ImageGif = "image/gif";
        public const string ImageSvg = "image/svg+xml";

        // All supported image types
        public static readonly string[] SupportedImages =
        {
            ImageJpeg,
            ImagePng,
            ImageWebp,
            ImageGif,
            ImageSvg
        };
    }

    /// <summary>
    /// File size limits in bytes
    /// </summary>
    public static class SizeLimits
    {
        public const long JpegMaxSize = 5 * 1024 * 1024;    // 5MB
        public const long WebpMaxSize = 5 * 1024 * 1024;    // 5MB
        public const long PngMaxSize = 10 * 1024 * 1024;    // 10MB
        public const long GifMaxSize = 2 * 1024 * 1024;     // 2MB
        public const long SvgMaxSize = 1 * 1024 * 1024;     // 1MB

        /// <summary>
        /// Get maximum allowed size for content type
        /// </summary>
        public static long GetMaxSizeForContentType(string contentType)
        {
            return contentType switch
            {
                ContentTypes.ImageJpeg => JpegMaxSize,
                ContentTypes.ImageWebp => WebpMaxSize,
                ContentTypes.ImagePng => PngMaxSize,
                ContentTypes.ImageGif => GifMaxSize,
                ContentTypes.ImageSvg => SvgMaxSize,
                _ => JpegMaxSize // Default fallback
            };
        }
    }

    /// <summary>
    /// S3 storage path patterns
    /// </summary>
    public static class StoragePaths
    {
        public const string TenantPath = "tenants/{0}";
        public const string HotelPath = "tenants/{0}/hotels/{1}";
        public const string UserPath = "tenants/{0}/users/{1}";
        public const string TempPath = "temp/{0}";
        public const string PublicPath = "public";

        /// <summary>
        /// Generate storage path based on asset category, type, and entity IDs
        /// </summary>
        /// <param name="category">Asset category (tenant, hotel, user, etc.)</param>
        /// <param name="type">Asset type (hotel-logo, user-profile, etc.)</param>
        /// <param name="tenantId">Tenant ID</param>
        /// <param name="entityId">Entity ID (hotel, user, etc.)</param>
        /// <param name="fileName">File name</param>
        /// <returns>Full storage path</returns>
        public static string GenerateStoragePath(string category, string type, Guid tenantId, Guid? entityId = null, string? fileName = null)
        {
            var path = category switch
            {
                Categories.Tenant when type == Types.TenantLogo => string.Format(TenantPath, tenantId) + "/branding",
                Categories.Tenant when type == Types.TenantBanner => string.Format(TenantPath, tenantId) + "/branding",
                Categories.Tenant => string.Format(TenantPath, tenantId),

                Categories.Hotel when type == Types.HotelLogo => string.Format(HotelPath, tenantId, entityId) + "/logo",
                Categories.Hotel when type == Types.HotelBackground => string.Format(HotelPath, tenantId, entityId) + "/images",
                Categories.Hotel when type == Types.HotelGallery => string.Format(HotelPath, tenantId, entityId) + "/gallery",
                Categories.Hotel => string.Format(HotelPath, tenantId, entityId),

                Categories.User when type == Types.UserProfile => string.Format(UserPath, tenantId, entityId) + "/profile",
                Categories.User => string.Format(UserPath, tenantId, entityId),

                Categories.Restaurant when type == Types.MenuItem => string.Format(HotelPath, tenantId, entityId) + "/restaurant/menu",
                Categories.Restaurant when type == Types.MenuCategory => string.Format(HotelPath, tenantId, entityId) + "/restaurant/categories",
                Categories.Restaurant => string.Format(HotelPath, tenantId, entityId) + "/restaurant",

                Categories.Room when type == Types.RoomImage => string.Format(HotelPath, tenantId, GetHotelIdFromRoomEntity(entityId)) + $"/rooms/{entityId}",
                Categories.Room => string.Format(HotelPath, tenantId, GetHotelIdFromRoomEntity(entityId)) + $"/rooms/{entityId}",

                Categories.Service when type == Types.ServiceIcon => string.Format(HotelPath, tenantId, entityId) + "/services",
                Categories.Service => string.Format(HotelPath, tenantId, entityId) + "/services",

                Categories.Spa when type == Types.TreatmentPrimary => string.Format(HotelPath, tenantId, entityId) + "/spa/treatments",
                Categories.Spa when type == Types.TreatmentImage => string.Format(HotelPath, tenantId, entityId) + "/spa/treatments/images",
                Categories.Spa => string.Format(HotelPath, tenantId, entityId) + "/spa",

                Categories.System => PublicPath,
                _ => string.Format(TenantPath, tenantId)
            };

            return fileName != null ? $"{path}/{fileName}" : path;
        }

        /// <summary>
        /// Extract hotel ID from room entity ID (assuming room entities include hotel context)
        /// For now, we'll use the entityId directly - this may need adjustment based on your room entity structure
        /// </summary>
        private static Guid GetHotelIdFromRoomEntity(Guid? roomEntityId)
        {
            // TODO: Implement proper hotel ID extraction from room entity
            // This might need to be passed separately or extracted from the room entity
            return roomEntityId ?? Guid.Empty;
        }

    }

    /// <summary>
    /// Image variant size definitions
    /// </summary>
    public static class ImageVariants
    {
        public const string Thumbnail = "thumbnail";
        public const string Small = "small";
        public const string Medium = "medium";
        public const string Large = "large";

        public static readonly Dictionary<string, (int Width, int Height)> Sizes = new()
        {
            { Thumbnail, (150, 150) },
            { Small, (300, 300) },
            { Medium, (600, 600) },
            { Large, (1200, 1200) }
        };
    }
}