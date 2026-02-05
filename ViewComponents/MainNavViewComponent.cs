using TDFurniture.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TDFurniture.ViewComponents
{
    public class MainNavViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            //Kết nối DB
            DBContext dbContext = new DBContext();

            //Query truy vấn dữ liệu
            var query = dbContext.ProductCategories
                                 .Where(x => x.Status == true)
                                 .OrderByDescending(x => x.ProductMainCategory)
                                 .ThenByDescending(x => x.Position);

            //Lấy dữ liệu lên RAM
            var data = query.ToList();

            //Gửi sang View
            return View(data);
        }
    }
}
