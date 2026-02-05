using Microsoft.AspNetCore.Mvc;

namespace TDFurniture.Controllers
{
    public class OrderController : Controller
    {
        [Route("/gio-hang", Name = "OrderShoppingCart")]
        public IActionResult ShoppingCart()
        {
            return View();
        }

        [Route("/thanh-toan", Name = "OrderCheckout")]
        public IActionResult Checkout()
        {
            return View();
        }
    }
}
