namespace Common.Authentication;

public class AuthenticationOptions
{
    public const string Key = "Authentication";

    public string Authority { get; set; } = string.Empty;
    public string JwtProfile { get; set; } = string.Empty;
}