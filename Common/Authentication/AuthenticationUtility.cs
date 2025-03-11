using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Common.Authentication;

public class AuthenticationUtility(IHttpContextAccessor httpContextAccessor) : IAuthenticationUtility
{
    public Guid? GetUserId()
    {
        return TryGetUserId(out var userId) ? userId : null;
    }

    public bool TryGetUserId(out Guid? userId)
    {
        userId = null;
        if (!Guid.TryParse(
                httpContextAccessor.HttpContext?.User.Claims
                    .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value,
                out var parsed)) return false;

        userId = parsed;
        return true;
    }
}