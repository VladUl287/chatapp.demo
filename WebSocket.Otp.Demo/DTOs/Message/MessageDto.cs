namespace WebSocket.Otp.Demo.DTOs.Message;

public sealed class MessageDto
{
    public required Guid Id { get; init; }
    public required string Content { get; init; }
    public required Guid UserId { get; init; }
    public required Guid ChatId { get; init; }
}
