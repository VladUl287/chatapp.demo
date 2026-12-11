using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.DTOs.Chat;
using WebSocket.Otp.Demo.DTOs.User;
using WebSocket.Otp.Demo.Extensions;
using WebSockets.Otp.Abstractions.Attributes;
using WebSockets.Otp.Abstractions.Endpoints;

namespace WebSocket.Otp.Demo.Endpoints.Chats;

[WsEndpoint("chats/get")]
public sealed class GetChatsEndpoint(DatabaseContext dbContext) : WsEndpoint<GetChatsDto, List<ChatDto>>
{
    public override Task<List<ChatDto>> HandleAsync(GetChatsDto request, IEndpointContext context)
    {
        var userId = context.Context.User.GetUserId<Guid>();
        return dbContext.Chats
            .Where(c => c.ChatsUsers!.Any(a => a.UserId == userId))
            .Select(c => new ChatDto
            {
                Id = c.Id,
                Users = c.ChatsUsers!
                    .Select(a => new UserDto
                    {
                        Id = a.UserId,
                        Name = a.User!.Name
                    })
                    .ToList()
            })
            .ToListAsync(context.Token);
    }
}
