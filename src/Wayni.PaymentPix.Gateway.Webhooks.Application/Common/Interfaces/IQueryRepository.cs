using System.Linq.Expressions;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

public interface IQueryRepository<T> where T : class
{
    IQueryable<T> Queryable { get; }
    bool Any();
    bool Any(Expression<Func<T, bool>> where);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default);
    long Count();
    long Count(Expression<Func<T, bool>> where);
    Task<long> CountAsync(CancellationToken cancellationToken = default);
    Task<long> CountAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default);
    T? Get(object? key);
    Task<T?> GetAsync(object key, CancellationToken cancellationToken = default);
    IEnumerable<T> List();
    Task<IEnumerable<T>> ListAsync(CancellationToken cancellationToken = default);
    IQueryable<T> All();
    IQueryable<T> All(bool noTracking);
    T? FirstOrDefault(Expression<Func<T, bool>> where);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default);
    T? Find(Expression<Func<T, bool>> where);
    Task<T?> FindAsync(Expression<Func<T, bool>> where, CancellationToken cancellationToken = default);
}