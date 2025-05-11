namespace Common.Authentication;

public class AuthenticationOptions
{
    public const string Key = "Authentication";

    public string Authority { get; set; } = string.Empty;
    public string JwtProfileString { get; set; } = string.Empty;
    public string JwtProfileFilePath { get; set; } = string.Empty;
}