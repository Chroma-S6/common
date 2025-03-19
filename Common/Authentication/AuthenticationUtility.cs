using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Common.Authentication;

public class AuthenticationUtility(IHttpContextAccessor httpContextAccessor) : IAuthenticationUtility
{
    public string? GetUserId()
    {
        return TryGetUserId(out var userId) ? userId : null;
    }

    public bool TryGetUserId(out string? userId)
    {
        userId = httpContextAccessor.HttpContext?.User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        return userId!=null;
    }
}