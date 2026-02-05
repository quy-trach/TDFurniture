using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.Controllers
{
    public class ContactController : Controller
    {
        [Route("/lien-he", Name = "Contact")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
