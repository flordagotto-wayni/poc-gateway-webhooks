using Microsoft.EntityFrameworkCore;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Repositories.Common;

public sealed class UnitOfWork<TDbContext>(TDbContext context) : IUnitOfWork where TDbContext : DbContext
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}