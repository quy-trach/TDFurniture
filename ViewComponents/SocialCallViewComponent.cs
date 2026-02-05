using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class SocialCallViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
