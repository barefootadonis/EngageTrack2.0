using EngageTrack.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Controllers
{
    public class ModuleLeaderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModuleLeaderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var groups = await _context.Groups
                .Include(g => g.Supervisor)
                .Include(g => g.Members)
                .ToListAsync();

            return View(groups);
        }

        public async Task<IActionResult> GroupOverview(int id)
        {
            var group = await _context.Groups
                .Include(g => g.Supervisor)
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.GroupId == id);

            if (group == null)
            {
                return NotFound();
            }

            return View(group);
        }
    }
}
