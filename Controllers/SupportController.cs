using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EngageTrack.Models;
using EngageTrack.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace EngageTrack.Controllers
{
    [Authorize(Roles = "Student")]
    public class SupportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SupportController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupportRequestViewModel model)
        {
            string[] allowedCategories =
            {
                "Technical",
                "Academic",
                "Project",
                "Other"
            };

            if (!allowedCategories.Contains(model.Category))
            {
                ModelState.AddModelError("Category",
                    "Please select a valid issue type.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var studentIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(studentIdClaim, out int studentId))
            {
                return Unauthorized();
            }

            var activeGroups = await _context.Groups
      .Where(group => group.GroupIsActive &&
          _context.GroupMemberships.Any(membership =>
              membership.GroupId == group.GroupId &&
              membership.StudentId == studentId))
      .Take(2)
      .ToListAsync();

            if (activeGroups.Count != 1)
            {
                ModelState.AddModelError("",
                    "You must belong to exactly one active group.");
                return View(model);
            }

            var supervisorId = activeGroups[0].SupervisorId;

            if (supervisorId == null ||
                !await _context.Users.AnyAsync(u =>
                    u.UserId == supervisorId &&
                    u.UserRole == "Supervisor"))
            {
                ModelState.AddModelError("",
                    "You do not have an assigned supervisor.");
                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var supportRequest = new SupportRequest
            {
                StudentId = studentId,
                SupervisorId = supervisorId.Value,
                Category = model.Category,
                Description = model.Description.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.SupportRequests.Add(supportRequest);
            await _context.SaveChangesAsync();

            var notification = new Notification
            {
                RequestId = supportRequest.RequestId,
                RecipientId = supervisorId.Value,
                Type = "SupportRequest",
                Message = $"New support request from student {studentId}.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Content("Support request submitted successfully.");
        }
    }
}