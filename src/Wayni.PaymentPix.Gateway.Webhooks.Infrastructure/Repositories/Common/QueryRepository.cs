using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Extensions;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Repositories.Common;

public class QueryRepository<T>(DbContext context) : IQueryRepository<T> where T : class
{
    public IQueryable<T> Queryable => context.QuerySet<T>();

    public bool Any() => Queryable.Any();

    public bool Any(Expression<Func<T, bool>> where) => Queryable.Any(where);

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) => Queryable.AnyAsync(cancellationToken);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default) => Queryable.AnyAsync(where, cancellationToken);

    public long Count() => Queryable.LongCount();

    public long Count(Expression<Func<T, bool>> where) => Queryable.LongCount(where);

    public Task<long> CountAsync(CancellationToken cancellationToken = default) => Queryable.LongCountAsync(cancellationToken);

    public Task<long> CountAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default) => Queryable.LongCountAsync(where, cancellationToken);

    public T? Get(object? key) => context.DetectChangesLazyLoading(false).Set<T>().Find(key);

    public Task<T?> GetAsync(object key, CancellationToken cancellationToken = default) => context.DetectChangesLazyLoading(false).Set<T>().FindAsync(key, cancellationToken).AsTask();

    public IEnumerable<T> List() => Queryable.ToList();

    public async Task<IEnumerable<T>> ListAsync(CancellationToken cancellationToken = default) => await Queryable.ToListAsync(cancellationToken).ConfigureAwait(false);
    
    public IQueryable<T> All() => All(false);

    public IQueryable<T> All(bool noTracking)
    {
        var result = Queryable;
        return noTracking ? result.AsNoTracking() : result;
    }

    public T? FirstOrDefault(Expression<Func<T, bool>> where) => context.Set<T>().FirstOrDefault(where);

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default)
    {
        return await context.Set<T>().FirstOrDefaultAsync(where, cancellationToken);
    }

    public T? Find(Expression<Func<T, bool>> where) => context.Set<T>().Find(where);

    public async Task<T?> FindAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default) => await context.Set<T>().FindAsync([where, cancellationToken], cancellationToken: cancellationToken);
}