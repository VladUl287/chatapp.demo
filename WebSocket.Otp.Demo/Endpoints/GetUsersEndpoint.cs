using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.DTOs.User;
using WebSocket.Otp.Demo.Extensions;
using WebSockets.Otp.Abstractions.Attributes;
using WebSockets.Otp.Abstractions.Endpoints;

namespace WebSocket.Otp.Demo.Endpoints;

[WsEndpoint("users/get")]
public sealed class GetUsersEndpoint(DatabaseContext dbContext) : WsEndpoint<GetUsersDto, List<UserDto>>
{
    public override Task<List<UserDto>> HandleAsync(GetUsersDto request, IEndpointContext context)
    {
        var currentId = context.Context.User.GetUserId<Guid>();

        var query = dbContext.Users.AsQueryable()
            .Where(c => c.Id != currentId);

        if (request.HasCommonChat)
        {
            query = query.Where(u => u.ChatsUsers!.Any(cu =>
                cu.Chat!.ChatsUsers!.Any(otherCu => otherCu.UserId == currentId)));
        }
        else
        {
            query = query.Where(u => !u.ChatsUsers!.Any(cu =>
                cu.Chat!.ChatsUsers!.Any(otherCu => otherCu.UserId == currentId)));
        }

        return query
            .OrderByDescending(c => c.CreatedAt)
            .Skip(request.Skip)
            .Take(request.Count)
            .Select(c => new UserDto
            {
                Id = c.Id,
                Name = c.Name,
                Avatar = c.Avatar
            })
            .ToListAsync();
    }
}
