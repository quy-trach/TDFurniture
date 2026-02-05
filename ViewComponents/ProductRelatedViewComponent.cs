using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Models;

namespace TDFurniture.ViewComponents
{
    public class ProductRelatedViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int? catId, string? catTitle)
        {
            DBContext dbContext = new DBContext();

            var query = dbContext.Products
                                 .Include(x => x.ProductCategory)
                                 .Where(x => x.Status == true && x.Quantity > 0 && x.ProductCategoryId == catId)
                                 .OrderBy(x => Guid.NewGuid())
                                 .AsQueryable();

            var data = query.Take(9).ToList();
            ViewBag.CatId = catId;  
            ViewBag.CatTitle = catTitle;  
            return View(data);
        }
    }
}
