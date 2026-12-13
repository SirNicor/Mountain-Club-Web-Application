namespace Application.Contracts.Audit;

public sealed record NotificationDto(
    int Id,
    int UserId,
    string Title,
    string Message,
    string Type,
    string? ActionUrl,
    bool IsRead,
    DateTime? ReadAt,
    DateTime CreatedAt);
