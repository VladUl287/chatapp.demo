using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;
using WebSocket.Otp.Demo.Extensions;
using WebSocket.Otp.Demo.Jobs;
using WebSocket.Otp.Demo.Options;
using WebSockets.Otp.Core.Extensions;
using WebSockets.Otp.Core.Middleware;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();

    var jwtOptionsSection = builder.Configuration.GetSection(JwtOptions.SectionName);
    builder.Services.Configure<JwtOptions>(jwtOptionsSection);

    builder.Services.AddDbContext<DatabaseContext>(options =>
    {
        options.UseInMemoryDatabase("db2");
    });

    builder.Services.AddCors();

    builder.Services.AddHostedService<OnStartJob>();

    builder.Services.AddAuthorization();

    var jwtOptions = jwtOptionsSection.Get<JwtOptions>()!;
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                ValidateIssuer = false,
                ValidateAudience = false,
                RoleClaimType = ClaimTypes.Role
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];

                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.Equals("/ws"))
                        context.Token = accessToken;

                    return Task.CompletedTask;
                }
            };
        });

    builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

    builder.Services.AddWsEndpoints();
}

var app = builder.Build();
{
    app.UseCors(c =>
    {
        c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });

    app.MapGet("/health", () => "ok");

    app.MapControllers();

    app.MapWsEndpoints("/ws",
        (opt) =>
        {
            opt.AuthorizationData = [new AuthorizeAttribute() { AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme }];

            opt.OnConnected = async (context) =>
            {
                var userId = context.Context.User.GetRawUserId() ??
                    throw new NullReferenceException();

                await context.Manager.AddToGroup(userId, context.Connection.Id, default);
            };
            opt.OnDisconnected = async (context) =>
            {
                var userId = context.Context.User.GetRawUserId() ??
                    throw new NullReferenceException();

                await context.Manager.RemoveFromGroup(userId, context.Connection.Id, default);
            };
        }); 

    app.Run();
}
