using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Cors;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Extensions;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.HealthChecks;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Persistence;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Repositories;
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

        //HealthCheck
        services.AddHealthChecks(configuration);

        // Database
        services.AddDatabaseEf(environment);
        services.AddRepositories();
        
        // Services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IScopedMediator, ScopedMediator>();
        services.AddTransient<IAppConfigurationServices, AppConfigurationServices>();

        return services;
    }
    
    private static IServiceCollection AddDatabaseEf(this IServiceCollection services, IHostEnvironment environment)
    {
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));
        
        services.AddReadDatabaseEf<ApplicationReadDbContext>((opcs, config) =>
        {
            opcs.UseMySql(config.ReadConnectionString, serverVersion);
        });
        
        services.AddWriteDatabaseEf<ApplicationWriteDbContext>((opcs, config) =>
        {
            opcs.UseMySql(config.WriteConnectionString, serverVersion);
        }, environment.IsDevelopment());
        
        services.AddDatabaseDeveloperPageExceptionFilter();
        
        services.AddScoped<IDbContextFactory<ApplicationWriteDbContext>, ApplicationDbContextFactory<ApplicationWriteDbContext>>();
        
        return services;
    }
}