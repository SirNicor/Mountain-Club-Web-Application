#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Identity;

namespace Domain.Abstractions.Repositories.Identity;

public interface IPersonalAccountRepository
{
    Task<PersonalAccount?> GetByUserIdAsync(int userId, CancellationToken ct = default);

    Task<int> UpsertAsync(PersonalAccount account, CancellationToken ct = default);
}