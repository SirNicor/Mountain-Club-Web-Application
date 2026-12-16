#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Entities.Media;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class PhotoAlbumRepository : RepositoryBase, IPhotoAlbumRepository
{
    private const string Columns = @"
        pa.id, pa.event_id, pa.upload_date, pa.is_published, pa.is_public,
        pa.created_by_user_id, pa.photos_count, pa.title, pa.description, pa.cover_photo_url";

    private const string Joins = @"
        FROM public.photo_album pa
        LEFT JOIN public.event ev ON ev.id = pa.event_id
        LEFT JOIN public.event_type et ON et.id = ev.event_type_id";

    private readonly ISortFieldValidator<AlbumSortField> _sortValidator;

    public PhotoAlbumRepository(IDbSession session, ISortFieldValidator<AlbumSortField> sortValidator)
        : base(session)
    {
        _sortValidator = sortValidator;
    }

    public async Task<PhotoAlbum?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.photo_album pa WHERE pa.id = @id;";
        return await QueryFirstAsync<PhotoAlbum>(sql, new { id }, ct);
    }

    public Task<PhotoAlbum?> GetByIdWithEventAsync(int id, CancellationToken ct = default) =>
        GetByIdAsync(id, ct);

    public async Task<PagedResult<PhotoAlbum>> GetPagedAsync(AlbumFilter filter, CancellationToken ct = default)
    {
        var (where, parameters) = BuildWhere(filter);
        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder($"SELECT {Columns}, COUNT(*) OVER()::int AS total_count {Joins}");
        sql.Append('\n').Append(where)
           .Append($"\nORDER BY {column} {direction}, pa.id ASC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<AlbumRow>(sql.ToString(), parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<PhotoAlbum>(rows, total, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<PhotoAlbum>> GetByEventIdAsync(int eventId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.photo_album pa WHERE pa.event_id = @eventId ORDER BY pa.upload_date DESC, pa.id ASC;";
        return await QueryListAsync<PhotoAlbum>(sql, new { eventId }, ct);
    }

    public async Task<int> CreateAsync(PhotoAlbum album, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.photo_album
                (event_id, upload_date, is_published, is_public, created_by_user_id,
                 photos_count, title, description, cover_photo_url)
            VALUES
                (@EventId, @UploadDate, @IsPublished, @IsPublic, @CreatedByUserId,
                 @PhotosCount, @Title, @Description, @CoverPhotoUrl)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, album, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(PhotoAlbum album, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.photo_album
            SET title = @Title, description = @Description, event_id = @EventId, is_public = @IsPublic
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, album, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.photo_album WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetCoverAsync(int albumId, int? coverPhotoId, CancellationToken ct = default)
    {
        try
        {
            await ExecuteAsync("UPDATE public.photo SET is_cover = false WHERE album_id = @albumId AND is_cover = true;", new { albumId }, ct);

            if (coverPhotoId is int photoId)
            {
                var marked = await ExecuteAsync(
                    "UPDATE public.photo SET is_cover = true WHERE id = @photoId AND album_id = @albumId;",
                    new { photoId, albumId }, ct);
                if (marked == 0) return false;

                await ExecuteAsync(
                    "UPDATE public.photo_album SET cover_photo_url = (SELECT file_path FROM public.photo WHERE id = @photoId) WHERE id = @albumId;",
                    new { photoId, albumId }, ct);
            }
            else
            {
                await ExecuteAsync("UPDATE public.photo_album SET cover_photo_url = NULL WHERE id = @albumId;", new { albumId }, ct);
            }

            return true;
        }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdatePhotoCountAsync(int albumId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.photo_album
            SET photos_count = (SELECT COUNT(*) FROM public.photo WHERE album_id = @albumId)
            WHERE id = @albumId;";
        try { return await ExecuteAsync(sql, new { albumId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetPublishedAsync(int albumId, bool isPublished, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.photo_album SET is_published = @isPublished WHERE id = @albumId;";
        try { return await ExecuteAsync(sql, new { albumId, isPublished }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    private static (string Where, DynamicParameters Parameters) BuildWhere(AlbumFilter f)
    {
        var clauses = new List<string>();
        var p = new DynamicParameters();
        p.Add("PageSize", f.PageSize);
        p.Add("Offset", f.Offset);

        if (f.EventId is int eid) { clauses.Add("pa.event_id = @EventId"); p.Add("EventId", eid); }
        if (f.EventTypeId is int etid) { clauses.Add("ev.event_type_id = @EventTypeId"); p.Add("EventTypeId", etid); }
        if (f.DateFrom is DateTime df) { clauses.Add("pa.upload_date >= @DateFrom"); p.Add("DateFrom", df); }
        if (f.DateTo is DateTime dt) { clauses.Add("pa.upload_date <= @DateTo"); p.Add("DateTo", dt); }
        if (f.IsPublished is bool ip) { clauses.Add("pa.is_published = @IsPublished"); p.Add("IsPublished", ip); }
        if (f.IsPublic is bool pub) { clauses.Add("pa.is_public = @IsPublic"); p.Add("IsPublic", pub); }

        return (clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty, p);
    }

    private sealed class AlbumRow : PhotoAlbum
    {
        public int TotalCount { get; set; }
    }
}