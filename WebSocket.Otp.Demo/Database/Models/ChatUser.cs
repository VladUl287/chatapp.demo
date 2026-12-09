namespace WebSocket.Otp.Demo.Database.Models;

public sealed class ChatUser
{
    public required Guid UserId { get; init; }
    public required Guid ChatId { get; init; }
    public required string Name { get; init; }
}
