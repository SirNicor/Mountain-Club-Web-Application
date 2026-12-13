namespace Application.Contracts.Identity;

public sealed record LoginRequest(string LoginOrEmail, string Password);
