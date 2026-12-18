#nullable enable
using Dapper;
using Domain.Abstractions.Repositories.Events;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class EventImageRepository : RepositoryBase, IEventImageRepository
{
    private const string Columns = @"
        id, event_id, file_size, width, height, upload_date, sort_order, is_cover,
        uploaded_by_user_id, file_path, thumbnail_path, description, file_name, file_type";

    public EventImageRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<EventImage>> GetByEntityAsync(int eventId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_image WHERE event_id = @eventId ORDER BY sort_order ASC, id ASC;";
        return await QueryListAsync<EventImage>(sql, new { eventId }, ct);
    }

    public async Task<EventImage?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_image WHERE id = @id;";
        return await QueryFirstAsync<EventImage>(sql, new { id }, ct);
    }

    public async Task<int> CountAsync(int eventId, CancellationToken ct = default)
    {
        var sql = "SELECT COUNT(*)::int FROM public.event_image WHERE event_id = @eventId;";
        return await ScalarAsync<int>(sql, new { eventId }, ct);
    }

    public async Task<int> CreateAsync(EventImage image, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.event_image
                (event_id, file_size, width, height, upload_date, sort_order, is_cover,
                 uploaded_by_user_id, file_path, thumbnail_path, description, file_name, file_type)
            VALUES
                (@EventId, @FileSize, @Width, @Height, @UploadDate, @SortOrder, @IsCover,
                 @UploadedByUserId, @FilePath, @ThumbnailPath, @Description, @FileName, @FileType)
            RETURNING id;";
        return await ScalarAsync<int>(sql, image, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.event_image WHERE id = @id;";
        return await ExecuteAsync(sql, new { id }, ct) > 0;
    }

    public async Task SetCoverAsync(int eventId, int? imageId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.event_image SET is_cover = (id = @imageId) WHERE event_id = @eventId;";
        await ExecuteAsync(sql, new { eventId, imageId }, ct);
    }
}