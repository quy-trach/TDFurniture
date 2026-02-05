using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.ViewComponents
{
    public class ScriptViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
