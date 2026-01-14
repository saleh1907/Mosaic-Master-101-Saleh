using Microsoft.AspNetCore.Mvc;

namespace Mosaic_Master_101.Controllers;

public class TeamController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
