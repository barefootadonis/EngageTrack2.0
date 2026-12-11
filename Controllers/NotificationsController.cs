using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly InactivityTriggerService _inactivityService;

        public NotificationsController(
            ApplicationDbContext context,
            InactivityTriggerService inactivityService)
        {
            _context = context;
            _inactivityService = inactivityService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Unauthorized();
            }

            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId) || userId <= 0)
            {
                return Unauthorized();
            }

            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var accountExists = await _context.Users.AnyAsync(u =>
                u.UserId == userId && u.UserRole == role);

            if (!accountExists)
            {
                return Forbid();
            }

            var model = new NotificationsViewModel();
     model.SupportNotifications = await _context.Notifications
    .Where(n => n.RecipientId == userId)
    .OrderByDescending(n => n.CreatedAt)
    .ToListAsync();

            if (role == "Student")
            {
                model.IsSupervisor = false;

                model.StudentResult =
                    await _inactivityService.CheckInactivity(userId);

                return View(model);
            }

            if (role == "Supervisor")
            {
                model.IsSupervisor = true;

                model.SupervisorAlerts =
                    await _inactivityService.CheckSupervisorInactivity(userId);

                return View(model);
            }

            return Forbid();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFollowUp(int studentId, string note)
        {
            var supervisorId = GetSupervisorId();

            if (supervisorId == null)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(note))
            {
                TempData["NotificationMessage"] =
                    "Please enter a follow-up note.";

                return RedirectToAction(nameof(Index));
            }

            var studentIsInGroup = await _context.GroupMemberships
                .AnyAsync(m => m.StudentId == studentId &&
                    _context.Groups.Any(g =>
                        g.GroupId == m.GroupId &&
                        g.SupervisorId == supervisorId.Value));

            if (!studentIsInGroup)
            {
                return Forbid();
            }

            _context.InactivityFollowUps.Add(new InactivityFollowUp
            {
                StudentId = studentId,
                SupervisorId = supervisorId.Value,
                Note = note.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsDismissed = false
            });

            await _context.SaveChangesAsync();

            TempData["NotificationMessage"] =
                "Follow-up note saved successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DismissAlert(int studentId)
        {
            var supervisorId = GetSupervisorId();

            if (supervisorId == null)
            {
                return Forbid();
            }

            var studentIsInGroup = await _context.GroupMemberships
                .AnyAsync(m => m.StudentId == studentId &&
                    _context.Groups.Any(g =>
                        g.GroupId == m.GroupId &&
                        g.SupervisorId == supervisorId.Value));

            if (!studentIsInGroup)
            {
                return Forbid();
            }

            var followUps = await _context.InactivityFollowUps
                .Where(f =>
                    f.StudentId == studentId &&
                    f.SupervisorId == supervisorId.Value)
                .ToListAsync();

            if (followUps.Any())
            {
                foreach (var followUp in followUps)
                {
                    followUp.IsDismissed = true;
                }
            }
            else
            {
                _context.InactivityFollowUps.Add(new InactivityFollowUp
                {
                    StudentId = studentId,
                    SupervisorId = supervisorId.Value,
                    Note = "Alert dismissed.",
                    CreatedAt = DateTime.UtcNow,
                    IsDismissed = true
                });
            }

            await _context.SaveChangesAsync();

            TempData["NotificationMessage"] =
                "Alert dismissed successfully.";

            return RedirectToAction(nameof(Index));
        }
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Student,Supervisor")]
            public async Task<IActionResult> MarkAsRead(int id)
{
    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userIdClaim, out int userId))
    {
        return Unauthorized();
    }

    var notification = await _context.Notifications
        .FirstOrDefaultAsync(n =>
            n.NotificationId == id &&
            n.RecipientId == userId);

    if (notification == null)
    {
        return NotFound();
    }

    notification.IsRead = true;
    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
        private int? GetSupervisorId()
        {
            if (User.Identity?.IsAuthenticated != true ||
                !User.IsInRole("Supervisor"))
            {
                return null;
            }

            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(value, out int supervisorId) &&
                   supervisorId > 0
                ? supervisorId
                : null;
        }
    }

    public class NotificationsViewModel
    {
        public List<Notification> SupportNotifications { get; set; }
     =  new List<Notification>();
        public bool IsSupervisor { get; set; }

        public InactivityResult StudentResult { get; set; }

        public List<InactivityResult> SupervisorAlerts { get; set; }
            = new List<InactivityResult>();
    }
}

