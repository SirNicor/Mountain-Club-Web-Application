using System.Collections.Generic;
using Application.Contracts.Identity;
using Application.Validators;
using Xunit;

namespace Unit.Tests;

public class RequestValidatorTests
{
    [Fact]
    public void GrantRoleRequestValidator_ValidRoleId_Passes()
    {
        var validator = new GrantRoleRequestValidator();
        var result = validator.Validate(new GrantRoleRequest(1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void GrantRoleRequestValidator_ZeroRoleId_Fails()
    {
        var validator = new GrantRoleRequestValidator();
        var result = validator.Validate(new GrantRoleRequest(0));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void SetRolesRequestValidator_EmptyList_Fails()
    {
        var validator = new SetRolesRequestValidator();
        var result = validator.Validate(new SetRolesRequest(new List<int>()));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void SetRolesRequestValidator_ValidIds_Passes()
    {
        var validator = new SetRolesRequestValidator();
        var result = validator.Validate(new SetRolesRequest(new List<int> { 1, 2 }));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void AdminUpdateUserRequestValidator_ValidInput_Passes()
    {
        var validator = new AdminUpdateUserRequestValidator();
        var result = validator.Validate(new AdminUpdateUserRequest("login", "user@example.com", "+79991234567"));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void AdminUpdateUserRequestValidator_EmptyLogin_Fails()
    {
        var validator = new AdminUpdateUserRequestValidator();
        var result = validator.Validate(new AdminUpdateUserRequest("", "user@example.com", "+79991234567"));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void AdminUpdateUserRequestValidator_InvalidEmail_Fails()
    {
        var validator = new AdminUpdateUserRequestValidator();
        var result = validator.Validate(new AdminUpdateUserRequest("login", "not-an-email", "+79991234567"));
        Assert.False(result.IsValid);
    }
}