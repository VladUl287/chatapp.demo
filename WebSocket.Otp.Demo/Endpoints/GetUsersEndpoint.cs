using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.DTOs.User;
using WebSockets.Otp.Abstractions.Endpoints;

namespace WebSocket.Otp.Demo.Endpoints;

public sealed class GetUsersEndpoint(DatabaseContext dbContext) : WsEndpoint<GetUsersDto, List<UserDto>>
{
    public override Task<List<UserDto>> HandleAsync(GetUsersDto request, IEndpointContext context)
    {
        return dbContext.Users
            .OrderByDescending(c => c.CreatedAt)
            .Skip(request.Skip)
            .Take(request.Count)
            .Select(c => new UserDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();
    }
}
