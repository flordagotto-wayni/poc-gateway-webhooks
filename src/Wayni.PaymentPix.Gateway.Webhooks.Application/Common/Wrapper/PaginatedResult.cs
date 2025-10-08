namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Wrapper;

public class PaginatedResult<T> : Result
{
    public PaginatedResult(List<T> items)
    {
        Items = items;
    }

    public List<T> Items { get; set; }

    internal PaginatedResult(bool succeeded, List<T> items = default, List<string> messages = null, int count = 0, int page = 1, int pageSize = 10)
    {
        Items = items;
        CurrentPage = page;
        Succeeded = succeeded;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
    }

    public static PaginatedResult<T> Failure(List<string> messages)
    {
        return new PaginatedResult<T>(false, default, messages);
    }

    public static PaginatedResult<T> Success(List<T> items, int count, int page, int pageSize)
    {
        return new PaginatedResult<T>(true, items, null, count, page, pageSize);
    }

    public int CurrentPage { get; set; }

    public int TotalPages { get; set; }

    public int TotalCount { get; set; }
    public int PageSize { get; set; }

    public bool HasPreviousPage => CurrentPage > 1;

    public bool HasNextPage => CurrentPage < TotalPages;
    
    public static async Task<PaginatedResult<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        var count = await source.CountAsync(cancellationToken);
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PaginatedResult<T>(true, items, null, count, pageIndex, pageSize);
    }
    
    public static PaginatedResult<T> Create(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = source.Count();
        var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        return new PaginatedResult<T>(true, items, null, count, pageIndex, pageSize);
    }
}