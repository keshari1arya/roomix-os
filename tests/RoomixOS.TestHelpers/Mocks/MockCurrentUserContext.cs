using RoomixOS.Application.Abstractions;

namespace RoomixOS.TestHelpers.Mocks;

/// <summary>
/// Mock implementation of ICurrentUserContext for testing
/// </summary>
public class MockCurrentUserContext : ICurrentUserContext
{
    private Guid _userId;
    private string _email;
    private string _firstName;
    private string _lastName;
    private Guid _tenantId;
    private Guid? _hotelId;
    private List<string> _roles = new();
    private List<string> _permissions = new();
    private bool _isAuthenticated;

    public MockCurrentUserContext()
    {
        // Default test values
        _userId = Guid.NewGuid();
        _email = "test@company.com";
        _firstName = "Test";
        _lastName = "User";
        _tenantId = Guid.NewGuid();
        _hotelId = Guid.NewGuid();
        _isAuthenticated = true;
        _roles = new List<string> { "Staff" };
        _permissions = new List<string> { "Users.Read", "Users.Write" };
    }

    public Guid UserId => _userId;
    public string Email => _email;
    public string FirstName => _firstName;
    public string LastName => _lastName;
    public string FullName => $"{_firstName} {_lastName}";
    public Guid TenantId => _tenantId;
    public Guid? HotelId => _hotelId;
    public IEnumerable<string> Roles => _roles;
    public bool IsAuthenticated => _isAuthenticated;

    /// <summary>
    /// Gets permissions asynchronously (for testing, returns the same as synchronous property)
    /// </summary>
    public Task<IEnumerable<string>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IEnumerable<string>>(_permissions);
    }

    /// <summary>
    /// Sets the current user ID
    /// </summary>
    public MockCurrentUserContext SetUserId(Guid userId)
    {
        _userId = userId;
        return this;
    }

    /// <summary>
    /// Sets the current user email
    /// </summary>
    public MockCurrentUserContext SetUserEmail(string email)
    {
        _email = email;
        return this;
    }

    /// <summary>
    /// Sets the user first name
    /// </summary>
    public MockCurrentUserContext SetFirstName(string firstName)
    {
        _firstName = firstName;
        return this;
    }

    /// <summary>
    /// Sets the user last name
    /// </summary>
    public MockCurrentUserContext SetLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    /// <summary>
    /// Sets the current tenant ID
    /// </summary>
    public MockCurrentUserContext SetTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    /// <summary>
    /// Sets the current hotel ID
    /// </summary>
    public MockCurrentUserContext SetHotelId(Guid? hotelId)
    {
        _hotelId = hotelId;
        return this;
    }

    /// <summary>
    /// Sets the user roles
    /// </summary>
    public MockCurrentUserContext SetRoles(params string[] roles)
    {
        _roles = new List<string>(roles);
        return this;
    }

    /// <summary>
    /// Adds a role to the user
    /// </summary>
    public MockCurrentUserContext AddRole(string role)
    {
        if (!_roles.Contains(role))
        {
            _roles.Add(role);
        }
        return this;
    }

    /// <summary>
    /// Sets the user permissions
    /// </summary>
    public MockCurrentUserContext SetPermissions(params string[] permissions)
    {
        _permissions = new List<string>(permissions);
        return this;
    }

    /// <summary>
    /// Adds a permission to the user
    /// </summary>
    public MockCurrentUserContext AddPermission(string permission)
    {
        if (!_permissions.Contains(permission))
        {
            _permissions.Add(permission);
        }
        return this;
    }

    /// <summary>
    /// Sets the authentication status
    /// </summary>
    public MockCurrentUserContext SetAuthenticated(bool isAuthenticated)
    {
        _isAuthenticated = isAuthenticated;
        return this;
    }

    /// <summary>
    /// Configures the mock as an administrator user
    /// </summary>
    public MockCurrentUserContext AsAdministrator()
    {
        _roles = new List<string> { "Administrator" };
        _permissions = new List<string>
        {
            "Users.Read", "Users.Write", "Users.Delete",
            "Roles.Read", "Roles.Write", "Roles.Delete",
            "Hotels.Read", "Hotels.Write", "Hotels.Delete",
            "Tenants.Read", "Tenants.Write", "Tenants.Delete"
        };
        return this;
    }

    /// <summary>
    /// Configures the mock as a staff user
    /// </summary>
    public MockCurrentUserContext AsStaff()
    {
        _roles = new List<string> { "Staff" };
        _permissions = new List<string>
        {
            "Users.Read",
            "Hotels.Read",
            "GuestExperience.Read", "GuestExperience.Write"
        };
        return this;
    }

    /// <summary>
    /// Configures the mock as a guest user
    /// </summary>
    public MockCurrentUserContext AsGuest()
    {
        _roles = new List<string> { "Guest" };
        _permissions = new List<string>
        {
            "GuestExperience.Read"
        };
        return this;
    }

    /// <summary>
    /// Configures the mock as an unauthenticated user
    /// </summary>
    public MockCurrentUserContext AsUnauthenticated()
    {
        _userId = Guid.Empty;
        _email = string.Empty;
        _firstName = string.Empty;
        _lastName = string.Empty;
        _tenantId = Guid.Empty;
        _hotelId = null;
        _roles = new List<string>();
        _permissions = new List<string>();
        _isAuthenticated = false;
        return this;
    }

    /// <summary>
    /// Configures the mock for a specific tenant
    /// </summary>
    public MockCurrentUserContext ForTenant(Guid tenantId, Guid? hotelId = null)
    {
        _tenantId = tenantId;
        _hotelId = hotelId;
        return this;
    }

    /// <summary>
    /// Resets the mock to default values
    /// </summary>
    public MockCurrentUserContext Reset()
    {
        _userId = Guid.NewGuid();
        _email = "test@company.com";
        _firstName = "Test";
        _lastName = "User";
        _tenantId = Guid.NewGuid();
        _hotelId = Guid.NewGuid();
        _isAuthenticated = true;
        _roles = new List<string> { "Staff" };
        _permissions = new List<string> { "Users.Read", "Users.Write" };
        return this;
    }

    /// <summary>
    /// Checks if the user has a specific role
    /// </summary>
    public bool HasRole(string role)
    {
        return _roles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks if the user has any of the specified roles
    /// </summary>
    public bool HasAnyRole(params string[] roles)
    {
        return roles.Any(role => _roles.Contains(role, StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Checks if the user has a specific permission (for testing)
    /// </summary>
    public bool HasPermission(string permission)
    {
        return _permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Creates a factory method for creating mock instances
    /// </summary>
    public static MockCurrentUserContext CreateDefault()
    {
        return new MockCurrentUserContext();
    }

    /// <summary>
    /// Creates an administrator mock
    /// </summary>
    public static MockCurrentUserContext CreateAdministrator()
    {
        return new MockCurrentUserContext().AsAdministrator();
    }

    /// <summary>
    /// Creates a staff mock
    /// </summary>
    public static MockCurrentUserContext CreateStaff()
    {
        return new MockCurrentUserContext().AsStaff();
    }

    /// <summary>
    /// Creates a guest mock
    /// </summary>
    public static MockCurrentUserContext CreateGuest()
    {
        return new MockCurrentUserContext().AsGuest();
    }

    /// <summary>
    /// Creates an unauthenticated mock
    /// </summary>
    public static MockCurrentUserContext CreateUnauthenticated()
    {
        return new MockCurrentUserContext().AsUnauthenticated();
    }
}
