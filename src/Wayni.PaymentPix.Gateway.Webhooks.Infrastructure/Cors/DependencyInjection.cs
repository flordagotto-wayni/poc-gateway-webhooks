using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Cors;

public static class DependencyInjection
{
    private const string CorsAllowedOrigins = "AllowSpecificOrigins";
    
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(x => { x.AddPolicy(name: CorsAllowedOrigins, builder => {
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
            });
        });
        
        return services;
    }
    
    public static IApplicationBuilder UseCorsPolicy(this IApplicationBuilder app)
    {
        app.UseCors(CorsAllowedOrigins);
        return app;
    }
}