namespace School.Shared.DTOs.PostDTOs
{
    public class PostQueryParams
    {
        public string? Search { get; set; }

        public bool? IsPublished { get; set; }

        public PostSortBy SortBy { get; set; } = PostSortBy.CreatedAt;

        public SortDirection SortDirection { get; set; } = SortDirection.Desc;

        private int _pageNumber = 1;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value <= 0 ? 1 : value;
        }

        private const int DefaultPageSize = 10;
        private const int MaxPageSize = 30;

        private int _pageSize = DefaultPageSize;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value <= 0
                ? DefaultPageSize
                : Math.Min(value, MaxPageSize);
        }
    }
}
