namespace web2.Repository
{
    public class PageResponse<T>
    {
        public long CurrentPage { get; set; }
        public long Size { get; set; }
        public long TotalElements { get; set; }
        public long TotalPages => (int)Math.Ceiling((double)TotalElements / Size);
        public List<T> Items { get; set; }

        public PageResponse(long currentPage, long size, long totalElements, List<T> items)
        {
            CurrentPage = currentPage;
            Size = size;
            TotalElements = totalElements;
            Items = items;
        }
    }
}
