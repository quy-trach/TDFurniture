using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Models;

namespace TDFurniture.ViewComponents
{
    public class ProductOtherViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            DBContext dbContext = new DBContext();

            var query = dbContext.Products
                                 .Include(x => x.ProductCategory)
                                 .Where(x => x.Status == true && x.Quantity > 0)
                                 .OrderBy(x => Guid.NewGuid())
                                 .AsQueryable();

            var data = query.Take(9).ToList();

            return View(data);
        }
    }
}
