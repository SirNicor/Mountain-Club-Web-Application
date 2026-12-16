#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Events;
using Application.Mapping;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Tagging;
using Domain.Common;
using Domain.Entities.Events;
using Domain.Exceptions;

namespace Application.Services;

public sealed class EventService : IEventService
{
    private readonly IEventRepository _repository;
    private readonly IEventTagRepository _eventTagRepository;
    private readonly IEventStatusRepository _statusRepository;
    private readonly EventMapper _mapper;
    private readonly IClock _clock;
    private readonly IUnitOfWork _unitOfWork;

    public EventService(
        IEventRepository repository,
        IEventTagRepository eventTagRepository,
        IEventStatusRepository statusRepository,
        EventMapper mapper,
        IClock clock,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _eventTagRepository = eventTagRepository;
        _statusRepository = statusRepository;
        _mapper = mapper;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<EventDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdWithDetailsAsync(id, ct);
        return entity is null ? null : _mapper.ToDto(entity);
    }

    public async Task<PagedResult<EventDto>> GetPagedAsync(EventFilter filter, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedAsync(filter, ct);
        return await MapAsync(page, ct);
    }

    public async Task<PagedResult<EventDto>> GetUpcomingAsync(PagedRequest request, CancellationToken ct = default)
    {
        var page = await _repository.GetUpcomingAsync(request, ct);
        return await MapAsync(page, ct);
    }

    public async Task<PagedResult<EventDto>> GetPastAsync(PagedRequest request, CancellationToken ct = default)
    {
        var page = await _repository.GetPastAsync(request, ct);
        return await MapAsync(page, ct);
    }

    public async Task<EventDto> CreateAsync(CreateEventRequest request, int createdByUserId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var status = await _statusRepository.GetByCodeAsync("Announced", ct)
                         ?? throw new BusinessException("Статус 'Announced' не настроен.");

            var entity = new Event
            {
                Title = request.Title,
                Description = request.Description,
                Program = request.Program,
                Preparation = request.Preparation,
                CancellationPolicy = request.CancellationPolicy,
                EventTypeId = request.EventTypeId,
                DifficultyLevelId = request.DifficultyLevelId,
                LocationId = request.LocationId,
                EventDate = request.EventDate,
                EndDate = request.EndDate,
                RegistrationDeadline = request.RegistrationDeadline,
                MaxParticipants = request.MaxParticipants,
                CurrentParticipants = 0,
                InstructorId = createdByUserId,
                StatusId = status.Id,
                IsPublished = false,
                IsCancelled = false,
                CreatedAt = _clock.UtcNow,
                CreatedByUserId = createdByUserId,
                Price = request.Price
            };

            entity.Id = await _repository.CreateAsync(entity, ct);

            if (request.TagIds is { Count: > 0 })
            {
                await _eventTagRepository.SetTagsAsync(entity.Id, request.TagIds, ct);
            }

            return _mapper.ToDto(entity);
        }, ct);
    }

    public async Task<bool> UpdateAsync(int eventId, CreateEventRequest request, int updatedByUserId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = await _repository.GetByIdAsync(eventId, ct)
                         ?? throw new NotFoundException("Event", eventId);

            entity.Title = request.Title;
            entity.Description = request.Description;
            entity.Program = request.Program;
            entity.Preparation = request.Preparation;
            entity.CancellationPolicy = request.CancellationPolicy;
            entity.EventTypeId = request.EventTypeId;
            entity.DifficultyLevelId = request.DifficultyLevelId;
            entity.LocationId = request.LocationId;
            entity.EventDate = request.EventDate;
            entity.EndDate = request.EndDate;
            entity.RegistrationDeadline = request.RegistrationDeadline;
            entity.MaxParticipants = request.MaxParticipants;
            entity.Price = request.Price;
            entity.UpdatedByUserId = updatedByUserId;

            var updated = await _repository.UpdateAsync(entity, ct);

            if (request.TagIds is { Count: > 0 })
            {
                await _eventTagRepository.SetTagsAsync(eventId, request.TagIds, ct);
            }

            return updated;
        }, ct);
    }

    public async Task<bool> PublishAsync(int eventId, bool isPublished, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = await _repository.GetByIdAsync(eventId, ct)
                         ?? throw new NotFoundException("Event", eventId);

            if (entity.IsCancelled)
                throw new BusinessException("Нельзя опубликовать отменённое мероприятие.");

            return await _repository.SetPublishedAsync(eventId, isPublished, ct);
        }, ct);
    }

    public async Task<bool> CancelAsync(int eventId, string reason, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = await _repository.GetByIdAsync(eventId, ct)
                         ?? throw new NotFoundException("Event", eventId);

            if (entity.IsCancelled)
                return true;

            return await _repository.CancelAsync(eventId, reason, ct);
        }, ct);
    }

    public async Task<bool> DeleteAsync(int eventId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            return await _repository.DeleteAsync(eventId, ct);
        }, ct);
    }

    private async Task<PagedResult<EventDto>> MapAsync(PagedResult<Event> page, CancellationToken ct)
    {
        var items = new List<EventDto>(page.Items.Count);
        foreach (var entity in page.Items)
        {
            items.Add(_mapper.ToDto(entity));
        }
        return new PagedResult<EventDto>(items, page.TotalCount, page.Page, page.PageSize);
    }
}