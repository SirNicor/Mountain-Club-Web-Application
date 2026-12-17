import client from './client'
import { ROUTES } from './routes'
import type { EquipmentDto, EventEquipmentDto, PagedResult } from './types'
export const equipmentApi = {
  list: (p?: { page?: number; pageSize?: number; search?: string; category?: string }) =>
    client.get<PagedResult<EquipmentDto>>(ROUTES.equipment.list, { params: p }),
  byId: (id: number) => client.get<EquipmentDto>(ROUTES.equipment.byId(id)),
  byEvent: (eid: number) => client.get<EventEquipmentDto[]>(ROUTES.events.equipment(eid))
}