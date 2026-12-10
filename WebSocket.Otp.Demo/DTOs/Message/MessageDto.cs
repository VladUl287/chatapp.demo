using WebSocket.Otp.Demo.DTOs.User;

namespace WebSocket.Otp.Demo.DTOs.Message;

public sealed class MessageDto
{
    public required Guid Id { get; init; }
    public required string Content { get; init; }
    public required Guid UserId { get; init; }
    public UserDto? User { get; init; }
    public required Guid ChatId { get; init; }
    public required DateTime CreatedAt { get; init; }
}
