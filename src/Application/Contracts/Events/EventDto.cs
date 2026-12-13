namespace Application.Contracts.Events;

public sealed record EventDto(
    int Id,
    string Title,
    string Description,
    int EventTypeId,
    string EventTypeName,
    int DifficultyLevelId,
    string DifficultyLevelName,
    string LocationName,
    DateTime EventDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    int CurrentParticipants,
    int InstructorId,
    string InstructorName,
    int StatusId,
    string StatusName,
    bool IsPublished,
    bool IsCancelled,
    decimal Price,
    DateTime CreatedAt);
