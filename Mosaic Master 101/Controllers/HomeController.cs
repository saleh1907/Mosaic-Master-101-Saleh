using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Mosaic_Master_101.Controllers;

public class HomeController : Controller
{
   public IActionResult Index()
    {
        return View();
    }
}
