#nullable enable
using Application.Contracts.Events;
using Domain.Entities.Events;

namespace Application.Mapping;

public sealed class EquipmentMapper
{
    public EquipmentDto ToDto(Equipment e) =>
        new(e.Id, e.Name, e.Category, e.Description, e.Condition, e.ImageUrl,
            e.RentalPricePerDay, e.TotalCount, e.AvailableCount, e.IsActive);

    public EventEquipmentDto ToDto(EventEquipment ee, string equipmentName) =>
        new(ee.EventId, ee.EquipmentId, equipmentName, ee.RequiredCount, ee.IssuedCount, ee.ReturnedCount, ee.Notes);
}