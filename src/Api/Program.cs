using Serilog;
using Wayni.PaymentPix.Gateway.Webhooks.Api.Extensions;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Logging;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Logging.Serilog;

internal class Program
{
    private static async Task Main(string[] args)
    {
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

            #endregion

            #region Configuracion de YARP

            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            #endregion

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
    }
}