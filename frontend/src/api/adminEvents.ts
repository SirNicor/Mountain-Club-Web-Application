import client from './client'
import { ROUTES } from './routes'
import type { CreateEventRequest, EventDto } from './types'

export const adminEventsApi = {
  create: (r: CreateEventRequest) => client.post<EventDto>(ROUTES.adminEventEditor.create, r),
  update: (id: number, r: CreateEventRequest) => client.put<EventDto>(ROUTES.adminEventEditor.update(id), r),
  publish: (id: number) => client.patch(ROUTES.adminEvents.publish(id)),
  unpublish: (id: number) => client.patch(ROUTES.adminEvents.unpublish(id)),
  cancel: (id: number, reason: string) => client.patch(ROUTES.adminEvents.cancel(id), null, { params: { reason } }),
  remove: (id: number) => client.delete(ROUTES.adminEvents.remove(id))
}