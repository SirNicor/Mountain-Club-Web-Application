#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Events;
using Application.Mapping;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Entities.Events;
using Domain.Exceptions;

namespace Application.Services;

public sealed class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _repository;
    private readonly IEventEquipmentRepository _eventEquipmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly EquipmentMapper _mapper;

    public EquipmentService(
        IEquipmentRepository repository,
        IEventEquipmentRepository eventEquipmentRepository,
        IUnitOfWork unitOfWork,
        EquipmentMapper mapper)
    {
        _repository = repository;
        _eventEquipmentRepository = eventEquipmentRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EquipmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.ToDto(entity);
    }

    public async Task<PagedResult<EquipmentDto>> GetPagedAsync(EquipmentFilter filter, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedAsync(filter, ct);
        var items = new List<EquipmentDto>(page.Items.Count);
        foreach (var entity in page.Items) items.Add(_mapper.ToDto(entity));
        return new PagedResult<EquipmentDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    public async Task<IReadOnlyList<EventEquipmentDto>> GetEventEquipmentAsync(int eventId, CancellationToken ct = default)
    {
        var rows = await _eventEquipmentRepository.GetByEventIdAsync(eventId, ct);
        var ids = new HashSet<int>();
        foreach (var row in rows) ids.Add(row.EquipmentId);
        var equipment = await _repository.GetByIdsAsync(ids, ct);
        var names = new Dictionary<int, string>();
        foreach (var item in equipment) names[item.Id] = item.Name;

        var items = new List<EventEquipmentDto>(rows.Count);
        foreach (var row in rows)
        {
            var name = names.TryGetValue(row.EquipmentId, out var n) ? n : string.Empty;
            items.Add(_mapper.ToDto(row, name));
        }
        return items;
    }

    public async Task<EquipmentDto> CreateAsync(CreateEquipmentRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = new Equipment
            {
                Name = request.Name,
                Category = request.Category,
                Description = request.Description,
                Condition = request.Condition,
                ImageUrl = request.ImageUrl,
                RentalPricePerDay = request.RentalPricePerDay,
                TotalCount = request.TotalCount,
                AvailableCount = request.TotalCount,
                IsActive = true
            };
            entity.Id = await _repository.CreateAsync(entity, ct);
            return _mapper.ToDto(entity);
        }, ct);
    }

    public async Task<bool> UpdateAsync(int equipmentId, UpdateEquipmentRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = await _repository.GetByIdAsync(equipmentId, ct)
                         ?? throw new NotFoundException("Equipment", equipmentId);

            entity.Name = request.Name;
            entity.Category = request.Category;
            entity.Description = request.Description;
            entity.Condition = request.Condition;
            entity.ImageUrl = request.ImageUrl;
            entity.RentalPricePerDay = request.RentalPricePerDay;
            entity.TotalCount = request.TotalCount;

            var updated = await _repository.UpdateAsync(entity, ct);
            if (!updated) throw new BusinessException("Общее количество не может быть меньше доступного.");
            return true;
        }, ct);
    }

    public async Task<bool> SetActiveAsync(int equipmentId, bool isActive, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = await _repository.GetByIdAsync(equipmentId, ct)
                         ?? throw new NotFoundException("Equipment", equipmentId);
            if (entity.IsActive == isActive) return true;
            return await _repository.SetActiveAsync(equipmentId, isActive, ct);
        }, ct);
    }

    public async Task<bool> ReserveAsync(ReserveEquipmentRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var equipment = await _repository.GetByIdAsync(request.EquipmentId, ct)
                            ?? throw new NotFoundException("Equipment", request.EquipmentId);
            if (!equipment.IsActive) throw new BusinessException("Снаряжение недоступно для резервирования.");

            if (!await _repository.ChangeAvailabilityAsync(request.EquipmentId, -request.Count, ct))
                throw new ConcurrencyException("Недостаточно доступного снаряжения.");

            await _eventEquipmentRepository.UpsertAsync(new EventEquipment
            {
                EventId = request.EventId,
                EquipmentId = request.EquipmentId,
                RequiredCount = request.Count,
                IssuedCount = 0,
                ReturnedCount = 0,
                Notes = null
            }, ct);

            return true;
        }, ct);
    }

    public async Task<bool> ReleaseAsync(ReleaseEquipmentRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var row = await _eventEquipmentRepository.GetByEventAndEquipmentAsync(request.EventId, request.EquipmentId, ct)
                      ?? throw new NotFoundException("EventEquipment", request.EquipmentId);

            if (request.Count > row.RequiredCount - row.IssuedCount)
                throw new BusinessException("Нельзя освободить больше, чем зарезервировано без выдачи.");

            if (request.Count == row.RequiredCount && row.IssuedCount == 0)
                await _eventEquipmentRepository.DeleteAsync(request.EventId, request.EquipmentId, ct);
            else if (!await _eventEquipmentRepository.ChangeRequiredAsync(request.EventId, request.EquipmentId, -request.Count, ct))
                throw new ConcurrencyException();

            if (!await _repository.ChangeAvailabilityAsync(request.EquipmentId, request.Count, ct))
                throw new ConcurrencyException();

            return true;
        }, ct);
    }

    public async Task<bool> IssueAsync(IssueEquipmentRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var row = await _eventEquipmentRepository.GetByEventAndEquipmentAsync(request.EventId, request.EquipmentId, ct)
                      ?? throw new NotFoundException("EventEquipment", request.EquipmentId);

            if (!await _eventEquipmentRepository.UpdateIssuedReturnedAsync(request.EventId, request.EquipmentId, request.Count, 0, ct))
                throw new BusinessException("Выдача превышает запланированное количество.");

            return true;
        }, ct);
    }

    public async Task<bool> ReturnAsync(ReturnEquipmentRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var row = await _eventEquipmentRepository.GetByEventAndEquipmentAsync(request.EventId, request.EquipmentId, ct)
                      ?? throw new NotFoundException("EventEquipment", request.EquipmentId);

            if (!await _eventEquipmentRepository.UpdateIssuedReturnedAsync(request.EventId, request.EquipmentId, 0, request.Count, ct))
                throw new BusinessException("Возврат превышает выданное количество.");

            if (!await _repository.ChangeAvailabilityAsync(request.EquipmentId, request.Count, ct))
                throw new ConcurrencyException();

            return true;
        }, ct);
    }
}