using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class SearchBarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
