using System.Data;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

[Authorize]

public class GroupChangeRequestsController : Controller
{
    private const string Pending = GroupChangeRequest.PendingStatus;
    private const string Accepted = "Accepted";
    private const string Rejected = "Rejected";
    private const string Withdrawn = "Withdrawn";

    private readonly ApplicationDbContext _context;
    private readonly CurrentStudent _currentStudent;

    public GroupChangeRequestsController(
        ApplicationDbContext context,
        CurrentStudent currentStudent)
    {
        _context = context;
        _currentStudent = currentStudent;
    }

    private IQueryable<User> Students()
    {
        return _context.Users.Where(user => user.UserRole == "Student");
    }

    private IQueryable<Group> ActiveGroupsFor(int studentId)
    {
        return _context.Groups.Where(group =>
            group.GroupIsActive &&
            _context.GroupMemberships.Any(membership =>
                membership.GroupId == group.GroupId &&
                membership.StudentId == studentId));
    }

    private IQueryable<GroupChangeRequest> RequestsForStaff(int staffId)
    {
        return _context.GroupChangeRequests.Where(request =>
            _context.Users.Any(user => user.UserId == staffId &&
                (user.UserRole == "ModuleLeader" ||
                 (user.UserRole == "Supervisor" &&
                  _context.Groups.Any(group =>
                      group.GroupId == request.GroupId &&
                      group.SupervisorId == staffId)))));
    }

    private Task<List<GroupChangeRequestRow>> LoadRows(
        IQueryable<GroupChangeRequest> requests)
    {
        return (
            from request in requests
            join student in _context.Users on request.StudentId equals student.UserId
            join currentGroup in _context.Groups on request.GroupId equals currentGroup.GroupId
            orderby request.DateSubmitted descending, request.RequestId descending
            select new GroupChangeRequestRow(
                request.RequestId,
                student.UserName,
                student.UserEmail,
                currentGroup.GroupName,
                request.Reason,
                request.Status,
                request.DateSubmitted,
                request.Notes)
        ).ToListAsync();
    }

