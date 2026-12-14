using EngageTrack.Data;
using EngageTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Services
{
    public class GroupService
    {
        private readonly ApplicationDbContext _context;

        public GroupService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Group>> GetSupervisorGroupsAsync(int supervisorId)
        {
            return await _context.Groups
                .Where(g => g.SupervisorId == supervisorId)
                .AsNoTracking()
                .ToListAsync();
        }

        public static List<Group> SearchGroups(IEnumerable<Group> groups, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return groups.ToList();
            }

            return groups
                .Where(g => g.GroupName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public static List<Group> FilterGroups(IEnumerable<Group> groups, int supervisorId)
        {
            return groups
                .Where(g => g.SupervisorId == supervisorId)
                .ToList();
        }

        public async Task<StudentProfile?> GetStudentProfileAsync(int profileId)
        {
            return await _context.StudentProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProfileId == profileId);
        }
    }
}

