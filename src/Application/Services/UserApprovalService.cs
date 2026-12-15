#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Identity;
using Domain.Entities.Audit;
using Domain.Exceptions;

namespace Application.Services;

public sealed class UserApprovalService : IUserApprovalService
{
    private const int IpColumnLength = 50;
    private const int UserAgentColumnLength = 500;

    private readonly IUserRepository _userRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public UserApprovalService(
        IUserRepository userRepository,
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork,
        IClock clock)
    {
        _userRepository = userRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task ApproveAsync(int userId, int approvedByUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            if (user.IsApproved)
                return;

            var updated = await _userRepository.SetApprovedAsync(userId, approvedByUserId, ct);
            if (!updated)
                throw new ConcurrencyException();

            await _auditLogRepository.CreateAsync(new AuditLog
            {
                UserId = approvedByUserId,
                EntityId = userId,
                Action = "approve",
                EntityType = "User",
                CreatedAt = _clock.UtcNow,
                IpAddress = Truncate(ipAddress, IpColumnLength),
                UserAgent = Truncate(userAgent, UserAgentColumnLength)
            }, ct);
        }, ct);
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}