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

public sealed class ClubContactRepository : RepositoryBase, IClubContactRepository
{
    private const string Columns = @"
        c.id, c.is_public, c.display_order, c.is_active, c.type, c.value, c.description, c.icon_url";

    public ClubContactRepository(IDbSession session) : base(session) { }

    public async Task<ClubContact?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.club_contact c WHERE c.id = @id;";
        return await QueryFirstAsync<ClubContact>(sql, new { id }, ct);
    }

    public async Task<IReadOnlyList<ClubContact>> GetAllAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.club_contact c ORDER BY c.display_order ASC, c.id ASC;";
        return await QueryListAsync<ClubContact>(sql, new { }, ct);
    }

    public async Task<IReadOnlyList<ClubContact>> GetPublicActiveAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.club_contact c WHERE c.is_active = true AND c.is_public = true ORDER BY c.display_order ASC, c.id ASC;";
        return await QueryListAsync<ClubContact>(sql, new { }, ct);
    }

    public async Task<int> CreateAsync(ClubContact contact, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.club_contact (is_public, display_order, is_active, type, value, description, icon_url)
            VALUES (@IsPublic, @DisplayOrder, @IsActive, @Type, @Value, @Description, @IconUrl)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, contact, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(ClubContact contact, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.club_contact
            SET is_public = @IsPublic, display_order = @DisplayOrder, is_active = @IsActive,
                type = @Type, value = @Value, description = @Description, icon_url = @IconUrl
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, contact, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.club_contact WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }
}