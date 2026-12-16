#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class TagRepository : RepositoryBase, ITagRepository
{
    private const string Columns = "t.id, t.name, t.slug, t.description";

    public TagRepository(IDbSession session) : base(session) { }

    public async Task<Tag?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.tag t WHERE t.id = @id;";
        return await QueryFirstAsync<Tag>(sql, new { id }, ct);
    }

    public async Task<Tag?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.tag t WHERE t.slug = @slug;";
        return await QueryFirstAsync<Tag>(sql, new { slug }, ct);
    }

    public async Task<IReadOnlyList<Tag>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idArray = ids as int[] ?? ids.ToArray();
        if (idArray.Length == 0) return Array.Empty<Tag>();
        var sql = $"SELECT {Columns} FROM public.tag t WHERE t.id = ANY(string_to_array(@ids, ',')::int[]) ORDER BY t.name ASC;";
        return await QueryListAsync<Tag>(sql, new { ids = string.Join(",", idArray) }, ct);
    }

    public async Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.tag t ORDER BY t.name ASC, t.id ASC;";
        return await QueryListAsync<Tag>(sql, new { }, ct);
    }

    public async Task<int> CreateAsync(Tag tag, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.tag (name, slug, description)
            VALUES (@Name, @Slug, @Description)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, tag, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(Tag tag, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.tag SET name = @Name, slug = @Slug, description = @Description WHERE id = @Id;";
        try { return await ExecuteAsync(sql, tag, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.tag WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }
}