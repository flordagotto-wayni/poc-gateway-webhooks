using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Configurations;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Persistence.Interceptors;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Repositories.Common;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Services;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Extensions;

public static class DbContextExtensions
{
    public static DbContext DetectChangesLazyLoading(this DbContext context, bool enabled)
    {
        context.ChangeTracker.AutoDetectChangesEnabled = enabled;
        context.ChangeTracker.LazyLoadingEnabled = enabled;
        context.ChangeTracker.QueryTrackingBehavior = enabled ? QueryTrackingBehavior.TrackAll : QueryTrackingBehavior.NoTracking;

        return context;
    }
    
    public static DbSet<T> CommandSet<T>(this DbContext context) where T : class => context.DetectChangesLazyLoading(true).Set<T>();
    public static IQueryable<T> QuerySet<T>(this DbContext context) where T : class => context.DetectChangesLazyLoading(false).Set<T>().AsNoTracking();
    public static object?[]? PrimaryKeyValues<T>(this DbContext context, object entity) => context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties.Select(property => entity.GetType().GetProperty(property.Name)?.GetValue(entity, default)).ToArray();
    
    public static bool HasChangedOwnedEntities(this EntityEntry entry) =>
        entry.References.Any(r => 
            r.TargetEntry != null && 
            r.TargetEntry.Metadata.IsOwned() && 
            r.TargetEntry.State is EntityState.Added or EntityState.Modified);

    /// <summary>
    /// Agrega el context de lectura de la base de datos al pool
    /// </summary>
    /// <param name="services"></param>
    /// <param name="readContextOps"></param>
    /// <param name="isDevelopment"></param>
    /// <typeparam name="TReadContext"></typeparam>
    public static void AddReadDatabaseEf<TReadContext>(this IServiceCollection services, Action<DbContextOptionsBuilder, DatabaseSetting> readContextOps) where TReadContext : DbContext
    {
        services.AddDbContextPool<TReadContext>((p, m) =>
        {
            var databaseSettings = p.GetRequiredService<IOptions<DatabaseSetting>>().Value;
            
            readContextOps(m, databaseSettings);

            m.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });
    }

    /// <summary>
    /// Agrega el context de escritura de la base de datos al pool
    /// </summary>
    /// <typeparam name="TWriteContext"></typeparam>
    /// <param name="services"></param>
    /// <param name="writeContextOps"></param>
    /// <param name="isDevelopment"></param>
    public static void AddWriteDatabaseEf<TWriteContext>(this IServiceCollection services, Action<DbContextOptionsBuilder, DatabaseSetting> writeContextOps, bool isDevelopment) where TWriteContext : DbContext
    {
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
        services.AddScoped<IDomainEventService, DomainEventService>();

        services.AddDbContextPool<TWriteContext>((p, m) =>
        {
            var databaseSettings = p.GetRequiredService<IOptions<DatabaseSetting>>().Value;

            using var scope = p.CreateScope();
            var interceptors = scope.ServiceProvider
                .GetServices<ISaveChangesInterceptor>()
                .ToList();
            
            foreach (var interceptor in interceptors) 
                m.AddInterceptors(interceptor);

            writeContextOps(m, databaseSettings);

            if (!isDevelopment) return;
            
            m.EnableDetailedErrors(detailedErrorsEnabled: true);
            m.EnableSensitiveDataLogging();
        });
    }
    
    /// <summary>
    /// Agrega UnitOfWork
    /// </summary>
    /// <typeparam name="TWriteContext"></typeparam>
    /// <param name="services"></param>
    public static void AddUnitOfWork<TWriteContext>(this IServiceCollection services) where TWriteContext : DbContext
    {
        services.AddScoped<IUnitOfWork, UnitOfWork<TWriteContext>>();
    }
}