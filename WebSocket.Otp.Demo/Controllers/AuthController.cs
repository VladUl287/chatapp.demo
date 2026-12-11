using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebSocket.Otp.Demo.Database;
using WebSocket.Otp.Demo.Database.Models;
using WebSocket.Otp.Demo.DTOs.User;
using WebSocket.Otp.Demo.Options;

namespace WebSocket.Otp.Demo.Controllers;

[Route("[controller]/[action]")]
public class AuthController(DatabaseContext dbContext, IOptions<JwtOptions> jwtOptions, IPasswordHasher<User> hasher) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var exists = await dbContext.Users.AnyAsync(u => u.Name == request.Email);
        if (exists)
            throw new InvalidOperationException("Username already taken.");

        var user = new User
        {
            Name = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = hasher.HashPassword(user, request.Password);

        await dbContext.Users.AddAsync(user);
        await dbContext.SaveChangesAsync();

        return Created();
    }

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await dbContext.Users
           .AsNoTracking()
           .FirstOrDefaultAsync(u => u.Name == request.Email);

        if (user is null)
            return BadRequest();

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash!, request.Password);

        if (result == PasswordVerificationResult.Failed)
            return BadRequest();

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(jwtOptions.Value.SecretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier.ToString(), user.Id.ToString()),
                new Claim(ClaimTypes.Name.ToString(), user.Name)
            ]),
            Expires = DateTime.UtcNow.AddDays(10),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return Ok(new
        {
            User = new UserDto
            {
                Id = user.Id,
                Name = user.Name
            },
            Token = tokenHandler.WriteToken(token)
        });
    }
}
