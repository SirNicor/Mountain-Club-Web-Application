#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Configuration;
using Application.Contracts.Identity;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Entities.Identity;
using Domain.Exceptions;
using Microsoft.Extensions.Options;

namespace Application.Services;

public sealed class AuthenticationService : IAuthenticationService
{
    private const string UnknownIp = "0.0.0.0";
    private const int IpColumnLength = 50;
    private const int UserAgentColumnLength = 500;

    private readonly IUserRepository _userRepository;
    private readonly IPersonalAccountRepository _personalAccountRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly JwtOptions _jwtOptions;

    public AuthenticationService(
        IUserRepository userRepository,
        IPersonalAccountRepository personalAccountRepository,
        IUserRoleRepository userRoleRepository,
        IRoleRepository roleRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IAccessTokenProvider accessTokenProvider,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork,
        IClock clock,
        IOptions<JwtOptions> jwtOptions)
    {
        _userRepository = userRepository;
        _personalAccountRepository = personalAccountRepository;
        _userRoleRepository = userRoleRepository;
        _roleRepository = roleRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _accessTokenProvider = accessTokenProvider;
        _refreshTokenGenerator = refreshTokenGenerator;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<UserDto> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        if (await _userRepository.ExistsByLoginAsync(request.Login, ct))
            throw new DuplicateException("User", "login", request.Login);
        if (await _userRepository.ExistsByEmailAsync(request.Email, ct))
            throw new DuplicateException("User", "email", request.Email);
        if (await _userRepository.ExistsByPhoneAsync(request.Phone, ct))
            throw new DuplicateException("User", "phone", request.Phone);

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var user = new User
            {
                Login = request.Login,
                Email = request.Email,
                Phone = request.Phone,
                PasswordHash = _passwordHasher.Hash(request.Password),
                IsEmailConfirmed = false,
                IsBlocked = false,
                CreatedAt = _clock.UtcNow,
                ConsentToPdProcessing = request.ConsentToPdProcessing,
                ConsentGivenAt = request.ConsentToPdProcessing ? _clock.UtcNow : null
            };
            var userId = await _userRepository.CreateAsync(user, ct);
            user.Id = userId;

            var account = new PersonalAccount
            {
                UserId = userId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth.HasValue ? DateOnly.FromDateTime(request.DateOfBirth.Value) : null,
                ExperienceMonths = request.ExperienceMonths,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone
            };
            await _personalAccountRepository.UpsertAsync(account, ct);

            var memberRole = await _roleRepository.GetByCodeAsync(Domain.Constants.RbacRoles.Member, ct);
            if (memberRole is not null)
            {
                await _userRoleRepository.AssignAsync(userId, memberRole.Id, ct);
            }

            return MapToDto(user, account);
        }, ct);
    }

    public async Task<AuthResult> LoginAsync(string loginOrEmail, string password, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        var user = loginOrEmail.Contains('@')
            ? await _userRepository.GetByEmailAsync(loginOrEmail, ct)
            : await _userRepository.GetByLoginAsync(loginOrEmail, ct);

        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
            throw new BusinessException("Неверный логин или пароль.");

        EnsureAllowed(user);

        var roles = await _userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, ct);
        var accessToken = _accessTokenProvider.CreateToken(new AccessTokenDescriptor(user.Id, user.Login, user.Email, roles));
        var rawRefreshToken = _refreshTokenGenerator.Generate();

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            await _refreshTokenRepository.CreateAsync(new RefreshToken
            {
                UserId = user.Id,
                Token = rawRefreshToken,
                ExpiryDate = _clock.UtcNow.AddHours(_jwtOptions.RefreshTokenLifetimeHours),
                CreatedAt = _clock.UtcNow,
                CreatedByIp = NormalizeIp(ipAddress),
                UserAgent = Truncate(userAgent, UserAgentColumnLength),
                IsRevoked = false
            }, ct);

            await _userRepository.UpdateLastLoginAsync(user.Id, ct);

            var account = await _personalAccountRepository.GetByUserIdAsync(user.Id, ct);
            return new AuthResult(accessToken.Token, accessToken.ExpiresAtUtc, rawRefreshToken, MapToDto(user, account));
        }, ct);
    }

    public async Task<AuthResult> RefreshAsync(string rawRefreshToken, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        var existing = await _refreshTokenRepository.GetByTokenAsync(rawRefreshToken, ct);

        if (existing is null)
            throw new BusinessException("Недействительный refresh-токен.");

        if (existing.IsRevoked)
        {
            await _unitOfWork.ExecuteAsync(async ct =>
            {
                await _refreshTokenRepository.RevokeAllForUserAsync(existing.UserId, "Reuse detected", ct);
            }, ct);
            throw new BusinessException("Повторное использование refresh-токена. Все сессии отозваны.");
        }

        if (existing.ExpiryDate < _clock.UtcNow)
            throw new BusinessException("Срок действия refresh-токена истёк.");

        var user = await _userRepository.GetByIdAsync(existing.UserId, ct)
                   ?? throw new BusinessException("Пользователь не найден.");

        EnsureAllowed(user);

        var roles = await _userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, ct);
        var accessToken = _accessTokenProvider.CreateToken(new AccessTokenDescriptor(user.Id, user.Login, user.Email, roles));
        var newRawRefreshToken = _refreshTokenGenerator.Generate();

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var newToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRawRefreshToken,
                ExpiryDate = _clock.UtcNow.AddHours(_jwtOptions.RefreshTokenLifetimeHours),
                CreatedAt = _clock.UtcNow,
                CreatedByIp = NormalizeIp(ipAddress),
                UserAgent = Truncate(userAgent, UserAgentColumnLength),
                IsRevoked = false
            };
            var newTokenId = await _refreshTokenRepository.CreateAsync(newToken, ct);

            await _refreshTokenRepository.RevokeAsync(existing.Id, NormalizeIp(ipAddress), "Rotated", newTokenId, ct);

            var account = await _personalAccountRepository.GetByUserIdAsync(user.Id, ct);
            return new AuthResult(accessToken.Token, accessToken.ExpiresAtUtc, newRawRefreshToken, MapToDto(user, account));
        }, ct);
    }

    public async Task<bool> LogoutAsync(string rawRefreshToken, string? ipAddress, CancellationToken ct = default)
    {
        var existing = await _refreshTokenRepository.GetByTokenAsync(rawRefreshToken, ct);
        if (existing is null)
            return false;

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            return await _refreshTokenRepository.RevokeAsync(existing.Id, NormalizeIp(ipAddress), "Logout", null, ct);
        }, ct);
    }

    private void EnsureAllowed(User user)
    {
        if (user.IsBlocked)
            throw new BusinessException("Пользователь заблокирован.");

        if (!user.IsApproved)
            throw new BusinessException("Регистрация ещё не подтверждена администратором.");
    }

    private static string NormalizeIp(string? ipAddress)
    {
        var value = string.IsNullOrWhiteSpace(ipAddress) ? UnknownIp : ipAddress;
        return value.Length <= IpColumnLength ? value : value[..IpColumnLength];
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];

    private static UserDto MapToDto(User user, PersonalAccount? account) => new UserDto(
        user.Id, user.Login, user.Email, user.Phone, user.IsBlocked, user.IsEmailConfirmed,
        user.CreatedAt, user.LastLoginAt, account?.FirstName, account?.LastName);
}