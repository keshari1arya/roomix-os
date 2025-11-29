namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for user summary
/// </summary>
public sealed record UserSummaryResponse
{
    /// <summary>
    /// User ID
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// User email
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// User first name
    /// </summary>
    public required string FirstName { get; init; }

    /// <summary>
    /// User last name
    /// </summary>
    public required string LastName { get; init; }

    /// <summary>
    /// Full name
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Whether the user is active
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// When the role was assigned to this user
    /// </summary>
    public DateTime AssignedAt { get; init; }
}
