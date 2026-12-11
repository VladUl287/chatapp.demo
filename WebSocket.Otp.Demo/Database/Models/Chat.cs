namespace WebSocket.Otp.Demo.Database.Models;

public sealed class Chat
{
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public IEnumerable<ChatUser>? ChatsUsers { get; init; }
}
