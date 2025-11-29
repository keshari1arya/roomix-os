namespace RoomixOS.Application.GuestExperience.Response;

public sealed record GuestStayWindowResponse
{
    public DateTime CheckInDate { get; init; }
    public DateTime CheckOutDate { get; init; }
}


