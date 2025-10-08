using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Exceptions;
using Serilog.Exceptions.Core;
using Serilog.Exceptions.EntityFrameworkCore.Destructurers;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Logging;

public static class DependencyInjection
{
    public static void ConfigureSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, loggerConfig) =>
        {
            loggerConfig
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentName()
                .Enrich.WithCorrelationIdHeader("X-Correlation-ID")
                .Enrich.WithExceptionDetails(new DestructuringOptionsBuilder()
                    .WithDefaultDestructurers()
                    .WithDestructurers([new DbUpdateExceptionDestructurer()]))
                .WriteTo.Debug()
                .WriteTo.Console(outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {CorrelationId} {Message:lj}{NewLine}{Exception}")
                .ApplyConfigPreferences(context, context.Configuration);
        });
    }
    
    public static IApplicationBuilder UseSerilogLogging(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        
        app.UseSerilogRequestLogging();
        
        return app;
    }
    
    private static void ApplyConfigPreferences(this LoggerConfiguration serilogConfig, HostBuilderContext context, IConfiguration configuration)
    {
        //WriteToDatabase(serilogConfig, context, configuration);
        //WriteToAwsCloudWatch(serilogConfig, context, configuration);
    }
}