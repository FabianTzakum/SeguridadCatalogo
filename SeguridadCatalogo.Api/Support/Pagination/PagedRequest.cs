namespace SeguridadCatalogo.Api.Support.Pagination;

public class PagedRequest
{
    private const int MaxPageSize = 100;

    private int _page = 1;

    private int _pageSize = 12;

    public int Page
    {
        get => _page;
        set => _page = value <= 0 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value <= 0 ? 12 : Math.Min(value, MaxPageSize);
    }

    public int Skip => (Page - 1) * PageSize;
}
