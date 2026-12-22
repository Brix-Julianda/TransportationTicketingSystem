using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UserMaintenance.Data;
using UserMaintenance.Models;


namespace DriversController.Controllers
{
  public class DriversController: Controller
  {
    private readonly ApplicationDbContext _context;

    public DriversController(ApplicationDbContext context)
    {
      _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var drivers = await _context.Drivers.ToListAsync();

        return View(drivers);
    }
    [Authorize(Roles = "admin,supervisor")]
    [HttpGet]

    public async Task<IActionResult> Create()
    {
      return View();
    }

    [Authorize(Roles = "admin,supervisor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
      public async Task<IActionResult> Create(Drivers drivers)
    {
      if(!ModelState.IsValid)
      {
        TempData["ErrorMessage"] = "Please fill in all required fields.";
        return View(drivers);
      }

      _context.Drivers.Add(drivers);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Driver created successfully.";

      return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
      var driver = await _context.Drivers.FindAsync(id);
      if(driver == null)
      {
        return NotFound();
      }

      return View(driver);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin,supervisor")]
    public async Task<IActionResult> Edit(int id, Drivers drivers)
    {
      if( id != drivers.Id)
      {
        return NotFound();
      }

      if(!ModelState.IsValid)
      {
        TempData["ErrorMessage"] = "Please fill in all required fields.";
        return View(drivers);
      }

      var existingDriver = await _context.Drivers.FindAsync(id);
      if(existingDriver == null)
      {
        return NotFound();
      }

      existingDriver.DriverName = drivers.DriverName;
      existingDriver.VehicleModel = drivers.VehicleModel;
      existingDriver.PlateNumber = drivers.PlateNumber;

      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Driver updated successfully.";

      return RedirectToAction(nameof(Index));
    }

   
    public async Task<IActionResult> Delete(int id)
    {
      var driver = await _context.Drivers.FirstOrDefaultAsync(u => u.Id == id);

      if(driver == null)
      {
        return NotFound();
      }

      _context.Drivers.Remove(driver);
      await _context.SaveChangesAsync();

      // TempData["SuccessMessage"] = "Driver deleted successfully.";

      return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var driver = await _context.Drivers.FindAsync(id);

      if(driver == null)
      {
        return NotFound();
      }

      _context.Drivers.Remove(driver);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Driver deleted successfully.";

      return RedirectToAction(nameof(Index));
    }
  }
}


