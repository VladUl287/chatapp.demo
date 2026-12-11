using WebSocket.Otp.Demo.DTOs.User;

namespace WebSocket.Otp.Demo.DTOs.Chat;

public sealed class ChatDto
{
    public required Guid Id { get; init; }
    public required IReadOnlyList<UserDto> Users { get; init; }
}