    private async Task<IActionResult> ShowStudentPage(int studentId)
    {
        var student = await Students().AsNoTracking()
            .SingleOrDefaultAsync(user => user.UserId == studentId);

        if (student is null)
        {
            return Forbid();
        }

        var activeGroups = await ActiveGroupsFor(studentId)
            .Select(group => group.GroupName)
            .Take(2)
            .ToListAsync();

        if (activeGroups.Count > 1)
        {
            return Conflict("Your account is in more than one active group.");
        }

        var history = await LoadRows(_context.GroupChangeRequests
            .Where(request => request.StudentId == studentId));

        return View("Index", new StudentGroupChangePage(
            student.UserName,
            activeGroups.SingleOrDefault(),
            history));
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (_currentStudent.GetUserId(User) is not int studentId)
        {
            return Unauthorized();
        }

        return await ShowStudentPage(studentId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(string? reason)
    {
        if (_currentStudent.GetUserId(User) is not int studentId)
        {
            return Unauthorized();
        }

        if (!await Students().AnyAsync(user => user.UserId == studentId))
        {
            return Forbid();
        }

        reason = reason?.Trim();

        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 1000)
        {
            ModelState.AddModelError("", "Enter a reason using 1 to 1,000 characters.");
            ViewData["Reason"] = reason;
            return await ShowStudentPage(studentId);
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var groupIds = await ActiveGroupsFor(studentId)
            .Select(group => group.GroupId)
            .Take(2)
            .ToListAsync();

        if (groupIds.Count != 1)
        {
            return Conflict("You need one active group to submit a request.");
        }

        var hasPending = await _context.GroupChangeRequests.AnyAsync(request =>
            request.StudentId == studentId && request.Status == Pending);

        if (hasPending)
        {
            TempData["GroupChangeMessage"] = "You already have a pending request.";
            return RedirectToAction(nameof(Index));
        }

        _context.GroupChangeRequests.Add(new GroupChangeRequest
        {
            StudentId = studentId,
            GroupId = groupIds[0],
            Reason = reason,
            Status = Pending,
            DateSubmitted = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["GroupChangeMessage"] = "Group change request submitted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id)
    {
        if (_currentStudent.GetUserId(User) is not int studentId)
        {
            return Unauthorized();
        }

        var changed = await _context.GroupChangeRequests
            .Where(request => request.RequestId == id &&
                request.StudentId == studentId && request.Status == Pending)
            .ExecuteUpdateAsync(update => update
                .SetProperty(request => request.Status, Withdrawn));

        TempData["GroupChangeMessage"] = changed == 1
            ? "Request withdrawn. You can now send another."
            : "That request is no longer available to withdraw.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Review(int? groupId = null)
    {
        if (_currentStudent.GetStaffUserId(User) is not int staffId)
        {
            return Unauthorized();
        }

        if (!await _context.Users.AnyAsync(user => user.UserId == staffId &&
            (user.UserRole == "Supervisor" || user.UserRole == "ModuleLeader")))
        {
            return Forbid();
        }

        var pendingRequests = RequestsForStaff(staffId)
            .Where(request => request.Status == Pending);
        if (groupId.HasValue)
        {
            pendingRequests = pendingRequests.Where(request => request.GroupId == groupId.Value);
        }

        var requests = await LoadRows(pendingRequests);

        var requestGroups = await pendingRequests
            .Select(request => new
            {
                request.RequestId,
                request.GroupId
            })
            .ToListAsync();

        var availableGroups = await _context.Groups
            .AsNoTracking()
            .Where(group => group.GroupIsActive)
            .Where(group => _context.GroupMemberships.Count(member => member.GroupId == group.GroupId) < 5)
            .OrderBy(group => group.GroupName)
            .ToListAsync();

        ViewBag.DestinationGroups = requestGroups.ToDictionary(
            request => request.RequestId,
            request => availableGroups
                .Where(group => group.GroupId != request.GroupId)
                .ToList()
            );

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(int id, string decision, string? notes, int? targetGroupId, string? newGroupName, string? newProjectName, string? newProjectSummary)
    {
        if (_currentStudent.GetStaffUserId(User) is not int staffId)
        {
            return Unauthorized();
        }

        if (decision != Accepted && decision != Rejected)
        {
            return BadRequest("Choose Accept or Reject.");
        }

        IActionResult Fail(string message)
        {
            TempData["GroupChangeMessage"] = message;
            return RedirectToAction(nameof(Review));
        }

        notes = notes?.Trim();
        if (notes?.Length > 1000)
        {
            return Fail("Notes must be 1,000 characters or less.");
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var request = await RequestsForStaff(staffId)
            .SingleOrDefaultAsync(request =>
                request.RequestId == id &&
                request.Status == Pending);

        if (request is null)
        {
            return Fail("That request is no longer available to review.");
        }

        if (decision == Rejected)
        {
            request.Status = Rejected;
            request.Notes = notes;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["GroupChangeMessage"] = "Request rejected.";

            return RedirectToAction(nameof(Review));
        }

        if (targetGroupId is null)
        {
            return Fail("Select a destination group.");
        }

        var originalGroup = await _context.Groups
            .SingleOrDefaultAsync(group =>
                group.GroupId == request.GroupId &&
                group.GroupIsActive);

        if (originalGroup is null)
        {
            return Fail("The student's original group is no longer active.");
        }

        var activeMemberships = await _context.GroupMemberships
            .Where(member => member.StudentId == request.StudentId &&
                _context.Groups.Any(group =>
                    group.GroupId == member.GroupId &&
                    group.GroupIsActive))
            .Take(2)
            .ToListAsync();

        if (activeMemberships.Count != 1 ||
            activeMemberships[0].GroupId != request.GroupId)
        {
            return Fail("The student's group membership has changed.");
        }

        var oldMembership = activeMemberships[0];

        Group destinationGroup;
        string studentRole = "developer";

        if (targetGroupId == -1)
        {
            if (string.IsNullOrWhiteSpace(newGroupName) ||
                string.IsNullOrWhiteSpace(newProjectName) ||
                string.IsNullOrWhiteSpace(newProjectSummary))
            {
                return Fail("Complete all the new group details.");
            }

            if (!await _context.Users.AnyAsync(user =>
                user.UserId == originalGroup.SupervisorId &&
                user.UserRole == "Supervisor"))
            {
                return Fail("The original group has no valid supervisor.");
            }

            destinationGroup = new Group
            {
                GroupName = newGroupName.Trim(),
                ProjectName = newProjectName.Trim(),
                ProjectSummary = newProjectSummary.Trim(),
                ModuleName = originalGroup.ModuleName,
                SupervisorId = originalGroup.SupervisorId,
                GroupIsActive = true,
                DateCreated = DateTime.UtcNow
            };

            _context.Groups.Add(destinationGroup);
        }

        else
        {
            if (targetGroupId == request.GroupId)
            {
                return Fail("Select a different group.");
            }

            var existingGroup = await _context.Groups
                .SingleOrDefaultAsync(group =>
                    group.GroupId == targetGroupId &&
                    group.GroupIsActive);

            if (existingGroup is null)
            {
                return Fail("The selected group is no longer available.");
            }

            var memberCount = await _context.GroupMemberships
                .CountAsync(member =>
                    member.GroupId == existingGroup.GroupId);

            if (memberCount >= 5)
            {
                return Fail("The selected group is full.");
            }

            var alreadyMember = await _context.GroupMemberships
                .AnyAsync(member =>
                    member.GroupId == existingGroup.GroupId &&
                    member.StudentId == request.StudentId);

            if (alreadyMember)
            {
                return Fail("The student already belongs to this group.");
            }

            destinationGroup = existingGroup;
        }

        var hasRemainingMembers = await _context.GroupMemberships
        .AnyAsync(member =>
            member.GroupId == originalGroup.GroupId &&
            member.StudentId != request.StudentId);

        _context.GroupMemberships.Remove(oldMembership);

        _context.GroupMemberships.Add(new GroupMembership
        {
            Group = destinationGroup,
            StudentId = request.StudentId,
            StudentJob = studentRole
        });

        if (!hasRemainingMembers)
        {
            originalGroup.GroupIsActive = false;
        }

        request.Status = Accepted;
        request.Notes = notes;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["GroupChangeMessage"] = $"Student successfully transferred to {destinationGroup.GroupName}.";

        return RedirectToAction(nameof(Review));
    }
}