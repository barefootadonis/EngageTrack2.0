using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EngageTrack.Models;
using Xunit;

public class UniversityEmailTests
{
    [Theory]
    [InlineData("student.name@student.shu.ac.uk", true)]
    [InlineData("student.name@gmail.com", false)]
    [InlineData("student.name@student.shu.ac.uk.example.com", false)]
    [InlineData("student.name@mail.shu.ac.uk", false)]
    public void TS1312_StudentEmailMustMatchUniversityDomain(
        string email, bool expectedValid)
    {
        var user = new User
        {
            UserName = "Test Student",
            UserRole = "Student",
            UserEmail = email
        };

        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            user, new ValidationContext(user), results, validateAllProperties: true);

        var hasEmailError = results.Any(result =>
            result.MemberNames.Contains(nameof(User.UserEmail)));

        Assert.Equal(expectedValid, !hasEmailError);
    }
}