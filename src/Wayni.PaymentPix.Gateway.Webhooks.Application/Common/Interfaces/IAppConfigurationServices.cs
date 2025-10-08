using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

public interface IAppConfigurationServices
{
    AppConfiguration GetAppConfiguration();
}