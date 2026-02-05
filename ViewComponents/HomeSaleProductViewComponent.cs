using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Models;

namespace TDFurniture.ViewComponents
{
    public class HomeSaleProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            DBContext dbContext = new DBContext();

            var query = dbContext.Products
                                 .Include(x => x.ProductCategory)
                                 .Where(x => x.Status == true && x.Quantity > 0)
                                 .OrderBy(x => x.Price - x.OldPrice)
                                 .AsQueryable();

            var data = query.Take(10).ToList();

            return View(data);
        }
    }
}
