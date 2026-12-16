#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Content;
using Application.Contracts.Lookups;

namespace Application.Abstractions.Services;

public interface ILookupService
{
    Task<IReadOnlyList<TagDto>> GetTagsAsync(CancellationToken ct = default);

    Task<TagDto?> GetTagByIdAsync(int id, CancellationToken ct = default);

    Task<TagDto> CreateTagAsync(CreateTagRequest request, CancellationToken ct = default);

    Task<bool> UpdateTagAsync(int id, UpdateTagRequest request, CancellationToken ct = default);

    Task<bool> DeleteTagAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<LocationDto>> GetLocationsAsync(CancellationToken ct = default);

    Task<LocationDto?> GetLocationByIdAsync(int id, CancellationToken ct = default);

    Task<LocationDto> CreateLocationAsync(CreateLocationRequest request, CancellationToken ct = default);

    Task<bool> UpdateLocationAsync(int id, UpdateLocationRequest request, CancellationToken ct = default);

    Task<bool> DeleteLocationAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<EventTypeDto>> GetEventTypesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<DifficultyLevelDto>> GetDifficultyLevelsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SportCategoryDto>> GetSportCategoriesAsync(CancellationToken ct = default);

    Task<PageContentDto?> GetPageAsync(string pageKey, CancellationToken ct = default);

    Task<IReadOnlyList<PageContentDto>> GetPagesAsync(CancellationToken ct = default);

    Task<PageContentDto> UpsertPageAsync(string pageKey, UpsertPageContentRequest request, int updatedByUserId, CancellationToken ct = default);

    Task<IReadOnlyList<ClubContactDto>> GetContactsAsync(bool publicOnly, CancellationToken ct = default);

    Task<ClubContactDto> CreateContactAsync(CreateClubContactRequest request, CancellationToken ct = default);

    Task<bool> UpdateContactAsync(int id, UpdateClubContactRequest request, CancellationToken ct = default);

    Task<bool> DeleteContactAsync(int id, CancellationToken ct = default);
}