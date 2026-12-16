#nullable enable
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Domain.Abstractions.Repositories.Audit;
using Domain.Common;
using Domain.Entities.Audit;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class NotificationRepository : RepositoryBase, INotificationRepository
{
    public NotificationRepository(IDbSession session) : base(session) { }

    public async Task<PagedResult<Notification>> GetByUserPagedAsync(int userId, bool? unreadOnly, PagedRequest request, CancellationToken ct = default)
    {
        var clauses = new List<string> { "user_id = @UserId" };
        var p = new DynamicParameters();
        p.Add("UserId", userId);
        p.Add("PageSize", request.PageSize);
        p.Add("Offset", request.Offset);

        if (unreadOnly == true) clauses.Add("is_read = false");

        var sql = new StringBuilder(@"
            SELECT id, user_id, is_read, read_at, created_at, title, message, type, action_url,
                   COUNT(*) OVER()::int AS total_count
            FROM public.notification");
        sql.Append("\nWHERE ").Append(string.Join(" AND ", clauses))
           .Append("\nORDER BY created_at DESC, id DESC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<NotificationRow>(sql.ToString(), p, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Notification>(rows, total, request.Page, request.PageSize);
    }

    public async Task<int> CountUnreadAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "SELECT COUNT(*) FROM public.notification WHERE user_id = @userId AND is_read = false;";
        return await ScalarAsync<int>(sql, new { userId }, ct);
    }

    public async Task<int> CreateAsync(Notification notification, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.notification (user_id, is_read, created_at, title, message, type, action_url)
            VALUES (@UserId, @IsRead, @CreatedAt, @Title, @Message, @Type, @ActionUrl)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, notification, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task CreateBulkAsync(IEnumerable<Notification> notifications, CancellationToken ct = default)
    {
        var list = new List<Notification>();
        foreach (var n in notifications) list.Add(n);
        if (list.Count == 0) return;

        var sb = new StringBuilder("INSERT INTO public.notification (user_id, is_read, created_at, title, message, type, action_url) VALUES ");
        var p = new DynamicParameters();
        for (var i = 0; i < list.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append($"(@UserId{i}, @IsRead{i}, @CreatedAt{i}, @Title{i}, @Message{i}, @Type{i}, @ActionUrl{i})");
            var n = list[i];
            p.Add($"UserId{i}", n.UserId);
            p.Add($"IsRead{i}", n.IsRead);
            p.Add($"CreatedAt{i}", n.CreatedAt);
            p.Add($"Title{i}", n.Title);
            p.Add($"Message{i}", n.Message);
            p.Add($"Type{i}", n.Type);
            p.Add($"ActionUrl{i}", n.ActionUrl);
        }
        sb.Append(';');
        try { await ExecuteAsync(sb.ToString(), p, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> MarkReadAsync(int notificationId, int userId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.notification SET is_read = true, read_at = now()
            WHERE id = @id AND user_id = @userId AND is_read = false;";
        try { return await ExecuteAsync(sql, new { id = notificationId, userId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task MarkAllReadAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.notification SET is_read = true, read_at = now() WHERE user_id = @userId AND is_read = false;";
        try { await ExecuteAsync(sql, new { userId }, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    private sealed class NotificationRow : Notification
    {
        public int TotalCount { get; set; }
    }
}