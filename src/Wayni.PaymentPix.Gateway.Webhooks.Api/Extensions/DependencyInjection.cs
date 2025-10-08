using Correlate;
using Microsoft.AspNetCore.Http.Features;
using Serilog;
using Wayni.PaymentPix.Gateway.Webhooks.Api.Extensions.Swagger;
using Wayni.PaymentPix.Gateway.Webhooks.Api.Extensions.Versioning;
using Wayni.PaymentPix.Gateway.Webhooks.Api.Filters;
using Wayni.PaymentPix.Gateway.Webhooks.Application;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Correlation;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Cors;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.HealthChecks;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Logging;

namespace Wayni.PaymentPix.Gateway.Webhooks.Api.Extensions;

public static class DependencyInjection
{
    public static void ConfigureAppSettings(this WebApplicationBuilder builder)
    {
        builder.Configuration
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment(EnvironmentName.Local))
        {
            Log.Information("Loading UserSecrets");
            builder.Configuration.AddUserSecrets<Program>(optional: true, reloadOnChange: true);
        }
        
        builder.Configuration
            .AddEnvironmentVariables()
            .Build();
    }
    
    public static void ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddServices();
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
    }
    
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";

                context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);

                var activity = context.HttpContext.Features.Get<IHttpActivityFeature>()?.Activity;
                context.ProblemDetails.Extensions.TryAdd("traceId", activity?.Id);
                
                var correlation = context.HttpContext.Features.Get<ICorrelationContextAccessor>()?.CorrelationContext;
                context.ProblemDetails.Extensions.TryAdd("correlationId", correlation?.CorrelationId);
            };
        });
        
        services.AddExceptionHandler<GlobalExceptionHandler>();
        
        // Customise default API behaviour
        services.Configure<ApiBehaviorOptions>(options =>
            options.SuppressModelStateInvalidFilter = true);
        
        // Add services to the container.
        services.AddControllers();

        services.AddVersioning();
    
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        
        services.AddSwagger();
        
        services.AddCorrelationId();

        return services;
    }
    
    public static void ConfigureMiddleware(this WebApplication app)
    {
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment(EnvironmentName.Local) || app.Environment.IsEnvironment(EnvironmentName.Sandbox))
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                var apiVersionDescriptions = app.DescribeApiVersions();
                foreach (var apiVersionDescription in apiVersionDescriptions)
                {
                    var url = $"/swagger/{apiVersionDescription.GroupName}/swagger.json";
                    var name = apiVersionDescription.GroupName.ToUpperInvariant();

                    options.SwaggerEndpoint(url, name);
                }
            });
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseHsts();
        }

        app.Use(async (context, next) =>
        {
            if (context.Request.Path == "/")
            {
                context.Response.Redirect("/swagger", permanent: false);
                return;
            }
            await next();
        });

        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.UseCorsPolicy();
        app.UseCorrelationId();
        app.UseSerilogLogging();
        app.UseHealthChecks();
    }
}