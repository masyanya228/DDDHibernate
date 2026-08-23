namespace DDDHibernate.Repositories.RepositoryStructure
{
    public class PagedResult<T>
    {
        public PagedResult(List<T> items, int total, int page, int pageSize)
        {
            Items = items;
            TotalCount = total;
            Page = page;
            PageSize = pageSize;
        }

        public IList<T> Items { get; }
        public int TotalCount { get; }
        public int Page { get; }
        public int PageSize { get; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasNext => Page < TotalPages;
    }
}
