namespace RoomixOS.Application.Transport.Requests.Admin;

/// <summary>
/// Request to assign a driver to a transport request
/// </summary>
public sealed record AssignDriverRequest
{
    /// <summary>
    /// User ID of the driver to assign
    /// </summary>
    public required Guid DriverUserId { get; init; }
}
