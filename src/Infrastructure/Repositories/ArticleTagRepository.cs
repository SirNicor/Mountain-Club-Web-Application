#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Tagging;
using Domain.Entities.Tagging;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class ArticleTagRepository : RepositoryBase, IArticleTagRepository
{
    public ArticleTagRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<ArticleTag>> GetByArticleIdAsync(int articleId, CancellationToken ct = default)
    {
        const string sql = "SELECT article_id, tag_id FROM public.article_tag WHERE article_id = @articleId;";
        return await QueryListAsync<ArticleTag>(sql, new { articleId }, ct);
    }

    public async Task SetTagsAsync(int articleId, IEnumerable<int> tagIds, CancellationToken ct = default)
    {
        try
        {
            await ExecuteAsync("DELETE FROM public.article_tag WHERE article_id = @articleId;", new { articleId }, ct);

            var ids = tagIds as int[] ?? tagIds.ToArray();
            if (ids.Length == 0) return;

            const string sql = @"
                INSERT INTO public.article_tag (article_id, tag_id)
                SELECT @articleId, unnest(string_to_array(@tagIds, ',')::int[])
                ON CONFLICT (article_id, tag_id) DO NOTHING;";
            await ExecuteAsync(sql, new { articleId, tagIds = string.Join(",", ids) }, ct);
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }
}