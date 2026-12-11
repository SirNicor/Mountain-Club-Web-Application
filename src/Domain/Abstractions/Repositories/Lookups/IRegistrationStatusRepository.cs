#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IRegistrationStatusRepository
{
    Task<RegistrationStatus?>GetByIdAsync(int id, CancellationToken ct = default);

    Task<RegistrationStatus?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<RegistrationStatus>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<RegistrationStatus>> GetOrderedAsync(CancellationToken ct = default);
}