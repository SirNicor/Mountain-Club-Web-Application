#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Events;
using Application.Mapping;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Common;
using Domain.Constants;
using Domain.Entities.Audit;
using Domain.Entities.Events;
using Domain.Exceptions;

namespace Application.Services;

public sealed class EventRegistrationService : IEventRegistrationService
{
    private const string Pending = "Pending";
    private const string Confirmed = "Confirmed";
    private const string Cancelled = "Cancelled";
    private const string Rejected = "Rejected";
    private const string Attended = "Attended";
    private const string NoShow = "NoShow";
    private const int IpColumnLength = 50;

    private static readonly HashSet<string> SeatConsuming = new() { Pending, Confirmed, Attended, NoShow };

    private readonly IEventRepository _eventRepository;
    private readonly IEventRegistrationRepository _registrationRepository;
    private readonly IDifficultyLevelRepository _difficultyLevelRepository;
    private readonly IRegistrationStatusRepository _statusRepository;
    private readonly IPersonalAccountRepository _personalAccountRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly RegistrationMapper _mapper;

    public EventRegistrationService(
        IEventRepository eventRepository,
        IEventRegistrationRepository registrationRepository,
        IDifficultyLevelRepository difficultyLevelRepository,
        IRegistrationStatusRepository statusRepository,
        IPersonalAccountRepository personalAccountRepository,
        IUserRepository userRepository,
        INotificationRepository notificationRepository,
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork,
        IClock clock,
        RegistrationMapper mapper)
    {
        _eventRepository = eventRepository;
        _registrationRepository = registrationRepository;
        _difficultyLevelRepository = difficultyLevelRepository;
        _statusRepository = statusRepository;
        _personalAccountRepository = personalAccountRepository;
        _userRepository = userRepository;
        _notificationRepository = notificationRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<EventRegistrationDto> CreateAsync(int userId, CreateRegistrationRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, ct)
                              ?? throw new NotFoundException("Event", request.EventId);

            var now = _clock.UtcNow;
            if (!eventEntity.IsPublished) throw new BusinessException("Событие не опубликовано.");
            if (eventEntity.IsCancelled) throw new BusinessException("Событие отменено.");
            if (eventEntity.EventDate <= now) throw new BusinessException("Событие уже прошло.");
            if (eventEntity.RegistrationDeadline < now) throw new BusinessException("Регистрация закрыта.");

            var account = await _personalAccountRepository.GetByUserIdAsync(userId, ct)
                          ?? throw new NotFoundException("PersonalAccount", userId);
            var difficulty = await _difficultyLevelRepository.GetByIdAsync(eventEntity.DifficultyLevelId, ct)
                             ?? throw new NotFoundException("DifficultyLevel", eventEntity.DifficultyLevelId);

            if (account.ExperienceMonths < difficulty.MinExperienceMonths)
                throw new BusinessException($"Недостаточно опыта: требуется {difficulty.MinExperienceMonths} мес., у вас {account.ExperienceMonths} мес.");

            if (await _registrationRepository.ExistsAsync(userId, request.EventId, ct))
                throw new DuplicateException("EventRegistration", "user_id+event_id", $"{userId}:{request.EventId}");

            if (!await _eventRepository.TryIncrementParticipantsAsync(eventEntity.Id, ct))
                throw new ConcurrencyException("Нет свободных мест.");

            var status = await RequireStatusAsync(Pending, ct);

            var registration = new EventRegistration
            {
                UserId = userId,
                EventId = request.EventId,
                StatusId = status.Id,
                PaymentAmount = eventEntity.Price,
                PaymentStatus = BusinessRules.Registration.PaymentStatusPending,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone,
                MedicalNotes = request.MedicalNotes,
                AdditionalInfo = request.AdditionalInfo,
                RegistrationDate = now
            };

            registration.Id = await _registrationRepository.CreateAsync(registration, ct);

            var user = await _userRepository.GetByIdAsync(userId, ct);
            return _mapper.ToDto(registration, status.Name, user?.Login ?? string.Empty, eventEntity.Title);
        }, ct);
    }

    public Task<bool> ApproveAsync(int registrationId, int approvedByUserId, string? ipAddress, CancellationToken ct = default) =>
        TransitionAsync(registrationId, approvedByUserId, ipAddress, Confirmed, new[] { Pending },
            "Заявка подтверждена", "Ваша заявка подтверждена инструктором.", ct);

    public Task<bool> RejectAsync(int registrationId, int rejectedByUserId, string? ipAddress, CancellationToken ct = default) =>
        TransitionAsync(registrationId, rejectedByUserId, ipAddress, Rejected, new[] { Pending, Confirmed },
            "Заявка отклонена", "Ваша заявка отклонена инструктором.", ct);

    public async Task<bool> CancelMyAsync(int registrationId, int userId, string? ipAddress, CancellationToken ct = default)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId, ct)
                           ?? throw new NotFoundException("EventRegistration", registrationId);

        if (registration.UserId != userId)
            throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.Cancel);

        return await TransitionAsync(registrationId, userId, ipAddress, Cancelled, new[] { Pending, Confirmed },
            "Заявка отменена", "Вы отменили свою заявку.", ct);
    }

    public async Task<bool> MarkAttendanceAsync(int registrationId, string statusCode, int markedByUserId, string? ipAddress, CancellationToken ct = default)
    {
        EnsureAttendanceCode(statusCode);

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var registration = await _registrationRepository.GetByIdAsync(registrationId, ct)
                               ?? throw new NotFoundException("EventRegistration", registrationId);

            var current = await RequireStatusByIdAsync(registration.StatusId, ct);
            var target = await RequireStatusAsync(statusCode, ct);

            if (current.Id == target.Id) return true;

            if (current.Code != Confirmed)
                throw new BusinessException("Отметка присутствия возможна только для подтверждённой заявки.");

            if (!await _registrationRepository.MarkAttendanceAsync(registrationId, statusCode, _clock.UtcNow, markedByUserId, ct))
                throw new ConcurrencyException();

            await NotifyAsync(registration.UserId, "Присутствие отмечено",
                statusCode == Attended ? "Ваше участие отмечено." : "Зафиксирована неявка.", ct);

            await AuditAsync(markedByUserId, registrationId, "EventRegistration", "mark_attendance",
                ipAddress, current.Code, statusCode, ct);

            return true;
        }, ct);
    }

    public async Task<int> MarkAttendanceBulkAsync(int eventId, string statusCode, int markedByUserId, string? ipAddress, CancellationToken ct = default)
    {
        EnsureAttendanceCode(statusCode);

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var affected = await _registrationRepository.GetConfirmedByEventAsync(eventId, ct);
            if (affected.Count == 0) return 0;

            var marked = await _registrationRepository.MarkAttendanceBulkAsync(eventId, statusCode, _clock.UtcNow, markedByUserId, ct);

            var notifications = new List<Notification>(affected.Count);
            foreach (var registration in affected)
            {
                notifications.Add(new Notification
                {
                    UserId = registration.UserId,
                    IsRead = false,
                    CreatedAt = _clock.UtcNow,
                    Title = "Присутствие отмечено",
                    Message = statusCode == Attended ? "Ваше участие отмечено." : "Зафиксирована неявка.",
                    Type = "attendance"
                });
            }

            await _notificationRepository.CreateBulkAsync(notifications, ct);

            await AuditAsync(markedByUserId, eventId, "Event", "mark_attendance_bulk",
                ipAddress, Confirmed, $"{statusCode};count={marked}", ct);

            return marked;
        }, ct);
    }

    public async Task<PagedResult<EventRegistrationDto>> GetByEventAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default)
    {
        var page = await _registrationRepository.GetByEventPagedAsync(eventId, filter, ct);
        return await MapAsync(page, ct);
    }

    public async Task<PagedResult<EventRegistrationDto>> GetByUserAsync(int userId, RegistrationFilter filter, CancellationToken ct = default)
    {
        var page = await _registrationRepository.GetByUserPagedAsync(userId, filter, ct);
        return await MapAsync(page, ct);
    }

    private async Task<bool> TransitionAsync(
        int registrationId,
        int operatorId,
        string? ipAddress,
        string targetCode,
        string[] allowedFrom,
        string notifyTitle,
        string notifyMessage,
        CancellationToken ct)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var registration = await _registrationRepository.GetByIdAsync(registrationId, ct)
                               ?? throw new NotFoundException("EventRegistration", registrationId);

            var current = await RequireStatusByIdAsync(registration.StatusId, ct);
            var target = await RequireStatusAsync(targetCode, ct);

            if (current.Id == target.Id) return true;

            if (Array.IndexOf(allowedFrom, current.Code) < 0)
                throw new BusinessException($"Переход {current.Code} -> {targetCode} запрещён.");

            var currentConsumes = SeatConsuming.Contains(current.Code);
            var targetConsumes = SeatConsuming.Contains(targetCode);

            if (currentConsumes && !targetConsumes)
            {
                if (!await _eventRepository.TryDecrementParticipantsAsync(registration.EventId, ct))
                    throw new ConcurrencyException();
            }
            else if (!currentConsumes && targetConsumes)
            {
                if (!await _eventRepository.TryIncrementParticipantsAsync(registration.EventId, ct))
                    throw new ConcurrencyException("Нет свободных мест.");
            }

            var updated = targetCode == Confirmed
                ? await _registrationRepository.SetStatusConfirmedAsync(registrationId, target.Id, operatorId, ct)
                : await _registrationRepository.SetStatusAsync(registrationId, target.Id, ct);

            if (!updated) throw new ConcurrencyException();

            await NotifyAsync(registration.UserId, notifyTitle, notifyMessage, ct);
            await AuditAsync(operatorId, registrationId, "EventRegistration", targetCode.ToLowerInvariant(),
                ipAddress, current.Code, targetCode, ct);

            return true;
        }, ct);
    }

    private async Task<Domain.Entities.Lookups.RegistrationStatus> RequireStatusAsync(string code, CancellationToken ct) =>
        await _statusRepository.GetByCodeAsync(code, ct)
        ?? throw new BusinessException($"Статус '{code}' не настроен.");

    private async Task<Domain.Entities.Lookups.RegistrationStatus> RequireStatusByIdAsync(int id, CancellationToken ct) =>
        await _statusRepository.GetByIdAsync(id, ct)
        ?? throw new BusinessException($"Статус с id={id} не найден.");

    private Task NotifyAsync(int userId, string title, string message, CancellationToken ct) =>
        _notificationRepository.CreateAsync(new Notification
        {
            UserId = userId,
            IsRead = false,
            CreatedAt = _clock.UtcNow,
            Title = title,
            Message = message,
            Type = "registration_status"
        }, ct);

    private Task AuditAsync(int userId, int entityId, string entityType, string action, string? ipAddress, string? oldValues, string? newValues, CancellationToken ct) =>
        _auditLogRepository.CreateAsync(new AuditLog
        {
            UserId = userId,
            EntityId = entityId,
            EntityType = entityType,
            Action = action,
            CreatedAt = _clock.UtcNow,
            IpAddress = Truncate(ipAddress, IpColumnLength),
            OldValues = oldValues,
            NewValues = newValues
        }, ct);

    private async Task<PagedResult<EventRegistrationDto>> MapAsync(PagedResult<EventRegistration> page, CancellationToken ct)
    {
        var statuses = await _statusRepository.GetAllAsync(ct);
        var statusNames = new Dictionary<int, string>();
        foreach (var status in statuses) statusNames[status.Id] = status.Name;

        var userIds = new HashSet<int>();
        var eventIds = new HashSet<int>();
        foreach (var registration in page.Items)
        {
            userIds.Add(registration.UserId);
            eventIds.Add(registration.EventId);
        }

        var users = await _userRepository.GetByIdsAsync(userIds, ct);
        var events = await _eventRepository.GetByIdsAsync(eventIds, ct);

        var logins = new Dictionary<int, string>();
        foreach (var user in users) logins[user.Id] = user.Login;

        var titles = new Dictionary<int, string>();
        foreach (var eventEntity in events) titles[eventEntity.Id] = eventEntity.Title;

        var items = new List<EventRegistrationDto>(page.Items.Count);
        foreach (var registration in page.Items)
        {
            var login = logins.TryGetValue(registration.UserId, out var userLogin) ? userLogin : string.Empty;
            var title = titles.TryGetValue(registration.EventId, out var eventTitle) ? eventTitle : string.Empty;
            var statusName = statusNames.TryGetValue(registration.StatusId, out var name) ? name : string.Empty;
            items.Add(_mapper.ToDto(registration, statusName, login, title));
        }

        return new PagedResult<EventRegistrationDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    private static void EnsureAttendanceCode(string statusCode)
    {
        if (statusCode != Attended && statusCode != NoShow)
            throw new BusinessException($"Недопустимый код статуса присутствия: {statusCode}");
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}