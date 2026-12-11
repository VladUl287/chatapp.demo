namespace WebSocket.Otp.Demo.DTOs.User;

public sealed class UserDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Avatar { get; init; }
}
