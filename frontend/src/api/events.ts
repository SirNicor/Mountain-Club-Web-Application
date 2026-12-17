import client from './client'
import { ROUTES } from './routes'
import type { EventDto, EventFilter, PagedResult } from './types'
export const eventsApi = {
  list: (f?: EventFilter) => client.get<PagedResult<EventDto>>(ROUTES.events.list, { params: f }),
  upcoming: (p = 1, s = 12) => client.get<PagedResult<EventDto>>(ROUTES.events.upcoming, { params: { page: p, pageSize: s } }),
  past: (p = 1, s = 12) => client.get<PagedResult<EventDto>>(ROUTES.events.past, { params: { page: p, pageSize: s } }),
  byId: (id: number) => client.get<EventDto>(ROUTES.events.byId(id))
}