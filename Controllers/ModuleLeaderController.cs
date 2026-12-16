using EngageTrack.Data;
using EngageTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace EngageTrack.Controllers
{
    [Authorize(Roles = "ModuleLeader")]
    public class ModuleLeaderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModuleLeaderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchTerm = null, bool noActivity = false, bool crf = false)
        {
            var groups = _context.Groups.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();
                groups = groups.Where(group =>
                    group.GroupName.Contains(searchTerm) ||
                    group.ProjectName.Contains(searchTerm) ||
                    (group.ProjectSummary != null && group.ProjectSummary.Contains(searchTerm)));
            }

            if (noActivity)
            {
                groups = groups.Where(group => !group.GroupIsActive);
            }

            var rows = GroupDashboardRow.CreateQuery(groups, _context.GroupChangeRequests, crf);

            ViewData["SearchTerm"] = searchTerm;
            ViewData["NoActivity"] = noActivity;
            ViewData["Crf"] = crf;

            return View(await rows.ToListAsync());
        }

        public async Task<IActionResult> GroupOverview(int id)
        {
            var group = await _context.Groups
                .Include(g => g.Supervisor)
                //.Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.GroupId == id);

            if (group == null)
            {
                return NotFound();
            }

            var members = await (
            from membership in _context.GroupMemberships
            join user in _context.Users on membership.StudentId equals user.UserId
            join profile in _context.StudentProfiles on user.UserId equals profile.UserId into profiles
            from profile in profiles.DefaultIfEmpty()
            where membership.GroupId == id
            orderby user.UserName
            select new GroupMemberViewModel
            {
                StudentId = user.UserId,
                UserName = user.UserName,
                UserEmail = user.UserEmail,
                StudentJob = membership.StudentJob ?? "",
                Skills = profile != null ? profile.Skills : "",
                PhoneNumber = profile != null ? profile.PhoneNumber : "",
                HasProfile = profile != null 
            }
        ).ToListAsync();

            ViewBag.GroupMembers = members;
            return View(new GroupOverview
            {
                Group = group,
                Members = members
            });
        }
    }
}
