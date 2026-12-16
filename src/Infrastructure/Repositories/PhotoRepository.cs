#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Entities.Media;
using Domain.Exceptions;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class PhotoRepository : RepositoryBase, IPhotoRepository
{
    private const string Columns = @"
        p.id, p.album_id, p.file_size, p.width, p.height, p.upload_date, p.sort_order, p.is_cover,
        p.uploaded_by_user_id, p.file_path, p.thumbnail_path, p.description, p.file_name, p.file_type";

    public PhotoRepository(IDbSession session) : base(session) { }

    public async Task<Photo?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.photo p WHERE p.id = @id;";
        return await QueryFirstAsync<Photo>(sql, new { id }, ct);
    }

    public async Task<PagedResult<Photo>> GetPagedByAlbumAsync(int albumId, PagedRequest request, CancellationToken ct = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("AlbumId", albumId);
        parameters.Add("PageSize", request.PageSize);
        parameters.Add("Offset", request.Offset);

        var sql = $"SELECT {Columns}, COUNT(*) OVER()::int AS total_count FROM public.photo p" +
                  "\nWHERE p.album_id = @AlbumId" +
                  "\nORDER BY p.sort_order ASC, p.id ASC" +
                  "\nLIMIT @PageSize OFFSET @Offset;";

        var rows = await QueryListAsync<PhotoRow>(sql, parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Photo>(rows, total, request.Page, request.PageSize);
    }

    public async Task<Photo?> GetCoverByAlbumIdAsync(int albumId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.photo p WHERE p.album_id = @albumId AND p.is_cover = true;";
        return await QueryFirstAsync<Photo>(sql, new { albumId }, ct);
    }

    public async Task<IReadOnlyList<int>> BulkCreateAsync(IEnumerable<Photo> photos, CancellationToken ct = default)
    {
        var list = photos as IList<Photo> ?? photos.ToArray();
        if (list.Count == 0) return Array.Empty<int>();

        var values = new List<string>(list.Count);
        var parameters = new DynamicParameters();
        for (var i = 0; i < list.Count; i++)
        {
            values.Add($"(@AlbumId{i}, @FileSize{i}, @Width{i}, @Height{i}, @UploadDate{i}, @SortOrder{i}, @IsCover{i}, @UploadedByUserId{i}, @FilePath{i}, @ThumbnailPath{i}, @Description{i}, @FileName{i}, @FileType{i})");
            parameters.Add("AlbumId" + i, list[i].AlbumId);
            parameters.Add("FileSize" + i, list[i].FileSize);
            parameters.Add("Width" + i, list[i].Width);
            parameters.Add("Height" + i, list[i].Height);
            parameters.Add("UploadDate" + i, list[i].UploadDate);
            parameters.Add("SortOrder" + i, list[i].SortOrder);
            parameters.Add("IsCover" + i, list[i].IsCover);
            parameters.Add("UploadedByUserId" + i, list[i].UploadedByUserId);
            parameters.Add("FilePath" + i, list[i].FilePath);
            parameters.Add("ThumbnailPath" + i, list[i].ThumbnailPath);
            parameters.Add("Description" + i, list[i].Description);
            parameters.Add("FileName" + i, list[i].FileName);
            parameters.Add("FileType" + i, list[i].FileType);
        }

        var sql = @"
            INSERT INTO public.photo
                (album_id, file_size, width, height, upload_date, sort_order, is_cover,
                 uploaded_by_user_id, file_path, thumbnail_path, description, file_name, file_type)
            VALUES " + string.Join(",", values) + " RETURNING id;";

        try { return await QueryListAsync<int>(sql, parameters, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(Photo photo, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.photo
            SET description = @Description, thumbnail_path = @ThumbnailPath, sort_order = @SortOrder
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, photo, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.photo WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task ReorderAsync(int albumId, IEnumerable<int> orderedPhotoIds, CancellationToken ct = default)
    {
        var ids = orderedPhotoIds as int[] ?? orderedPhotoIds.ToArray();
        if (ids.Length == 0) return;

        var csv = string.Join(",", ids);
        const string guardSql = @"
            SELECT COUNT(*) FROM public.photo
            WHERE album_id = @albumId AND id = ANY(string_to_array(@ids, ',')::int[]);";
        var matched = await ScalarAsync<int>(guardSql, new { albumId, ids = csv }, ct);
        if (matched != ids.Length)
            throw new BusinessException("Все фото должны принадлежать указанному альбому без дубликатов.");

        const string sql = @"
            UPDATE public.photo p
            SET sort_order = x.ord - 1
            FROM unnest(string_to_array(@ids, ',')::int[]) WITH ORDINALITY AS x(id, ord)
            WHERE p.id = x.id AND p.album_id = @albumId;";
        try { await ExecuteAsync(sql, new { albumId, ids = csv }, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    private sealed class PhotoRow : Photo
    {
        public int TotalCount { get; set; }
    }
}