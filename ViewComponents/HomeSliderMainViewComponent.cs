using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Models;

namespace TDFurniture.ViewComponents
{
    public class HomeSliderMainViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            DBContext dbContext = new DBContext();
            var query = dbContext.Pictures
                                 .FirstOrDefault(x => x.PictureId == 2);
            string? data = query?.ImageList;
            return View("Default",data);
        }
    }
}
