using RoomixOS.Application.Auth.Response;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating UserResponse objects with valid defaults
/// </summary>
public class UserResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _firstName = "John";
    private string _lastName = "Doe";
    private string _email = "john.doe@example.com";
    private string? _phoneNumber = "+1-555-0123";
    private string? _department = "Management";
    private bool _isActive = true;
    private bool _emailVerified = true;
    private Guid? _tenantId = Guid.NewGuid();
    private Guid? _hotelId = null;
    private DateTime? _lastLoginAt = DateTime.UtcNow.AddHours(-2);
    private DateTime _createdAt = DateTime.UtcNow.AddDays(-30);
    private List<RoleResponse> _roles = new();

    public UserResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public UserResponseBuilder WithFirstName(string firstName)
    {
        _firstName = firstName;
        return this;
    }

    public UserResponseBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    public UserResponseBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public UserResponseBuilder WithPhoneNumber(string? phoneNumber)
    {
        _phoneNumber = phoneNumber;
        return this;
    }

    public UserResponseBuilder WithDepartment(string? department)
    {
        _department = department;
        return this;
    }

    public UserResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public UserResponseBuilder WithEmailVerified(bool emailVerified)
    {
        _emailVerified = emailVerified;
        return this;
    }

    public UserResponseBuilder WithTenantId(Guid? tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    public UserResponseBuilder WithHotelId(Guid? hotelId)
    {
        _hotelId = hotelId;
        return this;
    }

    public UserResponseBuilder WithLastLoginAt(DateTime? lastLoginAt)
    {
        _lastLoginAt = lastLoginAt;
        return this;
    }

    public UserResponseBuilder WithCreatedAt(DateTime createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public UserResponseBuilder WithRoles(List<RoleResponse> roles)
    {
        _roles = roles;
        return this;
    }

    public UserResponseBuilder WithDefaultRoles()
    {
        _roles = RoleResponseBuilder.DefaultRoles();
        return this;
    }

    public UserResponseBuilder WithAdminRole()
    {
        _roles = new List<RoleResponse> { RoleResponseBuilder.AdminRole() };
        return this;
    }

    public UserResponse Build()
    {
        return new UserResponse
        {
            Id = _id,
            FirstName = _firstName,
            LastName = _lastName,
            Email = _email,
            PhoneNumber = _phoneNumber,
            Department = _department,
            IsActive = _isActive,
            EmailVerified = _emailVerified,
            TenantId = _tenantId,
            HotelId = _hotelId,
            LastLoginAt = _lastLoginAt,
            CreatedAt = _createdAt,
            Roles = _roles
        };
    }

    /// <summary>
    /// Creates an admin user
    /// </summary>
    public static UserResponse AdminUser() =>
        new UserResponseBuilder()
            .WithFirstName("Admin")
            .WithLastName("User")
            .WithEmail("admin@testhotel.com")
            .WithDepartment("Management")
            .WithAdminRole()
            .Build();

    /// <summary>
    /// Creates a manager user
    /// </summary>
    public static UserResponse ManagerUser() =>
        new UserResponseBuilder()
            .WithFirstName("Manager")
            .WithLastName("Smith")
            .WithEmail("manager@testhotel.com")
            .WithDepartment("Operations")
            .WithRoles(new List<RoleResponse> { RoleResponseBuilder.ManagerRole() })
            .Build();

    /// <summary>
    /// Creates a regular user
    /// </summary>
    public static UserResponse RegularUser() =>
        new UserResponseBuilder()
            .WithFirstName("Employee")
            .WithLastName("Johnson")
            .WithEmail("employee@testhotel.com")
            .WithDepartment("Front Desk")
            .WithRoles(new List<RoleResponse>())
            .Build();

    /// <summary>
    /// Creates a user with unverified email
    /// </summary>
    public static UserResponse UnverifiedUser() =>
        new UserResponseBuilder()
            .WithFirstName("New")
            .WithLastName("User")
            .WithEmail("new.user@testhotel.com")
            .WithEmailVerified(false)
            .WithLastLoginAt(null)
            .WithRoles(new List<RoleResponse>())
            .Build();

    /// <summary>
    /// Creates a list of default users
    /// </summary>
    public static List<UserResponse> DefaultUsers() =>
        new List<UserResponse>
        {
            AdminUser(),
            ManagerUser(),
            RegularUser()
        };
}
