#nullable enable
using System;
using System.Collections.Generic;

namespace Application.Contracts.Identity;

public sealed record AdminUserDto(
    int Id,
    string Login,
    string Email,
    string? Phone,
    string? FirstName,
    string? LastName,
    IReadOnlyList<string> Roles,
    bool IsBlocked,
    bool IsEmailConfirmed,
    bool IsApproved,
    DateTime CreatedAt,
    DateTime? LastLoginAt);