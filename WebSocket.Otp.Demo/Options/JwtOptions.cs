namespace WebSocket.Otp.Demo.Options;

public sealed class JwtOptions
{
    public static readonly string SectionName = "JwtOptions";

    public required string SecretKey { get; init; }
}
