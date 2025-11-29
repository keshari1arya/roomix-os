using RoomixOS.Application.Auth.Response;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating RoleSummaryResponse objects with valid defaults
/// </summary>
public class RoleSummaryResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "TestRole";
    private string? _description = "Test role description";
    private string? _hotelName = null;
    private bool _isActive = true;
    private bool _isSystemRole = false;
    private int _userCount = 0;
    private int _permissionCount = 0;
    private DateTime _createdAt = DateTime.UtcNow.AddDays(-30);

    public RoleSummaryResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public RoleSummaryResponseBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public RoleSummaryResponseBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public RoleSummaryResponseBuilder WithHotelName(string? hotelName)
    {
        _hotelName = hotelName;
        return this;
    }

    public RoleSummaryResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public RoleSummaryResponseBuilder WithIsSystemRole(bool isSystemRole)
    {
        _isSystemRole = isSystemRole;
        return this;
    }

    public RoleSummaryResponseBuilder WithUserCount(int userCount)
    {
        _userCount = userCount;
        return this;
    }

    public RoleSummaryResponseBuilder WithPermissionCount(int permissionCount)
    {
        _permissionCount = permissionCount;
        return this;
    }

    public RoleSummaryResponseBuilder WithCreatedAt(DateTime createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public RoleSummaryResponse Build()
    {
        return new RoleSummaryResponse
        {
            Id = _id,
            Name = _name,
            Description = _description,
            HotelName = _hotelName,
            IsActive = _isActive,
            IsSystemRole = _isSystemRole,
            UserCount = _userCount,
            PermissionCount = _permissionCount,
            CreatedAt = _createdAt
        };
    }

    /// <summary>
    /// Creates an admin role summary
    /// </summary>
    public static RoleSummaryResponse AdminRoleSummary() =>
        new RoleSummaryResponseBuilder()
            .WithName("Admin")
            .WithDescription("Administrator role")
            .WithIsSystemRole(true)
            .WithUserCount(2)
            .WithPermissionCount(10)
            .Build();

    /// <summary>
    /// Creates a manager role summary
    /// </summary>
    public static RoleSummaryResponse ManagerRoleSummary() =>
        new RoleSummaryResponseBuilder()
            .WithName("Manager")
            .WithDescription("Manager role")
            .WithUserCount(5)
            .WithPermissionCount(6)
            .Build();

    /// <summary>
    /// Creates a list of default role summaries
    /// </summary>
    public static List<RoleSummaryResponse> DefaultRoleSummaries() =>
        new List<RoleSummaryResponse>
        {
            AdminRoleSummary(),
            ManagerRoleSummary()
        };
}
