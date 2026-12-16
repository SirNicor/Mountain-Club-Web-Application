using Application.Validators;
using Domain.Abstractions.Repositories.Identity;
using Xunit;

namespace Unit.Tests;

public class UserSortFieldValidatorTests
{
    private readonly UserSortFieldValidator _validator = new();

    [Theory]
    [InlineData(UserSortField.Login, "u.login")]
    [InlineData(UserSortField.Email, "u.email")]
    [InlineData(UserSortField.CreatedAt, "u.created_at")]
    [InlineData(UserSortField.LastLoginAt, "u.last_login_at")]
    public void ResolveColumn_ReturnsExpectedColumn(UserSortField field, string expected)
    {
        Assert.Equal(expected, _validator.ResolveColumn(field));
    }

    [Theory]
    [InlineData(UserSortField.Login)]
    [InlineData(UserSortField.Email)]
    [InlineData(UserSortField.CreatedAt)]
    [InlineData(UserSortField.LastLoginAt)]
    public void IsSupported_ValidField_ReturnsTrue(UserSortField field)
    {
        Assert.True(_validator.IsSupported(field));
    }

    [Fact]
    public void IsSupported_InvalidValue_ReturnsFalse()
    {
        var invalid = (UserSortField)999;
        Assert.False(_validator.IsSupported(invalid));
    }
}