using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TDFurniture.Models;

namespace TDFurniture.ViewComponents
{
    public class HomeArticleViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            DBContext dbContext = new DBContext();

            var query = dbContext.Articles
                                 .Where(x => x.Status == true )
                                 .OrderByDescending(x => x.CreateTime)
                                 .AsQueryable();

            var data = query.Take(14).ToList();

            return View(data);
        }
    }
}
