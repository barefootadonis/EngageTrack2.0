using System;
using System.Threading.Tasks;
using EngageTrack.Services;
using EngageTrack.Data;
using EngageTrack.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Controllers
{
    public class InactivityController : Controller
    {
        private readonly InactivityTriggerService _inactivityService;
        private readonly CurrentStudent _currentStudent;
        private readonly ApplicationDbContext _context;

        public InactivityController(
            InactivityTriggerService inactivityService,
            CurrentStudent currentStudent,
            ApplicationDbContext context)
        {
            _inactivityService = inactivityService;
            _currentStudent = currentStudent;
            _context = context;
        }

        public async Task<IActionResult> CheckInactivity()
        {
            var userId = _currentStudent.GetUserId(User);

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _inactivityService.CheckInactivity(userId.Value);

            return View(result);
        }

        public async Task<IActionResult> SupervisorAlerts()
        {
            var supervisorId = _currentStudent.GetStaffUserId(User);

            if (supervisorId == null)
            {
                return Unauthorized();
            }

            var results = await _inactivityService.CheckSupervisorInactivity(supervisorId.Value);

            return View(results);
        }

        [HttpPost]
        public async Task<IActionResult> SaveFollowUp(int studentId, string note)
        {
            var supervisorId = _currentStudent.GetStaffUserId(User);

            if (supervisorId == null)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(note))
            {
                return BadRequest("Please enter a follow-up note.");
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
                Note = note,
                CreatedAt = DateTime.UtcNow,
                IsDismissed = false
            });

            await _context.SaveChangesAsync();

            TempData["Message"] = "Follow-up note saved successfully.";

            return RedirectToAction("SupervisorAlerts");
        }



        [HttpPost]
        public async Task<IActionResult> DismissAlert(int studentId)
        {
            var supervisorId = _currentStudent.GetStaffUserId(User);

            if (supervisorId == null)
            {
                return Unauthorized();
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
                .Where(f => f.StudentId == studentId &&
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
            TempData["Message"] = "Alert dismissed successfully.";
            return RedirectToAction("SupervisorAlerts");
        }
    }
}



