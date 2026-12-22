using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserMaintenance.Models;
using Microsoft.AspNetCore.Authorization;

namespace UserMaintenance.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Routes()
    {
        return View("~/Views/BusRoutes/Routes.cshtml");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
