#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Content;
using Application.Contracts.Lookups;
using Application.Mapping;
using Domain.Abstractions.Repositories.Content;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Content;
using Domain.Entities.Lookups;
using Domain.Exceptions;

namespace Application.Services;

public sealed class LookupService : ILookupService
{
    private readonly ITagRepository _tagRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IEventTypeRepository _eventTypeRepository;
    private readonly IDifficultyLevelRepository _difficultyLevelRepository;
    private readonly ISportCategoryRepository _sportCategoryRepository;
    private readonly IPageContentRepository _pageRepository;
    private readonly IClubContactRepository _contactRepository;
    private readonly ISlugGenerator _slugGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly LookupMapper _mapper;

    public LookupService(
        ITagRepository tagRepository,
        ILocationRepository locationRepository,
        IEventTypeRepository eventTypeRepository,
        IDifficultyLevelRepository difficultyLevelRepository,
        ISportCategoryRepository sportCategoryRepository,
        IPageContentRepository pageRepository,
        IClubContactRepository contactRepository,
        ISlugGenerator slugGenerator,
        IUnitOfWork unitOfWork,
        IClock clock,
        LookupMapper mapper)
    {
        _tagRepository = tagRepository;
        _locationRepository = locationRepository;
        _eventTypeRepository = eventTypeRepository;
        _difficultyLevelRepository = difficultyLevelRepository;
        _sportCategoryRepository = sportCategoryRepository;
        _pageRepository = pageRepository;
        _contactRepository = contactRepository;
        _slugGenerator = slugGenerator;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TagDto>> GetTagsAsync(CancellationToken ct = default)
    {
        var tags = await _tagRepository.GetAllAsync(ct);
        var items = new List<TagDto>(tags.Count);
        foreach (var tag in tags) items.Add(_mapper.ToDto(tag));
        return items;
    }

    public async Task<TagDto?> GetTagByIdAsync(int id, CancellationToken ct = default)
    {
        var tag = await _tagRepository.GetByIdAsync(id, ct);
        return tag is null ? null : _mapper.ToDto(tag);
    }

    public async Task<TagDto> CreateTagAsync(CreateTagRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var slug = string.IsNullOrWhiteSpace(request.Slug) ? _slugGenerator.Generate(request.Name) : request.Slug;
            var tag = new Tag { Name = request.Name, Slug = slug, Description = request.Description };
            tag.Id = await _tagRepository.CreateAsync(tag, ct);
            return _mapper.ToDto(tag);
        }, ct);
    }

    public async Task<bool> UpdateTagAsync(int id, UpdateTagRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var tag = await _tagRepository.GetByIdAsync(id, ct) ?? throw new NotFoundException("Tag", id);
            tag.Name = request.Name;
            tag.Slug = string.IsNullOrWhiteSpace(request.Slug) ? _slugGenerator.Generate(request.Name) : request.Slug;
            tag.Description = request.Description;
            return await _tagRepository.UpdateAsync(tag, ct);
        }, ct);
    }

    public async Task<bool> DeleteTagAsync(int id, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct => await _tagRepository.DeleteAsync(id, ct), ct);
    }

    public async Task<IReadOnlyList<LocationDto>> GetLocationsAsync(CancellationToken ct = default)
    {
        var locations = await _locationRepository.GetAllAsync(ct);
        var items = new List<LocationDto>(locations.Count);
        foreach (var location in locations) items.Add(_mapper.ToDto(location));
        return items;
    }

    public async Task<LocationDto?> GetLocationByIdAsync(int id, CancellationToken ct = default)
    {
        var location = await _locationRepository.GetByIdAsync(id, ct);
        return location is null ? null : _mapper.ToDto(location);
    }

    public async Task<LocationDto> CreateLocationAsync(CreateLocationRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var location = new Location
            {
                Name = request.Name,
                Address = request.Address,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Description = request.Description,
                MapUrl = request.MapUrl
            };
            location.Id = await _locationRepository.CreateAsync(location, ct);
            return _mapper.ToDto(location);
        }, ct);
    }

    public async Task<bool> UpdateLocationAsync(int id, UpdateLocationRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var location = await _locationRepository.GetByIdAsync(id, ct) ?? throw new NotFoundException("Location", id);
            location.Name = request.Name;
            location.Address = request.Address;
            location.Latitude = request.Latitude;
            location.Longitude = request.Longitude;
            location.Description = request.Description;
            location.MapUrl = request.MapUrl;
            return await _locationRepository.UpdateAsync(location, ct);
        }, ct);
    }

    public async Task<bool> DeleteLocationAsync(int id, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct => await _locationRepository.DeleteAsync(id, ct), ct);
    }

    public async Task<IReadOnlyList<EventTypeDto>> GetEventTypesAsync(CancellationToken ct = default)
    {
        var rows = await _eventTypeRepository.GetAllAsync(ct);
        var items = new List<EventTypeDto>(rows.Count);
        foreach (var row in rows) items.Add(_mapper.ToDto(row));
        return items;
    }

    public async Task<IReadOnlyList<DifficultyLevelDto>> GetDifficultyLevelsAsync(CancellationToken ct = default)
    {
        var rows = await _difficultyLevelRepository.GetAllAsync(ct);
        var items = new List<DifficultyLevelDto>(rows.Count);
        foreach (var row in rows) items.Add(_mapper.ToDto(row));
        return items;
    }

    public async Task<IReadOnlyList<SportCategoryDto>> GetSportCategoriesAsync(CancellationToken ct = default)
    {
        var rows = await _sportCategoryRepository.GetAllAsync(ct);
        var items = new List<SportCategoryDto>(rows.Count);
        foreach (var row in rows) items.Add(_mapper.ToDto(row));
        return items;
    }

    public async Task<PageContentDto?> GetPageAsync(string pageKey, CancellationToken ct = default)
    {
        var page = await _pageRepository.GetByKeyAsync(pageKey, ct);
        return page is null ? null : _mapper.ToDto(page);
    }

    public async Task<IReadOnlyList<PageContentDto>> GetPagesAsync(CancellationToken ct = default)
    {
        var rows = await _pageRepository.GetAllAsync(ct);
        var items = new List<PageContentDto>(rows.Count);
        foreach (var row in rows) items.Add(_mapper.ToDto(row));
        return items;
    }

    public async Task<PageContentDto> UpsertPageAsync(string pageKey, UpsertPageContentRequest request, int updatedByUserId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var page = new PageContent
            {
                PageKey = pageKey,
                Title = request.Title,
                Content = request.Content,
                MetaDescription = request.MetaDescription,
                IsPublished = request.IsPublished,
                LastUpdatedByUserId = updatedByUserId,
                LastUpdatedAt = _clock.UtcNow
            };
            page.Id = await _pageRepository.UpsertAsync(page, ct);
            return _mapper.ToDto(page);
        }, ct);
    }

    public async Task<IReadOnlyList<ClubContactDto>> GetContactsAsync(bool publicOnly, CancellationToken ct = default)
    {
        var rows = publicOnly
            ? await _contactRepository.GetPublicActiveAsync(ct)
            : await _contactRepository.GetAllAsync(ct);
        var items = new List<ClubContactDto>(rows.Count);
        foreach (var row in rows) items.Add(_mapper.ToDto(row));
        return items;
    }

    public async Task<ClubContactDto> CreateContactAsync(CreateClubContactRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var contact = new ClubContact
            {
                Type = request.Type,
                Value = request.Value,
                Description = request.Description,
                IconUrl = request.IconUrl,
                IsPublic = request.IsPublic,
                IsActive = true,
                DisplayOrder = request.DisplayOrder
            };
            contact.Id = await _contactRepository.CreateAsync(contact, ct);
            return _mapper.ToDto(contact);
        }, ct);
    }

    public async Task<bool> UpdateContactAsync(int id, UpdateClubContactRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var contact = await _contactRepository.GetByIdAsync(id, ct) ?? throw new NotFoundException("ClubContact", id);
            contact.Type = request.Type;
            contact.Value = request.Value;
            contact.Description = request.Description;
            contact.IconUrl = request.IconUrl;
            contact.IsPublic = request.IsPublic;
            contact.IsActive = request.IsActive;
            contact.DisplayOrder = request.DisplayOrder;
            return await _contactRepository.UpdateAsync(contact, ct);
        }, ct);
    }

    public async Task<bool> DeleteContactAsync(int id, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct => await _contactRepository.DeleteAsync(id, ct), ct);
    }
}