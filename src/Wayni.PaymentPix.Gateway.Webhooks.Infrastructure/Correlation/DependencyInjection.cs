using Correlate.AspNetCore;
using Correlate.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Correlation;

public static class DependencyInjection
{
    public static IServiceCollection AddCorrelationId(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        
        services.AddCorrelate(options => options.RequestHeaders = ["X-Correlation-ID"]);

        return services;
    }
    
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        
        app.UseCorrelate();
        
        return app;
    }
}