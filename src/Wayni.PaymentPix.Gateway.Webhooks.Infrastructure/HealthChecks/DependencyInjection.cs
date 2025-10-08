using HealthChecks.ApplicationStatus.DependencyInjection;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.HealthChecks;

public static class DependencyInjection
{
    public static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
                .AddApplicationStatus(name: "api_status", tags: new[] { "api" })
                .AddMySql(
                    connectionString: configuration["DatabaseSetting:WriteConnectionString"]!,
                    name: "template",
                    failureStatus: HealthStatus.Degraded,
                    tags: new[] { "db", "mysql" });

        services.AddHealthChecksUI()
                .AddInMemoryStorage();

        return services;
    }

    public static IApplicationBuilder UseHealthChecks(this IApplicationBuilder app)
    {
        app.UseHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = _ => true,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.UseHealthChecksUI(config => config.UIPath = "/healthz");

        return app;
    }
}
