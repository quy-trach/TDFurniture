using Microsoft.AspNetCore.Mvc;
using TDFurniture.ViewModels;

namespace TDFurniture.ViewComponents
{
    public class MetaViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            string title = "",
            string type = "",
            string description = "",
            string image = "",
            string keywords = ""
            )
        {
            var model = new MetaViewModel
            {
                Title = title,
                Type = type,
                Description = description,
                Image = image,
                Keywords = keywords
            };

            return View(model);
        }
    }
}
