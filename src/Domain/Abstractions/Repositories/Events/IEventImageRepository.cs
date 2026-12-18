namespace Domain.Abstractions.Repositories.Events;

public interface IEventImageRepository
{
    Task<IReadOnlyList<Domain.Entities.Events.EventImage>> GetByEntityAsync(int eventId, CancellationToken ct = default);
    Task<Domain.Entities.Events.EventImage?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CountAsync(int eventId, CancellationToken ct = default);
    Task<int> CreateAsync(Domain.Entities.Events.EventImage image, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task SetCoverAsync(int eventId, int? imageId, CancellationToken ct = default);
}