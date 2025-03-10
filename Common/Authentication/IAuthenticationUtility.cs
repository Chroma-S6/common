namespace Common.Authentication;

public interface IAuthenticationUtility
{
    Guid? GetUserId();
    bool TryGetUserId(out Guid? userId);
}