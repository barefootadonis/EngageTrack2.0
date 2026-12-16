using System.Security.Claims;
using EngageTrack.Data;
using EngageTrack.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

public class MockLoginController(
    ApplicationDbContext db,
    IWebHostEnvironment environment, IConfiguration configuration) : Controller
{
    private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    [HttpGet]
    public async Task<IActionResult> Index(string role = "Student")
    {
        if (CheckMockLoginAccess() is IActionResult blocked)
        {
            return blocked;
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
        if (CheckMockLoginAccess() is IActionResult blocked)
        {
            return blocked;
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
        if (CheckMockLoginAccess() is IActionResult blocked)
        {
            return blocked;
        }

        await HttpContext.SignOutAsync(Scheme);
        return RedirectToAction(nameof(Index));
    }

    private static bool IsTestRole(string role) =>
        role is "Student" or "Supervisor" or "ModuleLeader";

    private IActionResult? CheckMockLoginAccess()
    {
        if (environment.IsDevelopment())
        {
            return null;
        }

        var password = configuration["DemoLogin:AccessCode"];
        if (string.IsNullOrWhiteSpace(password))
        {
            return NotFound();
        }

        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"demo:{password}"));

        var supplied = Encoding.UTF8.GetBytes(
            Request.Headers["Authorization"].ToString());
        var expected = Encoding.UTF8.GetBytes($"Basic {credentials}");

        if (CryptographicOperations.FixedTimeEquals(supplied, expected))
        {
            return null;
        }
        
        Response.Headers["WWW-Authenticate"] =
            "Basic realm=\"EngageTrack Demo\", charset=\"UTF-8\"";
        return Unauthorized();
    }
}