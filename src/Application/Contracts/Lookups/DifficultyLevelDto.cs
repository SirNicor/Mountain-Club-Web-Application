namespace Application.Contracts.Lookups;

public sealed record DifficultyLevelDto(int Id, string Code, string Name, string Description, int MinExperienceMonths, string ColorCode);