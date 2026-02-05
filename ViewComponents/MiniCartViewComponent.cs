using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class MiniCartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
