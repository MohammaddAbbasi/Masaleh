namespace Api.Services;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "MasalehApi";
    public string Audience { get; set; } = "MasalehFront";
    public int ExpirationMinutes { get; set; } = 1440;
}
