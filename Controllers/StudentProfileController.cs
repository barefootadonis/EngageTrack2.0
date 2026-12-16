using EngageTrack.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EngageTrack.Models;
using EngageTrack.Services;

namespace EngageTrack.Controllers
{
    public class StudentProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentStudent currentStudent;

        public StudentProfileController(ApplicationDbContext context, CurrentStudent currentStudent)
        {
            _context = context;
            this.currentStudent = currentStudent;
        }

        public async Task<IActionResult> Index(int? id)
        {
            var viewerId = id.HasValue
                ? currentStudent.GetStaffUserId(User)
                : currentStudent.GetUserId(User);
            if (viewerId is not int userId)
            {
                return Unauthorized();
            }

            var studentId = id ?? userId;
            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == studentId && u.UserRole == "Student");
            if (user is null)
            {
                return NotFound();
            }

            if (userId != studentId)
            {
                var canView = await _context.Users.AnyAsync(viewer =>
                    viewer.UserId == userId &&
                    (viewer.UserRole == "ModuleLeader" ||
                     (viewer.UserRole == "Supervisor" && _context.GroupMemberships.Any(membership =>
                         membership.StudentId == studentId &&
                         membership.Group.SupervisorId == userId))));
                if (!canView)
                {
                    return NotFound();
                }
            }

            ViewBag.User = user;
            ViewBag.StudentProfile = await _context.StudentProfiles.AsNoTracking()
                .FirstOrDefaultAsync(profile => profile.UserId == studentId);
            ViewBag.CanEdit = userId == studentId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            if (currentStudent.GetUserId(User) is not int studentId)
            {
                return Unauthorized();
            }

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == studentId && u.UserRole == "Student");
            if (user is null)
            {
                return Forbid();
            }

            ViewBag.User = user;
            var profile = await _context.StudentProfiles.AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == studentId);
            return View(new EditStudentProfileInput
            {
                FirstName = profile?.FirstName,
                LastName = profile?.LastName,
                Email = profile?.Email,
                PhoneNumber = profile?.PhoneNumber,
                Skills = profile?.Skills
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditStudentProfileInput model)
        {
            if (currentStudent.GetUserId(User) is not int studentId)
            {
                return Unauthorized();
            }

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == studentId && u.UserRole == "Student");
            if (user is null)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.User = user;
                return View(model);
            }

            var existingProfile = await _context.StudentProfiles.FirstOrDefaultAsync(p => p.UserId == studentId);
            if (existingProfile is null)
            {
                existingProfile = new StudentProfile { UserId = studentId, StudentId = studentId };
                _context.StudentProfiles.Add(existingProfile);
            }

            existingProfile.FirstName = model.FirstName ?? string.Empty;
            existingProfile.LastName = model.LastName ?? string.Empty;
            existingProfile.Email = model.Email ?? string.Empty;
            existingProfile.PhoneNumber = model.PhoneNumber ?? string.Empty;
            existingProfile.Skills = model.Skills ?? string.Empty;
            existingProfile.LastUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ViewProfile()
        {
            if (currentStudent.GetUserId(User) is not int studentId)
            {
                return Unauthorized();
            }

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == studentId && u.UserRole == "Student");
            if (user is null)
            {
                return Forbid();
            }

            var profile = await _context.StudentProfiles.AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == studentId);
            if (profile is null)
            {
                return RedirectToAction(nameof(EditProfile));
            }

            ViewBag.User = user;
            ViewBag.StudentProfile = profile;
            return View();
        }
    }
}

