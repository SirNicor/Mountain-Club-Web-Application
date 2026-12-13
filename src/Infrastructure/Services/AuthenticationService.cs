using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Identity;
using Application.Services;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Exceptions;

namespace Infrastructure.Services;

public sealed class AuthenticationService : IAuthenticationService
{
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
    private readonly ICurrentUserAccessor _currentUser;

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
        ICurrentUserAccessor currentUser)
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
        _currentUser = currentUser;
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
                CreatedAt = _clock.UtcNow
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

    public async Task<AuthResult> LoginAsync(string loginOrEmail, string password, CancellationToken ct = default)
    {
        var user = loginOrEmail.Contains('@')
            ? await _userRepository.GetByEmailAsync(loginOrEmail, ct)
            : await _userRepository.GetByLoginAsync(loginOrEmail, ct);

        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
            throw new BusinessException("Неверный логин или пароль.");

        if (user.IsBlocked)
            throw new BusinessException("Пользователь заблокирован.");

        var roles = await GetUserRoles(user.Id, ct);
        var token = _accessTokenProvider.CreateToken(new AccessTokenDescriptor(user.Id, user.Login, user.Email, roles));
        var refreshTokenValue = _refreshTokenGenerator.Generate();

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiryDate = _clock.UtcNow.AddDays(30),
                CreatedAt = _clock.UtcNow,
                CreatedByIp = _currentUser.IpAddress ?? "unknown",
                IsRevoked = false
            };
            await _refreshTokenRepository.CreateAsync(refreshToken, ct);
            await _userRepository.UpdateLastLoginAsync(user.Id, ct);

            var account = await _personalAccountRepository.GetByUserIdAsync(user.Id, ct);
            return new AuthResult(token.Token, token.ExpiresAtUtc, refreshTokenValue, MapToDto(user, account));
        }, ct);
    }

    public async Task<bool> RefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var existing = await _refreshTokenRepository.GetByTokenAsync(refreshToken, ct);
        if (existing is null || existing.IsRevoked || existing.ExpiryDate < _clock.UtcNow)
            throw new BusinessException("Недействительный refresh-токен.");

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            await _refreshTokenRepository.RevokeAsync(existing.Id, _currentUser.IpAddress ?? "unknown", "Refreshed", null, ct);
            return true;
        }, ct);
    }

    public async Task<bool> LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var existing = await _refreshTokenRepository.GetByTokenAsync(refreshToken, ct);
        if (existing is null) return false;

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            await _refreshTokenRepository.RevokeAsync(existing.Id, _currentUser.IpAddress ?? "unknown", "Logout", null, ct);
            return true;
        }, ct);
    }

    private async Task<IReadOnlyList<string>> GetUserRoles(int userId, CancellationToken ct)
    {
        var userRoles = await _userRoleRepository.GetByUserIdAsync(userId, ct);
        var roles = new System.Collections.Generic.List<string>();
        foreach (var ur in userRoles)
        {
            var role = await _roleRepository.GetByIdAsync(ur.RoleId, ct);
            if (role is not null) roles.Add(role.Code);
        }
        return roles;
    }

    private static UserDto MapToDto(User user, PersonalAccount? account) => new UserDto(
        user.Id, user.Login, user.Email, user.Phone, user.IsBlocked, user.IsEmailConfirmed,
        user.CreatedAt, user.LastLoginAt, account?.FirstName, account?.LastName);
}
