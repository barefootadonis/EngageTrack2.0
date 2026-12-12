using EngageTrack.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EngageTrack.Models;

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
            var profiles = await _context.StudentProfiles.ToListAsync();

            foreach(var profile in profiles)
            {
                Console.WriteLine($"UserId={profile.UserId}, ProfileId={profile.ProfileId}");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == USER_ID);
            var studentProfile = await _context.StudentProfiles.FirstOrDefaultAsync(sp => sp.UserId == USER_ID);
             
            ViewBag.User = user;
            ViewBag.StudentProfile = studentProfile;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(StudentProfile model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            //var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == USER_ID);
            var existingProfile = await _context.StudentProfiles.FirstOrDefaultAsync(sp => sp.UserId == USER_ID);

            if (existingProfile == null)
            {
                _context.StudentProfiles.Add(model);
            }
            else
            {
                existingProfile.FirstName = model.FirstName;
                existingProfile.LastName = model.LastName;
                existingProfile.Email = model.Email;
                existingProfile.PhoneNumber = model.PhoneNumber;
                existingProfile.Skills = model.Skills;
                existingProfile.LastUpdated = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewProfile));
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

