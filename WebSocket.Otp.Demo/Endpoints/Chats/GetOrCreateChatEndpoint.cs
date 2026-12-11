using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;
using WebSocket.Otp.Demo.DTOs.Chat;
using WebSocket.Otp.Demo.DTOs.User;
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
        var currentId = context.Context.User.GetUserId<Guid>();

        var existingChat = await dbContext.Chats
            .Where(c => c.ChatsUsers!.Any(cu => cu.UserId == requestetId) && c.ChatsUsers!.Any(cu => cu.UserId == currentId))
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
            .FirstOrDefaultAsync(token);
        if (existingChat is not null)
            return existingChat;

        var requestedUser = await dbContext.Users.FindAsync(requestetId) ??
            throw new WsException($"User with id {requestetId} not found");
        var currentUser = await dbContext.Users.FindAsync(currentId) ??
            throw new WsException($"User with id {currentId} not found");

        var chat = new Chat()
        {
            CreatedAt = DateTime.UtcNow
        };
        await dbContext.Chats.AddAsync(chat, token);
        await dbContext.ChatsUsers.AddRangeAsync(
            new ChatUser
            {
                ChatId = chat.Id,
                UserId = currentId
            },
            new ChatUser
            {
                ChatId = chat.Id,
                UserId = requestetId,
            }
        );
        await dbContext.SaveChangesAsync(token);

        var result = new ChatDto
        {
            Id = chat.Id,
            Users = [
                new UserDto {
                    Id = currentUser.Id,
                    Name = currentUser.Name
                },
                new UserDto {
                    Id = requestedUser.Id,
                    Name = requestedUser.Name
                },
            ]
        };

        await context.Send
            .Group(currentId.ToString())
            .Group(requestetId.ToString())
            .Except(context.Connection.Id)
            .SendAsync("chats/created", result, token);

        return result;
    }
}
