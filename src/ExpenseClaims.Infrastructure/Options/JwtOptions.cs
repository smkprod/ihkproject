namespace ExpenseClaims.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "ExpenseClaims";
    public string Audience { get; set; } = "ExpenseClaims.Client";
    public string SecretKey { get; set; } = "ReplaceThisSecretKeyForDevelopmentOnly123!";
    public int ExpirationMinutes { get; set; } = 120;
}