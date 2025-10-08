using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Cors;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Services;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Services.MediatorWrapper;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        // Settings
        services.AddConfigureSettings(configuration);
        
        // DateTime
        services.AddSingleton(TimeProvider.System);
        
        // Cors
        services.AddCorsPolicy(configuration);

        // Services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IScopedMediator, ScopedMediator>();
        services.AddTransient<IAppConfigurationServices, AppConfigurationServices>();

        return services;
    }
}