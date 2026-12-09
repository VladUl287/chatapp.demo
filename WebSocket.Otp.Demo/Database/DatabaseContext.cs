using Microsoft.EntityFrameworkCore;
using WebSocket.Otp.Demo.Database.Models;

namespace WebSocket.Otp.Demo.Database;

public sealed class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Chat> Chats => Set<Chat>();
    public DbSet<ChatUser> ChatsUsers => Set<ChatUser>();
    public DbSet<Message> Messages => Set<Message>();
}
