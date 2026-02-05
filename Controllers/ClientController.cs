using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.Controllers
{
    public class ClientController : Controller
    {
        [Route("/tai-khoan/dang-nhap", Name = "ClientLogin")]
        public IActionResult Login()
        {
            return View();
        }

        [Route("/tai-khoan/dang-ky", Name = "ClientRegister")]
        public IActionResult Register()
        {
            return View();
        }
    }
}
