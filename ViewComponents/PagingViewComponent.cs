using Microsoft.AspNetCore.Mvc;
using TDFurniture.ViewModels;  

namespace TDFurniture.ViewComponents
{
    public class PagingViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            int totalItems,
            int pageSize,
            int currentPage,
            int maxPages,
            string? urlPattern)
        {
            var model = new PagingViewModel
            {
                TotalItems = totalItems,
                PageSize = pageSize,
                CurrentPage = currentPage,
                MaxPages = maxPages,
                UrlPattern = urlPattern ?? string.Empty
            };

            return View(model);
        }
    }
}
