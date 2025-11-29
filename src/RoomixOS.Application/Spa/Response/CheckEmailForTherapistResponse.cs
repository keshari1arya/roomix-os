namespace RoomixOS.Application.Spa.Response;

/// <summary>
/// Response for checking if an email has a user and therapist record
/// </summary>
public sealed record CheckEmailForTherapistResponse
{
    public bool UserExists { get; init; }
    public bool HasTherapistRecord { get; init; }
    public Guid? UserId { get; init; } // Only needed when UserExists=true and HasTherapistRecord=false
}

