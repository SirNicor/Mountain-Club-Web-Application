#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class LocationRepository : RepositoryBase, ILocationRepository
{
    private const string Columns = "l.id, l.name, l.address, l.latitude, l.longitude, l.description, l.map_url";

    public LocationRepository(IDbSession session) : base(session) { }

    public async Task<Location?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.location l WHERE l.id = @id;";
        return await QueryFirstAsync<Location>(sql, new { id }, ct);
    }

    public async Task<IReadOnlyList<Location>> GetAllAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.location l ORDER BY l.name ASC, l.id ASC;";
        return await QueryListAsync<Location>(sql, new { }, ct);
    }

    public async Task<IReadOnlyList<Location>> GetWithCoordinatesAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.location l WHERE l.latitude IS NOT NULL AND l.longitude IS NOT NULL ORDER BY l.name ASC, l.id ASC;";
        return await QueryListAsync<Location>(sql, new { }, ct);
    }

    public async Task<int> CreateAsync(Location location, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.location (name, address, latitude, longitude, description, map_url)
            VALUES (@Name, @Address, @Latitude, @Longitude, @Description, @MapUrl)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, location, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(Location location, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.location
            SET name = @Name, address = @Address, latitude = @Latitude, longitude = @Longitude,
                description = @Description, map_url = @MapUrl
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, location, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.location WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }
}