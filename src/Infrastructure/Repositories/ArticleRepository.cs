#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Content;
using Domain.Common;
using Domain.Entities.Content;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class ArticleRepository : RepositoryBase, IArticleRepository
{
    private const string Columns = @"
        a.id, a.content, a.sport_category_id, a.author_id, a.publish_date,
        a.is_published, a.is_guest_visible, a.views_count, a.created_at, a.updated_at,
        a.title, a.slug, a.meta_description";

    private readonly ISortFieldValidator<ArticleSortField> _sortValidator;

    public ArticleRepository(IDbSession session, ISortFieldValidator<ArticleSortField> sortValidator)
        : base(session)
    {
        _sortValidator = sortValidator;
    }

    public async Task<Article?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.article a WHERE a.id = @id;";
        return await QueryFirstAsync<Article>(sql, new { id }, ct);
    }

    public async Task<Article?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.article a WHERE a.slug = @slug;";
        return await QueryFirstAsync<Article>(sql, new { slug }, ct);
    }

    public async Task<PagedResult<Article>> GetPagedAsync(ArticleFilter filter, CancellationToken ct = default)
    {
        var (where, parameters) = BuildWhere(filter);
        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder($"SELECT {Columns}, COUNT(*) OVER()::int AS total_count FROM public.article a");
        sql.Append('\n').Append(where)
           .Append($"\nORDER BY {column} {direction}, a.id ASC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<ArticleRow>(sql.ToString(), parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Article>(rows, total, filter.Page, filter.PageSize);
    }

    public async Task<PagedResult<Article>> GetGuestVisiblePagedAsync(PagedRequest request, CancellationToken ct = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("PageSize", request.PageSize);
        parameters.Add("Offset", request.Offset);

        var sql = $"SELECT {Columns}, COUNT(*) OVER()::int AS total_count FROM public.article a" +
                  "\nWHERE a.is_published = true AND a.is_guest_visible = true" +
                  "\nORDER BY a.publish_date DESC, a.id ASC" +
                  "\nLIMIT @PageSize OFFSET @Offset;";

        var rows = await QueryListAsync<ArticleRow>(sql, parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Article>(rows, total, request.Page, request.PageSize);
    }

    public async Task<int> CreateAsync(Article article, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.article
                (content, sport_category_id, author_id, publish_date, is_published,
                 is_guest_visible, views_count, created_at, updated_at, title, slug, meta_description)
            VALUES
                (@Content, @SportCategoryId, @AuthorId, @PublishDate, @IsPublished,
                 @IsGuestVisible, @ViewsCount, @CreatedAt, @UpdatedAt, @Title, @Slug, @MetaDescription)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, article, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(Article article, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.article
            SET content = @Content, sport_category_id = @SportCategoryId,
                is_guest_visible = @IsGuestVisible, title = @Title, slug = @Slug,
                meta_description = @MetaDescription, updated_at = now()
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, article, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.article WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetPublishedAsync(int articleId, bool isPublished, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.article SET is_published = @isPublished, updated_at = now() WHERE id = @articleId;";
        try { return await ExecuteAsync(sql, new { articleId, isPublished }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task IncrementViewsAsync(int articleId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.article SET views_count = views_count + 1 WHERE id = @articleId;";
        try { await ExecuteAsync(sql, new { articleId }, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    private static (string Where, DynamicParameters Parameters) BuildWhere(ArticleFilter f)
    {
        var clauses = new List<string>();
        var p = new DynamicParameters();
        p.Add("PageSize", f.PageSize);
        p.Add("Offset", f.Offset);

        if (f.SportCategoryId is int sc) { clauses.Add("a.sport_category_id = @SportCategoryId"); p.Add("SportCategoryId", sc); }
        if (f.AuthorId is int au) { clauses.Add("a.author_id = @AuthorId"); p.Add("AuthorId", au); }
        if (f.DateFrom is DateTime df) { clauses.Add("a.publish_date >= @DateFrom"); p.Add("DateFrom", df); }
        if (f.DateTo is DateTime dt) { clauses.Add("a.publish_date <= @DateTo"); p.Add("DateTo", dt); }
        if (f.IsPublished is bool ip) { clauses.Add("a.is_published = @IsPublished"); p.Add("IsPublished", ip); }
        if (f.IsGuestVisible is bool gv) { clauses.Add("a.is_guest_visible = @IsGuestVisible"); p.Add("IsGuestVisible", gv); }

        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            clauses.Add("(a.title ILIKE @Search OR a.content ILIKE @Search)");
            p.Add("Search", $"%{f.Search}%");
        }

        if (f.TagIds is { Count: > 0 })
        {
            clauses.Add("EXISTS (SELECT 1 FROM public.article_tag atg WHERE atg.article_id = a.id AND atg.tag_id = ANY(string_to_array(@TagIds, ',')::int[]))");
            p.Add("TagIds", string.Join(",", f.TagIds));
        }

        return (clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty, p);
    }

    private sealed class ArticleRow : Article
    {
        public int TotalCount { get; set; }
    }
}