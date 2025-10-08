using Microsoft.Extensions.DependencyInjection;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Persistence;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Repositories.Common;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork<ApplicationWriteDbContext>>();

        return services;
    }
}