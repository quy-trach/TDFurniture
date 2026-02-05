using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TDFurniture.Models;

namespace TDFurniture.Controllers;

public class HomeController : Controller
{
    [Route("/", Name = "Home")]
    public IActionResult Index()
    {
        return View();
    }
    
}
