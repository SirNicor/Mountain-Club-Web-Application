#nullable enable
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Services;

public interface IUserApprovalService
{
    Task ApproveAsync(int userId, int approvedByUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);
}