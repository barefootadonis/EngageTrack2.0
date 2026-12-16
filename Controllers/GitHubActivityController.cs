using EngageTrack.Data;
using EngageTrack.Services;
using EngageTrack.Slices.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Slices.Controllers
{
    [Authorize(Roles = "Student")]
    public class GitHubActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentStudent _currentStudent;

        public GitHubActivityController(
            ApplicationDbContext context,
            CurrentStudent currentStudent)
        {
            _context = context;
            _currentStudent = currentStudent;
        }

        public async Task<IActionResult> Index()
        {
            var studentId = _currentStudent.GetUserId(User);
            if (studentId == null)
            {
                return Unauthorized();
            }

            var activities = await _context.GitHubActivities
                .Where(a => a.UserId == studentId.Value)
                .Include(a => a.Author)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();

            var syncStatus = await _context.GitHubSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == studentId.Value);

            var viewModel = new GitHubActivityViewModel
            {
                Activities = activities,
                SyncStatus = syncStatus,
                CommitCount = activities.Count(a =>
                    a.ActivityType.ToLower() == "commit"),
                PullRequestCount = activities.Count(a =>
                    a.ActivityType.ToLower() == "pull request")
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Connect()
        {
            var studentId = _currentStudent.GetUserId(User);
            if (studentId == null)
            {
                return Unauthorized();
            }

            var status = await _context.GitHubSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == studentId.Value);

            if (status == null)
            {
                status = new GitHubSyncStatus
                {
                    UserId = studentId.Value
                };

                _context.GitHubSyncStatuses.Add(status);
            }

            status.IsConnected = true;
            status.ErrorMessage = string.Empty;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Synchronise()
        {
            var studentId = _currentStudent.GetUserId(User);
            if (studentId == null)
            {
                return Unauthorized();
            }

            var status = await _context.GitHubSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == studentId.Value);

            if (status == null || !status.IsConnected)
            {
                if (status != null)
                {
                    status.LastSyncSuccessful = false;
                    status.ErrorMessage = "Connect the demo GitHub account before synchronising.";
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            status.LastSyncSuccessful = true;
            status.LastSuccessfulSync = DateTime.Now;
            status.ErrorMessage = string.Empty;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Disconnect()
        {
            var studentId = _currentStudent.GetUserId(User);
            if (studentId == null)
            {
                return Unauthorized();
            }

            var status = await _context.GitHubSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == studentId.Value);

            if (status != null)
            {
                status.IsConnected = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> SyncStatus()
        {
            var studentId = _currentStudent.GetUserId(User);
            if (studentId == null)
            {
                return Unauthorized();
            }

            var syncStatuses = await _context.GitHubSyncStatuses
                .Where(s => s.UserId == studentId.Value)
                .ToListAsync();

            return View(syncStatuses);
        }
    }
}

