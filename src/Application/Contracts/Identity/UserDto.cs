namespace Application.Contracts.Identity;

public sealed record UserDto(
    int Id,
    string Login,
    string Email,
    string? Phone,
    bool IsBlocked,
    bool IsEmailConfirmed,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    string? FirstName,
    string? LastName);
