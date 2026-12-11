#Requires -Version 5.1
[CmdletBinding()]
param([string]$Root = (Get-Location).Path)

$ErrorActionPreference = 'Stop'
$utf8 = New-Object System.Text.UTF8Encoding $false

function W {
    param([string]$p, [string]$c)
    $f = Join-Path $Root $p
    $d = Split-Path $f -Parent
    if (-not (Test-Path $d)) { New-Item -ItemType Directory -Path $d -Force | Out-Null }
    [IO.File]::WriteAllText($f, $c, $utf8)
}

# ============================================================
# 1. Domain/Common
# ============================================================

W 'Domain/Common/PagedRequest.cs' @"
#nullable enable

using System;

namespace Domain.Common;

public record PagedRequest
{
    public const int DefaultPageSize = 12;
    public const int MaxPageSize = 50;

    private readonly int _page = 1;
    private readonly int _pageSize = DefaultPageSize;

    public int Page
    {
        get => _page;
        init => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value < 1 ? DefaultPageSize : Math.Min(value, MaxPageSize);
    }

    public int Offset => (Page - 1) * PageSize;
}
"@

W 'Domain/Common/PagedResult.cs' @"
#nullable enable

using System;
using System.Collections.Generic;

namespace Domain.Common;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;

    public bool HasPrevious => Page > 1;

    public bool HasNext => Page < TotalPages;

    public static PagedResult<T> Empty(int page, int pageSize) =>
        new(Array.Empty<T>(), 0, page, pageSize);
}
"@

W 'Domain/Common/SortDirection.cs' @"
#nullable enable

namespace Domain.Common;

public enum SortDirection
{
    Asc = 0,
    Desc = 1
}
"@

# ============================================================
# 2. Domain/Exceptions
# ============================================================

W 'Domain/Exceptions/BusinessException.cs' @"
#nullable enable

using System;

namespace Domain.Exceptions;

public class BusinessException : Exception
{
    public BusinessException() : base("Нарушено бизнес-правило.") { }

    public BusinessException(string message) : base(message) { }

    public BusinessException(string message, Exception? innerException) : base(message, innerException) { }
}
"@

W 'Domain/Exceptions/NotFoundException.cs' @"
#nullable enable

using System;

namespace Domain.Exceptions;

public class NotFoundException : BusinessException
{
    public NotFoundException() : base("Запрашиваемый ресурс не найден.") { }

    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string message, Exception? innerException) : base(message, innerException) { }

    public NotFoundException(string entityName, object key)
        : base(`$"{entityName} с ключом '{key}' не найден(а).") { }
}
"@

W 'Domain/Exceptions/ConcurrencyException.cs' @"
#nullable enable

using System;

namespace Domain.Exceptions;

public class ConcurrencyException : BusinessException
{
    public ConcurrencyException() : base("Конфликт конкурентного доступа к данным.") { }

    public ConcurrencyException(string message) : base(message) { }

    public ConcurrencyException(string message, Exception? innerException) : base(message, innerException) { }
}
"@

W 'Domain/Exceptions/DuplicateException.cs' @"
#nullable enable

using System;

namespace Domain.Exceptions;

public class DuplicateException : BusinessException
{
    public DuplicateException() : base("Нарушено ограничение уникальности.") { }

    public DuplicateException(string message) : base(message) { }

    public DuplicateException(string message, Exception? innerException) : base(message, innerException) { }

    public DuplicateException(string entityName, string field, object value)
        : base(`$"{entityName}: значение '{value}' поля '{field}' уже существует.") { }
}
"@

W 'Domain/Exceptions/PermissionDeniedException.cs' @"
#nullable enable

using System;

namespace Domain.Exceptions;

public class PermissionDeniedException : BusinessException
{
    public PermissionDeniedException() : base("Недостаточно прав для выполнения операции.") { }

    public PermissionDeniedException(string message) : base(message) { }

    public PermissionDeniedException(string message, Exception? innerException) : base(message, innerException) { }

