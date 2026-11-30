using Microsoft.AspNetCore.Mvc.Rendering;

namespace LapichkaShop.Common.BaseViewModels
{
    public class BaseTableViewModel<T>
    {
        public const int RECORDS_PER_PAGE = 5;
        public const int DEFAULT_PAGE = 1;
        public int RowCounter { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsPerPage { get; set; } = RECORDS_PER_PAGE;
        public int PageNumber { get; set; } = DEFAULT_PAGE;
        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
        public List<T> Data { get; set; }
        public List<SelectListItem> RecordsPerPageOptions = new List<SelectListItem>
        {
            new SelectListItem { Text = "5", Value = "5" },
            new SelectListItem { Text = "10", Value = "10" },
            new SelectListItem { Text = "15", Value = "15" },
        };
    }
}
