#nullable enable
namespace Application.Contracts.Identity;

public sealed record AdminUpdateUserRequest(string Login, string Email, string Phone);