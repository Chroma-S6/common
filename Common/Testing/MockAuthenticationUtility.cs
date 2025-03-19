using Common.Authentication;

namespace Common.Testing;

public class MockAuthenticationUtility(string? userId) : IAuthenticationUtility
{
    public string? GetUserId()
    {
        return userId;
    }

    public bool TryGetUserId(out string? userIdOut)
    {
        userIdOut = userId;
        return userId != null;
    }
}