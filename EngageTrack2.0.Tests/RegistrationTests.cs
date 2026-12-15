using System.ComponentModel.DataAnnotations;
using EngageTrack.Models;
using Xunit;

namespace EngageTrack.Tests;

public class RegistrationTests
{
    private static RegisterViewModel CreateValidModel()
    {
        return new RegisterViewModel
        {
            FullName = "Test Student",
            Email = "test@example.com",
            Password = "TestPassword123!",
            ConfirmPassword = "TestPassword123!"
        };
    }

    [Fact]
    public void ValidRegistration_PassesValidation()
    {
        Assert.True(IsValid(CreateValidModel()));
    }

    [Fact]
    public void EmptyName_FailsValidation()
    {
        var model = CreateValidModel();
        model.FullName = "";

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
    public void ShortPassword_FailsValidation()
    {
        var model = CreateValidModel();
        model.Password = "1234567";
        model.ConfirmPassword = "1234567";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void MismatchedPasswords_FailValidation()
    {
        var model = CreateValidModel();
        model.ConfirmPassword = "DifferentPassword123!";

        Assert.False(IsValid(model));
    }

    private static bool IsValid(RegisterViewModel model)
    {
        return Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            new List<ValidationResult>(),
            true);
    }
}