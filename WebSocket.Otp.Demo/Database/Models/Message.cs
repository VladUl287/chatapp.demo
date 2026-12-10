namespace WebSocket.Otp.Demo.Database.Models;

public sealed class Message
{
    public Guid Id { get; init; }
    public required string Content { get; init; }

    public Guid UserId { get; init; }
    public User? User { get; init; }

    public Guid ChatId { get; init; }
    public Chat? Chat { get; init; }

    public DateTime CreatedAt { get; init; }
}
