#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class EquipmentRepository : RepositoryBase, IEquipmentRepository
{
    private const string Columns = @"
        eq.id, eq.total_count, eq.available_count, eq.is_active, eq.name, eq.category,
        eq.description, eq.condition, eq.image_url, eq.rental_price_per_day";

    private readonly ISortFieldValidator<EquipmentSortField> _sortValidator;

    public EquipmentRepository(IDbSession session, ISortFieldValidator<EquipmentSortField> sortValidator)
        : base(session)
    {
        _sortValidator = sortValidator;
    }

    public async Task<Equipment?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.equipment eq WHERE eq.id = @id;";
        return await QueryFirstAsync<Equipment>(sql, new { id }, ct);
    }

    public async Task<IReadOnlyList<Equipment>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idArray = ids as int[] ?? ids.ToArray();
        if (idArray.Length == 0) return Array.Empty<Equipment>();
        var sql = $"SELECT {Columns} FROM public.equipment eq WHERE eq.id = ANY(string_to_array(@ids, ',')::int[]);";
        return await QueryListAsync<Equipment>(sql, new { ids = string.Join(",", idArray) }, ct);
    }

    public async Task<PagedResult<Equipment>> GetPagedAsync(EquipmentFilter filter, CancellationToken ct = default)
    {
        var (where, parameters) = BuildWhere(filter);
        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder($"SELECT {Columns}, COUNT(*) OVER()::int AS total_count FROM public.equipment eq");
        sql.Append('\n').Append(where)
           .Append($"\nORDER BY {column} {direction}, eq.id ASC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<EquipmentRow>(sql.ToString(), parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Equipment>(rows, total, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<Equipment>> GetAllActiveAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.equipment eq WHERE eq.is_active = true ORDER BY eq.name ASC, eq.id ASC;";
        return await QueryListAsync<Equipment>(sql, new { }, ct);
    }

    public async Task<int> CreateAsync(Equipment equipment, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.equipment
                (total_count, available_count, is_active, name, category, description, condition, image_url, rental_price_per_day)
            VALUES
                (@TotalCount, @AvailableCount, @IsActive, @Name, @Category, @Description, @Condition, @ImageUrl, @RentalPricePerDay)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, equipment, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(Equipment equipment, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.equipment
            SET name = @Name, category = @Category, description = @Description, condition = @Condition,
                image_url = @ImageUrl, rental_price_per_day = @RentalPricePerDay, total_count = @TotalCount
            WHERE id = @Id AND @TotalCount >= available_count;";
        try { return await ExecuteAsync(sql, equipment, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> ChangeAvailabilityAsync(int equipmentId, int delta, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.equipment
            SET available_count = available_count + @delta
            WHERE id = @equipmentId
              AND available_count + @delta >= 0
              AND available_count + @delta <= total_count
              AND (@delta >= 0 OR is_active = true);";
        try { return await ExecuteAsync(sql, new { equipmentId, delta }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetActiveAsync(int equipmentId, bool isActive, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.equipment SET is_active = @isActive WHERE id = @equipmentId;";
        try { return await ExecuteAsync(sql, new { equipmentId, isActive }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    private static (string Where, DynamicParameters Parameters) BuildWhere(EquipmentFilter f)
    {
        var clauses = new List<string>();
        var p = new DynamicParameters();
        p.Add("PageSize", f.PageSize);
        p.Add("Offset", f.Offset);

        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            clauses.Add("(eq.name ILIKE @Search OR eq.description ILIKE @Search)");
            p.Add("Search", $"%{f.Search}%");
        }
        if (!string.IsNullOrWhiteSpace(f.Category)) { clauses.Add("eq.category = @Category"); p.Add("Category", f.Category); }
        if (!string.IsNullOrWhiteSpace(f.Condition)) { clauses.Add("eq.condition = @Condition"); p.Add("Condition", f.Condition); }
        if (f.IsActive is bool ia) { clauses.Add("eq.is_active = @IsActive"); p.Add("IsActive", ia); }

        return (clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty, p);
    }

    private sealed class EquipmentRow : Equipment
    {
        public int TotalCount { get; set; }
    }
}