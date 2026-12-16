using System.Security.Claims;
using EngageTrack.Controllers;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack2._0.Tests;

public class GroupChangeRequestDashboardTests
{
    [Fact]
    public async Task Dashboards_ShowAndFilterPendingRequests_NotStoredFlags()
    {
        await using var context = CreateContext();
        SeedRequests(context);
        await context.SaveChangesAsync();
        var supervisor = new SupervisorController(context, CreateCurrentStudent())
        {
            ControllerContext = new ControllerContext { HttpContext = CreateHttpContext(201) }
        };
        var moduleLeader = new ModuleLeaderController(context);

        var supervisorRows = GetRows(await supervisor.Index(null));
        Assert.Equal(3, supervisorRows.Count);
        Assert.True(supervisorRows.Single(row => row.Group.GroupId == 1).HasPendingChangeRequest);
        Assert.False(supervisorRows.Single(row => row.Group.GroupId == 2).HasPendingChangeRequest);
        Assert.False(supervisorRows.Single(row => row.Group.GroupId == 4).HasPendingChangeRequest);
        Assert.Equal(1, Assert.Single(GetRows(await supervisor.Index(null, crf: true))).Group.GroupId);

        var leaderRows = GetRows(await moduleLeader.Index());
        Assert.True(leaderRows.Single(row => row.Group.GroupId == 1).HasPendingChangeRequest);
        Assert.False(leaderRows.Single(row => row.Group.GroupId == 2).HasPendingChangeRequest);
        Assert.Equal(new[] { 1, 3 }, GetRows(await moduleLeader.Index(crf: true))
            .Select(row => row.Group.GroupId).OrderBy(id => id).ToArray());

        (await context.GroupChangeRequests.SingleAsync(request => request.RequestId == 1)).Status = "Withdrawn";
        await context.SaveChangesAsync();
        Assert.False(GetRows(await supervisor.Index(null)).Single(row => row.Group.GroupId == 1).HasPendingChangeRequest);
        Assert.Empty(GetRows(await supervisor.Index(null, crf: true)));
    }

    [Fact]
    public async Task Review_ListsOnlyPendingRequestsForStaffAndSelectedGroup()
    {
        await using var context = CreateContext();
        SeedRequests(context);
        await context.SaveChangesAsync();
        var supervisor = new GroupChangeRequestsController(context, CreateCurrentStudent())
        {
            ControllerContext = new ControllerContext { HttpContext = CreateHttpContext(201) }
        };
        var leader = new GroupChangeRequestsController(context, CreateCurrentStudent())
        {
            ControllerContext = new ControllerContext { HttpContext = CreateHttpContext(203) }
        };

        var supervisorRequests = GetRequests(await supervisor.Review());
        Assert.Equal(1, Assert.Single(supervisorRequests).RequestId);
        Assert.Empty(GetRequests(await supervisor.Review(3)));
        Assert.Empty(GetRequests(await supervisor.Review(2)));
        Assert.Equal(3, Assert.Single(GetRequests(await leader.Review(3))).RequestId);
        Assert.Equal(2, GetRequests(await leader.Review()).Count);
    }

    [Fact]
    public void DashboardQuery_TranslatesToMySqlIncludingPendingFilter()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySql("Server=localhost;Database=unused;User Id=unused;Password=unused;",
                new MySqlServerVersion(new Version(8, 0, 36)))
            .Options;
        using var context = new ApplicationDbContext(options);

        var query = GroupDashboardRow.CreateQuery(context.Groups, context.GroupChangeRequests, onlyPending: true);
        var sql = query.ToQueryString();

        Assert.Contains("GroupChangeRequests", sql);
        Assert.Contains("Pending", sql);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static void SeedRequests(ApplicationDbContext context)
    {
        context.Users.AddRange(
            new User { UserId = 101, UserName = "Student", UserEmail = "student@example.com", UserRole = "Student" },
            new User { UserId = 201, UserName = "Supervisor", UserRole = "Supervisor" },
            new User { UserId = 202, UserName = "Other Supervisor", UserRole = "Supervisor" },
            new User { UserId = 203, UserName = "Module Leader", UserRole = "ModuleLeader" });
        context.Groups.AddRange(
            new Group { GroupId = 1, GroupName = "Pending", SupervisorId = 201, GroupChangeRequest = false },
            new Group { GroupId = 2, GroupName = "Decided", SupervisorId = 201, GroupChangeRequest = true },
            new Group { GroupId = 3, GroupName = "Other", SupervisorId = 202 },
            new Group { GroupId = 4, GroupName = "No requests", SupervisorId = 201, GroupChangeRequest = true });
        context.GroupChangeRequests.AddRange(
            new GroupChangeRequest { RequestId = 1, GroupId = 1, StudentId = 101, Reason = "Pending reason", Status = "Pending" },
            new GroupChangeRequest { RequestId = 2, GroupId = 2, StudentId = 101, Reason = "Rejected reason", Status = "Rejected" },
            new GroupChangeRequest { RequestId = 3, GroupId = 3, StudentId = 101, Reason = "Other reason", Status = "Pending" });
    }

    private static List<GroupDashboardRow> GetRows(IActionResult result) =>
        Assert.IsType<List<GroupDashboardRow>>(Assert.IsType<ViewResult>(result).Model);

    private static List<GroupChangeRequestRow> GetRequests(IActionResult result) =>
        Assert.IsType<List<GroupChangeRequestRow>>(Assert.IsType<ViewResult>(result).Model);

    private static CurrentStudent CreateCurrentStudent() => new(A.Fake<IWebHostEnvironment>());

    private static HttpContext CreateHttpContext(int userId) => new DefaultHttpContext
    {
        User = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "Test"))
    };
}
