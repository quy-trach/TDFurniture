namespace TDFurniture.ViewModels
{
    public class PagingViewModel
    {
        public int TotalItems { get; set; }

        public int PageSize { get; set; }

        public int CurrentPage { get; set; }

        public int MaxPages { get; set; }

        public string UrlPattern { get; set; } = string.Empty;

        public int TotalPages => PageSize > 0
            ? (int)Math.Ceiling((double)TotalItems / PageSize)
            : 1;

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;

        public int FirstPageToShow
        {
            get
            {
                if (TotalPages <= MaxPages) return 1;

                int half = MaxPages / 2;
                int start = CurrentPage - half;

                if (start < 1) start = 1;
                if (start + MaxPages - 1 > TotalPages)
                    start = TotalPages - MaxPages + 1;

                return Math.Max(1, start);
            }
        }

        public int LastPageToShow
        {
            get
            {
                if (TotalPages <= MaxPages) return TotalPages;

                return Math.Min(TotalPages, FirstPageToShow + MaxPages - 1);
            }
        }

        public bool ShowFirstEllipsis => FirstPageToShow > 2;

        public bool ShowLastEllipsis => LastPageToShow < TotalPages - 1;
    }
}