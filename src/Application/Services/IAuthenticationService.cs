using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Identity;

namespace Application.Services;

public interface IAuthenticationService
{
    Task<UserDto> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default);
    Task<AuthResult> LoginAsync(string loginOrEmail, string password, CancellationToken ct = default);
    Task<bool> RefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task<bool> LogoutAsync(string refreshToken, CancellationToken ct = default);
}

public sealed record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    UserDto User);
