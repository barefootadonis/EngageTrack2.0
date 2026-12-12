using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Slices.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Controllers
{
    public class GroupEngagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GroupEngagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Students()
        {
            var supervisorId = GetSupervisorId();

            if (supervisorId == null)
            {
                return Forbid();
            }

            var supervisorExists = await _context.Users.AnyAsync(u =>
                u.UserId == supervisorId.Value &&
                u.UserRole == "Supervisor");

            if (!supervisorExists)
            {
                return Forbid();
            }

            var students = await _context.GroupMemberships
                .Where(m =>
                    m.Group.SupervisorId == supervisorId.Value &&
                    m.Group.GroupIsActive &&
                    m.Student.UserRole == "Student")
                .OrderBy(m => m.Group.GroupName)
                .ThenBy(m => m.Student.UserName)
                .Select(m => new GroupStudentViewModel
                {
                    StudentId = m.StudentId,
                    StudentName = m.Student.UserName,
                    GroupId = m.GroupId,
                    GroupName = m.Group.GroupName,
                    ProjectName = m.Group.ProjectName
                })
                .ToListAsync();

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> StudentActivity(int studentId)
        {
            var supervisorId = GetSupervisorId();

            if (supervisorId == null)
            {
                return Forbid();
            }

            var student = await _context.GroupMemberships
                .Where(m =>
                    m.StudentId == studentId &&
                    m.Group.SupervisorId == supervisorId.Value &&
                    m.Group.GroupIsActive &&
                    m.Student.UserRole == "Student")
                .Select(m => new
                {
                    m.Student.UserId,
                    m.Student.UserName,
                    m.Group.GroupName
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return Forbid();
            }

            var githubActivities = await _context.GitHubActivities
                .Where(a => a.UserId == studentId)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();

            var jiraActivities = await _context.JiraActivities
                .Where(a => a.UserId == studentId)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();

            var model = new StudentEngagementViewModel
            {
                StudentId = student.UserId,
                StudentName = student.UserName,
                GroupName = student.GroupName,
                GitHubActivities = githubActivities,
                JiraActivities = jiraActivities
            };

            return View(model);
        }

        private int? GetSupervisorId()
        {
            if (User.Identity?.IsAuthenticated != true ||
                !User.IsInRole("Supervisor"))
            {
                return null;
            }

            var value = User.FindFirst("EngageTrackUserId")?.Value;

            return int.TryParse(value, out int supervisorId) &&
                  supervisorId > 0
                ? supervisorId
                : null;
        }
    }

    public class GroupStudentViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
    }

    public class StudentEngagementViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;

        public List<GitHubActivity> GitHubActivities { get; set; }
            = new List<GitHubActivity>();

        public List<JiraActivity> JiraActivities { get; set; }
            = new List<JiraActivity>();
    }
}
