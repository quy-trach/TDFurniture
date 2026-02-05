using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class LinkViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
