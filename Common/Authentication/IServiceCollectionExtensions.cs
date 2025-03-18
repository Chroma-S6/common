using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Common.Authentication;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, bool isDevelopment)
    {
        services.PostConfigure<AuthenticationOptions>((authOptions) =>
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                if (isDevelopment)
                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = ctx => throw ctx.Exception
                    };

                options.Authority = authOptions.Authority;
                options.BackchannelHttpHandler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = delegate { return true; }
                };
                options.Audience = authOptions.Audience;
                options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true
                };
            });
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