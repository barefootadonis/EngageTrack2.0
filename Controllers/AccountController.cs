using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EngageTrack.Models;
using EngageTrack.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace EngageTrack.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(
                u => u.UserEmail.ToLower() == email))
            {
                ModelState.AddModelError("Email",
                    "An account with this email already exists.");

                return View(model);
            }

            var user = new User
            {
                UserName = model.FullName.Trim(),
                UserEmail = email,
                UserRole = "Student"
            };

            var passwordHasher = new PasswordHasher<User>();

            var authentication = new UserAuthentication
            {
                User = user,
                PasswordHash = passwordHasher.HashPassword(
                    user, model.Password)
            };

            _context.Users.Add(user);
            _context.UserAuthentications.Add(authentication);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("",
                    "Unable to create account.");

                return View(model);
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLowerInvariant();

            var authentication = await _context.UserAuthentications
                .Include(a => a.User)
                .FirstOrDefaultAsync(
                    a => a.User.UserEmail.ToLower() == email);

            var passwordHasher = new PasswordHasher<User>();

            if (authentication == null ||
                passwordHasher.VerifyHashedPassword(
                    authentication.User,
                    authentication.PasswordHash,
                    model.Password)
                == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");

                return View(model);
            }

            var user = authentication.User;

            string[] allowedRoles =
            {
                "Student",
                "Supervisor",
                "ModuleLeader"
            };

            if (!allowedRoles.Contains(user.UserRole))
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),

                new Claim(ClaimTypes.Name,
                    user.UserName),

                new Claim(ClaimTypes.Email,
                    user.UserEmail),

                new Claim(ClaimTypes.Role,
                    user.UserRole)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return user.UserRole switch
            {
                "Supervisor" => RedirectToAction("SupervisorDashboard"),
                "ModuleLeader" => RedirectToAction("ModuleLeaderDashboard"),
                _ => RedirectToAction("StudentDashboard")
            };
        }

        [Authorize(Roles = "Student")]
        public IActionResult StudentDashboard()
        {
            return Content("Welcome to the Student Dashboard");
        }

        [Authorize(Roles = "Supervisor")]
        public IActionResult SupervisorDashboard()
        {
            return Content("Welcome to the Supervisor Dashboard");
        }

        [Authorize(Roles = "ModuleLeader")]
        public IActionResult ModuleLeaderDashboard()
        {
            return Content("Welcome to the Module Leader Dashboard");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return StatusCode(403,
                "Access denied. You do not have permission to access this page.");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}