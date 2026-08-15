namespace POS.Api.DTOs;

// Shared pagination envelope. Pagination is applied in the service layer over
// results already fetched via the existing stored procedures (not DB-side
// OFFSET/FETCH) — the right tradeoff for a single-shop data volume; revisit with
// true DB-side paging if a table ever grows into the hundreds of thousands of rows.
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public record PagingQuery(int Page = 1, int PageSize = 25)
{
    public int SafePage => Page < 1 ? 1 : Page;
    public int SafePageSize => PageSize < 1 ? 25 : Math.Min(PageSize, 200);
}
