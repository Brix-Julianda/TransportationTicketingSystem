using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserMaintenance.Data;
using UserMaintenance.Models;

namespace UserMaintenance.Controllers
{
  public class UserController : Controller
  {
    private readonly ApplicationDbContext _context;

    public UserController(ApplicationDbContext context)
    {
      _context = context;
    }

    public async Task<IActionResult> Index()
    {
      var users = await _context.Users.ToListAsync();

      return View(users);
    }

    public async Task<IActionResult> Details(int? id)
    {
      if (id == null)
      {
        return NotFound();
      }

      var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
      if (user == null)
      {
        return NotFound();
      }

      return View(user);
    }

    public IActionResult Create()
    {
      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(User user)
    {
      if(!ModelState.IsValid)
      {
        return View(user);
      }

      var usernameExists = await _context.Users.AnyAsync(u => u.Username == user.Username);

      if(usernameExists)
      {
        ModelState.AddModelError("Username", "Username already exists.");
        return View(user);
      }

      _context.Users.Add(user);
      await _context.SaveChangesAsync();

      return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
      if(id == null)
      {
        return NotFound();
      }

      var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

      if(user == null)
      {
        return NotFound();
      }

      return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, User user)
    {
      if(id != user.Id)
      {
        return NotFound();
      }

      if(!ModelState.IsValid)
      {
        return View(user);
      }

      var usernameExists = await _context.Users.AnyAsync(u => u.Username == user.Username && u.Id != user.Id);

      if(usernameExists)
      {
        ModelState.AddModelError("Username", "Username already exists.");
        return View(user);
      }

      var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

      if(existingUser == null)
      {
        return NotFound();
      }

      existingUser.Name = user.Name;
      existingUser.Username = user.Username;
      existingUser.Email = user.Email;
      existingUser.Role = user.Role;
      existingUser.Password = user.Password;

      await _context.SaveChangesAsync();

      return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
      if(id == null)
      {
        return NotFound();
      }

      var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

      if(user == null)
      {
        return NotFound();
      }

      return View(user);
    }

     [HttpPost, ActionName("Delete")]
      [ValidateAntiForgeryToken]
      public async Task<IActionResult> DeleteConfirmed(int id)
      {
          var user = await _context.Users.FindAsync(id);

          if (user == null)
          {
              return NotFound();
          }

          _context.Users.Remove(user);

          await _context.SaveChangesAsync();

          return RedirectToAction(nameof(Index));
      }


  }
}