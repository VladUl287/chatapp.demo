namespace WebSocket.Otp.Demo.DTOs.User;

public sealed class GetUsersDto
{
    public bool HasCommonChat { get; init; }
    public int Count { get; init; }
    public int Skip { get; init; }
}
