#nullable enable
using Dapper;
using Domain.Abstractions.Repositories.Content;
using Domain.Entities.Content;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class ArticleImageRepository : RepositoryBase, IArticleImageRepository
{
    private const string Columns = @"
        id, article_id, file_size, width, height, upload_date, sort_order, is_cover,
        uploaded_by_user_id, file_path, thumbnail_path, description, file_name, file_type";

    public ArticleImageRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<ArticleImage>> GetByEntityAsync(int articleId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.article_image WHERE article_id = @articleId ORDER BY sort_order ASC, id ASC;";
        return await QueryListAsync<ArticleImage>(sql, new { articleId }, ct);
    }

    public async Task<ArticleImage?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.article_image WHERE id = @id;";
        return await QueryFirstAsync<ArticleImage>(sql, new { id }, ct);
    }

    public async Task<int> CountAsync(int articleId, CancellationToken ct = default)
    {
        var sql = "SELECT COUNT(*)::int FROM public.article_image WHERE article_id = @articleId;";
        return await ScalarAsync<int>(sql, new { articleId }, ct);
    }

    public async Task<int> CreateAsync(ArticleImage image, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.article_image
                (article_id, file_size, width, height, upload_date, sort_order, is_cover,
                 uploaded_by_user_id, file_path, thumbnail_path, description, file_name, file_type)
            VALUES
                (@ArticleId, @FileSize, @Width, @Height, @UploadDate, @SortOrder, @IsCover,
                 @UploadedByUserId, @FilePath, @ThumbnailPath, @Description, @FileName, @FileType)
            RETURNING id;";
        return await ScalarAsync<int>(sql, image, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.article_image WHERE id = @id;";
        return await ExecuteAsync(sql, new { id }, ct) > 0;
    }

    public async Task SetCoverAsync(int articleId, int? imageId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.article_image SET is_cover = (id = @imageId) WHERE article_id = @articleId;";
        await ExecuteAsync(sql, new { articleId, imageId }, ct);
    }
}