
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EngageTrack.Models;
using EngageTrack.Data;
using EngageTrack.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Net.Mail;

namespace EngageTrack.Controllers
{
    [Authorize(Roles = "Student,Supervisor")]
    public class SupportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public SupportController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        [Authorize(Roles = "Student")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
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

            var studentIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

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

        [HttpGet]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> SupervisorRequests()
        {
            var supervisorIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(supervisorIdClaim, out int supervisorId))
            {
                return Unauthorized();
            }

            var requests = await _context.SupportRequests
                .Where(r => r.SupervisorId == supervisorId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        [HttpPost]
        [Authorize(Roles = "Supervisor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resolve(int id)
        {
            var supervisorIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(supervisorIdClaim, out int supervisorId))
            {
                return Unauthorized();
            }

            var request = await _context.SupportRequests
                .FirstOrDefaultAsync(r =>
                    r.RequestId == id &&
                    r.SupervisorId == supervisorId);

            if (request == null)
            {
                return NotFound();
            }

            request.Status = "Resolved";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(SupervisorRequests));
        }

        [HttpGet]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> Respond(int id)
        {
            var supervisorIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(supervisorIdClaim, out int supervisorId))
            {
                return Unauthorized();
            }

            var request = await _context.SupportRequests
                .FirstOrDefaultAsync(r =>
                    r.RequestId == id &&
                    r.SupervisorId == supervisorId);

            if (request == null)
            {
                return NotFound();
            }

            var student = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.UserId == request.StudentId &&
                    u.UserRole == "Student");

            if (student == null)
            {
                return NotFound();
            }

            var model = new SupportResponseViewModel
            {
                RequestId = request.RequestId,
                StudentName = student.UserName,
                StudentEmail = student.UserEmail,
                Subject = $"RE: {request.Category} Support Request"
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Supervisor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(
            SupportResponseViewModel model)
        {
            var supervisorIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(supervisorIdClaim, out int supervisorId))
            {
                return Unauthorized();
            }

            var request = await _context.SupportRequests
                .FirstOrDefaultAsync(r =>
                    r.RequestId == model.RequestId &&
                    r.SupervisorId == supervisorId);

            if (request == null)
            {
                return NotFound();
            }

            var student = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.UserId == request.StudentId &&
                    u.UserRole == "Student");

            if (student == null)
            {
                return NotFound();
            }

            model.StudentName = student.UserName;
            model.StudentEmail = student.UserEmail;

            ModelState.Remove(nameof(model.StudentName));
            ModelState.Remove(nameof(model.StudentEmail));

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _emailService.SendEmailAsync(
                    student.UserEmail,
                    model.Subject.Trim(),
                    model.Message.Trim());

                TempData["SuccessMessage"] =
                    "Email response sent successfully.";

                return RedirectToAction(nameof(SupervisorRequests));
            }
            catch (SmtpException)
            {
                ModelState.AddModelError("",
                    "The email could not be sent. Please try again.");

                return View(model);
            }
        }
    }
}
