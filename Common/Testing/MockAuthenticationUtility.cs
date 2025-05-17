using Common.Authentication;

namespace Common.Testing;

public class MockAuthenticationUtility(string? userId) : IAuthenticationUtility
{
    private string? _userId = userId;

    public string? GetUserId()
    {
        return _userId;
    }

    public bool TryGetUserId(out string? userIdOut)
    {
        userIdOut = _userId;
        return _userId != null;
    }

    public void SetUnauthenticated()
    {
        _userId = null;
    }

    public void ResetUnauthenticated()
    {
        _userId = userId;
    }
}