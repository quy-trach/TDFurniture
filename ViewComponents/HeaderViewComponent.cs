using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
