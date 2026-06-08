namespace TodoApi.Helpers;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 60;
}
