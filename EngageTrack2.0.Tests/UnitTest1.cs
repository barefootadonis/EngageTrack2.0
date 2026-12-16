using EngageTrack.Controllers;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EngageTrack2._0.Tests;

public class UnitTest1
{
    private static ApplicationDbContext CreateContext()  //Generate a new in-memory database context for testing
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GroupOverview_ReturnsView_WhenGroupExists()
    {
        // Arrange
        await using var context = CreateContext();
        context.Groups.Add(new Group
        {
            GroupId = 1,
            GroupName = "Test Group"
        });
        await context.SaveChangesAsync();
        
        var controller = new ModuleLeaderController(context);
        // Act
        var result = await controller.GroupOverview(1);

        // Assert
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task GetSupervisorGroups_ReturnsOnlyAssignedGroup()
    {
        await using var context = CreateContext();
        context.Groups.AddRange(
            new Group
            {
                GroupId = 1,
                GroupName = "Assigned Group",
                SupervisorId = 1
            },
            new Group
            {
                GroupId = 2,
                GroupName = "Unassigned Group",
                SupervisorId = 2
            });
        await context.SaveChangesAsync();

        var service = new GroupService(context);

        var groups = await service.GetSupervisorGroupsAsync(1);

        Assert.Single(groups);
        Assert.Equal("Assigned Group", groups[0].GroupName);
    }

    [Fact]
    public void SearchGroups_ReturnsMatchingGroups()
    {
        var groups = new List<Group>
        {
            new() { GroupName = "Test Group" },
            new() { GroupName = "Another Group" }
        };

        var result = GroupService.SearchGroups(groups, "Test");

        Assert.Single(result);
        Assert.Equal("Test Group", result[0].GroupName);
    }

    [Fact]
    public void FilterGroups_ReturnsFilteredGroups()
    {
        var groups = new List<Group>
        {
            new() { GroupName = "Test Group", SupervisorId = 1 },
            new() { GroupName = "Another Group", SupervisorId = 2 }
        };

        var result = GroupService.FilterGroups(groups, 1);

        Assert.Single(result);
        Assert.Equal("Test Group", result[0].GroupName);
    }

    [Fact]
    public void SearchGroups_ReturnsAllGroups_WhenSearchTermIsEmpty()
    {
        var groups = new List<Group>
        {
            new() { GroupName = "Test Group" },
            new() { GroupName = "Another Group" }
        };

        var result = GroupService.SearchGroups(groups, string.Empty);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetStudentProfileAsync_ReturnsStudentDetails()
    {
        await using var context = CreateContext();
        var profile = new StudentProfile
        {
            Skills = "C#, ASP.NET, React, SQL"
        };
        context.StudentProfiles.Add(profile);
        await context.SaveChangesAsync();

        var service = new GroupService(context);

        var result = await service.GetStudentProfileAsync(profile.ProfileId);

        Assert.NotNull(result);
        Assert.Equal("C#, ASP.NET, React, SQL", result.Skills);
    }

    [Fact]
    public async Task EditProfile_GetAndPost_CreateProfileForCurrentStudent()
    {
        await using var context = CreateContext();
        context.Users.Add(new User { UserId = 901, UserName = "Student", UserRole = "Student" });
        await context.SaveChangesAsync();
        var controller = CreateProfileController(context, 901);

        var edit = Assert.IsType<ViewResult>(await controller.EditProfile());
        Assert.IsType<EditStudentProfileInput>(edit.Model);
        var result = Assert.IsType<RedirectToActionResult>(await controller.EditProfile(new EditStudentProfileInput
        {
            FirstName = "Ava",
            LastName = "Student",
            Email = "ava@example.com",
            PhoneNumber = "123",
            Skills = "C#"
        }));

        Assert.Equal("Index", result.ActionName);
        var saved = Assert.Single(await context.StudentProfiles.ToListAsync());
        Assert.Equal(901, saved.UserId);
        Assert.Equal(901, saved.StudentId);
        Assert.Equal("Ava", saved.FirstName);
        Assert.Equal("C#", saved.Skills);
    }

    [Fact]
    public async Task EditProfile_UpdatesOwnProfileWithoutChangingOwnership()
    {
        await using var context = CreateContext();
        context.Users.Add(new User { UserId = 901, UserName = "Student", UserRole = "Student" });
        context.StudentProfiles.Add(new StudentProfile { UserId = 901, StudentId = 901, Skills = "Old" });
        await context.SaveChangesAsync();
        var controller = CreateProfileController(context, 901);

        var edit = Assert.IsType<ViewResult>(await controller.EditProfile());
        Assert.Equal("Old", Assert.IsType<EditStudentProfileInput>(edit.Model).Skills);
        await controller.EditProfile(new EditStudentProfileInput { Skills = "New" });

        var saved = Assert.Single(await context.StudentProfiles.ToListAsync());
        Assert.Equal(901, saved.UserId);
        Assert.Equal(901, saved.StudentId);
        Assert.Equal("New", saved.Skills);
        Assert.Equal(string.Empty, saved.PhoneNumber);
    }

    [Fact]
    public async Task GroupMemberProfile_ShowsSelectedStudentOnlyToAssignedStaff()
    {
        await using var context = CreateContext();
        context.Users.AddRange(
            new User { UserId = 901, UserName = "Student", UserRole = "Student" },
            new User { UserId = 902, UserName = "Supervisor", UserRole = "Supervisor" },
            new User { UserId = 903, UserName = "Other Supervisor", UserRole = "Supervisor" },
            new User { UserId = 904, UserName = "Module Leader", UserRole = "ModuleLeader" });
        context.Groups.Add(new Group { GroupId = 90, GroupName = "Group", SupervisorId = 902 });
        context.GroupMemberships.Add(new GroupMembership { GroupId = 90, StudentId = 901 });
        context.StudentProfiles.Add(new StudentProfile { UserId = 901, StudentId = 901, Skills = "Student skills" });
        await context.SaveChangesAsync();
        var supervisor = CreateProfileController(context, 902);
        var otherSupervisor = CreateProfileController(context, 903);
        var moduleLeader = CreateProfileController(context, 904);

        Assert.IsType<ViewResult>(await moduleLeader.Index(901));
        Assert.Equal(901, Assert.IsType<User>(moduleLeader.ViewData["User"]).UserId);
        Assert.IsType<ViewResult>(await supervisor.Index(901));
        Assert.Equal(901, Assert.IsType<User>(supervisor.ViewData["User"]).UserId);
        Assert.Equal("Student skills", Assert.IsType<StudentProfile>(supervisor.ViewData["StudentProfile"]).Skills);
        Assert.Equal(false, supervisor.ViewData["CanEdit"]);
        Assert.IsType<NotFoundResult>(await otherSupervisor.Index(901));
        Assert.IsType<ForbidResult>(await supervisor.EditProfile());
        Assert.IsType<ForbidResult>(await supervisor.EditProfile(new EditStudentProfileInput { Skills = "Changed" }));
        Assert.Equal("Student skills", (await context.StudentProfiles.SingleAsync()).Skills);
    }

    [Fact]
    public async Task GroupDetails_ExposesEachMemberStudentId()
    {
        await using var context = CreateContext();
        context.Users.AddRange(
            new User { UserId = 901, UserName = "Student", UserRole = "Student" },
            new User { UserId = 902, UserName = "Supervisor", UserRole = "Supervisor" });
        context.Groups.Add(new Group { GroupId = 90, GroupName = "Group", SupervisorId = 902 });
        context.GroupMemberships.Add(new GroupMembership { GroupId = 90, StudentId = 901 });
        await context.SaveChangesAsync();
        var environment = A.Fake<IWebHostEnvironment>();
        var controller = new GroupsController(context, new CurrentStudent(environment))
        {
            ControllerContext = new ControllerContext { HttpContext = CreateHttpContext(902) }
        };

        var result = Assert.IsType<ViewResult>(await controller.Details(90));
        var model = Assert.IsType<GroupPreviewInput>(result.Model);
        Assert.Equal(901, Assert.Single(model.Members).StudentId);
    }

    private static StudentProfileController CreateProfileController(ApplicationDbContext context, int userId)
    {
        var environment = A.Fake<IWebHostEnvironment>();
        return new StudentProfileController(context, new CurrentStudent(environment))
        {
            ControllerContext = new ControllerContext { HttpContext = CreateHttpContext(userId) }
        };
    }

    private static HttpContext CreateHttpContext(int userId)
    {
        return new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "Test"))
        };
    }
}
