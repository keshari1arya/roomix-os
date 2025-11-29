using RoomixOS.Application.Auth.Response;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating RoleResponse objects with valid defaults
/// </summary>
public class RoleResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "TestRole";
    private string? _description = "Test role description";
    private Guid _tenantId = Guid.NewGuid();
    private bool _isActive = true;
    private DateTime _createdAt = DateTime.UtcNow;
    private List<PermissionResponse> _permissions = new();

    public RoleResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public RoleResponseBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public RoleResponseBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public RoleResponseBuilder WithTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    public RoleResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public RoleResponseBuilder WithCreatedAt(DateTime createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public RoleResponseBuilder WithPermissions(List<PermissionResponse> permissions)
    {
        _permissions = permissions;
        return this;
    }

    public RoleResponseBuilder WithDefaultPermissions()
    {
        _permissions = new List<PermissionResponse>
        {
            new PermissionResponseBuilder().WithName("View_Users").Build(),
            new PermissionResponseBuilder().WithName("Create_Users").Build()
        };
        return this;
    }

    public RoleResponse Build()
    {
        return new RoleResponse
        {
            Id = _id,
            Name = _name,
            Description = _description,
            IsActive = _isActive,
            CreatedAt = _createdAt,
            Permissions = _permissions
        };
    }

    /// <summary>
    /// Creates an admin role with default permissions
    /// </summary>
    public static RoleResponse AdminRole() =>
        new RoleResponseBuilder()
            .WithName("Admin")
            .WithDescription("Administrator role")
            .WithDefaultPermissions()
            .Build();

    /// <summary>
    /// Creates a manager role with limited permissions
    /// </summary>
    public static RoleResponse ManagerRole() =>
        new RoleResponseBuilder()
            .WithName("Manager")
            .WithDescription("Manager role")
            .WithPermissions(new List<PermissionResponse>
            {
                new PermissionResponseBuilder().WithName("View_Users").Build()
            })
            .Build();

    /// <summary>
    /// Creates a list of default roles
    /// </summary>
    public static List<RoleResponse> DefaultRoles() =>
        new List<RoleResponse>
        {
            AdminRole(),
            ManagerRole()
        };
}
