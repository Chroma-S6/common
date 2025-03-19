namespace Common.Authentication;

public interface IAuthenticationUtility
{
    string? GetUserId();
    bool TryGetUserId(out string? userId);
}