using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserMaintenance.Data;
using UserMaintenance.Models;
namespace UserMaintenance.Controllers
{

  [Authorize(Roles = "admin,supervisor")]
  public class UserController : Controller
  {
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserController(ApplicationDbContext context, IPasswordHasher<User> passwordHasher)
    {
      _context = context;
      _passwordHasher = passwordHasher;
    }

    public async Task<IActionResult> Index()
    {
      var users = await _context.Users.ToListAsync();

      return View(users);
    }

    [AllowAnonymous]
[HttpGet]
public IActionResult Login()
{
    return View();
}

[AllowAnonymous]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(
    string username,
    string password)
{
    if (string.IsNullOrWhiteSpace(username) ||
        string.IsNullOrWhiteSpace(password))
    {
        ModelState.AddModelError(
            "",
            "Username and password are required."
        );

        return View();
    }

    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Username == username);

    if (user == null)
    {
        ModelState.AddModelError(
            "",
            "Invalid username or password."
        );

        return View();
    }

    var passwordResult = _passwordHasher.VerifyHashedPassword(
        user,
        user.Password,
        password
    );

    if (passwordResult == PasswordVerificationResult.Failed)
    {
        ModelState.AddModelError(
            "",
            "Invalid username or password."
        );

        return View();
    }

    var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            user.Id.ToString()
        ),

        new Claim(
            ClaimTypes.Name,
            user.Username
        ),

        new Claim(
            ClaimTypes.Role,
            user.Role
        )
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme
    );

    var principal = new ClaimsPrincipal(identity);

    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal
    );

    return RedirectToAction(
        "Index",
        "Home"
    );
}

[Authorize(Roles = "admin,supervisor")]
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

  [Authorize(Roles = "admin")]
[HttpGet]
    public IActionResult Create()
    {
      return View();
    }

 [Authorize(Roles = "admin")]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(User user)
{
    if (!ModelState.IsValid)
    {
        return View(user);
    }

    var usernameExists = await _context.Users
        .AnyAsync(u => u.Username == user.Username);

    if (usernameExists)
    {
        ModelState.AddModelError(
            "Username",
            "Username already exists."
        );

        return View(user);
    }

    // Before hashing
    Console.WriteLine($"Password BEFORE HASH: {user.Password}");

    user.Password = _passwordHasher.HashPassword(
        user,
        user.Password
    );

    // After hashing
    Console.WriteLine($"Password AFTER HASH: {user.Password}");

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

    [Authorize(Roles = "admin")]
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
        if (!string.IsNullOrWhiteSpace(user.Password))
    {
        existingUser.Password = _passwordHasher.HashPassword(
            existingUser,
            user.Password
        );
    }

      await _context.SaveChangesAsync();

      return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "admin")]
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

      [Authorize(Roles = "admin")]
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

      [Authorize]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Logout()
{
    await HttpContext.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme
    );

    return RedirectToAction(nameof(Login));
}

[AllowAnonymous]
public IActionResult AccessDenied()
{
    return View();


}

[AllowAnonymous]
public IActionResult GeneratePasswordHash()
{
    var user = new User
    {
        Username = "admin",
        Role = "admin"
    };

    var hash = _passwordHasher.HashPassword(
        user,
        "admin123"
    );

    return Content(hash);
}


  }
}