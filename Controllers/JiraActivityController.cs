
using System;
using System.Linq;
using System.Threading.Tasks;
using EngageTrack.Data;
using EngageTrack.Slices.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Slices.Controllers
{
    public class JiraActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int DemoUserId = 1001;

        public JiraActivityController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var activities = await _context.JiraActivities
                .Where(a => a.UserId == DemoUserId)
                .Include(a => a.Author)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();

            var syncStatus = await _context.JiraSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == DemoUserId);

            var viewModel = new JiraActivityViewModel
            {
                Activities = activities,
                SyncStatus = syncStatus,
                AssignedTaskCount = activities.Count(a =>
                    a.ActivityType.ToLower() == "assigned"),
                CompletedTaskCount = activities.Count(a =>
                    a.ActivityType.ToLower() == "completed")
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Connect()
        {
            var status = await _context.JiraSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == DemoUserId);

            if (status == null)
            {
                status = new JiraSyncStatus
                {
                    UserId = DemoUserId
                };

                _context.JiraSyncStatuses.Add(status);
            }

            status.IsConnected = true;
            status.ErrorMessage = string.Empty;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Synchronise()
        {
            var status = await _context.JiraSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == DemoUserId);

            if (status == null || !status.IsConnected)
            {
                if (status != null)
                {
                    status.LastSyncSuccessful = false;
                    status.ErrorMessage = "Connect the demo Jira account before synchronising.";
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
        public async Task<IActionResult> Disconnect()
        {
            var status = await _context.JiraSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == DemoUserId);

            if (status != null)
            {
                status.IsConnected = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> SyncStatus()
        {
            var syncStatus = await _context.JiraSyncStatuses
                .FirstOrDefaultAsync(s => s.UserId == DemoUserId);

            var viewModel = new JiraActivityViewModel
            {
                SyncStatus = syncStatus
            };

            return View(viewModel);
        }
    }
}

