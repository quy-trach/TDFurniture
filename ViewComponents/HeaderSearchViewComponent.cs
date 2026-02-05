using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class HeaderSearchViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
