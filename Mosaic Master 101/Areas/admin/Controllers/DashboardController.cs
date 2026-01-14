using Microsoft.AspNetCore.Mvc;

namespace Mosaic_Master_101.Areas.admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