    public PermissionDeniedException(string pageKey, string activityKey)
        : base(`$"Отсутствует право '{activityKey}' на странице '{pageKey}'.") { }
}
"@

# ============================================================
# 3.1 Lookups
# ============================================================

$lookupRo = @{
    'IEventStatusRepository'       = 'EventStatus'
    'IRegistrationStatusRepository'= 'RegistrationStatus'
    'IEventTypeRepository'         = 'EventType'
    'IDifficultyLevelRepository'   = 'DifficultyLevel'
    'ISportCategoryRepository'     = 'SportCategory'
}
foreach ($kv in $lookupRo.GetEnumerator()) {
    $n = $kv.Key; $e = $kv.Value
    W "Domain/Abstractions/Repositories/Lookups/$n.cs" @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface $n
{
    Task<$e?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<$e?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<$e>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<$e>> GetOrderedAsync(CancellationToken ct = default);
}
"@
}

W 'Domain/Abstractions/Repositories/Lookups/IAccessPageRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IAccessPageRepository
{
    Task<AccessPage?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<AccessPage?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<AccessPage>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<AccessPage>> GetOrderedAsync(CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Lookups/IAccessActivityRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IAccessActivityRepository
{
    Task<AccessActivity?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<AccessActivity?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<AccessActivity>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<AccessActivity>> GetOrderedAsync(CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Lookups/IRoleRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Role?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Lookups/ILocationRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface ILocationRepository
{
    Task<Location?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<Location>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<Location>> GetWithCoordinatesAsync(CancellationToken ct = default);

    Task<int> CreateAsync(Location location, CancellationToken ct = default);

    Task<bool> UpdateAsync(Location location, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Lookups/ITagRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Tag?> GetBySlugAsync(string slug, CancellationToken ct = default);

    Task<IReadOnlyList<Tag>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken ct = default);

    Task<int> CreateAsync(Tag tag, CancellationToken ct = default);

    Task<bool> UpdateAsync(Tag tag, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
"@

# ============================================================
# 3.2 Identity
# ============================================================

W 'Domain/Abstractions/Repositories/Identity/UserFilter.cs' @"
#nullable enable

using Domain.Common;

namespace Domain.Abstractions.Repositories.Identity;

public enum UserSortField
{
    Login,
    Email,
    CreatedAt,
    LastLoginAt
}

public sealed record UserFilter : PagedRequest
{
    public string? Search { get; init; }

    public int? RoleId { get; init; }

    public bool? IsBlocked { get; init; }

    public bool? IsEmailConfirmed { get; init; }

    public UserSortField SortBy { get; init; } = UserSortField.CreatedAt;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
"@

W 'Domain/Abstractions/Repositories/Identity/IUserRepository.cs' @"
#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Abstractions.Repositories.Identity;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

    Task<User?> GetByLoginAsync(string login, CancellationToken ct = default);

    Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);

    Task<bool> ExistsByLoginAsync(string login, CancellationToken ct = default);

    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default);

    Task<PagedResult<User>> GetPagedAsync(UserFilter filter, CancellationToken ct = default);

    Task<int> CreateAsync(User user, CancellationToken ct = default);

    Task<bool> UpdateAsync(User user, CancellationToken ct = default);

    Task<bool> SetBlockedAsync(int userId, bool isBlocked, string? reason, CancellationToken ct = default);

    Task<bool> SetEmailConfirmedAsync(int userId, CancellationToken ct = default);

    Task<bool> UpdateLastLoginAsync(int userId, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Identity/IPersonalAccountRepository.cs' @"
#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Identity;

namespace Domain.Abstractions.Repositories.Identity;

public interface IPersonalAccountRepository
{
    Task<PersonalAccount?> GetByUserIdAsync(int userId, CancellationToken ct = default);

    Task<int> UpsertAsync(PersonalAccount account, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Identity/IRefreshTokenRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Identity;

namespace Domain.Abstractions.Repositories.Identity;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default);

    Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken ct = default);

    Task<int> CreateAsync(RefreshToken token, CancellationToken ct = default);

    Task<bool> RevokeAsync(int id, string revokedByIp, string? reason, int? replacedByTokenId, CancellationToken ct = default);

    Task RevokeAllForUserAsync(int userId, string reason, CancellationToken ct = default);

    Task DeleteExpiredAsync(CancellationToken ct = default);
}
"@

# ============================================================
# 3.3 Rbac
# ============================================================

W 'Domain/Abstractions/Repositories/Rbac/IUserRoleRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Rbac;

public interface IUserRoleRepository
{
    Task<IReadOnlyList<UserRole>> GetByUserIdAsync(int userId, CancellationToken ct = default);

    Task<IReadOnlyList<UserRole>> GetByRoleIdAsync(int roleId, CancellationToken ct = default);

    Task<bool> ExistsAsync(int userId, int roleId, CancellationToken ct = default);

    Task<bool> AssignAsync(int userId, int roleId, CancellationToken ct = default);

    Task<bool> RevokeAsync(int userId, int roleId, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Rbac/IRolePermissionRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Rbac;

public interface IRolePermissionRepository
{
    Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(int roleId, CancellationToken ct = default);

    Task<IReadOnlyList<RolePermission>> GetEffectiveByUserIdAsync(int userId, CancellationToken ct = default);

    Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default);

    Task ReplaceForRoleAsync(int roleId, IEnumerable<RolePermission> permissions, CancellationToken ct = default);
}
"@

# ============================================================
# 3.4 Events
# ============================================================

W 'Domain/Abstractions/Repositories/Events/EventFilter.cs' @"
#nullable enable

using System;
using System.Collections.Generic;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Events;

public enum EventSortField
{
    EventDate,
    Title,
    Price,
    DifficultyLevel,
    CreatedAt
}

public sealed record EventFilter : PagedRequest
{
    public int? EventTypeId { get; init; }

    public int? DifficultyLevelId { get; init; }

    public int? StatusId { get; init; }

    public int? SportCategoryId { get; init; }

    public int? LocationId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public string? Search { get; init; }

    public IReadOnlyList<int>? TagIds { get; init; }

    public bool? OnlyPublished { get; init; }

    public EventSortField SortBy { get; init; } = EventSortField.EventDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
"@

W 'Domain/Abstractions/Repositories/Events/EventPeriod.cs' @"
#nullable enable

namespace Domain.Abstractions.Repositories.Events;

public enum EventPeriod
{
    Upcoming,
    Past,
    All
}
"@

W 'Domain/Abstractions/Repositories/Events/IEventRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Event?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);

    Task<PagedResult<Event>> GetPagedAsync(EventFilter filter, CancellationToken ct = default);

    Task<PagedResult<Event>> GetUpcomingAsync(PagedRequest request, CancellationToken ct = default);

    Task<PagedResult<Event>> GetPastAsync(PagedRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<Event>> GetByInstructorIdAsync(int instructorId, CancellationToken ct = default);

    Task<PagedResult<Event>> GetForUserAsync(int userId, EventPeriod period, PagedRequest request, CancellationToken ct = default);

    Task<int> CreateAsync(Event eventEntity, CancellationToken ct = default);

    Task<bool> UpdateAsync(Event eventEntity, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> SetStatusAsync(int eventId, int statusId, CancellationToken ct = default);

    Task<bool> SetPublishedAsync(int eventId, bool isPublished, CancellationToken ct = default);

    Task<bool> CancelAsync(int eventId, string? reason = null, CancellationToken ct = default);

    Task<bool> TryIncrementParticipantsAsync(int eventId, CancellationToken ct = default);

    Task<bool> TryDecrementParticipantsAsync(int eventId, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Events/RegistrationFilter.cs' @"
#nullable enable

using System;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Events;

public enum RegistrationSortField
{
    RegistrationDate,
    Status,
    User
}

public sealed record RegistrationFilter : PagedRequest
{
    public int? StatusId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public RegistrationSortField SortBy { get; init; } = RegistrationSortField.RegistrationDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
"@

W 'Domain/Abstractions/Repositories/Events/IEventRegistrationRepository.cs' @"
#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEventRegistrationRepository
{
    Task<EventRegistration?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<EventRegistration?> GetByUserAndEventAsync(int userId, int eventId, CancellationToken ct = default);

    Task<bool> ExistsAsync(int userId, int eventId, CancellationToken ct = default);

    Task<int> CreateAsync(EventRegistration registration, CancellationToken ct = default);

    Task<bool> SetStatusAsync(int registrationId, int statusId, CancellationToken ct = default);

    Task<bool> MarkAttendanceAsync(int registrationId, bool isAttended, CancellationToken ct = default);

    Task<PagedResult<EventRegistration>> GetByEventPagedAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default);

    Task<PagedResult<EventRegistration>> GetByUserPagedAsync(int userId, RegistrationFilter filter, CancellationToken ct = default);

    Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Events/EquipmentFilter.cs' @"
#nullable enable

using Domain.Common;

namespace Domain.Abstractions.Repositories.Events;

public enum EquipmentSortField
{
    Name,
    Category,
    Condition,
    CreatedAt
}

public sealed record EquipmentFilter : PagedRequest
{
    public string? Search { get; init; }

    public string? Category { get; init; }

    public string? Condition { get; init; }

    public bool? IsActive { get; init; }

    public EquipmentSortField SortBy { get; init; } = EquipmentSortField.Name;

    public SortDirection Direction { get; init; } = SortDirection.Asc;
}
"@

W 'Domain/Abstractions/Repositories/Events/IEquipmentRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEquipmentRepository
{
    Task<Equipment?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<Equipment>> GetPagedAsync(EquipmentFilter filter, CancellationToken ct = default);

    Task<IReadOnlyList<Equipment>> GetAllActiveAsync(CancellationToken ct = default);

    Task<int> CreateAsync(Equipment equipment, CancellationToken ct = default);

    Task<bool> UpdateAsync(Equipment equipment, CancellationToken ct = default);

    Task<bool> UpdateAvailabilityAsync(int equipmentId, int availableQuantity, CancellationToken ct = default);

    Task<bool> SetActiveAsync(int equipmentId, bool isActive, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Events/IEventEquipmentRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEventEquipmentRepository
{
    Task<IReadOnlyList<EventEquipment>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task<EventEquipment?> GetByEventAndEquipmentAsync(int eventId, int equipmentId, CancellationToken ct = default);

    Task UpsertAsync(EventEquipment eventEquipment, CancellationToken ct = default);

    Task<bool> UpdateIssuedReturnedAsync(int eventId, int equipmentId, int issuedCount, int returnedCount, CancellationToken ct = default);

    Task<bool> DeleteAsync(int eventId, int equipmentId, CancellationToken ct = default);
}
"@

# ============================================================
# 3.5 Content
# ============================================================

W 'Domain/Abstractions/Repositories/Content/ArticleFilter.cs' @"
#nullable enable

using System;
using System.Collections.Generic;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Content;

public enum ArticleSortField
{
    PublishDate,
    Title,
    ViewsCount
}

public sealed record ArticleFilter : PagedRequest
{
    public int? SportCategoryId { get; init; }

    public int? AuthorId { get; init; }

    public IReadOnlyList<int>? TagIds { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public string? Search { get; init; }

    public bool? IsPublished { get; init; }

    public bool? IsGuestVisible { get; init; }

    public ArticleSortField SortBy { get; init; } = ArticleSortField.PublishDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
"@

W 'Domain/Abstractions/Repositories/Content/IArticleRepository.cs' @"
#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IArticleRepository
{
    Task<Article?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Article?> GetBySlugAsync(string slug, CancellationToken ct = default);

    Task<PagedResult<Article>> GetPagedAsync(ArticleFilter filter, CancellationToken ct = default);

    Task<PagedResult<Article>> GetGuestVisiblePagedAsync(PagedRequest request, CancellationToken ct = default);

    Task<int> CreateAsync(Article article, CancellationToken ct = default);

    Task<bool> UpdateAsync(Article article, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> SetPublishedAsync(int articleId, bool isPublished, CancellationToken ct = default);

    Task IncrementViewsAsync(int articleId, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Content/IPageContentRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IPageContentRepository
{
    Task<PageContent?> GetByKeyAsync(string key, CancellationToken ct = default);

    Task<IReadOnlyList<PageContent>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<PageContent>> GetPublishedAsync(CancellationToken ct = default);

    Task<int> UpsertAsync(PageContent content, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Content/IClubContactRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IClubContactRepository
{
    Task<IReadOnlyList<ClubContact>> GetPublicOrderedAsync(CancellationToken ct = default);

    Task<IReadOnlyList<ClubContact>> GetAllAsync(CancellationToken ct = default);

    Task<int> CreateAsync(ClubContact contact, CancellationToken ct = default);

    Task<bool> UpdateAsync(ClubContact contact, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
"@

# ============================================================
# 3.6 Media
# ============================================================

W 'Domain/Abstractions/Repositories/Media/AlbumFilter.cs' @"
#nullable enable

using System;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Media;

public enum AlbumSortField
{
    UploadDate,
    Title,
    PhotosCount,
    EventDate,
    EventType
}

public sealed record AlbumFilter : PagedRequest
{
    public int? EventId { get; init; }

    public int? EventTypeId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public bool? IsPublished { get; init; }

    public bool? IsPublic { get; init; }

    public AlbumSortField SortBy { get; init; } = AlbumSortField.UploadDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
"@

W 'Domain/Abstractions/Repositories/Media/IPhotoAlbumRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Media;

namespace Domain.Abstractions.Repositories.Media;

public interface IPhotoAlbumRepository
{
    Task<PhotoAlbum?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PhotoAlbum?> GetByIdWithEventAsync(int id, CancellationToken ct = default);

    Task<PagedResult<PhotoAlbum>> GetPagedAsync(AlbumFilter filter, CancellationToken ct = default);

    Task<IReadOnlyList<PhotoAlbum>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task<int> CreateAsync(PhotoAlbum album, CancellationToken ct = default);

    Task<bool> UpdateAsync(PhotoAlbum album, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> SetCoverAsync(int albumId, int? coverPhotoId, CancellationToken ct = default);

    Task<bool> UpdatePhotoCountAsync(int albumId, CancellationToken ct = default);

    Task<bool> SetPublishedAsync(int albumId, bool isPublished, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Media/IPhotoRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Media;

namespace Domain.Abstractions.Repositories.Media;

public interface IPhotoRepository
{
    Task<Photo?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<Photo>> GetPagedByAlbumAsync(int albumId, PagedRequest request, CancellationToken ct = default);

    Task<Photo?> GetCoverByAlbumIdAsync(int albumId, CancellationToken ct = default);

    Task<IReadOnlyList<int>> BulkCreateAsync(IEnumerable<Photo> photos, CancellationToken ct = default);

    Task<bool> UpdateAsync(Photo photo, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task ReorderAsync(int albumId, IEnumerable<int> orderedPhotoIds, CancellationToken ct = default);
}
"@

# ============================================================
# 3.7 Audit
# ============================================================

W 'Domain/Abstractions/Repositories/Audit/AuditFilter.cs' @"
#nullable enable

using System;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Audit;

public enum AuditSortField
{
    CreatedAt,
    Action,
    EntityType
}

public sealed record AuditFilter : PagedRequest
{
    public int? UserId { get; init; }

    public string? Action { get; init; }

    public string? EntityType { get; init; }

    public int? EntityId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public AuditSortField SortBy { get; init; } = AuditSortField.CreatedAt;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
"@

W 'Domain/Abstractions/Repositories/Audit/INotificationRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Audit;

namespace Domain.Abstractions.Repositories.Audit;

public interface INotificationRepository
{
    Task<PagedResult<Notification>> GetByUserPagedAsync(int userId, PagedRequest request, CancellationToken ct = default);

    Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);

    Task<int> CreateAsync(Notification notification, CancellationToken ct = default);

    Task CreateBulkAsync(IEnumerable<Notification> notifications, CancellationToken ct = default);

    Task<bool> MarkReadAsync(int notificationId, int userId, CancellationToken ct = default);

    Task MarkAllReadAsync(int userId, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Audit/IAuditLogRepository.cs' @"
#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Audit;

namespace Domain.Abstractions.Repositories.Audit;

public interface IAuditLogRepository
{
    Task<int> CreateAsync(AuditLog log, CancellationToken ct = default);

    Task<PagedResult<AuditLog>> GetPagedAsync(AuditFilter filter, CancellationToken ct = default);
}
"@

# ============================================================
# 3.8 Tagging
# ============================================================

W 'Domain/Abstractions/Repositories/Tagging/IEventTagRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Tagging;

namespace Domain.Abstractions.Repositories.Tagging;

public interface IEventTagRepository
{
    Task<IReadOnlyList<EventTag>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task SetTagsAsync(int eventId, IEnumerable<int> tagIds, CancellationToken ct = default);
}
"@

W 'Domain/Abstractions/Repositories/Tagging/IArticleTagRepository.cs' @"
#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Tagging;

namespace Domain.Abstractions.Repositories.Tagging;

public interface IArticleTagRepository
{
    Task<IReadOnlyList<ArticleTag>> GetByArticleIdAsync(int articleId, CancellationToken ct = default);

    Task SetTagsAsync(int articleId, IEnumerable<int> tagIds, CancellationToken ct = default);
}
"@

# ============================================================
# 4. Application/Abstractions/Ports
# ============================================================

W 'Application/Abstractions/Ports/IUnitOfWork.cs' @"
#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public interface IUnitOfWork
{
    Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken ct = default);

    Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken ct = default);
}
"@

W 'Application/Abstractions/Ports/IPasswordHasher.cs' @"
#nullable enable

namespace Application.Abstractions.Ports;

public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
"@

W 'Application/Abstractions/Ports/IAccessTokenProvider.cs' @"
#nullable enable

using System;
using System.Collections.Generic;

namespace Application.Abstractions.Ports;

public sealed record AccessTokenDescriptor(
    int UserId,
    string Login,
    string Email,
    IReadOnlyList<string> Roles);

public sealed record AccessTokenResult(string Token, DateTime ExpiresAtUtc);

public interface IAccessTokenProvider
{
    AccessTokenResult CreateToken(AccessTokenDescriptor descriptor);
}
"@

W 'Application/Abstractions/Ports/IRefreshTokenGenerator.cs' @"
#nullable enable

namespace Application.Abstractions.Ports;

public interface IRefreshTokenGenerator
{
    string Generate();
}
"@

W 'Application/Abstractions/Ports/IClock.cs' @"
#nullable enable

using System;

namespace Application.Abstractions.Ports;

public interface IClock
{
    DateTime UtcNow { get; }
}
"@

W 'Application/Abstractions/Ports/IFileStorage.cs' @"
#nullable enable

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string fileName, string? subFolder = null, CancellationToken ct = default);

    Task<Stream?> OpenReadAsync(string relativePath, CancellationToken ct = default);

    Task<bool> DeleteAsync(string relativePath, CancellationToken ct = default);

    Task<bool> ExistsAsync(string relativePath, CancellationToken ct = default);
}
"@

W 'Application/Abstractions/Ports/IFileValidator.cs' @"
#nullable enable

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public sealed record FileValidationResult(bool IsValid, string? Error)
{
    public static FileValidationResult Ok() => new(true, null);

    public static FileValidationResult Fail(string error) => new(false, error);
}

public interface IFileValidator
{
    Task<FileValidationResult> ValidateAsync(
        Stream content,
        string fileName,
        string contentType,
        long length,
        CancellationToken ct = default);
}
"@

W 'Application/Abstractions/Ports/IImageProcessor.cs' @"
#nullable enable

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public sealed record ImageDimensions(int Width, int Height);

public interface IImageProcessor
{
    Task<ImageDimensions> GetDimensionsAsync(Stream source, CancellationToken ct = default);

    Task<Stream> ResizeAsync(Stream source, int maxWidth, int maxHeight, CancellationToken ct = default);
}
"@

W 'Application/Abstractions/Ports/ICurrentUserAccessor.cs' @"
#nullable enable

using System.Collections.Generic;

namespace Application.Abstractions.Ports;

public interface ICurrentUserAccessor
{
    bool IsAuthenticated { get; }

    int? UserId { get; }

    string? Login { get; }

    IReadOnlyList<string> Roles { get; }

    string? IpAddress { get; }
}
"@

W 'Application/Abstractions/Ports/IPermissionChecker.cs' @"
#nullable enable

using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public interface IPermissionChecker
{
    Task<bool> HasPermissionAsync(string pageKey, string activityKey, CancellationToken ct = default);

    Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default);

    Task EnsureAsync(string pageKey, string activityKey, CancellationToken ct = default);
}
"@

W 'Application/Abstractions/Ports/ISortFieldValidator.cs' @"
#nullable enable

using System;

namespace Application.Abstractions.Ports;

public interface ISortFieldValidator<TSortField>
    where TSortField : struct, Enum
{
    bool IsSupported(TSortField sortField);

    string ResolveColumn(TSortField sortField);
}
"@

Write-Host "Created 55 files in $Root" -ForegroundColor Green