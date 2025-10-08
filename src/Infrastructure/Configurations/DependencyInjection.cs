using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Configurations;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;

public static class DependencyInjection
{
    public static IServiceCollection AddConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        
        services.AddOptions<AppConfigurationSetting>()
            .BindConfiguration(nameof(AppConfigurationSetting))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        return services;
    }
}