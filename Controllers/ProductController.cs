using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Helpers;
using TDFurniture.Models;
using TDFurniture.ViewModels;

namespace TDFurniture.Controllers
{
    public class ProductController : Controller
    {
        [Route("/san-pham", Name = "ProductListAll")]
        [Route("/san-pham/trang/{page}", Name = "ProductListAllWithPage")]
        [Route("/san-pham/danh-sach/{id}/{title}", Name = "ProductList")]
        [Route("/san-pham/danh-sach/{id}/{page}/{title}", Name = "ProductListWithPage")]
        public IActionResult Index(int? id, string? title, int? page)
        {
            DBContext dbContext = new DBContext();

            var query = dbContext.Products
                                 .Include(x => x.ProductCategory)
                                 .Where(x => x.Status == true)
                                 .AsQueryable();

            if (id > 0)
            {
                query = query.Where(x =>
                    x.ProductCategoryId == id ||
                    x.ProductCategory!.ProductMainCategoryId == id);
            }

            query = query.OrderByDescending(x => x.CreateTime);

            // ===== PHÂN TRANG =====
            int currentPage = page ?? 1;
            if (currentPage < 1) currentPage = 1;

            const int pageSize = 12;
            const int maxPagesToShow = 7;

            int totalItems = query.Count();

            var data = query
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Lấy thông tin danh mục
            var queryCat =dbContext.ProductCategories
                           .FirstOrDefault(x => x.ProductCategoryId == id);

            if (queryCat != null)
            {
                ViewBag.CatID = queryCat?.ProductCategoryId;
                ViewBag.CatTitle = queryCat?.Title;
            } else
            {
                ViewBag.CatID = 0;
                ViewBag.CatTitle = "Tất cả sản phẩm";
            }

                // Tạo Url phân trang
                string? urlPattern;

            if (queryCat != null)
            {
                // Có phân lọa theo thể loại
                string safeTitle = Commons.ToUrlFormat(queryCat.Title ?? "danh-muc");

                urlPattern = Url.RouteUrl(
                    "ProductListWithPage",
                    new
                    {
                        id = queryCat.ProductCategoryId,
                        page = "{0}",
                        title = safeTitle
                    }
                );
            }
            else
            {
                // Tất cả sản phẩm không cần phân loại theo thể loại
                urlPattern = Url.RouteUrl(
                    "ProductListAllWithPage",
                    new
                    {
                        page = "{0}"
                    }
                );
            }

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



        [Route("/san-pham/chi-tiet/{catId}/{id}/{title}", Name = "ProductDetail")]
        public IActionResult Detail(int catId,int id, string title)
        {
            DBContext dbContext = new DBContext();
            var data = dbContext.Products
                                   .Include(x => x.ProductCategory)
                                   .FirstOrDefault(x => x.ProductId == id && x.Status == true);
            return View(data);
        }
    }
}
