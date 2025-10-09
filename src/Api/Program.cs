using Serilog;
using System.Net;
using Wayni.PaymentPix.Gateway.Webhooks.Api.Extensions;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Handlers;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Logging;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Logging.Serilog;

StaticLogger.EnsureInitialized();
Log.Information("Server booting up..");

try
{
    var builder = WebApplication.CreateBuilder(args);
    
    Log.Information("Environment: {Environment}", builder.Environment.EnvironmentName);
    
    #region Configuration

    builder.ConfigureAppSettings();

    #endregion
    
    #region Serilog Configuration
    
    builder.ConfigureSerilog();

    #endregion

    #region Inyeccion de dependencias

    builder.Services.AddHttpClient();
    builder.ConfigureServices();
    builder.Services.AddScoped<IWebhookForwardingService, WebhookForwardingService>();

    #endregion
    
    #region Configuracion de YARP
    
    builder.Services.AddHttpForwarder();
    builder.Services.AddReverseProxy()
        .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

    builder.Services.AddSingleton(sp =>
    {
        var socketsHandler = new SocketsHttpHandler()
        {
            UseProxy = false,
            AllowAutoRedirect = false,
            AutomaticDecompression = DecompressionMethods.None,
            UseCookies = false
        };

        return new HttpMessageInvoker(socketsHandler);
    });

    #endregion

    builder.Services.Configure<WebhookRoutingOptions>(
        builder.Configuration.GetSection("Yarp:WebhookRouting"));
    
    var app = builder.Build();

    app.ConfigureMiddleware();

    app.MapReverseProxy();
    
    await app.RunAsync();
}
catch (Exception ex) when (!ex.GetType().Name.Equals("HostAbortedException", StringComparison.Ordinal))
{
    StaticLogger.EnsureInitialized();
    Log.Fatal(ex.Message, "unhandled exception");
}
finally
{
    StaticLogger.EnsureInitialized();
    Log.Information("server shutting down..");
    await Log.CloseAndFlushAsync();
}