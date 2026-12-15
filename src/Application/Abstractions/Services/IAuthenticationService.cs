#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Identity;

namespace Application.Abstractions.Services;

public interface IAuthenticationService
{
    Task<UserDto> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default);

    Task<AuthResult> LoginAsync(string loginOrEmail, string password, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task<AuthResult> RefreshAsync(string rawRefreshToken, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task<bool> LogoutAsync(string rawRefreshToken, string? ipAddress, CancellationToken ct = default);
}