using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Models;

namespace TDFurniture.ViewComponents
{
    public class HomeProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            DBContext dbContext = new DBContext();

            var query = dbContext.ProductCategories
                                 .Include(x => x.Products.OrderBy(p => Guid.NewGuid()).Take(6))
                                 .Where(x => x.Status == true
                                 && x.ProductMainCategoryId != null 
                                 && x.ProductMainCategoryId != 1 )
                                 .OrderBy(x => x.Position)
                                 .AsQueryable();

            var data = query.Take(9).ToList();

            return View(data);
        }
    }
}
