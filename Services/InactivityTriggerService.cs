using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using EngageTrack.Data;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Services
{
    public class InactivityTriggerService
    {
        private readonly ApplicationDbContext _context;

        public InactivityTriggerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InactivityResult> CheckInactivity(int userId)
        {
            var sevenDaysAgo = DateTime.Now.AddDays(-7);

            var hasGitHubActivity = await _context.GitHubActivities
                .AnyAsync(a => a.UserId == userId && a.OccurredAt >= sevenDaysAgo);

            var hasJiraActivity = await _context.JiraActivities
                .AnyAsync(a => a.UserId == userId && a.OccurredAt >= sevenDaysAgo);

            return new InactivityResult
            {
                StudentName = await _context.Users
                    .Where(u => u.UserId == userId)
                    .Select(u => u.UserName)
                    .FirstOrDefaultAsync(),

                UserId = userId,
                GitHubInactive = !hasGitHubActivity,
                JiraInactive = !hasJiraActivity,
                IsInactive = !hasGitHubActivity || !hasJiraActivity
            };
        }

        public async Task<List<InactivityResult>> CheckSupervisorInactivity(int supervisorId)
        {
            var studentIds = await _context.GroupMemberships
                .Where(m => _context.Groups.Any(g =>
                    g.GroupId == m.GroupId &&
                    g.SupervisorId == supervisorId))
                .Select(m => m.StudentId)
                .Distinct()
                .ToListAsync();

            var results = new List<InactivityResult>();

            foreach (var studentId in studentIds)
            {
                var result = await CheckInactivity(studentId);

                var isDismissed = await _context.InactivityFollowUps
                    .AnyAsync(f => f.StudentId == studentId &&
                                   f.SupervisorId == supervisorId &&
                                   f.IsDismissed);

                if (result.IsInactive && !isDismissed)
                {
                    results.Add(result);
                }
            }

            return results;
        }
    }

    public class InactivityResult
    {
        public int UserId { get; set; }
        public string StudentName { get; set; }
        public bool GitHubInactive { get; set; }
        public bool JiraInactive { get; set; }
        public bool IsInactive { get; set; }
        public DateTime? FollowUpDate { get; set; }
    }
}

