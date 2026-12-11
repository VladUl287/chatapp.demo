using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.DTOs.Message;
using WebSocket.Otp.Demo.DTOs.User;
using WebSocket.Otp.Demo.Extensions;
using WebSockets.Otp.Abstractions.Attributes;
using WebSockets.Otp.Abstractions.Endpoints;

namespace WebSocket.Otp.Demo.Endpoints.Messages;

[WsEndpoint("messages/get")]
public sealed class GetMessagesEndpoint(DatabaseContext dbContext) : WsEndpoint<GetMessageRequestDto, List<MessageDto>>
{
    public override Task<List<MessageDto>> HandleAsync(GetMessageRequestDto request, IEndpointContext context)
    {
        var userId = context.Context.User.GetUserId<Guid>();
        return dbContext.Messages
            .Where(c => c.ChatId == request.ChatId && c.Chat!.ChatsUsers!.Any(c => c.UserId == userId))
            .OrderBy(c => c.CreatedAt)
            .Skip(request.Skip)
            .Take(request.Count)
            .Select(c => new MessageDto
            {
                Id = c.Id,
                Content = c.Content,
                UserId = c.UserId,
                ChatId = c.ChatId,
                User = new UserDto
                {
                    Id = c.UserId,
                    Name = c.User!.Name
                },
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }
}
