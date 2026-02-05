using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
