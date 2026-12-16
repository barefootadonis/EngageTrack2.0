using EngageTrack.Controllers;
using EngageTrack.Data;
using EngageTrack.Models;
using EngageTrack.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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


}
