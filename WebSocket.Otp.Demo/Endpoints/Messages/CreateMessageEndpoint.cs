using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;
using WebSocket.Otp.Demo.DTOs.Message;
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

        if (await dbContext.Users.AnyAsync(c => c.Id != currentId))
            throw new WsException($"User with id {currentId} not found");

        if (await dbContext.Chats.AnyAsync(c => c.Id != request.ChatId))
            throw new WsException($"Chat with id {request.ChatId} not found");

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
            Content = message.Content,
            CreatedAt = message.CreatedAt
        };

        await context.Send.SendAsync("message/created", result, token);

        return result;
    }
}
