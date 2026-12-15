using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using EngageTrack.Controllers;
using EngageTrack.Data;
using EngageTrack.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace EngageTrack.Tests;

public class LoginTests
{
    private static LoginViewModel CreateValidModel()
    {
        return new LoginViewModel
        {
            Email = "test@example.com",
            Password = "TestPassword123!"
        };
    }

    [Fact]
    public void ValidLogin_PassesValidation()
    {
        Assert.True(IsValid(CreateValidModel()));
    }

    [Fact]
    public void EmptyEmail_FailsValidation()
    {
        var model = CreateValidModel();
        model.Email = "";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void InvalidEmail_FailsValidation()
    {
        var model = CreateValidModel();
        model.Email = "invalid-email";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void EmptyPassword_FailsValidation()
    {
        var model = CreateValidModel();
        model.Password = "";

        Assert.False(IsValid(model));
    }

    [Fact]
    public async Task MockLogin_ModuleLeader_RedirectsToGroupDashboard()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ApplicationDbContext(options);
        context.Users.Add(new User
        {
            UserId = 3001,
            UserName = "Test Leader",
            UserEmail = "leader@shu.ac.uk",
            UserRole = "ModuleLeader"
        });
        await context.SaveChangesAsync();

        var environment = A.Fake<IWebHostEnvironment>();
        A.CallTo(() => environment.EnvironmentName).Returns(Environments.Development);
        var authentication = A.Fake<IAuthenticationService>();
        A.CallTo(() => authentication.SignInAsync(
                A<HttpContext>._, A<string?>._, A<ClaimsPrincipal>._, A<AuthenticationProperties?>._))
            .Returns(Task.CompletedTask);
        using var services = new ServiceCollection()
            .AddSingleton(authentication)
            .BuildServiceProvider();
        var httpContext = new DefaultHttpContext { RequestServices = services };
        var controller = new MockLoginController(context, environment)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            Url = A.Fake<IUrlHelper>()
        };

        var result = await controller.Index("ModuleLeader", 3001);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("ModuleLeader", redirect.ControllerName);
        Assert.Equal(nameof(ModuleLeaderController.Index), redirect.ActionName);
        A.CallTo(() => authentication.SignInAsync(
                httpContext, "Cookies",
                A<ClaimsPrincipal>.That.Matches(user =>
                    user.HasClaim("EngageTrackUserId", "3001") &&
                    user.IsInRole("ModuleLeader")),
                A<AuthenticationProperties?>._))
            .MustHaveHappenedOnceExactly();
    }

    private static bool IsValid(LoginViewModel model)
    {
        return Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            new List<ValidationResult>(),
            true);
    }
}