#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Content;
using Domain.Entities.Content;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class PageContentRepository : RepositoryBase, IPageContentRepository
{
    private const string Columns = @"
        pc.id, pc.content, pc.last_updated_by_user_id, pc.last_updated_at,
        pc.is_published, pc.page_key, pc.title, pc.meta_description";

    public PageContentRepository(IDbSession session) : base(session) { }

    public async Task<PageContent?> GetByKeyAsync(string pageKey, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.page_content pc WHERE pc.page_key = @pageKey;";
        return await QueryFirstAsync<PageContent>(sql, new { pageKey }, ct);
    }

    public async Task<IReadOnlyList<PageContent>> GetAllAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.page_content pc ORDER BY pc.page_key ASC;";
        return await QueryListAsync<PageContent>(sql, new { }, ct);
    }

    public async Task<int> UpsertAsync(PageContent page, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.page_content
                (page_key, title, content, meta_description, is_published, last_updated_by_user_id, last_updated_at)
            VALUES
                (@PageKey, @Title, @Content, @MetaDescription, @IsPublished, @LastUpdatedByUserId, @LastUpdatedAt)
            ON CONFLICT (page_key) DO UPDATE SET
                title = EXCLUDED.title,
                content = EXCLUDED.content,
                meta_description = EXCLUDED.meta_description,
                is_published = EXCLUDED.is_published,
                last_updated_by_user_id = EXCLUDED.last_updated_by_user_id,
                last_updated_at = EXCLUDED.last_updated_at
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, page, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }
}