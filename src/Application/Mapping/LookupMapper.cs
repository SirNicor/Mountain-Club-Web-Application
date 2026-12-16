#nullable enable
using Application.Contracts.Content;
using Application.Contracts.Lookups;
using Domain.Entities.Content;
using Domain.Entities.Lookups;

namespace Application.Mapping;

public sealed class LookupMapper
{
    public TagDto ToDto(Tag t) => new(t.Id, t.Name, t.Slug, t.Description);

    public LocationDto ToDto(Location l) =>
        new(l.Id, l.Name, l.Address, l.Latitude, l.Longitude, l.Description, l.MapUrl);

    public EventTypeDto ToDto(EventType e) => new(e.Id, e.Code, e.Name, e.Description, e.IconUrl);

    public DifficultyLevelDto ToDto(DifficultyLevel d) =>
        new(d.Id, d.Code, d.Name, d.Description, d.MinExperienceMonths, d.ColorCode);

    public SportCategoryDto ToDto(SportCategory s) =>
        new(s.Id, s.Code, s.Name, s.Description, s.DisplayOrder, s.IconUrl);

    public PageContentDto ToDto(PageContent p) =>
        new(p.Id, p.PageKey, p.Title, p.Content, p.MetaDescription, p.IsPublished, p.LastUpdatedAt, p.LastUpdatedByUserId);

    public ClubContactDto ToDto(ClubContact c) =>
        new(c.Id, c.Type, c.Value, c.Description, c.IconUrl, c.IsPublic, c.IsActive, c.DisplayOrder);
}