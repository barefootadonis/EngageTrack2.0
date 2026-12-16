using System.Security.Claims;
using EngageTrack.Controllers;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Services;
using EngageTrack.Slices.Controllers;
using EngageTrack.Slices.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace EngageTrack.Tests;

public sealed class ActivityAndInactivityTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static ClaimsPrincipal CreateStudentPrincipal(int studentId) =>
        new(new ClaimsIdentity(
        [
            new Claim("EngageTrackUserId", studentId.ToString()),
            new Claim(ClaimTypes.Role, "Student")
        ], "TestAuthentication"));

    private static ClaimsPrincipal CreateSupervisorPrincipal(int supervisorId) =>
        new(new ClaimsIdentity(
        [
            new Claim("EngageTrackUserId", supervisorId.ToString()),
            new Claim(ClaimTypes.Role, "Supervisor")
        ], "TestAuthentication"));

    private static InactivityController CreateInactivityController(
        ApplicationDbContext context,
        int supervisorId)
    {
        var httpContext = new DefaultHttpContext
        {
            User = CreateSupervisorPrincipal(supervisorId)
        };
        var controller = new InactivityController(
            new InactivityTriggerService(context),
            new CurrentStudent(A.Fake<IWebHostEnvironment>()),
            context)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            },
            TempData = new TempDataDictionary(
                httpContext,
                A.Fake<ITempDataProvider>())
        };

        return controller;
    }

    private static GitHubActivityController CreateGitHubController(
        ApplicationDbContext context,
        int studentId)
    {
        var controller = new GitHubActivityController(
            context,
            new CurrentStudent(A.Fake<IWebHostEnvironment>()))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = CreateStudentPrincipal(studentId)
                }
            }
        };

        return controller;
    }

    private static JiraActivityController CreateJiraController(
        ApplicationDbContext context,
        int studentId)
    {
        var controller = new JiraActivityController(
            context,
            new CurrentStudent(A.Fake<IWebHostEnvironment>()))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = CreateStudentPrincipal(studentId)
                }
            }
        };

        return controller;
    }

    private static User CreateStudent(int id) => new()
    {
        UserId = id,
        UserName = $"Student {id}",
        UserEmail = $"student{id}@example.test",
        UserRole = "Student"
    };

    [Fact]
    public async Task GitHubDemoConnectionFlow_UpdatesOnlySignedInStudentsStatus()
    {
        await using var context = CreateContext();
        const int studentId = 91003;
        context.Users.Add(CreateStudent(studentId));
        await context.SaveChangesAsync();
        var controller = CreateGitHubController(context, studentId);

        var connectResult = await controller.Connect();
        var status = await context.GitHubSyncStatuses.SingleAsync();
        Assert.IsType<RedirectToActionResult>(connectResult);
        Assert.True(status.IsConnected);

        var syncResult = await controller.Synchronise();
        Assert.IsType<RedirectToActionResult>(syncResult);
        Assert.True(status.LastSyncSuccessful);
        Assert.NotNull(status.LastSuccessfulSync);
        Assert.Equal(string.Empty, status.ErrorMessage);

        var disconnectResult = await controller.Disconnect();
        Assert.IsType<RedirectToActionResult>(disconnectResult);
        Assert.False(status.IsConnected);
    }

    [Fact]
    public async Task GitHubSynchronise_ReportsErrorWhenDemoAccountIsNotConnected()
    {
        await using var context = CreateContext();
        const int studentId = 91004;
        context.Users.Add(CreateStudent(studentId));
        context.GitHubSyncStatuses.Add(new GitHubSyncStatus
        {
            UserId = studentId,
            IsConnected = false,
            LastSyncSuccessful = true,
            ErrorMessage = string.Empty
        });
        await context.SaveChangesAsync();

        var result = await CreateGitHubController(context, studentId).Synchronise();

        var status = await context.GitHubSyncStatuses.SingleAsync();
        Assert.IsType<RedirectToActionResult>(result);
        Assert.False(status.LastSyncSuccessful);
        Assert.Equal("Connect the demo GitHub account before synchronising.", status.ErrorMessage);
    }

    [Fact]
    public async Task JiraDemoConnectionFlow_UpdatesOnlySignedInStudentsStatus()
    {
        await using var context = CreateContext();
        const int studentId = 92003;
        context.Users.Add(CreateStudent(studentId));
        await context.SaveChangesAsync();
        var controller = CreateJiraController(context, studentId);

        var connectResult = await controller.Connect();
        var status = await context.JiraSyncStatuses.SingleAsync();
        Assert.IsType<RedirectToActionResult>(connectResult);
        Assert.True(status.IsConnected);

        var syncResult = await controller.Synchronise();
        Assert.IsType<RedirectToActionResult>(syncResult);
        Assert.True(status.LastSyncSuccessful);
        Assert.NotNull(status.LastSuccessfulSync);
        Assert.Equal(string.Empty, status.ErrorMessage);

        var disconnectResult = await controller.Disconnect();
        Assert.IsType<RedirectToActionResult>(disconnectResult);
        Assert.False(status.IsConnected);
    }

    [Fact]
    public async Task JiraSynchronise_ReportsErrorWhenDemoAccountIsNotConnected()
    {
        await using var context = CreateContext();
        const int studentId = 92004;
        context.Users.Add(CreateStudent(studentId));
        context.JiraSyncStatuses.Add(new JiraSyncStatus
        {
            UserId = studentId,
            IsConnected = false,
            LastSyncSuccessful = true,
            ErrorMessage = string.Empty
        });
        await context.SaveChangesAsync();

        var result = await CreateJiraController(context, studentId).Synchronise();

        var status = await context.JiraSyncStatuses.SingleAsync();
        Assert.IsType<RedirectToActionResult>(result);
        Assert.False(status.LastSyncSuccessful);
        Assert.Equal("Connect the demo Jira account before synchronising.", status.ErrorMessage);
    }

    [Fact]
    public async Task SaveFollowUp_PersistsNoteForStudentAssignedToSupervisor()
    {
        await using var context = CreateContext();
        const int supervisorId = 95001;
        const int studentId = 95011;
        context.Users.Add(CreateStudent(studentId));
        context.Groups.Add(new Group
        {
            GroupId = 9501,
            GroupName = "Assigned Team",
            SupervisorId = supervisorId
        });
        context.GroupMemberships.Add(new GroupMembership
        {
            GroupId = 9501,
            StudentId = studentId
        });
        await context.SaveChangesAsync();

        var result = await CreateInactivityController(context, supervisorId)
            .SaveFollowUp(studentId, "Discuss recent activity.");

        var followUp = await context.InactivityFollowUps.SingleAsync();
        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(studentId, followUp.StudentId);
        Assert.Equal(supervisorId, followUp.SupervisorId);
        Assert.Equal("Discuss recent activity.", followUp.Note);
        Assert.False(followUp.IsDismissed);
    }

    [Fact]
    public async Task DismissAlert_MarksExistingFollowUpAndCreatesDismissalForNewAlert()
    {
        await using var context = CreateContext();
        const int supervisorId = 95002;
        const int existingStudentId = 95012;
        const int newStudentId = 95013;
        context.Users.AddRange(CreateStudent(existingStudentId), CreateStudent(newStudentId));
        context.Groups.Add(new Group
        {
            GroupId = 9502,
            GroupName = "Assigned Team",
            SupervisorId = supervisorId
        });
        context.GroupMemberships.AddRange(
            new GroupMembership { GroupId = 9502, StudentId = existingStudentId },
            new GroupMembership { GroupId = 9502, StudentId = newStudentId });
        context.InactivityFollowUps.Add(new InactivityFollowUp
        {
            StudentId = existingStudentId,
            SupervisorId = supervisorId,
            Note = "Follow-up already recorded.",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            IsDismissed = false
        });
        await context.SaveChangesAsync();
        var controller = CreateInactivityController(context, supervisorId);

        var existingResult = await controller.DismissAlert(existingStudentId);
        var newResult = await controller.DismissAlert(newStudentId);

        var followUps = await context.InactivityFollowUps
            .OrderBy(f => f.StudentId)
            .ToListAsync();
        Assert.IsType<RedirectToActionResult>(existingResult);
        Assert.IsType<RedirectToActionResult>(newResult);
        Assert.Equal(2, followUps.Count);
        Assert.All(followUps, followUp => Assert.True(followUp.IsDismissed));
    }

    [Fact]
    public async Task GitHubActivityPage_ShowsOnlySignedInStudentsActivityAndStatus()
    {
        await using var context = CreateContext();
        context.Users.AddRange(CreateStudent(91001), CreateStudent(91002));
        context.GitHubActivities.AddRange(
            new GitHubActivity
            {
                GitHubActivityId = 91001,
                UserId = 91001,
                ActivityType = "Commit",
                Title = "Solar tracker dashboard",
                OccurredAt = DateTime.Now.AddDays(-1),
                Url = "https://github.com"
            },
            new GitHubActivity
            {
                GitHubActivityId = 91002,
                UserId = 91002,
                ActivityType = "Pull Request",
                Title = "Campus map accessibility",
                OccurredAt = DateTime.Now.AddDays(-2),
                Url = "https://github.com"
            });
        context.GitHubSyncStatuses.AddRange(
            new GitHubSyncStatus
            {
                UserId = 91001,
                IsConnected = true,
                LastSyncSuccessful = true,
                LastSuccessfulSync = DateTime.Now.AddHours(-1)
            },
            new GitHubSyncStatus
            {
                UserId = 91002,
                IsConnected = false,
                LastSyncSuccessful = false
            });
        await context.SaveChangesAsync();

        var result = await CreateGitHubController(context, 91001).Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<GitHubActivityViewModel>(view.Model);
        var activity = Assert.Single(model.Activities);
        Assert.Equal(91001, activity.UserId);
        Assert.Equal("Solar tracker dashboard", activity.Title);
        Assert.Equal(1, model.CommitCount);
        Assert.Equal(0, model.PullRequestCount);
        Assert.Equal(91001, model.SyncStatus?.UserId);
        Assert.True(model.SyncStatus?.IsConnected);
        Assert.True(model.SyncStatus?.LastSyncSuccessful);
    }

    [Fact]
    public async Task JiraActivityPage_ShowsOnlySignedInStudentsTasksAndStatus()
    {
        await using var context = CreateContext();
        context.Users.AddRange(CreateStudent(92001), CreateStudent(92002));
        context.JiraActivities.AddRange(
            new JiraActivity
            {
                JiraActivityId = 92001,
                UserId = 92001,
                TaskKey = "ENG-92001",
                Title = "Solar tracker reporting",
                ActivityType = "Assigned",
                OccurredAt = DateTime.Now.AddDays(-1),
                Url = "https://jira.example.test"
            },
            new JiraActivity
            {
                JiraActivityId = 92002,
                UserId = 92002,
                TaskKey = "ENG-92002",
                Title = "Campus map accessibility",
                ActivityType = "Completed",
                OccurredAt = DateTime.Now.AddDays(-2),
                Url = "https://jira.example.test"
            });
        context.JiraSyncStatuses.AddRange(
            new JiraSyncStatus
            {
                UserId = 92001,
                IsConnected = true,
                LastSyncSuccessful = true,
                LastSuccessfulSync = DateTime.Now.AddHours(-1)
            },
            new JiraSyncStatus
            {
                UserId = 92002,
                IsConnected = false,
                LastSyncSuccessful = false
            });
        await context.SaveChangesAsync();

        var result = await CreateJiraController(context, 92001).Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<JiraActivityViewModel>(view.Model);
        var activity = Assert.Single(model.Activities);
        Assert.Equal(92001, activity.UserId);
        Assert.Equal("ENG-92001", activity.TaskKey);
        Assert.Equal("Solar tracker reporting", activity.Title);
        Assert.Equal(1, model.AssignedTaskCount);
        Assert.Equal(0, model.CompletedTaskCount);
        Assert.Equal(92001, model.SyncStatus?.UserId);
        Assert.True(model.SyncStatus?.IsConnected);
        Assert.True(model.SyncStatus?.LastSyncSuccessful);
    }

    [Fact]
    public async Task CheckInactivity_ReportsEachSourceAndOverallActivityCorrectly()
    {
        await using var context = CreateContext();
        const int studentId = 93001;
        context.Users.Add(CreateStudent(studentId));
        context.GitHubActivities.Add(new GitHubActivity
        {
            UserId = studentId,
            ActivityType = "Commit",
            Title = "Recent GitHub contribution",
            OccurredAt = DateTime.Now.AddDays(-2),
            Url = "https://github.com"
        });
        context.JiraActivities.Add(new JiraActivity
        {
            UserId = studentId,
            TaskKey = "ENG-93001",
            Title = "Old Jira task",
            ActivityType = "Completed",
            OccurredAt = DateTime.Now.AddDays(-9),
            Url = "https://jira.example.test"
        });
        await context.SaveChangesAsync();

        var result = await new InactivityTriggerService(context)
            .CheckInactivity(studentId);

        Assert.Equal(studentId, result.UserId);
        Assert.Equal($"Student {studentId}", result.StudentName);
        Assert.False(result.GitHubInactive);
        Assert.True(result.JiraInactive);
        Assert.True(result.IsInactive);
    }

    [Fact]
    public async Task CheckInactivity_ReportsGitHubInactiveWhenOnlyJiraIsRecent()
    {
        await using var context = CreateContext();
        const int studentId = 93003;
        context.Users.Add(CreateStudent(studentId));
        context.GitHubActivities.Add(new GitHubActivity
        {
            UserId = studentId,
            ActivityType = "Commit",
            Title = "Old GitHub contribution",
            OccurredAt = DateTime.Now.AddDays(-9),
            Url = "https://github.com"
        });
        context.JiraActivities.Add(new JiraActivity
        {
            UserId = studentId,
            TaskKey = "ENG-93003",
            Title = "Recent Jira task",
            ActivityType = "Assigned",
            OccurredAt = DateTime.Now.AddDays(-1),
            Url = "https://jira.example.test"
        });
        await context.SaveChangesAsync();

        var result = await new InactivityTriggerService(context)
            .CheckInactivity(studentId);

        Assert.True(result.GitHubInactive);
        Assert.False(result.JiraInactive);
        Assert.True(result.IsInactive);
    }

    [Fact]
    public async Task CheckInactivity_ReturnsActiveWhenBothSourcesHaveRecentActivity()
    {
        await using var context = CreateContext();
        const int studentId = 93002;
        context.Users.Add(CreateStudent(studentId));
        context.GitHubActivities.Add(new GitHubActivity
        {
            UserId = studentId,
            ActivityType = "Commit",
            Title = "Recent GitHub contribution",
            OccurredAt = DateTime.Now.AddDays(-1),
            Url = "https://github.com"
        });
        context.JiraActivities.Add(new JiraActivity
        {
            UserId = studentId,
            TaskKey = "ENG-93002",
            Title = "Recent Jira task",
            ActivityType = "Assigned",
            OccurredAt = DateTime.Now.AddDays(-1),
            Url = "https://jira.example.test"
        });
        await context.SaveChangesAsync();

        var result = await new InactivityTriggerService(context)
            .CheckInactivity(studentId);

        Assert.False(result.GitHubInactive);
        Assert.False(result.JiraInactive);
        Assert.False(result.IsInactive);
    }

    [Fact]
    public async Task CheckInactivity_ReturnsInactiveWhenNeitherSourceHasActivity()
    {
        await using var context = CreateContext();
        const int studentId = 93004;
        context.Users.Add(CreateStudent(studentId));
        await context.SaveChangesAsync();

        var result = await new InactivityTriggerService(context)
            .CheckInactivity(studentId);

        Assert.Equal(studentId, result.UserId);
        Assert.True(result.GitHubInactive);
        Assert.True(result.JiraInactive);
        Assert.True(result.IsInactive);
    }

    [Fact]
    public async Task CheckInactivity_UsesSevenDayWindowForEachSource()
    {
        await using var context = CreateContext();
        const int studentId = 93005;
        context.Users.Add(CreateStudent(studentId));
        context.GitHubActivities.Add(new GitHubActivity
        {
            UserId = studentId,
            ActivityType = "Commit",
            Title = "GitHub activity just inside the seven-day window",
            OccurredAt = DateTime.Now.AddDays(-7).AddMinutes(2),
            Url = "https://github.com"
        });
        context.JiraActivities.Add(new JiraActivity
        {
            UserId = studentId,
            TaskKey = "ENG-93005",
            Title = "Jira activity just outside the seven-day window",
            ActivityType = "Completed",
            OccurredAt = DateTime.Now.AddDays(-7).AddMinutes(-2),
            Url = "https://jira.example.test"
        });
        await context.SaveChangesAsync();

        var result = await new InactivityTriggerService(context)
            .CheckInactivity(studentId);

        Assert.False(result.GitHubInactive);
        Assert.True(result.JiraInactive);
        Assert.True(result.IsInactive);
    }

    [Fact]
    public async Task CheckInactivity_IgnoresRecentActivityBelongingToAnotherStudent()
    {
        await using var context = CreateContext();
        const int studentId = 93006;
        const int otherStudentId = 93007;
        context.Users.AddRange(CreateStudent(studentId), CreateStudent(otherStudentId));
        context.GitHubActivities.Add(new GitHubActivity
        {
            UserId = otherStudentId,
            ActivityType = "Commit",
            Title = "Another student's recent contribution",
            OccurredAt = DateTime.Now.AddDays(-1),
            Url = "https://github.com"
        });
        context.JiraActivities.Add(new JiraActivity
        {
            UserId = otherStudentId,
            TaskKey = "ENG-93007",
            Title = "Another student's recent task",
            ActivityType = "Assigned",
            OccurredAt = DateTime.Now.AddDays(-1),
            Url = "https://jira.example.test"
        });
        await context.SaveChangesAsync();

        var result = await new InactivityTriggerService(context)
            .CheckInactivity(studentId);

        Assert.Equal(studentId, result.UserId);
        Assert.True(result.GitHubInactive);
        Assert.True(result.JiraInactive);
        Assert.True(result.IsInactive);
    }

    [Fact]
    public async Task CheckSupervisorInactivity_ReturnsOnlyUndismissedInactiveAssignedStudents()
    {
        await using var context = CreateContext();
        const int supervisorId = 94001;
        const int inactiveStudentId = 94011;
        const int dismissedStudentId = 94012;
        const int activeStudentId = 94013;
        const int otherSupervisorStudentId = 94014;

        context.Users.AddRange(
            CreateStudent(inactiveStudentId),
            CreateStudent(dismissedStudentId),
            CreateStudent(activeStudentId),
            CreateStudent(otherSupervisorStudentId));
        context.Groups.AddRange(
            new Group { GroupId = 9401, GroupName = "Assigned Team", SupervisorId = supervisorId },
            new Group { GroupId = 9402, GroupName = "Other Team", SupervisorId = 94002 });
        context.GroupMemberships.AddRange(
            new GroupMembership { GroupId = 9401, StudentId = inactiveStudentId },
            new GroupMembership { GroupId = 9401, StudentId = dismissedStudentId },
            new GroupMembership { GroupId = 9401, StudentId = activeStudentId },
            new GroupMembership { GroupId = 9402, StudentId = otherSupervisorStudentId });
        context.GitHubActivities.AddRange(
            new GitHubActivity
            {
                UserId = activeStudentId,
                ActivityType = "Commit",
                Title = "Recent GitHub work",
                OccurredAt = DateTime.Now.AddDays(-1),
                Url = "https://github.com"
            },
            new GitHubActivity
            {
                UserId = otherSupervisorStudentId,
                ActivityType = "Commit",
                Title = "Recent GitHub work",
                OccurredAt = DateTime.Now.AddDays(-1),
                Url = "https://github.com"
            });
        context.JiraActivities.AddRange(
            new JiraActivity
            {
                UserId = activeStudentId,
                TaskKey = "ENG-94013",
                Title = "Recent Jira work",
                ActivityType = "Assigned",
                OccurredAt = DateTime.Now.AddDays(-1),
                Url = "https://jira.example.test"
            },
            new JiraActivity
            {
                UserId = otherSupervisorStudentId,
                TaskKey = "ENG-94014",
                Title = "Recent Jira work",
                ActivityType = "Assigned",
                OccurredAt = DateTime.Now.AddDays(-1),
                Url = "https://jira.example.test"
            });
        context.InactivityFollowUps.Add(new InactivityFollowUp
        {
            StudentId = dismissedStudentId,
            SupervisorId = supervisorId,
            Note = "Alert dismissed.",
            CreatedAt = DateTime.Now.AddDays(-1),
            IsDismissed = true
        });
        await context.SaveChangesAsync();

        var results = await new InactivityTriggerService(context)
            .CheckSupervisorInactivity(supervisorId);

        var alert = Assert.Single(results);
        Assert.Equal(inactiveStudentId, alert.UserId);
        Assert.Equal($"Student {inactiveStudentId}", alert.StudentName);
        Assert.True(alert.GitHubInactive);
        Assert.True(alert.JiraInactive);
        Assert.True(alert.IsInactive);
    }
}
