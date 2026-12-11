namespace WebSocket.Otp.Demo.Database.Models;

public sealed class User
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Avatar { get; init; }
    public string? PasswordHash { get; set; }
    public required DateTime CreatedAt { get; init; }
    public IEnumerable<ChatUser>? ChatsUsers { get; init; }
}
