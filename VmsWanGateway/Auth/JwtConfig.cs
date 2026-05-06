namespace VmsWanGateway.Auth;

public class JwtConfig
{
    public string Secret { get; set; } = "";
    public string Issuer { get; set; } = "VmsWanGateway";
    public string Audience { get; set; } = "VmsRemoteClient";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}
