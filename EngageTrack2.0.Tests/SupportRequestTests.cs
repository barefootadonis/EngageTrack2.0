using System.ComponentModel.DataAnnotations;
using EngageTrack.Models;
using Xunit;

namespace EngageTrack.Tests;

public class SupportRequestTests
{
    [Fact]
    public void ValidSupportRequest_PassesValidation()
    {
        var model = new SupportRequestViewModel
        {
            Category = "Technical",
            Description = "GitHub connection issue."
        };

        Assert.True(IsValid(model));
    }

    [Fact]
    public void EmptyDescription_FailsValidation()
    {
        var model = new SupportRequestViewModel
        {
            Category = "Technical",
            Description = ""
        };

        Assert.False(IsValid(model));
    }

    [Fact]
    public void MissingCategory_FailsValidation()
    {
        var model = new SupportRequestViewModel
        {
            Category = "",
            Description = "GitHub connection issue."
        };

        Assert.False(IsValid(model));
    }

    [Fact]
    public void DescriptionOver2000Characters_FailsValidation()
    {
        var model = new SupportRequestViewModel
        {
            Category = "Technical",
            Description = new string('a', 2001)
        };

        Assert.False(IsValid(model));
    }

    private static bool IsValid(SupportRequestViewModel model)
    {
        return Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            new List<ValidationResult>(),
            true);
    }
}