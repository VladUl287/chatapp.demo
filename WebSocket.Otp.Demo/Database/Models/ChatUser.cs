using Microsoft.EntityFrameworkCore;

namespace WebSocket.Otp.Demo.Database.Models;

[PrimaryKey(nameof(UserId), nameof(ChatId))]
public sealed class ChatUser
{
    public required Guid UserId { get; init; }
    public User? User { get; init; }
    public required Guid ChatId { get; init; }
    public Chat? Chat { get; init; }

    public required string Name { get; init; }
}
