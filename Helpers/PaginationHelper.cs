using X.PagedList;

namespace SupermarketManagement.Helpers
{
    public static class PaginationHelper
    {
        public const int DefaultPageSize = 10;

        public static IPagedList<T> ToPagedListSafe<T>(IQueryable<T> query, int page, int pageSize = DefaultPageSize)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = DefaultPageSize;
            return query.ToPagedList(page, pageSize);
        }
    }
}

