using EngageTrack.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Controllers
{
    public class StudentProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int USER_ID = 1004; // User 1004 - Theo Williams

        public StudentProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == USER_ID);
            var studentProfile = await _context.StudentProfiles.FirstOrDefaultAsync(sp => sp.UserId == USER_ID);

            if (user == null)
            {
                return NotFound("Student not found");
            }

            ViewBag.User = user;
            ViewBag.StudentProfile = studentProfile;
            return View();
        }

        public async Task<IActionResult> EditProfile()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == USER_ID);
            var studentProfile = await _context.StudentProfiles.FirstOrDefaultAsync(sp => sp.UserId == USER_ID);

            if (user == null)
            {
                return NotFound("Student not found");
            }

            ViewBag.User = user;
            ViewBag.StudentProfile = studentProfile;
            return View();
        }

        public async Task<IActionResult> ViewProfile()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == USER_ID);
            var studentProfile = await _context.StudentProfiles.FirstOrDefaultAsync(sp => sp.UserId == USER_ID);

            if (user == null)
            {
                return NotFound("Student not found");
            }

            ViewBag.User = user;
            ViewBag.StudentProfile = studentProfile;
            return View();
        }
    }
}

