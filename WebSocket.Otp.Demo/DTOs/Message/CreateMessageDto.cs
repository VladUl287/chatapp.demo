namespace WebSocket.Otp.Demo.DTOs.Message;

public sealed class CreateMessageDto
{
    public required Guid ChatId { get; init; }
    public required string Content { get; init; }
}
