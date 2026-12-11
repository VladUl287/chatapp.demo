using Microsoft.AspNetCore.Identity;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;

namespace WebSocket.Otp.Demo.Jobs;

public class OnStartJob(IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        if (dbContext.Users.Any())
            return;

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        foreach (var i in Enumerable.Range(0, 3))
        {
            var user = new User
            {
                Name = $"guest{i}",
                Avatar = $"https://ui-avatars.com/api/?name=guest+{i}&size=35",
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = hasher.HashPassword(user, "guest");
            await dbContext.Users.AddAsync(user, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
