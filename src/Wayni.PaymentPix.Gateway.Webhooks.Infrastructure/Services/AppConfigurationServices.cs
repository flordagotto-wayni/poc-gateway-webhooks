using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Configurations;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Services;

public class AppConfigurationServices : IAppConfigurationServices
{
    private readonly AppConfigurationSetting _appConfigurationSetting;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AppConfigurationServices(IOptions<AppConfigurationSetting> options,
        IWebHostEnvironment webHostEnvironment)
    {
        _appConfigurationSetting = options.Value;
        _webHostEnvironment = webHostEnvironment;
    }

    public AppConfiguration GetAppConfiguration()
    {
        return new AppConfiguration
        {
            Version = _appConfigurationSetting.Version,
            App = _appConfigurationSetting.App,
            Environment = _webHostEnvironment.EnvironmentName
        };
    }
}