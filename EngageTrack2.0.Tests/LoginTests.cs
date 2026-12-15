using System.ComponentModel.DataAnnotations;
using EngageTrack.Models;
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

    private static bool IsValid(LoginViewModel model)
    {
        return Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            new List<ValidationResult>(),
            true);
    }
}