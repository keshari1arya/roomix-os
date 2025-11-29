using RoomixOS.Application.Auth.Response;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating PermissionResponse objects with valid defaults
/// </summary>
public class PermissionResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "TestPermission";
    private string? _description = "Test permission description";
    private string _action = "View";
    private string _resource = "TestResource";
    private DateTime _createdAt = DateTime.UtcNow;

    public PermissionResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public PermissionResponseBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public PermissionResponseBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public PermissionResponseBuilder WithAction(string action)
    {
        _action = action;
        return this;
    }

    public PermissionResponseBuilder WithResource(string resource)
    {
        _resource = resource;
        return this;
    }

    public PermissionResponseBuilder WithCreatedAt(DateTime createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public PermissionResponse Build()
    {
        return new PermissionResponse
        {
            Id = _id,
            Name = _name,
            Description = _description,
            Action = _action,
            Resource = _resource,
            CreatedAt = _createdAt
        };
    }

    /// <summary>
    /// Creates a view users permission
    /// </summary>
    public static PermissionResponse ViewUsersPermission() =>
        new PermissionResponseBuilder()
            .WithName("View_Users")
            .WithAction("View")
            .WithResource("Users")
            .WithDescription("Permission to view users")
            .Build();

    /// <summary>
    /// Creates a create users permission
    /// </summary>
    public static PermissionResponse CreateUsersPermission() =>
        new PermissionResponseBuilder()
            .WithName("Create_Users")
            .WithAction("Create")
            .WithResource("Users")
            .WithDescription("Permission to create users")
            .Build();

    /// <summary>
    /// Creates a list of default permissions
    /// </summary>
    public static List<PermissionResponse> DefaultPermissions() =>
        new List<PermissionResponse>
        {
            ViewUsersPermission(),
            CreateUsersPermission()
        };
}
