namespace WebSocket.Otp.Demo.DTOs.Message;

public sealed class GetMessageRequestDto
{
    public Guid ChatId { get; init; }
    public int Count { get; init; }
    public int Skip { get; init; }
}
