using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;
using WebSocket.Otp.Demo.DTOs.Message;
using WebSocket.Otp.Demo.DTOs.User;
using WebSocket.Otp.Demo.Extensions;
using WebSockets.Otp.Abstractions.Attributes;
using WebSockets.Otp.Abstractions.Endpoints;
using WebSockets.Otp.Abstractions.Exceptions;

namespace WebSocket.Otp.Demo.Endpoints.Messages;

[WsEndpoint("messages/create")]
public sealed class CreateMessageEndpoint(DatabaseContext dbContext) : WsEndpoint<CreateMessageDto, MessageDto>
{
    public override async Task<MessageDto> HandleAsync(CreateMessageDto request, IEndpointContext context)
    {
        var token = context.Token;
        var currentId = context.Context.User.GetUserId<Guid>();

        var user = await dbContext.Users.FirstOrDefaultAsync(c => c.Id == currentId);
        if (user is null)
            throw new WsException($"User with id {currentId} not found");

        if (!await dbContext.Chats.AnyAsync(c => c.Id == request.ChatId))
            throw new WsException($"Chat with id {request.ChatId} not found");

        if (!await dbContext.ChatsUsers.AnyAsync(c => c.ChatId == request.ChatId && c.UserId == currentId))
            throw new WsException("User not in chat");

        var message = new Message
        {
            ChatId = request.ChatId,
            UserId = currentId,
            Content = request.Content,
            CreatedAt = DateTime.UtcNow
        };
        await dbContext.Messages.AddAsync(message, token);
        await dbContext.SaveChangesAsync(token);

        var result = new MessageDto
        {
            Id = message.Id,
            ChatId = message.ChatId,
            UserId = message.UserId,
            User = new UserDto
            {
                Id = user.Id,
                Name = user.Name
            },
            Content = message.Content,
            CreatedAt = message.CreatedAt
        };

        var usersIds = await dbContext.ChatsUsers
            .Where(c => c.ChatId == request.ChatId)
            .Select(c => c.UserId.ToString())
            .ToListAsync(token);

        await context.Send
            .Group(usersIds)
            .Except(context.Connection.Id)
            .SendAsync("message/created", result, token);

        return result;
    }
}
