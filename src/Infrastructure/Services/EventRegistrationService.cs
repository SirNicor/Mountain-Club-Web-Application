using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Events;
using Application.Services;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Common;
using Domain.Exceptions;

namespace Infrastructure.Services;

public sealed class EventRegistrationService : IEventRegistrationService
{
    private readonly IEventRepository _eventRepository;
    private readonly IEventRegistrationRepository _registrationRepository;
    private readonly IDifficultyLevelRepository _difficultyLevelRepository;
    private readonly IPersonalAccountRepository _personalAccountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public EventRegistrationService(
        IEventRepository eventRepository,
        IEventRegistrationRepository registrationRepository,
        IDifficultyLevelRepository difficultyLevelRepository,
        IPersonalAccountRepository personalAccountRepository,
        IUnitOfWork unitOfWork,
        IClock clock)
    {
        _eventRepository = eventRepository;
        _registrationRepository = registrationRepository;
        _difficultyLevelRepository = difficultyLevelRepository;
        _personalAccountRepository = personalAccountRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<EventRegistrationDto> CreateAsync(int userId, CreateRegistrationRequest request, CancellationToken ct = default)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, ct)
            ?? throw new NotFoundException("Event", request.EventId);

        if (!eventEntity.IsPublished)
            throw new BusinessException("Событие не опубликовано.");
        if (eventEntity.IsCancelled)
            throw new BusinessException("Событие отменено.");
        if (eventEntity.EventDate <= _clock.UtcNow)
            throw new BusinessException("Событие уже прошло.");
        if (eventEntity.RegistrationDeadline < _clock.UtcNow)
            throw new BusinessException("Регистрация на событие закрыта.");

        var account = await _personalAccountRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException("PersonalAccount", userId);
        var difficulty = await _difficultyLevelRepository.GetByIdAsync(eventEntity.DifficultyLevelId, ct)
            ?? throw new NotFoundException("DifficultyLevel", eventEntity.DifficultyLevelId);

        if (account.ExperienceMonths < difficulty.MinExperienceMonths)
            throw new BusinessException(
                $"Недостаточно опыта: требуется минимум {difficulty.MinExperienceMonths} мес., у вас {account.ExperienceMonths} мес.");

        if (await _registrationRepository.ExistsAsync(userId, request.EventId, ct))
            throw new DuplicateException("Заявка на это событие уже существует.");

        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            if (!await _eventRepository.TryIncrementParticipantsAsync(eventEntity.Id, ct))
                throw new BusinessException("Нет свободных мест.");

            var registration = new Domain.Entities.Events.EventRegistration
            {
                UserId = userId,
                EventId = request.EventId,
                StatusId = 1,
                PaymentAmount = eventEntity.Price,
                PaymentStatus = Domain.Constants.BusinessRules.Registration.PaymentStatusPending,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone,
                MedicalNotes = request.MedicalNotes,
                AdditionalInfo = request.AdditionalInfo,
                RegistrationDate = _clock.UtcNow
            };

            var id = await _registrationRepository.CreateAsync(registration, ct);
            registration.Id = id;

            return new EventRegistrationDto(
                Id: id,
                UserId: userId,
                UserLogin: string.Empty,
                EventId: eventEntity.Id,
                EventTitle: eventEntity.Title,
                StatusId: 1,
                StatusName: "Ожидает",
                RegistrationDate: registration.RegistrationDate,
                ConfirmedAt: null,
                PaymentAmount: registration.PaymentAmount,
                PaymentStatus: registration.PaymentStatus);
        }, ct);
    }

    public Task<bool> ApproveAsync(int registrationId, int approvedByUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> RejectAsync(int registrationId, int rejectedByUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> MarkAttendanceAsync(int registrationId, int markedByUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<EventRegistrationDto>> GetByEventAsync(int eventId, Domain.Abstractions.Repositories.Events.RegistrationFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<EventRegistrationDto>> GetByUserAsync(int userId, Domain.Abstractions.Repositories.Events.RegistrationFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
