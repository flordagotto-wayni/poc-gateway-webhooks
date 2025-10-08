using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Persistence;

public abstract class ApplicationDbContext(DbContextOptions options) : DbContext(options), IApplicationDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}