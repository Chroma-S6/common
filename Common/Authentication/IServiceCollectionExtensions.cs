using IdentityModel.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Zitadel.Credentials;
using Zitadel.Extensions;

namespace Common.Authentication;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration config,
        bool isDevelopment)
    {
        AuthenticationOptions? authOptions = config.GetSection(AuthenticationOptions.Key).Get<AuthenticationOptions>();

        if (authOptions == null)
        {
            throw new InvalidOperationException("Authentication options are not configured.");
        }

        services.AddAuthentication()
            .AddZitadelIntrospection(options =>
            {
                options.Authority = authOptions.Authority.TrimEnd('/');
                options.JwtProfile = Application.LoadFromJsonString(authOptions.JwtProfile);
                options.DiscoveryPolicy.RequireHttps = false;
            });

        services.AddHttpContextAccessor();
        services.AddTransient<IAuthenticationUtility, AuthenticationUtility>();

        return services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin", policy => policy.RequireAssertion(context =>
            {
                var scopeClaim = context.User.FindFirst(claim => claim.Type == "scope");

                if (scopeClaim == null) return false;

                var scopes = scopeClaim.Value.Split(' ');
                return scopes.Any(s => s.Equals("admin", StringComparison.OrdinalIgnoreCase));
            }));
        });
    }
}