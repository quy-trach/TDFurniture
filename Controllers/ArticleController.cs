using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Helpers;
using TDFurniture.Models;
using TDFurniture.ViewModels;

namespace TDFurniture.Controllers
{
    public class ArticleController : Controller
    {
        [Route("/tin-tuc", Name = "ArticleList")]
        [Route("/tin-tuc/trang/{page}", Name = "ArticleListWithPage")]
        public IActionResult Index(int? page)
        {
            DBContext dbContext = new DBContext();
            var query = dbContext.Articles
                                 .Where(x => x.Status == true)
                                 .OrderByDescending(x => x.CreateTime)
                                 .AsQueryable();

            // ===== PHÂN TRANG =====
            int currentPage = page ?? 1;
            if (currentPage < 1) currentPage = 1;

            const int pageSize = 10;
            const int maxPagesToShow = 7;

            int totalItems = query.Count();

            var data = query
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Tạo Url phân trang
            string? urlPattern;

            // Tất cả tin tức không cần phân loại theo thể loại
            urlPattern = Url.RouteUrl(
                "ArticleListWithPage",
                new
                {
                    page = "{0}"
                }
            );

            // Decode url
            urlPattern = System.Net.WebUtility.UrlDecode(urlPattern);

            // Tạo model paging
            ViewBag.Paging = new PagingViewModel
            {
                TotalItems = totalItems,
                PageSize = pageSize,
                CurrentPage = currentPage,
                MaxPages = maxPagesToShow,
                UrlPattern = urlPattern ?? string.Empty
            };

            return View(data);
        }


        [Route("/tin-tuc/chi-tiet/{catId}/{id}/{title}", Name = "ArticleDetail")]
        public IActionResult Detail(int catId, int id, string title)
        {
            DBContext dbContext = new DBContext();

            var data = dbContext.Articles
                                 .FirstOrDefault(x => x.ArticleId == id && x.Status == true);

            return View(data);
        }
    }
}
