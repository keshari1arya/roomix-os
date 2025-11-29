using RoomixOS.Application.Auth.Response;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating UserSummaryResponse objects with valid defaults
/// </summary>
public class UserSummaryResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _email = "john.doe@example.com";
    private string _firstName = "John";
    private string _lastName = "Doe";
    private bool _isActive = true;
    private DateTime _assignedAt = DateTime.UtcNow.AddDays(-30);

    public UserSummaryResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public UserSummaryResponseBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public UserSummaryResponseBuilder WithFirstName(string firstName)
    {
        _firstName = firstName;
        return this;
    }

    public UserSummaryResponseBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    public UserSummaryResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public UserSummaryResponseBuilder WithAssignedAt(DateTime assignedAt)
    {
        _assignedAt = assignedAt;
        return this;
    }

    public UserSummaryResponse Build()
    {
        return new UserSummaryResponse
        {
            Id = _id,
            Email = _email,
            FirstName = _firstName,
            LastName = _lastName,
            IsActive = _isActive,
            AssignedAt = _assignedAt
        };
    }

    /// <summary>
    /// Creates an admin user summary
    /// </summary>
    public static UserSummaryResponse AdminUserSummary() =>
        new UserSummaryResponseBuilder()
            .WithFirstName("Admin")
            .WithLastName("User")
            .WithEmail("admin@testhotel.com")
            .Build();

    /// <summary>
    /// Creates a manager user summary
    /// </summary>
    public static UserSummaryResponse ManagerUserSummary() =>
        new UserSummaryResponseBuilder()
            .WithFirstName("Manager")
            .WithLastName("Smith")
            .WithEmail("manager@testhotel.com")
            .Build();

    /// <summary>
    /// Creates a regular user summary
    /// </summary>
    public static UserSummaryResponse RegularUserSummary() =>
        new UserSummaryResponseBuilder()
            .WithFirstName("Employee")
            .WithLastName("Johnson")
            .WithEmail("employee@testhotel.com")
            .Build();

    /// <summary>
    /// Creates a list of default user summaries
    /// </summary>
    public static List<UserSummaryResponse> DefaultUserSummaries() =>
        new List<UserSummaryResponse>
        {
            AdminUserSummary(),
            ManagerUserSummary(),
            RegularUserSummary()
        };
}
