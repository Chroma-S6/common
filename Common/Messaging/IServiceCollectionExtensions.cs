using Common.Authentication;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Zitadel.Credentials;
using Zitadel.Extensions;

namespace Common.Messaging;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration config, Action<IBusRegistrationConfigurator>? configureMassTransit=null, Action<IBusRegistrationContext, IRabbitMqBusFactoryConfigurator>? configureRabbitMq=null)
    {
        RabbitMQOptions? rabbitMqOptions = config.GetSection(RabbitMQOptions.Key).Get<RabbitMQOptions>();

        if (rabbitMqOptions == null)
        {
            throw new InvalidOperationException("Authentication options are not configured.");
        }

        services.AddMassTransit(x =>
        {
            configureMassTransit?.Invoke(x);
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.ConfigureEndpoints(context);
                cfg.Host(rabbitMqOptions.Host, rabbitMqOptions.Port, "/", h =>
                {
                    h.Username(rabbitMqOptions.Username);
                    h.Password(rabbitMqOptions.Password);
                });
                configureRabbitMq?.Invoke(context, cfg);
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