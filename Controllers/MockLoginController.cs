using System.Security.Claims;
using EngageTrack.Data;
using EngageTrack.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
public class MockLoginController(
    ApplicationDbContext db,
    IWebHostEnvironment environment) : Controller
{
    private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    [HttpGet]
    public async Task<IActionResult> Index(string role = "Student")
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        if (!IsTestRole(role))
        {
            return BadRequest("Choose a valid role.");
        }

        ViewData["SelectedRole"] = role;

        var accounts = await db.Users.AsNoTracking()
            .Where(user => user.UserRole == role)
            .OrderBy(user => user.UserName)
            .ThenBy(user => user.UserId)
            .ToListAsync();

        return View(accounts);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string role, int userId)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        if (!IsTestRole(role))
        {
            return BadRequest("Choose a valid role.");
        }

        var account = await db.Users.AsNoTracking()
            .SingleOrDefaultAsync(user =>
                user.UserId == userId && user.UserRole == role);

        if (account is null)
        {
            TempData["MockLoginMessage"] = "Choose an account from the list.";
            return RedirectToAction(nameof(Index), new { role });
        }

        var claims = new[]
        {
            new Claim("EngageTrackUserId", account.UserId.ToString()),
            new Claim(ClaimTypes.Name, account.UserName),
            new Claim(ClaimTypes.Role, account.UserRole)
        };

        var identity = new ClaimsIdentity(claims, Scheme);
        await HttpContext.SignInAsync(Scheme, new ClaimsPrincipal(identity));

        if (account.UserRole == "Student")
        {
            return RedirectToAction("Index", "Students");
        }

        if (account.UserRole == "Supervisor")
        {
            return RedirectToAction("Index", "Supervisor");
        }

        return RedirectToAction(nameof(EngageTrack.Controllers.ModuleLeaderController.Index), "ModuleLeader");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        await HttpContext.SignOutAsync(Scheme);
        return RedirectToAction(nameof(Index));
    }

    private static bool IsTestRole(string role) =>
        role is "Student" or "Supervisor" or "ModuleLeader";
}