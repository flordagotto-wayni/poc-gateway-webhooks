using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Wrapper;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Mappings;

public static class MappingExtensions
{
    public static Task<PaginatedResult<TDestination>> PaginatedListAsync<TDestination>(this IQueryable<TDestination> queryable, int pageNumber, int pageSize, CancellationToken cancellationToken)
        => PaginatedResult<TDestination>.CreateAsync(queryable, pageNumber, pageSize, cancellationToken);
    
    public static PaginatedResult<TDestination> PaginatedList<TDestination>(this IQueryable<TDestination> queryable, int pageNumber, int pageSize)
        => PaginatedResult<TDestination>.Create(queryable, pageNumber, pageSize);
}