using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Extensions;
using WebSockets.Otp.Abstractions.Attributes;
using WebSockets.Otp.Abstractions.Endpoints;
using WebSockets.Otp.Abstractions.Exceptions;

namespace WebSocket.Otp.Demo.Endpoints.Messages;

[WsEndpoint("messages/typing")]
public sealed class TypingMessageEndpoint(DatabaseContext dbContext) : WsEndpoint<Guid>
{
    public override async Task HandleAsync(Guid chatId, IEndpointContext context)
    {
        var userId = context.Context.User.GetUserId<Guid>();

        if (!await dbContext.ChatsUsers.AnyAsync(c => c.ChatId == chatId && c.UserId == userId))
            throw new WsException("User not in chat");

        var user = await dbContext.Users
            .Select(c => new { c.Id, c.Name })
            .FirstOrDefaultAsync(c => c.Id == userId) ??
                throw new WsException("User not found");

        var usersIds = await dbContext.ChatsUsers
            .Where(c => c.ChatId == chatId && c.UserId != userId)
            .Select(c => c.UserId.ToString())
            .ToListAsync();

        await context.Send
            .Group(usersIds)
            .SendAsync("chat/typing", new { ChatId = chatId, User = user });
    }
}
