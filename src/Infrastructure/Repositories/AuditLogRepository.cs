#nullable enable
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Audit;
using Domain.Common;
using Domain.Entities.Audit;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class AuditLogRepository : RepositoryBase, IAuditLogRepository
{
    private readonly ISortFieldValidator<AuditSortField> _sortValidator;

    public AuditLogRepository(IDbSession session, ISortFieldValidator<AuditSortField> sortValidator)
        : base(session)
    {
        _sortValidator = sortValidator;
    }

    public async Task<int> CreateAsync(AuditLog log, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.audit_log
                (user_id, entity_id, old_values, new_values, created_at, action, entity_type, ip_address, user_agent)
            VALUES
                (@UserId, @EntityId, @OldValues, @NewValues, @CreatedAt, @Action, @EntityType, @IpAddress, @UserAgent)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, log, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<PagedResult<AuditLog>> GetPagedAsync(AuditFilter filter, CancellationToken ct = default)
    {
        var clauses = new List<string>();
        var p = new DynamicParameters();
        p.Add("PageSize", filter.PageSize);
        p.Add("Offset", filter.Offset);

        if (filter.UserId is int uid) { clauses.Add("al.user_id = @UserId"); p.Add("UserId", uid); }
        if (filter.EntityId is int eid) { clauses.Add("al.entity_id = @EntityId"); p.Add("EntityId", eid); }
        if (filter.AuditLogId is int alid) { clauses.Add("al.id = @AuditLogId"); p.Add("AuditLogId", alid); }
        if (!string.IsNullOrWhiteSpace(filter.Action)) { clauses.Add("al.action = @Action"); p.Add("Action", filter.Action); }
        if (!string.IsNullOrWhiteSpace(filter.EntityType)) { clauses.Add("al.entity_type = @EntityType"); p.Add("EntityType", filter.EntityType); }
        if (filter.DateFrom is System.DateTime df) { clauses.Add("al.created_at >= @DateFrom"); p.Add("DateFrom", df); }
        if (filter.DateTo is System.DateTime dt) { clauses.Add("al.created_at <= @DateTo"); p.Add("DateTo", dt); }

        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder(@"
            SELECT al.id, al.user_id, al.entity_id, al.old_values, al.new_values, al.created_at,
                   al.action, al.entity_type, al.ip_address, al.user_agent,
                   COUNT(*) OVER()::int AS total_count
            FROM public.audit_log al");
        if (clauses.Count > 0) sql.Append("\nWHERE ").Append(string.Join(" AND ", clauses));
        sql.Append($"\nORDER BY {column} {direction}, al.id DESC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<AuditRow>(sql.ToString(), p, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<AuditLog>(rows, total, filter.Page, filter.PageSize);
    }

    private sealed class AuditRow : AuditLog
    {
        public int TotalCount { get; set; }
    }
}