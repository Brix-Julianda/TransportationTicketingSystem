using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UserMaintenance.Data;
using UserMaintenance.Models;

namespace UserMaintenance.Controllers
{
  public class RoutesController : Controller
  {
    private readonly ApplicationDbContext _context;

    public RoutesController(ApplicationDbContext context)
    {
      _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var routes = await _context.Routes.ToListAsync();

         var routeNames = await _context.RouteList.ToDictionaryAsync(
        x => x.Route_Cd.ToString(),
        x => x.Route_Name
    );

    ViewBag.RouteNames = routeNames;

        return View(routes);
    }

    private async Task LoadDrivers()
    {
      var drivers = await _context.Drivers.ToListAsync();
        ViewBag.Drivers = new SelectList(drivers, "DriverName", "DriverName");
    }

    [Authorize(Roles = "admin,supervisor")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadRouteList();
        await LoadDrivers();
      
      return View();
    }

    [Authorize(Roles = "admin,supervisor")]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Routes routes)
{
    if (!ModelState.IsValid)
    {
        await LoadRouteList();
        return View(routes);
    }

    _context.Routes.Add(routes);

    await _context.SaveChangesAsync();



    return RedirectToAction(nameof(Index));
}

    private async Task LoadRouteList()
    {
      ViewBag.RouteList = new SelectList(await _context.RouteList.ToListAsync(),
      "Route_Cd", "Route_Name");
    }

    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
      var route = await _context.Routes.FindAsync(id);

      if(route == null)
      {
        return NotFound();
      }

      await LoadRouteList();
      await LoadDrivers();

      return View(route);
    }

    [Authorize(Roles = "admin,supervisor")]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Routes routes)
{

    if (id != routes.Id)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        await LoadRouteList();
        return View(routes);
    }

    var existingRoute = await _context.Routes.FindAsync(id);

    if (existingRoute == null)
    {
        return NotFound();
    }


    existingRoute.RouteName = routes.RouteName;
    existingRoute.Route = routes.Route;
    existingRoute.RouteDate = routes.RouteDate;
    existingRoute.Driver = routes.Driver;
    existingRoute.BoardingTime = routes.BoardingTime;
    existingRoute.DepartureTime = routes.DepartureTime;

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

    public async Task<IActionResult> Delete(int id)
    {

      var routes = await _context.Routes.FirstOrDefaultAsync(u => u.Id == id);

      if(routes == null)
      {
        return NotFound();
      }

      return View(routes);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var routes = await _context.Routes.FindAsync(id);

      if(routes == null)
      {
        return NotFound();
      }

      _context.Routes.Remove(routes);
      await _context.SaveChangesAsync();

      return RedirectToAction(nameof(Index));
    }
  }
}