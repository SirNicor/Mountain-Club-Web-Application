#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IClubContactRepository
{
    Task<ClubContact?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<ClubContact>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<ClubContact>> GetPublicActiveAsync(CancellationToken ct = default);

    Task<int> CreateAsync(ClubContact contact, CancellationToken ct = default);

    Task<bool> UpdateAsync(ClubContact contact, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}