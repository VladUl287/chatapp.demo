using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;
using WebSocket.Otp.Demo.DTOs.Chat;
using WebSocket.Otp.Demo.Extensions;
using WebSockets.Otp.Abstractions.Attributes;
using WebSockets.Otp.Abstractions.Endpoints;
using WebSockets.Otp.Abstractions.Exceptions;

namespace WebSocket.Otp.Demo.Endpoints.Chats;

[WsEndpoint("chats/getOrCreate")]
public sealed class GetOrCreateChatEndpoint(DatabaseContext dbContext) : WsEndpoint<CreateChatDto, ChatDto>
{
    public override async Task<ChatDto> HandleAsync(CreateChatDto request, IEndpointContext context)
    {
        var token = context.Token;
        var requestetId = request.UserId;

        var requestedUser = await dbContext.Users
            .FirstOrDefaultAsync(c => c.Id == requestetId, token) ??
                throw new WsException($"User with id {requestetId} not found");

        var currentId = context.Context.User.GetUserId<Guid>();
        var currentUser = await dbContext.Users.FindAsync(currentId) ??
            throw new WsException($"User with id {currentId} not found");

        var existingChat = await dbContext.Chats
            .Where(c => c.ChatsUsers!.Any(cu => cu.UserId == requestetId) && c.ChatsUsers!.Any(cu => cu.UserId == currentId))
            .Select(c => new ChatDto
            {
                Id = c.Id,
                Name = c.ChatsUsers!
                    .Where(cu => cu.UserId == requestetId)
                    .Select(cu => cu.Name)
                    .First()
            })
            .FirstOrDefaultAsync();
        if (existingChat is not null)
            return existingChat;

        var chat = new Chat()
        {
            CreatedAt = DateTime.UtcNow
        };
        await dbContext.Chats.AddAsync(chat, token);
        await dbContext.ChatsUsers.AddRangeAsync(
            new ChatUser
            {
                ChatId = chat.Id,
                UserId = currentId,
                Name = requestedUser.Name
            },
            new ChatUser
            {
                ChatId = chat.Id,
                UserId = requestetId,
                Name = currentUser.Name
            }
        );
        await dbContext.SaveChangesAsync(token);

        var result = new ChatDto
        {
            Id = chat.Id,
            Name = requestedUser.Name
        };

        await context.Send
            .Group(requestetId.ToString())
            .Group(currentId.ToString())
            .Except(context.Connection.Id)
            .SendAsync("chat/created", result, token);

        return result;
    }
}
